// What is drunk, eaten or bound on, as it is seen in the hand that takes it (decision 0286): a bottle, a flask, a jar or a bite, far smaller than in the bag, in the colours of the thing itself, which are read off its picture there. So whatever is added to the
// tables has its own without a picture more; only what it is shaped like is said here (Of). Which pose goes with which: Scene.Sips.cs.

using Engine;
using Engine.Graphics;
using Game.Content;

namespace Game.Art;

public sealed class SipArt
{
    /// <summary>One thing in the hand: as it is lifted, at the mouth from before, and at the mouth from the side (to the right; to the left is its mirror).</summary>
    public sealed record Look(Taking How, PixelCanvas Lifted, PixelCanvas Before, PixelCanvas Aside, PixelCanvas AsideLeft, Rgba[] Bits);

    // g what it is made of, pale; l m d what is in it, light to dark; k and c a cork or a stalk; t a rim of metal, u the same in shade.
    static readonly string[][] Bottle =
    [
        ["..k..", "..c..", ".ggu.", "glmmu", "glmmd", "glmmd", "gmmdd", ".ddd."],
        [".gmm.", "glmmd", "glmmd", ".mdd.", "..g.."],
        ["....mm.", "...lmmd", "..glmmd", ".ggmmd.", "cgumd.."],
    ];

    static readonly string[][] Flask =
    [
        ["..tt..", "..uu..", ".llmm.", "llmmmd", "lmmmmd", "mmmmdd", ".dddd."],
        [".llm.", "llmmd", "lmmmd", "mmmdd", ".ddd."],
        ["...llm.", "..lmmmd", "..lmmmd", "tummdd.", "tu.dd.."],
    ];

    static readonly string[][] Jar =
    [
        [".ttt.", ".uuu.", "glmmd", "glmmd", "gmmdd", ".ddd."],
        [".ttu.", "glmmd", "gmmdd", ".ddd."],
        ["...gm.", "..glmd", "tglmmd", "tummd.", ".u.d.."],
    ];

    static readonly string[][] Bite =
    [
        ["..c..", ".lmm.", "lmmmd", "mmmdd", ".ddd."],
        [".lm.", "lmmd", "mmdd", ".dd."],
        [".lm.", "lmmd", "mmdd", ".dd."],
    ];

    static readonly string[][] Roll =
    [
        [".lll.", "lmlml", "lmlmd", ".mdd."],
        [".lll.", "lmlml", "lmlmd", ".mdd."],
        [".lll.", "lmlml", "lmlmd", ".mdd."],
    ];

    readonly Dictionary<ushort, Look> looks = [];

    /// <summary>Makes all of them at once, as the game starts, from the pictures in the bag.</summary>
    public SipArt(Func<ushort, PixelCanvas> icons)
    {
        foreach (ItemKind kind in Items.All)
            if (Of(kind) is var (how, shape) && how != Taking.None)
            {
                Rgba[] tones = Tones(icons(kind.Id));
                PixelCanvas aside = Made(shape[2], tones);
                looks[kind.Id] = new Look(how, Made(shape[0], tones), Made(shape[1], tones), aside, Sprites.Mirrored(aside), [tones[2], tones[3], tones[4]]);
            }
    }

    /// <summary>What of a thing is seen in the hand; nothing for what is not taken so.</summary>
    public Look? At(ushort item) => looks.GetValueOrDefault(item);

    static (Taking How, string[][] Shape) Of(ItemKind kind)
    {
        if (kind.Wear != Wear.None || kind.Trick != Trick.None) return (Taking.None, Bite);
        if (kind.Id == Items.Bandage || kind.Id == Items.SilverBandage) return (Taking.Binds, Roll);
        if (kind.Gulps > 0 || kind.Id == Items.TeaFlask) return (Taking.Drinks, Flask);
        if (kind.Draught != Draught.None || kind.Name is "tonic" or "night-drops" or "coconut-milk") return (Taking.Drinks, Bottle);
        if (kind.Name is "honey" or "salve" or "plum-jug" or "fish-soup") return (Taking.Drinks, Jar);
        return kind.Drinks > 0 || kind.Hurries > 0 || kind.Meal != MealKind.None || kind.Hearts > 0 ? (Taking.Eats, Bite) : (Taking.None, Bite);
    }

    static PixelCanvas Made(string[] rows, Rgba[] tones)
    {
        var made = new PixelCanvas(rows[0].Length, rows.Length);
        for (int y = 0; y < rows.Length; y++)
            for (int x = 0; x < rows[y].Length; x++)
                if ("kcglmdtu".IndexOf(rows[y][x]) is >= 0 and var at) made.SetPixel(x, y, tones[at switch { 0 => 0, 1 => 1, 2 => 5, 3 => 2, 4 => 3, 5 => 4, 6 => 6, _ => 7 }]);
        return made;
    }

    // Cork, cork in shade; light, middle and dark of the thing; glass; metal, and metal in shade. The thing's own are read off its picture: the colour there is most of, the strong ones counting for more, and a lighter and a darker one of its kind.
    static Rgba[] Tones(PixelCanvas icon)
    {
        var many = new Dictionary<Rgba, double>();
        for (int y = 0; y < icon.Height; y++)
            for (int x = 0; x < icon.Width; x++)
                if (icon.GetPixel(x, y) is { A: 255 } p) many[p] = many.GetValueOrDefault(p) + 0.25 + Strength(p) + 0.3 * Math.Clamp((Light(p) - 50) / 80, 0, 1);
        Rgba mid = Best(static _ => true, new Rgba(190, 150, 110));
        Rgba light = Best(p => Light(p) > Light(mid) + 14 && Kin(p, mid), Mixed(mid, new Rgba(255, 250, 235), 0.34)), dark = Best(p => Light(p) < Light(mid) - 14 && Kin(p, mid), Mixed(mid, new Rgba(40, 24, 48), 0.32));
        return [new Rgba(176, 122, 72), new Rgba(122, 78, 48), light, mid, dark, new Rgba(214, 234, 238), new Rgba(206, 212, 222), new Rgba(128, 134, 152)];

        Rgba Best(Func<Rgba, bool> asked, Rgba otherwise)
        {
            (Rgba best, double most) = (otherwise, 0);
            foreach ((Rgba p, double weight) in many)
                if (weight > most && asked(p)) (best, most) = (p, weight);
            return best;
        }
    }

    static double Light(Rgba p) => 0.3 * p.R + 0.59 * p.G + 0.11 * p.B;

    static double Strength(Rgba p) => (Math.Max(p.R, Math.Max(p.G, p.B)) - Math.Min(p.R, Math.Min(p.G, p.B))) / 255.0;

    // Whether two colours are of one kind: what is left of each once its light is taken away points the same way.
    static bool Kin(Rgba a, Rgba b)
    {
        (double ar, double ag, double ab) = (a.R - Light(a), a.G - Light(a), a.B - Light(a));
        (double br, double bg, double bb) = (b.R - Light(b), b.G - Light(b), b.B - Light(b));
        double la = Math.Sqrt(ar * ar + ag * ag + ab * ab), lb = Math.Sqrt(br * br + bg * bg + bb * bb);
        return la < 14 || lb < 14 ? Math.Abs(la - lb) < 30 : (ar * br + ag * bg + ab * bb) / (la * lb) > 0.72;
    }

    static Rgba Mixed(Rgba a, Rgba b, double t) => new((byte)(a.R + (b.R - a.R) * t), (byte)(a.G + (b.G - a.G) * t), (byte)(a.B + (b.B - a.B) * t));
}
