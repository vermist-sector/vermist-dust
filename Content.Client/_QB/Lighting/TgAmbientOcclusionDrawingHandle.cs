using System.Numerics;
using Robust.Client.Graphics;
using Robust.Shared.Graphics;

namespace Content.Client._QB.Lighting;

/// <summary>
/// SpriteSystem supplies a world transform for each layer. Apply the same world-to-mask
/// projection to every quad without changing Clyde's (the rendering backend) projection or replaying layer shaders.
/// </summary>
internal sealed class TgAmbientOcclusionDrawingHandle() : DrawingHandleWorld(Texture.White)
{
    /// <summary>The drawing handle that receives the projected mask geometry.</summary>
    public DrawingHandleWorld Target = default!;

    /// <summary>Maps world coordinates to pixels in the current mask.</summary>
    public Matrix3x2 WorldToMask;
    private Matrix3x2 _model;

    /// <summary>
    /// Projects the layer transform into mask pixels without changing the viewport projection.
    /// </summary>
    public override void SetTransform(in Matrix3x2 matrix)
    {
        _model = matrix;
        Target.SetTransform(matrix * WorldToMask);
    }

    /// <summary>
    /// Returns the layer transform before the world-to-mask projection.
    /// </summary>
    public override Matrix3x2 GetTransform() => _model;

    internal static Color Coverage(Color? modulate)
    {
        var color = modulate ?? Color.White;
        // SpriteSystem encodes unshaded layers as -1 - RGBA.
        var alpha = color.R < 0 ? -1f - color.A : color.A;
        return Color.White.WithAlpha(Math.Clamp(alpha, 0f, 1f));
    }

    /// <inheritdoc/>
    public override void DrawTextureRectRegion(Texture texture, Box2 quad, Color? modulate = null, UIBox2? subRegion = null)
    {
        if (_layerShader == null)
            Target.DrawTextureRectRegion(texture, quad, Coverage(modulate), subRegion);
    }

    /// <inheritdoc/>
    public override void DrawTextureRectRegion(Texture texture, in Box2Rotated quad, Color? modulate = null, UIBox2? subRegion = null)
    {
        if (_layerShader == null)
            Target.DrawTextureRectRegion(texture, in quad, Coverage(modulate), subRegion);
    }

    /// <inheritdoc/>
    public override void DrawTexture(Texture texture, Vector2 position, Color? modulate = null)
    {
        if (_layerShader == null)
            Target.DrawTexture(texture, position, Coverage(modulate));
    }

    // SpriteSystem brackets a custom layer with UseShader(shader) and UseShader(null).
    // Leave the real coverage shader bound and discard only that layer's draws.
    private ShaderInstance? _layerShader;

    /// <inheritdoc/>
    public override ShaderInstance? GetShader() => _layerShader;

    /// <inheritdoc/>
    public override void UseShader(ShaderInstance? shader) => _layerShader = shader;

    // The AO mask only accepts sprite textures. DrawingHandleWorld requires the remaining overrides.
    /// <inheritdoc/>
    public override void RenderInRenderTarget(IRenderTarget target, Action a, Color? clearColor) => throw new NotSupportedException();
    /// <inheritdoc/>
    public override void DrawRect(Box2 rect, Color color, bool filled = true) => throw new NotSupportedException();
    /// <inheritdoc/>
    public override void DrawRect(in Box2Rotated rect, Color color, bool filled = true) => throw new NotSupportedException();
    /// <inheritdoc/>
    public override void DrawCircle(Vector2 position, float radius, Color color, bool filled = true) => throw new NotSupportedException();
    /// <inheritdoc/>
    public override void DrawLine(Vector2 from, Vector2 to, Color color) => throw new NotSupportedException();
    /// <inheritdoc/>
    public override void DrawPrimitives(DrawPrimitiveTopology topology, Texture texture,
        ReadOnlySpan<DrawVertexUV2DColor> vertices) => throw new NotSupportedException();
    /// <inheritdoc/>
    public override void DrawPrimitives(DrawPrimitiveTopology topology, Texture texture,
        ReadOnlySpan<ushort> indices, ReadOnlySpan<DrawVertexUV2DColor> vertices) => throw new NotSupportedException();
}
