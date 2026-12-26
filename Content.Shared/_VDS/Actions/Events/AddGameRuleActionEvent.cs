using Content.Shared.Actions;
using Content.Shared.GameTicking.Components;
using Robust.Shared.Prototypes;

namespace Content.Shared._VDS.Actions.Events;

public sealed partial class AddGameRuleActionEvent : InstantActionEvent
{
    /// <summary>
    /// The game rule that will be added. Entity requires <see cref="GameRuleComponent"/>.
    /// </summary>
    [DataField(required: true), AutoNetworkedField]
    public EntProtoId<GameRuleComponent> GameRule;

    /// <summary>
    /// Whether to also start the game rule when adding it.
    /// You almost always want this to be true.
    /// </summary>
    [DataField, AutoNetworkedField]
    public bool Start = true;
}
