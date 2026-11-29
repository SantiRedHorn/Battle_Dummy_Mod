using Battle_Dummy_Mod.Battle_Dummy_ModCode.Commands;
using Battle_Dummy_Mod.Battle_Dummy_ModCode.Utils;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Runs;

namespace Battle_Dummy_Mod.Battle_Dummy_ModCode.Powers;

public class HandsOnLearningPower : Battle_Dummy_ModPower
{
    public override PowerType Type =>
        PowerType.Buff;

    public override PowerStackType StackType =>
        PowerStackType.Counter;
    
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.Static(Battle_Dummy_ModTip.Swap)];
    
    public override async Task AfterPlayerTurnStartLate(PlayerChoiceContext choiceContext, Player player)
    {
        if(Owner.CombatState == null) return;
        List<Player> allies = Owner.CombatState.Players.Where(c => c.Creature.IsAlive).ToList();
        if (player != allies.Last() || allies.Count == 0)
            return;
        MainFile.Logger.Info($"Player turn: {player.NetId}");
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
        Player? thisPlayer = allies1.FirstOrDefault(p=> p.Creature == Owner);
        if (thisPlayer == null) return;
        MainFile.Logger.Info("Before triggering swap");
        if (thisPlayer == player) //this looks confusing, but it's checking if the list player is the player who owns the power.
        {
            MainFile.Logger.Info($"Local id: {RunManager.Instance.NetService.NetId}, chooser: {thisPlayer.NetId}");
            await SwapCmd.Swap(choiceContext, thisPlayer, Amount, this); //custom code -> SwapCmd.cs
            MainFile.Logger.Info("Done awaiting Swap player-owner");
        }
        else //if this player somehow isn't the owner, but is still going to be called... probably dont need it..? but I wouldnt remove it to be safe
        {
            MainFile.Logger.Info($"Local id: {RunManager.Instance.NetService.NetId}, chooser: {thisPlayer.NetId}");
            BranchingPlayerChoiceContext swappeeBranch = new BranchingPlayerChoiceContext(RunManager.Instance.NetService.NetId, choiceContext);
            await swappeeBranch.AssignTaskAndWaitForPauseOrCompletion(SwapCmd.Swap(swappeeBranch, thisPlayer, Amount, this));
            MainFile.Logger.Info("Done awaiting Swap non-owner");
        }
        MainFile.Logger.Info("After Swap occurred");
    }

    public override Decimal ModifyHandDraw(Player player, Decimal count)
    {
        return player != Owner.Player ? count : count + Amount;
    }
}