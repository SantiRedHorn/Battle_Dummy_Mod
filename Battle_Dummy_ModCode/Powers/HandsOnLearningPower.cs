using System.Diagnostics;
using Battle_Dummy_Mod.Battle_Dummy_ModCode.Commands;
using Battle_Dummy_Mod.Battle_Dummy_ModCode.Utils;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Runs;

namespace Battle_Dummy_Mod.Battle_Dummy_ModCode.Powers;

/// <summary>Known bug: if multiple players have this power, it multiplies the swaps by players that have this power</summary>

public class HandsOnLearningPower : Battle_Dummy_ModPower
{
    public override PowerType Type =>
        PowerType.Buff;

    public override PowerStackType StackType =>
        PowerStackType.Counter;
    
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.Static(Battle_Dummy_ModTip.Swap)];
    
    public override async Task AfterPlayerTurnStartLate(PlayerChoiceContext choiceContext, Player player)
    {
        Debug.Assert(Owner.CombatState != null);
        List<Player> allies = Owner.CombatState.Players.Where(c => c.Creature.IsAlive).ToList();
        if (player != allies.Last())
            return;
        MainFile.Logger.Info($"Player turn: {player.NetId}");
        MainFile.Logger.Info("Before triggering swap");
        List<Player> allies1 = new ();
        foreach (Player p in allies)
        {
            MainFile.Logger.Info($"Checking player: {p.NetId}");
            if (p.Creature.HasPower<HandsOnLearningPower>())
            {
                allies1.Add(p);
                MainFile.Logger.Info($"Adding player: {p.NetId}");
            }
        }
        foreach (Player swappee in allies1)
        {
            MainFile.Logger.Info($"Swapping triggering for player {swappee.NetId}");
            if (swappee == player)
            {
                MainFile.Logger.Info($"Local id: {RunManager.Instance.NetService.NetId}, chooser: {swappee.NetId}");
                await SwapCmd.Swap(choiceContext, swappee, Amount, this); //custom code -> SwapCmd.cs
                MainFile.Logger.Info("Done awaiting Swap player-owner");
            }
            else
            {
                MainFile.Logger.Info($"Local id: {RunManager.Instance.NetService.NetId}, chooser: {swappee.NetId}");
                BranchingPlayerChoiceContext swappeeBranch =
                    new BranchingPlayerChoiceContext(RunManager.Instance.NetService.NetId, choiceContext);
                await swappeeBranch.AssignTaskAndWaitForPauseOrCompletion(SwapCmd.Swap(swappeeBranch, swappee, Amount, this));
                MainFile.Logger.Info("Done awaiting Swap non-owner");
            }
        }
        MainFile.Logger.Info("After Swap occurred");
    }

    public override Decimal ModifyHandDraw(Player player, Decimal count)
    {
        return player != Owner.Player ? count : count + Amount;
    }
}