using Content.Server.GameTicking;
using Content.Server.Popups;
using Content.Shared._VDS.Actions.Events;

namespace Content.Server._VDS.Actions;

public sealed class AddGameRuleActionSystem : EntitySystem
{
    [Dependency] private readonly PopupSystem _popupSystem = default!;
    [Dependency] private readonly GameTicker _gameTicker = default!;
    public override void Initialize()
    {
        SubscribeLocalEvent<AddGameRuleActionEvent>(OnAddGameRule);
    }

    private void OnAddGameRule(AddGameRuleActionEvent args)
    {
        var ruleEntity= _gameTicker.AddGameRule(args.GameRule);
        _popupSystem.PopupEntity(Loc.GetString(args.Start ? "start-gamerule-action-popup" : "add-gamerule-action-popup" ,("gamerule",args.GameRule.Id)),args.Performer,args.Performer);
        if (args.Start)
        {
            _gameTicker.StartGameRule(ruleEntity);
        }
    }
}
