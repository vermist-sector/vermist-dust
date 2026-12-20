using Robust.Shared.Audio;
using Robust.Shared.GameStates;

namespace Content.Shared._VDS.Abilities.Mote.Components;

[RegisterComponent]
[NetworkedComponent]
public sealed partial class PlayAmbientNoiseActionComponent : Component
{
    [DataField]
    public SoundCollectionSpecifier collection = new ();

    [DataField]
    public EntityUid? Action;

    [DataField]
    public string? ActionId = "PlayAmbianceAction";
}
