using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Hooks;
using MegaCrit.Sts2.Core.Models;

namespace Battle_Dummy_Mod.Battle_Dummy_ModCode.Abstracts;

public interface ISwapHooks
{
    public Task AfterSwap(ICombatState combatState, PlayerChoiceContext choiceContext, Player swappee, AbstractModel? source)
    {
        return Task.CompletedTask;
    }
    
    public Task BeforeSwap(ICombatState combatState, PlayerChoiceContext choiceContext, Player swapper, AbstractModel? source)
    {
        return Task.CompletedTask;
    }
}