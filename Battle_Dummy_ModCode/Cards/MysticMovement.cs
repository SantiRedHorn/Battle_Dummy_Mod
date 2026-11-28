using BaseLib.Extensions;
using Battle_Dummy_Mod.Battle_Dummy_ModCode.Cards;
using Battle_Dummy_Mod.Battle_Dummy_ModCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace Battle_Dummy_Mod.Battle_Dummy_ModCode.Cards;

public class MysticMovement() : Battle_Dummy_ModCard(3, //3 Energy cost uncommon power that targets self
    CardType.Power, CardRarity.Rare,
    TargetType.Self)
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromKeyword(CardKeyword.Ethereal)]; //Sets hover tip for ethereal
    
    protected override IEnumerable<DynamicVar> CanonicalVars => [];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await CreatureCmd.TriggerAnim(Owner.Creature, "PowerUp", Owner.Character.PowerUpAnimDelay);
        MysticMovementPower? mysticMovementPower = await PowerCmd.Apply<MysticMovementPower>(choiceContext, Owner.Creature, 1, Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
        EnergyCost.UpgradeBy(-1); //on upgrade, reduce cost by 1
    }
}