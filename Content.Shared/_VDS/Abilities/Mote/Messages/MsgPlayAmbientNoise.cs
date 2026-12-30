using System.IO;
using Content.Shared._VDS.Mote;
using Lidgren.Network;
using Robust.Shared.Network;
using Robust.Shared.Prototypes;
using Robust.Shared.Serialization;
using Robust.Shared.Utility;

namespace Content.Shared._VDS.Abilities.Mote.Messages;

/// <summary>
/// Message received from client giving us a noise to play.
/// </summary>
public sealed class MsgPlayAmbientNoise : NetMessage
{
    public override MsgGroups MsgGroup => MsgGroups.Command;

    public string AudioId { get; set; } = string.Empty;

    public override void ReadFromBuffer(NetIncomingMessage buffer, IRobustSerializer serializer)
    {
        AudioId = buffer.ReadString();
    }

    public override void WriteToBuffer(NetOutgoingMessage buffer, IRobustSerializer serializer)
    {
        buffer.Write(AudioId);
    }
}

