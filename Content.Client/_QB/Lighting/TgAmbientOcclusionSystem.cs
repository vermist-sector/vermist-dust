using Content.Shared.CCVar;
using Robust.Client.Graphics;
using Robust.Shared.Configuration;

namespace Content.Client._QB.Lighting;

/// <summary>Ambient occlusion modes available in the graphics settings.</summary>
internal enum AmbientOcclusionStyle { TGStation, Wizden, None }

/// <summary>
/// Maps the two saved AO preferences to a single selection. TGStation takes precedence
/// when both are enabled.
/// </summary>
internal static class AmbientOcclusionSettings
{
    internal static AmbientOcclusionStyle Default =>
        Resolve(CCVars.TgAmbientOcclusion.DefaultValue, CCVars.AmbientOcclusion.DefaultValue);

    internal static AmbientOcclusionStyle Read(IConfigurationManager config) =>
        Resolve(config.GetCVar(CCVars.TgAmbientOcclusion), config.GetCVar(CCVars.AmbientOcclusion));

    private static AmbientOcclusionStyle Resolve(bool tgStation, bool wizden)
    {
        if (tgStation)
            return AmbientOcclusionStyle.TGStation;

        return wizden ? AmbientOcclusionStyle.Wizden : AmbientOcclusionStyle.None;
    }

    internal static void Save(IConfigurationManager config, AmbientOcclusionStyle style)
    {
        // Turn the outgoing style off before enabling the next one.
        if (style == AmbientOcclusionStyle.TGStation)
        {
            config.SetCVar(CCVars.AmbientOcclusion, false);
            config.SetCVar(CCVars.TgAmbientOcclusion, true);
            return;
        }

        config.SetCVar(CCVars.TgAmbientOcclusion, false);
        config.SetCVar(CCVars.AmbientOcclusion, style == AmbientOcclusionStyle.Wizden);
    }
}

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
        _config.OnValueChanged(CCVars.AmbientOcclusion, OnStyleChanged);
        _config.OnValueChanged(CCVars.TgAmbientOcclusion, OnStyleChanged, true);
    }

    private void ReloadTuning<T>(T _) => Tuning = TgAoTuning.Read(_config);

    /// <summary>
    /// TGStation takes precedence when both preferences are set. Disable the previous
    /// renderer first to avoid stacking shadows.
    /// </summary>
    private void OnStyleChanged(bool _)
    {
        var style = AmbientOcclusionSettings.Read(_config);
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
        _config.UnsubValueChanged(CCVars.TgAmbientOcclusion, OnStyleChanged);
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
