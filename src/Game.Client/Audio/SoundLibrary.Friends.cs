// The sounds of whoever walks with the player (SoundLibrary.cs is the hub; decision 0148): hurt, sat down on the ground, a heart given back, a star that flies out of a staff, a spell that was only flowers, and two fists on the ground. Their voices are the tavern's (SoundLibrary.Tavern.cs).

using Engine;
using Engine.Audio;
using Game.Content;
using static Engine.Audio.Gestures;

namespace Game.Audio;

public static partial class SoundLibrary
{
    static IEnumerable<SoundDef> Friends() =>
    [
        new("hurt.friend", 3, HurtFriend, Stray: 1.0, Most: 2, What: "a friend hurt: a dull knock, and a short breath of a voice"),
        new("friend.sits", 1, FriendSits, Stray: 0.5, Most: 1, What: "a friend sits down on the ground: cloth, a thud, a long breath out"),
        new(Cues.FriendHeals, 2, FriendHeals, Stray: 0.3, Most: 1, What: "a heart given back: three soft bells going up"),
        new(Cues.FlowersPop, 2, FlowersPop, Stray: 0.6, Most: 1, What: "a spell that was only flowers: a pop, and petals"),
        new("star.flies", 3, StarFlies, Stray: 0.8, Most: 3, What: "a star flying out of a staff"),
        new("fists.land", 2, FistsLand, Stray: 0.6, Most: 1, What: "two fists on the ground"),
    ];

    static Tape HurtFriend(Mulberry32 h)
    {
        var t = new Tape(0.3);
        Knock(t, 0, 170 * h.Between(0.95, 1.06), 0.03, 0.8, Wooden);
        Voiced(t, 0.02, 0.13, 176 * h.Between(0.94, 1.08), -0.3, vowels[1], 0.9);
        return t.Peak(-16);
    }

    static Tape FriendSits(Mulberry32 h)
    {
        var t = new Tape(1.0);
        Swish(t, 0, 0.22, 500, 1400, 0.25, h);
        Knock(t, 0.18, 96, 0.06, 0.9, Wooden);
        Voiced(t, 0.34, 0.42, 150, -0.34, vowels[0], 0.42);
        Swish(t, 0.36, 0.4, 900, 2600, 0.12, h);
        return t.Peak(-17);
    }

    static Tape FriendHeals(Mulberry32 h)
    {
        var t = new Tape(1.5);
        int key = 77 + 5 * h.Below(2);
        Rung(t, 0, key, 0.7, 0.8);
        Rung(t, 0.11, key + 4, 0.7, 0.75);
        Rung(t, 0.22, key + 7, 0.9, 0.8);
        Swish(t, 0, 0.5, 3000, 7000, 0.05, h);
        return t.Peak(-19);
    }

    static Tape FlowersPop(Mulberry32 h)
    {
        var t = new Tape(0.9);
        Knock(t, 0, 420, 0.02, 0.8);
        Burst(t, 0, 0.03, 900, 3400, 0.5, h);
        for (int k = 0; k < 6; k++) Rung(t, 0.05 + 0.055 * k + h.Between(0.0, 0.02), 84 + (int)(h.Next() * 5) * 2, 0.25, 0.22);
        Swish(t, 0.04, 0.6, 2200, 5200, 0.12, h);
        return t.Peak(-19);
    }

    static Tape StarFlies(Mulberry32 h)
    {
        var t = new Tape(0.6);
        for (int k = 0; k < 4; k++) Rung(t, 0.035 * k, 88 + 3 * k + h.Below(2), 0.22, 0.5 - 0.08 * k);
        Swish(t, 0, 0.3, 1800, 6400, 0.3, h);
        return t.Peak(-19);
    }

    static Tape FistsLand(Mulberry32 h)
    {
        var t = new Tape(0.6);
        Knock(t, 0, 62 * h.Between(0.95, 1.05), 0.09, 1, Wooden);
        Knock(t, 0.012, 88, 0.06, 0.7, Wooden);
        Burst(t, 0, 0.12, 120, 900, 0.5, h);
        for (int k = 0; k < 4; k++) Burst(t, 0.08 + 0.05 * k, 0.03, 900, 2600, 0.12, h);
        return t.Peak(-13);
    }
}
