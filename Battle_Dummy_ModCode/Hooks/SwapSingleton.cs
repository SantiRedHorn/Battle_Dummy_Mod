using BaseLib.Abstracts;
using Battle_Dummy_Mod.Battle_Dummy_ModCode.Abstracts;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Hooks;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.SourceGeneration;

namespace Battle_Dummy_Mod.Battle_Dummy_ModCode.Hooks;

[GenerateSubtypes]
public abstract class SwapSingleton() : CustomSingletonModel(HookType.Combat), ISwapHooks
{
    public static async Task AfterSwap(ICombatState combatState, PlayerChoiceContext choiceContext, Player swappee, AbstractModel? source) //Hook needed for Trade Evolution & Mystic Movement
    {
        
        foreach (AbstractModel model in Hook.IterateCombatHookListeners(combatState))
        {
            if(model is not ISwapHooks swapModel) continue; // only if this model has the interface implemented continue
            choiceContext.PushModel(model);
            await swapModel.AfterSwap(combatState, choiceContext, swappee, source);
            model.InvokeExecutionFinished();
            choiceContext.PopModel(model);
        }
    }

    public static async Task BeforeSwap(ICombatState combatState, PlayerChoiceContext choiceContext, Player swapper, AbstractModel? source) //Hook needed for Rallying Cry
    {
        foreach (AbstractModel model in Hook.IterateCombatHookListeners(combatState))
        {
            if (model is not ISwapHooks swapModel) continue; // only if this model has the interface implemented continue
            choiceContext.PushModel(model);
            await swapModel.BeforeSwap(combatState, choiceContext, swapper, source);
            model.InvokeExecutionFinished();
            choiceContext.PopModel(model);
        }
    }
    
}