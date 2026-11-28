using BaseLib.Extensions;
using Battle_Dummy_Mod.Battle_Dummy_ModCode.Cards;
using Battle_Dummy_Mod.Battle_Dummy_ModCode.Cards.Variables;
using Battle_Dummy_Mod.Battle_Dummy_ModCode.Commands;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Multiplayer;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;

namespace Battle_Dummy_Mod.Battle_Dummy_ModCode.Cards;

public class Autotomize() : Battle_Dummy_ModCard(0, //0 Energy cost rare skill that targets self
    CardType.Skill, CardRarity.Rare,
    TargetType.Self)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust]; //Sets exhaust
    
    protected override IEnumerable<DynamicVar> CanonicalVars => [new EnergyVar(1), new CardsVar(2), //Sets frail, draw, swap, & energy variables
        new ("Frail", 2), new DynamicVar("Swap", 1).WithTooltip("BATTLE_DUMMY_MOD-SWAP_DYNAMIC")]; 
    
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<FrailPower>(), EnergyHoverTip]; //Sets hover tip for frail & energy

    protected override async Task OnPlay( //on play, draw 2, gain 1 energy, gain 2 frail, swap 1
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        IEnumerable<CardModel> cardModels = await CardPileCmd.Draw(choiceContext, DynamicVars.Cards.BaseValue, Owner);
        
        await PlayerCmd.GainEnergy(DynamicVars.Energy.IntValue, Owner);
        
        PowerModel? powerModel = await PowerCmd.Apply<FrailPower>(choiceContext, Owner.Creature, DynamicVars["Frail"].BaseValue, Owner.Creature, this);
        
        await SwapCmd.Swap(choiceContext, Owner, DynamicVars["Swap"].BaseValue, this); //custom code -> SwapCmd.cs
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Energy.UpgradeValueBy(1); //upgrade energy amount +1
        DynamicVars.Cards.UpgradeValueBy(1); //upgrade draw amount +1
    }
}