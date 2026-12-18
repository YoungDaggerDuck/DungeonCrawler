// The sheets that set ours beside the owner's own pictures of a meadow (decision 0077; Subjects.Owner.cs makes the
// subjects, Matches.cs compares them). The hub is Lab.Report.cs.
//
//   owner.png    every part cut from the owner's two pictures, a row each: theirs enlarged four times; ours in its
//                setting beside it, under the mean day, with what the matches say; then every design of ours on our
//                own grass, at the game's size and three times. A part with nothing of ours yet says so.
//   meadow.png   a screen of our meadow beside the owner's two screens, each at twice the game's size, and under them
//                the owner's two pictures whole.
//   beside.png   every thing of theirs and ours in its setting, a pair each, three times, with nothing else: the sheet
//                for owner.md, to be looked at in a minute.
//
// These are what the owner looks at: a match is a guide, and the eye decides (docs/art/process.md).

using System.Globalization;
using Engine.Graphics;
using Game.Art;

namespace ArtLab;

public static partial class Report
{
    // Pictures side by side in one, a gap between, their feet on one line.
    static PixelCanvas Strip(IReadOnlyList<PixelCanvas> pictures, int gap = 4)
    {
        int width = pictures.Sum(p => p.Width) + gap * Math.Max(0, pictures.Count - 1), height = pictures.Max(p => p.Height);
        var strip = new PixelCanvas(Math.Max(1, width), height);
        strip.Fill(Paper);
        strip.Blend = BlendMode.SourceOver;
        int x = 0;
        foreach (PixelCanvas picture in pictures)
        {
            strip.DrawImage(picture, x, height - picture.Height);
            x += picture.Width + gap;
        }
        return strip;
    }

    static PixelCanvas Owner(LabResult result)
    {
        var art = new ArtLibrary();
        var sheet = new Sheet(1960, Paper);
        sheet.Heading("THE OWNER'S OWN PICTURES OF A MEADOW, PART BY PART, AND OURS BESIDE EACH: THEIRS, OURS IN ITS SETTING, THEN EVERY DESIGN OF OURS AT THE GAME'S SIZE AND ENLARGED");
        Subject[] parts = [.. result.References.Where(r => r.Group == "owner" && r.Kind is "owner-thing" or "owner-grass" or "owner-water" or "owner-edge")];
        foreach (Subject part in parts)
        {
            if (result.Ours.FirstOrDefault(o => o.Against == part.Name) is not { } ours) continue;
            var said = result.Readings.Where(r => r.Subject == ours)
                .Select(r => string.Create(CultureInfo.InvariantCulture, $"{r.Measure.Name} {N(r.Value)}{(r.Score is { } score ? $" ({score:0.00})" : r.Target is { } theirs && theirs.Low == theirs.High ? $" (theirs {N(theirs.Low)})" : "")}"));
            sheet.Heading($"{part.Name["owner-".Length..]}: {string.Join(", ", said)}".ToUpperInvariant());
            sheet.Add("the owner's", part.Picture, 4);
            if (part.Shape != null) sheet.Add("its shape, drawn by hand", Masked(part.Picture, part.Shape), 4);
            sheet.Add("ours, in its setting, under the mean day", ours.Lit, 4);
            List<PixelCanvas> designs = Subjects.DesignsBeside(part.Name, art);
            if (designs.Count == 0) continue;
            sheet.Add("every design of ours, at the game's size", Strip(designs), 1);
            sheet.Add("and three times", Strip(designs), 3);
        }
        Subject[] waiting = [.. parts.Where(p => p.Kind is "owner-thing" or "owner-grass" or "owner-water" && !result.Ours.Any(o => o.Against == p.Name))];
        if (waiting.Length > 0) sheet.Heading("THE OWNER'S, WITH NOTHING OF OURS BESIDE IT YET");
        foreach (Subject part in waiting) sheet.Add(part.Name["owner-".Length..], part.Picture, 4);
        sheet.Heading("THE OWNER'S EDGES, SHOWN FOR THE WORK TO COME");
        foreach (Subject part in parts.Where(p => p.Kind is "owner-edge")) sheet.Add(part.Name["owner-".Length..], part.Picture, 4);
        return sheet.Paint();
    }

    // Every thing of the owner's beside ours in its setting, a pair to a picture, three times: owner.md's sheet.
    static PixelCanvas Beside(LabResult result)
    {
        var sheet = new Sheet(1960, Paper);
        sheet.Heading("EACH THING OF YOUR PICTURES, YOURS ON THE LEFT AND OURS IN ITS SETTING ON THE RIGHT, THREE TIMES THE GAME'S SIZE");
        foreach (Subject part in result.References.Where(r => r.Group == "owner" && r.Kind is "owner-thing" or "owner-water"))
            if (result.Ours.FirstOrDefault(o => o.Against == part.Name) is { } ours)
                sheet.Add(part.Name["owner-".Length..], Strip([part.Picture, ours.Lit], 2), 3);
        return sheet.Paint();
    }

    // A part with everything outside its thing's shape dimmed, so that the mask drawn by hand can be looked at.
    static PixelCanvas Masked(PixelCanvas part, PixelCanvas shape)
    {
        var shown = new PixelCanvas(part.Width, part.Height);
        for (int y = 0; y < part.Height; y++)
            for (int x = 0; x < part.Width; x++)
            {
                Rgba c = part.GetPixel(x, y);
                shown.SetPixel(x, y, shape.GetPixel(x, y).A > 127 ? c : c.Scaled(90, 90, 110));
            }
        return shown;
    }

    static PixelCanvas Meadow(LabResult result)
    {
        var sheet = new Sheet(1960, Paper);
        Subject? ours = result.Ours.FirstOrDefault(s => s.Group == "owner" && s.Kind == "owner-scene");
        Subject? Theirs(string name) => result.References.FirstOrDefault(r => r.Name == name);
        string Said(Subject subject) => string.Join(", ", result.Readings.Where(r => r.Subject == subject)
            .Select(r => string.Create(CultureInfo.InvariantCulture, $"{r.Measure.Name} {N(r.Value)}{(r.Score is { } score ? $" ({score:0.00})" : "")}")));
        sheet.Heading("A SCREEN OF OUR MEADOW, LIT AS THE GAME LIGHTS IT, BESIDE A SCREEN OF EACH OF THE OWNER'S TWO PICTURES: ALL AT THE GAME'S SIZE, 480 BY 270, SHOWN AT TWO");
        if (ours != null) sheet.Add($"ours: {Said(ours)}", ours.Picture, 2);
        if (Theirs("owner-screen-colour") is { } colour) sheet.Add($"the owner's, for its colouring and its pond: {Said(colour)}", colour.Picture, 2);
        if (Theirs("owner-screen-overall") is { } overall) sheet.Add($"the owner's, for its overall look: {Said(overall)}", overall.Picture, 2);
        sheet.Heading("THE OWNER'S TWO PICTURES WHOLE, AN ART PIXEL TO A PIXEL: THEY SHOW MORE THAN A SCREEN OF PLAY DOES");
        foreach (string whole in new[] { "owner-whole-overall", "owner-whole-colour" })
            if (Theirs(whole) is { } picture) sheet.Add(whole == "owner-whole-overall" ? "for the overall look" : "for the colouring, and the pond", picture.Picture, 1);
        return sheet.Paint();
    }
}
