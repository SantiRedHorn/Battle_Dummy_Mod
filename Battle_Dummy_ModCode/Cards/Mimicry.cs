using System.Diagnostics;
using Battle_Dummy_Mod.Battle_Dummy_ModCode.Cards;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace Battle_Dummy_Mod.Battle_Dummy_ModCode.Cards;

public class Mimicry() : Battle_Dummy_ModCard(2, //2 Energy cost rare skill that targets all allies
    CardType.Skill, CardRarity.Rare,
    TargetType.AllAllies)
{
    public override bool GainsBlock => true;
    
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust]; //Sets exhaust
    
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        ..MakeCalculatedBlock(0, (card, target) => card.Owner.Creature.Block)];
    
    //protected override IEnumerable<DynamicVar> CanonicalVars => [new CalculationBaseVar(0), new CalculationExtraVar(1), //base block 0, adds 1 block per target block
        //new CalculatedBlockVar(ValueProp.Move).WithMultiplier((card, _) => card.Owner.Creature.Block)];

    protected override async Task OnPlay( //on play, gives half of current block to all other allies
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        Decimal amountToGive = DynamicVars.CalculatedBlock.Calculate(Owner.Creature) * 0.5M;
        if (amountToGive < 1M)
            return;
        Debug.Assert(CombatState != null, nameof(CombatState) + " != null");
        IEnumerable<Creature> creatures = CombatState.GetTeammatesOf(Owner.Creature).Where(c => c.IsAlive && c.IsPlayer && c.Player != Owner);
        foreach (Creature c in creatures)
        {
            Decimal num = await CreatureCmd.GainBlock(c, amountToGive, ValueProp.Move, play, true);
        }
    }

    protected override void OnUpgrade() 
    {
        EnergyCost.UpgradeBy(-1); //on upgrade, reduce energy cost by 1
    }
}