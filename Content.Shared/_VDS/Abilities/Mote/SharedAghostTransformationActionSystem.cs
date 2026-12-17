using Content.Shared._VDS.Abilities.Mote.Components;
using Content.Shared.Actions;
using Content.Shared.Polymorph;
using Robust.Shared.Prototypes;

namespace Content.Shared._VDS.Abilities.Mote;

public abstract partial class SharedAghostTransformationActionSystem : EntitySystem
{
    [Dependency] private readonly SharedActionsSystem _actionsSystem = default!;

    public override void Initialize()
    {
        SubscribeLocalEvent<AghostTransformationActionComponent, ComponentStartup>(OnStartup);
        SubscribeLocalEvent<AghostTransformationActionComponent, ComponentShutdown>(OnShutdown);

    }

    public void OnShutdown(Entity<AghostTransformationActionComponent> ent, ref ComponentShutdown args)
    {
        _actionsSystem.RemoveAction(ent.Owner, ent.Comp.Action);

    }
    //add actions when component is added
    public void OnStartup(Entity<AghostTransformationActionComponent> ent, ref ComponentStartup args)
    {
        _actionsSystem.AddAction(ent, ref ent.Comp.Action, ent.Comp.ActionId);
    }

    public sealed partial class AghostTransformationActionEvent : InstantActionEvent { }
}
