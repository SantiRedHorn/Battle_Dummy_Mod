using BaseLib.Extensions;
using Battle_Dummy_Mod.Battle_Dummy_ModCode.Cards;
using Battle_Dummy_Mod.Battle_Dummy_ModCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace Battle_Dummy_Mod.Battle_Dummy_ModCode.Cards;

public class HandsOnLearning() : Battle_Dummy_ModCard(1, //1 Energy cost rare power that targets self
    CardType.Power, CardRarity.Rare,
    TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new CardsVar(1), //Sets draw to 1 and swap to 1 (for card text)
        new DynamicVar("Swap", 1).WithTooltip("BATTLE_DUMMY_MOD-SWAP_DYNAMIC")];

    protected override async Task OnPlay( //on play, gain +1 draw a turn and swap 1 at the beginning of each turn
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await CreatureCmd.TriggerAnim(Owner.Creature, "PowerUp", Owner.Character.PowerUpAnimDelay);
        HandsOnLearningPower? handsOnLearningPower = await PowerCmd.Apply<HandsOnLearningPower>(choiceContext, Owner.Creature, 1, Owner.Creature, this);
    }

    protected override void OnUpgrade() //on upgrade, gain innate
    {
        AddKeyword(CardKeyword.Innate);
    }
}