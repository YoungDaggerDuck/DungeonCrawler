// The stones in black water as a frame shows them (decision 0230; Scene.cs is the hub; Game.Sim's Sites.Steps.cs says which have been stepped on): each a column of basalt that stands a little out of the water; under somebody it shakes, then it goes down, and later it comes up again.

using Engine;
using Engine.Graphics;
using Game.Art;
using Game.Content;
using Game.Sim;
using Game.Worlds;

namespace Game.Rendering;

public sealed partial class Scene
{
    static readonly Rgba StepGlow = new(255, 142, 70);

    // Those near the player, by their tiles, looked for again now and then.
    readonly List<(int X, int Y)> stones = [];
    double stonesAt = -9;

    void AttachStones(GameSession session)
    {
        session.Sites.Told += (moment, x, y, _) =>
        {
            Dust dust = Temple.Dust;
            switch (moment)
            {
                case SiteMoment.StoneShakes: dust.Burst(x, y - 2, 5, 26, 26, 0.35, WaterDrops, 1, 3, shines: false); break;
                case SiteMoment.StoneSinks:
                    dust.Burst(x, y - 6, 12, 34, 60, 0.6, WaterDrops, 1, 4, shines: false);
                    dust.Burst(x, y - 6, 6, 14, 40, 1.0, PaleDust, 1, 5);
                    break;
                case SiteMoment.StoneRises: dust.Burst(x, y - 8, 8, 30, 40, 0.5, WaterDrops, 1, 3, shines: false); break;
                case SiteMoment.WashesOut: dust.Burst(x, y - 8, 40, 100, 110, 0.8, WaterDrops, 1, 6, shines: false); break;
            }
        };
    }

    void AddStones(GameSession session, double clock)
    {
        if (clock > stonesAt + 0.6 || clock < stonesAt)
        {
            stonesAt = clock;
            stones.Clear();
            int px = Num.FloorToInt(PlayerX / World.TS), py = Num.FloorToInt(PlayerY / World.TS);
            for (int y = py - Rings.Seen; y <= py + Rings.Seen; y++)
                for (int x = px - Rings.Seen; x <= px + Rings.Seen; x++) if (session.World.GetTile(TileLayer.Ground, x, y) == Tiles.BasaltStep) stones.Add((x, y));
        }
        for (int k = 0; k < stones.Count; k++)
        {
            (int x, int y) = stones[k];
            double since = -1;
            for (int j = 0; j < session.Sites.Stepped.Count; j++) if (session.Sites.Stepped[j] is var step && step.X == x && step.Y == y) since = step.For;
            // How far under it is, in rows: a breath up and down by itself, shaking under a foot, down, and up again at the last.
            double low = 0.7 * Math.Sin(clock * 1.7 + x * 1.3 + y * 2.1), aside = 0;
            if (since >= 0 && since < Sites.BearsFor) (low, aside) = (1 + 3 * since / Sites.BearsFor, (int)(clock * 26) % 2 == 0 ? 0.6 : -0.6);
            else if (since >= Sites.BearsFor) low = Math.Min(4 + 60 * (since - Sites.BearsFor), 24 * Math.Clamp((Sites.BearsFor + Sites.UpAfter - since) / 0.6, 0, 1) + 0.5);
            if (low > 17) continue;
            Picture look = art.Steps[Hash.Below(x, y, 0x9E73, art.Steps.Length)];
            int under = Math.Max(0, (int)Math.Round(low));
            Movers.Add(new Mover
            {
                Picture = look.Colour, Glow = look.Glow, OriginX = look.OriginX, OriginY = look.OriginY, X = (x + 0.5) * World.TS + aside, Y = (y + 1) * World.TS + 1, H = -under, Sunk = under + 2, Depth = y * World.TS + 1, Order = 0, Id = 7_690_000 + k,
            });
            if (k % 2 == 0) Lights.Add(new MovingLight { X = (x + 0.5) * World.TS, Y = (y + 0.7) * World.TS, Reach = 2.6, Colour = StepGlow, Strength = 0.34 + 0.05 * Math.Sin(clock * 3 + k) });
        }
    }
}
