using Battle_Dummy_Mod.Battle_Dummy_ModCode.Commands;
using Battle_Dummy_Mod.Battle_Dummy_ModCode.Utils;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;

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
        if (player != Owner.Player)
            return;
        MainFile.Logger.Info("Before triggering swap");
        await SwapCmd.Swap(choiceContext, player, Amount, this); //custom code -> SwapCmd.cs
        MainFile.Logger.Info("After Swap occurred");
    }

    public override Decimal ModifyHandDraw(Player player, Decimal count)
    {
        return player != Owner.Player ? count : count + Amount;
    }
}