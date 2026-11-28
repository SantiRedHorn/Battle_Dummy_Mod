using Battle_Dummy_Mod.Battle_Dummy_ModCode.Cards;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;

namespace Battle_Dummy_Mod.Battle_Dummy_ModCode.Cards;

public class InsultToInjury() : Battle_Dummy_ModCard(2, //2 Energy cost uncommon power that targets self
    CardType.Power, CardRarity.Uncommon,
    TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<SleightOfFleshPower>(2)];

    protected override async Task OnPlay( //On play, gain sleight of flesh value 2
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await CreatureCmd.TriggerAnim(Owner.Creature, "PowerUp", Owner.Character.PowerUpAnimDelay);
        SleightOfFleshPower? sleightOfFleshPower = await PowerCmd.Apply<SleightOfFleshPower>(choiceContext, Owner.Creature, DynamicVars["SleightOfFleshPower"].BaseValue, Owner.Creature, this);
    }

    protected override void OnUpgrade() //on upgrade, reduce energy cost by 1 and increase power value by 1
    {
        DynamicVars["SleightOfFleshPower"].UpgradeValueBy(1);
        EnergyCost.UpgradeBy(-1); 
    }
}