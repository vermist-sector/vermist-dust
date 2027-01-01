using Robust.Client.Graphics;
using Robust.Shared.Graphics;
using Robust.Shared.Prototypes;

namespace Content.Client._QB.Lighting;

/// <summary>
/// Owns the mask, scratch texture and shader instances shared by all AO passes for one viewport.
/// </summary>
internal sealed class TgAoRenderTargets : IDisposable
{
    private static readonly ProtoId<ShaderPrototype> CompositeShader = "QBTgAoComposite";
    private static readonly ProtoId<ShaderPrototype> GaussianShader = "QBTgAoGaussian";

    public IRenderTexture Mask { get; private set; } = default!;
    public IRenderTexture Scratch { get; private set; } = default!;
    public ShaderInstance Composite { get; private set; } = default!;
    public ShaderInstance Horizontal { get; private set; } = default!;
    public ShaderInstance Vertical { get; private set; } = default!;

    /// <summary>
    /// Recreates both textures and their shader instances when the viewport's pixel size changes.
    /// </summary>
    public void EnsureSize(IClyde clyde, IPrototypeManager prototypes, Vector2i size)
    {
        if (Mask?.Texture.Size == size && Scratch != null)
            return;

        Dispose();
        var format = new RenderTargetFormatParameters(RenderTargetColorFormat.Rgba8Srgb);
        Mask = clyde.CreateRenderTarget(size, format, name: "qb-tg-mask");
        Scratch = clyde.CreateRenderTarget(size, format, name: "qb-tg-blur");
        Composite = prototypes.Index(CompositeShader).InstanceUnique();
        var blur = prototypes.Index(GaussianShader);
        Horizontal = blur.InstanceUnique();
        Vertical = blur.InstanceUnique();
    }

    /// <summary>
    /// Releases this viewport's shader instances and both intermediate textures.
    /// </summary>
    public void Dispose()
    {
        Horizontal?.Dispose();
        Vertical?.Dispose();
        Composite?.Dispose();
        Mask?.Dispose();
        Scratch?.Dispose();
        Horizontal = Vertical = Composite = null!;
        Mask = Scratch = null!;
    }
}
