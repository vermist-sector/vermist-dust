using System.Numerics;
using Content.Client.Graphics;
using Content.Shared.Maps;
using Robust.Client.GameObjects;
using Robust.Client.Graphics;
using Robust.Shared.Graphics;
using Robust.Shared.Map;
using Robust.Shared.Map.Components;
using Robust.Shared.Prototypes;

namespace Content.Client._QB.Lighting;

/// <summary>Paint silhouettes, soften them and show the result only on visible receivers.</summary>
/// <remarks>
/// The horizontal blur and receiver coverage share a scratch texture. Coverage must wait until
/// the vertical pass has written the blurred silhouette back to the mask.
/// </remarks>
internal sealed partial class TgAoRenderer : IDisposable
{
    private static readonly ProtoId<ShaderPrototype> MaskShader = "QBTgAoMask";
    private static readonly ProtoId<ShaderPrototype> ClearShader = "QBTgAoClear";

    private List<Entity<MapGridComponent>> _grids = new();
    private readonly OverlayResourceCache<TgAoRenderTargets> _cache = new();
    private readonly TgAoRegions _regions = new();
    private readonly TgAoSpriteCollector _collector;
    private readonly IClyde _clyde;
    private readonly IPrototypeManager _prototypes;
    private readonly Robust.Shared.Map.IMapManager _maps;
    private readonly SpriteSystem _sprites;
    private readonly SharedTransformSystem _transforms;
    private readonly SharedMapSystem _tiles;
    private readonly TurfSystem _turf;
    private readonly EntityLookupSystem _lookup;

    // These callbacks run several times per frame. Bind them once per overlay.
    private readonly Action _paintWorld;
    private readonly Action _paintFloor;
    private readonly Action _paintCasters;
    private readonly Action _paintReceivers;
    private readonly Action _blurHorizontal;
    private readonly Action _blurVertical;

    // State shared by the synchronous drawing callbacks for one viewport.
    private TgAoRenderTargets _targets = default!;
    private DrawingHandleWorld _handle = default!;
    private ShaderInstance _coverage = default!;
    private ShaderInstance _clear = default!;
    private Matrix3x2 _projection;
    private Angle _rotation;
    private Vector2 _scale;
    private Vector2 _step;
    private TgAoTuning _tuning;
    private Box2Rotated _bounds;
    private MapId _map;
    private List<Box2>? _areas;
    private TgAoSpriteCollector.SurfaceLayer _layer = default!;

    /// <summary>
    /// Uses the overlay's collector so the surface passes can reuse the floor pass's sprite transforms.
    /// </summary>
    public TgAoRenderer(IEntityManager entities, IPrototypeManager prototypes, IClyde clyde,
        Robust.Shared.Map.IMapManager maps, TgAoSpriteCollector collector)
    {
        _prototypes = prototypes;
        _clyde = clyde;
        _maps = maps;
        _collector = collector;
        _sprites = entities.System<SpriteSystem>();
        _transforms = entities.System<SharedTransformSystem>();
        _tiles = entities.System<SharedMapSystem>();
        _turf = entities.System<TurfSystem>();
        _lookup = entities.System<EntityLookupSystem>();
        _paintWorld = PaintWorld;
        _paintFloor = PaintFloor;
        _paintCasters = PaintCasters;
        _paintReceivers = PaintReceivers;
        _blurHorizontal = BlurHorizontal;
        _blurVertical = BlurVertical;
    }

    /// <summary>
    /// Selects the viewport's targets and captures the projection and tuning used by all its passes.
    /// </summary>
    public void Begin(in OverlayDrawArgs args, TgAoTuning tuning)
    {
        var viewport = args.Viewport;
        var eye = viewport.Eye!;
        var size = viewport.RenderTarget.Size;
        _targets = _cache.GetForViewport(viewport, static _ => new TgAoRenderTargets());
        _targets.EnsureSize(_clyde, _prototypes, size);
        _coverage = _prototypes.Index(MaskShader).Instance();
        _clear = _prototypes.Index(ClearShader).Instance();
        _tuning = tuning;
        _rotation = eye.Rotation;
        _scale = eye.Scale * viewport.RenderScale;
        _step = _scale / (Vector2) size;
        _projection = _targets.Mask.GetWorldToLocalMatrix(eye, viewport.RenderScale);
        _map = args.MapId;
        _areas = null;
        Bind(args);
    }

    private void Bind(in OverlayDrawArgs args)
    {
        _handle = args.WorldHandle;
        _bounds = args.WorldBounds;
        _drawing.Target = _handle;
        _drawing.WorldToMask = _projection;
    }

    /// <summary>
    /// Paints floor casters and collects the same sprites for later surface passes in one traversal.
    /// </summary>
    public void DrawWorldMask()
    {
        _handle.RenderInRenderTarget(_targets.Mask, _paintWorld, Color.Transparent);
    }

    private void PaintWorld()
    {
        _handle.UseShader(_coverage);
        _collector.DrawOrdinary(this);
    }

    /// <summary>
    /// Restricts the blurred world mask to non-space tiles before entities draw.
    /// </summary>
    public void DrawFloor()
    {
        _handle.RenderInRenderTarget(_targets.Scratch, _paintFloor, Color.Transparent);
        Composite();
    }

    private void PaintFloor()
    {
        // Leave space transparent, including holes between moving grids.
        _handle.UseShader(_clear);
        _grids.Clear();
        _maps.FindGridsIntersecting(_map, _bounds, ref _grids);
        foreach (var (uid, grid) in _grids)
        {
            _handle.SetTransform(_transforms.GetWorldMatrix(uid) * _projection);
            var enumerator = _tiles.GetTilesEnumerator(uid, grid, _bounds);
            while (enumerator.MoveNext(out var tile))
            {
                if (!_turf.IsSpace(tile))
                    _handle.DrawRect(_lookup.GetLocalBounds(tile, grid.TileSize), Color.White);
            }
        }
    }

    /// <summary>
    /// Composites shadows over the receivers before their casters draw. Foreground sprites
    /// cover the result naturally, so the mask needs no foreground cutout.
    /// </summary>
    public void DrawSurface(in OverlayDrawArgs args, TgAoSpriteCollector.SurfaceLayer layer)
    {
        if (!_regions.Prepare(layer, _sprites, _projection, _rotation, _scale, _targets.Mask.Size, _tuning))
            return;

        Bind(args);
        _areas = _regions.Areas;
        _layer = layer;
        _handle.RenderInRenderTarget(_targets.Mask, _paintCasters, Color.Transparent);
        Blur();
        _handle.RenderInRenderTarget(_targets.Scratch, _paintReceivers, Color.Transparent);
        Composite();
    }

    private void PaintCasters()
    {
        _handle.UseShader(_coverage);
        foreach (var caster in _layer.Casters)
            DrawSprite(caster);
    }

    private void PaintReceivers()
    {
        _handle.UseShader(_coverage);
        foreach (var receiver in _layer.Receivers)
            DrawSprite(receiver);
    }

    /// <summary>
    /// Releases cached render resources for all viewports using this overlay.
    /// </summary>
    public void Dispose()
    {
        _drawing.Dispose();
        _cache.Dispose();
    }
}
