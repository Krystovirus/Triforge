using System.Text.Json;
using System.Text.Json.Serialization;

namespace Triforge.Zelda1.IO;

[JsonSourceGenerationOptions(WriteIndented = true)]
[JsonSerializable(typeof(PlayerProfiles))]
internal partial class JsonTypeInfos : JsonSerializerContext;

internal interface IInitializable
{
    void Initialize();
}

/// <summary>The three game files, in the profile's saves folder.</summary>
internal static class SaveFolder
{
    public const int MaxProfiles = 3;
    private const string FileName = "zelda1.json";

    [Triforge.Classic.Unkept] private static string? s_folder;
    [Triforge.Classic.Unkept] private static PlayerProfiles? s_profiles;

    /// <summary>What is played now was played before (the game goes back): nothing is written.</summary>
    [Triforge.Classic.Unkept] public static bool Quiet;

    public static PlayerProfiles Profiles => s_profiles ??= Load();

    /// <summary>A game file was erased: its number, from 1.</summary>
    [field: Triforge.Classic.Unkept] public static event Action<int>? Erased;

    public static void Erase(int index)
    {
        Profiles.Profiles.RemoveAt(index);
        SaveProfiles();
        Erased?.Invoke(index + 1);
    }

    /// <summary>Where they are kept (null: nowhere, a test).</summary>
    public static void Use(string? folder) => (s_folder, s_profiles) = (folder, null);

    private static PlayerProfiles Load()
    {
        string? path = s_folder == null ? null : Path.Combine(s_folder, FileName);
        if (path == null || !File.Exists(path))
            return PlayerProfiles.MakeDefault();
        try
        {
            var read = JsonSerializer.Deserialize(File.ReadAllText(path), JsonTypeInfos.Default.PlayerProfiles) ?? PlayerProfiles.MakeDefault();
            read.Initialize();
            return read;
        }
        catch (JsonException)
        {
            File.Copy(path, path + ".unreadable", true);   // never written over: it may be repaired
            return PlayerProfiles.MakeDefault();
        }
    }

    /// <summary>Writes them: a new file first, so that a computer switched off meanwhile keeps the old one.</summary>
    public static bool SaveProfiles()
    {
        if (s_folder == null || Quiet)
            return true;
        Directory.CreateDirectory(s_folder);
        string path = Path.Combine(s_folder, FileName);
        File.WriteAllText(path + ".new", JsonSerializer.Serialize(Profiles, JsonTypeInfos.Default.PlayerProfiles));
        File.Move(path + ".new", path, true);
        return true;
    }
}
