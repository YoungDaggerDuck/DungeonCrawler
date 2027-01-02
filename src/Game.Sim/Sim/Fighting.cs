// Fighting (engine guide §8.5): what can be hit, what near a place can be hit, placing a blow's reach, and the
// one function that lands a hit, for blows, shots and bursts alike.
//
// Each tick the circles that can be hit are put into a grid of buckets, four tiles a side, and every reach
// asks only the buckets it touches.

using Engine;
using Game.Content;
using Game.Worlds;

namespace Game.Sim;

public sealed partial class Fighting(GameSession s)
{
    /// <summary>Seconds after a hit in which the player cannot be hit again, and a creature.</summary>
    public const double PlayerSafeFor = 0.6, CreatureSafeFor = 0.12;

    /// <summary>Seconds a being that was hit shows it: white first, then red (decision 0237).</summary>
    public const double FlashFor = 0.18;

    const int Bucket = 4 * World.TS;

    /// <summary>How near its middle to the striker's a target is on top of them, and hit whichever way they strike, in tiles.</summary>
    public const double OnTop = 0.45;

    readonly Dictionary<(int, int), List<Being>> buckets = [];
    readonly List<List<Being>> spare = [];
    readonly List<Being> found = [];

    /// <summary>Raised once for every hit that lands.</summary>
    public event Action<HitLanded>? Landed;

    /// <summary>Raised for one that has mended another of its own, or made it furious (decision 0257): who, whom, and whether it was mended.</summary>
    public event Action<Mob, Mob, bool>? Helped;
    internal void Helps(Mob mob, Mob other, bool mends) => Helped?.Invoke(mob, other, mends);

    /// <summary>Raised for one that has just gone from one place to another without walking there (decision 0259): who, and from where.</summary>
    public event Action<Mob, double, double>? Blinked;
    internal void Went(Mob mob, double fromX, double fromY) => Blinked?.Invoke(mob, fromX, fromY);

    /// <summary>Raised for one that has just got some of somebody's life (decision 0275): who, whose, and how much.</summary>
    public event Action<Mob, Being, double>? Drained;

    /// <summary>What has been taken from somebody goes to whoever took it.</summary>
    internal void Gives(Mob taker, Being from, double much)
    {
        if (!taker.Alive || much <= 0) return;
        taker.Health = Math.Min(taker.MaxHealth, taker.Health + much);
        Drained?.Invoke(taker, from, much);
    }

    /// <summary>Raised for one that is knocked off its feet (decision 0284), and for how long it lies there.</summary>
    public event Action<Mob, double>? Floored;

    /// <summary>Somebody has been hit by what is poisoned, or knocks them over: poison for so many seconds, and the ground for so many. (Who is dead already, or of stone or clay, no poison does anything to; and nobody of any size falls over.)</summary>
    internal void Lays(Mob mob, double venom, double floors)
    {
        if (!mob.Alive) return;
        if (venom > 0 && mob.Kind is { OfStone: false, Brittle: false } && !TheDead.Has(mob.Kind.Id)) mob.VenomedFor = Math.Max(mob.VenomedFor, venom);
        if (floors <= 0 || mob.Kind.Steady || mob.Kind.Boss) return;
        mob.FallsOver(floors);
        Floored?.Invoke(mob, floors);
    }

    /// <summary>Raised for one that a shield has stopped (decision 0256).</summary>
    public event Action<Mob>? Warded;

    /// <summary>Fills the buckets with every being that is alive. Done once at the start of each tick.</summary>
    public void Gather()
    {
        foreach (List<Being> list in buckets.Values)
        {
            list.Clear();
            spare.Add(list);
        }
        buckets.Clear();
        Put(s.Player);
        if (s.Company.Fights) Put(s.Company.With!);
        foreach (Mob mob in s.Mobs.All) Put(mob);
        if (s.Dare.State != null) s.Dare.Stand(Put);
        s.Gulps.Stand(Put);
        s.Kit.Stand(Put);

        void Put(Being being)
        {
            if (!being.Alive || being is Mob { Inside: true }) return;
            var key = (Num.FloorToInt(being.Body.X / Bucket), Num.FloorToInt(being.Body.Y / Bucket));
            if (!buckets.TryGetValue(key, out List<Being>? list))
            {
                list = spare.Count > 0 ? spare[^1] : [];
                if (spare.Count > 0) spare.RemoveAt(spare.Count - 1);
                buckets[key] = list;
            }
            list.Add(being);
        }
    }

    /// <summary>
    /// The beings whose middles are in the buckets a box touches, in the order of their numbers: everything
    /// that could be met there. The list is reused: read it before asking again.
    /// </summary>
    public List<Being> Near(double x0, double y0, double x1, double y1)
    {
        found.Clear();
        // A bucket more all round, for circles whose middle is in the next bucket.
        int bx0 = Num.FloorToInt(Math.Min(x0, x1) / Bucket) - 1, bx1 = Num.FloorToInt(Math.Max(x0, x1) / Bucket) + 1;
        int by0 = Num.FloorToInt(Math.Min(y0, y1) / Bucket) - 1, by1 = Num.FloorToInt(Math.Max(y0, y1) / Bucket) + 1;
        for (int by = by0; by <= by1; by++)
            for (int bx = bx0; bx <= bx1; bx++)
                if (buckets.TryGetValue((bx, by), out List<Being>? list)) found.AddRange(list);
        found.Sort(static (a, b) => a.Id.CompareTo(b.Id));
        return found;
    }

    // How far aside of where they aim a cut is felt, as the cosine of it: eighty degrees to either side; and from how large a reach on, in tiles, a wall between them and somebody is asked after.
    const double CutAside = 0.174, ThroughNothing = 1.2;

    /// <summary>
    /// Places a blow's reach in front of the one who strikes, towards (dirX, dirY), and hits everything hostile
    /// whose circle it touches, once. Nothing behind the striker is hit. It gives back how many were hit.
    /// </summary>
    public int Blow(Being striker, BlowKind blow, double dirX, double dirY) => Felt(striker, blow, dirX, dirY, null, 1, null);

    // The same for a blade on its way (Fighting.Blades.cs): `on` is how far it has got, `side` which way round it goes, and `hit` holds the numbers of those it has hit, who are not hit again.
    int Felt(Being striker, BlowKind blow, double dirX, double dirY, double? on, int side, List<int>? hit)
    {
        double length = Math.Sqrt(dirX * dirX + dirY * dirY);
        if (length < 1e-9) (dirX, dirY, length) = (0, 1, 1);
        (dirX, dirY) = (dirX / length, dirY / length);
        double ahead = blow.Round ? 0 : blow.Ahead * World.TS, radius = blow.Radius * World.TS;
        // A thrust is felt all the way out (decision 0196), as far as the first wall.
        double far = blow.Reaches > blow.Ahead ? Open(striker.Body.X, striker.Body.Y, dirX, dirY, ahead, blow.Reaches * World.TS) : ahead;
        if (on is { } out_ && far > ahead) far = Math.Min(far, ahead + (blow.Reaches * World.TS - ahead) * out_);
        // A sword's cut is felt by everybody before them, as far as its blade is seen to go (decision 0244).
        double sweeps = blow.Sweeps * World.TS;
        if (sweeps > 0) (ahead, far, radius) = (0, 0, sweeps);
        double cx = striker.Body.X + dirX * ahead, cy = striker.Body.Y + dirY * ahead, ex = striker.Body.X + dirX * far, ey = striker.Body.Y + dirY * far;

        int hits = 0;
        foreach (Being target in Near(Math.Min(cx, ex) - radius, Math.Min(cy, ey) - radius, Math.Max(cx, ex) + radius, Math.Max(cy, ey) + radius).ToArray())
        {
            // (A net is for those of Netted.cs alone, and whatever else the player strikes with is the end of one: decision 0270.)
            bool small = striker is Player && target is Mob thing && Nets.Holds(thing);
            if (target == striker || (small || blow.Nets ? !small : !Sides.Hostile(striker.Side, target.Side)) || hit?.Contains(target.Id) == true) continue;
            if (far > ahead)
            {
                double along = Math.Clamp((target.Body.X - striker.Body.X) * dirX + (target.Body.Y - striker.Body.Y) * dirY, ahead, far);
                (cx, cy) = (striker.Body.X + dirX * along, striker.Body.Y + dirY * along);
            }
            double tx = target.Body.X - cx, ty = target.Body.Y - cy, reach = radius + target.HurtRadius + (blow.Nets ? Nets.Wide : 0);
            if (tx * tx + ty * ty > reach * reach) continue;
            // In front of the striker: what is behind them is not hit, however wide the reach. A blow that hits all round
            // asks nothing of that, nor does the player's on what has them inside it, or has come down on top of them (decision 0114).
            double sx = target.Body.X - striker.Body.X, sy = target.Body.Y - striker.Body.Y, near = OnTop * World.TS;
            bool onTop = sx * sx + sy * sy < near * near, about = blow.Round || onTop;
            if (!about && sx * dirX + sy * dirY <= (sweeps > 0 ? CutAside * Math.Sqrt(sx * sx + sy * sy) : 0)) continue;
            // What reaches as far as that does not go through rock.
            if (radius > ThroughNothing * World.TS && Collision.FirstTile(s.World, striker.Body.X, striker.Body.Y, target.Body.X, target.Body.Y, Layers.Terrain) != null) continue;
            // A blade that goes round has not come to everybody yet.
            if (on is { } at && !onTop && blow.Reaches <= 0 && ComesTo(sx, sy, dirX, dirY, side, blow.Blade!.From, target.HurtRadius) > at) continue;
            if (small)
            {
                // No blade stops at a butterfly.
                hit?.Add(target.Id);
                if (!blow.Nets) Land(target, new Hit(1, dirX * 60, dirY * 60, striker));
                else
                {
                    s.Nets.Catches((Player)striker, (Mob)target);
                    hits++;
                }
                continue;
            }
            if (!Strikes(striker, blow, target, dirX, dirY, tx, ty)) continue;
            hits++;
            hit?.Add(target.Id);
        }
        return hits;
    }

    // Whoever a blow has come to is hit by it. (tx, ty): where they are from its middle.
    bool Strikes(Being striker, BlowKind blow, Being target, double dirX, double dirY, double tx, double ty)
    {
        // The player's blows harm more as their melee goes up a level (decision 0035).
        double harm = blow.Harm * (striker is Player player ? player.Strikes * s.Feats.Harder(player, target) : striker is Mob { Fury: > 0 } ? Mob.FuryHits : 1);
        // Deeper in a back (decision 0196): a creature that looks the way the blow goes does not see it come.
        bool deep = blow.Behind > 1 && target is Mob { Heading: var looks } && Seen(looks, dirX, dirY) > 0.5;
        if (deep) harm *= blow.Behind;
        // All round is away from the middle of it.
        (double pushX, double pushY) = (dirX, dirY);
        if (blow.Round)
        {
            double away = Math.Sqrt(tx * tx + ty * ty);
            if (away > 1e-6) (pushX, pushY) = (tx / away, ty / away);
        }
        double had = target.Health;
        if (!Land(target, new Hit(harm, pushX * blow.Push, pushY * blow.Push, striker, Breaks: blow.Breaks, Deep: deep, Ails: blow.Ails, AilsFor: blow.AilsFor, Cracks: blow.Cracks, Cleaves: blow.Cleaves))) return false;
        if (blow.Drains > 0 && striker is Mob taker)
        {
            Gives(taker, target, (had - target.Health) * blow.Drains);
            s.Sounds.At(Cues.LifeGoes, target.Body.X, target.Body.Y);
        }
        if (blow.Binds > 0 && target is Mob { Alive: true, Kind.Flies: false } tied) tied.BoundFor = Math.Max(tied.BoundFor, blow.Binds);
        if (target is Mob hurt) Lays(hurt, blow.Venom, blow.Floors);
        if (striker is Player who) s.Feats.Met(who, target, dirX, dirY);
        return true;
    }

    // How far a thrust goes, from so far out to so far at the most, before there is a wall, in art pixels.
    double Open(double x, double y, double dirX, double dirY, double from, double most)
    {
        for (double at = from; at < most; at += World.TS / 4.0)
            if (s.World.IsWall(Num.FloorToInt((x + dirX * at) / World.TS), Num.FloorToInt((y + dirY * at) / World.TS))) return at;
        return most;
    }

    // How much of a way is the way somebody looks: 1 for the same, −1 for the other way.
    static double Seen(Heading looks, double dirX, double dirY) => looks switch { Heading.East => dirX, Heading.West => -dirX, Heading.South => dirY, _ => -dirY };

    /// <summary>
    /// What a hit does (engine guide §8.5), for blows, shots and bursts alike. It gives back whether the hit landed.
    ///   1. Refuse if the target cannot be hit: dead, not hostile, in the air, or inside its moment of safety.
    ///   2. Work out the harm: base − 0.75 × armour, never under a quarter of the base, times a random 0.9 to 1.1.
    ///   3. Take it from health; a last blow may be spared by what is worn (ItemKind.Spares). Push the target back. Flash it. Let it do what it does of its own. Remember who did it.
    ///   4. Raise one event.
    /// </summary>
    public bool Land(Being target, in Hit hit)
    {
        if (!target.Alive || !hit.Within && (target.Airborne || target.SafeFor > 0 || target is Mob { Perched: true } && !hit.Flies)) return false;
        if (hit.By != null && !Sides.Hostile(hit.By.Side, target.Side) && !(hit.By is Player && target is Mob mob && Nets.Holds(mob))) return false;
        // Stone feels nothing, and a vase that has mended takes one blow (decision 0284).
        if (target is Player keeps && !hit.Within && s.Trinkets.Keeps(keeps, hit)) return false;
        // One in so many goes past whoever wears a dragonfly (decision 0211). Chance is asked only then, here as below.
        if (target is Player { Bag.Misses: > 0 and var misses } quick && !hit.Slight && !hit.Within && s.Random.Below(misses) == 0)
        {
            quick.SafeFor = Math.Max(quick.SafeFor, PlayerSafeFor / 2);
            s.Trinkets.Tell(TrinketMoment.Misses, quick.Body.X, quick.Body.Y);
            return false;
        }

        // What comes from where one with a shield looks does nothing to it (decision 0256), but ring.
        if (!hit.Cleaves && target is Mob { Kind.Shielded: true } warded && warded.Wards(hit))
        {
            (warded.Body.VX, warded.Body.VY, warded.SafeFor) = (warded.Body.VX + 0.4 * hit.PushX, warded.Body.VY + 0.4 * hit.PushY, 0.12);
            s.Sounds.At(Cues.ShieldRings, warded.Body.X, warded.Body.Y);
            Warded?.Invoke(warded);
            return false;
        }

        double harm = hit.Within ? hit.Harm : Math.Max(hit.Harm - (hit.Cleaves ? 0 : 0.75 * target.Armour), hit.Harm * 0.25) * s.Random.Between(0.9, 1.1), had = target.Health;
        harm *= target.Suffers(hit);
        int stood = target is Mob { Kind.Stacked: > 0 } stack ? stack.Pieces : 0;
        if (target is Mob { Camp: > 0 } thief) s.Camps.Angers(thief.Camp);
        // One hit in so many counts double for whoever wears a topaz (decision 0205). Chance is asked only then.
        bool twice = hit.By is Player { Bag: var rings } && rings.FromRings(RingGift.Twice) is > 0 and var share && s.Random.Between(0.0, 1.0) < share;
        // And one in every five does for whoever wears an echo stone.
        if (hit.By is Player echoing && s.Trinkets.Echoes(echoing, target.Body.X, target.Body.Y)) twice = true;
        if (twice) harm *= 2;
        target.Health = Math.Max(0, target.Health - harm);
        // Chance is asked only where something is worn that asks for it, so that nobody else's luck turns on it.
        if (!target.Alive && target is Player { Bag.Spares: > 0 and var spares } spared && s.Random.Below(spares) == 0)
        {
            spared.Health = Player.PerHeart;
            s.Sounds.At(Cues.MoleEats, spared.Body.X, spared.Body.Y);
            s.Note(new Note(NoteKind.Spared, "The mole ate that one"));
        }
        if (!target.Alive && target is Player held) s.Trinkets.HoldsUp(held);
        if (target is not Player { Bag.Firm: true })
        {
            target.Body.VX += hit.PushX;
            target.Body.VY += hit.PushY;
        }
        // (What comes again and again and is within them already reddens them, and no more: or they would be white all the while.)
        target.FlashFor = hit.Slight && hit.Within ? FlashFor * 0.55 : FlashFor;
        if (!hit.Slight) target.SafeFor = Math.Max(target.SafeFor, target is Player safe ? PlayerSafeFor * (1 + safe.Bag.Of(static k => k.SafeLonger)) : target.Side == Side.Player ? PlayerSafeFor : CreatureSafeFor);
        target.LastHitBy = hit.By;
        if (hit.By is Player && target is Mob { Kind.Id: var struckKind } && TheDead.Has(struckKind) && s.Player.Bag.Has(Trick.Buried)) s.Trinkets.IsKnown();
        bool putOff = hit.Breaks && target is Mob { WindingUp: true, Alive: true, Kind.Steady: false };
        bool drew = target is Mob holds && Reap.Out(holds);
        target.WasHit(hit);
        if (drew && target is Mob lets && !Reap.Out(lets)) Reap.Parts(lets, s);
        if (target is Mob struck) Ploys.WasStruck(struck, s, hit);
        if (target is Mob { Kind.Rouses: > 0 } keeper) Rousing.GoesOut(keeper, s);
        if (target is Player { Alive: true } stung)
        {
            if (!hit.Within) s.Trinkets.Struck(stung, hit.By);
            stung.Suffer(hit.Ails, hit.AilsFor);
        }

        // (What one on another is struck off it goes as it would itself.)
        bool less = target is Mob { Alive: true } still && still.Pieces < stood;
        s.Sounds.At(target.Alive ? hit.Within ? Cues.Smarts : less ? target.Voice.Dies : target.Voice.Hurt : target.Voice.Dies, target.Body.X, target.Body.Y);
        Landed?.Invoke(new HitLanded(target, hit.By, harm, !target.Alive, hit.Deep || twice, putOff));
        if (!target.Alive && target is Mob gone) s.Herbal.Fell(gone);
        // The queen of the slimes sheds two small ones with each quarter of her that goes (decision 0158).
        if (target is Mob { Alive: true } whole && Creatures.Named(whole.Kind.Sheds) is { } small)
            for (int k = Quarters(had, whole) - Quarters(whole.Health, whole); k > 0; k--) Die.Split(whole, small, 2, s);
        if (!target.Alive && target is Mob fallen && hit.By?.Side == Side.Player)
        {
            // Whoever wears a captain's hat is paid for it, one time in two (decision 0168). Chance is asked only then.
            if (hit.By is Player { Bag: var worn } && worn.Shore.Coins is > 0 and var oneIn && s.Random.Below(oneIn) == 0) s.Drops.Burst(Items.Coin, s.Random.Between(1, 3), fallen.Body.X, fallen.Body.Y);
            s.Tavern.Fell(fallen.Kind);
            s.Errands.Fell(fallen.Kind);
        }
        return true;
    }

    // How many quarters of a creature's health there are still something of.
    static int Quarters(double health, Mob mob) => (int)Math.Ceiling(4 * health / mob.Kind.Health);
}
