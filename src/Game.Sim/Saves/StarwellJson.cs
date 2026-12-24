// A Starwell somebody is at, in a save (decision 0125): world.json's `starwell`, there only while its whale has heard them. What has been done there for good is in the tiles. WorldJson.cs puts it into the file; Starwell.Resume puts
// it back.

using System.Text.Json;
using Engine.Platform;
using Game.Sim;
using Game.Worlds;

namespace Game.Saves;

static class StarwellJson
{
    public static void Write(Utf8JsonWriter w, WellState st)
    {
        w.WriteStartObject("starwell");
        w.WriteNumber("homeX", st.HomeX);
        w.WriteNumber("homeY", st.HomeY);
        w.WriteString("act", st.Act.ToString().ToLowerInvariant());
        w.WriteBoolean("given", st.Given);
        ThingsJson.Number(w, "for", st.For);
        ThingsJson.Number(w, "x", st.X);
        ThingsJson.Number(w, "y", st.Y);
        ThingsJson.Number(w, "dirX", st.DirX);
        ThingsJson.Number(w, "dirY", st.DirY);
        ThingsJson.Number(w, "speed", st.Speed);
        ThingsJson.Number(w, "hears", st.Hears);
        w.WriteEndObject();
    }

    public static WellState? Read(JsonFields f)
    {
        f.OnlyKnown("homeX", "homeY", "act", "given", "for", "x", "y", "dirX", "dirY", "speed", "hears");
        if (!f.Has("homeX") || !f.Has("homeY"))
        {
            f.Notes.Lost($"{f.Where} did not say where the well is, and was left out");
            return null;
        }
        int homeX = f.Whole("homeX", 0), homeY = f.Whole("homeY", 0);
        double hx = (homeX + 0.5) * World.TS, hy = (homeY + 0.5) * World.TS, dx = f.Number("dirX", 1), dy = f.Number("dirY", 0), l = Math.Sqrt(dx * dx + dy * dy);
        if (!(l > 0.5 && l < 2)) (dx, dy) = (1, 0);
        const double most = Starwell.Reach * World.TS * 2;
        var st = new WellState
        {
            HomeX = homeX, HomeY = homeY, Act = WakingJson.Named(f, "act", WellAct.Sleeps), Given = f.Flag("given", false), For = Math.Max(0, f.Number("for", 0)),
            X = Math.Clamp(f.Number("x", hx), hx - most, hx + most), Y = Math.Clamp(f.Number("y", hy), hy - most, hy + most), DirX = dx, DirY = dy,
            Speed = Math.Clamp(f.Number("speed", 0), 0, Starwell.Drawn), Hears = Math.Clamp(f.Number("hears", 0), 0, Starwell.HeardFor),
        };
        (st.PreviousX, st.PreviousY) = (st.X, st.Y);
        return st;
    }
}
