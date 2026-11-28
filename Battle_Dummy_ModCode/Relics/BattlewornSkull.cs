using System.Diagnostics;
using Battle_Dummy_Mod.Battle_Dummy_ModCode.Relics;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Extensions;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.CommonUi;
using MegaCrit.Sts2.Core.Rooms;

namespace Battle_Dummy_Mod.Battle_Dummy_ModCode.Relics;

public class BattlewornSkull() : Battle_Dummy_ModRelic
{
    public override RelicRarity Rarity =>
        RelicRarity.Starter;
    
    protected override IEnumerable<DynamicVar> CanonicalVars => [new CardsVar(1)]; //Sets upgrade amount to 1
    
    public override Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player) //Upon starting combat, all players upgrade 1 random card in their draw pile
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
    
    public override RelicModel GetUpgradeReplacement() => ModelDb.Relic<ActiveSkull>(); //Touch of Oroboras replaces this relic
}