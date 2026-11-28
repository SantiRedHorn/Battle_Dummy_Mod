using Battle_Dummy_Mod.Battle_Dummy_ModCode.Cards;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;

namespace Battle_Dummy_Mod.Battle_Dummy_ModCode.Cards;

public class WoodenExpression() : Battle_Dummy_ModCard(0, //0 Energy cost common skill that targets one enemy
    CardType.Skill, CardRarity.Common,
    TargetType.AllEnemies)
{
    public override bool GainsBlock => true;
    
    protected override IEnumerable<DynamicVar> CanonicalVars => [new BlockVar(3, ValueProp.Move), //sets block to 2, weak to 1
        new PowerVar<WeakPower>(1)];
    
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<WeakPower>()]; //sets hovertip for weak

    protected override async Task OnPlay( //Gain 2 block. Apply 1 weak to all enemies
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await CreatureCmd.TriggerAnim(Owner.Creature, "Cast", Owner.Character.CastAnimDelay);
        Decimal num = await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, play);
        IReadOnlyList<WeakPower> weakPowerList = await PowerCmd.Apply<WeakPower>(choiceContext, CombatState?.HittableEnemies, DynamicVars.Weak.BaseValue, Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Block.UpgradeValueBy(3); //On upgrade, gains 5 more block
        DynamicVars.Weak.UpgradeValueBy(1); //On upgrade, gains 1 more weak
    }
}