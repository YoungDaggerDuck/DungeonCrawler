// The singing stones in a save (Sim/Chimes, decision 0224): `chimes` in world.json, while somebody is near a geode whose great crystal is shut.

using System.Text.Json;
using Engine.Platform;
using Game.Sim;

namespace Game.Saves;

static class ChimesJson
{
    public static void Write(Utf8JsonWriter w, ChimeState? state)
    {
        if (state is not { } st) return;
        w.WriteStartObject("chimes");
        w.WriteNumber("x", st.X);
        w.WriteNumber("y", st.Y);
        w.WriteString("song", string.Concat(st.Song));
        w.WriteString("act", st.Act.ToString());
        ThingsJson.Number(w, "for", st.For);
        w.WriteNumber("round", st.Round);
        w.WriteNumber("got", st.Got);
        w.WriteNumber("hummed", st.Hummed);
        w.WriteEndObject();
    }

    public static ChimeState? Read(JsonFields f)
    {
        f.OnlyKnown("x", "y", "song", "act", "for", "round", "got", "hummed");
        int[] song = [.. f.Text("song", "").Select(static c => c - '0')];
        // (One whose song is none is not there: it draws a new one.)
        if (song.Length != Chimes.First + Chimes.Rounds - 1 || Array.Exists(song, static n => n is < 0 or >= Chimes.Notes)) return null;
        int round = Math.Clamp(f.Whole("round", 0), 0, Chimes.Rounds);
        return new ChimeState
        {
            X = f.Whole("x", 0), Y = f.Whole("y", 0), Song = song, Act = Enum.TryParse(f.Text("act", ""), out ChimeAct act) ? act : ChimeAct.Quiet, For = Math.Max(0, f.Number("for", 0)),
            Round = round, Got = Math.Clamp(f.Whole("got", 0), 0, song.Length - 1), Hummed = Math.Clamp(f.Whole("hummed", 0), 0, song.Length),
        };
    }
}
