using Content.Shared._VDS.Abilities.Mote;
using Content.Shared._VDS.Abilities.Mote.Components;
using Robust.Client.UserInterface.Controllers;
using Robust.Shared.Timing;

namespace Content.Client._VDS.Abilities.Mote;

public sealed class PlayAmbientNoiseUIController : UIController
{
    [Dependency] private readonly IGameTiming _timing = default!;
    private PlayAmbientNoiseMenu? _menu;
    public override void Initialize()
    {
        base.Initialize();
        EnsureWindow();
        SubscribeLocalEvent<PlayAmbientNoiseUiActionEvent>(OnOpenUi);
    }
    
    private void OnOpenUi(PlayAmbientNoiseUiActionEvent args)
    {
        if (args.Handled)
            return;
        args.Handled = true;
        ToggleMenu();
    }

    /// <summary>
    /// Ensure the window actually exists and works with the buttons
    /// </summary>
    private void EnsureWindow()
    {
        if (_menu is { Disposed: false })
            return;

        _menu = UIManager.CreateWindow<PlayAmbientNoiseMenu>();
    }

    /// <summary>
    /// Try to open or close the menu
    /// </summary>
    private void ToggleMenu()
    {
        if (_menu is null || !_timing.IsFirstTimePredicted)
            return;
        UIManager.ClickSound();
        if (_menu.IsOpen != true)
        {
            _menu.OpenCentered();
            _menu.Populate();
        }
        else
        {
            _menu.Close();
        }
    }
}
