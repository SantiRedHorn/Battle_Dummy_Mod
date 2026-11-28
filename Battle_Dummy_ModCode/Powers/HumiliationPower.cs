using Battle_Dummy_Mod.Battle_Dummy_ModCode.Powers;
using Godot;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using MegaCrit.Sts2.Core.Nodes.Vfx;

namespace Battle_Dummy_Mod.Battle_Dummy_ModCode.Powers;

public class HumiliationPower() : Battle_Dummy_ModPower
{
    public override PowerType Type =>
        PowerType.Buff;

    public override PowerStackType StackType =>
        PowerStackType.Counter;

    public override PowerInstanceType InstanceType =>
        PowerInstanceType.Instanced;

    protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<DoomPower>(10), //Variables for localization only
        new ("Power", 3), new PowerVar<PoisonPower>(6)];
    
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<PoisonPower>(), HoverTipFactory.FromPower<WeakPower>(),
        HoverTipFactory.FromPower<VulnerablePower>(), HoverTipFactory.FromPower<FrailPower>(), HoverTipFactory.FromPower<DoomPower>()];             //Tooltips
    
    public override async Task AfterSideTurnStart(
        CombatSide side,
        IReadOnlyList<Creature> participants,
        ICombatState combatState)
    {
        if (!participants.Contains(Owner))
            return;
        if (Amount > 1)
        {
            await PowerCmd.Decrement(this);
        }
        else
        {
            Flash();
            await Cmd.CustomScaledWait(0.2f, 0.4f);
            foreach (Creature hittableEnemy in CombatState.HittableEnemies)
            {
                NCombatRoom? instance = NCombatRoom.Instance;
                instance?.CombatVfxContainer.AddChildSafely(NFireSmokePuffVfx.Create(hittableEnemy));
            }
            
            await Cmd.CustomScaledWait(0.2f, 0.4f);
            IReadOnlyList<VulnerablePower> vulnerablePowerList = await PowerCmd.Apply<VulnerablePower>(new BlockingPlayerChoiceContext(), CombatState.HittableEnemies, 3, Owner, null);
            IReadOnlyList<WeakPower> weakPowerList = await PowerCmd.Apply<WeakPower>(new BlockingPlayerChoiceContext(), CombatState.HittableEnemies, 3, Owner, null);
            IReadOnlyList<FrailPower> frailPowerList = await PowerCmd.Apply<FrailPower>(new BlockingPlayerChoiceContext(), CombatState.HittableEnemies, 3, Owner, null);
            IReadOnlyList<PoisonPower> poisonPowerList = await PowerCmd.Apply<PoisonPower>(new BlockingPlayerChoiceContext(), CombatState.HittableEnemies, 6, Owner, null);
            IReadOnlyList<DoomPower> doomPowerList = await PowerCmd.Apply<DoomPower>(new BlockingPlayerChoiceContext(), CombatState.HittableEnemies, 16, Owner, null);
            await PowerCmd.Remove(this);
        }
    }
}