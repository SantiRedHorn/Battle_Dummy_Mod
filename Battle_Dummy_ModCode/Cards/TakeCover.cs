using BaseLib.Extensions;
using Battle_Dummy_Mod.Battle_Dummy_ModCode.Cards;
using Battle_Dummy_Mod.Battle_Dummy_ModCode.Cards.Variables;
using Battle_Dummy_Mod.Battle_Dummy_ModCode.Commands;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace Battle_Dummy_Mod.Battle_Dummy_ModCode.Cards;

public class TakeCover() : Battle_Dummy_ModCard(1, //1 Energy cost common skill that targets self
    CardType.Skill, CardRarity.Common,
    TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new BlockVar(8, ValueProp.Move), //Sets block to 8 and swap to 1
        new DynamicVar("Swap", 1).WithTooltip("BATTLE_DUMMY_MOD-SWAP_DYNAMIC")];
    
    public override bool GainsBlock => true; //allows for block gain

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        Decimal num = await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, play);
        await SwapCmd.Swap(choiceContext, Owner, DynamicVars["Swap"].BaseValue, this); //custom code -> SwapCmd.cs
    }

    protected override void OnUpgrade() //On upgrade, block +2 and swap +1
    {
        DynamicVars.Block.UpgradeValueBy(2);
        DynamicVars["Swap"].UpgradeValueBy(1);
    }
}