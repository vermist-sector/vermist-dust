using Content.Server.Polymorph.Systems;
using Content.Shared._VDS.Abilities.Mote;
using Content.Shared._VDS.Abilities.Mote.Components;
using Content.Shared.Actions;
using Content.Shared.Polymorph;
using Robust.Shared.Prototypes;

namespace Content.Server._VDS.Abilities.Mote;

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

        if (target != null)
            _actionsSystem.AddAction(target.Value, ref ent.Comp.RevertAction, ent.Comp.RevertActionId);
    }
}
