using System.Diagnostics;
using Battle_Dummy_Mod.Battle_Dummy_ModCode.Cards;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;

namespace Battle_Dummy_Mod.Battle_Dummy_ModCode.Cards;

public class PracticeRound() : Battle_Dummy_ModCard(1, //1 Energy cost rare skill that targets one ally
    CardType.Skill, CardRarity.Rare,
    TargetType.AnyAlly)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust]; //Sets exhaust
    
    protected override IEnumerable<DynamicVar> CanonicalVars => [new ("cost", 0)]; //local variable to ensure 0 cost cards don't increase in cost

    protected override async Task OnPlay( //on play, reduce all cards to 1 cost in ally's hand for either turn or combat
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        ArgumentNullException.ThrowIfNull(play.Target);
        Debug.Assert(play.Target.Player != null);
        foreach (CardModel card in PileType.Hand.GetPile(play.Target.Player).Cards)
        {
            Debug.Assert(card._energyCost != null);
            if (card._energyCost._base > 0)
            {
                if (IsUpgraded)
                    card.EnergyCost.SetThisCombat(1, true); //On upgrade, cards stay 1 cost for all of combat
                else
                    card.EnergyCost.SetThisTurnOrUntilPlayed(1, true); //cards set to 1 cost until used or end of turn
            }
        }
    }

    protected override void OnUpgrade() //Upgrade effects happen inside the on-play for ease of coding
    {

    }
}