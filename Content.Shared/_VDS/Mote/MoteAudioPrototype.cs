using Robust.Shared.Audio;
using Robust.Shared.Prototypes;

namespace Content.Shared._VDS.Mote;
/// <summary>
/// Prototype for soundboard audio
/// </summary>
[Prototype]
public sealed partial class MoteAudioPrototype : IPrototype
{
    [IdDataField]
    public string ID { get; private set; } = string.Empty;

    [DataField(required: true)]
    public string Name = string.Empty;

    [DataField(required: true)]
    public SoundPathSpecifier Path = default!;
}
