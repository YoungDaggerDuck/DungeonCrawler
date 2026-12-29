// Words over the heads of those out in the world (Scene.cs is the hub; decision 0215), as whoever waits at the water has them (Scene.Waiting.cs): a bubble that comes up with a hop, a letter at a time for the ear alone, out of the way of the player's own head, and thinner while the player stands under it.

using Engine;
using Game.Art;
using Game.Content;
using Game.Sim;
using Game.Worlds;

namespace Game.Rendering;

public sealed partial class Scene
{
    /// <summary>True for a place in the world too far off to be shown at all, however wide the window is; and for one that is out of the window, so far or by so much more.</summary>
    bool FarOff(double x, double y) => Math.Abs(x - PlayerX) > Rings.Ready * World.TS || Math.Abs(y - PlayerY) > Rings.Ready * World.TS;
    bool NotSeen(double x, double y, double by = 0) => Math.Abs(x - PlayerX) > seenX + by || Math.Abs(y - PlayerY) > seenY + by;

    // Puffs that rise off a place in the world, as they do in the Blushgrove (Scene.Grove.Air.cs): one after the other, growing, and gone: how high, so many, over so broad a place, so fast, and how thick.
    void SteamAt(double x, double y, double up, int salt, int many, double wide, double rises, double thick, double clock)
    {
        if (NotSeen(x, y, 40 + Math.Max(wide, up))) return;
        GroveArt own = art.Grove;
        for (int k = 0; k < many; k++)
        {
            double u = (clock * rises + Own(k, 1, salt)) % 1, a = x + (Own(k, 2, salt) - 0.5) * wide + 5 * Math.Sin(u * 5 + k) * u, b = y - up * u, r = 2.5 + (4 + wide * 0.09) * u;
            int size = 0;
            while (size < GroveArt.PuffSizes.Length - 1 && GroveArt.PuffSizes[size] < r) size++;
            Temple.Soft.Add(new TempleView.Laid(own.Puffs[size, k % 3], a, b, thick * Math.Pow(Math.Sin(Math.PI * u), 0.8)));
        }
    }

    /// <summary>
    /// What somebody says, over their head: they stand at a place, `top` art pixels high, with a voice of their own. It says whether their mouth is open just now.
    /// </summary>
    bool AddSpeech(Speech speech, double x, double y, double top, double voice, double clock, double passed)
    {
        double t = clock - speech.Since, left = TavernTalk.Lasts(speech.Words) - t;
        if (speech.Words.Length == 0 || t < 0 || left <= 0 || art.Letters is not { } letters) return false;
        if (speech.Leans == 9) speech.Leans = Math.Abs(PlayerX - x) < 7 ? 0 : PlayerX > x ? -1 : 1;
        Picture bubble = art.Bubble.Of(letters, speech.Words, false, speech.Leans);
        double bx = Math.Round(x) - bubble.OriginX, up = Math.Round(y - top - 2 + 3 * Math.Pow(Math.Clamp(1 - t / 0.12, 0, 1), 2)) - bubble.OriginY;
        if (PlayerX + 9 > bx && PlayerX - 9 < bx + bubble.Width && up + bubble.Height - (Math.Round(PlayerY) - 33) is > 0 and <= 12 and var low) up -= low;
        bool under = PlayerX + 9 > bx && PlayerX - 9 < bx + bubble.Width && PlayerY + 4 > up && PlayerY - 32 < up + bubble.Height;
        speech.Shown = Math.Clamp(speech.Shown + (under ? -4 : 4) * passed, 0.35, 1);
        Marks.Add(new Mark { Picture = bubble.Colour, X = bx, Y = up, Strength = Math.Clamp(Math.Min(t / 0.08, left / 0.12), 0, 1) * speech.Shown, Words = true });
        int to = (int)(t / 0.06), from = t < passed ? -1 : (int)((t - passed) / 0.06);
        for (int k = Math.Max(0, from + 1); k <= to && k < speech.Words.Length; k++)
            if (Vowel(speech.Words[k]) && (k == 0 || !Vowel(speech.Words[k - 1]))) Said.Add((Cues.TavernVoice, x, y, 0.55, voice));
        return to >= 0 && to < speech.Words.Length && Vowel(speech.Words[to]);
    }
}
