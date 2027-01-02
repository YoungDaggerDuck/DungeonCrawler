// The hermit in a save (Sim/Hermit, decision 0215): `hermit` in world.json, from when somebody has come near his hollow.

using System.Text.Json;
using Engine.Platform;
using Game.Content;
using Game.Sim;

namespace Game.Saves;

static class HermitJson
{
    public static void Write(Utf8JsonWriter w, HermitState? state)
    {
        if (state is not { } st) return;
        w.WriteStartObject("hermit");
        w.WriteNumber("x", st.X);
        w.WriteNumber("y", st.Y);
        WalkerJson.Write(w, "self", st.Self);
        w.WriteNumber("spot", st.Spot);
        if (st.There) w.WriteBoolean("there", true);
        ThingsJson.Number(w, "stays", st.Stays);
        if (st.Tells > 0) ThingsJson.Number(w, "tells", st.Tells);
        w.WriteNumber("seen", st.Seen);
        if (st.In.Count > 0) w.WriteString("in", string.Join(',', st.In));
        if (st.Boils > 0) ThingsJson.Number(w, "boils", st.Boils);
        if (st.Met) w.WriteBoolean("met", true);
        if (st.ToldOn > 0) w.WriteNumber("toldOn", st.ToldOn);
        if (st.Said > 0) w.WriteNumber("said", st.Said);
        w.WriteEndObject();
    }

    public static HermitState Read(JsonFields f)
    {
        f.OnlyKnown("x", "y", "self", "spot", "there", "stays", "tells", "seen", "in", "boils", "met", "toldOn", "said");
        var st = new HermitState
        {
            X = f.Whole("x", 0), Y = f.Whole("y", 0), Self = WalkerJson.Read(f.Object("self")), Spot = Math.Clamp(f.Whole("spot", 0), 0, HermitPlan.Spots.Length - 1), There = f.Flag("there", false), Stays = f.Number("stays", 0),
            Tells = Math.Max(0, f.Number("tells", 0)), Seen = f.Long("seen", 0), Boils = Math.Max(0, f.Number("boils", 0)), Met = f.Flag("met", false), ToldOn = Math.Max(0, f.Whole("toldOn", 0)), Said = Math.Max(0, f.Whole("said", 0)),
        };
        foreach (string name in f.Text("in", "").Split(',', StringSplitOptions.RemoveEmptyEntries))
            if (st.In.Count < Brews.Holds && Enum.TryParse(name, out MealKind kind) && kind != MealKind.None) st.In.Add(kind);
        return st;
    }
}
