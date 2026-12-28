namespace Triforge.RomData;

/// <summary>
/// The Russian translation's text (Chief-Net, over the USA version): the USA's codes and places, its own letters. Three
/// capitals and one small letter have no picture of their own: the translation writes them with the digits that look like
/// them (0 for O, 3 for Ze, 6 for the small Be), and A, Ve and Ha with the buttons' letters. Y stays the button's.
/// </summary>
internal static partial class TextLanguages
{
    private static TextLanguage s_ru;

    // (made when asked: another file of this class, its statics come in no set order)
    private static TextLanguage LangRU => s_ru ??= new()
    {
        Alphabet = new string[] { "\u0411", "\u0413", "\u0414", "\u0415", "\u0416", "\u0418", "\u0419", "\u041a", "\u041b", "\u041c", "\u041d", "\u041f", "\u0420", "\u0421", "\u0422", "\u0423", "\u0424", "\u0426", "\u0427", "\u0428", "\u0429", "\u042a", "\u042b", "\u042c", "\u042d", "\u042e", "\u042f", "\u0430", "\u0432", "\u0433", "\u0434", "\u0435", "\u0436", "\u0437", "\u0438", "\u0439", "\u043a", "\u043b", "\u043c", "\u043d", "\u043e", "\u043f", "\u0440", "\u0441", "\u0442", "\u0443", "\u0444", "\u0445", "\u0446", "\u0447", "\u0448", "\u0449", "0", "1", "2", "3", "4", "5", "6", "7", "8", "9", "!", "?", "-", ".", ",", "\u044c", ">", "(", ")", "[Ankh]", "[Waves]", "[Snake]", "[LinkL]", "[LinkR]", "\"", "[Up]", "[Down]", "\u044b", "\u044d", "\u044a", "[1HeartL]", "[1HeartR]", "[2HeartL]", "[3HeartL]", "[3HeartR]", "[4HeartL]", "[4HeartR]", " ", "<", "\u0410", "\u0412", "\u0425", "[Y]", "\u0451", "\u044e", "\u044f", ":" },
        DictionaryPointers = 0x8EC703, DictionaryCount = 97,   // its words: read from the ROM (Text.ReadDictionary)
        CommandLengths = LangUS.CommandLengths,
        CommandNames = LangUS.CommandNames,
        RomAddrs = LangUS.RomAddrs,
        CommandStart = 0x67, SwitchBank = 0x80, Finish = 0xff, DictBaseEnc = 0x88, DictBaseDec = 0x88,
        EscapeCharacter = -1, NewEncoder = false,
    };
}
