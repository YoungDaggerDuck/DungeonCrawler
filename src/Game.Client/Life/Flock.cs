// The meadow's birds (decision 0101), as the owner approved them in the film (tools/mockups/look_birds_behaviour.py): a few
// round the player in the trees of a meadow, perching on the tops of crowns and looking about, going from perch to perch
// and tree to tree, down to the grass to hop and peck, and back up; taking fright when the player comes near (each by its
// own boldness and how fast the player comes, and again nearer still), the fright spreading to those near it; a bold one
// coming down near a player who stands still. They are the client's, as what a place gives of itself is (decision 0075):
// drawn from the tiles round the player, moved by the frame's time with a generator of their own, saved nowhere and deciding
// nothing. The trees they use are Flock.Roosts.cs, their choices Flock.Choosing.cs, their moving Flock.Moving.cs; their
// pictures BirdArt.

using Engine;
using Engine.Graphics;
using Game.Art;
using Game.Rendering;
using Game.Worlds;

namespace Game.Life;

public sealed partial class Flock
{
    const double TS = World.TS;

    /// <summary>The kinds, from the film: their numbers.</summary>
    public static readonly BirdKind[] Kinds =
    [
        new() { Art = 0, Name = "bluebird", Speed = 105, SitLeast = 4, SitMost = 11, Forage = 0.35, OnGround = 4.0, InTree = 2.5, BoldLeast = 0.25, BoldMost = 0.55, Beat = 0.5, Weight = 3 },
        new() { Art = 1, Name = "robin", Speed = 100, SitLeast = 4, SitMost = 10, Forage = 0.5, OnGround = 3.5, InTree = 2.0, BoldLeast = 0.75, BoldMost = 0.9, Beat = 0.55, Weight = 3 },
        new() { Art = 2, Name = "goldfinch", Speed = 115, SitLeast = 3, SitMost = 8, Forage = 0.25, OnGround = 4.5, InTree = 3.0, BoldLeast = 0.1, BoldMost = 0.3, Beat = 0.32, Bounds = true, Pairs = true, Weight = 2 },
        new() { Art = 3, Name = "cardinal", Speed = 95, SitLeast = 6, SitMost = 14, Forage = 0.2, OnGround = 4.0, InTree = 2.5, BoldLeast = 0.3, BoldMost = 0.5, Beat = 0.55, Weight = 1 },
    ];

    /// <summary>The most birds about at once, and how far from the player their trees are looked for, in tiles.</summary>
    public const int Most = 6;
    public const int Reach = 20;

    /// <summary>How far from the player a bird is let go, in tiles; how often the trees are looked for, in seconds.</summary>
    const double LetGoPast = 30, LookEvery = 0.5;

    readonly ArtLibrary art;
    readonly Mulberry32 random;
    readonly List<Bird> birds = [];
    int ids;
    double now = double.NaN, lookedAt = double.NegativeInfinity, arriveAt;
    double playerX, playerY, playerSpeed, stillFor;
    bool filled;

    public Flock(ArtLibrary art, uint seed)
    {
        this.art = art;
        random = new Mulberry32(seed ^ 0xB1D5u);
    }

    /// <summary>The birds about now.</summary>
    public IReadOnlyList<Bird> Birds => birds;

    readonly List<TakeOff> tookOff = [];

    /// <summary>The birds that left a perch in the last frame: the leaves shaken from its tree (Leaves).</summary>
    public IReadOnlyList<TakeOff> TookOff => tookOff;

    /// <summary>How many have come, and how many took fright, since the flock began: for tests.</summary>
    public int Came { get; private set; }
    public int Frights { get; private set; }

    /// <summary>
    /// A frame: the time now (the game's clock, which stops while it is paused), where the player stands on the ground, in
    /// art pixels. Looks for trees twice a second, brings birds and lets them go, and moves each.
    /// </summary>
    public void Frame(World world, double clock, double px, double py)
    {
        double dt = double.IsNaN(now) ? 0 : Math.Clamp(clock - now, 0, 0.25);
        now = clock;
        tookOff.Clear();
        if (dt > 0) playerSpeed = Math.Sqrt((px - playerX) * (px - playerX) + (py - playerY) * (py - playerY)) / dt;
        (playerX, playerY) = (px, py);
        stillFor = playerSpeed < 1 ? stillFor + dt : 0;
        if (now - lookedAt >= LookEvery)
        {
            lookedAt = now;
            Look(world);
            Gather(world);
        }
        if (dt <= 0) return;
        for (int i = birds.Count - 1; i >= 0; i--) Step(world, birds[i], dt);
        birds.RemoveAll(static b => b.State == BirdState.Away);
    }

    /// <summary>The frame's birds as the renderer draws them: on a crown just over its tree, on the grass among what stands, in flight over all, with its shadow.</summary>
    public void AddTo(List<Mover> movers)
    {
        foreach (Bird b in birds)
        {
            int frame;
            bool mirrored = b.Face < 0;
            if (b.State == BirdState.Flying) frame = FlyingFrame(b, out mirrored);
            else frame = b.EventLeft > 0 ? b.Event : BirdArt.Still;
            Picture picture = BirdArt.Picture(b.Kind.Art, frame, mirrored);
            var mover = new Mover
            {
                Picture = picture.Colour, OriginX = picture.OriginX, OriginY = picture.OriginY,
                X = b.X, Y = b.Y, H = b.H, Order = 3, Id = 1_000_000 + b.Id,
            };
            if (b.State == BirdState.Perched) mover.Depth = b.Y + 0.5;
            else if (b.State == BirdState.Ground) mover.ShadowWidth = 5;
            else
            {
                mover.Depth = double.MaxValue;
                if (BirdArt.Shadow(b.Kind.Art, frame, mirrored) is { } shadow)
                {
                    (int cx, int cy) = BirdArt.CastAt(b.H);
                    (mover.Cast, mover.CastX, mover.CastY) = (shadow.Canvas, cx - shadow.X, cy - shadow.Y);
                }
            }
            movers.Add(mover);
        }
    }

    // Which flying frame: seen side on, from behind going north, from in front coming south (side on as it leaves and as
    // it lands, as it sat), six frames to a beat, its wings raised as it comes down onto a perch; a bounding bird holds its
    // wings shut a moment after three beats.
    static int FlyingFrame(Bird b, out bool mirrored)
    {
        double dx = b.ToX - b.FromX, dy = b.ToY - b.FromY;
        int view = Math.Abs(dx) >= Math.Abs(dy) * 0.8 ? BirdArt.FlySide : dy < 0 ? BirdArt.FlyBack : BirdArt.FlyFront;
        double left = b.FlightFor - b.FlownFor;
        if (b.FlownFor < 0.15 || left < 0.2) view = BirdArt.FlySide;
        mirrored = view == BirdArt.FlySide && b.Face < 0;
        if (b.Then != BirdState.Away && left < 0.16) return view;
        double n = b.Wings / b.Kind.Beat;
        if (b.Kind.Bounds && n % 4.5 > 3) return view + BirdArt.Glide;
        return view + (int)Math.Floor((n - Math.Floor(n)) * 6);
    }

    double Uniform(double least, double most) => least + (most - least) * random.Next();

    static double Apart(double ax, double ay, double bx, double by) => Math.Sqrt((ax - bx) * (ax - bx) + (ay - by) * (ay - by));
}
