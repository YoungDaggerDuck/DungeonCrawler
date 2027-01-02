// What stands in the small places (milestone 31; ObjectArt.cs is the hub): the drawings are OpenDrawings.g.cs, written by tools/mockups/export_open.py. They are pictures as the far lands' things are (ObjectArt.Far.cs), cut where tiles meet and lit each from its own tile; what is unlike those is here: the red trees, which are the broad tree in other leaves, the iron fence, a grave's mound, and the bones of the dragon, a piece to a tile.

using Engine;
using Engine.Graphics;
using Game.Content;

namespace Game.Art;

public static partial class ObjectArt
{
    static bool OfPlaces(ushort kind) => kind is >= Tiles.FirstPlaceThing and <= Tiles.LastPlaceThing or >= Tiles.FirstReefThing and <= Tiles.LastReefThing or >= Tiles.FirstHeathThing and <= Tiles.LastHeathThing or >= Tiles.FirstMarshThing and <= Tiles.LastMarbleThing;

    // What of it goes by its tile's state or its neighbours, and is made here.
    static bool PlaceByState(ushort kind) => kind is Tiles.GraveMound or Tiles.DragonBones or Tiles.DragonFingers;

    static Drawing[] PlaceDrawingsOf(ushort kind) => kind switch
    {
        Tiles.Pumpkins => OpenDrawings.Pumpkins, Tiles.Melons => OpenDrawings.Melons, Tiles.Maize => OpenDrawings.Maize, Tiles.Wheat => OpenDrawings.Wheat, Tiles.TurnipTops => OpenDrawings.Turnips, Tiles.Scarecrow => OpenDrawings.Scarecrows, Tiles.HayBale => OpenDrawings.Bales,
        Tiles.FruitCrate => OpenDrawings.Crates, Tiles.StoneWell => OpenDrawings.Wells, Tiles.Wheelbarrow => OpenDrawings.Barrows, Tiles.Headstone => OpenDrawings.Headstones, Tiles.GraveMound => OpenDrawings.Mounds, Tiles.GraveLamp => OpenDrawings.GraveLamps, Tiles.GraveCandles => OpenDrawings.GraveCandles,
        Tiles.StoneMourner => OpenDrawings.Mourners, Tiles.StoneCoffin => OpenDrawings.Coffins, Tiles.GauntTree => OpenDrawings.DeadTrees, Tiles.IronFence => OpenDrawings.IronFences, Tiles.Menhir => OpenDrawings.Menhirs, Tiles.FallenMenhir => OpenDrawings.FallenMenhirs, Tiles.MenhirGate => OpenDrawings.StoneGates,
        Tiles.OfferingTable => OpenDrawings.StoneTables, Tiles.Toadstools => OpenDrawings.Toadstools, Tiles.LeafHeap => OpenDrawings.LeafHeaps, Tiles.BrokenTable => OpenDrawings.BrokenTables, Tiles.ToppledChair => OpenDrawings.ToppledChairs, Tiles.OldCupboard => OpenDrawings.OldCupboards,
        Tiles.ColdHearth => OpenDrawings.ColdHearths, Tiles.FallenRoof => OpenDrawings.FallenRoofs, Tiles.BrokenCart => OpenDrawings.BrokenCarts, Tiles.LyingWheel => OpenDrawings.LyingWheels, Tiles.OldSign => OpenDrawings.OldSigns, Tiles.Cobweb => OpenDrawings.Cobwebs,
        Tiles.DragonBones or Tiles.DragonFingers => OpenDrawings.DragonBones,
        Tiles.Heather => OpenDrawings.Wildflowers[30..35], Tiles.GreatNest => OpenDrawings.GreatNests, Tiles.GreatFeather => OpenDrawings.GreatFeathers,
        Tiles.ReedSheaf => OpenDrawings.ReedSheaves, Tiles.EelTrap => OpenDrawings.EelTraps, Tiles.DryingNet => OpenDrawings.DryingNets,
        Tiles.MarbleFace => OpenDrawings.MarbleFaces, Tiles.MarbleHand => OpenDrawings.MarbleHands, Tiles.MarbleBust => OpenDrawings.MarbleBusts, Tiles.Scaffold => OpenDrawings.Scaffolds, Tiles.CarversTools => OpenDrawings.CarversTools, Tiles.MarbleChips => OpenDrawings.MarbleChips,
        Tiles.KelpTree => OpenDrawings.KelpTrees, Tiles.KelpTuft => OpenDrawings.KelpTufts, Tiles.SeaFan => OpenDrawings.SeaFans, Tiles.HornCoral => OpenDrawings.HornCorals, Tiles.PlateCoral => OpenDrawings.PlateCorals, Tiles.Anemone => OpenDrawings.Anemones, Tiles.PearlLamp => OpenDrawings.PearlLamps,
        Tiles.ReefJelly => OpenDrawings.Jellies, Tiles.ShellHouse => OpenDrawings.ShellHouses, Tiles.ReefTotem => OpenDrawings.ReefTotems, Tiles.SeaStar => OpenDrawings.SeaStars,
        >= Tiles.WildPoppies and <= Tiles.MeadowPinks => OpenDrawings.Wildflowers[((kind - Tiles.WildPoppies) * 5)..((kind - Tiles.WildPoppies) * 5 + 5)],
        _ => throw new ArgumentException($"Nothing of the small places is a {Tiles.Of(kind).Name}."),
    };

    static (int Radius, Rgba Colour) PlaceHalo(ushort kind) => kind == Tiles.PearlLamp ? (15, new Rgba(52, 96, 112)) : kind == Tiles.ReefJelly ? (12, new Rgba(36, 54, 96)) : kind == Tiles.ReefTotem ? (8, new Rgba(44, 76, 92)) : kind == Tiles.GraveLamp ? (15, new Rgba(150, 92, 36)) : kind == Tiles.GraveCandles ? (10, new Rgba(120, 72, 28)) : (0, Rgba.Black);

    // How far over its tile's near edge its foot is drawn.
    static int PlaceFoot(ushort kind) => kind == Tiles.ShellHouse ? 4 : kind == Tiles.GreatNest ? 16 : kind == Tiles.MarbleFace ? 12 : kind is Tiles.CarversTools or Tiles.MarbleChips ? 8 : kind == Tiles.SeaStar ? 8 : kind is Tiles.KelpTree ? 4 : kind is Tiles.GauntTree or Tiles.Menhir or Tiles.MenhirGate or Tiles.StoneMourner or Tiles.GraveLamp or Tiles.Scarecrow or Tiles.OldSign ? 5 : kind is Tiles.Headstone ? 3 : kind is Tiles.StoneWell ? 14 : kind is Tiles.GraveMound or Tiles.LyingWheel ? 8 : kind is Tiles.HayBale or Tiles.FruitCrate or Tiles.OfferingTable or Tiles.StoneCoffin ? 6 : 5;

    // The leaves of a tree late in the year: the amber tree's, tone for tone, in red; and as they are.
    static readonly Dictionary<string, string> Reddened = new() { ["#64262c"] = "#4a1e2c", ["#8f372b"] = "#6c2832", ["#b8502c"] = "#8e3434", ["#d67231"] = "#b04a3a", ["#e99842"] = "#cc6a48", ["#f7c36a"] = "#e2946a" };

    static Picture RedTree(int design)
    {
        DrawnTree amber = AmberDesignsTable[design % AmberDesignsTable.Length];
        return Drawn(amber with { Colours = [.. amber.Colours.Select(c => (c.Letter, Reddened.GetValueOrDefault(c.Hex, c.Hex)))] }, 40, 12);
    }

    static Picture PlacePicture(ushort kind, int design, int frame)
    {
        switch (kind)
        {
            case Tiles.RedTree: return RedTree(design);
            case Tiles.FlameTree: return Drawn(AmberDesignsTable[design % AmberDesignsTable.Length], 40, 12);
            case Tiles.IronFence:
            {
                Drawing rods = OpenDrawings.IronFences[design & 15];
                return new Picture(rods.Colour(), rods.OriginX, rods.OriginY + Look.TS / 2);
            }
            case Tiles.DragonBones or Tiles.DragonFingers:
            {
                // (Each piece has its own share of the shade of it all, so that where two meet none lies double.)
                Drawing[] bones = OpenDrawings.DragonBones, shades = OpenDrawings.DragonShades;
                Drawing bone = bones[design % bones.Length], shade = shades[design % shades.Length];
                PixelCanvas colour = bone.Colour(), cast = shade.Colour();
                int left = Math.Max(bone.OriginX, shade.OriginX), up = Math.Max(bone.OriginY, shade.OriginY);
                int wide = left + Math.Max(colour.Width - bone.OriginX, cast.Width - shade.OriginX), high = up + Math.Max(colour.Height - bone.OriginY, cast.Height - shade.OriginY);
                return new Picture(Placed(colour, wide, high, left - bone.OriginX, up - bone.OriginY), left, up) { Cast = Placed(cast, wide, high, left - shade.OriginX, up - shade.OriginY) };
            }
            default: return FarPicture(kind, design, frame);
        }
    }
}
