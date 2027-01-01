// What goes with a net as the game shows it (decision 0270; NetDrawings.g.cs is written by tools/mockups/export_nets.py): in the bag, as a dome of glass or a jar in the world, and what of the glass is before whoever lives under it.

using Engine.Graphics;
using Game.Content;

namespace Game.Art;

public static class NetArt
{
    /// <summary>What of a dome's glass is before whoever is in it.</summary>
    public static Picture Shine => shine.Value;
    static readonly Lazy<Picture> shine = new(static () => Of(NetDrawings.Shine));

    static Picture Of(Drawing drawing) => new(drawing.Colour(), drawing.OriginX, drawing.OriginY);

    /// <summary>A thing in the bag, or null for what is none of these.</summary>
    public static PixelCanvas? Held(ushort item) => item < Items.Net || item >= Items.FirstNetted ? null : (item - Items.Net) switch
    {
        0 => NetDrawings.Net, 1 => NetDrawings.SilkNet, 2 => NetDrawings.Glass, 3 => NetDrawings.Dome, 4 => NetDrawings.Lamp, 5 => NetDrawings.LookingGlass, _ => NetDrawings.Pin,
    } is var drawing ? drawing.Colour() : null;

    /// <summary>A dome as its state has it: on a bit of the ground that whoever is in it came from.</summary>
    public static Picture Dome(int state) => Of(NetDrawings.Domes[Ground(state - 1)]) with { ShadowWidth = 14 };

    public static Picture Jar => Of(NetDrawings.Jar) with { ShadowWidth = 11 };

    // On grass, sand, ash, silver grass, water, slate or earth (netthings.py's DOMES).
    static int Ground(int page) => page < 0 ? 0 : Netted.All[page].Creature switch
    {
        "butterfly-ash" or "emberfly" => 2,
        "butterfly-moon" => 3,
        "dragonfly" or "dragonfly-blue" or "dragonfly-red" or "dragonfly-gold" or "duck" or "drake" or "duckling" or "pond-skater" => 4,
        "scorpling" or "hermit-crab" or "hermit-crab-cup" or "hermit-crab-skull" or "hermit-crab-helmet" => 1,
        "roller" or "lamp-snail" or "gem-beetle-rose" or "gem-beetle-gold" or "gem-beetle-violet" or "gem-beetle-aqua" => 5,
        "newt" or "lamp-moth" or "skull-moth" or "cave-cricket" or "mouse" or "mouse-gold" => 6,
        _ => 0,
    };

    /// <summary>In which pose one lies in the bag.</summary>
    public static (Game.Sim.Heading Way, FoePose Pose) InTheBag(ushort kind) =>
        Creatures.IsButterfly(kind) || kind is Creatures.LampMoth or Creatures.SkullMoth ? (Game.Sim.Heading.South, FoePose.Fly0)
        : kind is Creatures.Firefly or Creatures.Emberfly ? (Game.Sim.Heading.South, FoePose.Fly1)
        : Creatures.IsDragonfly(kind) ? (Game.Sim.Heading.East, FoePose.Fly0)
        : kind is Creatures.Ladybird or Creatures.LadybirdGold or Creatures.Grasshopper or Creatures.GrasshopperGold or Creatures.CaveCricket ? (Game.Sim.Heading.East, FoePose.Stand)
        : (Game.Sim.Heading.East, FoePose.Walk0);
}
