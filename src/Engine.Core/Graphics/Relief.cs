// What a painter knows of a pixel besides its colour: which way it faces, and how much of the light gets to it (decision 0190). A picture's relief is kept beside it, a cell to a pixel (ReliefCanvas.cs), and the light asks it how bright each pixel is when light comes from here or from there.
// So a stone is light on the side the torch is on, whichever side that is, and its picture is painted once.
//
// There are two sorts of pixel:
//
//   hewn    its colour is that of the stuff alone, with no light in it (and Gain times as light as it is to look at its brightest, so that light can only take away). All its shading comes from here, in flat steps, as a hand would put them. A step below what is plain is a
//           little cooler, one above it warmer. The grooves between stones are not hewn: they are drawn, dark
//   drawn   its colour has its light in it already, as somebody drew it. It is left as it is, and only a little lighter or darker by where the light comes from, or not at all
//
// The way light comes is said by two numbers, east and south, together no longer than 1: a torch some way off to the east is (1, 0), one overhead (0, 0), and so is light from everywhere.
//
// A cell, from its lowest bit: how far it faces east, south and up, seven bits each, signed; how much light gets to it, five; how deep it lies in the wall's own shade, three; whether what light does to it goes in broad steps (metal); whether it is hewn; and whether it is of a front, which is lit from
// the floor at its foot. These are numbers only: what turns them into light by the thousand is Game.Client/Rendering/ReliefLight.cs, and a test holds the two to each other.

namespace Engine.Graphics;

public static class Relief
{
    /// <summary>How much lighter than it ever looks the colour of a hewn pixel is painted.</summary>
    public const float Gain = 1.5f;

    /// <summary>The light that is there whatever the lamps do, and what they give; how much of that comes from above (the sine of how high they stand) and how much along the ground (its cosine).</summary>
    public const float Still = 0.26f, Given = 1.12f, Above = 0.42f, Along = 0.9075f;

    /// <summary>The curve that sets light and dark sides apart, x to the power of 1.15, as a sum: of x, of its square and of its cube.</summary>
    public const float Curve1 = 0.7589f, Curve2 = 0.3147f, Curve3 = -0.0743f;

    /// <summary>How much of the way up to Middle whatever is darker than that is lifted, so that nothing on a rock is as dark as a hole (the owner, 28 December 2026: "reduce contrast a bit"); and how light a front is in all beside the floor.</summary>
    public const float Lift = 0.38f, Middle = 0.9f, Front = 0.94f;

    /// <summary>How fine the steps are; and those of metal.</summary>
    public const float Step = 0.105f, BroadStep = 0.2f;

    /// <summary>What a pixel takes in its own shade, and in full light, from red to blue: beside a plain grey of 1.</summary>
    public const float CoolR = 0.90f, CoolG = 0.95f, CoolB = 1.16f, WarmR = 1.06f, WarmG = 1.00f, WarmB = 0.90f;

    /// <summary>
    /// The floor before a front is lit, and gives some of that back: so a part of a front's light comes from before it, whatever side the lamp is on (the rest comes from there). Without it a front with the lamp beside it is a dark box.
    /// </summary>
    public const float FromFloor = 0.40f;

    /// <summary>The bits that say a cell is of a front, that it is hewn, and that light changes it in broad steps.</summary>
    public const uint FrontBit = 1u << 31, HewnBit = 1u << 30, StepsBit = 1u << 29;

    /// <summary>What `much` of a hewn pixel is counted in, 0 to 31 of these; of a drawn one it is a share of 31. And how light the deepest shade is, with what each of its eight steps adds.</summary>
    public const float MuchUnit = 0.045f, Deepest = 0.58f, ShadeUnit = 0.06f;

    /// <summary>A drawn pixel that is as it was painted whatever light comes from where; and one of a front.</summary>
    public const uint Flat = 31u << 21 | 7u << 26, FlatFront = Flat | FrontBit;

    /// <summary>
    /// A pixel of stuff alone. It faces so far east, south and up (each from -1 to 1, together about 1); so much of the light gets to it, where 1 is all of it and a little more is what stands out; and it lies in the wall's own shade, 1 for not at all.
    /// </summary>
    public static uint Hewn(double east, double south, double up, double much = 1, double shade = 1, bool front = true) =>
        Ways(east, south, up) | (uint)Math.Clamp((int)Math.Round(much / MuchUnit), 0, 31) << 21 | Shade(shade) | HewnBit | (front ? FrontBit : 0);

    /// <summary>A pixel with its light painted in: so much lighter when all light comes from the east, and from the south.</summary>
    public static uint Drawn(double east, double south, double much = 1, double shade = 1, bool front = true, bool steps = false) =>
        Ways(east, south, 0) | (uint)Math.Clamp((int)Math.Round(much * 31), 0, 31) << 21 | Shade(shade) | (front ? FrontBit : 0) | (steps ? StepsBit : 0);

    static uint Shade(double shade) => (uint)Math.Clamp((int)Math.Round((shade - Deepest) / ShadeUnit), 0, 7) << 26;

    static uint Ways(double east, double south, double up)
    {
        static uint Way(double v) => (uint)(int)Math.Round(Math.Clamp(v, -1, 1) * 63) & 127;
        return Way(east) | Way(south) << 7 | Way(up) << 14;
    }

    public static float East(uint cell) => ((int)(cell << 25) >> 25) / 63f;
    public static float South(uint cell) => ((int)(cell << 18) >> 25) / 63f;
    public static float Up(uint cell) => ((int)(cell << 11) >> 25) / 63f;
    static float Much(uint cell) => cell >> 21 & 31;
    static float Shaded(uint cell) => Deepest + ShadeUnit * (cell >> 26 & 7);

    /// <summary>How light a pixel is when light comes from so far east and south: 1 is plain. Of a hewn one in steps.</summary>
    public static float Light(uint cell, float fromEast, float fromSouth)
    {
        float east = East(cell), south = South(cell), up = Up(cell);
        if ((cell & FrontBit) != 0) (fromEast, fromSouth) = (fromEast * (1 - FromFloor), fromSouth * (1 - FromFloor) + FromFloor);
        if ((cell & HewnBit) == 0)
        {
            float by = 1 + east * fromEast + south * fromSouth;
            if ((cell & StepsBit) != 0) by = MathF.Floor(by / BroadStep + 0.5f) * BroadStep;
            return Math.Max(0, Much(cell) / 31f * Shaded(cell) * by);
        }
        float from = MathF.Sqrt(fromEast * fromEast + fromSouth * fromSouth);
        float own = Math.Max(0, -0.42f * east + 0.52f * south + 0.74f * up), round = Math.Max(0, 0.55f * south) + Math.Max(0, 0.45f * up);
        float lit = Math.Max(0, (east * fromEast + south * fromSouth) * Along + up * Above * from);
        float x = Much(cell) * MuchUnit * (Still * (0.35f + 0.95f * own) + Given * (lit + (1 - from) * round));
        x *= Curve1 + x * (Curve2 + x * Curve3);
        x += Lift * Math.Max(0, Middle - x);
        return MathF.Floor(x * Front * Shaded(cell) / Step + 0.5f) * Step;
    }

    /// <summary>What the light on a pixel does to its colour, from red to blue, when light of so much red, green and blue comes from so far east and south.</summary>
    public static (float R, float G, float B) On(uint cell, float r, float g, float b, float fromEast, float fromSouth)
    {
        float k = Light(cell, fromEast, fromSouth);
        if ((cell & HewnBit) == 0) return (r * k, g * k, b * k);
        float cool = Math.Clamp(1 - k, 0, 1), warm = Math.Clamp((k - 1) * 1.5f, 0, 1.5f);
        k /= Gain;
        return (r * k * (1 + (CoolR - 1) * cool + (WarmR - 1) * warm), g * k * (1 + (CoolG - 1) * cool + (WarmG - 1) * warm), b * k * (1 + (CoolB - 1) * cool + (WarmB - 1) * warm));
    }

    /// <summary>Where plain light comes from, east and south: from before what is looked at, a little from the left.</summary>
    public const float PlainEast = -0.22f, PlainSouth = 0.52f;

    /// <summary>A pixel's colour as it is in plain light: what a picture shows that no light falls on, a map or a sheet. A drawn one's is its own.</summary>
    public static uint Plain(uint cell, uint packed)
    {
        if ((cell & HewnBit) == 0 && (cell & 0x1FFFFFFF) >> 21 == 0xFF || packed == 0) return packed; // (nothing takes from it)
        (float r, float g, float b) = (cell & HewnBit) != 0 ? On(cell, 1, 1, 1, PlainEast, PlainSouth) : On(cell & ~0x1FFFFFu, 1, 1, 1, 0, 0);
        // (By a share of 255, as the renderer lays it: so both show the same.)
        static uint Of(uint v, float k) => Rgba.Mul255(v, (uint)Math.Clamp((int)(k * 255 + 0.5f), 0, 255));
        return Of(packed & 255, r) | Of(packed >> 8 & 255, g) << 8 | Of(packed >> 16 & 255, b) << 16 | packed & 0xFF000000;
    }
}
