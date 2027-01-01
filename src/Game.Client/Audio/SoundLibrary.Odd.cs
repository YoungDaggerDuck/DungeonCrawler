// What the rest of the dead and the living pots sound like (decision 0265; SoundLibrary.cs is the hub): a mummy is cloth and breath; the drowned are full of water; an old miner mutters, and his pick is heard through the rock; a lantern hums to itself; an eye is a low note that comes round; and a pot is a pot, whatever it does.

using Engine;
using Engine.Audio;
using Game.Content;
using static Engine.Audio.Gestures;

namespace Game.Audio;

public static partial class SoundLibrary
{
    static IEnumerable<SoundDef> OfTheGraves() =>
    [
        new("shroud.moans", 3, ShroudMoans, Stray: 0.9, Most: 2, What: "a mummy goes about, near: breath through cloth (heard of itself)"),
        new("shroud.gathers", 3, ShroudGathers, Stray: 0.7, Most: 2, What: "it lifts both fists: linen drawn tight"),
        new("shroud.leaps", 3, ShroudLeaps, Stray: 0.8, Most: 2, What: "and throws itself at somebody"),
        new("hurt.shroud", 4, HurtShroud, Stray: 1.2, Most: 3, What: "it is struck: dust out of old cloth"),
        new("die.shroud", 2, DieShroud, Stray: 0.6, Most: 2, What: "there is nobody in it any more: it comes down in coils, and a ring of gold on top"),
        new("drowned.gurgles", 4, DrownedGurgles, Stray: 1.0, Most: 2, What: "one of the drowned, near: water where its breath should be (heard of itself)"),
        new("drowned.rises", 3, DrownedRises, Stray: 0.7, Most: 2, What: "it comes up out of the shallows, and the water runs off it"),
        new("drowned.draws", 3, DrownedDraws, Stray: 0.8, Most: 2, What: "it draws its trident back"),
        new("trident.thrown", 3, TridentThrown, Stray: 0.8, Most: 3, What: "a trident leaves a hand: a long pole through the air"),
        new("trident.sticks", 3, TridentSticks, Stray: 1.0, Most: 3, What: "and stands in the sand, trembling"),
        new("hurt.drowned", 4, HurtDrowned, Stray: 1.2, Most: 3, What: "it is struck: a wet coat"),
        new("die.drowned", 2, DieDrowned, Stray: 0.6, Most: 2, What: "it goes back to the sea: all of it runs out"),
        new("miner.mutters", 4, MinerMutters, Stray: 0.9, Most: 1, What: "an old miner talks to himself (heard of itself)"),
        new("miner.heaves", 3, MinerHeaves, Stray: 0.7, Most: 2, What: "he takes his pick up over his head"),
        new("hurt.miner", 4, HurtMiner, Stray: 1.1, Most: 2, What: "he is struck, and grumbles"),
        new("die.miner", 2, DieMiner, Stray: 0.5, Most: 1, What: "he lies down at last, and his lamp goes out with a tick"),
        new("keeper.hums", 3, KeeperHums, Stray: 0.5, Most: 1, What: "the keeper of a lantern, near: three notes, very low (heard of itself)"),
        new("keeper.lifts", 2, KeeperLifts, Stray: 0.5, Most: 1, What: "it lifts its lantern: a chain, and the flame draws breath"),
        new("keeper.swings", 2, KeeperSwings, Stray: 0.6, Most: 1, What: "and swings it"),
        new("hurt.keeper", 3, HurtKeeper, Stray: 0.8, Most: 2, What: "it is struck: a heavy cloak"),
        new("die.keeper", 1, DieKeeper, Stray: 0.3, Most: 1, What: "the cloak sinks down, and there is nothing in it"),
        new(Cues.LanternOut, 2, LanternOut, Stray: 0.4, Most: 1, What: "the lantern is out: glass, and a breath"),
        new(Cues.LanternLit, 2, LanternLit, Stray: 0.4, Most: 1, What: "it is lit again"),
        new("peeper.hums", 4, PeeperHums, Stray: 1.0, Most: 2, What: "an eye goes round somebody: a low note that comes and goes (heard of itself)"),
        new("peeper.squints", 3, PeeperSquints, Stray: 0.9, Most: 2, What: "it shuts: that is when to move"),
        new("peeper.swoops", 3, PeeperSwoops, Stray: 0.9, Most: 2, What: "and comes"),
        new("peeper.bumps", 3, PeeperBumps, Stray: 1.0, Most: 2, What: "against the rock: a wet knock, and small birds"),
        new("hurt.peeper", 4, HurtPeeper, Stray: 1.2, Most: 3, What: "it is struck: a squeak, and something soft"),
        new("die.peeper", 2, DiePeeper, Stray: 0.8, Most: 2, What: "and bursts like a berry"),
    ];

    static IEnumerable<SoundDef> OfThePots() =>
    [
        new("pot.clatters", 5, PotClatters, Stray: 1.2, Most: 3, What: "a pot goes about on its own feet, near (heard of itself)"),
        new("pot.opens", 3, PotOpens, Stray: 0.9, Most: 2, What: "a pot lifts its lid, and somebody looks out"),
        new("pot.rattles", 4, PotRattles, Stray: 1.0, Most: 3, What: "it leans back, and its lid rattles"),
        new(Cues.PotRuns, 4, PotRuns, Stray: 1.1, Most: 3, What: "and runs: small feet under a heavy pot"),
        new("pot.knocks", 3, PotKnocks, Stray: 1.0, Most: 3, What: "it knocks against something"),
        new("hurt.pot", 5, HurtPot, Stray: 1.2, Most: 4, What: "a blade slides off glazed clay"),
        new("die.pot", 4, DiePot, Stray: 0.8, Most: 3, What: "it is in pieces"),
        new("crab.clicks", 4, CrabClicks, Stray: 1.2, Most: 2, What: "a crab in its jar: clicks (heard of itself, and as it opens its claw)"),
        new("crab.snaps", 3, CrabSnaps, Stray: 0.9, Most: 2, What: "and shuts it"),
        new("hurt.crab", 4, HurtCrab, Stray: 1.0, Most: 3, What: "a blow on a crab's jar"),
        new("hurt.potling", 3, HurtPotling, Stray: 1.4, Most: 2, What: "who lives in the pots is struck: a pip"),
    ];

    // Water inside something: drops that swallow each other.
    static void Wet(Tape t, double at, int many, double apart, double lowHz, double highHz, double loud, Mulberry32 h)
    {
        for (int k = 0; k < many; k++) Bubble(t, at + k * apart + h.Between(0.0, apart * 0.5), h.Between(lowHz, highHz), loud * h.Between(0.5, 1.0), h);
    }

    // Fired clay that is struck: it rings high, and not for long.
    static void Clay(Tape t, double at, double hz, double rings, double loud, Mulberry32 h)
    {
        Knock(t, at, hz * h.Between(0.95, 1.05), rings, loud, (1, 1, 1), (2.32, 0.6, 0.7), (3.95, 0.34, 0.45), (6.1, 0.14, 0.3));
        Burst(t, at, 0.003, 2200, 8000, 0.25 * loud, h);
    }

    static Tape ShroudMoans(Mulberry32 h)
    {
        var t = new Tape(1.3);
        Groan(t, 0.0, 1.1, h.Between(128.0, 150.0), 104, 0.55, h);
        Swish(t, 0.05, 1.0, 900, 520, 0.30, h);
        return t.Peak(-24.7);
    }

    static Tape ShroudGathers(Mulberry32 h)
    {
        var t = new Tape(0.6);
        Creak(t, 0.0, 0.42, 190, 420, 0.5, h);
        Swish(t, 0.05, 0.40, 500, 1900, 0.5, h);
        return t.Peak(-21);
    }

    static Tape ShroudLeaps(Mulberry32 h)
    {
        var t = new Tape(0.45);
        Swish(t, 0.0, 0.28, 1600, 500, 0.9, h);
        Groan(t, 0.0, 0.30, 170, 230, 0.35, h);
        return t.Peak(-18);
    }

    static Tape HurtShroud(Mulberry32 h)
    {
        var t = new Tape(0.3);
        Burst(t, 0.0, 0.045, 200, 2400, 0.9, h);
        Knock(t, 0.0, 132 * h.Between(0.92, 1.08), 0.035, 0.7);
        Swish(t, 0.03, 0.20, 2600, 1200, 0.25, h);
        return t.Peak(-17);
    }

    static Tape DieShroud(Mulberry32 h)
    {
        var t = new Tape(1.2);
        Groan(t, 0.0, 0.5, 150, 70, 0.5, h);
        for (int k = 0; k < 5; k++) Burst(t, 0.16 + 0.10 * k, 0.05, 180, 1800, 0.7 - 0.08 * k, h);
        Ting(t, 0.62, 2050, 0.30, 0.16);
        Ting(t, 0.72, 2050, 0.22, 0.10);
        return t.Peak(-16.5);
    }

    static Tape DrownedGurgles(Mulberry32 h)
    {
        var t = new Tape(0.95);
        Gurgle(t, 0.0, 0.7, h.Between(150.0, 190.0), 120, 0.8, h);
        Wet(t, 0.08, 5, 0.13, 320, 760, 0.35, h);
        return t.Peak(-24.5);
    }

    static Tape DrownedRises(Mulberry32 h)
    {
        var t = new Tape(0.95);
        Swish(t, 0.0, 0.42, 380, 2200, 0.8, h);
        Gurgle(t, 0.05, 0.40, 120, 240, 0.5, h);
        for (int k = 0; k < 12; k++) Drop(t, 0.30 + 0.05 * k + h.Between(0.0, 0.03), h.Between(900.0, 1900.0), 0.20 * (1 - k / 14.0));
        return t.Peak(-18.5);
    }

    static Tape DrownedDraws(Mulberry32 h)
    {
        var t = new Tape(0.5);
        Gurgle(t, 0.0, 0.3, 160, 220, 0.5, h);
        Swish(t, 0.08, 0.28, 600, 1500, 0.35, h);
        return t.Peak(-21.5);
    }

    static Tape TridentThrown(Mulberry32 h)
    {
        var t = new Tape(0.45);
        Swish(t, 0.0, 0.30, 1900, 620, 0.9, h);
        Knock(t, 0.0, 240, 0.03, 0.35);
        return t.Peak(-18.5);
    }

    static Tape TridentSticks(Mulberry32 h)
    {
        var t = new Tape(0.5);
        Burst(t, 0.0, 0.02, 260, 2600, 0.8, h);
        Knock(t, 0.0, 168, 0.05, 0.8);
        // The pole trembles.
        for (int k = 0; k < 9; k++) Knock(t, 0.02 + 0.028 * k, 410 - 6 * k, 0.03, 0.30 * (1 - k / 10.0));
        return t.Peak(-18);
    }

    static Tape HurtDrowned(Mulberry32 h)
    {
        var t = new Tape(0.35);
        Burst(t, 0.0, 0.03, 160, 1700, 0.9, h);
        Wet(t, 0.02, 4, 0.045, 260, 620, 0.5, h);
        return t.Peak(-17);
    }

    static Tape DieDrowned(Mulberry32 h)
    {
        var t = new Tape(1.0);
        Gurgle(t, 0.0, 0.55, 210, 80, 0.8, h);
        Swish(t, 0.10, 0.55, 2000, 320, 0.7, h);
        Wet(t, 0.25, 9, 0.06, 220, 520, 0.5, h);
        return t.Peak(-16.5);
    }

    static Tape MinerMutters(Mulberry32 h)
    {
        var t = new Tape(1.1);
        double at = 0.0;
        for (int k = 0; k < 4; k++, at += h.Between(0.16, 0.26)) Rasp(t, at, h.Between(0.10, 0.20), h.Between(92.0, 118.0), -0.12, (420, 980), 0.7, h);
        return t.Peak(-24.7);
    }

    static Tape MinerHeaves(Mulberry32 h)
    {
        var t = new Tape(0.65);
        Rasp(t, 0.0, 0.40, 104, 0.35, (480, 1100), 0.8, h);
        Swish(t, 0.16, 0.36, 320, 900, 0.35, h);
        return t.Peak(-20);
    }

    static Tape HurtMiner(Mulberry32 h)
    {
        var t = new Tape(0.35);
        Knock(t, 0.0, 118, 0.04, 0.9);
        Burst(t, 0.0, 0.02, 200, 2000, 0.5, h);
        Rasp(t, 0.03, 0.20, h.Between(112.0, 132.0), -0.25, (520, 1050), 0.7, h);
        return t.Peak(-17);
    }

    static Tape DieMiner(Mulberry32 h)
    {
        var t = new Tape(1.5);
        Rasp(t, 0.0, 0.7, 116, -0.5, (460, 900), 0.8, h);
        Knock(t, 0.48, 82, 0.10, 1);
        Burst(t, 0.48, 0.05, 120, 1200, 0.5, h);
        for (int k = 0; k < 3; k++) Clack(t, 0.66 + 0.07 * k, 900, 0.3 - 0.07 * k, h);
        Ting(t, 1.05, 3100, 0.08, 0.12);
        return t.Peak(-16);
    }

    static Tape KeeperHums(Mulberry32 h)
    {
        var t = new Tape(2.2);
        double hz = 98 * h.Between(0.99, 1.01);
        foreach ((double at, double by) in new[] { (0.0, 1.0), (0.62, 1.1892), (1.24, 0.8909) }) Hum(t, at, 0.85, hz * by, 0.7, h);
        return t.Peak(-24.9);
    }

    static Tape KeeperLifts(Mulberry32 h)
    {
        var t = new Tape(0.9);
        for (int k = 0; k < 7; k++) Ting(t, 0.04 + 0.055 * k + h.Between(0.0, 0.015), h.Between(2300.0, 3300.0), 0.06, 0.10);
        Swish(t, 0.20, 0.55, 300, 1500, 0.5, h);
        Hum(t, 0.1, 0.7, 131, 0.4, h);
        return t.Peak(-20.5);
    }

    static Tape KeeperSwings(Mulberry32 h)
    {
        var t = new Tape(0.6);
        Swish(t, 0.0, 0.34, 900, 260, 0.9, h);
        Burst(t, 0.06, 0.10, 300, 3000, 0.4, h);
        Ting(t, 0.20, 2700, 0.16, 0.14);
        return t.Peak(-17);
    }

    static Tape HurtKeeper(Mulberry32 h)
    {
        var t = new Tape(0.35);
        Burst(t, 0.0, 0.05, 140, 1500, 0.9, h);
        Hum(t, 0.0, 0.28, 110, 0.5, h);
        return t.Peak(-17.5);
    }

    static Tape DieKeeper(Mulberry32 h)
    {
        var t = new Tape(1.8);
        Hum(t, 0.0, 1.3, 98, 0.8, h);
        Hum(t, 0.3, 1.2, 73.4, 0.7, h);
        Swish(t, 0.1, 1.1, 1400, 200, 0.6, h);
        Ting(t, 0.85, 1800, 0.35, 0.16);
        return t.Peak(-17);
    }

    static Tape LanternOut(Mulberry32 h)
    {
        var t = new Tape(0.7);
        Ting(t, 0.0, 3400, 0.10, 0.25);
        Ting(t, 0.01, 2150, 0.14, 0.2);
        Swish(t, 0.02, 0.45, 2600, 300, 0.7, h);
        return t.Peak(-17.5);
    }

    static Tape LanternLit(Mulberry32 h)
    {
        var t = new Tape(0.8);
        Burst(t, 0.0, 0.02, 1500, 6000, 0.4, h);
        Swish(t, 0.04, 0.45, 260, 1500, 0.8, h);
        Hum(t, 0.15, 0.5, 196, 0.4, h);
        return t.Peak(-19.5);
    }

    static Tape PeeperHums(Mulberry32 h)
    {
        var t = new Tape(1.1);
        double hz = h.Between(205.0, 235.0);
        for (int k = 0; k < 40; k++) Knock(t, k * 0.025, hz * (1 + 0.05 * Math.Sin(k * 0.42)), 0.05, 0.35 * Math.Sin(Math.PI * (k + 0.5) / 40), (1, 1, 1), (2.01, 0.35, 0.8));
        return t.Peak(-24.9);
    }

    static Tape PeeperSquints(Mulberry32 h)
    {
        var t = new Tape(0.5);
        double hz = h.Between(300.0, 330.0);
        for (int k = 0; k < 18; k++) Knock(t, k * 0.022, hz * (1 + 0.035 * k), 0.035, 0.25 + 0.03 * k, (1, 1, 1), (1.5, 0.4, 0.7));
        Bubble(t, 0.0, 420, 0.5, h);
        return t.Peak(-20);
    }

    static Tape PeeperSwoops(Mulberry32 h)
    {
        var t = new Tape(0.8);
        Swish(t, 0.0, 0.62, 500, 1700, 0.9, h);
        Slide(t, 0.0, 0.55, 420, 190, 0.35);
        return t.Peak(-18);
    }

    static Tape PeeperBumps(Mulberry32 h)
    {
        var t = new Tape(0.7);
        Burst(t, 0.0, 0.03, 140, 1500, 0.9, h);
        Knock(t, 0.0, 126, 0.06, 1);
        Wet(t, 0.01, 3, 0.04, 260, 480, 0.5, h);
        for (int k = 0; k < 4; k++) Chirp(t, 0.18 + 0.11 * k, 2500 + 260 * (k % 2), 3000 + 260 * (k % 2), 0.05, 0.10);
        return t.Peak(-16);
    }

    static Tape HurtPeeper(Mulberry32 h)
    {
        var t = new Tape(0.3);
        Squeak(t, 0.0, h.Between(1500.0, 1800.0), 900, 0.12, 0.9);
        Bubble(t, 0.0, 300, 0.7, h);
        return t.Peak(-18);
    }

    static Tape DiePeeper(Mulberry32 h)
    {
        var t = new Tape(0.55);
        Squeak(t, 0.0, 1700, 520, 0.16, 0.8);
        Burst(t, 0.15, 0.035, 200, 2600, 1, h);
        Wet(t, 0.15, 7, 0.035, 240, 700, 0.6, h);
        return t.Peak(-17);
    }

    static Tape PotClatters(Mulberry32 h)
    {
        var t = new Tape(0.5);
        double at = 0.0;
        for (int k = 0; k < 4; k++, at += h.Between(0.06, 0.10)) Clay(t, at, h.Between(620.0, 900.0), 0.03, h.Between(0.3, 0.8), h);
        return t.Peak(-24.7);
    }

    static Tape PotOpens(Mulberry32 h)
    {
        var t = new Tape(0.6);
        Creak(t, 0.0, 0.20, 340, 520, 0.4, h);
        Clay(t, 0.19, 980, 0.10, 0.9, h);
        Clay(t, 0.28, 1120, 0.07, 0.4, h);
        Squeak(t, 0.30, 1900, 2500, 0.06, 0.35);
        return t.Peak(-19);
    }

    static Tape PotRattles(Mulberry32 h)
    {
        var t = new Tape(0.5);
        for (int k = 0; k < 9; k++) Clay(t, 0.036 * k, 900 + 20 * k, 0.02, 0.35 + 0.06 * k, h);
        return t.Peak(-20.5);
    }

    static Tape PotRuns(Mulberry32 h)
    {
        var t = new Tape(0.45);
        for (int k = 0; k < 5; k++)
        {
            Knock(t, 0.055 * k, h.Between(190.0, 230.0), 0.018, 0.7);
            Clay(t, 0.055 * k + 0.012, 760, 0.015, 0.25, h);
        }
        return t.Peak(-21);
    }

    static Tape PotKnocks(Mulberry32 h)
    {
        var t = new Tape(0.4);
        Knock(t, 0.0, 136, 0.05, 0.9);
        Clay(t, 0.0, 540, 0.09, 1, h);
        return t.Peak(-16.5);
    }

    static Tape HurtPot(Mulberry32 h)
    {
        var t = new Tape(0.35);
        Clay(t, 0.0, h.Between(1250.0, 1500.0), 0.12, 1, h);
        Swish(t, 0.01, 0.10, 3200, 5200, 0.25, h);
        return t.Peak(-16.5);
    }

    static Tape DiePot(Mulberry32 h)
    {
        var t = new Tape(0.95);
        Burst(t, 0.0, 0.03, 300, 5000, 1, h);
        Knock(t, 0.0, 150, 0.05, 0.8);
        for (int k = 0; k < 14; k++) Clay(t, 0.01 + 0.03 * k * (1 + 0.05 * k) + h.Between(0.0, 0.02), h.Between(900.0, 2600.0), 0.05, 0.75 * Math.Pow(0.87, k), h);
        return t.Peak(-15);
    }

    static Tape CrabClicks(Mulberry32 h)
    {
        var t = new Tape(0.5);
        double at = 0.0;
        for (int k = 0; k < 5; k++, at += h.Between(0.035, 0.085)) Clack(t, at, h.Between(1700.0, 2300.0), h.Between(0.4, 0.9), h);
        return t.Peak(-23.5);
    }

    static Tape CrabSnaps(Mulberry32 h)
    {
        var t = new Tape(0.25);
        Clack(t, 0.0, 1150, 1, h);
        Clack(t, 0.008, 2100, 0.8, h);
        Burst(t, 0.0, 0.008, 900, 7000, 0.7, h);
        return t.Peak(-16);
    }

    static Tape HurtCrab(Mulberry32 h)
    {
        var t = new Tape(0.35);
        Clay(t, 0.0, h.Between(620.0, 720.0), 0.08, 1, h);
        Clack(t, 0.02, 1600, 0.5, h);
        return t.Peak(-16.5);
    }

    static Tape HurtPotling(Mulberry32 h)
    {
        var t = new Tape(0.22);
        Squeak(t, 0.0, h.Between(2400.0, 2900.0), 1500, 0.10, 1);
        return t.Peak(-20);
    }
}
