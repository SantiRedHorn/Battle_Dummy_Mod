using Battle_Dummy_Mod.Battle_Dummy_ModCode.Cards;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.ValueProps;
using System.Linq;
using System.Threading.Tasks;

namespace Battle_Dummy_Mod.Battle_Dummy_ModCode.Cards;

public class CripplingBonk() : Battle_Dummy_ModCard(1, //1 Energy cost rare attack that targets one enemy
    CardType.Attack, CardRarity.Rare,
    TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(10, ValueProp.Move), new ("Multiplier", 1)];

    protected override async Task OnPlay( //on play, deal 10 damage and double the target's debuffs
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        ArgumentNullException.ThrowIfNull(play.Target);
        Dictionary<PowerModel, int>? debuffAmounts = play.Target.Powers.Where( (p => p.TypeForCurrentAmount == PowerType.Debuff)).Select<PowerModel, (PowerModel, int)>( p => ((PowerModel) p.ClonePreservingMutability(), p.Amount)).ToDictionary();
        
        foreach (KeyValuePair<PowerModel, int> keyValuePair1 in debuffAmounts) //identify the debuffs and fix internal things
        {
            ITemporaryPower? temporaryPower = keyValuePair1.Key as ITemporaryPower;
            if (temporaryPower != null)
            {
                KeyValuePair<PowerModel, int> keyValuePair2 = debuffAmounts.FirstOrDefault( p => p.Key.Id == temporaryPower.InternallyAppliedPower.Id);
                if (keyValuePair2.Key != null)
                    debuffAmounts[keyValuePair2.Key] += keyValuePair1.Value;
            }
        }
        
        AttackCommand attackCommand = await DamageCmd.Attack(DynamicVars.Damage.BaseValue).FromCard(this, play).Targeting(play.Target).WithHitFx("vfx/vfx_attack_slash").Execute(choiceContext);
        
        foreach (KeyValuePair<PowerModel, int> keyValuePair in debuffAmounts) //Apply the debuffs
        {
            if (keyValuePair.Value != 0)
            {
                PowerModel? instanceForStacking = PowerCmd.FindExistingInstanceForStacking(keyValuePair.Key, play.Target, keyValuePair.Key.Applier);
                if (instanceForStacking != null)
                {
                    int num = await PowerCmd.ModifyAmount(choiceContext, instanceForStacking, keyValuePair.Value*DynamicVars["Multiplier"]._baseValue, keyValuePair.Key.Applier, this);
                }
                else
                    await PowerCmd.Apply(choiceContext, (PowerModel) keyValuePair.Key.ClonePreservingMutability(), play.Target, keyValuePair.Value*DynamicVars["Multiplier"]._baseValue, keyValuePair.Key.Applier, this);
            }
        }
        debuffAmounts = null;
    }
    

    protected override void OnUpgrade() //On upgrade, triple instead of double
    {
        DynamicVars["Multiplier"].UpgradeValueBy(1);
    }
}