using System.Numerics;
using Robust.Client.GameObjects;

namespace Content.Client._QB.Lighting;

/// <summary>
/// Limit the costly blur to rectangles around shadows. A rectangle may include empty
/// space, but rectangles must never overlap or the overlap would be darkened twice.
/// Region bounds are in mask pixels. The blur radius and shadow offset start in sprite pixels.
/// </summary>
internal sealed class TgAoRegions
{
    /// <summary>Maximum number of separate blur regions per surface pass.</summary>
    private const int Budget = 8;

    /// <summary>Extra mask pixels reserved for texture filtering, independent of sprite scale.</summary>
    private const float FilterMargin = 2f;

    private readonly List<Box2> _blur = new(Budget + 1);
    private readonly List<Box2> _receivers = new();
    private Matrix3x2 _projection;
    private Box2 _screen;
    private Angle _rotation;
    private SpriteSystem _sprites = default!;

    /// <summary>
    /// After a successful <see cref="Prepare"/>, contains disjoint mask regions or
    /// <see langword="null"/> for the full viewport. The next call reuses the list.
    /// </summary>
    public List<Box2>? Areas { get; private set; }

    /// <summary>
    /// Computes blur regions for one surface pass and filters the layer's caster and receiver
    /// lists in place. A skipped pass can still leave the lists modified.
    /// </summary>
    /// <returns>False if the surface pass can be skipped.</returns>
    public bool Prepare(TgAoSpriteCollector.SurfaceLayer layer, SpriteSystem sprites, Matrix3x2 projection,
        Angle rotation, Vector2 scale, Vector2i size, TgAoTuning tuning)
    {
        Areas = null;
        _sprites = sprites;
        _projection = projection;
        _rotation = rotation;
        _screen = new Box2(Vector2.Zero, (Vector2) size);
        _blur.Clear();
        _receivers.Clear();
        foreach (var receiver in layer.Receivers)
            _receivers.Add(PixelBounds(receiver));

        // Comparing every caster with every receiver stays linear when either list is bounded.
        // Otherwise keep extra casters and test receivers against the merged regions below.
        var casters = layer.Casters;
        var kept = 0;
        for (var i = 0; i < casters.Count; i++)
        {
            var region = SurfaceRegion(PixelBounds(casters[i]), scale, size, tuning.Softness, tuning.Offset);
            if (Math.Min(casters.Count, _receivers.Count) <= Budget && !IntersectsAny(region, _receivers))
                continue;

            casters[kept++] = casters[i];
            AddSurfaceRegion(_blur, region);
            if (_blur.Count > Budget)
                MergeCheapestPair(_blur);
        }

        casters.RemoveRange(kept, casters.Count - kept);
        if (_blur.Count == 0)
            return false;
        if (_blur[0] == _screen)
            return true;

        Areas = _blur;
        var receivers = layer.Receivers;
        kept = 0;
        for (var i = 0; i < receivers.Count; i++)
        {
            if (IntersectsAny(_receivers[i], _blur))
                receivers[kept++] = receivers[i];
        }
        receivers.RemoveRange(kept, receivers.Count - kept);
        return kept > 0;
    }

    private Box2 PixelBounds(in MaskEntry entry)
    {
        var bounds = _sprites.CalculateBounds((entry.Uid, entry.Sprite), entry.Position, entry.Rotation, _rotation);
        var pixels = (bounds.Transform * _projection).TransformBox(bounds.Box);
        // Unknown bounds must never hide a shadow.
        return pixels.Width > 0 && pixels.Height > 0 && float.IsFinite(pixels.Width + pixels.Height)
            ? pixels : _screen;
    }

    private static bool IntersectsAny(Box2 bounds, List<Box2> areas)
    {
        foreach (var area in areas)
        {
            if (area.Intersects(bounds))
                return true;
        }
        return false;
    }

    /// <summary>
    /// Expands caster bounds to cover the displaced blur, rounds outward to whole mask pixels
    /// and clips to the viewport. A fully clipped region has zero width or height.
    /// </summary>
    internal static Box2 SurfaceRegion(Box2 casters, Vector2 scale, Vector2i size, float softness, float offset)
    {
        // The radius must reach the outermost sample in tg_ao_gaussian.swsl to avoid seams.
        // Pad both vertical edges so either offset direction fits before clipping.
        var radius = 12f * softness;
        var pad = new Vector2(radius, radius + MathF.Abs(offset)) * scale + new Vector2(FilterMargin);
        var min = casters.BottomLeft - pad;
        var max = casters.TopRight + pad;
        return new Box2(Math.Clamp(MathF.Floor(min.X), 0, size.X), Math.Clamp(MathF.Floor(min.Y), 0, size.Y),
            Math.Clamp(MathF.Ceiling(max.X), 0, size.X), Math.Clamp(MathF.Ceiling(max.Y), 0, size.Y));
    }

    /// <summary>
    /// Ignores empty regions and folds all intersections into one bounding box so each
    /// mask pixel is composited at most once. The caller enforces the region budget.
    /// </summary>
    internal static void AddSurfaceRegion(List<Box2> regions, Box2 area)
    {
        if (area.Width <= 0 || area.Height <= 0)
            return;

        for (var i = regions.Count - 1; i >= 0; i--)
        {
            if (!regions[i].Intersects(area))
                continue;
            area = area.Union(regions[i]);
            regions.RemoveAt(i);
            // The expanded box can now overlap an earlier rejected rectangle.
            i = regions.Count;
        }
        regions.Add(area);
    }

    /// <summary>
    /// Trades extra shaded pixels for fewer draws by merging the pair with the least added area.
    /// Reinsert the union because it can now cross a third rectangle.
    /// </summary>
    internal static void MergeCheapestPair(List<Box2> regions)
    {
        var first = 0;
        var second = 1;
        // Prepare merges as soon as the ninth region is added, limiting the search to 36 pairs.
        var best = float.PositiveInfinity;
        for (var i = 0; i < regions.Count; i++)
        {
            var a = regions[i];
            for (var j = i + 1; j < regions.Count; j++)
            {
                var b = regions[j];
                var union = a.Union(b);
                var cost = union.Width * union.Height - a.Width * a.Height - b.Width * b.Height;
                if (cost >= best)
                    continue;
                best = cost;
                first = i;
                second = j;
            }
        }

        var merged = regions[first].Union(regions[second]);
        regions.RemoveAt(second);
        regions.RemoveAt(first);
        AddSurfaceRegion(regions, merged);
    }
}
