// What an errand has put somewhere in the world for the player to find (Lead.Thing; Errands.cs is the hub; decision 0158): it lies on the ground far in, or where the water has washed it up, or is buried under a mark and has to be dug for. The errand says at what place; the tile is chosen here once all of the
// place is made (Spots.cs), and kept. Whoever loses what they have found finds it there again.

using Engine;
using Game.Content;
using Game.Worlds;

namespace Game.Sim;

public sealed partial class Errands
{
    /// <summary>How many times one digs for what is buried.</summary>
    public const int Digs = 4;

    /// <summary>Raised as something is dug for, and as it is had: which item, where, and how often it has been dug for; 0 as it is taken.</summary>
    public event Action<ushort, double, double, int>? Unearths;

    /// <summary>Something that lies out there: which item, how it lies, where its foot is in the world's art pixels, and how far it is dug out.</summary>
    public readonly record struct Lying(ushort Item, LeadLies How, double X, double Y, int Dug);

    /// <summary>What lies out there now, one by one: false when there is no more. `at` is where to go on from, 0 first. (By number: whoever draws it does so each frame.)</summary>
    public bool Lies(ref int at, out Lying lying)
    {
        for (; at < 16 * lines.Length; at++)
        {
            ErrandState line = lines[at / 16];
            int k = at % 16;
            if (line is not { Taken: true, Now: { } now } || k >= now.Leads.Length || k >= line.Places.Length || now.Leads[k].Thing.Length == 0 || line.Places[k] is not { Met: false, Spot: { } spot, Dug: var dug }) continue;
            lying = new Lying(Items.Named(now.Leads[k].Thing)!.Id, now.Leads[k].Lies, (spot.X + 0.5) * TS, (spot.Y + 1) * TS - 3, dug);
            at++;
            return true;
        }
        lying = default;
        return false;
    }

    // Three times a second: what has no tile yet is given one, if the world is made there; and what was found and is lost lies there again.
    void Lays()
    {
        foreach (ErrandState line in lines)
        {
            if (line is not { Taken: true, Now: { } now }) continue;
            for (int k = 0; k < now.Leads.Length && k < line.Places.Length; k++)
            {
                if (now.Leads[k].Thing.Length == 0) continue;
                ErrandPlace place = line.Places[k];
                if (place is { Met: true, Spot: not null } && now.Kind == ErrandKind.Bring && now.What == now.Leads[k].Thing && !Anywhere(Items.Named(now.What)!.Id)) line.Places[k] = place with { Met = false, Dug = 0 };
                else if (place is { Met: false, Spot: null } && Spots.Made(s, place.At) && Settles(now.Leads[k], place.At, k) is { } spot) line.Places[k] = place with { Spot = spot };
            }
        }
    }

    // Whether an item is with the player or lies about near them.
    internal bool Anywhere(ushort item)
    {
        if (s.Player.Bag.CountOf(item) > 0 || s.Giving.Gives(item)) return true;
        for (int k = 0; k < s.Drops.All.Count; k++)
            if (s.Drops.All[k].Item == item) return true;
        return false;
    }

    // The tile of a place where something is to lie; among those that are as good one by the world's seed. Nothing if there is none.
    (int X, int Y)? Settles(Lead lead, (int X, int Y, int Wide, int High) at, int which)
    {
        int[] steps = Spots.Steps(s, at);
        (int X, int Y)? best = null;
        long most = 0;
        for (int y = at.Y; y < at.Y + at.High; y++)
            for (int x = at.X; x < at.X + at.Wide; x++)
            {
                int far = steps[(y - at.Y) * at.Wide + x - at.X];
                if (far == 0) continue;
                uint lot = Hash.Bits(x, y, s.World.Seed ^ (0x71E5 + 31 * which + lead.Thing.Length)) % 1000;
                long worth = lead.Lies switch
                {
                    LeadLies.Open => 1000L * far + lot,
                    LeadLies.Shore => Spots.Wet(s.World, x + 1, y) || Spots.Wet(s.World, x - 1, y) || Spots.Wet(s.World, x, y + 1) || Spots.Wet(s.World, x, y - 1) ? 1 + lot : 0,
                    _ => far > 4 && s.World.GetTile(TileLayer.Floor, x, y) == Tiles.None && Spots.Round(s.World, x, y, 1, Spots.Dry) == 9 ? 1 + lot : 0,
                };
                if (worth > most) (most, best) = (worth, (x, y));
            }
        return best;
    }

    // What the player could take, or dig for, from where they are (Wild.cs).
    internal void Offers(ref Wild.Search look)
    {
        int at = 0;
        while (Lies(ref at, out Lying lying)) look.Offer(WildThing.Found, at - 1, lying.X, lying.Y, 20, 18, 27);
    }

    /// <summary>The player reaches for something that lies there, or digs for it. It says whether anything came of it.</summary>
    internal bool Finds(int index)
    {
        if (index < 0 || !Lies(ref index, out Lying lying)) return false;
        ErrandState line = lines[(index - 1) / 16];
        int k = (index - 1) % 16;
        ErrandPlace place = line.Places[k];
        if (lying.How == LeadLies.Buried && place.Dug < Digs - 1)
        {
            line.Places[k] = place with { Dug = place.Dug + 1 };
            s.Sounds.At(TileSounds.Of(Tiles.Of(Tiles.EarthWall)).Dig, lying.X, lying.Y);
            Unearths?.Invoke(lying.Item, lying.X, lying.Y, place.Dug + 1);
            return true;
        }
        line.Places[k] = place with { Met = true };
        s.Giving.Give(lying.Item, lying.X, lying.Y - 8);
        Unearths?.Invoke(lying.Item, lying.X, lying.Y, 0);
        Did("found");
        return true;
    }
}
