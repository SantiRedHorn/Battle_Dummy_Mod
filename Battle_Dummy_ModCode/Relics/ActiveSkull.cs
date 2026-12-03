using System.Diagnostics;
using Battle_Dummy_Mod.Battle_Dummy_ModCode.Relics;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Extensions;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.CommonUi;

namespace Battle_Dummy_Mod.Battle_Dummy_ModCode.Relics;

public class ActiveSkull() : Battle_Dummy_ModRelic
{
    public override RelicRarity Rarity =>
        RelicRarity.Starter;

    protected override IEnumerable<DynamicVar> CanonicalVars => [new CardsVar(3)]; //Sets upgrade amount to 3
    
    public override Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player) //Upon starting combat, all players upgrade 3 random cards in their draw pile
    {
        Debug.Assert(player.PlayerCombatState != null);
        if (player.PlayerCombatState.TurnNumber > 1)
            return Task.CompletedTask;
        
        Flash();
        
        List<CardModel> list = PileType.Draw.GetPile(player).Cards.Where(c => c.IsUpgradable).ToList().StableShuffle(player.RunState.Rng.CombatCardSelection).Take(DynamicVars.Cards.IntValue).ToList();
        CardCmd.Upgrade(list, CardPreviewStyle.HorizontalLayout);
        CardCmd.Preview(list);
        
        return Task.CompletedTask;
    }

}