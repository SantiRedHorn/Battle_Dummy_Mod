using BaseLib.Extensions;
using Battle_Dummy_Mod.Battle_Dummy_ModCode.Cards;
using Battle_Dummy_Mod.Battle_Dummy_ModCode.Cards.Variables;
using Battle_Dummy_Mod.Battle_Dummy_ModCode.Commands;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;

namespace Battle_Dummy_Mod.Battle_Dummy_ModCode.Cards;

public class NimbleStumps() : Battle_Dummy_ModCard(1, //1 Energy cost uncommon skill that targets self
    CardType.Skill, CardRarity.Uncommon,
    TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new CardsVar(1), //Sets draw to 1 and swap to 1
        new DynamicVar("Swap", 1).WithTooltip("BATTLE_DUMMY_MOD-SWAP_DYNAMIC")];

    protected override async Task OnPlay( //On play, draw 1 and swap 1
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        IEnumerable<CardModel> cardModels = await CardPileCmd.Draw(choiceContext, DynamicVars.Cards.BaseValue, Owner);
        await SwapCmd.Swap(choiceContext, Owner, DynamicVars["Swap"].BaseValue, this); //custom code -> SwapCmd.cs
    }

    protected override void OnUpgrade() //On uprade, draw +1 and swap +1
    {
        DynamicVars["Swap"].UpgradeValueBy(1);
        DynamicVars.Cards.UpgradeValueBy(1);
    }
}