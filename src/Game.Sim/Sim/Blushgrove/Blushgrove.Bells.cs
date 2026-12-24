// The bellflowers (Blushgrove.cs is the hub): five round a blossom of tiles, one note each. They have a tune of their own, and the wind plays it to whoever stands and listens (the client, by the clock). Rung in that order each goes on glowing; the
// last brings up a chest out of the middle, with a robe in it. A wrong one, or a long wait, and they are dark again: nothing is lost by it.

using Game.Content;
using Game.Worlds;

namespace Game.Sim;

public sealed partial class Blushgrove
{
    /// <summary>Their tune: which bell, by its place in the ring from the north, the way the clock goes.</summary>
    public static readonly int[] TheTune = [0, 2, 4, 1, 3];

    /// <summary>How long after the last note the chest comes up, and after how long a wait the tune is forgotten.</summary>
    public const double ChestAfter = 0.75, TuneLasts = 9;

    /// <summary>True once the chest is up, shut or open.</summary>
    public bool ChestIsUp(GroveState st) => Object(st, BlushgrovePlan.Chest) is Tiles.GroveChest or Tiles.GroveChestOpen;

    void Ring(GroveState st, int bell)
    {
        (double x, double y) = Foot(st, BlushgrovePlan.Bells[bell]);
        Tell(GroveMoment.Rings, x, y, bell);
        if (ChestIsUp(st) || st.Tune == TheTune.Length) return;
        st.TuneFor = 0;
        if (TheTune[st.Tune] == bell) st.Tune++;
        else
        {
            if (st.Tune > 0) Tell(GroveMoment.TuneBreaks, x, y, bell);
            st.Tune = TheTune[0] == bell ? 1 : 0;
        }
    }

    /// <summary>How often the wind plays it while nobody else does, how long from note to note, and from how far off it is heard, in seconds and tiles.</summary>
    public const double WindEvery = 17, WindNote = 0.62, WindHeard = 11;

    void Bells(GroveState st, double dt)
    {
        if (st.Tune == 0)
        {
            // The wind, by the clock alone, until the chest has come.
            double now = s.Clock % WindEvery;
            int note = (int)(now / WindNote);
            if (note >= TheTune.Length || now - note * WindNote >= dt || ChestIsUp(st)) return;
            (double wx, double wy) = Foot(st, BlushgrovePlan.Bells[TheTune[note]]);
            if (Away(s.Player.Body.X, s.Player.Body.Y, wx, wy) < WindHeard * TS) Tell(GroveMoment.WindRings, wx, wy, TheTune[note]);
            return;
        }
        st.TuneFor += dt;
        if (st.Tune < TheTune.Length)
        {
            if (st.TuneFor >= TuneLasts) st.Tune = 0;
            return;
        }
        if (ChestIsUp(st) || st.TuneFor < ChestAfter) return;
        // It waits for whoever stands on the blossom to step off it.
        (double x, double y) = ((st.X + BlushgrovePlan.Chest.X + 0.5) * TS, (st.Y + BlushgrovePlan.Chest.Y + 0.5) * TS);
        if (Math.Abs(s.Player.Body.X - x) < TS && Math.Abs(s.Player.Body.Y - y) < TS) return;
        s.World.SetTile(TileLayer.Object, st.X + BlushgrovePlan.Chest.X, st.Y + BlushgrovePlan.Chest.Y, Tiles.GroveChest);
        (st.Tune, st.TuneFor) = (0, 0);
        Tell(GroveMoment.ChestComes, x, y);
    }
}
