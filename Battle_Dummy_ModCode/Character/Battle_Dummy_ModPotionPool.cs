using BaseLib.Abstracts;
using Battle_Dummy_Mod.Battle_Dummy_ModCode.Extensions;
using Godot;

namespace Battle_Dummy_Mod.Battle_Dummy_ModCode.Character;

public class Battle_Dummy_ModPotionPool : CustomPotionPoolModel
{
    public override Color LabOutlineColor => Battle_Dummy_Mod.Color;


    public override string BigEnergyIconPath => "charui/big_energy.png".ImagePath();
    public override string TextEnergyIconPath => "charui/text_energy.png".ImagePath();
}