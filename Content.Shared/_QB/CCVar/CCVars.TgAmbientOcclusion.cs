using Robust.Shared.Configuration;

namespace Content.Shared.CCVar;

public sealed partial class CCVars
{
    /// <summary>Opacity of TGStation shadows, from 0 to 1.</summary>
    public static readonly CVarDef<float> TgAoOpacity =
        CVarDef.Create("qb.ao.opacity", 0.85f, CVar.CLIENTONLY | CVar.ARCHIVE);

    /// <summary>Blur radius multiplier, from 0.5 to 2.</summary>
    public static readonly CVarDef<float> TgAoSoftness =
        CVarDef.Create("qb.ao.softness", 0.85f, CVar.CLIENTONLY | CVar.ARCHIVE);

    /// <summary>Strength of the contact shadow near the caster, from 0 to 1.</summary>
    public static readonly CVarDef<float> TgAoContact =
        CVarDef.Create("qb.ao.contact", 0.85f, CVar.CLIENTONLY | CVar.ARCHIVE);

    /// <summary>Vertical shadow displacement in sprite pixels, from -8 to 8.</summary>
    public static readonly CVarDef<float> TgAoOffset =
        CVarDef.Create("qb.ao.offset", 2f, CVar.CLIENTONLY | CVar.ARCHIVE);

    /// <summary>Allows temporary shadow overrides in development builds without changing saved values.</summary>
    public static readonly CVarDef<bool> TgAmbientOcclusionTuning =
        CVarDef.Create("qb.ao.tuning", false, CVar.CLIENTONLY | CVar.ARCHIVE);

    /// <summary>Enables TGStation shadows, which take precedence over native ambient occlusion.</summary>
    public static readonly CVarDef<bool> TgAmbientOcclusion =
        CVarDef.Create("graphics.tg_ambient_occlusion", false, CVar.CLIENTONLY | CVar.ARCHIVE);
}
