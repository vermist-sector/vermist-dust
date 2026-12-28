using System.Numerics;
using Robust.Client.Graphics;
using Robust.Shared.Graphics;

namespace Content.Client._QB.Lighting;

internal sealed partial class TgAoRenderer
{
    private static readonly Color Shadow = Color.FromHex("#04080F");

    /// <summary>
    /// Blurs the caster mask in two passes before the scratch texture is reused for receiver coverage.
    /// </summary>
    public void Blur()
    {
        // Two one-dimensional passes soften the edge without sampling a square of pixels.
        var step = _step * _tuning.Softness;
        _targets.Horizontal.SetParameter("contactStrength", _tuning.Contact);
        _targets.Vertical.SetParameter("contactStrength", _tuning.Contact);
        _targets.Horizontal.SetParameter("pixelStep", new Vector2(step.X, 0));
        _targets.Vertical.SetParameter("pixelStep", new Vector2(0, step.Y));
        _handle.RenderInRenderTarget(_targets.Scratch, _blurHorizontal, Color.Transparent);
        _handle.RenderInRenderTarget(_targets.Mask, _blurVertical, Color.Transparent);
    }

    private void BlurHorizontal()
    {
        _handle.SetTransform(_projection);
        _handle.UseShader(_targets.Horizontal);
        DrawRegions(_targets.Mask.Texture, Color.White);
    }

    private void BlurVertical()
    {
        _handle.SetTransform(_projection);
        _handle.UseShader(_targets.Vertical);
        DrawRegions(_targets.Scratch.Texture, Color.White);
    }

    // Show the blurred image only where a visible receiver was painted.
    private void Composite()
    {
        var shader = _targets.Composite;
        shader.SetParameter("receiver", _targets.Scratch.Texture);
        shader.SetParameter("offsetY", _tuning.Offset * _step.Y);
        var previousTransform = _handle.GetTransform();
        var previousShader = _handle.GetShader();
        try
        {
            _handle.SetTransform(Matrix3x2.Identity);
            _handle.UseShader(shader);
            DrawRegions(_targets.Mask.Texture, Shadow.WithAlpha(_tuning.Opacity));
        }
        finally
        {
            _handle.SetTransform(previousTransform);
            _handle.UseShader(previousShader);
        }
    }

    private void DrawRegions(Texture texture, Color color)
    {
        var rect = _bounds;
        if (_areas == null)
        {
            _handle.DrawTextureRect(texture, rect, color);
            return;
        }

        // Mask pixels start at the top left. Crop before rotating to preserve the pivot.
        var units = rect.Box.Size / (Vector2) texture.Size;
        var origin = rect.Box.TopLeft;
        foreach (var area in _areas)
        {
            rect.Box = new Box2(origin.X + area.Left * units.X, origin.Y - area.Top * units.Y,
                origin.X + area.Right * units.X, origin.Y - area.Bottom * units.Y);
            _handle.DrawTextureRectRegion(texture, rect, color, new UIBox2(area.BottomLeft, area.TopRight));
        }
    }
}
