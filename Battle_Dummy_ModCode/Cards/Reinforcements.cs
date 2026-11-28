using System.Diagnostics;
using Battle_Dummy_Mod.Battle_Dummy_ModCode.Cards;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;

namespace Battle_Dummy_Mod.Battle_Dummy_ModCode.Cards;

public class Reinforcements() : Battle_Dummy_ModCard(2, //2 Energy cost uncommon power that targets all allies
    CardType.Power, CardRarity.Uncommon,
    TargetType.AllAllies)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<DexterityPower>("SelfDex",2), new PowerVar<DexterityPower>("AllyDex",1)]; //Sets self dex gain value to 2 and ally dex gain to 1

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<DexterityPower>()]; //Sets hover tip for dex
    
    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        Debug.Assert(play.Target != null);
        await CreatureCmd.TriggerAnim(Owner.Creature, "PowerUp", Owner.Character.PowerUpAnimDelay);
        DexterityPower? dexteritySelfPower = await PowerCmd.Apply<DexterityPower>(choiceContext, Owner.Creature, DynamicVars["AllyDex"].BaseValue, Owner.Creature, this);
        IReadOnlyList<DexterityPower> dexterityPowerList = await PowerCmd.Apply<DexterityPower>(choiceContext, CombatState?.PlayerCreatures, DynamicVars["AllyDex"].BaseValue, Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
        EnergyCost.UpgradeBy(-1); //on upgrade, reduce energy cost by 1
    }
}