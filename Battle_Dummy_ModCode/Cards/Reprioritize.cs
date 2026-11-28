using BaseLib.Extensions;
using Battle_Dummy_Mod.Battle_Dummy_ModCode.Cards;
using Battle_Dummy_Mod.Battle_Dummy_ModCode.Cards.Variables;
using Battle_Dummy_Mod.Battle_Dummy_ModCode.Commands;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace Battle_Dummy_Mod.Battle_Dummy_ModCode.Cards;

public class Reprioritize() : Battle_Dummy_ModCard(2, //2 Energy cost uncommon skill that targets self
    CardType.Skill, CardRarity.Uncommon,
    TargetType.Self)
{
    public override bool GainsBlock => true;
    
    protected override IEnumerable<DynamicVar> CanonicalVars => [new BlockVar(14, ValueProp.Move), //sets block to 14 and swap to 1
        new DynamicVar("Swap", 1).WithTooltip("BATTLE_DUMMY_MOD-SWAP_DYNAMIC")];

    protected override async Task OnPlay( //on play, block for 14/18 and swap for 1/2
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        Decimal num = await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, play);
        await SwapCmd.Swap(choiceContext, Owner, DynamicVars["Swap"].BaseValue, this); //custom code -> SwapCmd.cs
    }

    protected override void OnUpgrade() //on upgrade, swap +1 and block +4
    {
        DynamicVars.Block.UpgradeValueBy(4);
        DynamicVars["Swap"].UpgradeValueBy(1);
    }
}