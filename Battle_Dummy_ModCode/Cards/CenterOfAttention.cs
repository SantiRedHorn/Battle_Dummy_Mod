using Battle_Dummy_Mod.Battle_Dummy_ModCode.Cards;
using Battle_Dummy_Mod.Battle_Dummy_ModCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;

namespace Battle_Dummy_Mod.Battle_Dummy_ModCode.Cards;

public class CenterOfAttention() : Battle_Dummy_ModCard(2,  //2 Energy cost uncommon skill that targets self
    CardType.Skill, CardRarity.Uncommon,
    TargetType.Self)
{
    public const string DamageIncreaseKey = "DamageIncrease";
    public const string DamageDecreaseKey = "DamageDecrease";
    
    protected override IEnumerable<DynamicVar> CanonicalVars => [new BlockVar(12, ValueProp.Move), new ("DamageIncrease", 1.5M), 
        new ("DamageDecrease", 0.5M)];      //sets block to 12 & variables that control damage increase/decrease

    protected override async Task OnPlay( //gain 12 block and gain Tank power for one turn (Undo Tank power undoes tank power!)
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        Decimal num = await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, play);
        TankPowerDummy? tempTankPower = await PowerCmd.Apply<TankPowerDummy>(choiceContext, Owner.Creature, 1, Owner.Creature, this);
        TankUndoPower? undoTankPower = await PowerCmd.Apply<TankUndoPower>(choiceContext, Owner.Creature, 1, Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Block.UpgradeValueBy(6); //On upgrade, gains 6 more block
    }
}