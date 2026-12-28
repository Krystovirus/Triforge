namespace Triforge.Zelda1.UI;

/// <summary>
/// The words of the game's own menus. They are written with the cartridge's letters: in a translation that has its language's,
/// they are in that language too.
/// </summary>
internal static class Words
{
    // The Russian translation's letters: the Latin ones that look the same, and those it put in place of other signs.
    private const string Alike = "АAВBЕEЗ3КKМMНHОOРPСCТTУYХX";
    private const string Own = "БГДЖИЛПЮФЦЧШЩЬЫЪ";
    private const int FirstOwn = 0x30;

    private static readonly Dictionary<string, string> s_russian = new()
    {
        ["- s e l e c t -"] = " - В Ы Б О Р -", [" name "] = " ИМЯ ", [" life "] = " ЖИЗНЬ ",
        ["register your name"] = "НОВАЯ ИГРА", ["elimination mode"] = "УДАЛИТЬ ИГРУ",
        ["Elimination  Mode"] = " УДАЛИТЬ  ИГРУ  ", ["Elimination End"] = "НАЗАД",
        ["Press Start To Register"] = "START - НАЧАТЬ",
        ["Continue"] = "ПРОДОЛЖИТЬ", ["Save"] = "СОХРАНИТЬ", ["Retry"] = "НЕ СОХРАНЯТЬ", ["game over"] = "КОНЕЦ ИГРЫ",
        ["link"] = "ЛИНК", ["page"] = "СТРАНИЦА", ["level-"] = "УРОВЕНЬ-", ["-life-"] = "-ЖИЗНЬ-",
        ["inventory"] = "ИНВЕНТАРЬ", ["use b button"] = "НА КНОПКЕ B", ["for this"] = "", ["map"] = "КАРТА", ["compass"] = "КОМПАС", ["triforce"] = "ТРИФОРС",
    };

    [Triforge.Classic.Unkept] private static bool s_russianLetters;

    /// <summary>The language of the cartridge's letters ("ru"; any other: the original's).</summary>
    public static void Use(string language) => s_russianLetters = language == "ru";

    public static string Say(string english) => s_russianLetters && s_russian.TryGetValue(english, out var said) ? said : english;

    /// <summary>The letters a name is written with: rows of as many, the empty ones between them.</summary>
    public static string[] Letters => s_russianLetters
        ? ["А Б В Г Д Е Ж З И Й К", "Л М Н О П Р С Т У Ф Х", "Ц Ч Ш Щ Ъ Ы Ь Э Ю Я -", "0 1 2 3 4 5 6 7 8 9 ."]
        : ["A B C D E F G H I J K", "L M N O P Q R S T U V", "W X Y Z - . , ! ' & .", "0 1 2 3 4 5 6 7 8 9  "];

    /// <summary>The picture of a Russian letter; null: it is not one.</summary>
    public static int? Tile(char c)
    {
        c = char.ToUpperInvariant(c);
        if (c is < 'А' or > 'Я')
            return null;
        int at = Alike.IndexOf(c);
        if (at >= 0 && at % 2 == 0)
            return ZeldaString.ByteFromChar(Alike[at + 1]);
        at = Own.IndexOf(c);
        return at >= 0 ? FirstOwn + at : c switch { 'Э' => 0x2A, 'Я' => 0x2B, 'Й' => 0x2D, _ => null };
    }
}
