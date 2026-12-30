// What the Blushgrove adds to the drawing of the world (decision 0137): the petals on its grass, laid on the ground before any shadow falls on it; and what is soft in the air, steam and smoke and mist, laid over what stands. WorldRenderer.cs is the hub; PetalCover.cs keeps the petals.

using Engine.Graphics;
using Game.Worlds;

namespace Game.Rendering;

public sealed partial class WorldRenderer
{
    // Where no scene has petals of its own (a picture, a test) they lie as the plan laid them; and the leaves of Amberhollow, likewise.
    PetalCover? petals, leaves;

    void DrawPetals(in View view, int tx0, int ty0, int tx1, int ty1)
    {
        PetalCover? cover = null;
        foreach (BakedChunk chunk in seen)
        {
            if (chunk.Petalled.Count == 0) continue;
            (int fx, int fy) = chunk.Petalled[0];
            Strewn of = Strewn.Leaves.LiesOn(world.GetTile(Content.TileLayer.Ground, fx, fy)) ? Strewn.Leaves : Strewn.Petals;
            if (cover?.Strewn != of)
            {
                cover = of == Strewn.Leaves ? Temple?.Leaves ?? (leaves ??= new PetalCover(world, of)) : Temple?.Petals ?? (petals ??= new PetalCover(world, of));
                cover.Begin();
            }
            foreach ((int x, int y) in chunk.Petalled)
                if (x >= tx0 && x <= tx1 && y >= ty0 && y <= ty1 && cover.Of(x, y) is { } patch) renderer.DrawImage(patch.Picture, view.TileX(x), view.TileY(y), TS * view.S, TS * view.S);
        }
    }

    void DrawSoft(in View view, TempleView temple)
    {
        if (temple.Soft.Count == 0) return;
        foreach (TempleView.Laid laid in temple.Soft)
        {
            Rgba lit = Lit ? light.ShownAt(laid.X / TS, laid.Y / TS) : Rgba.White;
            // Never as dark as the ground is: it takes some of whatever light there is about.
            double own = laid.Shines;
            renderer.Tint = new Rgba(Of(70 + lit.R * 185 / 255, own), Of(70 + lit.G * 185 / 255, own), Of(76 + lit.B * 179 / 255, own));
            DrawLaid(view, laid);
        }
        renderer.Tint = Rgba.White;
        renderer.Alpha = 1;
        static byte Of(int lit, double own) => (byte)(lit + (255 - lit) * own);
    }
}
