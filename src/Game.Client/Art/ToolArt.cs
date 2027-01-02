// The tools, as the owner drew them (decision 0113): a square of sixteen each, its head to the upper left and its grip to the
// lower right, in a slot and in the hand alike. The rows are the owner's own shapes, written out by a script
// (ToolArt.g.cs); a material is another eight colours in the same places. A bow in use is seen from its side (ToolArt.Bows.cs).
//
// In a hand a tool is turned round it through a swing (Turned), sixteen ways, as the side-view sandboxes turn theirs (the
// owner: "like terraria!"). It is turned from a copy four times the size, its corners rounded first, so that its edges stay
// clean lines. The hand that holds it is laid over it by the scene (ArtLibrary.Fist).

using Engine.Graphics;
using Game.Content;

namespace Game.Art;

public static partial class ToolArt
{
    /// <summary>The pixel of a tool's picture that is in the hand, near its butt.</summary>
    const int HandX = 11, HandY = 11;

    /// <summary>How many ways a tool may point: 0 is east, then as the clock turns.</summary>
    public const int Ways = 16;

    /// <summary>The side of a turned picture, and the pixel of it that is the hand's.</summary>
    public const int Side = 37, Middle = 18;

    // The way each picture points as it is drawn: a tool up and to the left, a bow in use to the right.
    internal const int ToolPoints = 10;
    const int BowPoints = 0;

    /// <summary>The way of a picture that points up the screen.</summary>
    internal const int UpPoints = 12;

    // A pirate's gun lies flatter than that, three pixels up for five across; and what of it is in the hand: its grip.
    const double GunPoints = 9.33;
    const int GunX = 13, GunY = 12;

    // And of a pan, the end of its handle.
    const int PanGrip = 13;

    // And how far from its butt a spear is held, and a dagger.
    const double SpearHand = 12.1, DaggerHand = 2.6;

    /// <summary>The tool an item is, or null for what is none.</summary>
    public static PixelCanvas? Paint(ushort item) => item switch
    {
        // Those there is only one of (decision 0238; SwordArt.cs).
        _ when SwordArt.Held(item) is { } only => only,
        _ when ShooterArt.InTheBag(item) is { } shoots => shoots,
        // Swords, daggers and spears (decision 0237; ToolArt.Swords.g.cs).
        _ when Sword(item) is >= 0 and var stuff => Sprites.Sprite(SwordRows[stuff], Tones(stuff)),
        _ when Items.ArmOf(item) is (ArmKind.Dagger, var metal) => Sprites.Sprite(DaggerRows[(int)metal], Tones(OfMetals + (int)metal)),
        _ when Items.ArmOf(item) is (ArmKind.Spear, var metal) => Sprites.Sprite(SpearRows[(int)metal], Tones(OfMetals + (int)metal)),
        Items.WoodPick => Sprites.Sprite(WoodPickRows, WoodTones()),
        Items.StonePick => Sprites.Sprite(StonePickRows, StoneTones()),
        Items.WoodBow => Sprites.Sprite(WoodBowRows, WoodTones()),
        // Those of the metals (decision 0180; ToolArt.Picks.g.cs).
        _ when item == Items.CopperPick => Sprites.Sprite(CopperPickRows, CopperTones()),
        _ when item == Items.BronzePick => Sprites.Sprite(BronzePickRows, BronzeTones()),
        _ when item == Items.IronPick => Sprites.Sprite(IronPickRows, IronTones()),
        _ when item == Items.SteelPick => Sprites.Sprite(IronPickRows, SteelArmTones()),
        _ when item == Items.Harpoon => ItemArt.Harpoon(),
        _ when item == Items.PiratesGun => ItemArt.PiratesGun(),
        // Their hammers, axes and bows (decision 0196; ToolArt.Arms.g.cs).
        _ when Items.ArmOf(item) is var (kind, metal) => Sprites.Sprite(ArmRows[(metal == Metal.Copper ? 0 : 3) + (int)kind - (int)ArmKind.Hammer], TonesOf(item)),
        _ => WandArt.Paint(item),
    };

    // Which row of SwordRows a sword is, or -1 for what is none. Wood and stone come first, then the metals.
    const int OfMetals = 2;
    static int Sword(ushort item) => item == Items.WoodSword ? 0 : item == Items.StoneSword ? 1 : Items.ArmOf(item) is (ArmKind.Sword, var metal) ? OfMetals + (int)metal : -1;

    static Pal Tones(int stuff)
    {
        var tones = new Pal();
        foreach (string tone in SwordTones[stuff]) tones.Add(tone[0], tone[1..]);
        return tones;
    }

    // The other way about along its own handle: an axe strikes with its edge, not with its back.
    static PixelCanvas Turnabout(PixelCanvas of)
    {
        var picture = new PixelCanvas(of.Height, of.Width);
        for (int y = 0; y < of.Height; y++)
            for (int x = 0; x < of.Width; x++) picture.SetPixel(y, x, of.GetPixel(x, y));
        return picture;
    }

    // As an item a pan hangs from its handle; in a hand it is held by it.
    static PixelCanvas Upended(PixelCanvas of)
    {
        var picture = new PixelCanvas(of.Width, of.Height);
        for (int y = 0; y < of.Height; y++)
            for (int x = 0; x < of.Width; x++) picture.SetPixel(x, of.Height - 1 - y, of.GetPixel(x, y));
        return picture;
    }

    // What of the far lands' chests is held as it is used (decision 0283): a club and a cannon as they are drawn, one needle of two, and the handle of a lash, which is itself drawn as it goes (Scene.FarFinds.cs).
    static PixelCanvas? OfTheFarChests(ushort item) => item == Items.BogClub ? ItemArt.BogClub() : item == Items.HandCannon ? ItemArt.HandCannon() : item == Items.GrannysNeedles ? ItemArt.Needle() : item == Items.LightLash ? ItemArt.LashHandle() : null;

    // What of the rare things creatures leave is held as it is used (decision 0284): the club without the bits that fly off it, a boarding axe with its edge before it, a pick with its powder tied close, a spade with no root on it, and the others as they are drawn.
    static PixelCanvas? OfTheRares(ushort item) => item == Items.RattleClub ? ItemArt.ClubOfBones() : item == Items.BrutesMaul ? ItemArt.BrutesMaul() : item == Items.GoblinOar ? ItemArt.GoblinOar() : item == Items.CaptainsFoil ? ItemArt.CaptainsFoil()
        : item == Items.FangDagger ? ItemArt.FangDagger() : item == Items.BoardingAxe ? Turnabout(ItemArt.BoardingAxe()) : item == Items.PowderPick ? ItemArt.PowderPickOut() : item == Items.GravediggersSpade ? ItemArt.GravediggersSpadeOut()
        : item == Items.BoneCrossbow ? ItemArt.BoneCrossbowOut() : null;

    // What of the arms for every way of fighting is held as it is used (decision 0285): a twig and a wand without the lights and bubbles about them, a gong by its cord, crossbows from above, a bottle with its neck out, two stones knocked together. What is thrown is out of the hand.
    static PixelCanvas? OfTheArsenal(ushort item) => item == Items.FireflyTwig ? ItemArt.FireflyTwigOut() : item == Items.WalkingStick ? ItemArt.WalkingStick() : item == Items.BubbleWand ? ItemArt.BubbleWandOut() : item == Items.SlingStaff ? ItemArt.SlingStaff()
        : item == Items.Gong ? ItemArt.GongOut() : item == Items.IronCrossbow ? ItemArt.IronCrossbowOut() : item == Items.SteelRepeater ? ItemArt.SteelRepeaterOut() : item == Items.Blunderbuss ? ItemArt.Blunderbuss() : item == Items.LongGun ? ItemArt.LongGun()
        : item == Items.DustDevil ? ItemArt.DustDevilOut() : item == Items.SparkStones ? ItemArt.SparkStonesOut() : item == Items.OpalStaff ? ItemArt.OpalStaff() : null;

    /// <summary>Whether an item is a bow: it is seen from its side when it is used, not as it is drawn in a slot.</summary>
    public static bool IsBow(ushort item) => item == Items.WoodBow || item == Items.CrookedBow || item == Items.ShortBow || item == Items.BoneBow || Items.ArmOf(item) is (ArmKind.Bow, _) || ShooterArt.IsBow(item);

    /// <summary>The tool an item is, held in a hand and pointing a way; null for what is no tool.</summary>
    public static PixelCanvas? Turned(ushort item, int way)
    {
        if (ShooterArt.IsBow(item)) return ShooterArt.Bow(item, way, BowString.Rests).Colour;
        if (item == Items.Blackbeak) return ShooterArt.Crossbow(way, true);
        if (IsBow(item)) return Bow(item, way, BowString.Rests);
        if (SwordArt.Of(item) >= 0) return SwordArt.Turned(item, way * 360.0 / Ways).Colour;
        ArmKind? kind = Items.ArmOf(item)?.Kind;
        PixelCanvas? seen = item == Items.FryingPan ? Upended(ItemArt.FryingPan()) : item == Items.StumpersBranch ? ItemArt.StumpersBranch() : OfTheFarChests(item) ?? OfTheRares(item) ?? OfTheArsenal(item) ?? (item == Items.OreHammer ? ItemArt.OreHammerOut() : null) ?? kind switch
        {
            ArmKind.Dagger => Sprites.Sprite(DaggerOutRows, Tones(OfMetals + (int)Items.ArmOf(item)!.Value.Metal)), ArmKind.Spear => Sprites.Sprite(SpearOutRows, Tones(OfMetals + (int)Items.ArmOf(item)!.Value.Metal)), ArmKind.Axe => Turnabout(Paint(item)!), _ => Paint(item),
        };
        if (seen is not { } plain) return null;
        // (Never quite on the line between two pixels: turned a quarter, half of them would fall to one side and half to the other.)
        (double handX, double handY, double points) = kind == ArmKind.Dagger ? (DaggerHand, 3.1, BowPoints) : kind == ArmKind.Spear ? (SpearHand, 3.1, BowPoints) : (HandX + 0.5, HandY + 0.5, ToolPoints);
        if (item == Items.FryingPan) (handX, handY) = (PanGrip + 0.5, PanGrip + 0.5);
        if (item == Items.GrannysNeedles || item == Items.LightLash) (handX, handY, points) = (2.6, item == Items.LightLash ? 1.6 : 1.9, BowPoints);
        if (item == Items.BoneCrossbow || item == Items.IronCrossbow || item == Items.SteelRepeater) (handX, handY, points) = (7.6, 6.6, BowPoints);
        if (item == Items.OreHammer) (handX, handY, points) = (2.6, 3.9, BowPoints);
        if (item == Items.Gong || item == Items.DustDevil || item == Items.SparkStones) (handX, handY, points) = (1.6, item == Items.Gong ? 5.6 : item == Items.DustDevil ? 3.6 : 2.6, BowPoints);
        if (item == Items.PiratesGun || item == Items.HandCannon || item == Items.Blunderbuss || item == Items.LongGun)
        {
            // Its grip is always below it (decision 0168): pointed to the right it is the other way about, not upside down.
            (handX, handY, points) = (GunX + 0.5, GunY + 0.5, GunPoints);
            if (way is <= Ways / 4 or >= 3 * Ways / 4) (plain, handX, points) = (Sprites.Mirrored(plain), plain.Width - handX, Ways / 2 - points);
        }
        return Round(plain, handX, handY, points, way);
    }

    // A picture turned round the pixel of it that is in the hand, from the way it points as it is drawn to another: from a copy four times the size, its corners rounded first.
    internal static PixelCanvas Round(PixelCanvas plain, double handX, double handY, double points, double way, int side = Side)
    {
        PixelCanvas fine = Doubled(Doubled(plain));
        double turn = (way - points) * 2 * Math.PI / Ways, cos = Math.Cos(turn), sin = Math.Sin(turn);
        var picture = new PixelCanvas(side, side);
        for (int y = 0; y < side; y++)
            for (int x = 0; x < side; x++)
            {
                // Where this pixel was before the turn.
                double u = x - side / 2, v = y - side / 2;
                int fx = (int)Math.Floor((handX + u * cos + v * sin) * 4), fy = (int)Math.Floor((handY - u * sin + v * cos) * 4);
                if (fx < 0 || fy < 0 || fx >= fine.Width || fy >= fine.Height || fine.GetPacked(fx, fy) == 0) continue;
                picture.SetPixel(x, y, fine.GetPixel(fx, fy));
            }
        return picture;
    }

    /// <summary>
    /// A pick swung over the head, toward us or away from us, at one of five places from lifted to struck: its narrow side is seen (decision 0193, tools/mockups/chop.py); a hammer and an axe the same way (decision 0196). The pixel in the hand is its Middle, as a turned tool's is.
    /// </summary>
    public static PixelCanvas? Chopped(ushort item, bool toward, int place)
    {
        string[][]? rows = IsPick(item) ? toward ? ChopsToward : ChopsAway : Items.ArmOf(item) switch { (ArmKind.Hammer, _) => toward ? HammerToward : HammerAway, (ArmKind.Axe, _) => toward ? AxeToward : AxeAway, _ => null };
        // (A sword goes round the hand, a dagger and a spear go out from it and a bow is held: none of them comes down over the head.)
        if (rows == null) return Items.ArmOf(item) != null || Sword(item) >= 0 || IsBow(item) ? null : Foreshortened(item, toward, place);
        return Sprites.Sprite(rows[place], TonesOf(item));
    }

    // How far over it is at each of those places, from straight up, toward us and away from us: the same as a pick's (STROKE in tools/mockups/chop.py).
    static readonly double[] OverToward = [-18, 20, 56, 90, 115], OverAway = [-108, -62, -16, 26, 60];

    // Anything else that is swung over the head (a club, an oar, a pan: decision 0284): its own picture, pointing up the screen, as much of its length as is seen of it there; over on our side it points down. (There was nothing in the hand at all until 2 January 2027.)
    static PixelCanvas? Foreshortened(ushort item, bool toward, int place)
    {
        if (Turned(item, UpPoints) is not { } up) return null;
        double over = (toward ? OverToward : OverAway)[place] * Math.PI / 180, seen = Math.Cos(over) - 0.64 * Math.Sin(over) * (toward ? 1 : -1);
        // (Pointed straight at us there is its end to be seen, and not nothing.)
        if (Math.Abs(seen) < 0.3) seen = seen < 0 || toward && over > 0.8 ? -0.3 : 0.3;
        var picture = new PixelCanvas(up.Width, up.Height);
        for (int y = 0; y < picture.Height; y++)
        {
            int from = (int)Math.Round(Middle + (y - Middle) / seen);
            if (from < 0 || from >= up.Height) continue;
            for (int x = 0; x < picture.Width; x++)
                if (up.GetPacked(x, from) != 0) picture.SetPixel(x, y, up.GetPixel(x, from));
        }
        return picture;
    }

    static bool IsPick(ushort item) => item == Items.PowderPick || item == Items.WoodPick || item == Items.StonePick || item == Items.CopperPick || item == Items.BronzePick || item == Items.IronPick || item == Items.SteelPick;

    // The colours of what a tool is made of.
    static Pal TonesOf(ushort item) => item switch
    {
        Items.StonePick => StoneTones(),
        _ when item == Items.CopperPick || Items.ArmOf(item) is (_, Metal.Copper) => CopperTones(),
        _ when item == Items.BronzePick => BronzeTones(),
        _ when Items.ArmOf(item) is (_, Metal.Bronze) => BronzeArmTones(),
        _ when Items.ArmOf(item) is (_, Metal.Iron) => IronArmTones(),
        _ when item == Items.SteelPick || Items.ArmOf(item) is (_, Metal.Steel) => SteelArmTones(),
        _ when item == Items.IronPick || item == Items.PowderPick => IronTones(),
        _ when item == Items.CrookedBow => CrookedTones(),
        _ when item == Items.ShortBow => ShortTones(),
        _ when item == Items.BoneBow => BoneTones(),
        _ => WoodTones(),
    };

    // A picture twice the size with its diagonal steps smoothed: a pixel's quarter takes the colour of the two beside it
    // where those agree and the two across from them do not.
    static PixelCanvas Doubled(PixelCanvas of)
    {
        uint At(int x, int y) => x < 0 || y < 0 || x >= of.Width || y >= of.Height ? 0 : of.GetPacked(x, y);
        var twice = new PixelCanvas(of.Width * 2, of.Height * 2);
        Span<uint> to = twice.Edit();
        for (int y = 0; y < of.Height; y++)
            for (int x = 0; x < of.Width; x++)
            {
                uint p = At(x, y), up = At(x, y - 1), right = At(x + 1, y), left = At(x - 1, y), down = At(x, y + 1);
                int i = y * 2 * twice.Width + x * 2;
                to[i] = left == up && left != down && up != right ? up : p;
                to[i + 1] = up == right && up != left && right != down ? right : p;
                to[i + twice.Width] = down == left && down != right && left != up ? left : p;
                to[i + twice.Width + 1] = right == down && right != up && down != left ? down : p;
            }
        return twice;
    }
}
