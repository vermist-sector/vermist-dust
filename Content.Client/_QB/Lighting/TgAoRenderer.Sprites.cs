using System.Numerics;
using Robust.Client.GameObjects;
using Robust.Client.Graphics;
using Robust.Client.Utility;
using Robust.Shared.Enums;
using Robust.Shared.Graphics.RSI;

namespace Content.Client._QB.Lighting;

internal sealed partial class TgAoRenderer
{
    private readonly TgAmbientOcclusionDrawingHandle _drawing = new();
    private readonly List<SpriteComponent.Layer> _ordinaryLayers = new();

    internal static bool Casts(SpriteComponent.Layer layer) =>
        layer.Visible && !layer.Blank && layer.Color.A > 0 && layer.Shader == null && layer.CopyToShaderParameters == null;

    /// <summary>
    /// Draw only the sprite's silhouette. Most objects have a single layer and can
    /// use the standard renderer directly. Characters may also have shader inputs
    /// which must never be copied into the shadow or modify the real sprite.
    /// </summary>
    internal void DrawSprite(in MaskEntry entry)
    {
        var sprite = entry.Sprite;
        // AllLayers exposes the existing list. Index it directly to avoid repeated entity lookups.
        var count = System.Linq.Enumerable.Count(sprite.AllLayers);
        if (count == 1)
        {
            if (Casts((SpriteComponent.Layer) sprite[0]))
                _sprites.RenderSprite((entry.Uid, sprite), _drawing, _rotation, entry.Rotation, entry.Position);
            return;
        }

        var copiesParameters = false;
        _ordinaryLayers.Clear();
        for (var i = 0; i < count; i++)
        {
            var layer = (SpriteComponent.Layer) sprite[i];
            if (!layer.Visible || layer.Blank)
                continue;
            if (layer.CopyToShaderParameters != null)
                copiesParameters = true;
            else if (layer.Color.A > 0 && layer.Shader == null)
                _ordinaryLayers.Add(layer);
        }
        if (_ordinaryLayers.Count == 0)
            return;
        if (copiesParameters)
            DrawOrdinaryLayers(sprite, _rotation, entry.Rotation, entry.Position);
        else
            _sprites.RenderSprite((entry.Uid, sprite), _drawing, _rotation, entry.Rotation, entry.Position);
        _ordinaryLayers.Clear();
    }

    // The standard renderer copies shader parameters before our drawing handle sees the
    // layer. For these sprites reproduce its frame selection using only ordinary artwork.
    private void DrawOrdinaryLayers(SpriteComponent sprite, Angle eye, Angle world, Vector2 position)
    {
        var angle = (world + eye).Reduced().FlipPositive();
        var snapped = world - angle.RoundToCardinalAngle();
        var rotation = sprite.NoRotation ? -eye : sprite.SnapCardinals ? snapped : world;
        var matrix = sprite.LocalMatrix * Matrix3Helpers.CreateTransform(position, rotation);
        foreach (var layer in _ordinaryLayers)
        {
            var transform = matrix;
            if (sprite.GranularLayersRendering && layer.RenderingStrategy != LayerRenderingStrategy.UseSpriteStrategy)
            {
                var turn = layer.RenderingStrategy switch
                {
                    LayerRenderingStrategy.NoRotation => -eye,
                    LayerRenderingStrategy.SnapToCardinals => snapped,
                    _ => world,
                };
                transform = sprite.LocalMatrix * Matrix3Helpers.CreateTransform(position, turn);
            }

            // Direction overrides select the texture only. The matrix uses the apparent facing.
            var state = layer.ActualState;
            var dir = state == null ? RsiDirection.South : SpriteComponent.Layer.GetDirection(state.RsiDirections, angle);
            layer.GetLayerDrawMatrix(dir, out var local);
            if (sprite.EnableDirectionOverride && state != null)
                dir = sprite.DirectionOverride.Convert(state.RsiDirections);
            var texture = state?.GetFrame(dir.OffsetRsiDir(layer.DirOffset), layer.AnimationFrame) ?? layer.Texture;
            if (texture == null)
                continue;
            var size = texture.Size / (float) EyeManager.PixelsPerMeter;
            _drawing.SetTransform(local * transform);
            _drawing.DrawTextureRectRegion(texture, Box2.FromDimensions(size / -2, size), sprite.Color * layer.Color);
        }
    }
}
