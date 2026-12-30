// What the places of people and of old things are furnished with (decision 0215; ObjectArt.cs is the hub; the drawings are PropDrawings.g.cs, written by tools/mockups/export_props.py). What lies over several tiles is painted whole and cut where its tiles meet, a piece to each tile of its front row, so that
// each is lit from its own tile and no line runs between them; what lies flat is cut into its tiles likewise.

using Engine;
using Engine.Graphics;
using Game.Content;

namespace Game.Art;

public static partial class ObjectArt
{
    static bool OfProps(ushort kind) => kind is > Tiles.LastMine and <= Tiles.LastProp and not (Tiles.VigilRing or Tiles.DrownedFloor or Tiles.DrownedWater or Tiles.BasaltStep or Tiles.RollBridge or Tiles.HallPaving or Tiles.HallPavingBroken or Tiles.ScaldWater);

    // What it looks like is its tile's state: what is in a kettle, which part of a rug a tile is.
    static bool PropByState(ushort kind) => kind is Tiles.Kettle or Tiles.HermitRug or Tiles.CampBell or Tiles.VigilChest or Tiles.YesterChest or Tiles.DrownedPost or Tiles.DrownedChest or Tiles.MineBoards or Tiles.MineBoardsLeft || OfProps(kind) && Tiles.IsBroad[kind];

    static Drawing[] PropDrawingsOf(ushort kind) => kind switch
    {
        Tiles.HermitStove => PropDrawings.Stoves, Tiles.HermitBooks => PropDrawings.Bookcases, Tiles.HermitDesk => PropDrawings.Desks, Tiles.HermitCandles => PropDrawings.Candles, Tiles.HermitSack => PropDrawings.Sacks,
        Tiles.HermitBed => PropDrawings.Beds, Tiles.HermitRug => PropDrawings.Rugs, Tiles.Kettle => PropDrawings.Kettles,
        Tiles.RavenTent => PropDrawings.Tents, Tiles.CampFire => PropDrawings.CampFires[..^1], Tiles.CampFireOut => PropDrawings.CampFires[^1..], Tiles.CampBench => PropDrawings.CampBenches, Tiles.CampChair => PropDrawings.CampChairs, Tiles.CampSack => PropDrawings.CampSacks,
        Tiles.Palisade => PropDrawings.Palisades, Tiles.CampGate => PropDrawings.CampGates[..1], Tiles.Gulp or Tiles.GulpSide or Tiles.SunkenChest => PropDrawings.CageBacks, Tiles.LightWeed => PropDrawings.LightWeeds, Tiles.TallGlowcap => PropDrawings.TallGlowcaps, Tiles.BounceCap => PropDrawings.BounceCaps,
        >= Tiles.GreatCrystalFirst and < Tiles.GreatCrystalOpenFirst => PropDrawings.GreatCrystals[(kind - Tiles.GreatCrystalFirst)..(kind - Tiles.GreatCrystalFirst + 1)],
        >= Tiles.GreatCrystalOpenFirst and < Tiles.ChimeFirst => PropDrawings.GreatCrystalsOpen[(kind - Tiles.GreatCrystalOpenFirst)..(kind - Tiles.GreatCrystalOpenFirst + 1)],
        Tiles.DrownedPost => PropDrawings.DrownedPosts, Tiles.DrownedChest => PropDrawings.DrownedChests, Tiles.DrownedChestSide or Tiles.OldShellSide or Tiles.BasaltStepDown or Tiles.MineBoardsSide or Tiles.GreatBell or Tiles.GreatBellSide => PropDrawings.CageBacks, Tiles.MineBoards => PropDrawings.MineBoards, Tiles.MineBoardsLeft => PropDrawings.MineBoardsLeft,
        Tiles.GlowBerry => PropDrawings.GlowBerries,
        Tiles.YesterThing => PropDrawings.CageBacks, Tiles.YesterPlinth => PropDrawings.YesterPlinths, Tiles.YesterRubble => PropDrawings.YesterRubble, Tiles.YesterChest => PropDrawings.YesterChests,
        Tiles.Brazier => PropDrawings.Braziers, Tiles.BrazierLit => PropDrawings.BraziersLit, Tiles.BrazierSpent => PropDrawings.BraziersSpent, Tiles.VigilChest => PropDrawings.VigilChests, Tiles.VigilChestSide => PropDrawings.CageBacks,
        >= Tiles.ChimeFirst and < Tiles.Brazier => PropDrawings.ChimeCrystals[(kind - Tiles.ChimeFirst)..(kind - Tiles.ChimeFirst + 1)], Tiles.CampGateOut => PropDrawings.CampGates[1..], Tiles.RavenBanner => PropDrawings.CampBanners, Tiles.CampBell => PropDrawings.CampBells, Tiles.CampLoot => PropDrawings.CampLoots, Tiles.CampDice => PropDrawings.CampDice, _ => PropDrawings.CageFronts,
    };

    /// <summary>In how many pictures what burns there does: the thieves' fire.</summary>
    public const int BurnFrames = 6;

    // (A bounce cap has three: at rest, pressed, sprung up. Which is seen is not the clock's to say: Scene.Bounce.cs.)
    static int PropFrames(ushort kind) => kind switch { Tiles.CampFire or Tiles.BrazierLit => BurnFrames, Tiles.BounceCap => 3, _ => 1 };

    // How many tiles across and down a thing that lies flat is.
    static (int Wide, int High) FlatParts(ushort kind) => kind == Tiles.HermitRug ? (3, 2) : (1, 1);

    // Counted once: the drawings are made anew each time they are asked for.
    static class PropCounts
    {
        public static readonly int[] Of = [.. Enumerable.Range(0, Tiles.Count).Select(k => !OfProps((ushort)k) ? 0 : PropDrawingsOf((ushort)k).Length / PropFrames((ushort)k) * Tiles.Of((ushort)k).Wide * FlatParts((ushort)k).Wide * FlatParts((ushort)k).High)];
    }

    static int PropDesigns(ushort kind) => PropCounts.Of[kind];

    /// <summary>Which picture a tile of it shows, by its state: of a broad thing first which it is, then which piece.</summary>
    static int PropShape(ushort kind, byte state) => Tiles.IsBroad[kind] ? Math.Min(Tiles.OwnOf(state), PropDrawingsOf(kind).Length / PropFrames(kind) - 1) * Tiles.Of(kind).Wide + Tiles.PartOf(kind, state).East : Math.Min(state, PropDesigns(kind) - 1);

    static Picture PropPicture(ushort kind, int design, int frame)
    {
        const int TS = Look.TS;
        if (Tiles.Of(kind).Unseen) return new Picture(new PixelCanvas(1, 1), 0, 1);
        int broad = Tiles.Of(kind).Wide;
        (int across, int down) = FlatParts(kind);
        Drawing[] all = PropDrawingsOf(kind);
        if (across * down > 1)
        {
            Drawing whole = all[design / (across * down) % all.Length];
            design %= across * down;
            PixelCanvas piece = new(TS, TS), from = whole.Colour();
            for (int y = 0; y < TS; y++)
                for (int x = 0; x < TS; x++)
                    if (design % across * TS + x < from.Width && design / across * TS + y < from.Height) piece.SetPixel(x, y, from.GetPixel(design % across * TS + x, design / across * TS + y));
            return new Picture(piece, TS / 2, TS);
        }
        int frames = PropFrames(kind);
        Drawing drawn = all[(design / broad * frames + frame % frames) % all.Length];
        PixelCanvas colour = drawn.Colour(), cast = Cast(colour, 7, ShadePlum);
        // A cage's floor and back lie under whoever is in it: they are its ground (Scene.Camps.cs draws who that is).
        PixelCanvas? ground = null;
        if (kind == Tiles.CampCage)
        {
            Drawing back = PropDrawings.CageBacks[0];
            ground = Placed(back.Colour(), colour.Width, colour.Height, drawn.OriginX - back.OriginX, drawn.OriginY - back.OriginY);
        }
        // (What shines of light weed is a picture of its own, and how much of it is seen changes: Scene.Lake.cs.)
        PixelCanvas? shines = kind == Tiles.LightWeed ? PropDrawings.LightWeedsLit[design % all.Length] is var lit ? Placed(lit.Colour(), colour.Width, colour.Height, drawn.OriginX - lit.OriginX, drawn.OriginY - lit.OriginY) : null : drawn.Shining();
        // (A fence's shadow is in the ground's own picture: TerrainPainter.Fences.cs. A gate has none: it stands between two of them, and nearly all of it is over one's head.)
        if (broad == 1) return new Picture(colour, drawn.OriginX, drawn.OriginY, shines) { Cast = kind is Tiles.Palisade or Tiles.CampGate or Tiles.CampGateOut ? null : cast };
        int part = design % broad, west = drawn.OriginX - broad * TS / 2 + part * TS, left = part == 0 ? 0 : west, right = part == broad - 1 ? colour.Width : west + TS;
        return new Picture(Crop(colour, left, right - left), west + TS / 2 - left, drawn.OriginY, shines == null ? null : Crop(shines, left, right - left)) { Cast = Crop(cast, left, (part == broad - 1 ? cast.Width : right) - left), Ground = ground == null ? null : Crop(ground, left, right - left) };
    }

    // The glow in the air round what burns there.
    static (int Radius, Rgba Colour) PropHalo(ushort kind) => kind switch
    {
        Tiles.HermitStove or Tiles.Kettle => (15, new Rgba(76, 36, 12)),
        Tiles.CampFire => (26, new Rgba(84, 38, 12)),
        Tiles.CampGate => (20, new Rgba(70, 38, 12)),
        Tiles.HermitCandles => (17, new Rgba(70, 48, 18)),
        >= Tiles.GreatCrystalFirst and < Tiles.ChimeFirst => (40, new Rgba(52, 30, 58)),
        Tiles.Brazier => (9, new Rgba(46, 18, 8)), Tiles.BrazierLit => (30, new Rgba(92, 46, 16)), Tiles.VigilChest => (12, new Rgba(26, 24, 18)),
        >= Tiles.ChimeFirst and < Tiles.Brazier => (13, new Rgba((byte)(Tiles.ChimeLights[kind - Tiles.ChimeFirst].R / 5), (byte)(Tiles.ChimeLights[kind - Tiles.ChimeFirst].G / 5), (byte)(Tiles.ChimeLights[kind - Tiles.ChimeFirst].B / 5))),
        _ => (8, new Rgba(20, 20, 20)),
    };
}
