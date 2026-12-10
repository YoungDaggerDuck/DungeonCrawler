// The art lab's command line (tools/artlab.sh runs it):
//
//   artlab                      measure, score, and write the report and sheets to build/artlab
//   artlab --out folder         write them somewhere else
//   artlab --pin "what changed" pin this run's scores as the next round (docs/art/scores.json)
//
// It exits with 1 if a rule is broken or a group scores worse than it was pinned at.
// Whole screens of the game are measured too if the tests have saved any (build/shots/look/frame-*.png):
// run tools/check.sh first to have them.

using ArtLab;
using Engine.Graphics;

string folder = Subjects.PathOf("build", "artlab");
string? pin = null;
for (int i = 0; i < args.Length; i++)
{
    switch (args[i])
    {
        case "--out" when i + 1 < args.Length: folder = args[++i]; break;
        case "--pin" when i + 1 < args.Length: pin = args[++i]; break;
        default:
            Console.Error.WriteLine($"artlab does not know '{args[i]}'. It takes --out folder and --pin \"what changed\".");
            return 2;
    }
}

var frames = new List<(string, PixelCanvas)>();
string shots = Subjects.PathOf("build", "shots", "look");
if (Directory.Exists(shots))
    foreach (string path in Directory.GetFiles(shots, "frame-*.png").Order())
        frames.Add((Path.GetFileNameWithoutExtension(path), Png.Read(path)));

LabResult result = Lab.Run(Subjects.Ours(frames), Subjects.References());
Pinned? pinned = Pinned.Load();
Report.Write(result, folder, pinned);
Console.Write(Report.Round(result, pinned));
Console.WriteLine($"artlab: wrote the report and the sheets to {folder}");

if (pin != null)
{
    if (!result.RulesKept)
    {
        Console.Error.WriteLine("artlab: a rule is broken, so these scores are not pinned.");
        return 1;
    }
    Pinned now = Pinned.Save(result, pin);
    Console.WriteLine($"artlab: pinned as round {now.Round}.");
    return 0;
}

bool worse = false;
foreach ((string group, double now, double was) in pinned?.Worse(result) ?? [])
{
    Console.Error.WriteLine($"artlab: {group} scores {now:0.00}, worse than the {was:0.00} it was pinned at.");
    worse = true;
}
return result.RulesKept && !worse ? 0 : 1;
