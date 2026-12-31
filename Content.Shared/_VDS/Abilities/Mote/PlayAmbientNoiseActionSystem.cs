using Content.Shared._VDS.Abilities.Mote.Components;
using Content.Shared._VDS.Abilities.Mote.Messages;
using Content.Shared._VDS.Mote;
using Content.Shared.Actions;
using Microsoft.VisualBasic;
using Robust.Shared.Audio;
using Robust.Shared.Audio.Systems;
using Robust.Shared.Network;
using Robust.Shared.Player;
using Robust.Shared.Prototypes;
using Robust.Shared.Serialization;
using Robust.Shared.Timing;

namespace Content.Shared._VDS.Abilities.Mote;
/// <summary>
/// Handles the ambient noise action, receives messages from the soundboard and plays them globally
/// </summary>
public sealed partial class PlayAmbientNoiseActionSystem : EntitySystem
{
    [Dependency] private readonly SharedActionsSystem _actionsSystem = default!;
    [Dependency] private readonly SharedUserInterfaceSystem _ui = default!;
    [Dependency] private readonly IPrototypeManager _proto = default!;
    [Dependency] private readonly SharedAudioSystem _audio = default!;
    [Dependency] private readonly IGameTiming _timing = default!;
    [Dependency] private readonly INetManager _netManager = default!;
    public override void Initialize()
    {
        SubscribeLocalEvent<PlayAmbientNoiseActionComponent, ComponentStartup>(OnStartup);
        SubscribeLocalEvent<PlayAmbientNoiseActionComponent, ComponentShutdown>(OnShutdown);

        if (_netManager.IsServer)
            _netManager.RegisterNetMessage<MsgPlayAmbientNoise>(OnPlayAudio);
    }
    /// <summary>
    /// Play audio received from the client
    /// </summary>
    private void OnPlayAudio(MsgPlayAmbientNoise msg)
    {
        if(!_proto.HasIndex<MoteAudioPrototype>(msg.AudioId) && !_timing.IsFirstTimePredicted)
            return;
        var audioProto = _proto.Index<MoteAudioPrototype>(msg.AudioId);
        _audio.PlayGlobal(audioProto.Path,Filter.Broadcast(),true);
    }

    private void OnShutdown(Entity<PlayAmbientNoiseActionComponent> ent, ref ComponentShutdown args)
    {
        _actionsSystem.RemoveAction(ent.Owner, ent.Comp.Action);
    }

    private void OnStartup(Entity<PlayAmbientNoiseActionComponent> ent, ref ComponentStartup args)
    {
        _actionsSystem.AddAction(ent, ref ent.Comp.Action, ent.Comp.ActionId);
    }



}

public sealed partial class PlayAmbientNoiseUiActionEvent : InstantActionEvent { }
