using MegaCrit.Sts2.Core.Localization.DynamicVars;
using BaseLib.Extensions;

namespace Battle_Dummy_Mod.Battle_Dummy_ModCode.Cards.Variables;

public class SwapVar(string name, decimal swapAmount) : DynamicVar(name, swapAmount)
{
    public const string Key = "Swap";

    public SwapVar(decimal swapAmount) : this(Key, swapAmount)
    {
        this.WithTooltip();
    }
}