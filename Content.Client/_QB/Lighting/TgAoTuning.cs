using System.Globalization;
using Content.Shared.CCVar;
using Robust.Client;
using Robust.Shared.Console;
using Robust.Shared.Configuration;

namespace Content.Client._QB.Lighting;

// Immutable settings shared by all depth passes for a viewport.
/// <summary>
/// Snapshot of the active TGStation shadow settings, including temporary overrides.
/// </summary>
internal readonly record struct TgAoTuning(float Opacity, float Softness, float Contact, float Offset)
{
    /// <summary>
    /// Out-of-range values fall back to the corresponding CVar default.
    /// </summary>
    internal static TgAoTuning Read(IConfigurationManager config)
    {
        var opacity = config.GetCVar(CCVars.TgAoOpacity);
        var softness = config.GetCVar(CCVars.TgAoSoftness);
        var contact = config.GetCVar(CCVars.TgAoContact);
        var offset = config.GetCVar(CCVars.TgAoOffset);

        return new TgAoTuning(
            opacity is >= 0 and <= 1 ? opacity : CCVars.TgAoOpacity.DefaultValue,
            softness is >= 0.5f and <= 2 ? softness : CCVars.TgAoSoftness.DefaultValue,
            contact is >= 0 and <= 1 ? contact : CCVars.TgAoContact.DefaultValue,
            offset is >= -8 and <= 8 ? offset : CCVars.TgAoOffset.DefaultValue);
    }

    internal bool IsValid => Opacity is >= 0 and <= 1 && Softness is >= 0.5f and <= 2 &&
                             Contact is >= 0 and <= 1 && Offset is >= -8 and <= 8;

#if DEVELOPMENT
    internal TgAoTuning? Change(string[] args)
    {
        if (args.Length != 2 || !float.TryParse(args[1], NumberStyles.Float, CultureInfo.InvariantCulture, out var value) ||
            !float.IsFinite(value))
            return null;

        TgAoTuning? candidate = args[0] switch
        {
            "opacity" => this with { Opacity = value },
            "softness" => this with { Softness = value },
            "contact" => this with { Contact = value },
            "offset" => this with { Offset = value },
            _ => null,
        };
        return candidate is { IsValid: true } ? candidate : null;
    }

#endif
}

#if DEVELOPMENT
/// <summary>Provides live previews of TGStation shadow settings in development builds.</summary>
internal sealed class TgAoCommand : IConsoleCommand
{
    public string Command => "qbao";
    public string Description => "Inspect or adjust TG ambient occlusion for this client session.";
    public string Help => "qbao [reset | opacity 0..1 | softness 0.5..2 | contact 0..1 | offset -8..8]";

    /// <summary>
    /// Inspects or overrides the current shadow settings without changing saved preferences.
    /// Resetting or disabling tuning restores the configured values.
    /// </summary>
    public void Execute(IConsoleShell shell, string argStr, string[] args)
    {
        // The main menu has no running entity systems.
        if (IoCManager.Resolve<IBaseClient>().RunLevel is not (ClientRunLevel.InGame or ClientRunLevel.SinglePlayerGame))
        {
            if (args.Length != 0)
            {
                shell.WriteError("Start a game before adjusting TG ambient occlusion.");
                return;
            }
            shell.WriteLine(TgAoTuning.Read(IoCManager.Resolve<IConfigurationManager>()).ToString());
            return;
        }

        var system = IoCManager.Resolve<IEntityManager>().System<TgAmbientOcclusionSystem>();
        if (args.Length != 0 && !system.TuningEnabled)
        {
            shell.WriteError("Live AO tuning is disabled. Set qb.ao.tuning to true in the client configuration.");
            return;
        }
        if (args.Length != 0 && !system.TryTune(args))
        {
            shell.WriteError(Help);
            return;
        }
        shell.WriteLine(system.Tuning.ToString());
    }
}
#endif
