using Content.Shared.Actions;

namespace Content.Shared._VDS.Abilities.Mote.Components;

public sealed partial class MoteTempDisableLightsEvent : InstantActionEvent
{
    [DataField]
    public float Range;
}
