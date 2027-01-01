using Content.Shared._VDS.Abilities.Mote.Components;
using Content.Shared.Actions;

namespace Content.Shared._VDS.Abilities.Mote;
/// <summary>
/// System that handles an action for running the powergridcheckrule game rule
/// </summary>
public sealed class PowerGridCheckRuleActionSystem : EntitySystem
{
    [Dependency] private readonly SharedActionsSystem _actionsSystem = default!;

    public override void Initialize()
    {
        SubscribeLocalEvent<PowerGridCheckRuleActionComponent, ComponentStartup>(OnStartup);
        SubscribeLocalEvent<PowerGridCheckRuleActionComponent, ComponentShutdown>(OnShutdown);
    }

    private void OnShutdown(Entity<PowerGridCheckRuleActionComponent> ent, ref ComponentShutdown args)
    {
        _actionsSystem.RemoveAction(ent.Owner, ent.Comp.Action);
    }

    private void OnStartup(Entity<PowerGridCheckRuleActionComponent> ent, ref ComponentStartup args)
    {
        _actionsSystem.AddAction(ent, ref ent.Comp.Action, ent.Comp.ActionId);
    }
}
