using Battle_Dummy_Mod.Battle_Dummy_ModCode.Powers;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Random;
using MegaCrit.Sts2.Core.ValueProps;

namespace Battle_Dummy_Mod.Battle_Dummy_ModCode.Powers;

public class TemporalFormPower() : Battle_Dummy_ModPower
{
    public override PowerType Type =>
        PowerType.Buff;

    public override PowerStackType StackType =>
        PowerStackType.Counter;

    protected override object InitInternalData() => new Data();

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<SlowPower>()];
    
    public class Data
    {
        public readonly Dictionary<CardModel, int> AmountsForPlayedCards = new ();
    }
    
    public override Task BeforeCardPlayed(CardPlay cardPlay)
    {
        if (cardPlay.Card.Owner != Owner.Player)
            return Task.CompletedTask;
        GetInternalData<Data>().AmountsForPlayedCards.Add(cardPlay.Card, Amount);
        return Task.CompletedTask;
    }
    
    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        int amount;
        if (cardPlay.Card.Owner != Owner.Player || !GetInternalData<Data>().AmountsForPlayedCards.Remove(cardPlay.Card, out amount) || amount <= 0)
            return;
        await Cmd.CustomScaledWait(0.1f, 0.2f);
        Rng combatTargets = Owner.Player.RunState.Rng.CombatTargets;
        ICombatState? combatState = Owner.CombatState;
        object items = combatState?.HittableEnemies ?? Array.Empty<Creature>();
        Creature? target = combatTargets.NextItem((IEnumerable<Creature>) items);
        if (target == null)
            return;
        await CreatureCmd.TriggerAnim(Owner, "Cast", Owner.Player.Character.CastAnimDelay);
        SlowPowerDummy? slowPower = await PowerCmd.Apply<SlowPowerDummy>(choiceContext, target, amount, Owner, null);
    }
}