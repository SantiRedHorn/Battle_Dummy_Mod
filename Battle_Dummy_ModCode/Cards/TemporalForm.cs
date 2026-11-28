using Battle_Dummy_Mod.Battle_Dummy_ModCode.Cards;
using Battle_Dummy_Mod.Battle_Dummy_ModCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;

namespace Battle_Dummy_Mod.Battle_Dummy_ModCode.Cards;

public class TemporalForm() : Battle_Dummy_ModCard(3, //3 Energy cost rare power that targets self
    CardType.Power, CardRarity.Rare,
    TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<TemporalFormPower>(1)];

    protected override async Task OnPlay( //on play, apply temporal form power, which applies 1/2 slow whenever you play a card
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await CreatureCmd.TriggerAnim(Owner.Creature, "PowerUp", Owner.Character.PowerUpAnimDelay);
        TemporalFormPower? temporalFormPower = await PowerCmd.Apply<TemporalFormPower>(choiceContext, Owner.Creature, DynamicVars["TemporalFormPower"].BaseValue, Owner.Creature, this); 
    }

    protected override void OnUpgrade() //on upgrade, apply 1 more slow
    {
        DynamicVars["TemporalFormPower"].UpgradeValueBy(1);
    }
}