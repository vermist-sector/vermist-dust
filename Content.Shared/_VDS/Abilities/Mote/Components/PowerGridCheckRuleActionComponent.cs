using Robust.Shared.GameStates;

namespace Content.Shared._VDS.Abilities.Mote.Components;

[RegisterComponent]
[NetworkedComponent]
public sealed partial class PowerGridCheckRuleActionComponent : Component
{
    [DataField]
    public EntityUid? Action;

    [DataField]
    public string? ActionId = "AddPowerGridCheckAction";
}
