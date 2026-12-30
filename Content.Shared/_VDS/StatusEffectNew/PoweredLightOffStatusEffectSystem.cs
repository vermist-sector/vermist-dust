using Content.Shared._VDS.StatusEffectNew.Components;
using Content.Shared.Light.Components;
using Content.Shared.Light.EntitySystems;
using Content.Shared.StatusEffectNew;

namespace Content.Shared._VDS.StatusEffectNew;
/// <summary>
/// Handles turning on and off lights when the status is added and removed.
/// </summary>
public sealed class PoweredLightOffStatusEffectSystem : EntitySystem
{
    [Dependency] private readonly StatusEffectsSystem _statusEffects = default!;
    [Dependency] private readonly SharedPoweredLightSystem _lights = default!;
    public override void Initialize()
    {
        SubscribeLocalEvent<PoweredLightOffStatusEffectComponent,StatusEffectAppliedEvent>(OnStatusEffectApplied);
        SubscribeLocalEvent<PoweredLightOffStatusEffectComponent,StatusEffectRemovedEvent>(OnStatusEffectEnded);
    }

    private void OnStatusEffectEnded(Entity<PoweredLightOffStatusEffectComponent> ent, ref StatusEffectRemovedEvent args)
    {
        if( HasComp<PoweredLightComponent>(args.Target))
            _lights.SetState(args.Target, true);
    }

    private void OnStatusEffectApplied(Entity<PoweredLightOffStatusEffectComponent> ent, ref StatusEffectAppliedEvent args)
    {
        if( HasComp<PoweredLightComponent>(args.Target))
            _lights.SetState(args.Target, false);
    }
}
