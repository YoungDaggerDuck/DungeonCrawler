// What stands in the temple (milestone 19, decision 0120): the owner's choice of the mock-ups (tools/mockups/sanctuary.py and masonry.py), written out into
// TempleDrawings.g.cs. ObjectArt.cs is the hub. Each casts its shadow by the one rule (Cast), in the plum of stone and not the trees' green.
//
// A thing that stands over several tiles is drawn from one of them: a lamp keeper from its south-west tile, the altar from the middle of its south row, the
// waking stone from the middle of its own. A wall that came down is chosen by its tile's state, moss in a way by whether it is drawing back.

using Engine;
using Engine.Graphics;
using Game.Content;

namespace Game.Art;

public static partial class ObjectArt
{
    /// <summary>The tone of a shadow on stone.</summary>
    public static readonly Rgba ShadePlum = Rgba.Hex("#1c1430");

    /// <summary>How many designs a thicket of moss has, and as many again as it draws back.</summary>
    public const int ThicketDesigns = 3;

    /// <summary>True for a kind whose picture is chosen by its tile's state (ShapeAt).</summary>
    public static bool ByState(ushort kind) => kind is Tiles.TempleStub or Tiles.MossThicket or Tiles.SunGlass or Tiles.WhaleSkull or Tiles.WhaleRib or Tiles.WhaleBone or Tiles.Waystone or Tiles.GreatFossil || Loosely(kind) || FindByState(kind) || kind is Tiles.BlackBoulder or Tiles.IsleStone || OfBasalt(kind) || OfGrove(kind) || OfTavern(kind);

    /// <summary>True for a kind of the temple's, whose pictures are here.</summary>
    static bool OfTemple(ushort kind) => kind is >= Tiles.TempleStub and <= Tiles.PotOfTorches && Tiles.Of(kind).Layer == TileLayer.Object;

    static int TempleDesigns(ushort kind) => kind switch
    {
        Tiles.TempleStub => 8,
        Tiles.TemplePillar => 8,
        Tiles.TemplePillarBroken => 5,
        Tiles.PotRound or Tiles.PotTall or Tiles.PotWide or Tiles.PotSmall => 3,
        Tiles.Potsherds => 4,
        Tiles.FallenStone => 6,
        Tiles.FallenPillarWest or Tiles.FallenPillarEast => 2,
        Tiles.MossThicket => 2 * ThicketDesigns,
        _ => 1,
    };

    static Drawing TempleDrawing(ushort kind, int design, int frame) => kind switch
    {
        Tiles.TempleStub => TempleDrawings.Stubs[design],
        Tiles.TempleKeeper => TempleDrawings.Keeper,
        Tiles.TempleAltar => TempleDrawings.Altar[frame],
        Tiles.TemplePillar => TempleDrawings.Pillars[design],
        Tiles.TemplePillarBroken => TempleDrawings.BrokenPillars[design],
        Tiles.TempleLamp => TempleDrawings.Lamp,
        Tiles.FireLamp or Tiles.FailingLamp => TempleDrawings.FireLamp,
        Tiles.DeadLamp or Tiles.FailingLampOut => TempleDrawings.DeadLamp,
        Tiles.PotRound => TempleDrawings.PotRound[design],
        Tiles.PotTall => TempleDrawings.PotTall[design],
        Tiles.PotWide => TempleDrawings.PotWide[design],
        Tiles.PotSmall => TempleDrawings.PotSmall[design],
        Tiles.PotOfTorches => TempleDrawings.PotOfTorches,
        Tiles.Potsherds => TempleDrawings.Sherds[design],
        Tiles.FallenStone => TempleDrawings.Stones[design],
        Tiles.FallenPillarWest => TempleDrawings.DrumWest[design],
        Tiles.FallenPillarEast => TempleDrawings.DrumEast[design],
        Tiles.TempleCoffer => TempleDrawings.Coffer,
        Tiles.TempleCofferOpen => TempleDrawings.CofferOpen,
        Tiles.MossThicket => design < ThicketDesigns ? TempleDrawings.Thickets[design] : TempleDrawings.ThicketsLow[design - ThicketDesigns],
        _ => throw new ArgumentException($"There is no drawing for the temple's '{Tiles.Of(kind).Name}'."),
    };

    static Picture TemplePicture(ushort kind, int design, int frame)
    {
        // What nothing is drawn of is asked for all the same, by what goes through every kind.
        if (Tiles.Of(kind).Unseen) return new Picture(new PixelCanvas(1, 1), 0, 1);
        // The stone asleep is a little way down in the floor, moss along its foot, bound or free.
        if (kind is Tiles.WakingStone or Tiles.FreedStone) return StoneArt.Stone(kind == Tiles.WakingStone ? StoneFace.Asleep : StoneFace.FreeShut, StoneArt.AsleepDown);
        Drawing drawing = TempleDrawing(kind, design, frame);
        PixelCanvas colour = drawing.Colour();
        // A lamp keeper stands on two tiles by two, and is drawn from the western one: its middle is half a tile on.
        int across = kind == Tiles.TempleKeeper ? drawing.OriginX - Look.TS / 2 : drawing.OriginX;
        return new Picture(colour, across, drawing.OriginY, drawing.Shining())
        {
            Cast = Tiles.Of(kind).Flat ? null : Cast(colour, 0, ShadePlum),
        };
    }

    /// <summary>A torch the waking stone has drunk the fire of: the stake and the iron cup, and nothing in it.</summary>
    static Picture SpentTorch()
    {
        Picture lit = Torch(0);
        PixelCanvas colour = lit.Colour.Clone();
        for (int y = 0; y < colour.Height; y++)
            for (int x = 0; x < colour.Width; x++)
                if (lit.Glow!.GetPacked(x, y) != 0) colour.SetPixel(x, y, Rgba.Clear);
        return new Picture(colour, lit.OriginX, lit.OriginY) { ShadowWidth = lit.ShadowWidth };
    }

    // A thicket's picture: one of its designs by its place, whole or drawing back by its state.
    static int ThicketAt(int x, int y, byte state) => Hash.Below(x, y, 0xD351, ThicketDesigns) + (state != 0 ? ThicketDesigns : 0);
}
