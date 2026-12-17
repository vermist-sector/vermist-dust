using Content.Shared.Actions;
using Robust.Shared.GameStates;

namespace Content.Shared._VDS.Abilities.Mote.Components;
[RegisterComponent]
[NetworkedComponent]
public sealed partial class InvulnActionComponent : Component
{
    [DataField]
    public EntityUid? Action;

    [DataField]
    public string? ActionId = "InvulnAction";
}
