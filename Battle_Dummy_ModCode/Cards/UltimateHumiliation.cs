using Battle_Dummy_Mod.Battle_Dummy_ModCode.Cards;
using Battle_Dummy_Mod.Battle_Dummy_ModCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.MonsterMoves.Intents;

namespace Battle_Dummy_Mod.Battle_Dummy_ModCode.Cards;

public class UltimateHumiliation() : Battle_Dummy_ModCard(2, //2 Energy cost rare skill that targets self
    CardType.Skill, CardRarity.Rare,
    TargetType.Self)
{
    public const string _turnsKey = "Turns"; //I don't know what this is for but bomb had it
    
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust]; //Sets exhaust
    
    protected override IEnumerable<DynamicVar> CanonicalVars => [new ("Turns", 2), new PowerVar<DoomPower>(16), //Variables for localization only
        new ("Power", 3), new PowerVar<PoisonPower>(6)];

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<PoisonPower>(), HoverTipFactory.FromPower<WeakPower>(),
        HoverTipFactory.FromPower<VulnerablePower>(), HoverTipFactory.FromPower<FrailPower>(), HoverTipFactory.FromPower<DoomPower>()];             //Tooltips

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await CreatureCmd.TriggerAnim(Owner.Creature, "PowerUp", Owner.Character.PowerUpAnimDelay);
        PowerModel? humiliationPower = await PowerCmd.Apply<HumiliationPower>(choiceContext, Owner.Creature, DynamicVars["Turns"].BaseValue, Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
        EnergyCost.UpgradeBy(-1);
    }
}