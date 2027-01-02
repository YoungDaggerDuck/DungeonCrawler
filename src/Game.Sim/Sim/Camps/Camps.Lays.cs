// What stands in a camp (Camps.cs is the hub; decisions 0216 and 0258), set up as it grows, and always while nobody is near: a thing goes only where nothing else is, so that whatever the player has put there, or taken, stays as they left it. The chest is a plain one until there is a captain, then a strongbox; once it has been
// emptied, it is full again when they have come back.

using Engine;
using Game.Content;
using Game.Worlds;

namespace Game.Sim;

public sealed partial class Camps
{
    // Everything of a stage and of those before it that is not there. `again` is true for a camp that has come back after it was beaten.
    void Furnish(Camp c, int stage, bool again)
    {
        if (c.Stage == 0) ThrowsOut(c);
        foreach (CampThing thing in c.Setting.Things)
            if (thing.Stage <= stage && (thing.Stage > c.Stage || again || CampSetting.IsHome(thing.Tile)) && thing.Tile != "camp-fire") Puts(c, Tiles.Named(thing.Tile)!, thing.X, thing.Y);
        if (stage >= 2) Chest(c, stage);
        if (stage >= CampPlan.Stages && c.Setting.Cage is { } cage && s.World.GetTile(TileLayer.Object, c.X + cage.X, c.Y + cage.Y) == Tiles.CampCage && (c.Captive == 0 || again))
        {
            // Somebody is in it: a postman, the first time there is a cage anywhere in the world; and after that whatever they could catch.
            c.Captive = seized == 0 ? 1 : 2;
            if (c.Captive == 1) seized = 1;
            Cage(c, open: false);
        }
        c.Stage = stage;
    }

    // Which tent of all there are stands at a place of the layout: one cloth to a camp, by where it lies, and each tent pitched another way than the one before.
    static int TentAt(Camp c, int x)
    {
        int before = 0;
        foreach (CampThing thing in c.Setting.Things)
        {
            if (thing.Tile != "raven-tent") continue;
            if (thing.X == x) break;
            before++;
        }
        return Tents.Of(Hash.Below(c.X, c.Y, 0xCA3B, Tents.OfThieves), (before + Hash.Below(c.X, c.Y, 0xCA3C, Tents.Shapes)) % Tents.Shapes);
    }

    // Sets something up on all of its tiles, if there is nothing on any of them.
    bool Puts(Camp c, TileKind kind, int x, int y)
    {
        int own = kind.Id == Tiles.RavenTent ? TentAt(c, x) : kind.Id == Tiles.GoblinHut ? Tiles.HutOf(c.Land, HutAt(c, x) + Hash.Below(c.X, c.Y, 0xCA3B, 8)) : 0;
        World world = s.World;
        for (int north = 0; north < kind.Deep; north++)
            for (int east = 0; east < kind.Wide; east++)
            {
                int tx = c.X + x + east, ty = c.Y + y - north;
                if (world.IsWall(tx, ty) || world.GetTile(TileLayer.Object, tx, ty) != Tiles.None || Tiles.NoFooting(world.GetTile(TileLayer.Ground, tx, ty))) return false;
            }
        for (int north = 0; north < kind.Deep; north++)
            for (int east = 0; east < kind.Wide; east++) world.SetTile(TileLayer.Object, c.X + x + east, c.Y + y - north, kind.Id, Tiles.IsBroad[kind.Id] ? Tiles.PartState(kind.Id, east, north, own) : (byte)0);
        return true;
    }

    void Chest(Camp c, int stage)
    {
        int x = c.X + c.Setting.Chest.X, y = c.Y + c.Setting.Chest.Y, line = FoundChests.Of(CampPlan.ChestOf(c.Folk, stage));
        World world = s.World;
        for (int k = 0; k < 2; k++)
        {
            ushort there = world.GetTile(TileLayer.Object, x + k, y);
            // One that somebody keeps their own things in, or anything else that has been set down there, stays.
            if (world.IsWall(x + k, y) || there != Tiles.None && (!Tiles.IsHomeChest(there) || !Chests.IsUnopened(world, x, y) && s.Chests.Holds(x, y))) return;
        }
        if (Chests.SealAt(world, x, y) == line) return;
        s.Chests.Clears(x, y);
        Chests.Lay(world, x, y, line);
    }

    /// <summary>True while a tent or a hut of a camp stands.</summary>
    bool Standing(Camp c)
    {
        for (int k = 0; k < c.Setting.Homes.Length; k++)
            if (HomeUp(c, k)) return true;
        return false;
    }

    // Whether one of their homes does, by its place in the order they are set up in.
    bool HomeUp(Camp c, int home) => c.Setting.Homes[home] is var at && s.World.GetTile(TileLayer.Object, c.X + at.X, c.Y + at.Y) is Tiles.RavenTent or Tiles.GoblinHut;

    // Lights their fire and the lamps of their gate, or lets them go out.
    void Burns(Camp c, bool lit, bool told = false)
    {
        foreach (CampThing thing in c.Setting.Things)
        {
            if (thing.Tile == "goblin-hut") Kindles(c, thing, lit);
            if (thing.Tile == "camp-gate" && s.World.GetTile(TileLayer.Object, c.X + thing.X, c.Y + thing.Y) is Tiles.CampGate or Tiles.CampGateOut)
                s.World.SetTile(TileLayer.Object, c.X + thing.X, c.Y + thing.Y, lit ? Tiles.CampGate : Tiles.CampGateOut);
            if (thing.Tile != "camp-fire") continue;
            int x = c.X + thing.X, y = c.Y + thing.Y;
            ushort want = lit ? Tiles.CampFire : Tiles.CampFireOut;
            for (int k = 0; k < 2; k++)
                if (s.World.GetTile(TileLayer.Object, x + k, y) is var there && (there == Tiles.CampFire || there == Tiles.CampFireOut) && there != want) s.World.SetTile(TileLayer.Object, x + k, y, want, Tiles.PartState(want, k, 0));
            if (lit && s.World.GetTile(TileLayer.Object, x, y) == Tiles.None) Puts(c, Tiles.Of(want), thing.X, thing.Y);
            if (told)
            {
                s.Sounds.At(Cues.FireDies, (x + 1) * TS, y * TS);
                Tell(CampMoment.FireDies, (x + 1) * TS, (y + 1) * TS);
            }
        }
    }
}
