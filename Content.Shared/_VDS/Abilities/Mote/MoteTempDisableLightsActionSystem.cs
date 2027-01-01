using Content.Shared._VDS.Abilities.Mote.Components;
using Content.Shared.Actions;
using Content.Shared.Light.Components;
using Content.Shared.StatusEffectNew;
using Robust.Shared.Prototypes;

namespace Content.Shared._VDS.Abilities.Mote;
/// <summary>
/// System that handles the mote action for temporarily turning off lights
/// </summary>
public sealed class MoteTempDisableLightsActionSystem : EntitySystem
{
    [Dependency] private readonly SharedActionsSystem _actionsSystem = default!;

    [Dependency] private readonly StatusEffectsSystem _statusEffects = default!;

    [Dependency] private readonly EntityLookupSystem _lookup = default!;
    [Dependency] private readonly SharedTransformSystem _transform = default!;
    private static readonly EntProtoId LightsOffStatusEffect = "StatusEffectLightsOff";
    public override void Initialize()
    {
        SubscribeLocalEvent<MoteTempDisableLightsActionComponent, ComponentStartup>(OnStartup);
        SubscribeLocalEvent<MoteTempDisableLightsActionComponent, ComponentShutdown>(OnShutdown);

        SubscribeLocalEvent<MoteTempDisableLightsActionComponent, Events.MoteTempDisableLightsEvent>(OnDisableLights);
    }

    /// <summary>
    /// Gets surrounding lights in a given radius, applies a status effect to turn them off.
    /// </summary>
    private void OnDisableLights(Entity<MoteTempDisableLightsActionComponent> ent, ref Events.MoteTempDisableLightsEvent args)
    {
        if (args.Handled)
            return;
        args.Handled = true;

        var entities = new HashSet<Entity<PoweredLightComponent>>();
        if (!_transform.TryGetMapOrGridCoordinates(ent.Owner, out var coords))
            return;
        _lookup.GetEntitiesInRange(coords.GetValueOrDefault(),args.Range, entities);

        foreach (var lightEntity in entities)
        {
            _statusEffects.TrySetStatusEffectDuration(lightEntity,LightsOffStatusEffect,ent.Comp.Duration);
        }
    }

    private void OnShutdown(Entity<MoteTempDisableLightsActionComponent> ent, ref ComponentShutdown args)
    {
        _actionsSystem.RemoveAction(ent.Owner, ent.Comp.Action);
    }

    private void OnStartup(Entity<MoteTempDisableLightsActionComponent> ent, ref ComponentStartup args)
    {
        _actionsSystem.AddAction(ent, ref ent.Comp.Action, ent.Comp.ActionId);
    }

}
