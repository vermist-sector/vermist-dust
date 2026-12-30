using Content.Server._VDS.Body.Components;
using Content.Server.Atmos.Components;
using Content.Server.Popups;
using Content.Shared._VDS.Abilities.Mote;
using Content.Shared._VDS.Abilities.Mote.Components;
using Content.Shared._VDS.Temperature.Components;

namespace Content.Server._VDS.Abilities.Mote;

/// <summary>
/// Server side part of the space immunity toggle action, adds and removes the relevant immunity components.
/// Needs to be server side for atmos interactions.
/// </summary>
public sealed class SpaceImmunityToggleActionSystem : SharedSpaceImmunityToggleActionSystem
{
    [Dependency] private readonly PopupSystem _popupSystem = default!;
    public override void Initialize()
    {
        base.Initialize();
        SubscribeLocalEvent<SpaceImmunityToggleActionComponent, SpaceImmunityToggleActionEvent>(OnSpaceImmuneToggle);
    }

    private void OnSpaceImmuneToggle(Entity<SpaceImmunityToggleActionComponent> ent, ref SpaceImmunityToggleActionEvent args)
    {
        if (ent.Comp.Toggled)
        {
            RemComp<PressureImmunityComponent>(ent.Owner);
            RemComp<SuffocationImmunityComponent>(ent.Owner);
            RemComp<TemperatureImmuneComponent>(ent.Owner);
            ent.Comp.Toggled = false;
            _popupSystem.PopupEntity(Loc.GetString("mote-spaceproof-disable"),ent.Owner,ent.Owner);
        }
        else
        {
            AddComp<PressureImmunityComponent>(ent.Owner);
            AddComp<SuffocationImmunityComponent>(ent.Owner);
            AddComp<TemperatureImmuneComponent>(ent.Owner);
            ent.Comp.Toggled = true;
            _popupSystem.PopupEntity(Loc.GetString("mote-spaceproof-enable"),ent.Owner,ent.Owner);
        }
    }
}
