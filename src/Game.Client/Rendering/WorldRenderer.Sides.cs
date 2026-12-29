// What stands in a cave, in the light of a flame (decision 0190; WorldRenderer.cs is the hub). The floor's light says how much of it comes along the ground there and from where (LightField.WayAt), and so
//
//   on the ground     a thing throws its shade away from the light, as broad as it is and longer the lower the light comes in; and right under it there is always a little (pass 2, ThrownShade.cs)
//   on the thing      the side the light is on is lighter than it is painted and the other darker (after pass 5, LitSides.cs): it is drawn a little darker, and then the pixels that face the light are laid over it once more, as light, at its
//                     own depth, so that nothing that stands before it is touched
//
// Creatures and people throw shade, and keep their own colours: whoever walks is never shaded afresh a step at a time (the owner, 27 December 2026: "Think it was the pixels changing too much before!"). Where there is any daylight nothing
// of this is: there things have the shadow and the light they are painted with, and between the two a share of each.

using Engine.Graphics;
using Game.Art;
using Game.Content;
using Game.Worlds;

namespace Game.Rendering;

public sealed partial class WorldRenderer
{
    // How much lighter and darker the sides of a thing get when all light comes from one of them; how much darker it is with all light behind it; and from how little on that is worth a second picture.
    const float SideTurns = 0.34f, BehindTurns = 0.14f, SideLeast = 0.03f;

    // How strong a thrown shade is by how much of the light comes along the ground, whole from so much on; none under the least; and how strong that of whoever walks is beside it.
    const float ShadeFrom = 0.12f, ShadeWhole = 0.75f, LongFrom = 0.55f, WalkersShade = 0.75f;

    /// <summary>How many things were lit from a side, and how many shades were thrown, in the last frame.</summary>
    public int SidesLit { get; private set; }
    public int ShadesThrown { get; private set; }

    // How much of a cave a place is, given in tiles, from 0 to 1.
    float CaveOn(double x, double y) => Lit ? light.CaveOn(x, y) : 0;

    // Whether a thing that stands throws shade of its own and has sides: not what light comes from, nor what joins the next, hangs on a wall or is a part of something broader.
    static bool HasSides(ushort kind) => !Tiles.IsBroad[kind] && !Tiles.Of(kind).Joins && !Tiles.IsDoor(kind) && !ObjectArt.OnWall(kind) && Tiles.Of(kind).Piece < 0;

    // The shade at a place on the ground, in art pixels of the world, of something so broad and high.
    void ThrowShade(in View view, double x, double y, int half, int high, float share, bool contact)
    {
        if (half <= 0 || share <= 0) return;
        if (contact) LayShade(view, x, y, art.Thrown(half, 0, 0, 0), share);
        (float east, float south) = light.WayAt(x / TS, (y - 3) / TS);
        float along = MathF.Sqrt(east * east + south * south);
        if (along < ShadeFrom) return;
        LayShade(view, x, y, art.Thrown(half, high, ThrownShade.WayFrom(east, south), along >= LongFrom ? 2 : 1), share * Math.Min(1, along / ShadeWhole));
        ShadesThrown++;
    }

    void LayShade(in View view, double x, double y, (PixelCanvas Picture, int OriginX, int OriginY) shade, float strength)
    {
        int s = view.S;
        renderer.Alpha = strength;
        renderer.DrawImage(shade.Picture, view.MoverX(x) - shade.OriginX * s, view.MoverY(y - 2) - shade.OriginY * s, shade.Picture.Width * s, shade.Picture.Height * s);
        renderer.Alpha = 1;
    }

    // How high whoever walks is, for the shade they throw: by their picture's rows, less what is empty over a head.
    static int HighOf(in Mover mover) => Math.Clamp(Math.Min(mover.OriginY + 1, mover.Picture.Height) * 3 / 4 / ThrownShade.HighStep * ThrownShade.HighStep, ThrownShade.HighStep, ThrownShade.MostHigh);

    // How much of the light on a thing at a place comes from a side: over 0 from the east, under 0 from the west. `behind`: what is left of its light with so much of it behind it.
    float SideOn(double x, double y, float cave, out float behind)
    {
        behind = 1;
        if (cave <= 0) return 0;
        (float east, float south) = light.WayAt(x, y);
        behind = 1 - BehindTurns * cave * Math.Max(0, -south);
        float side = SideTurns * cave * east;
        return Math.Abs(side) < SideLeast ? 0 : side;
    }

    static Rgba Share(Rgba c, float k) => new((byte)(c.R * k + 0.5f), (byte)(c.G * k + 0.5f), (byte)(c.B * k + 0.5f));

    // The lit sides of what stands, laid over it as light at its own depth.
    void DrawSides(double south, double span, int s)
    {
        SidesLit = 0;
        renderer.Depth = DepthMode.Read;
        foreach (Standing item in standing)
        {
            if (item.Side == 0 || item.Clear > 0) continue;
            renderer.Z = (south - item.BaseY) / span;
            DrawSide(item, s);
        }
    }

    // The light from a side on one thing, over its picture.
    void DrawSide(in Standing item, int s)
    {
        renderer.Blend = BlendMode.Lighter;
        renderer.Tint = Share(item.Light, 2 * Math.Abs(item.Side));
        DrawStanding(art.LitSide(item.Picture, item.Side > 0), item, s);
        (renderer.Tint, renderer.Blend) = (Rgba.White, BlendMode.SourceOver);
        SidesLit++;
    }
}
