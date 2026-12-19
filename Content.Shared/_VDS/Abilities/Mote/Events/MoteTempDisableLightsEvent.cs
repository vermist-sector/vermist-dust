using Content.Shared.Actions;

namespace Content.Shared._VDS.Abilities.Mote.Events;

public sealed partial class MoteTempDisableLightsEvent : InstantActionEvent
{
    [DataField]
    public float Range;
}
