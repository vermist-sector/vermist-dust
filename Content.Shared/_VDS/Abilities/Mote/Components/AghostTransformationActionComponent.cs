using Content.Shared.Actions;
using Content.Shared.Polymorph;
using Robust.Shared.GameStates;
using Robust.Shared.Prototypes;

namespace Content.Shared._VDS.Abilities.Mote.Components;

[RegisterComponent]
[NetworkedComponent]
public sealed partial class AghostTransformationActionComponent : Component
{
    [DataField]
    public EntityUid? Action;

    [DataField]
    public EntityUid? RevertAction;

    [DataField]
    public string? ActionId = "AghostTransformationAction";

    [DataField]
    public string? RevertActionId = "ActionRevertAghostPolymorph";

    [DataField]
    public ProtoId<PolymorphPrototype> AghostProtoid = "AdminObserver";


}
