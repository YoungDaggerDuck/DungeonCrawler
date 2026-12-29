// The art lab's working: measure our art and the references with the same measures, make a target for each
// measure from what the references show, score ours against the targets, and check the rules that are the
// owner's own (docs/art/process.md, docs/art/style.md).
//
// This file is the hub: targets, scores and rules. Lab.Report.cs writes the report and the sheets;
// Pinned.cs keeps the scores the art has been held to. Matches.cs holds the measures of two pictures, ours beside a
// part of the owner's own (decision 0077), which Run takes for every subject of ours that names one.

using Engine.Graphics;

namespace ArtLab;

/// <summary>What the references show for a measure of a kind of subject: from the least of them to the most, with a margin.</summary>
public sealed record Target(double Low, double High, int From);

/// <summary>One measure taken of one subject, with the target it was scored against, if there is one.</summary>
public sealed record Reading(Subject Subject, Measure Measure, double Value, Target? Target, double? Score)
{
    public string Key => $"{Subject.Group}/{Subject.Name}/{Measure.Name}";
}

/// <summary>One of the rules, and whether our art keeps it.</summary>
public sealed record RuleResult(string Name, string What, bool Passed, string Detail);

public sealed class LabResult
{
    public required IReadOnlyList<Subject> Ours { get; init; }
    public required IReadOnlyList<Subject> References { get; init; }

    /// <summary>Every measure of every subject, ours and the references'.</summary>
    public required IReadOnlyList<Reading> Readings { get; init; }

    public required IReadOnlyList<RuleResult> Rules { get; init; }

    /// <summary>For each group that was measured, the mean of its scores, from 0 to 1.</summary>
    public required IReadOnlyDictionary<string, double> Groups { get; init; }

    public IEnumerable<Reading> Scored => Readings.Where(r => r.Subject.Ours && r.Score != null);

    public bool RulesKept => Rules.All(r => r.Passed);
}

public static class Lab
{
    /// <summary>The groups the owner asked the references to be put in, in the order they are reported.</summary>
    public static readonly string[] Groups = ["terrain", "creatures", "cohesive", "owner"];

    public static LabResult Run(IReadOnlyList<Subject> ours, IReadOnlyList<Subject> references)
    {
        // What the references show, for each measure of each kind of subject.
        var shown = new Dictionary<(string Kind, string Measure), List<double>>();
        var readings = new List<Reading>();
        foreach (Subject subject in references)
        {
            // A kind of the owner's group gives ours its targets, so only a part of the owner's own pictures may be of
            // one: a study part of such a kind would pull ours towards another's work without a match naming it
            // (review 1, S8).
            if (subject.Kind.StartsWith("owner-", StringComparison.Ordinal) && !subject.MayBeFollowedClosely)
                throw new InvalidOperationException($"The reference part '{subject.Name}' is of the kind '{subject.Kind}', but its picture may not be followed closely: " +
                    "only a part of the owner's own art may be a target for ours (decision 0077).");
            foreach (Measure measure in Measures.For(subject))
            {
                if (measure.Of(subject) is not { } value) continue;
                readings.Add(new Reading(subject, measure, value, null, null));
                if (!shown.TryGetValue((subject.Kind, measure.Name), out List<double>? values)) shown[(subject.Kind, measure.Name)] = values = [];
                values.Add(value);
            }
        }
        var targets = shown.ToDictionary(pair => pair.Key, pair => TargetFrom(pair.Value));

        foreach (Subject subject in ours)
        {
            foreach (Measure measure in Measures.For(subject))
            {
                if (measure.Of(subject) is not { } value) continue;
                targets.TryGetValue((subject.Kind, measure.Name), out Target? target);
                bool scored = target != null && !subject.Unscored.Contains(measure.Name) && measure.Sense != Sense.Shown;
                readings.Add(new Reading(subject, measure, value, target, scored ? Score(value, target!, measure.Sense) : null));
            }
        }

        // Ours beside the owner's own: a match for each subject that names a part (decision 0077). Only a part of a
        // picture that may be followed closely may be named: any other reference is measured and never matched.
        foreach (Subject subject in ours)
        {
            if (subject.Against is not { } against) continue;
            Subject theirs = references.FirstOrDefault(r => r.Name == against)
                ?? throw new InvalidOperationException($"Our '{subject.Name}' is set against '{against}', which is no part of the references (parts.json).");
            if (!theirs.MayBeFollowedClosely)
                throw new InvalidOperationException($"Our '{subject.Name}' is set against '{against}', a part of a picture that may not be followed closely: " +
                    "only the owner's own art may be matched; every other reference is measured and never matched (decision 0077).");
            foreach (Match match in Matches.All)
            {
                if (match.Of(subject, theirs) is not { } taken) continue;
                bool scored = match.Scores && !theirs.ShownOnly.Contains(match.Name) && !subject.Unscored.Contains(match.Name);
                readings.Add(new Reading(subject, match.As, taken.Value, match.TargetFor(taken.Theirs), scored ? match.Score(taken.Value) : null));
            }
        }

        var groups = new Dictionary<string, double>();
        foreach (string group in Groups)
        {
            double[] scores = [.. readings.Where(r => r.Subject.Ours && r.Subject.Group == group && r.Score != null).Select(r => r.Score!.Value)];
            if (scores.Length > 0) groups[group] = scores.Average();
        }

        return new LabResult { Ours = ours, References = references, Readings = readings, Rules = Rules(ours, readings), Groups = groups };
    }

    // From the least the references show to the most, and a margin: a sixth of that spread, and a
    // twentieth of their mean, so that references that happen to agree closely do not make a target of a point.
    static Target TargetFrom(List<double> values)
    {
        double low = values.Min(), high = values.Max(), margin = (high - low) * 0.15 + Math.Abs(values.Average()) * 0.05;
        return new Target(low - margin, high + margin, values.Count);
    }

    /// <summary>1 inside the target. Outside it, less by how far outside, against the width of the target: 0 at a whole width away.</summary>
    public static double Score(double value, Target target, Sense sense = Sense.Within)
    {
        if (value <= target.High && (value >= target.Low || sense == Sense.AtMost)) return 1;
        double width = Math.Max(target.High - target.Low, Math.Max(Math.Abs(target.High + target.Low) / 2 * 0.25, 1e-9));
        double away = value < target.Low ? target.Low - value : value - target.High;
        return Math.Max(0, 1 - away / width);
    }

    // ---- The rules: the owner's own, which no reference is needed for ----

    /// <summary>The most of a thing's edge that may be near black, in per cent, before it counts as an ink outline.</summary>
    public const double MostEdgeBlack = 10;

    /// <summary>The most a surface may look like itself moved one tile along, in per cent, over other distances.</summary>
    public const double MostRepeat = 4;

    /// <summary>The least a figure's colours may differ from the floor it stands on, under a torch: of 441. The little folk (decision 0144) are warm in warm light, and seen from behind mostly hair and a pack: their light edge and the blue and red of their coat and scarf make up for it.</summary>
    public const double LeastApart = 60;

    /// <summary>A figure's size in art pixels: near two tiles high, half of it head, a tile broad, as the owner chose on 29 December 2026 (decision 0195).</summary>
    public const int FigureLow = 26, FigureHigh = 34, FigureNarrow = 16, FigureWide = 24;

    /// <summary>A label's letters and their ring, the letters and the black of the cave: the least apart in brightness, of 255; and the ring and a lit floor.</summary>
    public const double LeastLetterApart = 160, LeastRingFromFloor = 60;

    /// <summary>How near, in each of red, green and blue, a tone of the interface may come to the black or the gloom of the unseen.</summary>
    public const int NearUnseen = 8;

    /// <summary>The least an item's picture may differ from the inside of the slot it sits in, on average: of 441.</summary>
    public const double LeastIconFromWell = 60;

    // The owner's style, held to the interface (docs/art/style.md): its labels read over anything, what is in
    // a slot reads against the slot, and it holds none of the black that is only for what is not seen.
    static IEnumerable<RuleResult> InterfaceRules(IReadOnlyList<Subject> ours)
    {
        static double Bright(Rgba c) => (c.R + c.G + c.B) / 3.0;
        // A label as the interface writes it (Lettering, the CPU's painter, the same glyphs as the GPU's), on a lit
        // clay floor and on the cave's black: every pixel of its letters is ringed, none touching what is under
        // it, and the letters, the ring and what is under them are far enough apart in brightness.
        Subject? floor = ours.FirstOrDefault(s => s.Name == "floor-clay");
        Rgba floorTone = floor == null ? new Rgba(0, 0, 0) : Average(Sight.Of(floor.Lit));
        var measured = new List<string>();
        bool ringed = true, apartEnough = true;
        foreach ((string under, Rgba tone) in new[] { ("lit clay", floorTone), ("black", Game.Art.Palette.Void) })
        {
            var label = new PixelCanvas(120, 24);
            label.Fill(tone);
            Subjects.InterfaceLettering.Write(label, "Moss hood 12", 4, 16, 1, Game.Art.InterfaceArt.Letters);
            (int letterCount, int ringCount, int touching, double letterBright, double ringBright) = LabelPixels(label, tone);
            ringed &= letterCount > 0 && ringCount > 0 && touching == 0;
            double apart = letterBright - ringBright, ringFromUnder = Math.Abs(ringBright - Bright(tone)), lettersFromUnder = Math.Abs(letterBright - Bright(tone));
            apartEnough &= apart >= LeastLetterApart && (ringFromUnder >= LeastRingFromFloor || lettersFromUnder >= LeastLetterApart);
            measured.Add($"on {under}: letters to ring {apart:0}, ring to it {ringFromUnder:0}, letters to it {lettersFromUnder:0}, {touching} letter pixels touching it");
        }
        yield return new RuleResult("labels-read", $"A label reads over anything, as it is written: every pixel of its letters is ringed, the letters and their ring differ in brightness by at least {LeastLetterApart:0} of 255, and on a lit floor the ring stands {LeastRingFromFloor:0} from it (on black, the letters stand off it).",
            ringed && apartEnough, string.Join("; ", measured));

        // A slot's inside, as it is drawn over the black of the cave.
        Rgba well = Game.Art.InterfaceArt.Paint(Game.Art.InterfacePicture.Well).GetPixel(Game.Art.InterfaceArt.Slot / 2, Game.Art.InterfaceArt.Slot / 2);
        double wr = well.R * well.A / 255.0, wg = well.G * well.A / 255.0, wb = well.B * well.A / 255.0;
        var icons = ours.Where(s => s.Name.StartsWith("item-") || s.Name is "torch" or "fence").Select(s =>
        {
            Sight sight = Sight.Of(s.Picture);
            double sum = 0;
            for (int i = 0; i < sight.Colour.Length; i++)
                if (sight.There[i]) sum += Math.Sqrt(Math.Pow(sight.Colour[i].R - wr, 2) + Math.Pow(sight.Colour[i].G - wg, 2) + Math.Pow(sight.Colour[i].B - wb, 2));
            return (s.Name, Apart: sum / Math.Max(1, sight.Count));
        }).ToList();
        yield return new RuleResult("icons-read-in-wells", $"What is in a slot reads against it: every item's picture is at least {LeastIconFromWell:0} of 441 from the slot's inside, on average.",
            icons.All(i => i.Apart >= LeastIconFromWell), string.Join(", ", icons.Select(i => $"{i.Name} {i.Apart:0}")));

        // The black and the gloom are what is not seen. The interface's own pictures (its wells, marks, hearts,
        // droplets, shapes and pointer, as painted) hold none of them nor any tone within a few steps of one; its
        // one dark is Ink, the ring of its labels and the inside of its wells (decision 0032), which the rule names
        // and lets be. Its screens, drawn over the world, hold none of the unseen's tones at all: a view that
        // painted one would put it there exactly. The screen over the cave's black, and the reference's parts,
        // are left out.
        Rgba[] unseenTones = [Game.Art.Palette.Void, .. Game.Art.Palette.Gloom];
        Rgba ink = Game.Art.Palette.Ink;
        bool NearUnseenTone(uint p)
        {
            Rgba c = Rgba.Unpack(p);
            if (c.A == 0 || (c.R == ink.R && c.G == ink.G && c.B == ink.B)) return false;
            foreach (Rgba u in unseenTones)
                if (Math.Abs(c.R - u.R) <= NearUnseen && Math.Abs(c.G - u.G) <= NearUnseen && Math.Abs(c.B - u.B) <= NearUnseen) return true;
            return false;
        }
        uint[] unseenPacked = [.. unseenTones.Select(c => c.Packed)];
        var own = ours.Where(s => s.Group == "interface" && s.Kind != "hotbar" && s.Kind != "bars").ToList();
        var pictures = own.Where(s => s.Kind == "part").ToList();
        var screens = own.Where(s => s.Kind == "hud" && s.Name != "hud-on-black").ToList();
        var holding = pictures.Where(s => s.Picture.Pixels.ToArray().Any(NearUnseenTone))
            .Concat(screens.Where(s => s.Picture.Pixels.ToArray().Any(p => unseenPacked.Contains(p)))).Select(s => s.Name).ToList();
        yield return new RuleResult("no-void-in-the-interface", $"The interface's pictures hold none of the black and the gloom that are only for what is not seen, nor any tone within {NearUnseen} steps of one (its Ink is its own), and its screens none of those tones.",
            holding.Count == 0, holding.Count == 0 ? $"{pictures.Count} pictures and {screens.Count} screens" : "in: " + string.Join(", ", holding));
    }

    // The pixels of a label written on a tone: how many are letters and how many ring, how many letter pixels
    // touch the tone under it (a side or a corner), and the letters' and the ring's brightness.
    static (int Letters, int Ring, int Touching, double LetterBright, double RingBright) LabelPixels(PixelCanvas label, Rgba under)
    {
        uint letters = Game.Art.InterfaceArt.Letters.Packed, ring = Game.Art.Palette.Ink.Packed, tone = under.Packed;
        int w = label.Width, h = label.Height, letterCount = 0, ringCount = 0, touching = 0;
        ReadOnlySpan<uint> px = label.Pixels;
        for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                uint p = px[y * w + x];
                if (p == ring) ringCount++;
                if (p != letters) continue;
                letterCount++;
                for (int dy = -1; dy <= 1; dy++)
                    for (int dx = -1; dx <= 1; dx++)
                        if ((dx != 0 || dy != 0) && x + dx >= 0 && x + dx < w && y + dy >= 0 && y + dy < h && px[(y + dy) * w + x + dx] == tone) touching++;
            }
        static double Bright(Rgba c) => (c.R + c.G + c.B) / 3.0;
        return (letterCount, ringCount, touching, Bright(Game.Art.InterfaceArt.Letters), Bright(Game.Art.Palette.Ink));
    }

    // The mean colour of what is there in a picture.
    static Rgba Average(Sight sight)
    {
        double r = 0, g = 0, b = 0;
        for (int i = 0; i < sight.Colour.Length; i++)
            if (sight.There[i]) { r += sight.Colour[i].R; g += sight.Colour[i].G; b += sight.Colour[i].B; }
        int n = Math.Max(1, sight.Count);
        return new Rgba((byte)Math.Round(r / n), (byte)Math.Round(g / n), (byte)Math.Round(b / n));
    }

    /// <summary>The most a tree or plant may match itself across its middle, in per cent of its left half's pixels.</summary>
    public const double MostMirrored = 60;

    // The plants that stand, besides the trees, held to that rule.
    static readonly string[] Growing = ["reeds", "bush-", "boulder-", "tall-grass-", "fanleaf-", "glowcap", "fern-", "leaf-clump-", "mushrooms-", "pebbles-", "cut-bush", "blue-spikes-", "flowers-", "log-", "tree-stump-"];

    // How much of a picture's left half is the same colour as the pixel across the middle of what it holds, in per cent.
    static double Mirrored(PixelCanvas picture)
    {
        int x0 = picture.Width, x1 = -1;
        for (int y = 0; y < picture.Height; y++)
            for (int x = 0; x < picture.Width; x++)
                if (picture.GetPixel(x, y).A > 0) (x0, x1) = (Math.Min(x0, x), Math.Max(x1, x));
        int held = 0, same = 0;
        for (int y = 0; y < picture.Height; y++)
            for (int x = x0; x < (x0 + x1 + 1) / 2; x++)
            {
                Rgba left = picture.GetPixel(x, y);
                if (left.A == 0) continue;
                held++;
                if (picture.GetPixel(x0 + x1 - x, y) == left) same++;
            }
        return held == 0 ? 0 : 100.0 * same / held;
    }

    /// <summary>How much more like itself one tile along a wall's front may be, in per cent.</summary>
    public const double MostFrontRepeat = 9;

    /// <summary>How much of the top of a block that stands alone may be dark, in per cent: the seam down its middle.</summary>
    public const double MostSeam = 12;

    static List<RuleResult> Rules(IReadOnlyList<Subject> ours, List<Reading> readings)
    {
        var rules = new List<RuleResult>();
        Subject[] things = [.. ours.Where(s => s.Kind is "sprite" or "object" or "tree")];

        var outlined = things.Where(s => !s.Licensed).Select(s => (Subject: s, Black: Measures.All.First(m => m.Name == "edge-black").Of(s) ?? 0)).ToList();
        rules.Add(new RuleResult("no-ink-outline", $"No thing has an ink outline: at most {MostEdgeBlack:0} per cent of its edge is near black.",
            outlined.All(o => o.Black <= MostEdgeBlack), string.Join(", ", outlined.Select(o => $"{o.Subject.Name} {o.Black:0.#}%"))));

        var soft = things.Where(s => s.Picture.Pixels.ToArray().Any(p => p >> 24 is not (0 or 255))).Select(s => s.Name).ToList();
        rules.Add(new RuleResult("hard-edges", "Every pixel of a thing that stands is wholly there or wholly not.", soft.Count == 0,
            soft.Count == 0 ? $"{things.Length} things" : "soft: " + string.Join(", ", soft)));

        // No tree nor plant that stands is built of mirrored halves (guide §6): of the pixels its left half holds, at most
        // MostMirrored per cent are the same colour as the pixel across its middle (review 1, M2). (What people made, a
        // fence or a charm, may be even.)
        var halves = things.Where(s => s.Kind == "tree" || Growing.Any(g => s.Name.StartsWith(g, StringComparison.Ordinal)))
            .Select(s => (s.Name, Same: Mirrored(s.Picture))).ToList();
        rules.Add(new RuleResult("no-mirrored-halves", $"Nothing that stands is mirrored halves: at most {MostMirrored:0} per cent of a left half matches its right across the middle.",
            halves.All(h => h.Same <= MostMirrored), string.Join(", ", halves.Where(h => h.Same > 40).Select(h => $"{h.Name} {h.Same:0}%"))));

        var black = things.Where(s => s.Picture.Pixels.ToArray().Any(p => p == 0xFF000000u)).Select(s => s.Name).ToList();
        rules.Add(new RuleResult("no-pure-black", "No thing holds pure black: the darkest tone is a dark colour.", black.Count == 0,
            black.Count == 0 ? $"{things.Length} things" : "pure black in: " + string.Join(", ", black)));

        var tops = readings.Where(r => r.Subject.Ours && r.Measure.Name == "top-dark").ToList();
        rules.Add(new RuleResult("whole-small-top", $"A block alone has a top one can see: no more than a dark seam in it, at most {MostSeam:0} per cent, as the owner wants it (decision 0188).",
            tops.All(r => r.Value <= MostSeam), string.Join(", ", tops.Select(r => $"{r.Subject.Name} {r.Value:0.#}%"))));

        // A ground drawn as a tile repeated is meant to repeat (decision 0088): the rule asks every other surface.
        var repeats = readings.Where(r => r.Subject.Ours && !r.Subject.Tiled && r.Measure.Name == "repeat").ToList();
        // (The blocks of a front are about a tile broad, by the owner's choice of 28 December 2026, so one lies near where the last did: a front may be a little more like itself there.)
        rules.Add(new RuleResult("no-repeat", $"No surface repeats from tile to tile, but a ground drawn as a tile: at most {MostRepeat:0} per cent more like itself one tile along, a front {MostFrontRepeat:0}.",
            repeats.All(r => r.Value <= (r.Subject.Name.StartsWith("face-", StringComparison.Ordinal) ? MostFrontRepeat : MostRepeat)), string.Join(", ", repeats.Select(r => $"{r.Subject.Name} {r.Value:0.#}%"))));

        // Under a torch, how far a figure's colours are from the floor it stands on: the mean distance of its
        // pixels from the floor's mean colour, of the 441 between black and white.
        if (ours.FirstOrDefault(s => s.Name == "floor-clay") is { } floor)
        {
            Sight ground = Sight.Of(floor.Lit);
            double r = ground.Colour.Average(c => c.R), g = ground.Colour.Average(c => c.G), b = ground.Colour.Average(c => c.B);
            var apart = ours.Where(s => s.Name.StartsWith("figure-")).Select(s =>
            {
                Sight lit = Sight.Of(Subjects.Under(s.Picture, Subjects.TorchLight));
                double sum = 0;
                for (int i = 0; i < lit.Colour.Length; i++)
                    if (lit.There[i]) sum += Math.Sqrt(Math.Pow(lit.Colour[i].R - r, 2) + Math.Pow(lit.Colour[i].G - g, 2) + Math.Pow(lit.Colour[i].B - b, 2));
                return (s.Name, Apart: sum / Math.Max(1, lit.Count));
            }).ToList();
            rules.Add(new RuleResult("figure-stands-out", $"Under a torch a figure's colours are far from the floor's: at least {LeastApart:0} of 441 on average.",
                apart.All(a => a.Apart >= LeastApart), string.Join(", ", apart.Select(a => $"{a.Name} {a.Apart:0}"))));
        }

        rules.AddRange(InterfaceRules(ours));

        var figures = ours.Where(s => s.Name.StartsWith("figure-")).Select(s => (s.Name, Box: Measures.BoxOf(s.Picture))).ToList();
        rules.Add(new RuleResult("figure-size", $"A figure is {FigureLow} to {FigureHigh} pixels high and {FigureNarrow} to {FigureWide} wide, as the owner's little folk are.",
            figures.All(f => f.Box.Height is >= FigureLow and <= FigureHigh && (f.Name.EndsWith("side") || f.Box.Width is >= FigureNarrow and <= FigureWide)),
            string.Join(", ", figures.Select(f => $"{f.Name} {f.Box.Width} x {f.Box.Height}"))));
        return rules;
    }
}
