using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using System.Diagnostics;
using Battle_Dummy_Mod.Battle_Dummy_ModCode.Hooks;
using Battle_Dummy_Mod.Battle_Dummy_ModCode.Cards;
using Battle_Dummy_Mod.Battle_Dummy_ModCode.Powers;
using MegaCrit.Sts2.Core.Extensions;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Platform;
using MegaCrit.Sts2.Core.Runs;

namespace Battle_Dummy_Mod.Battle_Dummy_ModCode.Commands;

public static class SwapCmd
{
    public static async Task Swap(
        PlayerChoiceContext choiceContext, //The context with which to handle player choices.
        Player? swapper, //The player who initiates the swapping
        Decimal amount, //The amount of cards to swap
        AbstractModel? source) //Card source
    {
        if (CombatManager.Instance.IsOverOrEnding || amount == 0)
        {
            MainFile.Logger.Info("swap amount is zero OR you aren't in combat??");
            return;
        } //immediately return if not in combat or amount is 0, doing nothing
        
        MainFile.Logger.Info("swap amount is not zero");
        Debug.Assert(swapper != null, nameof(swapper) + " != null");
        ICombatState? combatState = swapper.Creature.CombatState;
        if (combatState == null) return;
        List<Player> allies = combatState.Players.Where(c => c.Creature.IsAlive && //get all living players, including self, that can swap
                                                             PileType.Hand.GetPile(c).Cards.Count >= amount).ToList();
        MainFile.Logger.Info($"Ally list length: {allies.Count}");
        List<Player> swapChoices = new ();
        Debug.Assert(allies != null, nameof(allies) + " != null");
        
        if (allies.Count < 2) //if there are not enough players WITH ENOUGH cards in hand to swap, end swap here with 0 cards swapped
        {
            MainFile.Logger.Info($"Not enough allies: {allies.Count}");
            return;
        } else if (allies.Count == 2) //if there are exactly 2 players with enough cards, skip player choice
        {
            swapChoices = allies;
            MainFile.Logger.Info($"Allies: {allies.Count}");
        } else if (allies.Count == 3) //if there are exactly 3 players, swapper picks 2 from the above creature list of players
        {
            MainFile.Logger.Info($"Allies: {allies.Count}");
            CardSelectorPrefs prefs1 = new CardSelectorPrefs(new LocString("card_selection", "BATTLE_DUMMY_MOD-SWAPPER"),
                2);                                                                                                             //card selection prefs
            
            IReadOnlyList<CardModel> cards = new List<CardModel>{ModelDb.Card<SwapChoice1>(), ModelDb.Card<SwapChoice2>(),
                ModelDb.Card<SwapChoice3>()};                                                                               //Create list of 3 cards
            
            for (int j = 0; j < allies.Count; j++)                                                                          //Make stringvars show player steam names
            {
                ((StringVar) cards[j].DynamicVars["Player"]).StringValue = PlatformUtil.GetPlayerName(RunManager.Instance.NetService.Platform, allies[j].NetId);
            }
            
            foreach (CardModel card5 in await CardSelectCmd.FromSimpleGrid(choiceContext, cards, swapper, prefs1))
            {
                swapChoices.Add(allies[cards.IndexOf(card5)]); // card.Title[7] always returns a number between 1-4, so -1 to get indexes 0-3
            }
        } else if (allies.Count == 4) //if there are exactly 4 players, same as 3 but slightly diff code [yes this is bad coding just let it slide ok]
        {  
            MainFile.Logger.Info($"Allies: {allies.Count}");
            CardSelectorPrefs prefs1 = new CardSelectorPrefs(new LocString("card_selection", "BATTLE_DUMMY_MOD-SWAPPER"),
                2);                                                                                                             //card selection prefs
            
            IReadOnlyList<CardModel> cards = new List<CardModel>{ModelDb.Card<SwapChoice1>(), ModelDb.Card<SwapChoice2>(),
                ModelDb.Card<SwapChoice3>(), ModelDb.Card<SwapChoice4>()};                                                  //Create list of 4 cards
            
            for (int j = 0; j < allies.Count; j++)                                                                          //Make stringvars show player steam names
            {
                ((StringVar) cards[j].DynamicVars["Player"]).StringValue = PlatformUtil.GetPlayerName(RunManager.Instance.NetService.Platform, allies[j].NetId);
            }
            
            foreach (CardModel card in await CardSelectCmd.FromSimpleGrid(choiceContext, cards, swapper, prefs1))
            {
                swapChoices.Add(allies[cards.IndexOf(card)]); // card.Title[7] always returns a number between 1-4, so -1 to get indexes 0-3
            }
        } else 
        {
            MainFile.Logger.Error("Ally List Error");
            throw new InvalidOperationException($"How are there this many allies???: {allies.Count}");
        }
        
        await SwapSingleton.BeforeSwap(combatState, choiceContext, swapper, source); //Triggers Rallying Cry powers if applicable
        MainFile.Logger.Info("BeforeSwap hook just triggered");
        
        SfxCmd.Play("event:/sfx/characters/necrobinder/necrobinder_summon"); //I am stealing summon vfx for this
        
        CardSelectorPrefs prefs2 = new CardSelectorPrefs(new LocString("card_selection", "BATTLE_DUMMY_MOD-TO_SWAP"), Decimal.ToInt32(amount));
        
        foreach (Player swappee in swapChoices)
        {
            if (swappee == swapper)
            {
                await DoSwapStuff(choiceContext, swappee, swapper); //owner who has is passes owner's context
                MainFile.Logger.Info("Done awaiting DoSwapStuff swapper");
            }
            else
            {
                MainFile.Logger.Info($"Local id: {RunManager.Instance.NetService.NetId}, chooser: {swappee.NetId}");
                BranchingPlayerChoiceContext swappeeBranch =
                    new BranchingPlayerChoiceContext(RunManager.Instance.NetService.NetId, choiceContext);
                await swappeeBranch.AssignTaskAndWaitForPauseOrCompletion(DoSwapStuff(swappeeBranch, swappee, swapper));
                MainFile.Logger.Info("Done awaiting DoSwapStuff non-swapper");
            }
        }
        MainFile.Logger.Info("Swap is over");
        return;
        
        async Task DoSwapStuff(PlayerChoiceContext contextOfThisPlayer, Player playerToSwapWith, Player playerWhoInitiatedSwap)
        {
            MainFile.Logger.Info("Do swap stuff just triggered");
            Debug.Assert(source != null, nameof(source) + " != null");
            foreach (CardModel card6 in await CardSelectCmd.FromHand(contextOfThisPlayer, playerToSwapWith, prefs2, null, source))
            {
                if(playerWhoInitiatedSwap.Creature.HasPower<TradeEvolutionPower>())
                {
                    CardModel card5 = card6.CreateCloneForPlayer(swapChoices.Find(x => x != playerToSwapWith) ?? throw new InvalidOperationException());
                    CardCmd.Upgrade(card5);
                    await CardPileCmd.AddGeneratedCardToCombat(
                        card5, PileType.Hand, playerToSwapWith);
                }
                else
                {
                    MainFile.Logger.Info("Adding new card");
                    await CardPileCmd.AddGeneratedCardToCombat(
                        card6.CreateCloneForPlayer(swapChoices.Find(x => x != playerToSwapWith) ?? throw new InvalidOperationException()), PileType.Hand, playerToSwapWith);
                }
                
                if(playerWhoInitiatedSwap.Creature.HasPower<MysticMovementPower>())
                {
                    if(playerWhoInitiatedSwap.Creature.HasPower<TradeEvolutionPower>()){CardCmd.Upgrade(card6);}
                    CardCmd.ApplyKeyword(card6, CardKeyword.Ethereal);
                }
                else
                {
                    MainFile.Logger.Info($"About to delete {card6}");
                    await CardPileCmd.RemoveFromCombat(card6);
                    MainFile.Logger.Info($"{playerToSwapWith} deleted {card6}");
                }
            }
        }
    }
}
