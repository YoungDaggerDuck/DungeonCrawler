// A great glowcap (Sites.cs is the hub): shaken, its dust comes down over whoever did it. It is light: their Glow is full, and for a good while they carry more light than they had. Then it is dark until it has made new dust, which takes it a day (the growth table's).

using Game.Content;
using Game.Worlds;

namespace Game.Sim;

public sealed partial class Sites
{
    /// <summary>How long one shines of its dust, in seconds.</summary>
    public const double ShinesFor = 300;

    bool Shake(int x, int y)
    {
        // (What is in the nest on top of it stays there: its state.)
        s.World.SetTile(TileLayer.Object, x, y, Tiles.GreatGlowcapDark, s.World.GetState(TileLayer.Object, x, y));
        s.Player.Glow = GlowStore.Most;
        s.Player.Shines(ShinesFor);
        double fx = (x + 0.5) * TS, fy = (y + 1) * TS;
        s.Sounds.At(Cues.DustFalls, fx, fy - 20);
        s.Note(new Note(NoteKind.Told, "Its dust is all over you. You shine"));
        Tell(SiteMoment.DustFalls, fx, fy);
        return true;
    }
}
