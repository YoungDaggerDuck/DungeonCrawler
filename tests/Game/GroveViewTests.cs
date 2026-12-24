// The Blushgrove in the real window (decision 0137), to be looked at: each of its places by day, of an evening with every lantern lit, and once the old cherry is awake. build/shots/blushgrove/window/, a picture each.

using Engine.Graphics;
using Engine.Testing;
using Game.Art;
using Game.Content;
using Game.Gen;
using Game.Sim;
using Game.Worlds;

namespace Tests.Game;

public static class GroveViewTests
{
    const int TS = World.TS;

    // Where one stands to look at each, in pixels from the place's corner.
    static readonly (string Name, double X, double Y)[] Places =
    [
        ("gate", 640, 640), ("tree", 592, 452), ("house", 224, 262), ("yard", 224, 430), ("tea", 170, 520), ("pond", 904, 470), ("spring", 960, 250), ("source", 728, 70), ("shrine", 430, 142), ("bells", 888, 690), ("behind", 556, 330),
    ];

    [GpuTest]
    public static void EveryPlaceByDayAndOfAnEvening(Renderer2D renderer)
    {
        var art = new ArtLibrary();
        var h = new Hands(NewGame.Start(1), art);
        using var window = new WindowShots(renderer, art, h, Repo.PathOf("build", "shots", "blushgrove", "window"));
        h.Say("/go blushgrove").For(1.5);
        GameSession session = h.Session;
        session.Spawning.Quiet = true;
        // From where /go stands them, on the way to it, a step in at its gate.
        var plan = new Plan(1);
        Laid laid = plan.Landmarks.Everywhere().Single(l => l.Kind == plan.Structures.IndexOf("blushgrove"));
        h.Player.StandAt((laid.X + 37.5) * TS, (laid.Y + 48.5) * TS);
        h.For(0.5);
        Check.That(session.Blushgrove.State != null, "Inside the gate they are in the grove.");
        GroveState st = session.Blushgrove.State!;
        double left = st.X * TS, top = st.Y * TS;
        void Look(string kind)
        {
            foreach ((string name, double x, double y) in Places)
            {
                h.Player.StandAt(left + x, top + y);
                h.RestPointer().For(1.2);
                window.Save($"{name}-{kind}", pointer: false);
            }
        }
        Look("day");
        World world = session.World;
        void Set((int X, int Y) at, ushort kind) => world.SetTile(TileLayer.Object, st.X + at.X, st.Y + at.Y, kind, world.GetState(TileLayer.Object, st.X + at.X, st.Y + at.Y));
        foreach ((int X, int Y) at in BlushgrovePlan.Lanterns) Set(at, Tiles.GroveLanternLit);
        foreach ((int X, int Y) at in BlushgrovePlan.Poles) Set(at, Tiles.GrovePoleLit);
        Set(BlushgrovePlan.Altar, Tiles.GroveAltarLit);
        (st.Evening, st.Dusk, st.DayFor, st.Papers, st.Boats, st.BoatsFor, st.Told) = (true, 1, 0, true, true, 30, true);
        h.For(3);
        Look("evening");
        Set(BlushgrovePlan.Old, Tiles.OldCherryAwake);
        (st.WakesFor, st.Gave) = (10, 31);
        h.For(2);
        Look("awake");
    }
}
