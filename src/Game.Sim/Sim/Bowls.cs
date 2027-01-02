// Fish bowls that stand in the world (Tiles.Home.cs; decision 0159): a fish that one has in the hand goes into a bowl, and lives there; the one that was in it comes back into the bag. With nothing to put in, E takes out what is in it. A bowl that is dug up gives up its fish beside itself (Digging).
// What is in a bowl is the tile's state, so it is saved and hashed as every tile is.

using Engine;
using Game.Content;
using Game.Worlds;

namespace Game.Sim;

public sealed class Bowls(GameSession session)
{
    const int TS = World.TS;

    /// <summary>From how far off a bowl can be used, in art pixels.</summary>
    public const double Reach = 30;

    readonly GameSession s = session;

    /// <summary>The fish that a bowl's state says is in it; none for an empty one.</summary>
    public static FishKind? In(byte state) => state > 0 && state <= Fishes.All.Length ? Fishes.All[state - 1] : null;

    static readonly ushort Sings = Tiles.Named("pot-echo-lily")!.Id;

    // Which of its voices comes next. It decides nothing, and is not saved.
    int sung;

    /// <summary>Raised as a lily in a pot sings: which of the four voices, and where it stands.</summary>
    public event Action<int, double, double>? Sang;

    // The fish in the player's hand, if there is one there that has not been over a fire.
    FishKind? Held => s.Player.Held is { IsEmpty: false } held && held.Item >= Items.FirstFish && held.Item < Items.FirstGrilled ? Fishes.All[held.Item - Items.FirstFish] : null;

    /// <summary>The bowls about the player that something could be done with: any, with a fish in the hand; one that has a fish in it, with E alone, so that a pick still digs one up.</summary>
    internal void Offers(ref Wild.Search look)
    {
        bool fish = Held != null, netted = s.Nets.InHand >= 0;
        if (!fish && !netted && look.Pointed) return;
        int px = Num.FloorToInt(s.Player.Body.X / TS), py = Num.FloorToInt(s.Player.Body.Y / TS);
        for (int y = py - 2; y <= py + 2; y++)
            for (int x = px - 2; x <= px + 2; x++)
                if (s.World.GetTile(TileLayer.Object, x, y) == Sings) look.Offer(WildThing.Bowl, 1, (x + 0.5) * TS, (y + 1) * TS - 2, 16, 26, Reach);
                else if (Nets.IsDome(s.World.GetTile(TileLayer.Object, x, y)) && (netted || Nets.In(s.World.GetState(TileLayer.Object, x, y)) >= 0)) look.Offer(WildThing.Bowl, 2, (x + 0.5) * TS, (y + 1) * TS - 2, 16, 20, Reach);
                else if (s.World.GetTile(TileLayer.Object, x, y) == Tiles.FishBowl && (fish || In(s.World.GetState(TileLayer.Object, x, y)) != null)) look.Offer(WildThing.Bowl, 0, (x + 0.5) * TS, (y + 1) * TS - 2, 16, 20, Reach);
    }

    /// <summary>The bowl whose foot is at a place is used. It says whether anything came of it.</summary>
    internal bool Use(double footX, double footY)
    {
        int x = Num.FloorToInt(footX / TS), y = Num.FloorToInt(footY / TS);
        // An echo lily in a pot sings when it is touched: its four voices, one after another (decision 0158).
        if (s.World.GetTile(TileLayer.Object, x, y) == Sings)
        {
            s.Sounds.At(Cues.Lilies[sung], footX, footY, 0.8);
            Sang?.Invoke(sung, footX, footY);
            sung = (sung + (sung == 3 ? 2 : 1)) % 4;
            return true;
        }
        if (Nets.IsDome(s.World.GetTile(TileLayer.Object, x, y))) return s.Nets.UseDome(x, y);
        if (s.World.GetTile(TileLayer.Object, x, y) != Tiles.FishBowl) return false;
        FishKind? inside = In(s.World.GetState(TileLayer.Object, x, y)), held = Held;
        if (held == null && inside == null) return false;
        if (held != null) s.Player.Bag.Take(s.Player.Slot, 1);
        s.World.SetTile(TileLayer.Object, x, y, Tiles.FishBowl, held == null ? (byte)0 : (byte)(Fishes.IndexOf(held.Name) + 1));
        if (inside != null && Items.Named(inside.Name) is { } back && s.Player.Bag.Add(back.Id, 1) > 0) s.Drops.Spawn(back.Id, 1, s.Player.Body.X, s.Player.Body.Y);
        s.Sounds.At(held != null ? Cues.FishFalls : Cues.LineIn, footX, footY, 0.7);
        return true;
    }
}
