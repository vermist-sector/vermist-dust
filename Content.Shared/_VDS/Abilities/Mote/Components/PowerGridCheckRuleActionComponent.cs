using Robust.Shared.GameStates;

namespace Content.Shared._VDS.Abilities.Mote.Components;
/// <summary>
/// Component for an action that causes the powergridcheckrule to be ran
/// </summary>
[RegisterComponent]
[NetworkedComponent]
public sealed partial class PowerGridCheckRuleActionComponent : Component
{
    [DataField]
    public EntityUid? Action;

    [DataField]
    public string? ActionId = "AddPowerGridCheckAction";
}
