using Content.Shared.Actions;
using Content.Shared.Polymorph;
using Robust.Shared.GameStates;
using Robust.Shared.Prototypes;

namespace Content.Shared._VDS.Abilities.Mote.Components;

/// <summary>
/// Component for the action used to quickly polymorph into aghost.
/// Not like ghosting as the entity is turned into an aghost, instead of the mind being ejected into one.
/// used for teleporting like actions
/// </summary>
[RegisterComponent]
[NetworkedComponent]
public sealed partial class AghostTransformationActionComponent : Component
{
    [DataField]
    public EntityUid? Action;

    [DataField]
    public string? ActionId = "AghostTransformationAction";

    [DataField]
    public ProtoId<PolymorphPrototype> AghostProtoid = "AdminObserver";


}
