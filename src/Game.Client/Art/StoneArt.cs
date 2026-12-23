// The waking stone, by its parts (decision 0122; the owner's choice, the first of tools/mockups/stone_versions.py, written out into TempleDrawings.g.cs): the block with its corner stones, its grass, its beam of signs and its face, the moss that lies along
// its foot where it goes into the floor, its two hands, and a block of the floor. Which of them shows, and where, is Scene.Temple.cs's to say.
//
// It never stands on a slope or a step: what goes down into the floor is drawn without its lowest rows, its foot kept on the floor's line. So the same picture sleeps, rises and slides under moss.

using Engine;
using Engine.Graphics;

namespace Game.Art;

public static class StoneArt
{
    /// <summary>How far it is down in the floor while it sleeps, and under the moss, in art pixels.</summary>
    public const int AsleepDown = 11, MossDown = 17;

    /// <summary>How high a block of the floor stands.</summary>
    public const int BlockHigh = 24;

    static Drawing Of(StoneFace face) => face switch
    {
        StoneFace.Asleep => TempleDrawings.StoneAsleep,
        StoneFace.Calm => TempleDrawings.StoneCalm,
        StoneFace.Shut => TempleDrawings.StoneShut,
        StoneFace.Cross => TempleDrawings.StoneCross,
        StoneFace.CrackedCross => TempleDrawings.StoneCrackedCross,
        StoneFace.CrackedShut => TempleDrawings.StoneCrackedShut,
        StoneFace.ChippedCross => TempleDrawings.StoneChippedCross,
        StoneFace.ChippedShut => TempleDrawings.StoneChippedShut,
        StoneFace.HalfCross => TempleDrawings.StoneHalfCross,
        StoneFace.HalfShut => TempleDrawings.StoneHalfShut,
        StoneFace.ShardCross => TempleDrawings.StoneShardCross,
        StoneFace.ShardShut => TempleDrawings.StoneShardShut,
        StoneFace.Free => TempleDrawings.StoneFree,
        _ => TempleDrawings.StoneFreeShut,
    };

    /// <summary>The stone with one of its faces, its lowest `down` rows under the floor and not seen; moss along its foot if it is down at all.</summary>
    public static Picture Stone(StoneFace face, int down)
    {
        Drawing drawing = Of(face);
        PixelCanvas colour = Sunk(drawing, down, false)!;
        PixelCanvas shade = colour.Clone();
        if (down > 0)
        {
            Drawing moss = TempleDrawings.StoneMoss;
            PixelCanvas over = moss.Colour();
            // The two pictures share their middle and the line of the floor.
            for (int y = 0; y < over.Height; y++)
                for (int x = 0; x < over.Width; x++)
                {
                    if (over.GetPacked(x, y) == 0) continue;
                    int ox = x - moss.OriginX + drawing.OriginX, oy = y - moss.OriginY + drawing.OriginY - down;
                    if (oy < colour.Height) colour.SetPixel(ox, oy, over.GetPixel(x, y));
                }
        }
        return new Picture(colour, drawing.OriginX, drawing.OriginY - down, Sunk(drawing, down, true)) { Cast = ObjectArt.Cast(shade, 0, ObjectArt.ShadePlum) };
    }

    static PixelCanvas? Sunk(Drawing drawing, int down, bool shining)
    {
        int rows = Math.Min(drawing.Height, drawing.OriginY - down + 1);
        return shining ? drawing.Shining(rows) : drawing.Colour(rows);
    }

    /// <summary>One of its hands, the west one or the east: its cuff whole (0), cracked (1) or gone (2), and whether the sign on it burns.</summary>
    public static Picture Hand(int hand, int cuff, bool burns)
    {
        Drawing drawing = TempleDrawings.Hands[hand * 6 + cuff * 2 + (burns ? 1 : 0)];
        PixelCanvas colour = drawing.Colour();
        return new Picture(colour, drawing.OriginX, drawing.OriginY, drawing.Shining()) { Cast = ObjectArt.Cast(colour, 0, ObjectArt.ShadePlum) };
    }

    /// <summary>A block of the floor so many art pixels up, with one of the four signs burning on it: lower, its foot is under the floor.</summary>
    public static Picture Block(int sign, int high)
    {
        Drawing drawing = TempleDrawings.Risers[sign & 3];
        int down = Math.Clamp(BlockHigh - high, 0, BlockHigh - 1);
        PixelCanvas colour = Sunk(drawing, down, false)!;
        return new Picture(colour, drawing.OriginX, drawing.OriginY - down, Sunk(drawing, down, true)) { Cast = ObjectArt.Cast(colour, 0, ObjectArt.ShadePlum) };
    }
}
