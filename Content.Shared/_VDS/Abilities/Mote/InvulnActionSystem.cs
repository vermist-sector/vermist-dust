using Content.Shared._VDS.Abilities.Mote.Components;
using Content.Shared.Actions;
using Content.Shared.Damage.Components;
using Content.Shared.Damage.Systems;
using Content.Shared.Popups;

namespace Content.Shared._VDS.Abilities.Mote;
/// <summary>
/// System that handles an action to toggle godmode
/// </summary>
public sealed partial class InvulnActionSystem : EntitySystem
{

    [Dependency] private readonly SharedActionsSystem _actionsSystem = default!;
    [Dependency] private readonly SharedGodmodeSystem _sharedGodmodeSystem = default!;
    [Dependency] private readonly SharedPopupSystem _popup = default!;
    public override void Initialize()
    {
        SubscribeLocalEvent<InvulnActionComponent, ComponentStartup>(OnStartup);
        SubscribeLocalEvent<InvulnActionComponent, ComponentShutdown>(OnShutdown);
        SubscribeLocalEvent<InvulnActionComponent, InvulnActionEvent>(OnInvulnToggle);
    }

    public void OnShutdown(Entity<InvulnActionComponent> ent, ref ComponentShutdown args)
    {
        _actionsSystem.RemoveAction(ent.Owner, ent.Comp.Action);

    }
    //add actions when component is added
    public void OnStartup(Entity<InvulnActionComponent> ent, ref ComponentStartup args)
    {
        _actionsSystem.AddAction(ent, ref ent.Comp.Action, ent.Comp.ActionId);
    }

    /// <summary>
    /// Toggles god mode using the god mode system
    /// </summary>
    private void OnInvulnToggle(Entity<InvulnActionComponent> ent, ref InvulnActionEvent args)
    {
        if (args.Handled)
            return;
        if (HasComp<GodmodeComponent>(args.Performer))
        {
            _sharedGodmodeSystem.DisableGodmode(args.Performer);
            _popup.PopupClient(Loc.GetString("mote-invuln-disable"), args.Performer,args.Performer);
        }
        else{
            _sharedGodmodeSystem.EnableGodmode(args.Performer);
            _popup.PopupClient(Loc.GetString("mote-invuln-enable"), args.Performer,args.Performer);
        }
    }

    public sealed partial class InvulnActionEvent : InstantActionEvent { }
}
