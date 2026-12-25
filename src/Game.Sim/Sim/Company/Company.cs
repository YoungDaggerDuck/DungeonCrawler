// Whoever walks with the player for some days (decision 0148; the owner, 24 December 2026: "some can be paid to follow you and help you in battle for a few days"): one of six from the tavern, one at a time. They follow where the player goes, along the very way they went (Company.Walks.cs), go for what comes for either of
// them, each in a way of their own (Company.Fights.cs), and are gone for by it. Beaten, they sit down on the ground and get up again: nobody dies of being the player's friend. When their time is up they go back the way they came, and are at the tavern again.
//
// Hiring them, talking with them on the way and parting is Tavern.Talk.cs's, since it is all one window. While nobody walks with the player nothing here does anything, and nothing else in the simulation is other than it was.

using Engine;
using Game.Content;
using Game.Worlds;

namespace Game.Sim;

public sealed partial class Company(GameSession session)
{
    const int TS = World.TS;

    /// <summary>How long they sit on the ground, beaten, at the most, and at the least; how long it takes them to get up; and with what share of their health.</summary>
    public const double DownFor = 9, DownAtLeast = 3.5, RisesFor = 0.7, RisesWith = 0.5;

    /// <summary>How much health comes back to them a second once nothing has been after them for a while.</summary>
    public const double Mends = 5, CalmAfter = 4;

    /// <summary>Their body on the ground, half as broad and deep as this, as the player's is; and how near what hits them must come.</summary>
    public const double HalfW = 4, HalfH = 3, HurtRadius = 6.5;

    readonly GameSession s = session;

    /// <summary>Whoever it is; nobody most of the time.</summary>
    public Friend? With { get; private set; }

    /// <summary>Raised as they say something; and as they come up again beside the player after having been left behind, or heal, or their spell does nothing: what, where.</summary>
    public event Action<FriendWord>? Said;
    public event Action<FriendMoment, double, double>? Told;

    /// <summary>Somebody sets out with the player, from a place given in art pixels, for so many days.</summary>
    public Friend Join(FriendKind kind, double x, double y, double until, uint seed)
    {
        var friend = new Friend
        {
            Id = -1, Kind = kind, Side = Side.Player, Health = kind.Health, MaxHealth = kind.Health, Armour = kind.Armour, HurtRadius = HurtRadius, Chance = new Mulberry32(seed), Until = until, NextWords = s.Clock + 25,
            Body = new Body { X = x, Y = y, HalfW = HalfW, HalfH = HalfH },
        };
        friend.LookTo(s.Player.Body.X - x, s.Player.Body.Y - y);
        // From a place nobody can stand at (a stool, a bed) they come to the player's side.
        if (friend.Body.Overlaps(s.World, x, y)) Beside(friend);
        friend.StandAt(friend.Body.X, friend.Body.Y);
        return With = friend;
    }

    /// <summary>They go their way now: as their time is up, or as the player parts with them.</summary>
    public void Go()
    {
        if (With is not { Act: not FriendAct.Leaves } f) return;
        (f.Act, f.For) = (FriendAct.Leaves, 0);
        Says(f.Kind.Goes, true);
    }

    /// <summary>They stay where they are, or come along again.</summary>
    public void Wait(bool waits)
    {
        if (With is not { Act: FriendAct.Follows or FriendAct.Waits } f) return;
        (f.Act, f.For) = (waits ? FriendAct.Waits : FriendAct.Follows, 0);
        f.Trail.Clear();
    }

    /// <summary>They sit down with the player; they have come to their seat; and they are on their feet again, at a place.</summary>
    internal void SitsDown()
    {
        if (With is not { } f) return;
        (f.Act, f.For, f.Stuck) = (FriendAct.Sits, 0, 0);
        f.Trail.Clear();
    }

    internal void Settled()
    {
        if (With is { } f) Says(One(f, f.Kind.Sits), false);
    }

    internal void GetsUp(double x, double y)
    {
        if (With is not { } f) return;
        (f.Act, f.For) = (FriendAct.Follows, 0);
        if (f.Body.Overlaps(s.World, x, y)) Beside(f);
        else f.StandAt(x, y);
    }

    /// <summary>How much harder the player's digging goes for having them near.</summary>
    public double Digs => With is { Alive: true } f && f.Kind.Digs != 1 && Far2(f, s.Player) < 5.0 * TS * 5 * TS ? f.Kind.Digs : 1;

    /// <summary>True for one who can be hit, and is gone for.</summary>
    public bool Fights => With is { Alive: true, Act: FriendAct.Follows or FriendAct.Strikes or FriendAct.Waits };

    /// <summary>One tick, after the creatures have moved.</summary>
    public void Step(double dt)
    {
        if (With is not { } f) return;
        f.BeginTick(dt);
        f.For += dt;
        if (f.Rest > 0) f.Rest = Math.Max(0, f.Rest - dt);
        if (!f.Alive && f.Act is not (FriendAct.Down or FriendAct.Rises or FriendAct.Leaves))
        {
            (f.Act, f.For, f.After) = (FriendAct.Down, 0, 0);
            Says(One(f, f.Kind.Down), true);
        }
        double hours = s.Tavern.Hours;
        switch (f.Act)
        {
            case FriendAct.Down:
                Halt(f, dt);
                if (f.For < DownFor && (f.For < DownAtLeast || Threat(f, 7) != null)) break;
                (f.Act, f.For, f.Health, f.SafeFor) = (FriendAct.Rises, 0, f.MaxHealth * RisesWith, 1.6);
                Says(One(f, f.Kind.Up), true);
                break;
            case FriendAct.Rises:
                Halt(f, dt);
                if (f.For >= RisesFor) (f.Act, f.For) = (FriendAct.Follows, 0);
                break;
            case FriendAct.Leaves:
                // At the tavern they are simply at home again, once they have said what they say.
                if (s.Tavern.IsHome(f) ? f.For > TavernTalk.Lasts(f.Kind.Goes) && s.Tavern.TakesBack(f) : Away(f, dt)) With = null;
                break;
            case FriendAct.Sits:
                if (hours >= f.Until) Go();
                break;
            case FriendAct.Strikes:
                Halt(f, dt);
                Strike(f);
                break;
            default:
                if (hours >= f.Until && f.Calm > 2)
                {
                    Go();
                    break;
                }
                if (!f.Warned && f.Until - hours is > 0 and < 1)
                {
                    f.Warned = true;
                    Says(f.Kind.Soon, true);
                }
                if (!Fight(f, dt))
                {
                    if (f.Act == FriendAct.Waits) Halt(f, dt);
                    else Follow(f, dt);
                    Chats(f);
                }
                break;
        }
        f.Calm = f.After != 0 ? 0 : f.Calm + dt;
        if (f.Alive && f.Calm > CalmAfter) f.Health = Math.Min(f.MaxHealth, f.Health + Mends * dt);
    }

    // They stand, and what threw them back dies away.
    void Halt(Friend f, double dt) => f.Body.Step(s.World, 0, 0, Body.Drag, dt);

    // Now and then, while nothing is the matter, they say something of themselves.
    void Chats(Friend f)
    {
        if (s.Clock < f.NextWords || f.Calm < 6 || s.Tavern.Talking || s.Tavern.Here) return;
        f.NextWords = s.Clock + f.Chance.Between(50.0, 95.0);
        Says(One(f, f.Kind.Way), false);
    }

    static string One(Friend f, string[] of) => of[f.Chance.Below(of.Length)];

    void Says(string words, bool aloud) => Said?.Invoke(new FriendWord(words, aloud));

    void Tell(FriendMoment moment, double x, double y) => Told?.Invoke(moment, x, y);

    /// <summary>Puts back what a save says of them.</summary>
    public void Resume(Friend? friend) => With = friend;

    /// <summary>All of them that decides what comes next, mixed into a hash; nothing while there is nobody.</summary>
    internal ulong Mixed(ulong h)
    {
        if (With is not { } f) return h;
        h = Hashing.Mix(h, ((ulong)(uint)f.Kind.Who << 48) | ((ulong)(uint)f.Act << 40) | ((ulong)(uint)f.Heading << 36) | ((ulong)(uint)f.Spell << 32) | f.Chance.State);
        h = Hashing.Mix(h, ((ulong)(uint)f.After << 32) | ((ulong)(f.Told & 0xFFFFFF) << 4) | (f.Landed ? 1u : 0) | (f.Warned ? 2u : 0));
        foreach (double v in (ReadOnlySpan<double>)[f.Body.X, f.Body.Y, f.Body.VX, f.Body.VY, f.Health, f.SafeFor, f.FlashFor, f.Until, f.For, f.Rest, f.Calm, f.WayX, f.WayY, f.Walked, f.Stuck, f.NextWords, f.NextCall]) h = Hashing.Mix(h, v);
        foreach ((int x, int y) in f.Trail) h = Hashing.Mix(h, ((ulong)(uint)x << 32) | (uint)y);
        foreach ((int x, int y) in f.Back) h = Hashing.Mix(h, ((ulong)(uint)x << 32) | (uint)y);
        return h;
    }
}
