// What is given to the player, wherever they are, as a frame shows it (Scene.cs is the hub; decision 0138): it comes to over their head and hangs there in light while they hold up both arms to it (Scene.Player.cs); petals whirl up round whoever has just made a set
// whole, and spring up in their steps from then on, if it is a set that does so. What is given, and when it is theirs, is Game.Sim's Giving to say; the card that names it is Ui/GiftCards.cs.

using Engine;
using Engine.Graphics;
using Game.Art;
using Game.Content;
using Game.Sim;

namespace Game.Rendering;

public sealed partial class Scene
{
    // When a set was last made whole, and when the next petal springs up.
    double wholeSince = -99, stepsAt;

    void AttachGiving(GameSession session) => session.Giving.Took += (item, set) =>
    {
        if (set is { Petals: true }) wholeSince = session.Clock;
        if (Items.Of(item).Hearts > 0) for (int k = 0; k < 30; k++) Sparkle(PlayerX, PlayerY - 8, 10, 16, HeartReds, 1.2);
    };

    void AddGiven(GameSession session, double clock)
    {
        Player player = session.Player;
        if (session.Giving.Now is { } given && player.Alive)
        {
            GroveArt own = GroveOf;
            double v = given.For, k = Smooth(v / 0.5), toX = PlayerX, toY = PlayerY + player.Body.HalfH - 29;
            double x = given.FromX + (toX - given.FromX) * k, y = given.FromY + (toY - given.FromY) * k - 13 * Math.Sin(Math.PI * k), down = Math.Clamp((v - Giving.Lasts + 0.25) / 0.25, 0, 1);
            y += 14 * down + (v > 0.5 && down <= 0 ? Math.Round(0.9 * Math.Sin(v * 5)) : 0);
            double light = Math.Clamp((v - 0.35) / 0.2, 0, 1) * (1 - down);
            if (light > 0)
            {
                PixelCanvas behind = own.Radiance[(int)(clock * 10) % GroveArt.Turns];
                if (Fishes.Named(Items.Of(given.Item).Name) is { Grade: >= FishGrade.Rare } rare) behind = art.Fish.Coloured(behind, Rarity[(int)rare.Grade - (int)FishGrade.Rare]);
                Marks.Add(new Mark { Picture = behind, X = Math.Round(toX) - behind.Width / 2, Y = Math.Round(toY - 8) - behind.Height / 2, Strength = 0.62 * light });
            }
            // A rare fish has light of its own about it, in the colour of how rare it is (decision 0159); the rarer, the more.
            if (light > 0 && Fishes.Named(Items.Of(given.Item).Name) is { Grade: >= FishGrade.Rare } fish)
            {
                int much = (int)fish.Grade - (int)FishGrade.Rare;
                Rgba tone = Rarity[much];
                Lights.Add(new MovingLight { X = PlayerX, Y = PlayerY, Reach = 4.5 + 1.8 * much, Colour = tone, Strength = (0.6 + 0.2 * much) * light });
                PixelCanvas glint = art.Fish.Dot(tone);
                for (int g = 0; g < 14 + 12 * much; g++)
                {
                    // Rings of glints that go out from it, one after another.
                    double q = v * 0.8 + g * 0.382, a = g * 2.399 + 0.3 * v, r = 9 + (22 + 10 * much) * (q - Math.Floor(q));
                    Marks.Add(new Mark { Picture = glint, X = Math.Round(toX + r * Math.Cos(a)), Y = Math.Round(toY - 8 + r * 0.8 * Math.Sin(a)), Strength = light * Math.Sin(Math.PI * (q - Math.Floor(q))) });
                }
                if (much > 0 && poolChance.Below(4 - much) == 0) Sparkle(toX, toY - 2, 18, 20, [tone], 1.0);
            }
            PixelCanvas item = art.Item(given.Item);
            Marks.Add(new Mark { Picture = item, X = Math.Round(x) - item.Width / 2, Y = Math.Round(y) - item.Height, Strength = Math.Min(1, v / 0.12) * (1 - 0.8 * down) });
            Lights.Add(new MovingLight { X = PlayerX, Y = PlayerY, Reach = 3.4, Colour = LampLight, Strength = 0.5 * light });
        }

        // Petals that rise in two strands round whoever has just made a set whole.
        double whirls = clock - wholeSince;
        if (whirls is > 0 and < 2.2)
        {
            GroveArt own = GroveOf;
            for (int k = 0; k < 66; k++)
            {
                double q = (whirls - 0.014 * k) / 1.2;
                if (q is <= 0 or >= 1) continue;
                double a = Math.PI * (k % 2) + 2 * Math.PI * (0.033 * k + 1.3 * q), r = 12 + 9 * Math.Sin(Math.PI * q) + 5 * (Own(k, 3, 72) - 0.5), foot = PlayerY + player.Body.HalfH + 0.45 * r * Math.Sin(a);
                int turn = (int)(q * 12 + k) % 4;
                PixelCanvas flake = k % 3 == 0 ? own.Flakes[1 + k % 3, turn] : own.Blooms[k & 1, turn];
                Movers.Add(new Mover { Picture = flake, Glow = flake, Dims = 0.2, X = PlayerX + r * Math.Cos(a), Y = foot, H = 40 * q - 5 * (Own(k, 4, 72) - 0.5), Depth = foot + 0.3, Order = 5, Id = 900 + k });
            }
            Lights.Add(new MovingLight { X = PlayerX, Y = PlayerY, Reach = 4.5, Colour = PinkLight, Strength = 0.7 * Math.Sin(Math.PI * whirls / 2.2) });
        }

        // And petals in the steps of whoever wears it: one or two spring up at each few pixels of the way, and drift off.
        if (player.Alive && player.Walking && player.Bag.WornSet is { Petals: true } && clock > stepsAt)
        {
            stepsAt = clock + 0.085;
            Temple.Dust.Add(new Dust.Speck
            {
                X = PlayerX + poolChance.Between(-4.5, 4.5), Y = PlayerY + player.Body.HalfH - 1, H = 1, VX = poolChance.Between(-6.0, 6.0) - player.Body.VX * 0.10, VY = poolChance.Between(-3.0, 3.0), VH = poolChance.Between(10.0, 19.0), Weight = 13, Lasts = poolChance.Between(1.0, 1.7),
                Colour = PetalCover.Tones[1 + poolChance.Below(4)], Size = poolChance.Below(3) == 0 ? 2 : 1,
            });
        }
        else if (stepsAt > clock + 1) stepsAt = clock;
    }
}
