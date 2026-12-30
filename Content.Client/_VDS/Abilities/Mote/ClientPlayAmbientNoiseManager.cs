using Content.Shared._VDS.Abilities.Mote.Messages;
using Content.Shared._VDS.Mote;
using Robust.Shared.Network;
using Robust.Shared.Prototypes;

namespace Content.Client._VDS.Abilities.Mote;

public sealed class ClientPlayAmbientNoiseManager
{
    [Dependency] private readonly IClientNetManager _netManager = default!;

    public void PlayAudio(ProtoId<MoteAudioPrototype> audioId)
    {
        var msg = new MsgPlayAmbientNoise
        {
            AudioId = audioId.Id,
        };
        _netManager.ClientSendMessage(msg);
    }
}
