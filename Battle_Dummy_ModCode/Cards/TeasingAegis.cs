using System.Diagnostics;
using Battle_Dummy_Mod.Battle_Dummy_ModCode.Cards;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;

namespace Battle_Dummy_Mod.Battle_Dummy_ModCode.Cards;

public class TeasingAegis() : Battle_Dummy_ModCard(1, //1 Energy cost uncommon skill that targets all enemies
    CardType.Skill, CardRarity.Uncommon,
    TargetType.AllEnemies)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new BlockVar(3, ValueProp.Move), new ("Frail", 1)]; //Sets block value to 3 and frail value to 1
    
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<FrailPower>()]; //Sets hover tip for frail
    
    protected override async Task OnPlay( //On play, gain 3 block twice and apply 1 Frail to all enemies
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        for (int i = 0; i < 2; ++i)
        {
            Decimal num = await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, play, true); 
        }
        IReadOnlyList<FrailPower> frailPowerList = await PowerCmd.Apply<FrailPower>(choiceContext, CombatState?.HittableEnemies, DynamicVars["Frail"].BaseValue, Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Block.UpgradeValueBy(1); //Upgrade adds 1 block value
        DynamicVars["Frail"].UpgradeValueBy(1); //Upgrade adds 1 frail value
    }
}