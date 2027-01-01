using Content.Shared._VDS.Abilities.Mote.Components;
using Content.Shared._VDS.Abilities.Mote.Events;
using Content.Shared.Actions;
using Content.Shared.Light.Components;
using Content.Shared.Light.EntitySystems;

namespace Content.Shared._VDS.Abilities.Mote;

public sealed class MoteToggleLightsActionSystem : EntitySystem
{
    [Dependency] private readonly SharedActionsSystem _actionsSystem = default!;

    [Dependency] private readonly SharedPoweredLightSystem _lights = default!;

    [Dependency] private readonly EntityLookupSystem _lookup = default!;
    [Dependency] private readonly SharedTransformSystem _transform = default!;

    public override void Initialize()
    {
        SubscribeLocalEvent<MoteToggleLightsActionComponent, ComponentStartup>(OnStartup);
        SubscribeLocalEvent<MoteToggleLightsActionComponent, ComponentShutdown>(OnShutdown);

        SubscribeLocalEvent<MoteToggleLightsActionComponent, MoteToggleLightsActionEvent>(OnToggleLights);

    }
    /// <summary>
    /// Get lights in a surrounding radius, toggles them.
    /// </summary>
    /// <param name="ent"></param>
    /// <param name="args"></param>
    private void OnToggleLights(Entity<MoteToggleLightsActionComponent> ent, ref MoteToggleLightsActionEvent args)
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
            _lights.ToggleLight(lightEntity);
        }
    }

    public void OnShutdown(Entity<MoteToggleLightsActionComponent> ent, ref ComponentShutdown args)
    {
        _actionsSystem.RemoveAction(ent.Owner, ent.Comp.Action);

    }
    //add actions when component is added
    public void OnStartup(Entity<MoteToggleLightsActionComponent> ent, ref ComponentStartup args)
    {
        _actionsSystem.AddAction(ent, ref ent.Comp.Action, ent.Comp.ActionId);
    }

}
