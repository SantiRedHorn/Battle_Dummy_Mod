using BaseLib.Abstracts;
using BaseLib.Extensions;
using BaseLib.Utils;
using Battle_Dummy_Mod.Battle_Dummy_ModCode.Character;
using Battle_Dummy_Mod.Battle_Dummy_ModCode.Extensions;

namespace Battle_Dummy_Mod.Battle_Dummy_ModCode.Potions;

[Pool(typeof(Battle_Dummy_ModPotionPool))]
public abstract class Battle_Dummy_ModPotion : CustomPotionModel
{
    public override string? CustomPackedImagePath =>
        $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".PotionImagePath();

    public override string? CustomPackedOutlinePath =>
        $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".PotionOutlineImagePath();
}