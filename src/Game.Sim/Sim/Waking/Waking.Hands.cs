// The waking stone's hands (Waking.cs is the hub; decision 0122). One hand at a time comes up, hangs over the player and goes where they go; then it chooses the tile they are on, and falls on it.
// The slab breaks, moss grows out of it, and the hand sticks in it for some moments, its cuff in reach of a pick. When one cuff is off, the other hand is quicker and falls twice. With both off the
// stone bows. If nobody makes use of that, it strikes twice more with bare hands and bows again.

using Engine;
using Game.Content;
using Game.Worlds;

namespace Game.Sim;

public sealed partial class Waking
{
    /// <summary>How high a hand hangs over whoever it is after, in art pixels.</summary>
    public const double High = 58;

    /// <summary>Seconds a hand takes to come up and over, to choose, and to fall.</summary>
    public const double LiftsFor = 0.75, AimsFor = 0.42, FallsFor = 0.12;

    /// <summary>Seconds it hangs over the player, and as the second hand; seconds it sticks in the floor with a cuff on, without one, and between its two falls.</summary>
    public const double HoversFor = 0.95, HoversSoon = 0.55, SticksFor = 2.7, SticksBare = 1.4, SticksShort = 0.4;

    /// <summary>How fast it follows the player, in art pixels a second: faster than anybody walks.</summary>
    public const double Follows = 150;

    /// <summary>What a hand does to whoever is under it.</summary>
    public const double FallHarm = 22, FallPush = 210;

    // Where a hand rests: beside the stone, a little before it.
    static double RestX(WakingState st, int hand) => st.X + (hand == 0 ? -38 : 38);
    static double RestY(WakingState st) => st.Y + 1;

    static void Put(StoneHand hand, double x, double y, double up) => (hand.X, hand.Y, hand.Up, hand.PreviousX, hand.PreviousY, hand.PreviousUp) = (x, y, up, x, y, up);

    static void Do(StoneHand hand, HandAct act) => (hand.Act, hand.For, hand.FromX, hand.FromY, hand.FromUp) = (act, 0, hand.X, hand.Y, hand.Up);

    // It stands at home: when both hands are at rest and its moment has passed, one goes up; or it bows.
    void Fists(WakingState st)
    {
        if (st.Rest > 0 || st.Hands[0].Act != HandAct.Rests || st.Hands[1].Act != HandAct.Rests) return;
        bool west = st.Hands[0].Cuff > 0, east = st.Hands[1].Cuff > 0;
        if (!west && !east && st.Turn >= 2)
        {
            // Both cuffs off: at once (Struck), and then after every two blows of its bare hands.
            Do(st, StoneAct.Bows);
            Tell(StoneMoment.Grinds, st.X, st.Y);
            return;
        }
        // The hand that did not strike last, unless only the other is still bound.
        int hand = st.Hand == 0 ? 1 : 0;
        if (west != east) hand = west ? 0 : 1;
        if (west || east) st.Turn = 0;
        st.Hand = hand;
        st.Hands[hand].Again = west != east ? 1 : 0;
        Do(st.Hands[hand], HandAct.Lifts);
        Tell(StoneMoment.Grinds, st.Hands[hand].X, st.Hands[hand].Y, 0.7);
    }

    void Hands(WakingState st, double dt)
    {
        for (int k = 0; k < 2; k++)
        {
            StoneHand hand = st.Hands[k];
            hand.For += dt;
            Hand(st, k, hand, dt);
        }
    }

    void Hand(WakingState st, int k, StoneHand hand, double dt)
    {
        double pace = Pace(st);
        Body body = s.Player.Body;
        switch (hand.Act)
        {
            case HandAct.Rests:
                // It goes where the stone goes.
                (hand.X, hand.Y, hand.Up) = (RestX(st, k), RestY(st), st.Lift * 0.8);
                break;
            case HandAct.Lifts:
            {
                bool again = hand.FromUp == 0 && hand.Again == 0 && Alone(st, k);
                double u = Math.Min(1, hand.For * pace / (again ? LiftsFor * 0.45 : LiftsFor)), e = Eased(u);
                (hand.X, hand.Y, hand.Up) = (hand.FromX + (body.X - hand.FromX) * e, hand.FromY + (body.Y + 3 - hand.FromY) * e, hand.FromUp + (High - hand.FromUp) * e);
                if (u >= 1) Do(hand, HandAct.Hovers);
                break;
            }
            case HandAct.Hovers:
            {
                Toward(hand, body.X, body.Y + 3, Follows * dt);
                if (hand.For * pace < (Alone(st, k) ? HoversSoon : HoversFor)) break;
                (hand.TileX, hand.TileY) = (Num.FloorToInt(body.X / World.TS), Num.FloorToInt(body.Y / World.TS));
                Do(hand, HandAct.Aims);
                break;
            }
            case HandAct.Aims:
                // Over the middle of its tile, and a little higher, as an arm draws back.
                Toward(hand, (hand.TileX + 0.5) * World.TS, (hand.TileY + 1) * World.TS - 1, Follows * dt);
                hand.Up = High + 6 * Math.Min(1, hand.For / AimsFor);
                if (hand.For * pace >= AimsFor) Do(hand, HandAct.Falls);
                break;
            case HandAct.Falls:
            {
                double u = Math.Min(1, hand.For / FallsFor);
                (hand.X, hand.Y, hand.Up) = ((hand.TileX + 0.5) * World.TS, (hand.TileY + 1) * World.TS - 1, hand.FromUp * (1 - u * u));
                if (u < 1) break;
                hand.Up = 0;
                Fell(st, hand);
                break;
            }
            case HandAct.Sticks:
                if (hand.For * pace < (hand.Again > 0 ? SticksShort : hand.Cuff > 0 ? SticksFor : SticksBare)) break;
                if (hand.Again > 0)
                {
                    hand.Again--;
                    Do(hand, HandAct.Lifts);
                }
                else Do(hand, HandAct.Returns);
                break;
            case HandAct.Returns:
            {
                double u = Math.Min(1, hand.For / 0.6), e = Eased(u);
                (hand.X, hand.Y, hand.Up) = (hand.FromX + (RestX(st, k) - hand.FromX) * e, hand.FromY + (RestY(st) - hand.FromY) * e, hand.FromUp * (1 - e) + 15 * 4 * u * (1 - u));
                if (u < 1) break;
                Do(hand, HandAct.Rests);
                st.Rest = 0.45 / pace;
                break;
            }
        }
    }

    // Whether the other hand's cuff is off already and this one's is not: it is quicker then, and falls twice.
    static bool Alone(WakingState st, int hand) => st.Hands[1 - hand].Cuff <= 0 && st.Hands[hand].Cuff > 0;

    static double Eased(double u) => u * u * (3 - 2 * u);

    static void Toward(StoneHand hand, double x, double y, double most)
    {
        double dx = x - hand.X, dy = y - hand.Y, far = Math.Sqrt(dx * dx + dy * dy);
        if (far <= most) (hand.X, hand.Y) = (x, y);
        else (hand.X, hand.Y) = (hand.X + dx / far * most, hand.Y + dy / far * most);
    }

    // A hand has come down on its tile: whoever is on it is struck, the slab breaks, and moss grows from there.
    void Fell(WakingState st, StoneHand hand)
    {
        Do(hand, HandAct.Sticks);
        st.Turn++;
        double x = (hand.TileX + 0.5) * World.TS, y = (hand.TileY + 0.5) * World.TS;
        Tell(StoneMoment.Falls, x, y);
        if (s.Player.Body.Covers(hand.TileX, hand.TileY)) Crush(x, y, World.TS, FallHarm, FallPush);
        ushort ground = s.World.GetTile(TileLayer.Ground, hand.TileX, hand.TileY);
        ushort broken = ground switch { Tiles.TempleFloor => Tiles.TempleFloorBroken, Tiles.TempleFloorBroken => Tiles.TempleFloorRuined, Tiles.OldPaving => Tiles.OldPavingBroken, _ => ground };
        if (broken != ground) s.World.SetTile(TileLayer.Ground, hand.TileX, hand.TileY, broken);
        // What stands there is broken: a pot, a torch.
        ushort obj = s.World.GetTile(TileLayer.Object, hand.TileX, hand.TileY);
        if (obj != Tiles.None && !Tiles.Of(obj).Unseen && Tiles.Of(obj).Health is > 0 and < 100) s.Digging.Strike(hand.TileX, hand.TileY, 1000);
        st.Swells.Add(new Swell(hand.TileX + 0.5, hand.TileY + 0.5, 0.3, 2.6, 3, 4));
        if (st.Swells.Count > 8) st.Swells.RemoveAt(0);
    }
}
