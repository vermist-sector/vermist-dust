using Content.Shared._VDS.Abilities.Mote;
using Robust.Client.UserInterface;

namespace Content.Client._VDS.Abilities.Mote;

public sealed class PlayAmbientNoiseBoundUserInterface : BoundUserInterface
{
    [ViewVariables]
    private PlayAmbientNoiseMenu? _window;
    public PlayAmbientNoiseBoundUserInterface(EntityUid owner, Enum uiKey) : base(owner, uiKey)
    {
    }

    //handles closing the ui
    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);

        _window?.Close();
    }

    protected override void Open()
    {
        base.Open();
        _window = this.CreateWindow<PlayAmbientNoiseMenu>();
        _window.Populate();
        _window.OnPlayPressed += selectedAudio =>
        {
            SendMessage(new MotePlayAudioMessage(selectedAudio));
        };

    }

}
