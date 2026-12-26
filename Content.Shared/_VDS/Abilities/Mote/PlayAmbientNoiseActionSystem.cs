using Content.Shared._VDS.Abilities.Mote.Components;
using Content.Shared._VDS.Mote;
using Content.Shared.Actions;
using Microsoft.VisualBasic;
using Robust.Shared.Audio;
using Robust.Shared.Audio.Systems;
using Robust.Shared.Player;
using Robust.Shared.Prototypes;
using Robust.Shared.Serialization;
using Robust.Shared.Timing;

namespace Content.Shared._VDS.Abilities.Mote;

public sealed partial class PlayAmbientNoiseActionSystem : EntitySystem
{
    [Dependency] private readonly SharedActionsSystem _actionsSystem = default!;
    [Dependency] private readonly SharedUserInterfaceSystem _ui = default!;
    [Dependency] private readonly IPrototypeManager _proto = default!;
    [Dependency] private readonly SharedAudioSystem _audio = default!;
    [Dependency] private readonly IGameTiming _timing = default!;
    public override void Initialize()
    {
        SubscribeLocalEvent<PlayAmbientNoiseActionComponent, ComponentStartup>(OnStartup);
        SubscribeLocalEvent<PlayAmbientNoiseActionComponent, ComponentShutdown>(OnShutdown);

        SubscribeLocalEvent<PlayAmbientNoiseActionComponent, PlayAmbientNoiseUiActionEvent>(OnOpenUi);
        SubscribeLocalEvent<PlayAmbientNoiseActionComponent, MotePlayAudioMessage>(OnPlayAudio);
    }

    private void OnPlayAudio(Entity<PlayAmbientNoiseActionComponent> ent, ref MotePlayAudioMessage args)
    {
        if(args.AudioId is {} id && !_proto.HasIndex(id) && !_timing.IsFirstTimePredicted)
            return;
        var audioProto = _proto.Index(id);
        _audio.PlayGlobal(audioProto.Path,Filter.Broadcast(),true);
    }

    private void OnOpenUi(Entity<PlayAmbientNoiseActionComponent> ent, ref PlayAmbientNoiseUiActionEvent args)
    {
        if (args.Handled)
            return;
        args.Handled = true;

        _ui.TryToggleUi(ent.Owner, PlayAmbianceUIKey.Key, args.Performer);
    }

    private void OnShutdown(Entity<PlayAmbientNoiseActionComponent> ent, ref ComponentShutdown args)
    {
        _actionsSystem.RemoveAction(ent.Owner, ent.Comp.Action);
    }

    private void OnStartup(Entity<PlayAmbientNoiseActionComponent> ent, ref ComponentStartup args)
    {
        _actionsSystem.AddAction(ent, ref ent.Comp.Action, ent.Comp.ActionId);
    }

    public sealed partial class PlayAmbientNoiseUiActionEvent : InstantActionEvent { }

}
[Serializable, NetSerializable]
public sealed class MotePlayAudioMessage(ProtoId<MoteAudioPrototype> audioId) : BoundUserInterfaceMessage
{
    public ProtoId<MoteAudioPrototype> AudioId { get; } = audioId;
}

//message from server to client to determine the new state for the UI
[Serializable, NetSerializable]
public sealed class MoteAmbianceMenu(ProtoId<MoteAudioPrototype> audioId) : BoundUserInterfaceMessage
{
    public ProtoId<MoteAudioPrototype> AudioId { get; } = audioId;
}

[Serializable, NetSerializable]
public enum PlayAmbianceUIKey : byte
{
    Key
}
