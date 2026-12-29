// Somebody on their feet out in the world, in a save (Sim/Wild/Walker.cs, decision 0215).

using System.Text.Json;
using Engine.Platform;
using Game.Content;
using Game.Sim;

namespace Game.Saves;

static class WalkerJson
{
    public static void Write(Utf8JsonWriter w, string name, Walker walker)
    {
        w.WriteStartObject(name);
        ThingsJson.Number(w, "x", walker.X);
        ThingsJson.Number(w, "y", walker.Y);
        w.WriteNumber("way", (int)walker.Way);
        if (walker.Walks)
        {
            w.WriteNumber("nextX", walker.NextX);
            w.WriteNumber("nextY", walker.NextY);
        }
        ThingsJson.Number(w, "walked", walker.Walked);
        w.WriteEndObject();
    }

    public static Walker Read(JsonFields f)
    {
        f.OnlyKnown("x", "y", "way", "nextX", "nextY", "walked");
        double x = f.Number("x", 0), y = f.Number("y", 0);
        return new Walker { X = x, Y = y, PreviousX = x, PreviousY = y, Way = (SpotWay)Math.Clamp(f.Whole("way", 0), 0, 3), Walks = f.Has("nextX"), NextX = f.Has("nextX") ? f.Whole("nextX", 0) : 0, NextY = f.Has("nextY") ? f.Whole("nextY", 0) : 0, Walked = f.Number("walked", 0) };
    }
}
