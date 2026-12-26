using Robust.Shared.GameStates;

namespace Content.Shared._VDS.Abilities.Mote.Components;

[RegisterComponent]
[NetworkedComponent]
public sealed partial class AghostTransformationRevertActionComponent : Component
{
    [DataField]
    public EntityUid? Action;

    [DataField]
    public string? ActionId = "ActionRevertAghostPolymorph";
}
