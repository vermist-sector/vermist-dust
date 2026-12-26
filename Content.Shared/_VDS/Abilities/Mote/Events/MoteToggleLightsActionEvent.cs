using Content.Shared.Actions;

namespace Content.Shared._VDS.Abilities.Mote.Events;

public sealed partial class MoteToggleLightsActionEvent : InstantActionEvent
{
    [DataField]
    public float Range;

}
