using Robust.Client.Graphics;
using Robust.Shared.Enums;
using Robust.Shared.Prototypes;
using Depth = Content.Shared.DrawDepth.DrawDepth;

namespace Content.Client._QB.Lighting;

/// <summary>
/// Draw floor shadows above floor tiles and carpets. Clyde calls each surface overlay after its
/// receivers have drawn and before the sprites casting shadows onto them.
/// All four passes share one collection of sprites for the current viewport.
/// </summary>
public sealed class TgAmbientOcclusionOverlay : Overlay
{
    [Dependency] private readonly IClyde _clyde = default!;
    [Dependency] private readonly Robust.Shared.Map.IMapManager _maps = default!;
    [Dependency] private readonly IEntityManager _entities = default!;
    [Dependency] private readonly IPrototypeManager _prototypes = default!;

    private readonly TgAmbientOcclusionSystem _system;
    private readonly TgAoSpriteCollector _collector;
    private readonly TgAoRenderer _renderer;
    private IClydeViewport? _pendingViewport;

    public override OverlaySpace Space => OverlaySpace.WorldSpaceEntities;
    internal Overlay Tabletops { get; }
    internal Overlay RaisedSurfaces { get; }
    internal Overlay ItemSurfaces { get; }

    /// <summary>
    /// Creates the surface overlays without registering them. The AO system registers all four together.
    /// </summary>
    public TgAmbientOcclusionOverlay()
    {
        IoCManager.InjectDependencies(this);
        _system = _entities.System<TgAmbientOcclusionSystem>();
        _collector = new TgAoSpriteCollector(_entities);
        _renderer = new TgAoRenderer(_entities, _prototypes, _clyde, _maps, _collector);
        // Clyde draws overlays before sprites at the same depth. Carpets use FloorTiles.
        ZIndex = (int) Depth.FloorObjects;
        Tabletops = new TabletopOverlay(this);
        RaisedSurfaces = new RaisedSurfaceOverlay(this);
        ItemSurfaces = new ItemSurfaceOverlay(this);
    }

    protected override void Draw(in OverlayDrawArgs args)
    {
        _pendingViewport = null;
        var viewport = args.Viewport;
        if (viewport.Eye is not { } eye || eye.Position.MapId != args.MapId)
            return;

        _collector.Query(args, eye.Rotation);
        _renderer.Begin(args, _system.Tuning);
        _renderer.DrawWorldMask();
        _renderer.Blur();
        _renderer.DrawFloor();
        if (_collector.HasSurfaces)
            _pendingViewport = viewport;
    }

    /// <summary>
    /// Uses the floor pass's candidates only for the viewport that collected them.
    /// The final callback consumes the pending viewport even if its layer has no shadows.
    /// </summary>
    private void DrawSurfaces(in OverlayDrawArgs args, Depth stage)
    {
        if (_pendingViewport != args.Viewport || args.Viewport.Eye == null)
            return;
        if (stage == Depth.BelowMobs)
            _pendingViewport = null;

        var layer = stage switch
        {
            Depth.SmallObjects => _collector.Objects,
            Depth.Items => _collector.Raised,
            _ => _collector.Items,
        };
        if (layer.HasShadows)
            _renderer.DrawSurface(args, layer);
    }

    // Clyde registers overlays by concrete type and draws each before the first sprite
    // at its depth. Three distinct types keep all three callbacks registered together.
    /// <summary>Draws surface shadows before the first sprite at the configured depth.</summary>
    private abstract class SurfaceOverlay : Overlay
    {
        private readonly TgAmbientOcclusionOverlay _owner;
        private readonly Depth _stage;
        public override OverlaySpace Space => OverlaySpace.WorldSpaceEntities;

        protected SurfaceOverlay(TgAmbientOcclusionOverlay owner, Depth stage)
        {
            _owner = owner;
            _stage = stage;
            ZIndex = (int) stage;
        }

        protected override void Draw(in OverlayDrawArgs args) => _owner.DrawSurfaces(args, _stage);
    }

    /// <summary>
    /// Shades wall tops and objects before small objects draw.
    /// </summary>
    private sealed class TabletopOverlay(TgAmbientOcclusionOverlay owner) : SurfaceOverlay(owner, Depth.SmallObjects);
    /// <summary>
    /// Shades small objects, wall-mounted items and large objects before items draw.
    /// </summary>
    private sealed class RaisedSurfaceOverlay(TgAmbientOcclusionOverlay owner) : SurfaceOverlay(owner, Depth.Items);
    /// <summary>
    /// Shades items with mob silhouettes at the final surface callback.
    /// </summary>
    private sealed class ItemSurfaceOverlay(TgAmbientOcclusionOverlay owner) : SurfaceOverlay(owner, Depth.BelowMobs);

    protected override void DisposeBehavior()
    {
        ItemSurfaces.Dispose();
        RaisedSurfaces.Dispose();
        Tabletops.Dispose();
        _renderer.Dispose();
        base.DisposeBehavior();
    }
}
