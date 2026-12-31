// What the game does before anybody has to wait for it (decision 0252; the owner, 31 December 2026: "Moving from one area to another (e.g., cave to meadow, or cave to slime with chest room) - sometimes cause a like 1 frame drop?"). Whatever is met for the first time wants something made: the sheet its ground is
// painted from, the table its water moves by, its pictures; and .NET turns each method into the machine's own code only as it is first called, some hundred of them with the first pond or the first bird. All of it in the frame it was met in was the frame that was dropped.
//
// So a thread of its own, behind all others, goes through it as the game starts, while the title is up: first what is worked out, then all the code there is. It calls nothing of the game's and changes nothing, so it can be in nobody's way; whoever wants something it is just making waits for that alone. A build made
// for players has most of its code compiled already (tools/package.sh), and then it is soon through.

using System.Reflection;
using System.Runtime.CompilerServices;
using Game.Art;
using Game.Art.Terrain;
using Game.Rendering;

namespace Game.Client;

public static class Rehearsal
{
    /// <summary>Begins it, for the pictures of a window, and gives back the thread it is on: nobody has to wait for that.</summary>
    public static Thread Begin(ArtLibrary art)
    {
        var thread = new Thread(() =>
        {
            WorkOut(art);
            Compile(Mine);
        }) { IsBackground = true, Priority = ThreadPriority.Lowest, Name = "rehearsal" };
        thread.Start();
        return thread;
    }

    /// <summary>What is worked out once and kept: the sheets the grounds and rocks are painted from, the tables of the waters, the pictures of the great places.</summary>
    public static void WorkOut(ArtLibrary art)
    {
        TerrainLooks.MakeReady();
        foreach (Type table in (ReadOnlySpan<Type>)[typeof(DeepWater), typeof(OpenWater), typeof(DrownedWater), typeof(OpenSea), typeof(BirdArt), typeof(GullArt)]) RuntimeHelpers.RunClassConstructor(table.TypeHandle);
        art.MakeReady();
    }

    // What is drawn and played first, and FNA's last: most of that is called before anything is seen.
    static readonly Assembly[] Mine =
    [
        typeof(Rehearsal).Assembly, typeof(Sim.GameSession).Assembly, typeof(Engine.Num).Assembly, typeof(Engine.Graphics.Renderer2D).Assembly, typeof(Microsoft.Xna.Framework.Game).Assembly,
    ];

    /// <summary>Has every method of these assemblies compiled that is no template and is not somebody else's. It gives back how many.</summary>
    public static int Compile(params Assembly[] assemblies)
    {
        int many = 0;
        foreach (Assembly assembly in assemblies)
            foreach (Type type in assembly.GetTypes())
            {
                if (type.ContainsGenericParameters || type.IsInterface) continue;
                const BindingFlags all = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
                foreach (MethodInfo method in type.GetMethods(all)) Prepare(method);
                foreach (ConstructorInfo made in type.GetConstructors(all)) Prepare(made);
            }
        return many;

        void Prepare(MethodBase method)
        {
            if (method.IsAbstract || method.ContainsGenericParameters || (method.Attributes & MethodAttributes.PinvokeImpl) != 0 || (method.MethodImplementationFlags & (MethodImplAttributes.InternalCall | MethodImplAttributes.Runtime)) != 0) return;
            try
            {
                RuntimeHelpers.PrepareMethod(method.MethodHandle);
                many++;
            }
            catch (Exception e) when (e is not OutOfMemoryException)
            {
                // One that cannot be compiled ahead is compiled when it is called, or never.
            }
        }
    }
}
