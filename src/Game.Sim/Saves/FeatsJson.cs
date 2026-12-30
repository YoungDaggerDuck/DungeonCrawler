// How far somebody has come with a sword there is only one of (Sim/Feats, decision 0238): `feats` in world.json, once one was struck with. What was under way is not kept, as shots are not.

using System.Text.Json;
using Engine.Platform;
using Game.Content;
using Game.Sim;

namespace Game.Saves;

static class FeatsJson
{
    public static void Write(Utf8JsonWriter w, Feats feats)
    {
        if (feats.With == Items.None) return;
        w.WriteStartObject("feats");
        w.WriteString("with", Items.Of(feats.With).Name);
        if (feats.Count > 0) w.WriteNumber("count", feats.Count);
        w.WriteEndObject();
    }

    public static (ushort With, int Count) Read(JsonFields f)
    {
        f.OnlyKnown("with", "count");
        return Items.Named(f.Text("with", "")) is { Feat: not Feat.None } item ? (item.Id, Math.Clamp(f.Whole("count", 0), 0, 99)) : (Items.None, 0);
    }
}
