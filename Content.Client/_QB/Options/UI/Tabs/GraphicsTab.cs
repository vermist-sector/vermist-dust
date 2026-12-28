using Content.Client._QB.Lighting;
using Robust.Client.UserInterface.Controls;
using Robust.Shared.Configuration;

namespace Content.Client.Options.UI.Tabs;

public sealed partial class GraphicsTab
{
    /// <summary>
    /// Presents both AO preferences as a single choice. Changes take effect on Apply.
    /// </summary>
    private sealed class OptionAmbientOcclusion : BaseOption
    {
        private readonly IConfigurationManager _cfg;
        private readonly OptionButton _button;

        /// <summary>
        /// Maps each dropdown item ID to its <see cref="AmbientOcclusionStyle"/>.
        /// </summary>
        public OptionAmbientOcclusion(OptionsTabControlRow controller, IConfigurationManager cfg, OptionDropDown dropDown)
            : base(controller)
        {
            _cfg = cfg;
            _button = dropDown.Button;
            _button.AddItem(Loc.GetString("qb-options-tg-ambient-occlusion"), (int) AmbientOcclusionStyle.TGStation);
            _button.AddItem(Loc.GetString("qb-options-wizden-ambient-occlusion"), (int) AmbientOcclusionStyle.Wizden);
            _button.AddItem(Loc.GetString("qb-options-no-ambient-occlusion"), (int) AmbientOcclusionStyle.None);
            _button.OnItemSelected += args =>
            {
                _button.SelectId(args.Id);
                ValueChanged();
            };
        }

        private AmbientOcclusionStyle Selected => (AmbientOcclusionStyle) _button.SelectedId;

        /// <inheritdoc/>
        public override void LoadValue() => _button.SelectId((int) AmbientOcclusionSettings.Read(_cfg));

        /// <inheritdoc/>
        public override void SaveValue() => AmbientOcclusionSettings.Save(_cfg, Selected);

        /// <inheritdoc/>
        public override void ResetToDefault() => _button.SelectId((int) AmbientOcclusionSettings.Default);

        /// <inheritdoc/>
        public override bool IsModified() => Selected != AmbientOcclusionSettings.Read(_cfg);

        /// <inheritdoc/>
        public override bool IsModifiedFromDefault() => Selected != AmbientOcclusionSettings.Default;
    }
}
