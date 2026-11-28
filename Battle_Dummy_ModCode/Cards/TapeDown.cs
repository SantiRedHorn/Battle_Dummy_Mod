using Battle_Dummy_Mod.Battle_Dummy_ModCode.Cards;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace Battle_Dummy_Mod.Battle_Dummy_ModCode.Cards;

public class TapeDown() : Battle_Dummy_ModCard(0, //0 Energy cost common skill that targets self
    CardType.Skill, CardRarity.Common,
    TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new BlockVar(1, ValueProp.Move)]; //Sets block value to 1

    protected override async Task OnPlay( //On play, gain 1 block thrice
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        for (int i = 0; i < 3; ++i)
        {
            Decimal num = await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, play, true); 
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Block.UpgradeValueBy(1); //Upgrade adds 1 block value
    }
}