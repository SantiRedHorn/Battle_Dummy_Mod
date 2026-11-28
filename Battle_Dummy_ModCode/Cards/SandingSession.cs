using Battle_Dummy_Mod.Battle_Dummy_ModCode.Cards;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;

namespace Battle_Dummy_Mod.Battle_Dummy_ModCode.Cards;

public class SandingSession() : Battle_Dummy_ModCard(2, //2 Energy cost uncommon power that targets self
    CardType.Power, CardRarity.Uncommon,
    TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<StrengthPower>(2), new EnergyVar(1)]; //sets strength loss to 2 and energy gain to 1
    
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [EnergyHoverTip]; //Sets hover tip for energy

    protected override async Task OnPlay( //Gain friendship power 
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await CreatureCmd.TriggerAnim(Owner.Creature, "PowerUp", Owner.Character.PowerUpAnimDelay);
        StrengthPower? strengthPower = await PowerCmd.Apply<StrengthPower>(choiceContext, Owner.Creature, -DynamicVars.Strength.BaseValue, Owner.Creature, this);
        FriendshipPower? friendshipPower = await PowerCmd.Apply<FriendshipPower>(choiceContext, Owner.Creature, DynamicVars.Energy.BaseValue, Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Energy.UpgradeValueBy(1); //On upgrade, increase energy gain by 1
    }
}