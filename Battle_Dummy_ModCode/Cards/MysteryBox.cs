using System.Diagnostics;
using Battle_Dummy_Mod.Battle_Dummy_ModCode.Cards;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Factories;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.CardPools;

namespace Battle_Dummy_Mod.Battle_Dummy_ModCode.Cards;

public class MysteryBox() : Battle_Dummy_ModCard(1, //1 Energy cost uncommon skill that targets one ally
    CardType.Skill, CardRarity.Uncommon,
    TargetType.AnyAlly)
{
    
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust]; //Sets exhaust

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        ArgumentNullException.ThrowIfNull(play.Target);
        await CreatureCmd.TriggerAnim(Owner.Creature, "Cast", Owner.Character.CastAnimDelay); //null check + animation

        Debug.Assert(play.Target.Player != null);
        List<CardPoolModel> list1 = play.Target.Player.UnlockState.CharacterCardPools.ToList(); //removes self & target from selectable cards
        if (list1.Count > 1)
        {
            list1.Remove(Owner.Character.CardPool);
            list1.Remove(play.Target.Player.Character.CardPool);
        }

        CardModel? card = CardFactory.GetDistinctForCombat(play.Target.Player, list1.SelectMany( c => c.GetUnlockedCards(play.Target.Player.UnlockState, play.Target.Player.RunState.CardMultiplayerConstraint)).Where( c => c.Rarity == CardRarity.Rare), 1, Owner.RunState.Rng.CombatCardGeneration).FirstOrDefault();
        if (card == null)
            return;
        if (IsUpgraded)
            CardCmd.Upgrade(card);
        CardPileAddResult combat = await CardPileCmd.AddGeneratedCardToCombat(card, PileType.Hand, Owner); //Creates a random rare and gives to target. Upgrade if upgraded
    }

    protected override void OnUpgrade()
    {

    }
}