namespace Triforge.Classic;

/// <summary>
/// What the light, the water and the shadows need to know of the picture just drawn: a game fills it as it draws. Places on the picture are the NES's
/// columns and lines (the sides at negative columns and from 256); the world's points are the picture's plus <see cref="ClassicPicture.WorldX"/>.
/// </summary>
public sealed class ClassicScene
{
    /// <summary>A place of the game's world shows (not the title, a menu, a map).</summary>
    public bool Shown;
    /// <summary>Under the sky: the clouds pass over it. Not: in a cave, a dungeon, a house.</summary>
    public bool Outdoors;
    /// <summary>The land is seen from above: shadows of clouds on it, shadows under feet. Not: from its side.</summary>
    public bool FromAbove = true;
    /// <summary>The place, a number of its own.</summary>
    public int Place;
    /// <summary>The light there is without any lamp, indoors: 0 none, 1 all.</summary>
    public float Ambient = 1;
    /// <summary>The water at a point of the world: 0 none, 1 shallow, 2 deep.</summary>
    public Func<int, int, int>? Water;
    /// <summary>The water's own colours, as the picture has them (0xAABBGGRR).</summary>
    public readonly List<uint> WaterColours = new();
    /// <summary>Where the creatures stand: the middle of their feet.</summary>
    public readonly List<(int X, int Y)> Feet = new();
    /// <summary>The lights of the place: middle, how far they go, how strong (0 to 1).</summary>
    public readonly List<(int X, int Y, int Reach, float Strength)> Lights = new();

    public void Clear()
    {
        (Shown, Outdoors, FromAbove, Place, Ambient, Water) = (false, false, true, 0, 1, null);
        WaterColours.Clear();
        Feet.Clear();
        Lights.Clear();
    }
}
