using Battle_Dummy_Mod.Battle_Dummy_ModCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace Battle_Dummy_Mod.Battle_Dummy_ModCode.Powers;

public class SlowPowerDummy() : Battle_Dummy_ModPower
{
    public override PowerType Type => PowerType.Debuff;

    public override PowerStackType StackType => PowerStackType.Counter;
    
    public override int DisplayAmount => DynamicVars["SlowAmount"].IntValue * 10;

    public const string _slowAmountKey = "SlowAmount";
    public const string _displayAmountKey = "DisplayAmount";

    protected override IEnumerable<DynamicVar> CanonicalVars => [new ("SlowAmount", Amount), new ("DisplayAmount", 1M)];

    public override async Task AfterPowerAmountChanged(
        PlayerChoiceContext choiceContext,
        PowerModel power,
        Decimal amount,
        Creature? applier,
        CardModel? cardSource)
    {
        if (power != this)
            return;
        DynamicVars["SlowAmount"].BaseValue += amount;
        DynamicVars["DisplayAmount"].BaseValue = DynamicVars["SlowAmount"].BaseValue * 10M;
        InvokeDisplayAmountChanged();
    }
    
    public override Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ++DynamicVars["SlowAmount"].BaseValue;
        DynamicVars["DisplayAmount"].BaseValue = DynamicVars["SlowAmount"].BaseValue * 10M;
        InvokeDisplayAmountChanged();
        return Task.CompletedTask;
    }
    
    public override Decimal ModifyDamageMultiplicative(
        Creature? target,
        Decimal amount,
        ValueProp props,
        Creature? dealer,
        CardModel? cardSource,
        CardPlay? cardPlay)
    {
        return target != Owner || !props.IsPoweredAttack() ? 1M : 1M + 0.1M * DynamicVars["SlowAmount"].BaseValue;
    }
    
    public override Task AfterModifyingDamageAmount(CardModel? cardSource)
    {
        Flash();
        return Task.CompletedTask;
    }
}