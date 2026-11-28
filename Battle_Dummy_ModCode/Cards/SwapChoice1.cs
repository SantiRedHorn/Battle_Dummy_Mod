using BaseLib.Utils;
using Battle_Dummy_Mod.Battle_Dummy_ModCode.Cards;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.CardPools;

namespace Battle_Dummy_Mod.Battle_Dummy_ModCode.Cards;

[Pool(typeof(TokenCardPool))]

public class SwapChoice1() : Battle_Dummy_ModCard(0,
    CardType.None, CardRarity.Token,
    TargetType.None)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new StringVar("Player")];
}