// Three flowers that ask for nothing but the right manners (Herbal.cs is the hub; decision 0158): the shybell for stillness, the nightlamp for darkness, the emberwort for a flame. The last of them draws others who like it warm.

using Engine;
using Game.Content;
using Game.Worlds;

namespace Game.Sim;

public sealed partial class Herbal
{
    /// <summary>Within how many tiles the shybell minds whoever moves; and for how long they have to have stood still before it looks out again, in seconds.</summary>
    public const double Minds = 6.5, Quiet = 2.2;

    /// <summary>Within how many tiles of the nightlamp nothing may burn.</summary>
    public const int Darkness = 6;

    /// <summary>The emberwort: how many are drawn by its light, when the first comes and how long between them; and when it is in full flower, in seconds after it caught.</summary>
    public const int Drawn = 3;
    public const double FirstDrawn = 1.4, Between = 2.4, Flowering = 9;

    void Shy(FlowerState f, double dt)
    {
        Body body = s.Player.Body;
        bool near = Away(f) < Minds * TS, stirs = Math.Abs(body.VX) + Math.Abs(body.VY) > 9 || s.Player.SinceUse < 0.25 && s.Player.Wait > 0;
        if (near && stirs) f.For = 0;
        bool open = !near || f.For >= Quiet;
        double was = f.Open;
        f.Open = Math.Clamp(f.Open + (open ? dt / 1.1 : -dt / 0.24), 0, 1);
        if (was > 0.6 && f.Open <= 0.6) Tell(FlowerMoment.Shuts, f, f.X, f.Y, Cues.ShybellShuts);
        if (was < 1 && f.Open >= 1 && near) Tell(FlowerMoment.Opens, f, f.X, f.Y, Cues.ShybellRings);
    }

    void Dark(FlowerState f, double dt)
    {
        if (s.TickNo % 6 == 0 || f.Way == 0) f.Way = Burning(f) ? -1 : 1;
        double was = f.Open;
        f.Open = Math.Clamp(f.Open + (f.Way > 0 ? dt / 2.6 : -dt / 0.7), 0, 1);
        if (was > 0.6 && f.Open <= 0.6) Tell(FlowerMoment.Shuts, f, f.X, f.Y, Cues.NightlampShuts);
        if (was < 0.12 && f.Open >= 0.12) Tell(FlowerMoment.Opens, f, f.X, f.Y, Cues.NightlampOpens);
    }

    // Whether anything burns near it: a torch, a fire, or what the player has in hand.
    bool Burning(FlowerState f)
    {
        if (Flame && Away(f) < Darkness * TS) return true;
        int tx = Num.FloorToInt(f.X / TS), ty = Num.FloorToInt((f.Y - 1) / TS);
        for (int j = -Darkness; j <= Darkness; j++)
            for (int i = -Darkness; i <= Darkness; i++)
                if (i * i + j * j <= Darkness * Darkness && Tiles.IsFire[s.World.GetTile(TileLayer.Object, tx + i, ty + j)]) return true;
        return false;
    }

    /// <summary>True while the player has something burning in hand.</summary>
    public bool Flame => !s.Player.Held.IsEmpty && s.Player.Held.Item == Items.Torch;

    void Burns(FlowerState f, double dt)
    {
        switch (f.Act)
        {
            case FlowerAct.Rests:
                // A torch set down right beside it does as well as one held to it.
                if (s.TickNo % 10 != 0) return;
                int tx = Num.FloorToInt(f.X / TS), ty = Num.FloorToInt((f.Y - 1) / TS);
                for (int j = -1; j <= 1; j++)
                    for (int i = -1; i <= 1; i++)
                        if (Tiles.IsFire[s.World.GetTile(TileLayer.Object, tx + i, ty + j)])
                        {
                            Catches(f);
                            return;
                        }
                break;
            case FlowerAct.Wakes:
                f.Open = Math.Clamp((f.For - 1.2) / (Flowering - 2.4), 0, 1);
                if (f.Count < Drawn && f.For >= FirstDrawn + Between * f.Count)
                {
                    f.Count++;
                    if (Room(f, 3.5, 7) is { } at)
                    {
                        s.Mobs.Spawn(Creatures.EmberSlime, at.X, at.Y, roaming: true);
                        Tell(FlowerMoment.Comes, f, at.X, at.Y, Cues.EmberComes);
                    }
                }
                if (f.For < Flowering) return;
                (f.Act, f.For, f.Open) = (FlowerAct.Ripe, 0, 1);
                Tell(FlowerMoment.Flowers, f, f.X, f.Y, Cues.EmberFlowers);
                break;
        }
    }

    void Catches(FlowerState f)
    {
        (f.Act, f.For, f.Count) = (FlowerAct.Wakes, 0, 0);
        Tell(FlowerMoment.Catches, f, f.X, f.Y, Cues.EmberCatches);
    }

    // Somewhere feet can go to it from, no nearer and no farther than so many tiles of the way, and not on top of the player: one of them by chance. Nothing if there is nowhere.
    (double X, double Y)? Room(FlowerState f, double least, double most)
    {
        int fx = Num.FloorToInt(f.X / TS), fy = Num.FloorToInt((f.Y - 1) / TS), reach = (int)Math.Ceiling(most), side = 2 * reach + 1, found = 0;
        var far = new int[side * side];
        var queue = new Queue<(int X, int Y)>();
        far[reach * side + reach] = 1;
        queue.Enqueue((0, 0));
        (double, double)? chosen = null;
        while (queue.Count > 0)
        {
            (int x, int y) = queue.Dequeue();
            int steps = far[(y + reach) * side + x + reach];
            double px = (fx + x + 0.5) * TS, py = (fy + y + 0.5) * TS;
            if (steps - 1 >= least && Math.Abs(px - s.Player.Body.X) + Math.Abs(py - s.Player.Body.Y) > 2.5 * TS && s.Random.Below(++found) == 0) chosen = (px, py);
            foreach ((int dx, int dy) in (ReadOnlySpan<(int, int)>)[(1, 0), (-1, 0), (0, 1), (0, -1)])
            {
                int nx = x + dx, ny = y + dy;
                if (Math.Abs(nx) > reach || Math.Abs(ny) > reach || far[(ny + reach) * side + nx + reach] != 0 || steps >= most || Body.Blocked(s.World, fx + nx, fy + ny)) continue;
                far[(ny + reach) * side + nx + reach] = steps + 1;
                queue.Enqueue((nx, ny));
            }
        }
        return chosen;
    }
}
