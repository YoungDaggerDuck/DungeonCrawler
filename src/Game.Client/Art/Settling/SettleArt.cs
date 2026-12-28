// What has settled on somebody, as a picture that is laid over theirs (decision 0178): only the ash, and nothing of whoever wears it, so that nothing else that is done with their picture (a flash, a tint, a shadow) has to know of it. It is painted from the map of where things lie on them (SettleMap.cs) and from how light they are in
// this moment, so it is lit and shaped as what lies under it is.
//
// A picture is painted when it is first wanted and kept for as long as others are not wanted more: there are so many places for them and no more, and the one nobody has asked for the longest is painted over. So however many hats there are, and beasts, and kinds of ash, it takes no more room than now.

using Engine;
using Engine.Graphics;

namespace Game.Art;

public sealed class SettleArt
{
    /// <summary>In how many steps it comes and goes; and how many pictures are kept.</summary>
    public const int Levels = 20, Kept = 96;

    const int Wide = SettleField.Wide, High = SettleField.High, Field = Wide * High;

    /// <summary>One picture: on whom (their map, or their picture), in which moment of theirs, of what, and how much.</summary>
    public readonly record struct Key(object Body, int Moment, int Kind, int Level);

    readonly PixelCanvas?[] pictures = new PixelCanvas?[Kept];
    readonly Key[] keys = new Key[Kept];
    readonly long[] asked = new long[Kept];
    readonly Dictionary<Key, int> at = [];
    readonly bool[] covered = new bool[Field];
    long clock;

    /// <summary>How many have been painted so far: tests watch it.</summary>
    public int Painted { get; private set; }

    /// <summary>A picture that is kept, or null: then it is to be painted (Paint).</summary>
    public PixelCanvas? Find(in Key key)
    {
        if (!at.TryGetValue(key, out int slot)) return null;
        asked[slot] = ++clock;
        return pictures[slot];
    }

    /// <summary>Paints one: so much of a kind on somebody as they look now, by where it lies on them as they stand.</summary>
    public PixelCanvas Paint(in Key key, SettleMap map, SettleKind kind, SettleField now)
    {
        int slot = 0;
        for (int k = 1; k < Kept; k++)
            if (asked[k] < asked[slot]) slot = k;
        if (pictures[slot] != null) at.Remove(keys[slot]);
        PixelCanvas picture = pictures[slot] ??= new PixelCanvas(Wide, High);
        (keys[slot], asked[slot], at[key]) = (key, ++clock, slot);
        Painted++;

        byte[] rank = map.Rank(kind);
        double most = LimitOf(kind, key.Level);
        int dx = now.AnchorX - map.AnchorX, dy = now.AnchorY - map.AnchorY;
        Array.Clear(covered);
        for (int y = 1; y < High - 1; y++)
            for (int x = 1; x < Wide - 1; x++)
            {
                int i = y * Wide + x, sx = x - dx, sy = y - dy;
                if (now.Light[i] == 0 || sx < 0 || sy < 0 || sx >= Wide || sy >= High) continue;
                int s = sy * Wide + sx;
                covered[i] = rank[s] != 0 && rank[s] <= most && map.Part[s] == now.Part[i];
            }
        picture.Fill(Rgba.Clear);
        bool piles = kind.Piles && key.Level > Levels / 2;
        for (int y = 1; y < High - 1; y++)
            for (int x = 1; x < Wide - 1; x++)
            {
                int i = y * Wide + x;
                if (!covered[i]) continue;
                // As light as what is under it, a little lighter where it begins and darker where it ends: so it is seen to lie on something, and to have an edge.
                double tone = 1.75 + 0.42 * (now.Light[i] - 4) + (covered[i - Wide] ? 0 : 0.45) - (covered[i + Wide] ? 0 : 0.75) - (covered[i + 1] ? 0 : 0.2);
                picture.SetPixel(x, y, kind.Tones[Math.Clamp((int)Math.Round(tone), 0, kind.Tones.Length - 1)]);
                if (piles && now.Part[i - Wide] == 0) picture.SetPixel(x, y - 1, kind.Tones[^1]);
            }
        return picture;
    }

    /// <summary>Up to which rank a level of a kind covers.</summary>
    public static double LimitOf(SettleKind kind, int level) => 255.0 * kind.Most * level / Levels;
}
