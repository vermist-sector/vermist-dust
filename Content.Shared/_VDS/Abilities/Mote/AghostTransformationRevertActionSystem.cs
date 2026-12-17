using Content.Shared._VDS.Abilities.Mote.Components;
using Content.Shared.Actions;

namespace Content.Shared._VDS.Abilities.Mote;

public sealed class AghostTransformationRevertActionSystem : EntitySystem
{
    [Dependency] private readonly SharedActionsSystem _actionsSystem = default!;

    public override void Initialize()
    {
        SubscribeLocalEvent<AghostTransformationRevertActionComponent, ComponentStartup>(OnStartup);
        SubscribeLocalEvent<AghostTransformationRevertActionComponent, ComponentShutdown>(OnShutdown);

    }

    public void OnShutdown(Entity<AghostTransformationRevertActionComponent> ent, ref ComponentShutdown args)
    {
        _actionsSystem.RemoveAction(ent.Owner, ent.Comp.Action);

    }
    //add actions when component is added
    public void OnStartup(Entity<AghostTransformationRevertActionComponent> ent, ref ComponentStartup args)
    {
        _actionsSystem.AddAction(ent, ref ent.Comp.Action, ent.Comp.ActionId);
    }
}
