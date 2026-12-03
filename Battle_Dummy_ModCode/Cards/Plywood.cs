using Battle_Dummy_Mod.Battle_Dummy_ModCode.Cards;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;

namespace Battle_Dummy_Mod.Battle_Dummy_ModCode.Cards;

public class Plywood() : Battle_Dummy_ModCard(1, //1 Energy cost uncommon skill that targets self
    CardType.Skill, CardRarity.Uncommon,
    TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new CardsVar(2), new PowerVar<StretchPower>(6)];

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<StretchPower>()];

    protected override async Task OnPlay( //On play, draw 2/3 and gain 6/8 stretch
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        StretchPower? stretchPower = await PowerCmd.Apply<StretchPower>(choiceContext, Owner.Creature, DynamicVars["StretchPower"].BaseValue, Owner.Creature, this);
        IEnumerable<CardModel> cardModels = await CardPileCmd.Draw(choiceContext, DynamicVars.Cards.BaseValue, Owner);
    }

    protected override void OnUpgrade() //On upgrade, draw 1 more and gain 2 more stretch
    {
        DynamicVars.Cards.UpgradeValueBy(1);
        DynamicVars["StretchPower"].UpgradeValueBy(2);
    }
}