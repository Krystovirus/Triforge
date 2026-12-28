using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

#if LAUNCHER
namespace Triforge.Launcher;   // (the launcher's own: on Android it is in one program with the game)
#else
namespace Triforge;
#endif

/// <summary>
/// Triforge's own texts - the launcher's and the game's menus, not the game's story - in the player's language: one file per language,
/// Languages\&lt;code&gt;.po (the translators' usual format: the English text, then its translation; tools/texts.py), in the program's folder or
/// the player's own (LauncherData\Languages). A text that is not in it is shown in English.
/// The same file is built into the game and the launcher (which does not reference it).
/// </summary>
internal static class Language
{
    public const string FolderName = "Languages";

    /// <summary>A language there is: its code ("es"), its name in that language ("Español"), its file.</summary>
    public sealed record Choice(string Code, string Name, string File);

    // null: English (the game is told by the launcher, --language FILE)
    private static Dictionary<string, string> s_words;

    /// <summary>This program speaks the language of that file (null: English).</summary>
    public static void Speak(string file) => s_words = file == null ? null : Read(file);

    /// <summary>A text of Triforge's in the player's language; null: not translated.</summary>
    public static string Of(string english) => s_words != null && english != null && s_words.TryGetValue(english, out string t) ? t : null;

    /// <summary>The same; in English when it is not translated. (tools/texts.py gathers the texts given to it.)</summary>
    public static string Say(string english) => Of(english) ?? english;

    /// <summary>The player's language is written with letters of that range ("Ѐ" to "ӿ": Cyrillic).</summary>
    public static bool Writes(char first, char last) => s_words != null && s_words.Values.Any(t => t.Any(c => c >= first && c <= last));

    /// <summary>The languages of these folders, by name; of two files of one code, the first folder's.</summary>
    public static List<Choice> In(params string[] folders)
    {
        var found = new List<Choice>();
        foreach (string folder in folders)
            if (folder != null && Directory.Exists(folder))
                foreach (string f in Directory.GetFiles(folder, "*.po"))
                {
                    string code = Path.GetFileNameWithoutExtension(f);
                    if (!found.Any(c => c.Code.Equals(code, StringComparison.OrdinalIgnoreCase)))
                        found.Add(new(code, NameOf(f) ?? code, f));
                }
        return found.OrderBy(c => c.Name, StringComparer.CurrentCultureIgnoreCase).ToList();
    }

    /// <summary>The one for the system's language ("pt-BR", else "pt", else another "pt-..."); null: none.</summary>
    public static Choice For(IReadOnlyList<Choice> all, string system)
    {
        string first = system.Split('-', '_')[0];
        return all.FirstOrDefault(c => c.Code.Equals(system, StringComparison.OrdinalIgnoreCase))
               ?? all.FirstOrDefault(c => c.Code.Equals(first, StringComparison.OrdinalIgnoreCase))
               ?? all.FirstOrDefault(c => c.Code.Split('-', '_')[0].Equals(first, StringComparison.OrdinalIgnoreCase));
    }

    // "X-Name: Español" of the file's first lines
    private static string NameOf(string file) =>
        Entries(file).Where(e => e.English.Length == 0).SelectMany(e => e.Text.Split('\n')).FirstOrDefault(l => l.StartsWith("X-Name:", StringComparison.OrdinalIgnoreCase)) is { } line
        && line[7..].Trim() is { Length: > 0 } name ? name : null;

    /// <summary>A file's translations: the English text, its translation.</summary>
    public static Dictionary<string, string> Read(string file) => All(file).Where(w => w.Value.Length > 0).ToDictionary(w => w.Key, w => w.Value);

    /// <summary>Every text of a file, those not translated too (an empty translation).</summary>
    public static Dictionary<string, string> All(string file)
    {
        var words = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var (english, text) in Entries(file))
            if (english.Length > 0)
                words[english] = Fits(english, text) ? text : "";
        return words;
    }

    // the places to fill ({0}, {1:0.0}) are some of the English text's, and no brace is left alone: the game could not write it otherwise
    private static readonly Regex s_place = new(@"\{\d+(:[^{}]*)?\}", RegexOptions.CultureInvariant);

    private static bool Fits(string english, string text) =>
        s_place.Matches(text).All(m => english.Contains(m.Value, StringComparison.Ordinal)) && s_place.Replace(text, "").AsSpan().IndexOfAny('{', '}') < 0;

    // msgid "..." then msgstr "...", each over one line or several; what a translator marked as unsure ("#, fuzzy") is left out
    private static IEnumerable<(string English, string Text)> Entries(string file)
    {
        string[] lines;
        try { lines = File.ReadAllLines(file); }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { yield break; }
        StringBuilder id = null, text = null;
        bool unsure = false;
        foreach (string raw in lines)
        {
            string line = raw.Trim();
            bool starts = line.StartsWith("msgid ", StringComparison.Ordinal);
            if ((starts || line.StartsWith('#')) && text != null)
            {
                if (!unsure)
                    yield return (id.ToString(), text.ToString());
                (id, text, unsure) = (null, null, false);
            }
            if (line.StartsWith("#,", StringComparison.Ordinal))
                unsure |= line.Contains("fuzzy");
            else if (starts)
                id = Quoted(line, new StringBuilder());
            else if (line.StartsWith("msgstr ", StringComparison.Ordinal) && id != null)
                text = Quoted(line, new StringBuilder());
            else if (line.StartsWith('"') && id != null)
                Quoted(line, text ?? id);
        }
        if (text != null && !unsure)
            yield return (id.ToString(), text.ToString());
    }

    // what is between the first quote of the line and the last one
    private static StringBuilder Quoted(string line, StringBuilder to)
    {
        int from = line.IndexOf('"') + 1, end = line.LastIndexOf('"');
        for (int i = from; from > 0 && i < end; i++)
            to.Append(line[i] != '\\' || i + 1 >= end ? line[i] : line[++i] switch { 'n' => '\n', 't' => '\t', char c => c });
        return to;
    }
}
