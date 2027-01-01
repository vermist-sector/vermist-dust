using Robust.Shared.GameStates;

namespace Content.Shared._VDS.Abilities.Mote.Components;
/// <summary>
/// Component for an action to toggle space immunity
/// </summary>
[RegisterComponent]
[NetworkedComponent]
public sealed partial class SpaceImmunityToggleActionComponent : Component
{
    [DataField]
    public EntityUid? Action;

    [DataField]
    public string? ActionId = "SpaceImmunityToggleAction";

    [DataField]
    public bool Toggled = false;
}
