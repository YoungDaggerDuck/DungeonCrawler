// The water that waves throw up where they strike (decision 0167; Scene.cs is the hub, Sea/OpenSea.Strikes.cs says when a wave strikes and how hard, Sea/WaterSheet.cs is the water): for each rock in sight that a wave has just struck, and
// for whoever wades, what is thrown up before them, drawn over them, and what is thrown up behind them, which they hide. By the clock and the place alone, as the sea is: nothing of it is kept. And what is heard of it, at the moment it is
// seen: some of the strikes, never so many that they are a noise.

using System.Runtime.InteropServices;
using Engine;
using Engine.Graphics;
using Game.Art;
using Game.Content;
using Game.Worlds;

namespace Game.Rendering;

public sealed partial class Scene
{
    // The pictures it is drawn into, as many as there have ever been at once, taken in turn from the first each frame.
    readonly List<PixelCanvas> sprays = [];
    readonly WaterSheet before = new(), behind = new();

    // The edge of somebody's shins, and how much those stand in a wave's way.
    static readonly SeaEdge[] Shins = OpenSea.ShapeOf(Waterline.Round(5, 3));
    const double ShinsTake = 0.42;

    /// <summary>What has water in the air before it or behind it, this frame: how many rocks, and how many that wade. And how many pictures that took.</summary>
    public (int Rocks, int Waders, int Pictures) Sprayed { get; private set; }

    // The moment it was last asked for; and when a wave was last heard to strike. Between two that are heard there are so many seconds at the least; and one is heard if it strikes hard enough for how far off it is, as far as so many
    // tiles, so that it is those near the player that are heard.
    double sprayed = double.NaN, struck = double.NegativeInfinity;
    const double HeardApart = 1.15, HeardFrom = 0.24, HeardTo = 15;

    void AddSpray(double clock)
    {
        double since = clock - sprayed;
        (Sprayed, sprayed) = ((0, 0, 0), clock);
        if (Sea is not { } sea) return;
        // (Time that stands still, goes back or leaps has nothing to be heard.)
        bool hears = since is > 0 and < 0.25;
        if (clock < struck) struck = double.NegativeInfinity;
        const int px = SeaChunk.Px;
        double reachX = seenX + WaterSheet.Aside, reachY = seenY + WaterSheet.Up;
        // (A rock's edge may reach two tiles past its chunk.)
        int beyond = 2 * World.TS;
        for (int cy = Num.FloorDiv(Num.FloorToInt(PlayerY - reachY) - beyond, px); cy <= Num.FloorDiv(Num.FloorToInt(PlayerY + reachY) + beyond, px); cy++)
            for (int cx = Num.FloorDiv(Num.FloorToInt(PlayerX - reachX) - beyond, px); cx <= Num.FloorDiv(Num.FloorToInt(PlayerX + reachX) + beyond, px); cx++)
            {
                if (sea.At(cx, cy) is not { Meets: true } chunk) continue;
                foreach (ref readonly SeaRock rock in CollectionsMarshal.AsSpan(chunk.Rocks))
                {
                    if (hears && clock - struck >= HeardApart && sea.StruckWithin(chunk, rock, clock, since) is > 0 and var hard)
                    {
                        double x = (rock.Left + rock.Right) / 2, off = Math.Sqrt((x - PlayerX) * (x - PlayerX) + (rock.Bottom - PlayerY) * (rock.Bottom - PlayerY)) / World.TS;
                        if (hard * (1 - off / HeardTo) >= HeardFrom)
                        {
                            struck = clock;
                            // (A broad rock sounds lower than a small one.)
                            Said.Add((Cues.WaveStrikes, x, rock.Bottom, 0.20 + 0.60 * hard, 1.14 - Math.Min(rock.Broad, 40) / 160.0));
                        }
                    }
                    if (rock.Right < PlayerX - reachX || rock.Left > PlayerX + reachX || rock.Bottom < PlayerY - reachY || rock.Top > PlayerY + reachY) continue;
                    int left = Num.FloorToInt((rock.Left + rock.Right) / 2) - WaterSheet.Wide / 2, top = Num.FloorToInt(rock.Bottom) + WaterSheet.Down - WaterSheet.High;
                    if (sea.Throw(chunk, rock, clock, before, behind, left, top) && Spray(left, top, rock.Base + 0.5, rock.Top)) Sprayed = Sprayed with { Rocks = Sprayed.Rocks + 1 };
                }
            }
        for (int m = Movers.Count - 1; m >= 0; m--)
        {
            Mover mover = Movers[m];
            if (mover.Sunk <= 0) continue;
            // (Where they go into the water: so far over their feet as they stand in it.)
            double x = mover.X, y = mover.Y - mover.Sunk / 2.0;
            int left = Num.FloorToInt(x) - WaterSheet.Wide / 2, top = Num.FloorToInt(y) + WaterSheet.Down + 4 - WaterSheet.High;
            if (sea.Throw(Shins, x, y, ShinsTake * Math.Min(mover.Sunk / (double)WadesTo, 1), clock, before, behind, left, top) && Spray(left, top, mover.Y + 0.25, mover.Y - 3)) Sprayed = Sprayed with { Waders = Sprayed.Waders + 1 };
        }
    }

    // Puts what is in the two sheets into the frame: each where its corner lies, drawn by a base line of its own. False if nothing of either is to be seen.
    bool Spray(int left, int top, double beforeLine, double behindLine)
    {
        bool any = false;
        for (int side = 0; side < 2; side++)
        {
            int number = Sprayed.Pictures;
            if (number == sprays.Count) sprays.Add(new PixelCanvas(WaterSheet.Wide, WaterSheet.High));
            if (!(side == 0 ? before : behind).Draw(sprays[number])) continue;
            Sprayed = Sprayed with { Pictures = number + 1 };
            any = true;
            Movers.Add(new Mover
            {
                Picture = sprays[number], OriginX = WaterSheet.Wide / 2, OriginY = WaterSheet.High - WaterSheet.Down, X = left + WaterSheet.Wide / 2, Y = top + WaterSheet.High - WaterSheet.Down,
                Depth = side == 0 ? beforeLine : behindLine, Order = 5, Id = 1 << 20 | number,
            });
        }
        return any;
    }
}
