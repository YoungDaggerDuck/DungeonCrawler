// The singing stones as a frame shows them (decision 0224; Scene.cs is the hub; Game.Sim's Chimes says what happens): the crystal whose note it is lights up, and a ring of its colour goes out over the floor from it; as the great one hums, a spark goes over from its heart to whichever answers; what has been rung aright stays lit; and in the end the light goes round and round and the great
// one springs open.

using Engine;
using Engine.Graphics;
using Game.Art;
using Game.Content;
using Game.Sim;
using Game.Worlds;

namespace Game.Rendering;

public sealed partial class Scene
{
    static readonly Rgba HeartLight = new(255, 206, 120);

    // For each of the five: where it stands, when it last rang, and how brightly.
    readonly (double X, double Y, double At, double Loud)[] chimed = new (double, double, double, double)[Chimes.Notes];

    // The rings on the floor: from where, since when, of which note, and how far they go.
    readonly List<(double X, double Y, double At, int Note, double Far)> chimeRings = [];

    // A spark on its way from the great one's heart to one of them: since when, and to which. And since when the great one has trembled, jarred, or answered.
    (double At, int Note) chimeSpark = (-9, 0);
    double chimeTrembles = -99, chimeJars = -99, chimeAnswers = -99;

    void AttachChimes(GameSession session)
    {
        for (int k = 0; k < chimed.Length; k++) chimed[k].At = -99;
        session.Chimes.Told += (moment, x, y, number) =>
        {
            double now = session.Clock;
            Dust dust = Temple.Dust;
            switch (moment)
            {
                case ChimeMoment.Hums or ChimeMoment.Rings:
                    chimed[number] = (x, y, now, moment == ChimeMoment.Hums ? 0.85 : 1);
                    chimeRings.Add((x, y - 3, now, number, moment == ChimeMoment.Hums ? 34 : 46));
                    if (moment == ChimeMoment.Hums) chimeSpark = (now, number);
                    Rgba[] tones = [Tiles.ChimeLights[number], Rgba.White, Tiles.ChimeLights[number]];
                    for (int k = 0; k < 7; k++) Sparkle(x, y - 14, 9, 12, tones, 0.7);
                    break;
                case ChimeMoment.Wrong:
                    chimeJars = now;
                    dust.Burst(x, y - 8, 22, 70, 60, 0.6, FloorSmoke, 1, 5);
                    (gulpShakes, gulpShakesBy) = (now, 1.6);
                    break;
                case ChimeMoment.Answers:
                    chimeAnswers = now;
                    for (int k = 0; k < 22; k++) Sparkle(x, y - 24, 20, 26, CoinLights, 1.2);
                    bursts.Add((x, y - 20, now, 8, 1.1, HeartLight));
                    break;
                case ChimeMoment.Trembles: chimeTrembles = now; break;
                case ChimeMoment.Opens:
                    for (int k = 0; k < 70; k++)
                    {
                        (double sin, double cos) = Math.SinCos(k * 2.399);
                        dust.Burst(x + cos * (2 + k % 14), y - 24 + sin * 10, 1, 120, 120, 1.0, k % 3 == 0 ? CoinLights : [Hues.Lights[number], Rgba.White, Hues.Lights[number]], 1 + k % 2, 5, shines: true);
                    }
                    bursts.Add((x, y - 20, now, 15, 1.6, HeartLight));
                    bursts.Add((x, y - 20, now, 22, 2.4, Hues.Lights[number]));
                    for (int k = 0; k < Chimes.Notes; k++) chimeRings.Add((x, y - 3, now + 0.09 * k, k, 120));
                    (gulpShakes, gulpShakesBy) = (now, 3.0);
                    break;
            }
        };
    }

    void AddChimes(GameSession session, double clock)
    {
        for (int k = chimeRings.Count - 1; k >= 0; k--)
        {
            (double x, double y, double at, int note, double far) = chimeRings[k];
            double u = (clock - at) / (0.35 + far / 110);
            if (u >= 1) chimeRings.RemoveAt(k);
            else if (u > 0 && !FarOff(x, y)) AddChimeRing(session.World, x, y, 6 + (far - 6) * (1 - (1 - u) * (1 - u)), Tiles.ChimeLights[note], 0.85 * (1 - u));
        }
        ChimeState? state = session.Chimes.State;
        for (int k = 0; k < chimed.Length; k++)
        {
            (double x, double y, double at, double loud) = chimed[k];
            double since = clock - at, lit = since < 0 ? 0 : loud * Math.Exp(-since * 2.3);
            // What has been rung aright stays lit until the rest is.
            if (state is { Act: ChimeAct.Listens or ChimeAct.Answers } st)
                for (int n = 0; n < (st.Act == ChimeAct.Answers ? st.Long - 1 : st.Got) && n < st.Song.Length; n++)
                    if (st.Song[n] == k) lit = Math.Max(lit, 0.42 + 0.06 * Math.Sin(clock * 5 + k));
            // As it is about to open they light up one after another, faster and faster.
            double trembles = clock - chimeTrembles;
            if (trembles is >= 0 and < Chimes.OpensFor && (int)(trembles * (4 + 7 * trembles)) % Chimes.Notes == k) lit = 1;
            if (lit < 0.04 || since > 90 || FarOff(x, y)) continue;
            Rgba tone = Tiles.ChimeLights[k];
            Shines_(x, y - 8, 3.2 + 3.4 * lit, tone, 0.95 * lit);
            ushort tile = (ushort)(Tiles.ChimeFirst + k);
            int tx = Num.FloorToInt(x / World.TS), ty = Num.FloorToInt((y - 2) / World.TS);
            if (session.World.GetTile(TileLayer.Object, tx, ty) != tile) continue;
            Picture picture = art.Object(tile, 0);
            PixelCanvas bright = art.Tinted(picture.Colour, Rgba.White, 0.35);
            Movers.Add(new Mover { Picture = bright, Glow = bright, Dims = 1 - lit, OriginX = picture.OriginX, OriginY = picture.OriginY, X = (tx + 0.5) * World.TS, Y = (ty + 1) * World.TS, Depth = (ty + 1) * World.TS + 0.2, Order = 2, Id = 7_640_000 + k });
        }
        if (state is not { } great) return;
        double gx = (great.X + 0.5) * World.TS, gy = (great.Y + 1) * World.TS;
        if (FarOff(gx, gy)) return;
        // Its heart beats; it is brighter for every time it has heard its song.
        double beats = 0.5 + 0.5 * Math.Sin(clock * (2.2 + great.Round)), jars = clock - chimeJars, answers = clock - chimeAnswers, trembling = clock - chimeTrembles;
        double heart = (0.45 + 0.18 * great.Round + 0.16 * beats) * (jars is >= 0 and < 1 ? 0.25 : 1) + (answers is >= 0 and < 1 ? 0.5 * (1 - answers) : 0) + (trembling is >= 0 and < 3 ? 0.4 : 0);
        Shines_(gx, gy - 24, 4.4 + 1.2 * great.Round, HeartLight, Math.Min(1.1, heart));
        if (fishChance.Below(trembling is >= 0 and < 3 ? 1 : 9) == 0) Sparkle(gx, gy - 24, 13, 20, CoinLights, 0.9);
        // A spark from its heart to whichever answers, over the floor.
        double flown = (clock - chimeSpark.At + 0.02) / 0.22;
        if (flown is >= 0 and < 1.6)
        {
            (double tx, double ty, _, _) = chimed[chimeSpark.Note];
            for (int k = 0; k < 16; k++)
            {
                double u = flown - k * 0.045;
                if (u is < 0 or > 1) continue;
                double x = Num.Lerp(gx, tx, u), y = Num.Lerp(gy - 24, ty - 12, u) - 26 * u * (1 - u);
                Temple.Lights.Add(new TempleView.Point(Math.Round(x), Math.Round(y), k < 3 ? Rgba.White : Tiles.ChimeLights[chimeSpark.Note], 0.95 * (1 - k / 16.0), k < 5 ? 2 : 1));
            }
        }
    }

    // A ring on the floor, not over rock: finer the further it has gone.
    void AddChimeRing(World world, double x, double y, double far, Rgba tone, double much)
    {
        int points = (int)(far * 3.6);
        for (int k = 0; k < points; k++)
        {
            (double sin, double cos) = Math.SinCos(k * Math.Tau / points);
            double px = Math.Round(x + cos * far), py = Math.Round(y + sin * far * 0.72);
            if (world.GetTile(TileLayer.Wall, Num.FloorToInt(px / World.TS), Num.FloorToInt(py / World.TS)) != Tiles.None) continue;
            Temple.Lights.Add(new TempleView.Point(px, py, tone, much));
        }
    }
}
