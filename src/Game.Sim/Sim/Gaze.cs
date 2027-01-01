// Gaze: where a creature looks while it is after somebody (decision 0259; the owner, 31 December 2026: "Sometimes enemies don't look at the player? They look down?" and "Can we fix nicely without some clunky one-off logic? Just a robust setup?"). There is one rule for all of them, in this one place, once a tick for each,
// after whatever it does has been done: it looks at whoever it is after. Nothing it does turns it by itself, and so nothing can forget to; up to then each of its states did, and three of them (struck, springing back, coming out of a blow) did not, so that it looked past whoever struck it, for seconds.
//
// It looks elsewhere only
//   while its blow is on its way         from when that can no longer be turned until a moment after it has landed, it looks where it goes: whoever steps aside is missed
//   where it says so itself (Mob.Looks)  every tick anew, and whatever it is doing: a beast looks where it walks, whoever really runs shows its back, and one that mends somebody looks at them. (For a day only some of its states were asked, and running away was none of them, so that whoever ran kept whatever side it
//                                        had: the owner, 1 January 2027: "Beets looking at the player when fleeing".)
//   if it can look at nothing            blind, dazed, shut up in its shell, a cloak on the floor
//
// Who is after nobody looks as its way or its place has it (Idle.cs, Camps.Folk.cs). How soon it turns, and how far aside they must be, is Mob.Turn's.

using Game.Content;

namespace Game.Sim;

public static class Gaze
{
    /// <summary>How long after its blow has landed it looks up from it, in seconds, though it is not done yet: what it is drawn by, too.</summary>
    public const double LooksUpAfter = 0.16;

    internal static void Step(Mob mob, GameSession s)
    {
        // (And a cloak on the floor has no face: decision 0274.)
        if (mob.Blind || mob.ShutUp || mob.Does == Ploy.Dazed || mob.State is MobState.Dying or MobState.Fallen || Sink.Flat(mob)) return;
        bool after = s.Player.Alive && mob.State is MobState.Chase or MobState.Attack or MobState.Stagger or MobState.Calls or MobState.Blinks or MobState.Climbs or MobState.Sinks;
        if (mob.State == MobState.Attack && Attack.IsSet(mob)) mob.Face(mob.Strike.X, mob.Strike.Y);
        else if (mob.Looks is { } way) mob.Turn(way.X, way.Y);
        else if (after)
        {
            Body to = s.Company.QuarryOf(mob, out _).Body;
            mob.Turn(to.X - mob.Body.X, to.Y - mob.Body.Y);
        }
    }
}
