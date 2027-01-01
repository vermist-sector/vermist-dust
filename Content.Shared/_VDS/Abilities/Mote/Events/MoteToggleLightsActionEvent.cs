using Content.Shared.Actions;

namespace Content.Shared._VDS.Abilities.Mote.Events;

/// <summary>
/// Action event to toggle surrounding lights
/// </summary>
public sealed partial class MoteToggleLightsActionEvent : InstantActionEvent
{
    [DataField]
    public float Range;

}
