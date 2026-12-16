using Robust.Shared.Prototypes;

namespace Content.Shared._VDS.Mote;
/// <summary>
/// A component to mark an entity as having mote abilities.
/// </summary>
public sealed partial class MoteComponent : Component
{
    [DataField]
    public EntProtoId InvulnActionId = "InvulnAction";
}
