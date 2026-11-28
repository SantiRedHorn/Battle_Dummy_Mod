using MegaCrit.Sts2.Core.Entities.Creatures;

namespace Battle_Dummy_Mod.Battle_Dummy_ModCode.Cards.Variables;

public class SwapResult
{
    public Creature? Creature { get; init; }

    /// <summary>
    /// The amount of cards that are swapped & swap source
    /// 0 if something blocks the swap.
    /// </summary>
    public Decimal Amount { get; init; }

    public SwapResult(Creature? creature, Decimal amount)
    {
        Creature = creature;
        Amount = amount;
    }
}