// The line the compiler holds: the simulation never references the client, the GPU half of the engine or FNA
// (engine guide §2 rule 8, §3). The project file is what holds it, so the project file is what is checked. And
// what the compiler does not hold: no layer of the simulation names one above it, read from the source; and
// nothing static changes after start-up (§2), by reflection over the four assemblies for statics that can be
// set, and from the source, every file of it, for tables changed in place.

using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using Engine.Testing;

namespace Tests.Game;

public static class LayersTests
{
    [Test]
    public static void TheSimulationReferencesTheCoreEngineOnly()
    {
        string project = File.ReadAllText(Repo.PathOf("src", "Game.Sim", "Game.Sim.csproj"));
        string[] references = [.. project.Split('\n').Where(line => line.Contains("Reference Include", StringComparison.Ordinal)).Select(line => line.Trim())];
        Check.Equal(1, references.Length, "Game.Sim has exactly one reference.");
        Check.That(references[0].Contains("Engine.Core.csproj", StringComparison.Ordinal), "Game.Sim's one reference is Engine.Core.");
    }

    [Test]
    public static void TheCoreEngineReferencesNothingOfOurs()
    {
        string project = File.ReadAllText(Repo.PathOf("src", "Engine.Core", "Engine.Core.csproj"));
        Check.That(!project.Contains("ProjectReference", StringComparison.Ordinal), "Engine.Core uses .NET and StbTrueTypeSharp's source files only.");
        Check.That(!project.Contains("PackageReference", StringComparison.Ordinal), "No project uses a NuGet package.");
    }

    // The game's and the engine's own assemblies, and the folder of src each is built from (Game.Client's is
    // called sandbox, as the game is until it has a name).
    static readonly (Assembly Assembly, string Folder)[] Ours =
    [
        (typeof(global::Engine.Platform.JsonNotes).Assembly, "Engine.Core"),
        (typeof(global::Engine.Input.InputState).Assembly, "Engine.Fna"),
        (typeof(global::Game.Sim.GameSession).Assembly, "Game.Sim"),
        (typeof(global::Game.Ui.Interface).Assembly, "Game.Client"),
    ];

    const BindingFlags Statics = BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly;

    // Methods by which a table changes itself; a type with one of them, but an array, can grow or be changed by
    // whatever it is handed to.
    const string Changing = "Add|AddRange|Clear|Remove|RemoveAt|RemoveAll|RemoveRange|RemoveWhere|TryAdd|TryRemove|GetOrAdd|AddOrUpdate|" +
        "Insert|InsertRange|Sort|Reverse|Push|Pop|TryPop|Enqueue|Dequeue|TryDequeue|Append|AppendLine|AppendFormat|UnionWith|ExceptWith|" +
        "IntersectWith|SymmetricExceptWith|Next|NextDouble|NextInt64|NextBytes|Shuffle|Fill|Set|SetValue|Initialize|AsSpan|AsMemory|" +
        "EnsureCapacity|TrimExcess";

    [Test]
    public static void NothingStaticChangesAfterStartUp()
    {
        // Guide §2: a static holds tables and nothing that changes. First, by reflection over the four assemblies:
        // every static field is readonly or a constant, and no static property has a setter. The compiler's own
        // types, and the StbTrueTypeSharp sources compiled into Engine.Core (a submodule, never edited), are not
        // ours to hold to it.
        HashSet<string> submodule = SubmoduleNamespaces();
        Check.That(submodule.Count > 0, "The submodule's namespaces are found, so that only they are passed over.");
        var problems = new List<string>();
        var tables = new List<(Type Type, string Name, Type Of, string Folder)>();
        foreach (var (assembly, folder) in Ours)
            foreach (Type type in assembly.GetTypes())
            {
                string space = type.Namespace ?? "";
                if (IsCompilers(type) || submodule.Any(n => space == n || space.StartsWith(n + ".", StringComparison.Ordinal))) continue;
                foreach (FieldInfo f in type.GetFields(Statics))
                {
                    if (!f.IsInitOnly && !f.IsLiteral) problems.Add($"{type.FullName}.{f.Name} is a static field that can be set again");
                    else if (f.IsInitOnly && !f.IsDefined(typeof(CompilerGeneratedAttribute), false) && CanChange(f.FieldType))
                        tables.Add((type, f.Name, f.FieldType, folder));
                }
                foreach (PropertyInfo p in type.GetProperties(Statics))
                {
                    if (p.SetMethod != null) problems.Add($"{type.FullName}.{p.Name} is a static property that can be set");
                    else if (type.GetField($"<{p.Name}>k__BackingField", Statics) is { IsInitOnly: true } && CanChange(p.PropertyType))
                        tables.Add((type, p.Name, p.PropertyType, folder));
                }
            }

        // Then the tables: what a readonly static holds that could be changed in place. Every file is read, its
        // static constructors and the statics' first values taken out (that is start-up), for a table written
        // into (by an index or a member), changed by a method of its own or by Array's, handed on by ref, or
        // taken as a span. A table that can grow (a collection that is not an array, a builder) is not handed
        // on at all, as the chat's widths once were to the lettering that filled them: one that is passed to be
        // read has a type that cannot grow. An array handed to a method is taken to be read.
        string[] files =
            [.. Ours.SelectMany(our => Directory.EnumerateFiles(Repo.PathOf("src", our.Folder), "*.cs", SearchOption.AllDirectories))];
        var afterStart = files.ToDictionary(file => file, file => WithoutStartUp(CodeOf(file)));
        const string Write = @"\s*(?:\?\?=|[-+*/%|&^]?=(?![=>])|\+\+|--)";
        const string Reach = @"(?:\s*\.\s*\w+|\s*\[[^\]\n]*\])";
        foreach (var (type, name, of, folder) in tables)
        {
            Type outer = type;
            while (outer.DeclaringType != null) outer = outer.DeclaringType;
            string declarer = Regex.Replace(type.Name, @"`\d+$", ""), owner = Regex.Replace(outer.Name, @"`\d+$", "");
            bool grows = !of.IsValueType && !of.IsArray &&
                of.GetMethods(BindingFlags.Public | BindingFlags.Instance).Any(m => Regex.IsMatch(m.Name, $"^(?:{Changing})$"));
            // In the files of the type it is in, the table is named alone or with its type's name; anywhere else,
            // with its type's name.
            string ownFolder = Repo.PathOf("src", folder) + Path.DirectorySeparatorChar;
            Regex[] Ways(string at)
            {
                var list = new List<string>
                {
                    at + Reach + "+" + Write,
                    @"(?:\+\+|--)\s*" + at + Reach + "+",
                    at + Reach + @"*\s*\.\s*(?:" + Changing + @")\s*\(",
                    @"\bArray\s*\.\s*(?:Fill|Clear|Sort|Reverse|Resize|Initialize)\s*(?:<[^>\n]*>)?\s*\(\s*(?:ref\s+)?" + at,
                    @"\bArray\s*\.\s*(?:Copy|ConstrainedCopy)\s*\([^,\n]+,\s*(?:[^,\n]+,\s*)?" + at + @"\s*[,)]",
                    @"\b(?:ref|out)\s+" + at,
                    @"\bSpan\s*<[^>\n]+>\s+\w+\s*=\s*" + at,
                };
                if (grows) list.Add(@"(?<!\bin\s+|\bnameof\s*\(\s*)" + at + @"(?!\s*(?:\?\s*)?[.\[])");
                return [.. list.Select(w => new Regex(w))];
            }
            Regex[] inOwn = Ways(@"(?:(?<![\w.])|\b" + declarer + @"\s*\.\s*)" + name + @"\b");
            Regex[] elsewhere = Ways(@"\b" + declarer + @"\s*\.\s*" + name + @"\b");
            string[] says = ["writes into it", "writes into it", "changes it by a method of its own", "changes it through Array", "copies into it",
                "hands it on to be changed", "takes a span of it, to change", "hands it on, though it can grow"];
            foreach (var (file, code) in afterStart)
            {
                if (!code.Contains(name, StringComparison.Ordinal)) continue;
                bool own = Path.GetFileName(file).Split('.')[0] == owner && file.StartsWith(ownFolder, StringComparison.Ordinal);
                Regex[] ways = own ? inOwn : elsewhere;
                for (int w = 0; w < ways.Length; w++)
                    foreach (Match m in ways[w].Matches(code))
                    {
                        int line = code[..m.Index].Count(c => c == '\n') + 1;
                        problems.Add($"{Path.GetFileName(file)}:{line} {says[w]}, the static table {declarer}.{name}");
                    }
            }
        }
        Check.That(tables.Count > 20, $"The tables are found ({tables.Count}).");
        Check.That(problems.Count == 0, "Nothing static changes after start-up: " + string.Join("; ", problems));
    }

    // The compiler's own types: closures, iterators, the data of collection expressions, and what is in them.
    static bool IsCompilers(Type type)
    {
        for (Type? t = type; t != null; t = t.DeclaringType)
            if (t.IsDefined(typeof(CompilerGeneratedAttribute), false) || t.Name.Contains('<', StringComparison.Ordinal)) return true;
        return false;
    }

    // What a readonly static may hold that could still be changed in place: anything but a number, an enum, a
    // string or a delegate. (A value is written into only through what it holds by reference, as a record
    // struct's array.)
    static bool CanChange(Type type) => !type.IsPrimitive && !type.IsEnum && type != typeof(string) && !typeof(Delegate).IsAssignableFrom(type);

    // The namespaces of the StbTrueTypeSharp sources that Engine.Core compiles in.
    static HashSet<string> SubmoduleNamespaces() =>
    [
        .. Directory.EnumerateFiles(Repo.PathOf("lib", "StbTrueTypeSharp", "src"), "*.cs", SearchOption.AllDirectories)
            .SelectMany(File.ReadLines)
            .Select(line => Regex.Match(line, @"^\s*namespace\s+([\w.]+)"))
            .Where(m => m.Success).Select(m => m.Groups[1].Value),
    ];

    // The code with what runs at start-up taken out: the body of every static constructor, and every static's
    // first value (a readonly field's or a property's with no setter).
    static string WithoutStartUp(string code)
    {
        // What is taken out leaves its lines behind, empty, so that a line found is the file's own.
        string Out(int from, int to) => code[..from] + new string('\n', code[from..to].Count(c => c == '\n')) + code[to..];
        var constructor = new Regex(@"\bstatic\s+\w+\s*\(\s*\)\s*\{");
        for (Match m = constructor.Match(code); m.Success; m = constructor.Match(code, m.Index))
            code = Out(m.Index, EndOf(code, m.Index + m.Length, block: true));
        var first = new Regex(@"\bstatic\s+readonly\b[^;={}]*=(?![=>])|\bstatic\b[^;={}()]*\{\s*get;\s*\}\s*=");
        for (Match m = first.Match(code); m.Success; m = first.Match(code, m.Index))
            code = Out(m.Index, EndOf(code, m.Index + m.Length, block: false));
        return code;
    }

    // Where what begins at a place ends: past the brace that closes a block begun just before it, or past the
    // semicolon that ends a statement, going over the brackets, strings and characters in it. A bracket closed
    // that was not opened in it ends a statement there, so that nothing after it is taken out.
    static int EndOf(string code, int i, bool block)
    {
        int depth = block ? 1 : 0;
        for (; i < code.Length; i++)
        {
            char c = code[i];
            if (c is '"' or '\'')
            {
                for (i++; i < code.Length && code[i] != c && code[i] != '\n'; i++)
                    if (code[i] == '\\') i++;
            }
            else if (c is '(' or '[' or '{') depth++;
            else if (c is ')' or ']' or '}')
            {
                if (--depth == 0 && block) return i + 1;
                if (depth < 0) return i;
            }
            else if (c == ';' && depth == 0 && !block) return i + 1;
        }
        return code.Length;
    }

    [Test]
    public static void NoPackageSourceIsConfigured()
    {
        string config = File.ReadAllText(Repo.PathOf("nuget.config"));
        Check.That(config.Contains("<clear />", StringComparison.Ordinal), "nuget.config clears the package sources.");
        Check.That(!config.Contains("<add ", StringComparison.Ordinal), "nuget.config adds no package source, so the build cannot reach the network.");
    }

    [Test]
    public static void NoProjectUsesAPackage()
    {
        foreach (string file in Directory.EnumerateFiles(Repo.PathOf("src"), "*.csproj", SearchOption.AllDirectories).Append(Repo.PathOf("tests", "Tests.csproj")))
            Check.That(!File.ReadAllText(file).Contains("PackageReference", StringComparison.Ordinal), $"{Path.GetFileName(file)} uses no NuGet package.");
    }

    // Inside Game.Sim the layers are folders, and a lower one never names a higher one (engine guide §8.1):
    // Content knows nothing of the world, the world nothing of generation or of the simulation.
    static readonly string[] SimLayers = ["Content", "Worlds", "Gen", "Sim", "Saves"];

    [Test]
    public static void LowerLayersOfTheSimulationNeverCallUp()
    {
        for (int lower = 0; lower < SimLayers.Length; lower++)
        {
            string folder = Repo.PathOf("src", "Game.Sim", SimLayers[lower]);
            if (!Directory.Exists(folder)) continue;
            foreach (string file in Directory.EnumerateFiles(folder, "*.cs", SearchOption.AllDirectories))
            {
                string code = CodeOf(file);
                for (int higher = lower + 1; higher < SimLayers.Length; higher++)
                    Check.That(!code.Contains($"Game.{SimLayers[higher]}", StringComparison.Ordinal),
                        $"{Path.GetFileName(file)} is in {SimLayers[lower]} and must not name Game.{SimLayers[higher]}, which is above it.");
            }
        }
    }

    [Test]
    public static void TheSimulationNamesNothingOfTheClient()
    {
        string[] above = ["Game.Art", "Game.Rendering", "Game.Ui", "Game.Audio", "Game.Input", "Game.Client", "Microsoft.Xna"];
        foreach (string file in Directory.EnumerateFiles(Repo.PathOf("src", "Game.Sim"), "*.cs", SearchOption.AllDirectories))
        {
            string code = CodeOf(file);
            foreach (string name in above)
                Check.That(!code.Contains(name, StringComparison.Ordinal), $"{Path.GetFileName(file)} is in the simulation and must not name {name}.");
        }
    }

    // A file's code without its comments: a comment may say where the rest of a thing is, in any layer.
    public static string CodeOf(string file) => string.Join('\n', File.ReadLines(file).Select(line =>
    {
        int comment = line.IndexOf("//", StringComparison.Ordinal);
        return comment < 0 ? line : line[..comment];
    }));
}
