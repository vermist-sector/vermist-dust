using Content.Shared._VDS.Abilities.Mote.Components;
using Content.Shared.Actions;

namespace Content.Shared._VDS.Mote;
/// <summary>
/// System to quickly add a set of components and their related actions.
/// </summary>
public sealed class MoteSystem : EntitySystem
{
    [Dependency] private readonly SharedActionsSystem _actions = default!;
    public override void Initialize()
    {
        SubscribeLocalEvent<MoteComponent, ComponentStartup>(OnComponentStartup);
        SubscribeLocalEvent<MoteComponent, ComponentShutdown>(OnComponentShutdown);
    }

    private void OnComponentShutdown(Entity<MoteComponent> ent, ref ComponentShutdown args)
    {
        RemComp<InvulnActionComponent>(ent.Owner);
        RemComp<SpaceImmunityToggleActionComponent>(ent.Owner);
        RemComp<AghostTransformationActionComponent>(ent.Owner);
        RemComp<MoteToggleLightsActionComponent>(ent.Owner);
        RemComp<MoteTempDisableLightsActionComponent>(ent.Owner);
        RemComp<PowerGridCheckRuleActionComponent>(ent.Owner);
        RemComp<PlayAmbientNoiseActionComponent>(ent.Owner);
    }

    private void OnComponentStartup(Entity<MoteComponent> ent, ref ComponentStartup args)
    {
        EnsureComp<InvulnActionComponent>(ent.Owner);
        EnsureComp<SpaceImmunityToggleActionComponent>(ent.Owner);
        EnsureComp<AghostTransformationActionComponent>(ent.Owner);
        EnsureComp<MoteToggleLightsActionComponent>(ent.Owner);
        EnsureComp<MoteTempDisableLightsActionComponent>(ent.Owner);
        EnsureComp<PowerGridCheckRuleActionComponent>(ent.Owner);
        EnsureComp<PlayAmbientNoiseActionComponent>(ent.Owner);
    }

    public void EnableMote(EntityUid target, MoteComponent? mote = null)
    {
        mote = EnsureComp<MoteComponent>(target);
    }

    public void DisableMote(EntityUid target, MoteComponent? mote = null)
    {
        if (!Resolve(target, ref mote, false))
            return;
        RemComp<MoteComponent>(target);
    }
}
