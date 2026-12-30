using Content.Shared._VDS.Abilities.Mote.Components;
using Content.Shared.Actions;
using Content.Shared.Popups;

namespace Content.Shared._VDS.Abilities.Mote;
/// <summary>
/// Shared part of the space immunity action, only adds and removes the action.
/// </summary>
public abstract partial class SharedSpaceImmunityToggleActionSystem : EntitySystem
{
    [Dependency] private readonly SharedActionsSystem _actionsSystem = default!;

    public override void Initialize()
    {
        SubscribeLocalEvent<SpaceImmunityToggleActionComponent, ComponentStartup>(OnStartup);
        SubscribeLocalEvent<SpaceImmunityToggleActionComponent, ComponentShutdown>(OnShutdown);

    }

    public void OnShutdown(Entity<SpaceImmunityToggleActionComponent> ent, ref ComponentShutdown args)
    {
        _actionsSystem.RemoveAction(ent.Owner, ent.Comp.Action);

    }

    public void OnStartup(Entity<SpaceImmunityToggleActionComponent> ent, ref ComponentStartup args)
    {
        _actionsSystem.AddAction(ent, ref ent.Comp.Action, ent.Comp.ActionId);
    }

    public sealed partial class SpaceImmunityToggleActionEvent : InstantActionEvent { }
}
