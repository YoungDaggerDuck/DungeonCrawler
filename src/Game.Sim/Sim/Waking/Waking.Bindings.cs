// The three stones that bind the waking stone (Waking.cs is the hub; decision 0122), and what breaks them: a pick that is a match for stone, as it is for any stone. A cuff is in reach while its hand is stuck in the
// floor, the mask while the stone is bent low. A cuff breaks in two halves, a hand at a time; a piece of the mask comes off at a time, one a bow, however hard the blow. When the last is off it is free: the light comes back, every torch it
// drank burns again, moss and flowers grow about the lock, and the temple's coffer opens.

using Engine;
using Game.Content;
using Game.Worlds;

namespace Game.Sim;

public sealed partial class Waking
{
    /// <summary>How far out of its stones a blow may land and strike them all the same, in art pixels.</summary>
    const double Kindness = 9;

    /// <summary>
    /// A blow of the player's that has struck nothing alive: if it lands on a stone that binds it, that stone is struck, and it gives back what came of it. Nothing if it was not aimed at one. The
    /// blow lands where it was aimed, or as far that way as one can reach.
    /// </summary>
    public Strike? Struck(in Swing swing, double times)
    {
        if (State is not { } st || !Awake) return null;
        Body body = s.Player.Body;
        double length = Math.Sqrt(swing.DirX * swing.DirX + swing.DirY * swing.DirY), share = length > Player.Reach ? Player.Reach / length : 1;
        double x = body.X + swing.DirX * share, y = body.Y + swing.DirY * share;
        for (int k = 0; k < 2; k++)
        {
            StoneHand hand = st.Hands[k];
            if (hand.Act != HandAct.Sticks || hand.Cuff <= 0 || !Within(x, y, hand.X - 9, hand.Y - 26, hand.X + 9, hand.Y)) continue;
            if (Chip(swing.Harm, times, hand.X, hand.Y - 8) is not { } taken) return Sim.Strike.TooWeak;
            // Half of it at a time: loosened, the hand tears itself out of the floor.
            double least = hand.Cuff > CuffLoose ? CuffLoose : 0;
            hand.Cuff = Math.Max(least, hand.Cuff - taken);
            if (hand.Cuff > least) return Sim.Strike.Hurt;
            Tell(StoneMoment.Breaks, hand.X, hand.Y);
            hand.Again = 0;
            Do(hand, HandAct.Returns);
            if (hand.Cuff <= 0) st.Turn = 2; // with the other off too, it bows next
            return Sim.Strike.Broke;
        }
        if (!MaskInReach(st) || !Within(x, y, st.X - 20, st.Y - 34, st.X + 20, st.Y + 4)) return null;
        if (Chip(swing.Harm, times, st.X, st.Y - 14) is not { } much) return Sim.Strike.TooWeak;
        double floor = (Pieces - st.Broken - 1) * PieceHolds;
        st.Mask = Math.Max(floor, st.Mask - much);
        if (st.Mask > floor) return Sim.Strike.Hurt;
        Tell(StoneMoment.Breaks, st.X, st.Y);
        if (st.Mask > 0) Do(st, StoneAct.Reels);
        else
        {
            Tell(StoneMoment.Frees, st.X, st.Y);
            Do(st, StoneAct.Frees);
        }
        return Sim.Strike.Broke;
    }

    static bool Within(double x, double y, double x0, double y0, double x1, double y1) => x >= x0 - Kindness && x <= x1 + Kindness && y >= y0 - Kindness && y <= y1 + Kindness;

    // What a tool takes from one of its stones; nothing if it is too weak for them.
    double? Chip(int harm, double times, double x, double y)
    {
        if (harm <= Hardness)
        {
            s.Sounds.At(TileSounds.Of(Tiles.Of(Tiles.TempleWall)).TooHard, x, y);
            return null;
        }
        Tell(StoneMoment.Chips, x, y);
        return (harm - Hardness) * times;
    }

    /// <summary>Seconds the light takes to come back.</summary>
    public const double FreesFor = 1.9;

    void Free(WakingState st, double dt)
    {
        if (st.For <= dt * 1.5)
        {
            foreach (Wave wave in st.Waves) Lower(st, wave);
            st.Waves.Clear();
            st.Swells.Clear();
            st.Swells.Add(new Swell(st.HomeX + 0.5, st.HomeY + 0.5, 1, 7, 3.2, 4));
            Relight(st);
        }
        st.Dark = Math.Max(0, 1 - st.For / FreesFor);
        if (st.For < FreesFor + 0.5) return;
        Give(st);
        GoTo(st, (st.HomeX + 0.5) * World.TS, (st.HomeY + 1) * World.TS, StoneAct.Settles);
    }

    /// <summary>How far from the lock its coffer is looked for, in tiles.</summary>
    const int CofferWithin = 14;

    // What the temple gives for it (proposed, the owner's to judge): flowers in the moss about the lock, and its coffer open, with embers and blossoms in it. The first time a crown of glowcaps lies on
    // them, and every time after, walls of the temple's own stone, to build with.
    void Give(WakingState st)
    {
        for (int dy = -8; dy <= 8; dy++)
            for (int dx = -8; dx <= 8; dx++)
            {
                int x = st.HomeX + dx, y = st.HomeY + dy, far2 = dx * dx + dy * dy;
                // In the moss and out of the lock, here and there, never two side by side.
                if (far2 is < 12 or > 62 || !Tiles.IsTempleFloor(s.World.GetTile(TileLayer.Ground, x, y)) || s.World.GetTile(TileLayer.Floor, x, y) != Tiles.MossCarpet || ((x + y) & 1) != 0) continue;
                if (Hash.Below(x, y, 0xF10, 100) > 34 || Body.Blocked(s.World, x, y) || s.World.GetTile(TileLayer.Object, x, y) != Tiles.None || s.Player.Body.Covers(x, y)) continue;
                s.World.SetTile(TileLayer.Object, x, y, (Hash.Bits(x, y, 0xF11) & 1) == 0 ? Tiles.WhiteFlowers : Tiles.Flowers);
            }
        if (Nearest.Tile(st.HomeX, st.HomeY, CofferWithin, (x, y) => s.World.GetTile(TileLayer.Object, x, y) == Tiles.TempleCoffer) is not { } coffer) return;
        s.World.SetTile(TileLayer.Object, coffer.X, coffer.Y, Tiles.TempleCofferOpen);
        Tell(StoneMoment.Opens, (coffer.X + 0.5) * World.TS, (coffer.Y + 0.5) * World.TS);
        // It is a chest to look into from then on (Chests.Sites.cs): a crown for whoever frees a stone for the first time, stone to build with for whoever does so again, and with the first of all of them one of its own teeth.
        var holds = new List<(ushort Item, int Count)>();
        if (s.Shore.First(Items.OldStonesTooth)) holds.Add((Items.OldStonesTooth, 1));
        holds.Add(st.Times == 0 ? (Items.GlowcapCrown, 1) : (Items.TempleWall, 12));
        holds.AddRange([(Items.Ember, 6), (Items.Blossom, 4)]);
        s.Chests.Fills(coffer.X, coffer.Y, holds);
    }
}
