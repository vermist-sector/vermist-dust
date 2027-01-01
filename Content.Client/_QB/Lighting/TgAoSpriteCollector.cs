using System.Numerics;
using Content.Shared.Stealth.Components;
using Robust.Client.ComponentTrees;
using Robust.Client.GameObjects;
using Robust.Client.Graphics;
using Depth = Content.Shared.DrawDepth.DrawDepth;

namespace Content.Client._QB.Lighting;

/// <summary>A sprite and its world transform shared across mask passes for one viewport.</summary>
internal readonly record struct MaskEntry(EntityUid Uid, SpriteComponent Sprite, Vector2 Position, Angle Rotation);

/// <summary>
/// Each pass shades sprites already drawn using silhouettes from higher draw depths.
/// The masks decide which pixels overlap, even when sprites cross tile boundaries.
/// </summary>
internal sealed class TgAoSpriteCollector
{
    private readonly SpriteTreeSystem _tree;
    private readonly SharedTransformSystem _transforms;
    private readonly EntityQuery<StealthComponent> _stealth;
    private readonly EntityQuery<MetaDataComponent> _metadata;
    private readonly List<Entity<SpriteComponent, TransformComponent>> _candidates = new();

    /// <summary>Groups the two sprite masks used by one surface shadow pass.</summary>
    internal sealed class SurfaceLayer
    {
        /// <summary>Already drawn sprites whose silhouettes limit where shadows appear.</summary>
        public readonly List<MaskEntry> Receivers = new();

        /// <summary>Sprites at higher draw depths that cast shadows onto the receivers.</summary>
        public readonly List<MaskEntry> Casters = new();
        public bool HasShadows => Receivers.Count > 0 && Casters.Count > 0;

        /// <summary>
        /// Discards the previous viewport's casters and receivers while retaining list capacity.
        /// </summary>
        public void Clear()
        {
            Receivers.Clear();
            Casters.Clear();
        }
    }

    /// <summary>Shadows on wall tops and objects before small objects draw.</summary>
    public readonly SurfaceLayer Objects = new();

    /// <summary>Shadows on raised surfaces before items draw.</summary>
    public readonly SurfaceLayer Raised = new();

    /// <summary>Shadows cast onto items by sprites drawn above them.</summary>
    public readonly SurfaceLayer Items = new();
    public bool HasSurfaces => Objects.HasShadows || Raised.HasShadows || Items.HasShadows;

    /// <summary>
    /// Creates reusable candidate lists for successive viewport queries.
    /// </summary>
    public TgAoSpriteCollector(IEntityManager entities)
    {
        _tree = entities.System<SpriteTreeSystem>();
        _transforms = entities.System<SharedTransformSystem>();
        _stealth = entities.GetEntityQuery<StealthComponent>();
        _metadata = entities.GetEntityQuery<MetaDataComponent>();
    }

    /// <summary>
    /// Queries the sprite tree once per viewport, including off-screen sprites whose shadows can
    /// reach the view. A rotated camera needs a wider margin.
    /// </summary>
    public void Query(in OverlayDrawArgs args, Angle rotation)
    {
        Objects.Clear();
        Raised.Clear();
        Items.Clear();
        _candidates.Clear();

        // Include adjacent tiles for overhangs. The sprite tree assumes zero camera rotation.
        var area = args.WorldAABB.Enlarged(rotation == Angle.Zero ? 1f : 2f);
        _tree.QueryAabb(_candidates, args.MapId, area);
    }

    /// <summary>
    /// Applies the same sprite eligibility checks to floor and surface shadows.
    /// </summary>
    /// <remarks>
    /// The mask omits wall clipping to avoid projecting occluder edges every frame.
    /// A shadow can cross a wall even when its caster is hidden.
    /// </remarks>
    public void DrawOrdinary(TgAoRenderer renderer)
    {
        foreach (var (uid, sprite, transform) in _candidates)
        {
            if (!sprite.AddToTree || !sprite.Visible || sprite.PostShader != null || sprite.Color.A <= 0f ||
                sprite.DrawDepth < (int) Depth.DeadMobs || sprite.DrawDepth >= (int) Depth.Effects ||
                _stealth.TryComp(uid, out var stealth) && stealth.Enabled ||
                !_metadata.TryComp(uid, out var metadata) || metadata.VisibilityMask != 1)
                continue;

            // Contained or attached sprites must not leak their silhouettes into the world.
            if (transform.ParentUid != transform.GridUid && transform.ParentUid != transform.MapUid)
                continue;

            var (position, rotation) = _transforms.GetWorldPositionRotation(transform);
            var entry = new MaskEntry(uid, sprite, position, rotation);
            renderer.DrawSprite(entry);
            CollectSurface(entry);
        }
    }

    /// <summary>
    /// A sprite can receive in one group and cast onto several earlier groups.
    /// Sprites in the same group never shadow each other.
    /// </summary>
    private void CollectSurface(in MaskEntry entry)
    {
        // A sprite receives in one pass and casts only in earlier passes. For example,
        // a grinder casts onto a counter and can itself receive a shadow from an item.
        switch ((Depth) entry.Sprite.DrawDepth)
        {
            case Depth.WallTops:
            case Depth.Objects:
                Objects.Receivers.Add(entry);
                break;
            case Depth.SmallObjects:
            case Depth.WallMountedItems:
            case Depth.LargeObjects:
                Objects.Casters.Add(entry);
                Raised.Receivers.Add(entry);
                break;
            case Depth.Items:
                Objects.Casters.Add(entry);
                Raised.Casters.Add(entry);
                Items.Receivers.Add(entry);
                break;
            case Depth.Mobs:
                Objects.Casters.Add(entry);
                Raised.Casters.Add(entry);
                Items.Casters.Add(entry);
                break;
        }
    }
}
