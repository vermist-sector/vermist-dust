using Content.Shared.Actions;

namespace Content.Shared._VDS.Abilities.Mote.Events;

/// <summary>
/// action event to temporarily turn off surrounding lights.
/// </summary>
public sealed partial class MoteTempDisableLightsEvent : InstantActionEvent
{
    [DataField]
    public float Range;
}
