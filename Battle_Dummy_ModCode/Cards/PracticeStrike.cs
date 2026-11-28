using BaseLib.Extensions;
using Battle_Dummy_Mod.Battle_Dummy_ModCode.Cards;
using Battle_Dummy_Mod.Battle_Dummy_ModCode.Cards.Variables;
using Battle_Dummy_Mod.Battle_Dummy_ModCode.Commands;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace Battle_Dummy_Mod.Battle_Dummy_ModCode.Cards;

public class PracticeStrike() : Battle_Dummy_ModCard(1, //1 Energy cost common attack that targets one enemy
    CardType.Attack, CardRarity.Common,
    TargetType.AnyEnemy)
{
    protected override HashSet<CardTag> CanonicalTags => [CardTag.Strike]; //Sets strike interactions

    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(6, ValueProp.Move), //Sets damage to 6, draw to 1, & swap to 1
        new CardsVar(1), new DynamicVar("Swap", 1).WithTooltip("BATTLE_DUMMY_MOD-SWAP_DYNAMIC")];

    protected override async Task OnPlay( //Deal 6 damage, draw 1  card
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        ArgumentNullException.ThrowIfNull(play.Target);
        AttackCommand attackCommand = await DamageCmd.Attack(DynamicVars.Damage.BaseValue).FromCard(this, play).Targeting(play.Target).WithHitFx("vfx/vfx_attack_blunt", tmpSfx: "blunt_attack.mp3").Execute(choiceContext);
        IEnumerable<CardModel> cardModels = await CardPileCmd.Draw(choiceContext, DynamicVars.Cards.BaseValue, Owner);
        await SwapCmd.Swap(choiceContext, Owner, DynamicVars["Swap"].BaseValue, this); //custom code -> SwapCmd.cs
    }

    protected override void OnUpgrade() //On upgrade, damage + 2 & swap + 1
    {
        DynamicVars.Damage.UpgradeValueBy(2);
        DynamicVars["Swap"].UpgradeValueBy(1);
    }
}