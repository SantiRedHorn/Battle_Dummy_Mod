using System.Diagnostics;
using Battle_Dummy_Mod.Battle_Dummy_ModCode.Abstracts;
using Battle_Dummy_Mod.Battle_Dummy_ModCode.Utils;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;

namespace Battle_Dummy_Mod.Battle_Dummy_ModCode.Powers;

public class RallyingCryPower : Battle_Dummy_ModPower, ISwapHooks
{
    public override PowerType Type =>
        PowerType.Buff;

    public override PowerStackType StackType =>
        PowerStackType.Counter;
    
    protected override object InitInternalData() => new Data();
    
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.Static(Battle_Dummy_ModTip.Swap)];

    public async Task BeforeSwap(ICombatState combatState, PlayerChoiceContext context, Player? swapper, AbstractModel? source)
    {
        MainFile.Logger.Info("Before Swap is being called");
        Debug.Assert(swapper != null, nameof(swapper) + " != null");
        if (swapper.Creature != Owner)
        {
            MainFile.Logger.Info("WRONG PLAYERRRRRRRRRRRR");
            return;
        }
        MainFile.Logger.Info("If you see this, strength should have been added");
        Data internalData = GetInternalData<Data>();
        if (internalData.TriggeredThisTurn)
            return;
        internalData.TriggeredThisTurn = true;
        Flash();
        foreach (Creature creature in combatState.GetTeammatesOf(swapper.Creature).Where( c => c.IsAlive && c.IsPlayer && c.Player != Owner.Player))
        {
            PowerModel? strengthPower = await PowerCmd.Apply<StrengthPower>(context, creature, Amount, Owner, null);
            MainFile.Logger.Info($"Added strength to: {creature.Name}");
        }
    }
    
    public override Task BeforeSideTurnStart(
        PlayerChoiceContext choiceContext,
        CombatSide side,
        IReadOnlyList<Creature> participants,
        ICombatState combatState)
    {
        if (!participants.Contains(Owner))
            return Task.CompletedTask;
        GetInternalData<Data>().TriggeredThisTurn = false;
        return Task.CompletedTask;
    }

    public class Data
    {
        public bool TriggeredThisTurn;
    }
}