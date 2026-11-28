using System.Diagnostics;
using Battle_Dummy_Mod.Battle_Dummy_ModCode.Cards;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;

namespace Battle_Dummy_Mod.Battle_Dummy_ModCode.Cards;

public class Demonstrate() : Battle_Dummy_ModCard(2, //2 Energy cost uncommon skill that targets all allies
    CardType.Skill, CardRarity.Uncommon,
    TargetType.AllAllies)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new CardsVar(1)];

    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];
    
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromKeyword(CardKeyword.Ethereal), HoverTipFactory.FromKeyword(CardKeyword.Exhaust)]; //Sets hover tip for ethereal & exhaust

    protected override async Task OnPlay( //On play, create an ethereal copy of a card from your hand into everyone's hand
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        CardSelectorPrefs prefs = new CardSelectorPrefs(SelectionScreenPrompt, 1);
        
        IEnumerable<CardModel>? cards = await CardSelectCmd.FromHand(choiceContext, Owner, prefs, null, this);
        CardModel? selection = cards.FirstOrDefault();

        
        if (selection == null)
        {
            cards =  null;
            selection = null;
        }
        else
        {
            foreach (Creature creature in CombatState?.GetTeammatesOf(Owner.Creature).Where( c => c.IsAlive && c.IsPlayer)!)
            {
                Debug.Assert(creature.Player != null);
                CardModel clone = selection.CreateCloneForPlayer(creature.Player);
                CardCmd.ApplyKeyword(clone, CardKeyword.Ethereal);
                CardPileAddResult combat = await CardPileCmd.AddGeneratedCardToCombat(clone, PileType.Hand, creature.Player);
            }
            cards = null;
            selection = null;
        }
    }

    protected override void OnUpgrade()
    {
        EnergyCost.UpgradeBy(-1); //on upgrade, reduce energy cost by 1
    }
}