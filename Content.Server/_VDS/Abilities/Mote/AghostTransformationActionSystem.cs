using Content.Server.Polymorph.Systems;
using Content.Shared._VDS.Abilities.Mote;
using Content.Shared._VDS.Abilities.Mote.Components;
using Content.Shared.Actions;


namespace Content.Server._VDS.Abilities.Mote;

/// <summary>
/// Server side part of the aghost transformation action, handles polymorphing
/// </summary>
public sealed class AghostTransformationActionSystem : SharedAghostTransformationActionSystem
{
    [Dependency] private readonly SharedActionsSystem _actionsSystem = default!;
    [Dependency] private readonly PolymorphSystem _polymorph = default!;
    public override void Initialize()
    {
        base.Initialize();

        SubscribeLocalEvent<AghostTransformationActionComponent, AghostTransformationActionEvent>(OnPolymorph);
    }

    private void OnPolymorph(Entity<AghostTransformationActionComponent> ent, ref AghostTransformationActionEvent args)
    {
        var target =_polymorph.PolymorphEntity(ent.Owner, ent.Comp.AghostProtoid);

        if (target.HasValue)
            AddComp<AghostTransformationRevertActionComponent>(target.GetValueOrDefault());
    }
}
