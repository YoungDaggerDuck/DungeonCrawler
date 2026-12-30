// What is seen in the light of the lantern of yesterday (decision 0227): the hall as it once was, which is a small world of its own at the same tiles, whatever moves in it and what light there is; and where the light is and how far it goes. Scene.Yesterday.cs fills it each frame; WorldRenderer.Past.cs draws it, and lays it over the world as it is, inside that light alone.

using Game.Content;
using Game.Sim;
using Game.Worlds;

namespace Game.Rendering;

public sealed class PastView
{
    /// <summary>The hall as it was, and which house of yesterday it is of; nothing while none is near.</summary>
    public World? World { get; private set; }
    public YesterHouse? House { get; private set; }

    /// <summary>Whatever moves there, as Scene.Movers; and its lights.</summary>
    public List<Mover> Movers { get; } = [];
    public List<MovingLight> Lights { get; } = [];

    /// <summary>The middle of the light and how far it goes, in art pixels; none of it, and nothing is drawn.</summary>
    public double X { get; set; }
    public double Y { get; set; }
    public double Reach { get; set; }

    public bool Shows => World != null && Reach > 2;

    /// <summary>For a house near: its hall as it was, made once.</summary>
    public void Of(YesterHouse? house)
    {
        if (house == House) return;
        (House, World) = (house, house == null ? null : Made(house));
    }

    // Timbered walls and boards of oak, and the room beside the hall open; rock round it, of which nothing is seen.
    static World Made(YesterHouse house)
    {
        var world = new World(1);
        int size = Chunk.Size;
        for (int cy = Engine.Num.FloorDiv(house.Y - 8, size); cy <= Engine.Num.FloorDiv(house.Y + YesterdayPlan.High + 8, size); cy++)
            for (int cx = Engine.Num.FloorDiv(house.X - 8, size); cx <= Engine.Num.FloorDiv(house.X + YesterdayPlan.Wide + 8, size); cx++)
            {
                world.AddChunk(new Chunk(cx, cy));
                for (int k = 0; k < Chunk.Area; k++)
                {
                    int x = cx * size + k % size, y = cy * size + k / size, i = x - house.X, j = y - house.Y;
                    char letter = i >= 0 && j >= 0 && i < YesterdayPlan.Wide && j < YesterdayPlan.High ? YesterdayPlan.Rows[j][i] : '?';
                    world.SetTile(TileLayer.Ground, x, y, Tiles.StoneGround);
                    if (letter == '?') world.SetTile(TileLayer.Wall, x, y, Tiles.StoneWall);
                    else world.SetTile(TileLayer.Floor, x, y, Tiles.OakFloor);
                    if (letter == 'H') world.SetTile(TileLayer.Wall, x, y, Tiles.TimberWall);
                }
            }
        world.SetTile(TileLayer.Object, house.X + YesterdayPlan.PlinthX, house.Y + YesterdayPlan.PlinthY, Tiles.YesterPlinth);
        return world;
    }

    /// <summary>What has been set down in the hall since it was a ruin is seen in the light too: a torch, a chest.</summary>
    public void Follow(World now)
    {
        if (House is not { } house || World is not { } then) return;
        for (int y = house.Y + 1; y < house.Y + YesterdayPlan.High; y++)
            for (int x = house.X + 1; x < house.X + YesterdayPlan.Wide; x++)
            {
                ushort thing = now.GetTile(TileLayer.Object, x, y);
                byte state = now.GetState(TileLayer.Object, x, y);
                int i = x - house.X, j = y - house.Y;
                if (YesterdayPlan.Then(i, j) is not Tiles.None and var chest) (thing, state) = (chest, chest == Tiles.YesterChest && house.Emptied ? (byte)1 : (byte)0);
                else if (thing is Tiles.YesterThing or Tiles.YesterRubble || thing != Tiles.None && YesterdayPlan.IsGrown(i, j)) (thing, state) = (Tiles.None, (byte)0);
                if (then.GetTile(TileLayer.Object, x, y) != thing || then.GetState(TileLayer.Object, x, y) != state) then.SetTile(TileLayer.Object, x, y, thing, state);
            }
    }
}
