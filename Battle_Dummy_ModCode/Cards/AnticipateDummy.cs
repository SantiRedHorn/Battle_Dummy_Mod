using BaseLib.Abstracts;
using Battle_Dummy_Mod.Battle_Dummy_ModCode.Cards;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;

namespace Battle_Dummy_Mod.Battle_Dummy_ModCode.Cards;

public class AnticipateDummy() : Battle_Dummy_ModCard(0, //0 Energy cost basic skill that targets self
    CardType.Skill, CardRarity.Basic,
    TargetType.Self), ITranscendenceCard
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<DexterityPower>(2)]; //Sets temp dex gain value to 2
    
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<DexterityPower>()]; //Sets hover tip for dex

    protected override async Task OnPlay( //player gains 2 temp dex for a turn
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await CreatureCmd.TriggerAnim(Owner.Creature, "Cast", Owner.Character.CastAnimDelay);
        AnticipatePower? anticipatePower = await PowerCmd.Apply<AnticipatePower>(choiceContext, Owner.Creature, DynamicVars.Dexterity.BaseValue, Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Dexterity.UpgradeValueBy(1); //+1 temp dex on upgrade
    }
    
    public CardModel GetTranscendenceTransformedCard() => ModelDb.Card<FancyFootwork>(); //This card is upgraded by Archaic Tooth
}