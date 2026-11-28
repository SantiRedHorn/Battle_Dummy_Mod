using Battle_Dummy_Mod.Battle_Dummy_ModCode.Cards;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;

namespace Battle_Dummy_Mod.Battle_Dummy_ModCode.Cards;

public class SliveredStab() : Battle_Dummy_ModCard(0, //0 Energy cost uncommon attack that targets one enemy
    CardType.Attack, CardRarity.Uncommon,
    TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(2, ValueProp.Move), //sets damage to 2, weak to 1, and hit count to 3
            new PowerVar<WeakPower>(1), new HitCountVar(3)];

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<WeakPower>()]; //shows weak hovertip
    
    protected override async Task OnPlay( //attacks for 2 damage and applies 1 weak 3 (or 4) times to 1 enemy
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        ArgumentNullException.ThrowIfNull(play.Target);
        AttackCommand attackCommand = await DamageCmd.Attack(DynamicVars.Damage.BaseValue).WithHitCount(DynamicVars.HitCount.IntValue).FromCard(this, play).Targeting(play.Target).WithHitFx("vfx/vfx_attack_slash").Execute(choiceContext);
        for (int i = 0; i < DynamicVars.HitCount.IntValue; ++i)
        {
            WeakPower? weakPower = await PowerCmd.Apply<WeakPower>(choiceContext, play.Target, DynamicVars.Weak.BaseValue, Owner.Creature, this);
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars.HitCount.UpgradeValueBy(1); //On upgrade, hit one more time
    }
}