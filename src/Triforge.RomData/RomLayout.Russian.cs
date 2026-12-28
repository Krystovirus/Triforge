namespace Triforge.RomData;

public sealed partial class RomLayout
{
    private static RomLayout s_ru;

    /// <summary>
    /// The Russian translation (Chief-Net) of the USA version: everything where the USA's is, its code the USA's; the
    /// tables of the code whose words it draws in its own letters are read from it (the HUD, the item menu, the file screens).
    /// </summary>
    public static RomLayout Ru => s_ru ??= Us.AsRussian();

    private RomLayout AsRussian()
    {
        var L = (RomLayout)MemberwiseClone();
        L.CodeTables = new Raw[]
        {
            new("kHudItemText", true, 0x8DF1C9, 320),
            new("kHudBottlesItemText", true, 0x8DF449, 128),
            new("kHudMushroomItemText", true, 0x8DF549, 16),
            new("kHudFluteItemText", true, 0x8DF569, 32),
            new("kHudMirrorItemText", true, 0x8DF5A9, 16),
            new("kHudBowItemText", true, 0x8DF5C9, 48),
            new("kHudGlovesText", true, 0x8DF931, 20),
            new("kHudAbilityText", true, 0x8DF959, 80),
            new("kHudEquipmentDungeonItemText", true, 0x8DED09, 16),
            new("kProgressIconPendantsBg", true, 0x8DE860, 90),
            new("kProgressIconCrystalsBg", true, 0x8DE914, 90),
            new("kSelectFile_Func3_Data", false, 0x8CDD6D, 253),
            new("kCopyFile_SelectionAndBlinker_Tab", false, 0x8CE047, 173),
            new("kCopyFile_TargetSelectionAndBlink_Tab0", false, 0x8CE0F4, 133),
            new("kCopyFile_TargetSelectionAndBlink_Tab2", false, 0x8CD42A, 65),   // (inside the next: its code reads them so)
            new("kKILLFile_ChooseTarget_Tab2", false, 0x8CD41E, 101),
            new("kNamePlayer_Tab3", false, 0x8CD935, 128),   // the name grid
        };
        L.CodeTablePrefixes = new Raw[]
        {
            new("kHudTilemapRightPart", true, 0x8DFE9D, 12),   // its first line: the word for LIFE, two tiles longer
        };
        L.CodeConstants = new (string, byte[])[]
        {
            // the file select's OPTIONS (the port's own entry) in its letters: the dialogue's codes of "Settings" in Russian
            ("kFileSelect_Options", new byte[] { 0x0a, 0x5b, 0x0d, 0x0e, 0x0c, 0x34, 0x06, 0x07, 0x05 }),
        };
        L.HudNoLatinLetters = true;
        return L;
    }
}
