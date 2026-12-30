// What the temple adds to the drawing of the world (milestone 19, decisions 0120 and 0121): moss over the floor, laid on the ground before any shadow falls on it; and the light in the floor,
// laid after the world's light, so that the dark never dims it, and hidden where a wall stands before it. WorldRenderer.cs is the hub.

using Engine.Graphics;
using Game.Art;
using Game.Content;

namespace Game.Rendering;

public sealed partial class WorldRenderer
{
    readonly MossCover moss;

    /// <summary>The pictures of moss, for tests to read.</summary>
    public MossCover Moss => moss;

    /// <summary>What a frame shows of the temple beside its tiles. With none given its channels run, its signs are dark and every light burns.</summary>
    public TempleView? Temple { get; set; }

    // Moss over the floor, in pass 2: every tile seen moves on first, then each is painted if it must be, and drawn.
    void DrawMoss(in View view, double clock, int tx0, int ty0, int tx1, int ty1)
    {
        moss.Begin(clock);
        int s = view.S;
        foreach (BakedChunk chunk in seen)
            foreach ((int x, int y) in chunk.Mossy)
                if (x >= tx0 && x <= tx1 && y >= ty0 && y <= ty1) moss.Move(x, y);
        // From another chunk each frame: a frame paints only so many, and none is to wait for all the others.
        for (int k = 0; k < seen.Count; k++)
            foreach ((int x, int y) in seen[(k + frame) % seen.Count].Mossy)
            {
                if (x < tx0 || x > tx1 || y < ty0 || y > ty1) continue;
                if (moss.Of(x, y) is { Any: true } patch) renderer.DrawImage(patch.Picture, view.TileX(x), view.TileY(y), TS * s, TS * s);
            }
        moss.End();
    }

    // The light in the floor, after pass 4: a sign in one tone by how brightly it burns; in a channel a steady light, and brighter runs of it on their way.
    void DrawFloorLight(in View view, double clock, double south, double span, int tx0, int ty0, int tx1, int ty1)
    {
        int s = view.S;
        if (Temple is { Burning.Count: > 0 } burns)
        {
            foreach (TempleView.Laid laid in burns.Burning) DrawLaid(view, laid);
            renderer.Alpha = 1;
        }
        renderer.Depth = DepthMode.Read;
        foreach (BakedChunk chunk in seen)
        {
            foreach ((int x, int y, ushort ground, byte state) in chunk.Shining)
            {
                if (x < tx0 || x > tx1 || y < ty0 || y > ty1) continue;
                bool sign = ground == Tiles.TempleSign;
                double bright = Temple?.Floor(x, y, sign) ?? (sign ? 0 : 1);
                Rgba[] ramp = Palette.TempleLight;
                if (ground is Tiles.HouseChannelAcross or Tiles.HouseChannelDown) (bright, ramp) = Temple?.Keepers?.ChannelBurns(x, y) ?? (0, ramp);
                if (bright < 0.05) continue;
                PixelCanvas? light = moss.Of(x, y) is { } patch ? patch.Light : art.SlabLight(ground, state);
                if (light == null) continue;
                renderer.Z = (south - (y + 1) * TS) / span;
                int left = view.TileX(x), top = view.TileY(y);
                renderer.Tint = Palette.Between(ramp[1], ramp[sign ? 4 : 2], bright);
                renderer.DrawImage(light, left, top, TS * s, TS * s);
                renderer.Tint = Rgba.White;
                if (sign) continue;
                // It runs on from tile to tile, away from the altar: down a channel that goes down, and east or west in one that goes across, as its state says.
                bool down = ground is Tiles.TempleChannelDown or Tiles.HouseChannelDown, west = state != 0;
                for (int k = 0; k < TS; k++)
                {
                    if (down ? light.GetPacked(7, k) == 0 : light.GetPacked(k, 7) == 0) continue; // moss lies over it here
                    double along = down ? y * TS + k : west ? -(x * TS + k) : x * TS + k, wave = Math.Sin((along - clock * 22) * 0.42);
                    int tone = wave > 0.55 ? Math.Sin((along - clock * 22) * 0.42 + 0.9) > 0.8 ? 4 : 3 : 2;
                    if (tone == 2) continue;
                    Rgba run = Palette.Between(ramp[1], ramp[tone], bright);
                    if (down) renderer.FillRect(left + 6 * s, top + k * s, 4 * s, s, run);
                    else renderer.FillRect(left + k * s, top + 6 * s, s, 4 * s, run);
                }
            }
        }
        // The edges of the tiles that are about to rise burn, and what is between them glows, the more the nearer it is.
        if (Temple is { Warned.Count: > 0 } temple)
            foreach (TempleView.Warning warned in temple.Warned)
            {
                renderer.Z = (south - (warned.Y + 1) * TS) / span;
                double strength = Math.Clamp(0.35 + 0.65 * warned.Near * (0.7 + 0.3 * Math.Sin(clock * 26)), 0, 1);
                Rgba tone = Palette.Flame[3].WithAlpha((byte)(255 * strength));
                int x0 = view.TileX(warned.X), y0 = view.TileY(warned.Y), side = (TS - 1) * s;
                renderer.FillRect(x0 + s, y0 + s, side - 2 * s, side - 2 * s, Palette.Flame[2].WithAlpha((byte)(70 * strength)));
                renderer.FillRect(x0, y0, side, s, tone);
                renderer.FillRect(x0, y0 + side - s, side, s, tone);
                renderer.FillRect(x0, y0 + s, s, side - 2 * s, tone);
                renderer.FillRect(x0 + side - s, y0 + s, s, side - 2 * s, tone);
            }
        renderer.Depth = DepthMode.Off;
        renderer.Z = 0;
    }

    // What lies thin on the ground (a puddle, decision 0124); and the square of shade under a hand that hangs over the floor, in pass 2: it says which tile, and closes as the hand falls.
    void DrawShades(in View view)
    {
        if (Temple is not { } temple) return;
        DrawTrodden(view);
        foreach (TempleView.Laid laid in temple.OnGround) DrawLaid(view, laid);
        foreach (TempleView.Point point in temple.OnFloor)
        {
            if (!Shows(view, point)) continue;
            renderer.Alpha = point.Strength;
            renderer.FillRect(view.SpeckX(point.X), view.SpeckY(point.Y), point.Size * view.S, point.Size * view.S, point.Colour);
        }
        renderer.Alpha = 1;
        foreach (TempleView.Shade shade in temple.Shades)
            renderer.FillRect(view.SpeckX(shade.X), view.SpeckY(shade.Y), shade.Wide * view.S, shade.High * view.S, Palette.TempleStone[0].WithAlpha((byte)(215 * Math.Clamp(shade.Strength, 0, 1))));
    }

    static bool Shows(in View view, in TempleView.Point point) =>
        point.X > view.Left - point.Size - 1 && point.Y > view.Top - point.Size - 1 && point.X < view.Right + 1 && point.Y < view.Bottom + 1;

    void DrawLaid(in View view, in TempleView.Laid laid)
    {
        int x = (laid.Moves ? view.MoverX(laid.X) : view.SpeckX(laid.X)) - laid.Picture.Width / 2 * view.S, y = (laid.Moves ? view.MoverY(laid.Y) : view.SpeckY(laid.Y)) - laid.Picture.Height / 2 * view.S, wide = laid.Picture.Width * view.S, high = laid.Picture.Height * view.S;
        if (x >= view.Width || y >= view.Height || x + wide <= 0 || y + high <= 0) return;
        renderer.Alpha = laid.Strength;
        renderer.DrawImage(laid.Picture, x, y, wide, high);
    }

    // What is in the air, after the halos: each piece lit as the ground under it is, unless it shines; and a flash over all of it.
    void DrawDust(in View view)
    {
        if (Temple is not { } temple) return;
        DrawSoft(view, temple);
        if (temple.InAir.Count > 0)
        {
            renderer.Blend = BlendMode.Lighter;
            foreach (TempleView.Laid laid in temple.InAir) DrawLaid(view, laid);
            renderer.Alpha = 1;
            renderer.Blend = BlendMode.SourceOver;
        }
        if (temple.Dust.Count > 0)
        {
            foreach (Dust.Speck speck in temple.Dust.All)
            {
                if (speck.Age >= speck.Lasts) continue;
                if (speck.Leaf > 0)
                {
                    DrawLeaf(view, speck);
                    continue;
                }
                Rgba lit = !Lit || speck.Shines ? Rgba.White : light.FloorAt(speck.X / TS, speck.Y / TS), c = speck.Colour;
                renderer.FillRect(view.SpeckX(speck.X), view.SpeckY(speck.Y - speck.H), speck.Size * view.S, speck.Size * view.S, new Rgba((byte)(c.R * lit.R / 255), (byte)(c.G * lit.G / 255), (byte)(c.B * lit.B / 255)));
            }
        }
        foreach (TempleView.Point point in temple.Lights)
        {
            if (!Shows(view, point)) continue;
            Rgba c = point.Colour, l = point.Lit && Lit ? light.FloorAt(point.X / TS, point.Y / TS) : Rgba.White;
            if (point.Lit) c = new Rgba((byte)(c.R * l.R / 255), (byte)(c.G * l.G / 255), (byte)(c.B * l.B / 255));
            renderer.FillRect(view.SpeckX(point.X), view.SpeckY(point.Y), point.Size * view.S, point.Size * view.S, c.WithAlpha((byte)(255 * Math.Clamp(point.Strength, 0, 1))));
        }
        if (temple.Flash > 0.01) renderer.FillRect(0, 0, view.Width, view.Height, new Rgba(246, 255, 236).WithAlpha((byte)(230 * Math.Min(1, temple.Flash))));
    }

    // A leaf in the air, small or a little larger, in the four ways it is seen as it swings: 'a' its half in the light, 'b' the other. One that lies, lies flat.
    static readonly string[][][] LeafShapes =
    [
        [[".ab", "ab."], ["aab"], ["ab.", ".ab"], ["a", "b"]],
        [["..aa", ".aab", "abb.", "b..."], [".aaa.", "aabbb"], ["aa..", "aab.", ".bba", "...b"], [".a", "ab", "ab", "b."]],
    ];

    void DrawLeaf(in View view, in Dust.Speck leaf)
    {
        double turn = leaf.Age * 6.2 + leaf.Phase, left = 1 - leaf.Age / leaf.Lasts;
        string[] shape = LeafShapes[left < 0.12 ? 0 : leaf.Leaf - 1][leaf.H <= 0 ? 1 : left < 0.12 ? 3 : (int)(turn / 1.571) & 3];
        Rgba lit = Lit ? light.FloorAt(leaf.X / TS, leaf.Y / TS) : Rgba.White;
        double own = 255 * leaf.Own * left, r = Math.Max(lit.R, own) / 255, g = Math.Max(lit.G, own) / 255, b = Math.Max(lit.B, own) / 255;
        int x = view.SpeckX(Math.Round(leaf.X) - shape[0].Length / 2), y = view.SpeckY(Math.Round(leaf.Y - leaf.H) - shape.Length / 2);
        for (int row = 0; row < shape.Length; row++)
            for (int column = 0; column < shape[row].Length; column++)
            {
                if (shape[row][column] == '.') continue;
                Rgba c = shape[row][column] == 'a' ? leaf.Colour : leaf.Dark;
                renderer.FillRect(x + column * view.S, y + row * view.S, view.S, view.S, new Rgba((byte)(c.R * r), (byte)(c.G * g), (byte)(c.B * b)));
            }
    }

    // How strongly a still light burns now.
    double SourceOf(in StandingTile source) => Temple?.Source(source.X, source.Y, source.Kind) ?? 1;

    // Moss came to a tile, left it, or grew or drew back on it: nothing of the ground is painted again, and no light is worked out again.
    void MossChanged(int x, int y, bool cameOrWent)
    {
        if (!cameOrWent) return; // how far it has grown is read as it is drawn
        moss.Touch(x, y);
        for (int cy = Engine.Num.FloorDiv(y - 1, Worlds.Chunk.Size); cy <= Engine.Num.FloorDiv(y + 1, Worlds.Chunk.Size); cy++)
            for (int cx = Engine.Num.FloorDiv(x - 1, Worlds.Chunk.Size); cx <= Engine.Num.FloorDiv(x + 1, Worlds.Chunk.Size); cx++)
                if (baked.TryGetValue(Key(cx, cy), out BakedChunk? chunk)) chunk.ListsStale = true;
    }
}
