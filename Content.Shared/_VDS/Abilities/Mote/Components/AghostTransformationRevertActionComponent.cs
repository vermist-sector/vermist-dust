using Robust.Shared.GameStates;

namespace Content.Shared._VDS.Abilities.Mote.Components;
/// <summary>
/// Action to quickly polymorph back into the original entity.
/// </summary>
[RegisterComponent]
[NetworkedComponent]
public sealed partial class AghostTransformationRevertActionComponent : Component
{
    [DataField]
    public EntityUid? Action;

    [DataField]
    public string? ActionId = "ActionRevertAghostPolymorph";
}
