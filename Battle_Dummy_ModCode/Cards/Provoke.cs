using Battle_Dummy_Mod.Battle_Dummy_ModCode.Cards;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;


namespace Battle_Dummy_Mod.Battle_Dummy_ModCode.Cards;

public class Provoke() : Battle_Dummy_ModCard(cost: 1, //1 Energy cost basic skill that targets one ally
    type: CardType.Skill, rarity: CardRarity.Basic,
    target: TargetType.AnyAlly)
{
    public override bool GainsBlock => true;
    
    protected override IEnumerable<DynamicVar> CanonicalVars => [new BlockVar(3, ValueProp.Move)]; //Sets the block value to 2

    protected override async Task OnPlay( //Gain 3 block twice and intercept attacks for one ally
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        ArgumentNullException.ThrowIfNull(play.Target); //null check for target
        for (int i = 0; i < 2; ++i)
        {
            Decimal num = await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, play, true); //Gains the block value twice
        }
        CoveredPower? coveredPower = await PowerCmd.Apply<CoveredPower>(choiceContext, play.Target, 1, Owner.Creature, this); //Intercept power activation
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Block.UpgradeValueBy(2); //On upgrade, block + 2
    }
}