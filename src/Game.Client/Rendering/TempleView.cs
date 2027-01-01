// What a frame shows of the temple beside its tiles (decisions 0120 to 0122), as the renderer needs it: how brightly what is in its floor burns, how much of the light is left while the waking stone drinks
// it, the shade under a hand that is about to fall, the tiles that are about to rise, and what flies about when stone breaks. Scene.Temple.cs fills it each frame from the session; WorldRenderer.Temple.cs draws it.
// With no stone awake it says of everything that it is as it always is.

using Engine;
using Engine.Graphics;
using Game.Content;
using Game.Sim;

namespace Game.Rendering;

public sealed class TempleView
{
    /// <summary>A square of shade on the ground, in art pixels, and how dark it is.</summary>
    public readonly record struct Shade(double X, double Y, int Wide, int High, double Strength);

    /// <summary>A tile that is about to rise, and how near it is to it, from 0 to 1.</summary>
    public readonly record struct Warning(int X, int Y, double Near);

    /// <summary>A thin thing that lies on the ground and lets it show through: its picture, and the ground's pixel its middle lies on, how much of it is there, and, of what is in the air, how much of its light is its own; and whether it goes with something that moves, and so lies where that does to a pixel of the window.</summary>
    public readonly record struct Laid(PixelCanvas Picture, double X, double Y, double Strength = 1, double Shines = 0, bool Moves = false);

    public List<Laid> OnGround { get; } = [];

    /// <summary>Where a foot came down in silver grass (decision 0175), how much of that is still seen, how large whose foot it was is (the player's 1), and the step's own number.</summary>
    public readonly record struct Tread(double X, double Y, double Strength, double Large, int Number);
    public List<Tread> Trodden { get; } = [];

    /// <summary>What burns in the floor, laid after the world's light; and light that stands in the air, added to what is there.</summary>
    public List<Laid> Burning { get; } = [];
    public List<Laid> InAir { get; } = [];

    /// <summary>What is soft in the air and hides a little of what is behind it: steam, smoke, mist. Each is lit as the ground under it is.</summary>
    public List<Laid> Soft { get; } = [];

    /// <summary>A ring of light that goes out through the Underglow from where somebody trod or brushed a cap (Scene.Answers.cs): where it began, how long since, in seconds, and how strong it is.</summary>
    public readonly record struct Ring(double X, double Y, double Since, double Strong);
    public List<Ring> Rings { get; } = [];

    /// <summary>For how long a ring goes, in seconds; and how fast it goes out, in art pixels a second.</summary>
    public const double AnswersFor = 1.5, AnswersGo = 74;

    /// <summary>How much brighter a place shines just now for all of them, from 0 to 1.</summary>
    public double Answer(double x, double y)
    {
        double most = 0;
        for (int k = 0; k < Rings.Count; k++)
        {
            Ring ring = Rings[k];
            double dx = x - ring.X, dy = (y - ring.Y) * 1.2, far = Math.Sqrt(dx * dx + dy * dy), off = (far - AnswersGo * ring.Since) / 13, left = 1 - ring.Since / AnswersFor;
            // (The ring itself, and what is left of it where it began.)
            double there = ring.Strong * left * left * Math.Max(Math.Exp(-off * off), 0.7 * Math.Exp(-far * far / 200) * Math.Min(1, 9 * ring.Since));
            if (there > most) most = there;
        }
        return Math.Min(1, most);
    }

    /// <summary>A single pixel, or a few to a side: on the ground, lit as it is, under all that stands; or in the air, over everything, of its own light, or lit as the ground under it is.</summary>
    public readonly record struct Point(double X, double Y, Rgba Colour, double Strength = 1, int Size = 1, bool Lit = false);
    public List<Point> OnFloor { get; } = [];
    public List<Point> Lights { get; } = [];

    /// <summary>The petals that lie on the grass of the Blushgrove (decision 0137), and how far the evening has come there, from 0 to 1; and Amberhollow's leaves, and its evening. The two may lie near each other, and each keeps its own.</summary>
    /// <summary>How much of its light a light weed shows, by its tile (Scene.Lake.cs).</summary>
    public Func<int, int, double>? WeedGlow { get; set; }

    public PetalCover? Petals { get; set; }
    public PetalCover? Leaves { get; set; }
    public double Dusk { get; set; }
    public double AmberDusk { get; set; }

    /// <summary>How strongly what burns in the Blushgrove, and in Amberhollow, does so at this hour: the hearths and the lamps by day burn low.</summary>
    public Func<ushort, double>? Hour { get; set; }
    public Func<ushort, double>? AmberHour { get; set; }

    /// <summary>The scene of the keepers' house near, which says how brightly its murals and its channels burn (decision 0126); nothing where there is none.</summary>
    public Scene? Keepers { get; set; }
    public List<Shade> Shades { get; } = [];
    public List<Warning> Warned { get; } = [];

    /// <summary>What is in the air: chips, dust, moss, petals.</summary>
    public Dust Dust { get; } = new();

    /// <summary>How much of the day there is, from 0 to 1, and how much of all light the stone has drunk.</summary>
    public double Day { get; set; } = 1;
    public double Dark { get; set; }

    /// <summary>How brightly the light runs in the channels.</summary>
    public double Runs { get; set; } = 1;

    /// <summary>A flash over everything, from 0 to 1: the mask breaking.</summary>
    public double Flash { get; set; }

    /// <summary>The stone's own tile, and how brightly each sign of its lock burns; nothing while none is awake or stirring.</summary>
    public (int X, int Y)? Home { get; set; }
    public double[] Signs { get; } = new double[Waking.Ring.Length];

    /// <summary>The torch it is drinking, and how much of it is left.</summary>
    public (int X, int Y, double Left)? Drunk { get; set; }

    /// <summary>True while the light it drinks takes torches with it: before they have gone out.</summary>
    public bool TakesFire { get; set; }

    /// <summary>How far the evening has gone out of the tavern's rooms, from 0 to 1: somebody in there has put the lights out (decision 0152).</summary>
    public double Gloom { get; set; }

    /// <summary>How far round a place every candle of the tavern burns blue (decision 0149), in art pixels; 0 for not at all.</summary>
    public double Cold { get; set; }
    public double ColdX { get; set; }
    public double ColdY { get; set; }

    /// <summary>How much of a candle's flame has turned, from 0 to 1.</summary>
    public double Turned(int x, int y, ushort kind)
    {
        if (Cold <= 0 || kind is not (Tiles.TavernCandle or Tiles.TavernBright)) return 0;
        double dx = (x + 0.5) * Game.Worlds.World.TS - ColdX, dy = (y + 0.5) * Game.Worlds.World.TS - ColdY;
        return Math.Clamp((Cold - Math.Sqrt(dx * dx + dy * dy)) / 22, 0, 1);
    }

    /// <summary>How brightly what is in a tile's floor burns: a sign of the lock, or the light in a channel.</summary>
    public double Floor(int x, int y, bool sign)
    {
        if (!sign) return Runs;
        if (Home is not { } home) return 0;
        for (int k = 0; k < Signs.Length; k++)
            if (home.X + Waking.Ring[k].X == x && home.Y + Waking.Ring[k].Y == y) return Signs[k];
        return 0;
    }

    /// <summary>How strongly something that gives light does so now: less as the stone drinks it, but for a fire set down in its dark.</summary>
    public double Source(int x, int y, ushort kind)
    {
        if (kind is Tiles.MuralGarden or Tiles.MuralSun or Tiles.MuralCourt) return Keepers?.MuralBurns(kind) ?? 0;
        if (Hour != null && Tiles.IsGroveObject(kind)) return Hour(kind);
        if (AmberHour != null && Tiles.IsTavernObject(kind)) return AmberHour(kind);
        if (Drunk is { } drunk && drunk.X == x && drunk.Y == y) return drunk.Left;
        return Tiles.IsFire[kind] && !TakesFire ? 1 : 1 - Dark;
    }
}
