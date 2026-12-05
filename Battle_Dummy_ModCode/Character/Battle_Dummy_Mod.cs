using BaseLib.Abstracts;
using BaseLib.Utils.NodeFactories;
using Battle_Dummy_Mod.Battle_Dummy_ModCode.Cards;
using Battle_Dummy_Mod.Battle_Dummy_ModCode.Extensions;
using Battle_Dummy_Mod.Battle_Dummy_ModCode.Relics;
using Godot;
using MegaCrit.Sts2.Core.Entities.Characters;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Relics;
using MegaCrit.Sts2.Core.Nodes.Combat;
using MegaCrit.Sts2.Core.Nodes.Vfx;

namespace Battle_Dummy_Mod.Battle_Dummy_ModCode.Character;

public class Battle_Dummy_Mod : PlaceholderCharacterModel
{
    public const string CharacterId = "Battle Dummy";

    public static readonly Color Color = new("6D4C41"); //Brown

    public override Color NameColor => Color;
    public override CharacterGender Gender => CharacterGender.Neutral;
    public override Color EnergyLabelOutlineColor => Color;
    public override Color DialogueColor => Color;
    public override VfxColor SpeechBubbleColor => VfxColor.Swamp;
    public override Color MapDrawingColor => Color;
    public override Color RemoteTargetingLineColor => Color;
    public override Color RemoteTargetingLineOutline => new("4F1D00");
    public override int StartingHp => 60;
    
    //public override bool HideFromVanillaCharacterSelect => true;
    public override bool AllowInVanillaRandomCharacterSelect => true;
    
    //public override bool HideInCompendium => false;

    public override IEnumerable<CardModel> StartingDeck =>
    [
        ModelDb.Card<StrikeDumy>(),
        ModelDb.Card<StrikeDumy>(),
        ModelDb.Card<StrikeDumy>(),
        ModelDb.Card<DefendDummy>(),
        ModelDb.Card<DefendDummy>(),
        ModelDb.Card<DefendDummy>(),
        ModelDb.Card<DefendDummy>(),
        ModelDb.Card<DefendDummy>(),
        ModelDb.Card<AnticipateDummy>(),
        ModelDb.Card<Provoke>()
    ];

    public override IReadOnlyList<RelicModel> StartingRelics =>
    [
        ModelDb.Relic<BattlewornSkull>()
    ];

    public override CardPoolModel CardPool => ModelDb.CardPool<Battle_Dummy_ModCardPool>();
    public override RelicPoolModel RelicPool => ModelDb.RelicPool<Battle_Dummy_ModRelicPool>();
    public override PotionPoolModel PotionPool => ModelDb.PotionPool<Battle_Dummy_ModPotionPool>();

    /*  PlaceholderCharacterModel will utilize placeholder basegame assets for most of your character assets until you
        override all the other methods that define those assets.
        These are just some of the simplest assets, given some placeholders to differentiate your character with.
        You don't have to, but you're suggested to rename these images. */
    public override Control CustomIcon
    {
        get
        {
            var icon = NodeFactory<Control>.CreateFromResource(CustomIconTexturePath);
            icon.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
            return icon;
        }
    }

    public override string CustomIconTexturePath => "character_icon_dummy.png".CharacterUiPath();
    public override string CustomIconOutlineTexturePath => "character_icon_dummy_outline.png".CharacterUiPath();
    public override string CustomCharacterSelectIconPath => "char_select_dummy.png".CharacterUiPath();
    public override string CustomCharacterSelectLockedIconPath => "char_select_dummy_locked.png".CharacterUiPath();
    public override string CustomMapMarkerPath => "map_marker_dummy.png".CharacterUiPath();
    
    public override string CustomArmPointingTexturePath => "multiplayer_hand_dummy_point.png".CharacterUiPath();
    public override string CustomArmRockTexturePath => "multiplayer_hand_dummy_rock.png".CharacterUiPath();
    public override string CustomArmPaperTexturePath => "multiplayer_hand_dummy_paper.png".CharacterUiPath();
    public override string CustomArmScissorsTexturePath => "multiplayer_hand_dummy_scissors.png".CharacterUiPath();
    
    public override string CustomVisualPath => "creature_visuals/battle_dummy.tscn".ScenePath();
    public override string CustomMerchantAnimPath => "merchant/battle_dummy_merchant.tscn".ScenePath();
    public override string CustomIconPath => "character_icons/battle_dummy_icon.tscn".ScenePath();
    public override string CustomCharacterSelectBg => "screens/char_select/battle_dummy.tscn".ScenePath();
    public override string CustomRestSiteAnimPath => "rest_site/battle_dummy_rest_site.tscn".ScenePath();
}