using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using Triforge.RomData;

namespace Triforge.Launcher.Model;

/// <summary>
/// A profile's copies of its game files: backups\&lt;time&gt;.zip of its saves\ (sram.dat, the save states, the game files'
/// options and achievements, the mods' data). One is made before each game (the launcher's settings); the last
/// <see cref="Kept"/> stay.
/// Bringing one back, or importing game files, first makes a copy of what is there.
/// </summary>
public static class Backups
{
    /// <summary>How many copies a profile keeps (the launcher's settings).</summary>
    public static int Kept => LauncherSettings.Current.CopiesKept;

    public sealed record Copy(string Path, DateTime At, long Bytes);

    private static string FolderOf(Profile p) => Path.Combine(p.Folder, "backups");

    public static IReadOnlyList<Copy> Of(Profile p)
    {
        string dir = FolderOf(p);
        if (!Directory.Exists(dir))
            return Array.Empty<Copy>();
        return Directory.GetFiles(dir, "*.zip").Select(f => new FileInfo(f)).OrderByDescending(f => f.LastWriteTime)
            .Select(f => new Copy(f.FullName, f.LastWriteTime, f.Length)).ToList();
    }

    /// <summary>Makes a copy of the profile's game files now (none when it has none); the oldest beyond <see cref="Kept"/> go.</summary>
    public static Copy Make(Profile p, bool trim = true)
    {
        if (!Directory.Exists(p.AllSavesFolder) || !Directory.EnumerateFiles(p.AllSavesFolder, "*", SearchOption.AllDirectories).Any())
            return null;
        string dir = FolderOf(p);
        Directory.CreateDirectory(dir);
        string path = Path.Combine(dir, $"{DateTime.Now:yyyy-MM-dd_HH-mm-ss}.zip");
        for (int i = 2; File.Exists(path); i++)
            path = Path.Combine(dir, $"{DateTime.Now:yyyy-MM-dd_HH-mm-ss}_{i}.zip");
        using (var fs = File.Create(path))
            Write(p, fs);
        if (trim)
            foreach (var old in Of(p).Skip(Kept))
                File.Delete(old.Path);
        return Of(p).FirstOrDefault(c => c.Path == path);
    }

    /// <summary>The profile's game files as a .zip, into that stream (Export).</summary>
    public static void Write(Profile p, Stream to)
    {
        using var zip = new ZipArchive(to, ZipArchiveMode.Create, true);
        if (!Directory.Exists(p.AllSavesFolder))
            return;
        foreach (string f in Directory.EnumerateFiles(p.AllSavesFolder, "*", SearchOption.AllDirectories))
        {
            using var src = new FileStream(f, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
            var e = zip.CreateEntry(Path.GetRelativePath(p.AllSavesFolder, f).Replace('\\', '/'), CompressionLevel.Optimal);
            using var dst = e.Open();
            src.CopyTo(dst);
        }
    }

    /// <summary>
    /// Puts these game files in place of the profile's (a copy of the ones there is made first): the game's, and each
    /// hack's in its own folder; those of a game the file does not hold stay. Throws when the file is not game files (no
    /// sram.dat where a game has it).
    /// </summary>
    public static void Restore(Profile p, Stream from)
    {
        using var zip = new ZipArchive(from, ZipArchiveMode.Read);
        // a path's game: the hack or the other game whose folder it is in, else "" (the game itself)
        var own = RomVersions.Hacks.Select(v => v.OwnSaves).Distinct().ToDictionary(h => h, _ => "sram.dat");
        foreach (var (folder, file) in NesRom.OwnSaves)
            own[folder] = file;
        string GameOf(string path) => own.Keys.FirstOrDefault(h => string.Equals(path.Split('/', '\\')[0], h, StringComparison.OrdinalIgnoreCase)) ?? "";
        var held = own.Append(new("", "sram.dat")).Where(h => zip.GetEntry(h.Key.Length == 0 ? h.Value : h.Key + "/" + h.Value) != null).Select(h => h.Key).ToHashSet();
        if (held.Count == 0)
            throw new InvalidDataException("these are not Triforge game files (no sram.dat in it)");
        Make(p, trim: false);   // (the copy being brought back may be the oldest: none goes now)
        string root = Path.GetFullPath(p.AllSavesFolder) + Path.DirectorySeparatorChar;
        Directory.CreateDirectory(p.AllSavesFolder);
        foreach (var f in new DirectoryInfo(p.AllSavesFolder).GetFileSystemInfos().Where(f => held.Contains(f is DirectoryInfo ? GameOf(f.Name) : "")))
            if (f is DirectoryInfo dir)
                dir.Delete(true);
            else
                f.Delete();
        foreach (var e in zip.Entries.Where(e => !e.FullName.EndsWith('/') && held.Contains(GameOf(e.FullName))))
        {
            string to = Path.GetFullPath(Path.Combine(p.AllSavesFolder, e.FullName));
            if (!to.StartsWith(root, StringComparison.Ordinal))
                continue;
            Directory.CreateDirectory(Path.GetDirectoryName(to));
            e.ExtractToFile(to, true);
        }
    }
}
