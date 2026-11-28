using Battle_Dummy_Mod.Battle_Dummy_ModCode.Cards;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;

namespace Battle_Dummy_Mod.Battle_Dummy_ModCode.Cards;

public class DebilitateDummy() : Battle_Dummy_ModCard(1, //1 Energy cost uncommon attack that targets one enemy
    CardType.Attack, CardRarity.Common,
    TargetType.AnyEnemy)
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<VulnerablePower>(), //Sets hover tip for weak/vulnerable
        HoverTipFactory.FromPower<WeakPower>()]; 
    
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(8, ValueProp.Move), //sets damage and debilitate stack
        new PowerVar<DebilitatePower>(2)];

    protected override async Task OnPlay( //deal 8 damage and apply 2 debilitate
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        ArgumentNullException.ThrowIfNull(play.Target);
        AttackCommand attackCommand = await DamageCmd.Attack(DynamicVars.Damage.BaseValue).FromCard(this, play).Targeting(play.Target).WithHitFx("vfx/vfx_attack_slash").Execute(choiceContext);
        DebilitatePower? debilitatePower = await PowerCmd.Apply<DebilitatePower>(choiceContext, play.Target, DynamicVars["DebilitatePower"].BaseValue, Owner.Creature, this); 
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(4);
        DynamicVars["DebilitatePower"].UpgradeValueBy(1); //on upgrade, debilitate +1, damage +4
    }
}