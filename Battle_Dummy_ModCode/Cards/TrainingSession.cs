using System.Diagnostics;
using Battle_Dummy_Mod.Battle_Dummy_ModCode.Cards;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;

namespace Battle_Dummy_Mod.Battle_Dummy_ModCode.Cards;

public class TrainingSession() : Battle_Dummy_ModCard(3, //3 Energy cost uncommon power that targets all creatures except self
    CardType.Power, CardRarity.Uncommon,
    TargetType.AllAllies)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<StrengthPower>(3), new ("Frail", 2)];
    
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<FrailPower>(), //Sets hover tip for frail & strength
        HoverTipFactory.FromPower<StrengthPower>()];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        CombatState combatState = new CombatState();
        Debug.Assert(CombatState != null, nameof(CombatState) + " != null");
        IReadOnlyList<StrengthPower> strengthPowerList1 = await PowerCmd.Apply<StrengthPower>(choiceContext, CombatState.HittableEnemies, DynamicVars.Strength.BaseValue, Owner.Creature, this);
        IReadOnlyList<FrailPower> frailPowerList1 = await PowerCmd.Apply<FrailPower>(choiceContext, CombatState.HittableEnemies, DynamicVars["Frail"].BaseValue, Owner.Creature, this);
        foreach (Creature creature in CombatState.GetTeammatesOf(Owner.Creature).Where( c => c.IsAlive && c.IsPlayer && c.Player != Owner))
        {
            PowerModel? strengthPower = await PowerCmd.Apply<StrengthPower>(choiceContext, creature, DynamicVars.Strength.BaseValue, Owner.Creature, this);
            PowerModel? frailPower = await PowerCmd.Apply<FrailPower>(choiceContext, creature, DynamicVars["Frail"].BaseValue, Owner.Creature, this);
        }
    }

    protected override void OnUpgrade() //On upgrade, increase strength gain by 1 and frail gain by -1
    {
        DynamicVars["Frail"].UpgradeValueBy(-1);
        DynamicVars.Strength.UpgradeValueBy(1);
    }
}