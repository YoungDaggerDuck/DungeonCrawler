// A small hand-made cave for the window to show until the world is generated from a seed (milestone 7).
// It is a map written as text (Game.Sim's TextMap), so it is also what --overview paints for now.
// '@' is where the player starts, and each 'm' a mossback.

using Game.Gen;
using Game.Worlds;

namespace Game.Client;

public static class DemoWorld
{
    public static readonly TextMap Map = new(
        "####################################",
        "####eeeeeeeeee#########eeeeeeeeee###",
        "###eee......eeee#####eeee......eee##",
        "##eee.........eeee#eeee.........eee#",
        "##ee......t.....eeeee............ee#",
        "##ee.............eee.....,,,.....ee#",
        "##ee..............e.....,,,,,....ee#",
        "##eee..........@........,,,,,...eee#",
        "###eee..................,,,,....ee##",
        "####eee.....ff.....eee.........eee##",
        "#####eeee...ff....eeeee......eeee###",
        "######eeeee......eee#eee...eeee#####",
        "#######eeee......ee###ee...ee#######",
        "######eeee.......ee###ee...eee######",
        "#####eee..........eeeee.....eee#####",
        "####eee....t.......eee...t...eee####",
        "####ee...................m........##",
        "####ee.....    ..............ee...##",
        "####eee....    ............eeee..###",
        "#####eeee..................eeeeee###",
        "#######eeeeeeeeeeeeeeeeeeeeeee######",
        "####################################");

    /// <summary>The demo world, and where the figure starts, in art pixels.</summary>
    public static (World World, double StartX, double StartY) Make()
    {
        World world = Map.ToWorld();
        (int x, int y) = Map.Mark('@');
        return (world, (x + 0.5) * World.TS, (y + 0.5) * World.TS);
    }
}
