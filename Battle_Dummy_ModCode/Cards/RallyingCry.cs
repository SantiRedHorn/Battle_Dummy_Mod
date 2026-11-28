using Battle_Dummy_Mod.Battle_Dummy_ModCode.Cards;
using Battle_Dummy_Mod.Battle_Dummy_ModCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;

namespace Battle_Dummy_Mod.Battle_Dummy_ModCode.Cards;

public class RallyingCry() : Battle_Dummy_ModCard(2, //2 Energy cost rare power that targets self
    CardType.Power, CardRarity.Rare,
    TargetType.Self)
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<StrengthPower>()]; //Sets hover tip for strength
    
    protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<StrengthPower>(1)]; //Sets strength gain value to 1

    protected override async Task OnPlay( //on play, gain power to give allies 1/2 strength the first time you swap each turn
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await CreatureCmd.TriggerAnim(Owner.Creature, "PowerUp", Owner.Character.PowerUpAnimDelay);
        RallyingCryPower? rallyingCryPower = await PowerCmd.Apply<RallyingCryPower>(choiceContext, Owner.Creature, DynamicVars["StrengthPower"].BaseValue, Owner.Creature, this);
    }

    protected override void OnUpgrade() //on upgrade, increase ally strength gain by 1
    {
        DynamicVars.Strength.UpgradeValueBy(1);
    }
}