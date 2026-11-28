using Battle_Dummy_Mod.Battle_Dummy_ModCode.Cards;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;

namespace Battle_Dummy_Mod.Battle_Dummy_ModCode.Cards;

public class TankDummy() : Battle_Dummy_ModCard(1, //1 Energy cost rare power that targets self
    CardType.Power, CardRarity.Rare,
    TargetType.Self)
{
    public const string _damageIncreaseKey = "DamageIncrease";
    public const string _damageDecreaseKey = "DamageDecrease";
    
    protected override IEnumerable<DynamicVar> CanonicalVars => [new ("DamageIncrease", 1.5M), //variables that control damage increase/decrease
        new ("DamageDecrease", 0.5M)];

    protected override async Task OnPlay( //on play, give self tank power
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await CreatureCmd.TriggerAnim(Owner.Creature, "PowerUp", Owner.Character.PowerUpAnimDelay);
        TankPower? tankPower = await PowerCmd.Apply<TankPower>(choiceContext, Owner.Creature, 1, Owner.Creature, this);
    }

    protected override void OnUpgrade() //on upgrade, reduce energy cost by 1
    {
        EnergyCost.UpgradeBy(-1);
    }
}