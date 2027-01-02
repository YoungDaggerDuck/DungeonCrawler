// What flies when somebody digs (decision 0248): a few chips of the thing itself off the side that is struck, and more of them, with a little dust, as it breaks. For rock they have the tones of its front; for what stands or lies about, those of its own picture.
// The client's alone, seen and gone in half a second (Dust.cs).

using Engine;
using Engine.Graphics;
using Game.Art;
using Game.Art.Terrain;
using Game.Content;
using Game.Sim;
using Game.Worlds;

namespace Game.Rendering;

public sealed partial class Scene
{
    // The tones of each kind of rock's chips, made the first time one flies; and those of what was struck last that is no rock.
    readonly Dictionary<ushort, Rgba[]> rockChips = [];
    readonly Rgba[] ownChips = new Rgba[6];
    readonly Mulberry32 chipChance = new(0xC419);

    void AttachDigs(GameSession session) => session.Digging.Met += (layer, x, y, kind, broke) =>
    {
        double cx = (x + 0.5) * World.TS, cy = (y + 0.5) * World.TS;
        if (OffScreen(cx, cy) || layer == TileLayer.Floor) return;
        Rgba[] tones = layer == TileLayer.Wall ? ChipsOf(kind) : ChipsOff(session.World, kind, x, y);
        if (tones.Length == 0) return;
        double dx = session.Player.Body.X - cx, dy = session.Player.Body.Y - cy, far = Math.Max(1, Math.Sqrt(dx * dx + dy * dy));
        (dx, dy) = (dx / far, dy / far);
        // Off the side that is turned to whoever strikes it; from the front of a block, half way up.
        double side = layer == TileLayer.Wall ? 8 : 3, px = cx + dx * side, py = cy + dy * side, h = layer == TileLayer.Wall ? 9 : 5;
        int many = broke ? 9 : 4;
        for (int i = 0; i < many; i++)
        {
            double fast = chipChance.Between(16.0, broke ? 54.0 : 44.0), aside = chipChance.Between(-1.0, 1.0);
            Temple.Dust.Add(new Dust.Speck
            {
                X = (broke ? cx : px) + chipChance.Between(-4.0, 4.0), Y = (broke ? cy : py) + chipChance.Between(-2.0, 3.0), H = h + chipChance.Between(-4.0, 4.0),
                VX = (broke ? 0.4 : 1) * dx * fast - dy * aside * 26, VY = (broke ? 0.4 : 1) * dy * fast * 0.8 + dx * aside * 20, VH = chipChance.Between(18.0, 58.0),
                Lasts = chipChance.Between(0.28, broke ? 0.62 : 0.46), Colour = tones[chipChance.Below(tones.Length)], Size = chipChance.Below(broke ? 2 : 3) == 0 ? 2 : 1, Weight = 300,
            });
        }
        if (broke) Temple.Dust.Settle(cx, cy + 3, 9, tones[..Math.Min(2, tones.Length)], 0.35);
    };

    Rgba[] ChipsOf(ushort wall)
    {
        if (rockChips.TryGetValue(wall, out Rgba[]? tones)) return tones;
        WallLook look = TerrainLooks.Wall(wall);
        return rockChips[wall] = [look.Light, look.Mid, look.Shade, look.Glint];
    }

    // Six pixels of what is struck, wherever they are.
    Rgba[] ChipsOff(World world, ushort kind, int x, int y)
    {
        PixelCanvas picture = art.Object(kind, ObjectArt.PictureAt(kind, x, y, 0)).Colour;
        int n = 0;
        for (int tries = 0; tries < 200 && n < ownChips.Length; tries++)
            if (picture.GetPixel(chipChance.Below(picture.Width), chipChance.Below(picture.Height)) is { A: > 200 } c) ownChips[n++] = c;
        return n == ownChips.Length ? ownChips : [];
    }
}
