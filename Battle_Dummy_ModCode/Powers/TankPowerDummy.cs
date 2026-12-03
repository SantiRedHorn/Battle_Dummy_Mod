using Battle_Dummy_Mod.Battle_Dummy_ModCode.Cards;
using Battle_Dummy_Mod.Battle_Dummy_ModCode.Powers;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;

namespace Battle_Dummy_Mod.Battle_Dummy_ModCode.Powers;

public class TankPowerDummy() : Battle_Dummy_ModPower
{
    public override PowerType Type =>
        PowerType.Buff;

    public override PowerStackType StackType =>
        PowerStackType.Counter;
        
    public const string DamageIncreaseKey = "DamageIncrease";
    public const string DamageDecreaseKey = "DamageDecrease";
    public const Decimal DamageIncrease = 1.5M;
    public const Decimal DamageDecrease = 0.5M;

    protected override IEnumerable<DynamicVar> CanonicalVars => [new ("DamageIncrease", 1.5M), new ("DamageDecrease", 0.5M)];
    
    public override async Task AfterApplied(Creature? applier, CardModel? cardSource)
    {
        foreach (Creature target in CombatState.GetTeammatesOf(Owner))
        {
            if (target.IsAlive && target.IsPlayer && target != Owner)
            {
                GuardedPower? guardedPower = await PowerCmd.Apply<GuardedPower>( new ThrowingPlayerChoiceContext(), target, Amount, Owner, ModelDb.Card<CenterOfAttention>());
            }
        }
    }
    
    public override async Task AfterRemoved(Creature oldOwner)
    {
        if (oldOwner.CombatState == null)
            return;
        foreach (GuardedPower guardedPower in oldOwner.CombatState.GetTeammatesOf(oldOwner).SelectMany( t => t.GetPowerInstances<GuardedPower>()).Where(g => g.Applier == oldOwner).ToList())
            await PowerCmd.Remove(guardedPower);
    }
    
    public override Decimal ModifyDamageMultiplicative(
        Creature? target,
        Decimal amount,
        ValueProp props,
        Creature? dealer,
        CardModel? cardSource,
        CardPlay? cardPlay)
    {
        return target != Owner || !props.IsPoweredAttack() ? 1M : DynamicVars["DamageIncrease"].BaseValue;
    }
    
    public override async Task AfterSideTurnEnd(
        PlayerChoiceContext choiceContext,
        CombatSide side,
        IEnumerable<Creature> participants)
    {
        if (side != CombatSide.Enemy)
            return;
        Flash();
        await PowerCmd.Decrement(this);
    }
}