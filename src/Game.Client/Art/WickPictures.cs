// The light thieves' pictures (decision 0217; tools/mockups/wick.py draws them, PropDrawings.g.cs has them): one body, from four sides, with free hands, a torch in one, or both up under what lies on its head; of each as it stands, as it lands and as it is up, for it hops; and with its eyes shut. The flame on its head is a picture
// of its own, since it burns whatever the rest of it does.

using Engine.Graphics;
using Game.Content;

namespace Game.Art;

public sealed class WickPictures
{
    readonly Picture[] bodies, flames;

    public WickPictures()
    {
        static Picture Of(Drawing d) => new(d.Colour(), d.OriginX, d.OriginY);
        bodies = [.. PropDrawings.Wicks.Select(static d => Shining(Of(d)))];
        flames = [.. PropDrawings.WickFlames.Select(Of)];
    }

    // Wax lets light through: the nearer its flame, the less of what the dark or another light does to it is seen.
    static Picture Shining(Picture body)
    {
        var glow = new PixelCanvas(body.Colour.Width, body.Colour.Height);
        for (int y = 0; y < glow.Height; y++)
        {
            double up = body.OriginY - y, much = Math.Clamp((up - 5) / 10.0, 0, 1);
            for (int x = 0; x < glow.Width; x++)
                if (body.Colour.GetPixel(x, y) is { A: > 0 } c && much > 0) glow.SetPixel(x, y, c.WithAlpha((byte)(235 * much)));
        }
        return new Picture(body.Colour, body.OriginX, body.OriginY, glow);
    }

    /// <summary>What is in its hands: nothing, a torch, or something on its head; and how it is in its hop: as it stands, low as it lands, long as it is up.</summary>
    public const int Free = 0, Torch = 1, Laden = 2, Rest = 0, Low = 1, Long = 2;

    // How high over its feet the flame on its head begins, by how it is in its hop; and where a torch it carries burns, by its side and by that.
    static readonly int[] tops = [17, 15, 18];
    static readonly (int X, int Up)[] tips = [(6, 19), (7, 18), (6, 20), (7, 16), (7, 14), (7, 17), (-7, 16), (-7, 14), (-7, 17), (-6, 21), (-7, 20), (-6, 22)];

    public static int TopOf(int shape) => tops[shape];

    public static (int X, int Up) TipOf(SpotWay way, int shape) => tips[Side(way) * 3 + shape];

    static int Side(SpotWay way) => way switch { SpotWay.South => 0, SpotWay.East => 1, SpotWay.West => 2, _ => 3 };

    public Picture Of(SpotWay way, int holds, int shape) => bodies[holds * 12 + shape * 4 + Side(way)];

    public Picture Shut(SpotWay way) => bodies[36 + Side(way)];

    public Picture Flame(int frame) => flames[(frame % flames.Length + flames.Length) % flames.Length];
}
