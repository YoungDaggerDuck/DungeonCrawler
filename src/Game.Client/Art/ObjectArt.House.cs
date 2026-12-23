// What stands in the keepers' house and nowhere else (decision 0126): the three murals, the mirror by which way it is turned, the stones that stop the grate and the sluice, and the chest. Written out from the owner's choice of the
// mock-ups into HouseDrawings.g.cs. ObjectArt.cs is the hub; the rest of what stands there is the temple's (ObjectArt.Temple.cs).

using Engine.Graphics;
using Game.Content;

namespace Game.Art;

public static partial class ObjectArt
{
    /// <summary>True for a kind of the keepers' house, whose pictures are here.</summary>
    static bool OfHouse(ushort kind) => kind is >= Tiles.MuralGarden and <= Tiles.HouseCofferOpen;

    // The mirror is drawn for each eighth of its turning.
    static int HouseDesigns(ushort kind) => kind == Tiles.SunGlass ? 8 : 1;

    static Picture HousePicture(ushort kind, int design)
    {
        (Drawing drawing, Drawing? lit, int west) = kind switch
        {
            // Two of the murals have their middle between two tiles, and stand on the eastern one.
            Tiles.MuralGarden => (HouseDrawings.MuralLeaf, HouseDrawings.MuralLeafLit, Look.TS / 2),
            Tiles.MuralSun => (HouseDrawings.MuralSun, HouseDrawings.MuralSunLit, Look.TS / 2),
            Tiles.MuralCourt => (HouseDrawings.MuralRoot, HouseDrawings.MuralRootLit, 0),
            Tiles.SunGlass => (HouseDrawings.Glass[design * 2 % 16], null, 0),
            Tiles.GrateLid or Tiles.SluiceStone => (HouseDrawings.Lid, null, 0),
            Tiles.HouseCoffer => (TempleDrawings.Coffer, null, 0),
            Tiles.HouseCofferOpen => (TempleDrawings.CofferOpen, (Drawing?)null, 0),
            _ => (HouseDrawings.Lid, null, 0),
        };
        if (Tiles.Of(kind).Unseen) return new Picture(new PixelCanvas(1, 1), 0, 1);
        PixelCanvas colour = drawing.Colour();
        bool mural = lit != null;
        return new Picture(colour, drawing.OriginX + west, drawing.OriginY, mural ? lit!.Colour() : drawing.Shining()) { Cast = mural ? null : Cast(colour, 0, ShadePlum) };
    }
}
