using Content.Shared.CCVar;
using Robust.Client.Graphics;
using Robust.Shared.Configuration;

namespace Content.Client._QB.Lighting;

/// <summary>Ambient occlusion modes available in the graphics settings.</summary>
internal enum AmbientOcclusionStyle { TGStation, Wizden, None }

/// <summary>
/// Coordinates native ambient occlusion and the opt-in TGStation sprite shadows.
/// </summary>
public sealed class TgAmbientOcclusionSystem : EntitySystem
{
    [Dependency] private readonly IOverlayManager _overlays = default!;
    [Dependency] private readonly IConfigurationManager _config = default!;
    [Dependency] private readonly Content.Client.Light.EntitySystems.PlanetLightSystem _lighting = default!;
    private TgAmbientOcclusionOverlay? _overlay;
    internal TgAoTuning Tuning { get; private set; }

#if DEVELOPMENT
    internal bool TuningEnabled => _config.GetCVar(CCVars.TgAmbientOcclusionTuning);

    private void OnTuningChanged(bool enabled)
    {
        if (!enabled)
            Tuning = TgAoTuning.Read(_config);
    }

    internal bool TryTune(string[] args)
    {
        if (!TuningEnabled)
            return false;

        if (args is ["reset"])
        {
            Tuning = TgAoTuning.Read(_config);
            return true;
        }
        if (Tuning.Change(args) is not { } next)
            return false;

        Tuning = next;
        return true;
    }
#endif

    /// <summary>
    /// Applies the saved AO preferences and subscribes to renderer and tuning changes.
    /// </summary>
    public override void Initialize()
    {
        base.Initialize();
        _config.OnValueChanged(CCVars.TgAoOpacity, ReloadTuning, true);
        _config.OnValueChanged(CCVars.TgAoSoftness, ReloadTuning);
        _config.OnValueChanged(CCVars.TgAoContact, ReloadTuning);
        _config.OnValueChanged(CCVars.TgAoOffset, ReloadTuning);
#if DEVELOPMENT
        _config.OnValueChanged(CCVars.TgAmbientOcclusionTuning, OnTuningChanged);
#endif
        _config.OnValueChanged(CCVars.AmbientOcclusion, OnStyleChanged, true);
    }

    private void ReloadTuning<T>(T _) => Tuning = TgAoTuning.Read(_config);

    /// <summary>
    /// Normalize legacy settings for the dropdown and disable the outgoing renderer first.
    /// </summary>
    private void OnStyleChanged(string value)
    {
        if (bool.TryParse(value, out var enabled))
            value = enabled ? nameof(AmbientOcclusionStyle.Wizden) : nameof(AmbientOcclusionStyle.None);

        if (!Enum.TryParse<AmbientOcclusionStyle>(value, true, out var style) || !Enum.IsDefined(style))
            style = AmbientOcclusionStyle.Wizden;

        if (_config.GetCVar(CCVars.AmbientOcclusion) != style.ToString())
            _config.SetCVar(CCVars.AmbientOcclusion, style.ToString());

        if (style != AmbientOcclusionStyle.Wizden)
            _lighting.AmbientOcclusion = false;
        SetEnabled(style == AmbientOcclusionStyle.TGStation);
        if (style == AmbientOcclusionStyle.Wizden)
            _lighting.AmbientOcclusion = true;
    }

    /// <summary>
    /// Unsubscribes from configuration changes and removes both styles' overlays.
    /// </summary>
    public override void Shutdown()
    {
#if DEVELOPMENT
        _config.UnsubValueChanged(CCVars.TgAmbientOcclusionTuning, OnTuningChanged);
#endif
        _config.UnsubValueChanged(CCVars.TgAoOpacity, ReloadTuning);
        _config.UnsubValueChanged(CCVars.TgAoSoftness, ReloadTuning);
        _config.UnsubValueChanged(CCVars.TgAoContact, ReloadTuning);
        _config.UnsubValueChanged(CCVars.TgAoOffset, ReloadTuning);
        _config.UnsubValueChanged(CCVars.AmbientOcclusion, OnStyleChanged);
        _lighting.AmbientOcclusion = false;
        SetEnabled(false);
        base.Shutdown();
    }

    private void SetEnabled(bool enabled)
    {
        if (enabled && _overlay == null)
        {
            _overlay = new TgAmbientOcclusionOverlay();
            _overlays.AddOverlay(_overlay);
            _overlays.AddOverlay(_overlay.Tabletops);
            _overlays.AddOverlay(_overlay.RaisedSurfaces);
            _overlays.AddOverlay(_overlay.ItemSurfaces);
        }
        else if (!enabled && _overlay != null)
        {
            _overlays.RemoveOverlay(_overlay.ItemSurfaces);
            _overlays.RemoveOverlay(_overlay.RaisedSurfaces);
            _overlays.RemoveOverlay(_overlay.Tabletops);
            _overlays.RemoveOverlay(_overlay);
            _overlay.Dispose();
            _overlay = null;
        }
    }
}
