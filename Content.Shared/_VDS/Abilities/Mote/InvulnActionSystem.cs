using Content.Shared.Actions;
using Content.Shared.Damage.Components;
using Content.Shared.Damage.Systems;
using Content.Shared.Popups;

namespace Content.Shared._VDS.Abilities.Mote;

public sealed class InvulnActionSystem : EntitySystem
{

    [Dependency] private readonly SharedGodmodeSystem _sharedGodmodeSystem = default!;
    [Dependency] private readonly SharedPopupSystem _popup = default!;
    public override void Initialize()
    {
        SubscribeLocalEvent<InvulnActionEvent>(OnInvulnToggle);
    }

    private void OnInvulnToggle(ref InvulnActionEvent args)
    {
        if (args.Handled)
            return;
        if (HasComp<GodmodeComponent>(args.Performer))
        {
            _sharedGodmodeSystem.DisableGodmode(args.Performer);
            _popup.PopupEntity(Loc.GetString("mote-invuln-disabled"), args.Performer,args.Performer);
        }
        else{
            _sharedGodmodeSystem.EnableGodmode(args.Performer);
            _popup.PopupEntity(Loc.GetString("mote-invuln-enabled"), args.Performer,args.Performer);
        }
    }

    public sealed partial class InvulnActionEvent : InstantActionEvent { }
}
