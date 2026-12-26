using Content.Server.GameTicking;
using Content.Shared._VDS.Actions.Events;

namespace Content.Server._VDS.Actions;

public sealed class AddGameRuleActionSystem : EntitySystem
{
    [Dependency] private readonly GameTicker _gameTicker = default!;
    public override void Initialize()
    {
        SubscribeLocalEvent<AddGameRuleActionEvent>(OnAddGameRule);
    }

    private void OnAddGameRule(AddGameRuleActionEvent args)
    {
        var ruleEntity= _gameTicker.AddGameRule(args.GameRule);
        if (args.Start)
        {
            _gameTicker.StartGameRule(ruleEntity);
        }
    }
}
