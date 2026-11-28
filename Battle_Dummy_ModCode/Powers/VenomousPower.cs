using System.Diagnostics;
using Battle_Dummy_Mod.Battle_Dummy_ModCode.Powers;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;

namespace Battle_Dummy_Mod.Battle_Dummy_ModCode.Powers;

public class VenomousPower() : Battle_Dummy_ModPower
{
    public override PowerType Type =>
        PowerType.Buff;

    public override PowerStackType StackType =>
        PowerStackType.Single;

    public const string _applierNameKey = "ApplierName";
    
    protected override IEnumerable<DynamicVar> CanonicalVars => [new StringVar("ApplierName")];
    
    public List<PowerModel>? _doubledPowers;
    public CardModel? _triggeringCard;
    
    public List<PowerModel> DoubledPowers
    {
        get
        {
            AssertMutable();
            if (_doubledPowers == null)
                _doubledPowers = new List<PowerModel>();
            return _doubledPowers;
        }
    }
    public CardModel? TriggeringCard
    {
        get => _triggeringCard;
        set
        {
            AssertMutable();
            _triggeringCard = value;
        }
    }
    
    public override Task BeforePowerAmountChanged(
        PowerModel power,
        Decimal amount,
        Creature target,
        Creature? applier,
        CardModel? cardSource)
    {
        if (cardSource == null || applier != Owner || target.Side == Owner.Side || !power.IsVisible || power.GetTypeForAmount(amount) != PowerType.Debuff || target.HasPower<ArtifactPower>())
            return Task.CompletedTask;
        TriggeringCard = cardSource;
        DoubledPowers.Add(power);
        return Task.CompletedTask;
    }
    
    public override Decimal ModifyPowerAmountGivenMultiplicative(
        PowerModel power,
        Creature giver,
        Decimal amount,
        Creature? target,
        CardModel? cardSource)
    {
        return TriggeringCard == null || cardSource != TriggeringCard || HasDoubledTemporaryPowerSource(power) || power.GetTypeForAmount(amount) != PowerType.Debuff ? 1 : 2;
    }

    public override Task AfterModifyingPowerAmountGiven(PowerModel power)
    {
        Flash();
        return Task.CompletedTask;
    }
    
    public override Task AfterApplied(Creature? applier, CardModel? cardSource)
    {
        Creature? applier1 = Applier;
        if (applier1 != null && applier1.IsMonster)
        {
            ((StringVar) DynamicVars["ApplierName"]).StringValue = Applier?.Monster?.Title.GetFormattedText() ?? throw new InvalidOperationException();
        }

        return Task.CompletedTask;
    }
    
    public bool HasDoubledTemporaryPowerSource(PowerModel power)
    {
        return DoubledPowers.OfType<ITemporaryPower>().Any( p => p.InternallyAppliedPower.GetType() == power.GetType());
    }
}