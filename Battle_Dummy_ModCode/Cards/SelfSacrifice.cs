using Battle_Dummy_Mod.Battle_Dummy_ModCode.Cards;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;

namespace Battle_Dummy_Mod.Battle_Dummy_ModCode.Cards;

public class SelfSacrifice() : Battle_Dummy_ModCard(2, //2 Energy cost rare skill that targets one ally
    CardType.Skill, CardRarity.Rare,
    TargetType.AnyAlly)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust]; //Sets exhaust
    
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<DexterityPower>(), //Sets hover tip for dex & str
        HoverTipFactory.FromPower<StrengthPower>()]; 
    
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        ..MakeCalculatedVar("amount", 0, (card, target) => card.Owner.Creature.GetPowerAmount<DexterityPower>())];

    protected override async Task OnPlay( //on play, transform removes self-dex and gives an ally equivalent strength
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        ArgumentNullException.ThrowIfNull(play.Target);
        Decimal amountToGive = ((CalculatedVar)DynamicVars["amount"]).Calculate(Owner.Creature);
        StrengthPower? strengthPower = await PowerCmd.Apply<StrengthPower>(choiceContext, play.Target, amountToGive, Owner.Creature, this);
        DexterityPower? dexterityPower = await PowerCmd.Apply<DexterityPower>(choiceContext, Owner.Creature, -amountToGive, Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
        EnergyCost.UpgradeBy(-1); //on upgrade, reduce energy cost by 1
    }
}