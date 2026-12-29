using Triforge;

namespace FirstQuest;

/// <summary>The remake's own words in the player's language (tools/texts.py gathers the texts given to T).</summary>
internal static class Said
{
    public static string T(string english) => Language.Say(english);
    public static string T(string english, params object[] with) => string.Format(Language.Say(english), with);
}
