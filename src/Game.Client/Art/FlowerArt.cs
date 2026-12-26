// The flowers of Agnete's green book as the game shows them (decision 0158): out in the world in all they do, each large and flat on its page, small in a hand, and in a pot at home; the crab that carries one; the queen's crown; the vase on Agnete's table. FlowerDrawings.g.cs holds the drawings, written by
// tools/mockups/export_herbals.py. The rings of a song and of a beat, and the notes that fly up, are painted here.

using Engine;
using Engine.Graphics;
using Game.Content;

namespace Game.Art;

public sealed class FlowerArt
{
    readonly Picture?[] stands = new Picture?[2 * FlowerDrawings.Many];

    // A drawing with its foot, and what of it shines; mirrored, if it is asked for.
    static Picture Read(int k, bool west)
    {
        PixelCanvas colour = PackedPicture.Of(FlowerDrawings.Stands(k));
        PixelCanvas? glow = FlowerDrawings.Shines(k).Length > 0 ? PackedPicture.Of(FlowerDrawings.Shines(k)) : null;
        int x = FlowerDrawings.Feet[2 * k], y = FlowerDrawings.Feet[2 * k + 1];
        return new Picture(west ? Sprites.Mirrored(colour) : colour, west ? colour.Width - x : x, y, west && glow != null ? Sprites.Mirrored(glow) : glow) { ShadowWidth = Math.Max(8, colour.Width * 5 / 9) };
    }

    Picture Of(int k, bool west = false) => stands[2 * k + (west ? 1 : 0)] ??= Read(k, west);

    /// <summary>The shybell, so far open, from 0 to 1; open, it sways: 0 upright, 1 and -1 to a side.</summary>
    public Picture Shybell(double open, int sways = 0) => Of(FlowerDrawings.Shybell + (open >= 0.99 ? sways > 0 ? 5 : sways < 0 ? 6 : 4 : Step(open, 4)));

    /// <summary>The nightlamp, so far open; open, it beats like a slow lamp.</summary>
    public Picture Nightlamp(double open, bool beats = false) => Of(FlowerDrawings.Nightlamp + (open >= 0.99 ? beats ? 5 : 4 : Step(open, 4)));

    /// <summary>The emberwort: cold, or with its seams lit; as it opens; and in flames, one picture after another.</summary>
    public Picture Emberwort(double open, bool warm, int flick) => Of(FlowerDrawings.Emberwort + (open >= 0.99 ? 4 + (flick % 3 + 3) % 3 : open <= 0 ? warm ? 1 : 0 : open < 0.4 ? 2 : 3));

    /// <summary>The skypad on its water: 0 still, 1 and -1 as it rocks.</summary>
    public Picture Skypad(int rocks) => Of(FlowerDrawings.Skypad + (rocks > 0 ? 1 : rocks < 0 ? 2 : 0));

    /// <summary>The queen's petal: upright, leaning to either side as it falls (1 and -1), or lying (2).</summary>
    public Picture Petal(int leans) => Of(FlowerDrawings.Petal + leans switch { 1 => 1, -1 => 2, 2 => 3, _ => 0 });

    /// <summary>The crab, at a step of its walk or with its claws up; bare once somebody has taken its garden. Its larger claw is the one it goes before with.</summary>
    public Picture Crab(int step, bool threatens, bool bare, bool west) => Of(FlowerDrawings.Crab + (bare ? 6 + (step & 3) : threatens ? 4 + (step & 1) : step & 3), west);

    /// <summary>One of the four echo lilies: 0 shut, 1 at rest, 2 listening, 3 singing.</summary>
    public Picture Echo(int lily, int how) => Of(FlowerDrawings.Echo + 4 * (lily & 3) + Math.Clamp(how, 0, 3));

    /// <summary>The rockheart, as far as it is in its beat, from 0 to 1.</summary>
    public Picture Rockheart(double beat) => Of(FlowerDrawings.Rockheart + (beat > 0.66 ? 2 : beat > 0.25 ? 1 : 0));

    /// <summary>What the queen of the petal slimes wears: 0 upright, 1 and -1 as it sways.</summary>
    public Picture Crown(int sways) => Of(FlowerDrawings.Crown + (sways > 0 ? 1 : sways < 0 ? 2 : 0));

    /// <summary>All eight in a vase; with the nightlamp and the heart at their brightest, or not.</summary>
    public Picture Vase(bool bright) => Of(FlowerDrawings.Vase + (bright ? 1 : 0));

    /// <summary>A flower in its pot, by its place in the book.</summary>
    internal static Picture Potted(int which) => Read(FlowerDrawings.Potted + which, false) with { ShadowWidth = 13 };

    static int Step(double open, int most) => Math.Clamp((int)Math.Round(open * most), 0, most);

    /// <summary>A flower large and flat, as it lies on its page; or its shape alone, in the ink of one that has not been found.</summary>
    public PixelCanvas Pressed(int which, bool shape)
    {
        int at = 2 * which + (shape ? 1 : 0);
        if (pressed[at] is { } made) return made;
        PixelCanvas picture = PackedPicture.Of(FlowerDrawings.Pressed(which));
        if (shape)
            for (int y = 0; y < picture.Height; y++)
                for (int x = 0; x < picture.Width; x++)
                    if (picture.GetPixel(x, y).A > 0) picture.SetPixel(x, y, MapInks.InkFaint);
        return pressed[at] = picture;
    }
    readonly PixelCanvas?[] pressed = new PixelCanvas?[2 * Flowers.All.Length];

    /// <summary>An item that has to do with the green book, small or large; null for any other.</summary>
    internal static PixelCanvas? Item(ushort item, bool large)
    {
        int flowers = Flowers.All.Length, k = item >= Items.FirstFlower && item <= Items.FlowerWreath ? item - Items.FirstFlower : item >= Items.FirstPot && item < Items.FirstPot + flowers ? item - Items.FirstPot + FlowerDrawings.Pots
            : item == Items.OldLetter ? FlowerDrawings.Letter : item == Items.EarHorn ? FlowerDrawings.Letter + 1 : -1;
        return k < 0 ? null : PackedPicture.Of(large ? FlowerDrawings.Large(k) : FlowerDrawings.Small(k));
    }

    /// <summary>The colours of the four lilies' voices; of the heart; and of whatever else a flower gives off.</summary>
    public static readonly Rgba[] Voices = [Rgba.Hex("#ff9aae"), Rgba.Hex("#ffd05e"), Rgba.Hex("#8ff0c4"), Rgba.Hex("#c9a8ff")];
    public static readonly Rgba Ruby = Rgba.Hex("#ff6a72"), NightBlue = Rgba.Hex("#a6c8ff"), BellBlue = Rgba.Hex("#dbe8ff"), Pollen = Rgba.Hex("#fff0a0"), Rose = Rgba.Hex("#ff8fba");

    /// <summary>A ring of light on the ground, so many pixels out from its middle, a third lower than it is wide: light that is added to what is there.</summary>
    public PixelCanvas Ring(int reach, Rgba tone)
    {
        reach = Math.Clamp(reach, 2, 60);
        if (rings.TryGetValue((reach, tone), out PixelCanvas? made)) return made;
        int high = (int)Math.Ceiling(reach * 0.66);
        made = new PixelCanvas(2 * reach + 3, 2 * high + 3);
        for (int y = 0; y < made.Height; y++)
            for (int x = 0; x < made.Width; x++)
            {
                double dx = (x - reach - 1) / (double)reach, dy = (y - high - 1) / (double)high, off = Math.Abs(Math.Sqrt(dx * dx + dy * dy) - 1) * reach;
                if (off < 1.5) made.SetPixel(x, y, tone.WithAlpha((byte)(210 * (1 - off / 1.5))));
            }
        return rings[(reach, tone)] = made;
    }
    readonly Dictionary<(int, Rgba), PixelCanvas> rings = [];

    static readonly string[][] notes = [["..aa", "..a.", "..a.", "aaa.", "aaa."], [".aaaaa", ".a...a", ".a...a", "aa..aa", "aa..aa"], ["..a..", "..aa.", "..a.a", "aaa..", "aaa.."]];

    /// <summary>A note that flies up from one that sings, in its colour, of three kinds.</summary>
    public PixelCanvas Note(int which, Rgba tone)
    {
        which %= notes.Length;
        if (!flown.TryGetValue((which, tone), out PixelCanvas? made))
        {
            made = new PixelCanvas(notes[which][0].Length, notes[which].Length);
            for (int y = 0; y < made.Height; y++)
                for (int x = 0; x < made.Width; x++)
                    if (notes[which][y][x] == 'a') made.SetPixel(x, y, tone);
            flown[(which, tone)] = made;
        }
        return made;
    }
    readonly Dictionary<(int, Rgba), PixelCanvas> flown = [];

    /// <summary>How far a song has come: a dot for a note, empty or full.</summary>
    public PixelCanvas Dot(bool full, Rgba tone)
    {
        if (!dots.TryGetValue((full, tone), out PixelCanvas? made))
        {
            string[] rows = full ? [".rrrr.", "rAAaar", "rAaaar", "raaaar", "raaaar", ".rrrr."] : [".rrrr.", "rddddr", "rd..dr", "rd..dr", "rddddr", ".rrrr."];
            made = Sprites.Sprite(rows, new Pal { { 'r', "#2a2440" }, { 'a', tone }, { 'A', Rgba.Lerp(tone, new Rgba(255, 255, 255), 150) }, { 'd', "#5a5478" } });
            dots[(full, tone)] = made;
        }
        return made;
    }
    readonly Dictionary<(bool, Rgba), PixelCanvas> dots = [];
}
