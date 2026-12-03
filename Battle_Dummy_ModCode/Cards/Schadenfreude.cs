using Battle_Dummy_Mod.Battle_Dummy_ModCode.Cards;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.ValueProps;

namespace Battle_Dummy_Mod.Battle_Dummy_ModCode.Cards;

public class Schadenfreude() : Battle_Dummy_ModCard(3, //3 Energy cost rare attack that targets one enemy
    CardType.Attack, CardRarity.Rare,
    TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(15, ValueProp.Move), new EnergyVar(1),
        ..MakeCalculatedVar("amount", 0, (card, target) => target != null ? target.Powers.Count(Rend.ShouldCountPower) : 0)];

    protected override async Task OnPlay( //Deal 15/22 damage and gain energy equal to # of unique debuffs on the enemy
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        ArgumentNullException.ThrowIfNull(play.Target);
        Decimal amountToGive = ((CalculatedVar)DynamicVars["amount"]).Calculate(Owner.Creature);
        AttackCommand attackCommand = await DamageCmd.Attack(DynamicVars.Damage.BaseValue).FromCard(this, play).Targeting(play.Target).WithHitFx("vfx/vfx_attack_slash").Execute(choiceContext);
        await PlayerCmd.GainEnergy(amountToGive, Owner);
    }

    protected override void OnUpgrade() //on upgrade, damage +7
    {
        DynamicVars.Damage.UpgradeValueBy(7);
    }
}