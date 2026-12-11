// The art lab's working: measure our art and the references with the same measures, make a target for each
// measure from what the references show, score ours against the targets, and check the rules that are the
// owner's own (docs/art/process.md, docs/art/style.md).
//
// This file is the hub: targets, scores and rules. Lab.Report.cs writes the report and the sheets;
// Pinned.cs keeps the scores the art has been held to.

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
    public static readonly string[] Groups = ["terrain", "creatures", "cohesive"];

    public static LabResult Run(IReadOnlyList<Subject> ours, IReadOnlyList<Subject> references)
    {
        // What the references show, for each measure of each kind of subject.
        var shown = new Dictionary<(string Kind, string Measure), List<double>>();
        var readings = new List<Reading>();
        foreach (Subject subject in references)
        {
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

    /// <summary>The least a figure's colours may differ from the floor it stands on, under a torch: of 441.</summary>
    public const double LeastApart = 95;

    /// <summary>A figure's size in art pixels: the owner's reference figure is about 20 high and 13 wide.</summary>
    public const int FigureLow = 18, FigureHigh = 22, FigureNarrow = 11, FigureWide = 15;

    /// <summary>A label's letters and their ring, the letters and the black of the cave: the least apart in brightness, of 255; and the ring and a lit floor.</summary>
    public const double LeastLetterApart = 160, LeastRingFromFloor = 60;

    /// <summary>The least an item's picture may differ from the inside of the slot it sits in, on average: of 441.</summary>
    public const double LeastIconFromWell = 60;

    // The owner's style, held to the interface (docs/art/style.md): its labels read over anything, what is in
    // a slot reads against the slot, and it holds none of the black that is only for what is not seen.
    static IEnumerable<RuleResult> InterfaceRules(IReadOnlyList<Subject> ours)
    {
        static double Bright(Rgba c) => (c.R + c.G + c.B) / 3.0;
        Rgba letters = Game.Art.InterfaceArt.Letters, ring = Game.Art.Palette.Ink;
        Subject? floor = ours.FirstOrDefault(s => s.Name == "floor-clay");
        double floorBright = floor == null ? 0 : Sight.Of(floor.Lit).Colour.Average(c => Bright(c));
        double apart = Bright(letters) - Bright(ring), fromBlack = Bright(letters), ringFromFloor = floorBright - Bright(ring);
        yield return new RuleResult("labels-read", $"A label reads over anything: its letters and their Ink ring differ in brightness by at least {LeastLetterApart:0} of 255, the letters from the cave's black as much, and the ring from a lit floor by {LeastRingFromFloor:0}.",
            apart >= LeastLetterApart && fromBlack >= LeastLetterApart && ringFromFloor >= LeastRingFromFloor,
            $"letters to ring {apart:0}, letters to black {fromBlack:0}, ring to lit clay {ringFromFloor:0}");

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

        uint[] unseen = [.. new[] { Game.Art.Palette.Void }.Concat(Game.Art.Palette.Gloom).Select(c => c.Packed)];
        var holding = ours.Where(s => s.Group == "interface" && s.Name != "hud-on-black" && s.Kind != "hotbar" && s.Kind != "bars")
            .Where(s => s.Picture.Pixels.ToArray().Any(p => unseen.Contains(p))).Select(s => s.Name).ToList();
        yield return new RuleResult("no-void-in-the-interface", "The interface holds none of the black and the gloom that are only for what is not seen.",
            holding.Count == 0, holding.Count == 0 ? $"{ours.Count(s => s.Group == "interface")} pictures" : "in: " + string.Join(", ", holding));
    }

    static List<RuleResult> Rules(IReadOnlyList<Subject> ours, List<Reading> readings)
    {
        var rules = new List<RuleResult>();
        Subject[] things = [.. ours.Where(s => s.Kind is "sprite" or "object")];

        var outlined = things.Select(s => (Subject: s, Black: Measures.All.First(m => m.Name == "edge-black").Of(s) ?? 0)).ToList();
        rules.Add(new RuleResult("no-ink-outline", $"No thing has an ink outline: at most {MostEdgeBlack:0} per cent of its edge is near black.",
            outlined.All(o => o.Black <= MostEdgeBlack), string.Join(", ", outlined.Select(o => $"{o.Subject.Name} {o.Black:0.#}%"))));

        var soft = things.Where(s => s.Picture.Pixels.ToArray().Any(p => p >> 24 is not (0 or 255))).Select(s => s.Name).ToList();
        rules.Add(new RuleResult("hard-edges", "Every pixel of a thing that stands is wholly there or wholly not.", soft.Count == 0,
            soft.Count == 0 ? $"{things.Length} things" : "soft: " + string.Join(", ", soft)));

        var black = things.Where(s => s.Picture.Pixels.ToArray().Any(p => p == 0xFF000000u)).Select(s => s.Name).ToList();
        rules.Add(new RuleResult("no-pure-black", "No thing holds pure black: the darkest tone is a dark colour.", black.Count == 0,
            black.Count == 0 ? $"{things.Length} things" : "pure black in: " + string.Join(", ", black)));

        var tops = readings.Where(r => r.Subject.Ours && r.Measure.Name == "top-dark").ToList();
        rules.Add(new RuleResult("whole-small-top", "A block alone's top is seen whole: none of it is dark, as the owner wants it.",
            tops.All(r => r.Value == 0), string.Join(", ", tops.Select(r => $"{r.Subject.Name} {r.Value:0.#}%"))));

        var repeats = readings.Where(r => r.Subject.Ours && r.Measure.Name == "repeat").ToList();
        rules.Add(new RuleResult("no-repeat", $"No surface repeats from tile to tile: at most {MostRepeat:0} per cent more like itself one tile along.",
            repeats.All(r => r.Value <= MostRepeat), string.Join(", ", repeats.Select(r => $"{r.Subject.Name} {r.Value:0.#}%"))));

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
        rules.Add(new RuleResult("figure-size", $"A figure is {FigureLow} to {FigureHigh} pixels high and {FigureNarrow} to {FigureWide} wide, as the owner's reference figure is.",
            figures.All(f => f.Box.Height is >= FigureLow and <= FigureHigh && (f.Name.EndsWith("side") || f.Box.Width is >= FigureNarrow and <= FigureWide)),
            string.Join(", ", figures.Select(f => $"{f.Name} {f.Box.Width} x {f.Box.Height}"))));
        return rules;
    }
}
