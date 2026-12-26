using Robust.Shared.GameStates;

namespace Content.Shared._VDS.Abilities.Mote.Components;

[RegisterComponent]
[NetworkedComponent]
public sealed partial class MoteTempDisableLightsActionComponent : Component
{
    [DataField]
    public EntityUid? Action;

    [DataField]
    public string? ActionId = "MoteTempDisableLightsAction";

    [DataField]
    public TimeSpan Duration = TimeSpan.FromSeconds(5);
}
