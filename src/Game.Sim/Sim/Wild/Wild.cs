// What stands or lies out in the world for the player to use, with E or with a click on the thing itself (decision 0158; the owner, 23 December 2026: "I also want the player to have to interact instead of things happening by themselves. Click E … (or
// click the thing itself?)"). The places with a life of their own have their own such looks (Blushgrove, Tavern); this is the one for whatever an errand has put somewhere, and for a fish bowl: each system offers what it has, and is told when it is used.

using Game.Content;

namespace Game.Sim;

public sealed class Wild(GameSession session)
{
    /// <summary>How far off something clicked on itself may be, in art pixels.</summary>
    public const double ClickReach = Player.Reach;

    /// <summary>A tile in one number, for what is told by the tile it is on: fifteen bits each way.</summary>
    internal static int Pack(int x, int y) => (x & 0x7FFF) | (y & 0x7FFF) << 15;
    internal static (int X, int Y) Unpack(int packed) => ((packed & 0x7FFF) << 17 >> 17, (packed >> 15 & 0x7FFF) << 17 >> 17);

    readonly GameSession s = session;

    /// <summary>What E would use now; nothing while there is nothing.</summary>
    public WildUse Chosen { get; private set; }

    // One look through all there is, for the nearest or for what a pointer is on.
    internal ref struct Search
    {
        public bool Pointed;
        public double AimX, AimY, PX, PY, FaceX, FaceY, Least;
        public WildUse Best;

        /// <summary>Something whose foot is at a place, so wide and high as it is seen, that can be used from so far off; with a click from `clicked`, if that is further.</summary>
        public void Offer(WildThing thing, int index, double x, double y, double wide, double high, double reach, double clicked = ClickReach)
        {
            double dx = x - PX, dy = y - PY, far = Math.Sqrt(dx * dx + dy * dy), much;
            if (Pointed)
            {
                if (far > Math.Max(clicked, reach) || Math.Abs(AimX - x) > wide / 2 || AimY > y + 5 || AimY < y - high) return;
                much = Math.Abs(AimX - x) + Math.Abs(AimY - (y - high / 2)) * 0.5;
            }
            else
            {
                if (far > reach) return;
                much = far - 9 * (dx * FaceX + dy * FaceY) / Math.Max(1, far);
            }
            if (much >= Least) return;
            (Least, Best) = (much, new WildUse(thing, index, x, y, wide, high));
        }
    }

    void Offers(ref Search look)
    {
        if (s.Gulps.HasSomebody)
        {
            s.Gulps.Offers(ref look);
            return;
        }
        s.Herbal.Offers(ref look);
        s.Bowls.Offers(ref look);
        s.Shore.Offers(ref look);
        s.Chests.Offers(ref look);
        s.Rest.Offers(ref look);
        s.Packs.Offers(ref look);
        s.Sites.Offers(ref look);
        s.Hermit.Offers(ref look);
        s.Yesterdays.Offers(ref look);
        s.OldShells.Offers(ref look);
        s.Errands.Offers(ref look);
        if (s.Errands.Waiting is { } w) look.Offer(WildThing.Folk, (int)w.Who, w.X, w.Y, 18, 34, 30);
    }

    // Whether the player can use anything at all: not from inside a slime (but for what hangs in one very large one, Gulps.Loose.cs), over a talk, with a line out or while something is being given to them.
    bool Can => s.Player.Alive && (s.Player.SwallowedBy == 0 || s.Gulps.HasSomebody) && s.Giving.Now == null && s.Angling.State == null && !s.Tavern.Holds && !s.Rest.Holds && !s.OldShells.Holds && !s.Sites.Holds && !s.Riding.Holds;

    /// <summary>One tick: what is nearest, and E on it.</summary>
    public void Step(in PlayerInput input)
    {
        Chosen = default;
        if (!Can) return;
        Player player = s.Player;
        var look = new Search { PX = player.Body.X, PY = player.Body.Y, Least = double.MaxValue };
        (look.FaceX, look.FaceY) = player.Heading switch { Heading.North => (0.0, -1.0), Heading.East => (1.0, 0.0), Heading.West => (-1.0, 0.0), _ => (0.0, 1.0) };
        Offers(ref look);
        Chosen = look.Best;
        if (input.InteractPressed && Chosen.Thing != WildThing.None) Use(Chosen);
    }

    /// <summary>What a pointer at a place in the world is on, of all that can be used now from where the player is; nothing if it is on none of it.</summary>
    public WildUse? Pointed(double aimX, double aimY)
    {
        if (!Can) return null;
        var look = new Search { Pointed = true, AimX = aimX, AimY = aimY, PX = s.Player.Body.X, PY = s.Player.Body.Y, Least = double.MaxValue };
        Offers(ref look);
        return look.Best.Thing == WildThing.None ? null : look.Best;
    }

    /// <summary>Uses something, as Chosen or Pointed gave it. It says whether anything came of it.</summary>
    public bool Use(in WildUse use)
    {
        if (!Can) return false;
        s.Player.LookTo(use.X - s.Player.Body.X, use.Y - s.Player.Body.Y);
        return use.Thing switch
        {
            WildThing.Flower => s.Herbal.Use(use.Index),
            WildThing.Folk => s.Errands.Speak(),
            WildThing.Bowl => s.Bowls.Use(use.X, use.Y),
            WildThing.Found => s.Errands.Finds(use.Index),
            WildThing.Washed => s.Shore.Use(Unpack(use.Index).X, Unpack(use.Index).Y),
            WildThing.Chest => s.Chests.Use(Unpack(use.Index).X, Unpack(use.Index).Y),
            WildThing.Bed => s.Rest.Use(Unpack(use.Index).X, Unpack(use.Index).Y),
            WildThing.Pack => s.Packs.Use(use.Index),
            WildThing.Legs => s.Chests.Catches(use.Index),
            WildThing.Site => s.Sites.Use(Unpack(use.Index).X, Unpack(use.Index).Y),
            WildThing.Hermit => s.Hermit.Speaks(),
            WildThing.Gulp => s.Gulps.Tugs(),
            WildThing.Feast => s.Yesterdays.Eats(),
            WildThing.OldShell => s.OldShells.Uses(use.Index),
            _ => false,
        };
    }
}
