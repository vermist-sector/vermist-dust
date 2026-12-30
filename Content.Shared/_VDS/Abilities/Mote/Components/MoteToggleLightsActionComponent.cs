using Robust.Shared.GameStates;

namespace Content.Shared._VDS.Abilities.Mote.Components;
/// <summary>
/// Component for an action to toggle surrounding lights
/// </summary>
[RegisterComponent]
[NetworkedComponent]
public sealed partial class MoteToggleLightsActionComponent : Component
{
    [DataField]
    public EntityUid? Action;

    [DataField]
    public string? ActionId = "MoteToggleLightsAction";
}
