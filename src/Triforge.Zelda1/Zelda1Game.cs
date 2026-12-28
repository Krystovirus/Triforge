using Triforge.Classic;
using Triforge.Zelda1.IO;
using Triforge.Zelda1.Render;

namespace Triforge.Zelda1;

/// <summary>The Legend of Zelda (1986), as the engine plays it.</summary>
public sealed class Zelda1Game : IClassicGame
{
    private readonly Game _game;
    private readonly ClassicPicture _own = new();

    /// <param name="prg">the cartridge's program (NesRom.Prg), of a version Triforge plays</param>
    /// <param name="language">the language of its letters (NesVersion.Language)</param>
    /// <param name="saves">the folder of the game files (null: nothing kept)</param>
    /// <param name="soundRate">samples a second (0: no sound)</param>
    public Zelda1Game(byte[] prg, string language, string? saves, int soundRate)
    {
        UI.Words.Use(language);
        SaveFolder.Use(saves);
        Asset.Load(prg);
        Graphics.Picture = _own;
        _game = new Game();
        if (soundRate > 0)
            _game.Sound.Start(prg, soundRate);
    }

    public string Name => "The Legend of Zelda";

    internal Game Game => _game;

    public void Frame(ClassicButtons buttons)
    {
        _game.Input.Set((int)buttons);
        _game.Update();
    }

    public void Draw(ClassicPicture picture)
    {
        Graphics.Picture = picture;
        picture.Unclip();
        picture.Fill(Colours.Black);
        _game.Draw();
        Graphics.Picture = _own;
    }

    public void Sound(short[] to, int frames, int channels) => _game.Sound.Take(to, frames, channels);

    public bool Playing => _game.World.IsPlayed;
    public bool CanSave => Playing;
    public void Save() => SaveFolder.SaveProfiles();
    public void Reset() => _game.World.LeaveToFiles();

    public ClassicPanel? Panel => Playing ? _game.World.MakePanel() : null;

    public void Choose(int item)
    {
        if (!Playing)
            return;
        _game.World.Menu.SelectItem((ItemSlot)item);
        _game.Sound.PlayEffect(SoundEffect.Cursor);
    }
}
