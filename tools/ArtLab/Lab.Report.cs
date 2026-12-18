// The lab's report and its sheets, written to a folder (build/artlab). The hub is Lab.cs.
//
//   report.md       every score, every rule, and every reading with the target it was scored against
//   round.md        a few lines to paste into docs/art/log.md when a round is pinned
//   terrain.png     our terrain, plain and under a torch, beside the references' terrain; and the stress scenes
//   creatures.png   our figures and things beside the references' creatures
//   cohesive.png    our screens beside the references' screens
//   interface.png   our interface beside the reference's hotbar and bars
//   biomes.png      our biomes as the game shows them, and across a border of the ring (Subjects.Biomes.cs)
//   structures.png  our structures as the game shows them, each kind in each biome it stands in (Subjects.Structures.cs)
//   places.png      the natural places as the game shows them, lit by the day and their own lights (Subjects.Places.cs)
//   place-edges.png the three ways a place under the sky may end, beside the owner's two edges, the study, and references 02 and 05 (Subjects.Places.cs)
//   colourings.png  a strip of our grass and a tree in each of the owner's pictures' colourings (Subjects.Colourings.cs)
//   light.png       the meadow's light beside the owner's study of it (decision 0085)
//   owner.png       each thing of the owner's own pictures of a meadow, theirs beside ours (Lab.Report.Owner.cs)
//   meadow.png      a screen of our meadow beside the owner's two pictures (Lab.Report.Owner.cs)
//   beside.png      each thing of the owner's beside ours, a pair each, for owner.md (Lab.Report.Owner.cs)

using System.Globalization;
using System.Text;
using Engine.Graphics;

namespace ArtLab;

public static partial class Report
{
    static string N(double value) => Math.Abs(value) >= 100 ? value.ToString("0", CultureInfo.InvariantCulture)
        : Math.Abs(value) >= 10 ? value.ToString("0.0", CultureInfo.InvariantCulture) : value.ToString("0.00", CultureInfo.InvariantCulture);

    public static void Write(LabResult result, string folder, Pinned? pinned)
    {
        Directory.CreateDirectory(folder);
        File.WriteAllText(Path.Combine(folder, "report.md"), Text(result, pinned));
        File.WriteAllText(Path.Combine(folder, "round.md"), Round(result, pinned));
        Png.Write(Path.Combine(folder, "terrain.png"), Terrain(result));
        Png.Write(Path.Combine(folder, "creatures.png"), Creatures(result));
        if (result.Ours.Any(s => s.Kind == "scene")) Png.Write(Path.Combine(folder, "cohesive.png"), Cohesive(result));
        if (result.Ours.Any(s => s.Group == "interface")) Png.Write(Path.Combine(folder, "interface.png"), Interface(result));
        Png.Write(Path.Combine(folder, "biomes.png"), Biomes());
        Png.Write(Path.Combine(folder, "structures.png"), Structures());
        Png.Write(Path.Combine(folder, "places.png"), Places());
        Png.Write(Path.Combine(folder, "place-edges.png"), PlaceEdges());
        Png.Write(Path.Combine(folder, "light.png"), Light());
        Png.Write(Path.Combine(folder, "colourings.png"), Colourings());
        if (result.Ours.Any(s => s.Group == "owner"))
        {
            Png.Write(Path.Combine(folder, "owner.png"), Owner(result));
            Png.Write(Path.Combine(folder, "meadow.png"), Meadow(result));
            Png.Write(Path.Combine(folder, "beside.png"), Beside(result));
        }
    }

    // The natural places as the game shows them, for the owner: the meadow's and the grove's grass, water and trees are
    // measured on the terrain sheet; these are the places whole.
    static PixelCanvas Places()
    {
        var sheet = new Sheet(1560, Paper);
        sheet.Heading("OUR NATURAL PLACES, LIT AS THE GAME LIGHTS THEM: THE DAY ON THE GROUND OPEN TO THE SKY, AND THEIR OWN LIGHTS");
        foreach ((string name, PixelCanvas picture) in Subjects.Places()) sheet.Add(name, picture, picture.Width * 3 <= 1540 ? 3 : 2);
        return sheet.Paint();
    }

    // The owner's question: how a place under the sky ends. The owner's two pictures where they end and the study, then
    // three ways of ours, each the meadow's north edge and its middle, and the two references of places out of doors at
    // the same scale (step 16).
    static PixelCanvas PlaceEdges()
    {
        var sheet = new Sheet(1560, Paper);
        sheet.Heading("HOW A PLACE UNDER THE SKY ENDS: YOUR TWO PICTURES AND THE STUDY, THEN OURS THREE WAYS (EACH A MEADOW'S NORTH EDGE AND ITS MIDDLE), THEN REFERENCES 02 AND 05");
        foreach ((string name, PixelCanvas picture) in Subjects.PlaceEdges()) sheet.Add(name, picture, 2);
        return sheet.Paint();
    }

    // Which picture's colouring (milestone 17, for owner.md): a strip of our grass and a tree in each, beside the owner's
    // tree from that picture. Shown, never scored.
    static PixelCanvas Colourings()
    {
        var sheet = new Sheet(1560, Paper);
        List<(string Name, PixelCanvas Picture)> strips = Subjects.Colourings();
        sheet.Heading("WHICH COLOURING? YOUR FIRST PICTURE'S, AND OURS IN ITS COLOURS (ART ROUND 11): ONLY THE COLOUR DIFFERS");
        for (int i = 0; i < 2; i++) sheet.Add(strips[i].Name, strips[i].Picture, 3);
        sheet.Heading("OR YOUR SECOND PICTURE'S, AND OURS IN ITS COLOURS: THE GAME AS IT IS NOW");
        for (int i = 2; i < 4; i++) sheet.Add(strips[i].Name, strips[i].Picture, 3);
        return sheet.Paint();
    }

    // The meadow's light beside the owner's study of light and foliage (decision 0085): shown, for the owner to judge.
    static PixelCanvas Light()
    {
        var sheet = new Sheet(1560, Paper);
        sheet.Heading("THE MEADOW'S LIGHT, AFTER THE OWNER'S STUDY: SHAFTS AND WARM POOLS AT THE RIM, DEEP GREEN SHADE, DAPPLED SHADE UNDER TREES, THE DAY IN POOLS");
        foreach ((string name, PixelCanvas picture) in Subjects.LightScreens()) sheet.Add(name, picture, 2);
        return sheet.Paint();
    }

    // The structures as the game shows them, for the owner: no reference shows them, so nothing here is scored.
    static PixelCanvas Structures()
    {
        var sheet = new Sheet(1560, Paper);
        sheet.Heading("OUR STRUCTURES, SEED 1, UNDER A TORCH: EACH KIND IN EACH BIOME IT STANDS IN, AS THE PLAN PLACES IT");
        // Three times, or twice for a structure too large for the sheet at three.
        foreach ((string name, PixelCanvas picture) in Subjects.Structures()) sheet.Add(name, picture, picture.Width * 3 <= 1540 ? 3 : 2);
        return sheet.Paint();
    }

    // The biomes as the game shows them, for the owner: no reference shows them, so nothing here is scored.
    static PixelCanvas Biomes()
    {
        var sheet = new Sheet(1560, Paper);
        sheet.Heading("OUR BIOMES, SEED 1, UNDER A TORCH: EACH AT ITS MIDDLE, EACH BAND WHERE THE CAVE MEETS IT, AND ACROSS A BORDER OF THE RING");
        foreach ((string name, PixelCanvas picture) in Subjects.Biomes()) sheet.Add(name, picture, 3);
        return sheet.Paint();
    }

    /// <summary>A few lines saying where the art stands: for the console, and for the log of rounds.</summary>
    public static string Round(LabResult result, Pinned? pinned)
    {
        var text = new StringBuilder();
        foreach (string group in Lab.Groups)
        {
            if (!result.Groups.TryGetValue(group, out double score)) { text.AppendLine($"- {group}: not measured in this run"); continue; }
            string was = pinned != null && pinned.Groups.TryGetValue(group, out double before) ? $" (pinned {before:0.00})" : "";
            text.AppendLine(string.Create(CultureInfo.InvariantCulture, $"- {group}: {score:0.00}{was}"));
        }
        foreach (RuleResult rule in result.Rules)
            text.AppendLine($"- rule {rule.Name}: {(rule.Passed ? "kept" : "BROKEN")} ({rule.Detail})");
        Reading[] weakest = [.. result.Scored.Where(r => r.Score < 0.999).OrderBy(r => r.Score).Take(8)];
        if (weakest.Length > 0)
        {
            text.AppendLine("- furthest from the references:");
            foreach (Reading r in weakest)
                text.AppendLine($"  - {r.Key}: {N(r.Value)} against {N(r.Target!.Low)} to {N(r.Target.High)} (score {r.Score!.Value.ToString("0.00", CultureInfo.InvariantCulture)})");
        }
        return text.ToString();
    }

    static string Text(LabResult result, Pinned? pinned)
    {
        var text = new StringBuilder();
        text.AppendLine("# Art lab report");
        text.AppendLine();
        text.AppendLine("Made by `tools/artlab.sh` and by the tests. `docs/art/process.md` says how to read it.");
        text.AppendLine(pinned == null ? "No scores are pinned yet." : $"Pinned scores are from round {pinned.Round}: {pinned.Note}");
        text.AppendLine();
        text.AppendLine("## Where the art stands");
        text.AppendLine();
        text.Append(Round(result, pinned));
        text.AppendLine();

        // The interface's measures are shown, never scored, so it is not one of the groups scored; its readings are listed all the same.
        foreach (string group in Lab.Groups.Append("interface"))
        {
            Reading[] ours = [.. result.Readings.Where(r => r.Subject.Ours && r.Subject.Group == group)];
            if (ours.Length == 0) continue;
            text.AppendLine($"## {char.ToUpperInvariant(group[0])}{group[1..]}: ours");
            text.AppendLine();
            text.AppendLine("| subject | measure | ours | the references show | from | score |");
            text.AppendLine("|---|---|---:|---|---:|---:|");
            foreach (Reading r in ours)
            {
                string target = r.Target == null ? "nothing of this kind" : $"{N(r.Target.Low)} to {N(r.Target.High)} {r.Measure.Unit}";
                string score = r.Score == null ? "shown only" : r.Score.Value.ToString("0.00", CultureInfo.InvariantCulture);
                text.AppendLine($"| {r.Subject.Name} | {r.Measure.Name} | {N(r.Value)} | {target} | {r.Target?.From.ToString() ?? ""} | {score} |");
            }
            text.AppendLine();
        }

        text.AppendLine("## What each reference part shows");
        text.AppendLine();
        text.AppendLine("| group | part | measure | value |");
        text.AppendLine("|---|---|---|---:|");
        foreach (Reading r in result.Readings.Where(r => !r.Subject.Ours))
            text.AppendLine($"| {r.Subject.Group} | {r.Subject.Name}{(r.Subject.Exact ? "" : " (averaged)")} | {r.Measure.Name} | {N(r.Value)} {r.Measure.Unit} |");
        text.AppendLine();

        text.AppendLine("## The measures");
        text.AppendLine();
        foreach (Measure m in Measures.All.DistinctBy(m => (m.Name, m.What)))
            text.AppendLine($"- **{m.Name}** ({string.Join(", ", m.Kinds)}; {m.Unit}): {m.What}");
        text.AppendLine();
        text.AppendLine("## The matches: ours beside a part of the owner's own pictures");
        text.AppendLine();
        foreach (Match m in Matches.All)
            text.AppendLine($"- **{m.Name}** ({m.Unit}; {(m.Scores ? string.Create(CultureInfo.InvariantCulture, $"1 at {m.Best}, 0 at {m.Worst}") : "shown")}): {m.What}");
        return text.ToString();
    }

    static readonly Rgba Paper = Rgba.Hex("#2a2438");

    static PixelCanvas Terrain(LabResult result)
    {
        var sheet = new Sheet(1560, Paper);
        sheet.Heading("OURS, AS PAINTED (FULL WHITE LIGHT)");
        foreach (Subject s in result.Ours.Where(s => s.Group == "terrain")) sheet.Add(s.Name, s.Picture, 3);
        sheet.Heading("OURS, UNDER A TORCH");
        foreach (Subject s in result.Ours.Where(s => s.Group == "terrain")) sheet.Add(s.Name, s.Lit, 3);
        sheet.Heading("THE REFERENCES (LIT SCREENS)");
        foreach (Subject s in result.References.Where(s => s.Group == "terrain")) sheet.Add(s.Name + (s.Exact ? "" : " (averaged)"), s.Picture, 3);
        sheet.Heading("OURS: STRESS SCENES");
        foreach ((string name, PixelCanvas picture) in Subjects.Stress()) sheet.Add(name, picture, 2);
        return sheet.Paint();
    }

    static PixelCanvas Creatures(LabResult result)
    {
        var sheet = new Sheet(1200, Paper);
        PixelCanvas? floor = result.Ours.FirstOrDefault(s => s.Name == "floor-clay")?.Picture;
        sheet.Heading("OURS, AT THE GAME'S SIZE AND ENLARGED");
        foreach (Subject s in result.Ours.Where(s => s.Group == "creatures"))
        {
            sheet.Add(s.Name, OnFloor(s.Picture, floor), 1);
            sheet.Add(s.Name, OnFloor(s.Picture, floor), 6);
        }
        sheet.Heading("THE REFERENCES");
        foreach (Subject s in result.References.Where(s => s.Group == "creatures")) sheet.Add(s.Name, OnFloor(s.Picture, floor), 6);
        return sheet.Paint();
    }

    // A thing as it will be seen: standing on our own floor, not on a flat colour.
    static PixelCanvas OnFloor(PixelCanvas thing, PixelCanvas? floor)
    {
        var picture = new PixelCanvas(thing.Width + 8, thing.Height + 8);
        if (floor != null) picture.DrawImage(floor, 0, 0, picture.Width, picture.Height, 0, 0, picture.Width, picture.Height);
        picture.DrawImage(thing, 4, 4);
        return picture;
    }

    static PixelCanvas Interface(LabResult result)
    {
        var sheet = new Sheet(1500, Paper);
        sheet.Heading("OURS, AT THE GAME'S SIZE: A WINDOW OF 320 BY 180, THE INTERFACE'S SCALE 1, SHOWN AT 2");
        foreach (Subject s in result.Ours.Where(s => s.Group == "interface" && s.Kind == "hud")) sheet.Add(s.Name, s.Picture, 2);
        sheet.Heading("OURS, CLOSE UP");
        foreach (Subject s in result.Ours.Where(s => s.Group == "interface" && s.Kind is "hotbar" or "bars")) sheet.Add(s.Name, s.Picture, 3);
        foreach (Subject s in result.Ours.Where(s => s.Group == "interface" && s.Kind == "part")) sheet.Add(s.Name, s.Picture, 6);
        sheet.Heading("THE REFERENCE'S, CLOSE UP (THE PROPORTIONS ONLY ARE OURS TO KEEP)");
        foreach (Subject s in result.References.Where(s => s.Group == "interface")) sheet.Add(s.Name, s.Picture, 3);
        return sheet.Paint();
    }

    static PixelCanvas Cohesive(LabResult result)
    {
        var sheet = new Sheet(1500, Paper);
        sheet.Heading("OURS");
        foreach (Subject s in result.Ours.Where(s => s.Kind == "scene")) sheet.Add(s.Name, s.Picture, 1);
        sheet.Heading("THE REFERENCES");
        foreach (Subject s in result.References.Where(s => s.Kind == "scene")) sheet.Add(s.Name, s.Picture, 1);
        return sheet.Paint();
    }
}
