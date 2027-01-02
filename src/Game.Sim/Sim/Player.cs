// The player: a being that walks where the intents say, faces the way it goes or the way it works, and uses
// what it holds towards where it aims.
//   A thing that places a tile is put down on the tile aimed at, within reach (Building).
//   A bow looses a shot towards the aim point (Flight).
//   An offering is laid on the altar it is made for (Waking.Offer).
//   A tool or a weapon strikes a blow towards the aim point (Fighting). If the blow hits no creature and the
//   tool can dig, it strikes the tile aimed at, within reach (Digging).
// When its health is gone it lies where it fell for a moment, and then wakes where it started.
// What it carries is in its bag (Bag.cs), whose first row is the hotbar it holds from, and what it wears is in
// the bag's gear slots: its armour. A tile too hard for the tool held is told to the player as a note.
// It has a second store, Glow (Content's GlowStore), which fills back by itself (decision 0033); and it gets
// better at what it does (decision 0035): experience in each skill, by use, gives levels, and each level a
// little more. A level gained is told as a note.

using Engine;
using Game.Content;
using Game.Worlds;

namespace Game.Sim;

public sealed partial class Player : Being
{
    /// <summary>Walking speed, in art pixels a second: four and a half tiles. Set by feel.</summary>
    public const double Speed = 72;

    /// <summary>How far from the middle of the body the middle of a tile may be and still be worked on, in art pixels.</summary>
    public const double Reach = 2.75 * World.TS;

    /// <summary>The seconds between putting one tile down and the next.</summary>
    public const double PlaceTime = 0.18;

    /// <summary>Seconds the player lies dead before waking, and seconds of safety once awake.</summary>
    public const double WakesAfter = 2.5, SafeOnWaking = 1.5;

    /// <summary>The health of a new player when whole, how much of it a heart is, and how many hearts may be given for good at the most (decision 0138).</summary>
    public const double MostHealth = 100, PerHeart = 10;
    public const int MostGiven = 10;

    readonly GameSession s;
    readonly double startX, startY;

    // A blow that has begun and not yet landed.
    Swing? swing;

    // The tick this hold of use began, or nothing while use is let go (decision 0066): a held use strikes no tile whose
    // time began since then (Growth.Began), so that holding on through a cut never clears what it left to grow back.
    long? heldSince;

    // True if this hold, or the last one once use is let go (its blow may still be on its way), began on a floor laid
    // (decision 0109): only such a hold takes floors up, so that breaking a wall or a fence in a house never tears up the
    // boards it stood on.
    bool heldFloor;

    // How many strokes of a row are struck, and with what (decision 0244).
    int inRow;
    ushort rowOf;

    // True once the last of what was in the hand when that hold began is used up: the rest of the hold does nothing, or a bare hand would pick up again what was just set down.
    bool heldSpent;

    /// <summary>Everything the player carries; the first row of its slots is the hotbar.</summary>
    public Bag Bag { get; } = new();

    /// <summary>The slot of the hotbar held, counted from 0.</summary>
    public int Slot { get; private set; }

    /// <summary>The tile a use would work on, if there is one within reach: the one aimed at, or, for whatever is not to be set down, the first block in the way of it (Reaching.cs). The client marks it.</summary>
    public (int X, int Y)? Target { get; private set; }

    /// <summary>Seconds until the next use.</summary>
    public double Wait { get; private set; }

    /// <summary>Seconds since the last strike, shot or placing: the client draws the swing from it.</summary>
    public double SinceUse { get; private set; } = 10;

    /// <summary>True while it is walking.</summary>
    public bool Walking { get; private set; }

    /// <summary>Seconds it has lain dead. 0 while it is alive.</summary>
    public double DeadFor { get; private set; }

    /// <summary>How many times it has died.</summary>
    public int Deaths { get; private set; }

    /// <summary>Its Glow (GlowStore): from 0 to GlowStore.Most, filling back by itself.</summary>
    public double Glow { get; set; } = GlowStore.Most;

    /// <summary>How many hearts have been given for good beside those of a new player.</summary>
    public int HeartsGiven { get; private set; }

    /// <summary>For how long after a blow nothing mends by itself, and every how many seconds it does then (ItemKind.Mends); and how long it is yet.</summary>
    public const double SoreFor = 6, MendsAfter = 1.5;
    public double Sore { get; private set; }

    // How long the set worn has been mending since it last gave health back; how much of a heart the rings worn have gathered; and how many hearts there are from them (decision 0205).
    double mending, ringMending;
    int heartsWorn;

    /// <summary>The place a compass points to: where they said home is, or else where they began (decision 0205).</summary>
    public (double X, double Y) Home => home ?? (startX, startY);

    /// <summary>Home is where they stand, from now on.</summary>
    internal void HomeIsHere() => home = (Body.X, Body.Y);
    (double X, double Y)? home;

    /// <summary>For how much longer they are well fed (decision 0145): a heart comes back of itself now and then.</summary>
    public double Fed { get; private set; }

    /// <summary>For how much longer they walk a third faster (decision 0146).</summary>
    public double Quick { get; private set; }

    /// <summary>What the last good meal does for them, and for how much longer (decision 0157).</summary>
    public MealKind Meal { get; private set; }
    public double MealFor { get; private set; }

    /// <summary>True while the last meal does something.</summary>
    /// <summary>They carry more light than they have, for so long: what a meal that does that would do, or a great glowcap's dust (decision 0213). It takes the place of a meal that does something else.</summary>
    internal void Shines(double seconds) => (Meal, MealFor) = (MealKind.Sight, Math.Max(seconds, Ate(MealKind.Sight) ? MealFor : 0));

    /// <summary>They have drunk something that does what a meal does, for so long: out of a kettle (decision 0215). It takes the place of what they ate last.</summary>
    internal void Drinks(MealKind what, double seconds) => (Meal, MealFor) = (what, seconds);

    public bool Ate(MealKind what) => MealFor > 0 && Meals.Does(Meal, what);

    /// <summary>They have eaten well: for so many seconds at least.</summary>
    public void Feed(double seconds) => Fed = Math.Max(Fed, seconds);

    /// <summary>Gives hearts for good, and makes the player whole.</summary>
    public void GiveHearts(int count)
    {
        HeartsGiven = Math.Min(MostGiven, HeartsGiven + Math.Max(0, count));
        MaxHealth = MostHealth + (HeartsGiven + heartsWorn) * PerHeart;
        if (Alive) Health = MaxHealth;
    }

    /// <summary>Gives health back, never past the most.</summary>
    public void Mend(double health)
    {
        if (Alive) Health = Math.Min(MaxHealth, Health + Math.Max(0, health));
    }

    // Experience in each skill, by the table's order (Content's Skills), and how far it has walked since the
    // last experience walking gave, in art pixels.
    readonly int[] experience = new int[Skills.All.Length];
    double walked;

    /// <summary>Experience in a skill.</summary>
    public int ExperienceIn(Skill skill) => experience[(int)skill];

    /// <summary>The level of a skill, from its experience.</summary>
    public int LevelIn(Skill skill) => Skills.LevelOf(experience[(int)skill]);

    /// <summary>What a skill's level gives now, as a multiplier, and the last meal with it.</summary>
    public double Times(Skill skill) => Skills.Times(skill, LevelIn(skill)) * (skill switch { Skill.Digging => Ate(MealKind.Digs), Skill.Melee or Skill.Ranged => Ate(MealKind.Blows), _ => false } ? 1 + Meals.Harder : 1)
        * (skill is Skill.Melee or Skill.Ranged && Drank(Draught.Berserk) ? Draughts.BerserkHits : 1);

    /// <summary>Gives experience in a skill; a level gained is told as a note, and heard.</summary>
    public void Train(Skill skill, int amount)
    {
        int before = LevelIn(skill);
        experience[(int)skill] = (int)Math.Min(int.MaxValue / 2, (long)experience[(int)skill] + Math.Max(0, amount));
        int after = LevelIn(skill);
        if (after <= before) return;
        s.Note(new Note(NoteKind.LevelUp, $"{Skills.All[(int)skill].Title} is now level {after}."));
        s.Sounds.At(Cues.LevelUp, Body.X, Body.Y);
    }

    public Player(GameSession session, double x, double y)
    {
        s = session;
        (startX, startY) = (x, y);
        Id = 0;
        Side = Side.Player;
        MaxHealth = Health = MostHealth;
        HurtRadius = 5;
        Body = new Body { X = x, Y = y, HalfW = 4, HalfH = 3 }; // the feet: 8 wide and 6 deep
        (PreviousX, PreviousY) = (x, y);
    }

    public ItemStack Held => Bag[Slot];

    /// <summary>Where the player wakes after dying: where the session started them.</summary>
    public (double X, double Y) Wake => (startX, startY);

    /// <summary>The player's whole state that decides what happens next: what a save holds of them.</summary>
    public PlayerState Keep()
    {
        var slots = new ItemStack[Bag.AllSlots];
        for (int i = 0; i < slots.Length; i++) slots[i] = Bag[i];
        return new PlayerState
        {
            X = Body.X, Y = Body.Y, VX = Body.VX, VY = Body.VY, Heading = Heading, Health = Health,
            SafeFor = SafeFor, FlashFor = FlashFor, Slot = Slot, Wait = Wait, SinceUse = SinceUse,
            DeadFor = DeadFor, Deaths = Deaths, Slots = slots, Lifted = Bag.Lifted, LiftedFrom = Bag.LiftedFrom, Swing = swing,
            Glow = Glow, Experience = [.. experience], Walked = walked, HeldSince = heldSince, HeldFloor = heldFloor, InRow = inRow, RowOf = rowOf, HeldSpent = heldSpent, DrawnFor = DrawnFor,
            SwallowedBy = SwallowedBy, Hearts = HeartsGiven, Mending = mending, RingMending = ringMending, Home = home, Fed = Fed, Quick = Quick, Meal = Meal, MealFor = MealFor, Sore = Sore,
            RavensSince = IsRavens ? RavensSince : null, RavensFrom = RavensFrom, RavensTo = RavensTo, RavensRest = ravensRest,
            Going = Going, Second = Second, GoingRest = goingRest, Draughts = Array.TrueForAll(draughts, static d => d <= 0) ? null : [.. draughts], LastDry = lastDry, RunFor = RunFor, StillFor = StillFor, Ailing = Array.TrueForAll(ailing, static d => d <= 0) ? null : [.. ailing],
        };
    }

    /// <summary>
    /// Puts the player back as they were kept: where they stand, how they are, what they carry, what they were
    /// doing. What a save could not say (a slot past the bag's end) is let go.
    /// </summary>
    public void Resume(PlayerState state)
    {
        Body.X = state.X;
        Body.Y = state.Y;
        Body.VX = state.VX;
        Body.VY = state.VY;
        Resume(state.Heading, state.SafeFor, state.FlashFor);
        HeartsGiven = Math.Clamp(state.Hearts, 0, MostGiven);
        for (int i = 0; i < Bag.AllSlots; i++)
            Bag.Put(i, state.Slots != null && i < state.Slots.Length ? state.Slots[i] : ItemStack.Empty);
        heartsWorn = (int)Bag.FromRings(RingGift.Hearts);
        MaxHealth = Math.Max(MaxHealth, MostHealth + (HeartsGiven + heartsWorn) * PerHeart);
        (mending, ringMending, home) = (state.Mending, state.RingMending, state.Home);
        (Going, Second, goingRest) = (state.Going, state.Second, state.GoingRest);
        (Fed, Quick, Meal, MealFor, Sore) = (state.Fed, state.Quick, state.Meal, state.MealFor, state.Sore);
        for (int k = 0; k < draughts.Length; k++) draughts[k] = state.Draughts != null && k < state.Draughts.Length ? Math.Clamp(state.Draughts[k], 0, 600) : 0;
        StillFor = state.StillFor;
        RunFor = state.RunFor;
        for (int k = 0; k < ailing.Length; k++) ailing[k] = state.Ailing != null && k < state.Ailing.Length ? Math.Clamp(state.Ailing[k], 0, Ailments.Longest) : 0;
        lastDry = state.LastDry;
        Health = Math.Min(state.Health, MaxHealth);
        Slot = Bag.IsHotbar(state.Slot) ? state.Slot : 0;
        (Wait, SinceUse, DeadFor, Deaths, swing) = (state.Wait, state.SinceUse, state.DeadFor, state.Deaths, state.Swing);
        Bag.Resume(state.Lifted, state.LiftedFrom);
        Armour = Bag.Armour;
        Glow = Math.Clamp(state.Glow, 0, GlowStore.Most);
        for (int i = 0; i < experience.Length; i++)
            experience[i] = state.Experience != null && i < state.Experience.Length ? Math.Max(0, state.Experience[i]) : 0;
        walked = Math.Clamp(state.Walked, 0, World.TS);
        (heldSince, heldFloor, heldSpent, SwallowedBy) = (state.HeldSince, state.HeldFloor, state.HeldSpent, state.SwallowedBy);
        (inRow, rowOf) = (state.InRow, state.RowOf);
        (DrawnFor, drawnWith) = (Math.Max(0, state.DrawnFor), Held.IsEmpty ? Items.None : Held.Item);
        (RavensSince, RavensFrom, RavensTo, ravensRest) = (state.RavensSince ?? -1, state.RavensFrom, state.RavensTo, state.RavensRest);
        Airborne = IsRavens || Going.Kind is GoingKind.Hauled or GoingKind.Tossed;
    }

    /// <summary>Puts the player somewhere at once, standing still: whatever threw them or pulled them is over (else a bounce cap they hopped on would have them back).</summary>
    public void StandAt(double x, double y)
    {
        if (IsGoing) (Going, Second, Airborne) = (default, default, false);
        (Body.X, Body.Y, Body.VX, Body.VY) = (x, y, 0, 0);
        (PreviousX, PreviousY) = (x, y);
    }

    public override BodySounds Voice => BodySounds.Player;

    /// <summary>
    /// How far through a stride the player is, from 0 to 1: a stride is a tile walked, and a foot comes down,
    /// heard, as each begins. It moves only as they walk, so a faster walk strides faster and standing still
    /// strides not at all. The client's figure bobs by it (Scene), so its footfalls and its steps agree.
    /// </summary>
    public double Stride => walked / World.TS;

    /// <summary>
    /// True on a tick the player walked and their body moved: what strides. Walking into a wall strides not,
    /// so the figure stands on the ground there. It is for the picture alone and decides nothing.
    /// </summary>
    public bool Striding { get; private set; }

    /// <summary>The number of the creature that has the player inside it (decision 0114), or 0.</summary>
    public int SwallowedBy { get; private set; }

    /// <summary>
    /// Takes the player into a creature that has come down on them, if its blow's reach finds them: until they are let go they
    /// go nowhere, and their blows land on what holds them. It gives back whether they were taken.
    /// </summary>
    internal bool Swallow(Mob by, BlowKind blow)
    {
        double dx = Body.X - by.Body.X, dy = Body.Y - by.Body.Y, reach = blow.Radius * World.TS + HurtRadius;
        if (!Alive || SwallowedBy != 0 || dx * dx + dy * dy > reach * reach) return false;
        SwallowedBy = by.Id;
        by.Grip = Hold.Grip;
        (Body.VX, Body.VY) = (0, 0);
        return true;
    }

    /// <summary>Inside something that is no creature of the list, by its number, or out of it again (0): the slime that ate a chest (Gulps.Loose.cs).</summary>
    internal void GoesInto(int what)
    {
        SwallowedBy = what;
        (Body.VX, Body.VY) = (0, 0);
    }

    // Let go of by what held them, or it is dead or gone: it is thrown off the way they face, and they a little back.
    void ComeOut()
    {
        foreach (Mob mob in s.Mobs.All)
        {
            if (mob.Id != SwallowedBy || !mob.Alive) continue;
            (double dx, double dy) = Heading switch { Heading.East => (1.0, 0.0), Heading.West => (-1.0, 0.0), Heading.South => (0.0, 1.0), _ => (0.0, -1.0) };
            (mob.Body.VX, mob.Body.VY) = (dx * 260, dy * 260);
            (Body.VX, Body.VY) = (-dx * 130, -dy * 130);
            mob.Rest = Math.Max(mob.Rest, 1.5);
        }
        SwallowedBy = 0;
    }

    public override void WasHit(in Hit hit)
    {
        Sore = SoreFor;
        if (Alive) return;
        // Killed: whatever it was doing stops.
        (DeadFor, Walking, Striding, Target, swing, heldSince, heldFloor, heldSpent, SwallowedBy) = (0, false, false, null, null, null, false, false, 0);
        Deaths++;
        (Going, Second, Airborne) = (default, default, false);
        Sore = 0;
        s.Angling.LetGo();
        MealFor = 0;
        Array.Clear(draughts);
        Recovers();
        (lastDry, OnWater) = (null, false);
        s.Packs.Leaves();
    }

    public void Step(in PlayerInput input, double dt)
    {
        (PreviousX, PreviousY) = (Body.X, Body.Y);
        Armour = Bag.Armour + (Ate(MealKind.Stout) ? Meals.Armour : 0) + (Braced ? BracedBy : 0); // what is worn now, the orders of this tick carried out
        // Hearts there are for as long as a ring is worn: they come empty, and what was in them goes with them.
        if ((int)Bag.FromRings(RingGift.Hearts) is var hearts && hearts != heartsWorn)
        {
            (MaxHealth, heartsWorn) = (MaxHealth + (hearts - heartsWorn) * PerHeart, hearts);
            Health = Math.Min(Health, MaxHealth);
        }
        (double sooner, double faster, _) = Bag.Gives;
        // (A stick in the hand helps them along: decision 0285.)
        if (!Held.IsEmpty && Items.Of(Held.Item) is { Wear: Wear.None, WalksFaster: > 0 } stick) faster += stick.WalksFaster;
        sooner += Bag.FromRings(RingGift.Glow);
        if (Ate(MealKind.Glow)) sooner += Meals.GlowSooner;
        if (Ate(MealKind.Strides)) faster += Meals.Faster;
        Glow = Math.Min(GlowStore.Most, Glow + GlowStore.RefillPerSecond * (1 + sooner) * dt);
        StepHits(dt);
        // A set worn whole gives health back, a little at a time; what is not needed is not saved up.
        if (Bag.WornSet is { Mends: > 0 } set && Alive && Health < MaxHealth)
        {
            mending += dt;
            if (mending >= set.MendsEvery - dt / 2)
            {
                mending = 0;
                Mend(set.Mends);
            }
        }
        // And so does what mends by itself, once nothing has struck its wearer for a while.
        else if (Sore <= 0 && Alive && Health < MaxHealth && Bag.Mends is > 0 and var mends)
        {
            mending += dt;
            if (mending >= MendsAfter - dt / 2)
            {
                mending = 0;
                Mend(mends);
            }
        }
        else mending = 0;
        // And a ring gives a heart back every so many seconds, whatever strikes its wearer meanwhile (decision 0205).
        if (Alive && Health < MaxHealth && Bag.FromRings(RingGift.Mends) + Bag.Of(static k => k.HeartEvery > 0 ? 1 / k.HeartEvery : 0) + Warmth + (Sunned > 0 ? 1 / SunsEvery : 0) is > 0 and var each)
        {
            ringMending += each * dt;
            if (ringMending >= 1 - each * dt / 2)
            {
                ringMending = 0;
                Mend(PerHeart);
            }
        }
        else ringMending = 0;
        // And water, to whoever wears the moon (decision 0168), twice a second.
        if (Alive && Health < MaxHealth && s.TickNo % 30 == 0 && Bag.Shore.Water is > 0 and var water && InWater) Mend(water / 2);
        Sore = Math.Max(0, Sore - dt);
        if (Quick > 0) Quick = Math.Max(0, Quick - dt);
        if (MealFor > 0 && Alive)
        {
            double was = MealFor;
            MealFor = Math.Max(0, MealFor - dt);
            if (Meals.Does(Meal, MealKind.Mends) && Math.Floor(was / Meals.MendsEvery) != Math.Floor(MealFor / Meals.MendsEvery)) Mend(PerHeart);
        }
        if (Fed > 0 && Alive)
        {
            double was = Fed;
            Fed = Math.Max(0, Fed - dt);
            if (Math.Floor(was / Tavern.FedMends) != Math.Floor(Fed / Tavern.FedMends)) Mend(PerHeart);
        }
        if (Alive) StepDraughts(dt);
        if (Alive) StepAilments(dt);
        if (!Alive)
        {
            // It lies where it fell, still pushed by what killed it, and then wakes where it started. A hold of use ends
            // with it: a button held through waking begins a new one.
            (heldSince, heldFloor, heldSpent) = (null, false, false);
            Body.Step(s.World, 0, 0, Body.Drag, dt);
            DeadFor += dt;
            if (DeadFor < WakesAfter) return;
            // Whoever fell to the Stranger is carried to a bed (decision 0149); anybody else wakes in the bed they last slept in (decision 0209), or where they began.
            (double wakesX, double wakesY) = s.Tavern.WakesUpstairs() ?? s.Rest.WakesInBed() ?? (startX, startY);
            StandAt(wakesX, wakesY);
            (Health, DeadFor, SafeFor, Heading) = (MaxHealth, 0, SafeOnWaking, Heading.South);
            s.Sounds.At(Cues.Wake, Body.X, Body.Y);
            return;
        }

        if (input.Slot is { } slot && Bag.IsHotbar(slot))
        {
            if (slot != Slot) s.Blushgrove.HandFull(); // something else is taken in hand: a flame carried goes out
            Slot = slot;
        }
        // A hold of use begins on the first tick it is seen, and ends when it is let go: what it kept off, the next may strike.
        bool holdBegins = input.UseHeld && heldSince == null;
        heldSince = input.UseHeld ? heldSince ?? s.TickNo : null;
        heldSpent &= input.UseHeld;

        // Walking is a push towards where the intents point, never more than full speed whichever way.
        double mx = input.MoveX, my = input.MoveY, length = Math.Sqrt(mx * mx + my * my);
        if (length > 1) (mx, my) = (mx / length, my / length);
        if (SwallowedBy == Gulps.Within ? !s.Gulps.HasSomebody : SwallowedBy != 0 && s.Mobs.Holding(SwallowedBy) == null) ComeOut();
        // Nobody walks who is inside a slime, holds up what they were just given, sits in a hot spring or at a table, talks with somebody, or has a line in the water.
        bool still = SwallowedBy != 0 || s.Giving.Now != null || s.Blushgrove.Holds || s.Tavern.Holds || s.Angling.Holds || s.Rest.Holds || s.Riding.Holds || s.OldShells.Holds;
        if (still) (mx, my, length) = (0, 0, 0);
        // Twice one way, in the Stranger's cloak: ravens (Player.Ravens.cs).
        goingRest = Math.Max(0, goingRest - dt);
        // On a hook nothing else moves them (Player.Hook.cs).
        if (IsGoing && SwallowedBy != 0) (Going, Second, Airborne) = (default, default, false);
        if (IsGoing)
        {
            // (A second line, while the first still pulls: Player.Hook.cs, decision 0286.)
            if (holdBegins && !Held.IsEmpty && Items.Of(Held.Item).Lines > 1) ThrowsHook(input.AimX, input.AimY);
            if (!Tosses(dt) && !IsDrawn(dt)) Goes(dt);
            (Walking, Striding) = (false, false);
        }
        else if (still && !IsRavens || !AsRavens(input, mx, my, dt)) Walks(input, mx, my, length, faster, dt);
        else (Walking, Striding) = (false, false);
        StandsStill(dt);

        // What is aimed at, if it is within reach.
        int tx = Num.FloorToInt(input.AimX / World.TS), ty = Num.FloorToInt(input.AimY / World.TS);
        double ax = (tx + 0.5) * World.TS - Body.X, ay = (ty + 0.5) * World.TS - Body.Y;
        double reaches = Reaches;
        Target = ax * ax + ay * ay <= reaches * reaches ? (tx, ty) : null;
        // What is behind another block is not got at: the one in the way is, however far off one points (Reaching.cs, decision 0248). Only what is set down goes wherever one can reach.
        if (Held.IsEmpty || Items.Of(Held.Item).Places.Length == 0)
        {
            (int X, int Y) first = Reaching.First(s.World, Body.X, Body.Y, tx, ty, input.AimX, input.AimY);
            (double fx, double fy) = ((first.X + 0.5) * World.TS - Body.X, (first.Y + 0.5) * World.TS - Body.Y);
            Target = fx * fx + fy * fy <= reaches * reaches ? first : null;
            if (Target != null) (tx, ty) = first;
        }
        if (holdBegins) heldFloor = s.Digging.TargetAt(tx, ty) is { Layer: TileLayer.Floor };

        // A wait is over once less than half a tick of it is left, so that 0.35 seconds is 21 ticks and
        // never 22 by the last bit of a sum.
        Wait = Wait - dt < dt / 2 ? 0 : Wait - dt;
        SinceUse += dt;
        // And with what is pointed (a bow, a wand, a gun) they turn as they aim.
        if (Busy && !Held.IsEmpty && Items.Of(Held.Item).Shoots.Length > 0 && !s.Angling.Holds) Heading = Points(input.AimX - Body.X, input.AimY - Body.Y, Heading);
        if (DrawnFor > 0) LetsGo(input);
        if (input.UseHeld && Wait == 0 && !heldSpent && s.Giving.Now == null && !IsRavens && !IsGoing && !s.Rest.Holds && !s.OldShells.Holds)
        {
            bool had = !Held.IsEmpty;
            Use(input, tx, ty);
            heldSpent = had && Held.IsEmpty;
        }

        StepsIn();
        // A blow that has begun lands when its time comes: at once for a tool, a moment in for a sword.
        if (swing is { Blow.Blade: not null } sweeps) GoesOn(sweeps);
        else if (swing is { } begun)
        {
            double left = begun.In - dt;
            if (left < dt / 2) Land(begun);
            else swing = begun with { In = left };
        }
    }

    /// <summary>How far from the middle of the body the middle of a tile may be and still be worked on now, in art pixels: Reach, and what long tongs add to it (decision 0211).</summary>
    public double Reaches => Reach + Bag.Of(static k => k.Reaches) * World.TS;

    // How much of a heart a second a warm stone gives, beside a fire.
    double Warmth => Bag.Of(static k => k.WarmsEvery > 0 ? 1 / k.WarmsEvery : 0) is > 0 and var warms && s.Trinkets.ByFire ? warms : 0;

    /// <summary>What it takes of Glow to cast that, with what is worn.</summary>
    double CostOf(ItemKind held) => held.Glow * (1 - Math.Min(0.6, Bag.Of(static k => k.CastsCheaper)));

    /// <summary>For how long after it is begun something is being done, at the least, in seconds.</summary>
    const double AtItFor = 0.3;

    // Whether they are at something: until the next of it could follow, or a moment longer. (A bow takes long to be ready again, decision 0250: whoever has let go of it is done as soon as the arrow is away.)
    bool Busy => SinceUse < AtItFor || DrawnFor > 0 || Wait > 0 && (s.Input.UseHeld || Items.Of(Held.Item).Loads.Length == 0);

    /// <summary>True while they stand in water to the shins, with no boards under them: the sea's shallows, or a Starwell's.</summary>
    public bool InWater
    {
        get
        {
            int x = Num.FloorToInt(Body.X / World.TS), y = Num.FloorToInt(Body.Y / World.TS);
            TileKind ground = Tiles.Of(s.World.GetTile(TileLayer.Ground, x, y));
            return (ground.Wade || ground.Family == "shallows") && s.World.GetTile(TileLayer.Floor, x, y) == Tiles.None;
        }
    }

    // One tick on their feet, the way they mean to go.
    void Walks(in PlayerInput input, double mx, double my, double length, double faster, double dt)
    {
        Walking = length > 0.1;
        // What they are at they face until it is done, whichever way they walk meanwhile (decision 0198): one can back off and shoot.
        if (Walking && !Busy) Heading = Towards(mx, my, Heading);
        // Into line with a doorway they walk at (Doors.Aside); it turns them to neither side.
        if (length > 0) (mx, my) = (mx + s.Doors.Aside.X, my + s.Doors.Aside.Y);
        double speed = Speed * Times(Skill.Walking) * (1 + faster + FarPace + (Quick > 0 ? 1.0 / 3 : 0) + (Misty ? MistPace : 0)) * AilingPace * (Under ? UnderPace : 1) * RarePace;
        Body.Step(s.World, mx * speed * Body.Drag, my * speed * Body.Drag, Body.Drag, dt);
        Striding = false;
        if (Walking)
        {
            // Walking is learnt by walking: experience for each tile gone.
            double gx = Body.X - PreviousX, gy = Body.Y - PreviousY, gone = Math.Sqrt(gx * gx + gy * gy);
            walked += gone;
            Striding = gone > 1e-9;
            while (walked >= World.TS)
            {
                // A foot comes down as each stride (a tile gone) begins, heard on the ground underfoot.
                walked -= World.TS;
                int ux = Num.FloorToInt(Body.X / World.TS), uy = Num.FloorToInt(Body.Y / World.TS);
                ushort under = s.World.GetTile(TileLayer.Floor, ux, uy);
                if (under == Tiles.None) under = s.World.GetTile(TileLayer.Ground, ux, uy);
                s.Sounds.At(TileSounds.Of(Tiles.Of(under)).Step, Body.X, Body.Y, 0.5);
                Train(Skill.Walking, Skills.WalkExperience);
            }
        }
        StepStride(dt);
    }

    void Use(in PlayerInput input, int tx, int ty)
    {
        // What is worked with a hand, whatever is in it (the mirror of the keepers' house, its chest; decision 0126): once a press.
        if (Target != null && s.Keepers.Worked(tx, ty))
        {
            if (heldSince == s.TickNo && s.Keepers.Work(tx, ty)) Used(0.45, input.AimX - Body.X, input.AimY - Body.Y);
            return;
        }
        // What one can use in the Blushgrove, clicked on itself (decision 0137): once a press, whatever is held.
        if (s.Blushgrove.Pointed(input.AimX, input.AimY) is { } what)
        {
            if (heldSince == s.TickNo && s.Blushgrove.Use(what)) Used(0.35, what.X - Body.X, what.Y - Body.Y);
            return;
        }
        // Whatever an errand has put out in the world, the same (decision 0158).
        if (s.Wild.Pointed(input.AimX, input.AimY) is { } wild)
        {
            if (heldSince == s.TickNo && s.Wild.Use(wild)) Used(0.35, wild.X - Body.X, wild.Y - Body.Y);
            return;
        }
        // And somebody or something at the tavern, the same (decision 0145). Whoever sits there or talks does nothing else.
        if (s.Tavern.Pointed(input.AimX, input.AimY) is { } there)
        {
            if (heldSince == s.TickNo && s.Tavern.Use(there) && !s.Tavern.Holds) Used(0.35, there.X - Body.X, there.Y - Body.Y);
            return;
        }
        if (s.Tavern.Holds) return;
        // Whoever carries a flame has no hand free.
        if (s.Blushgrove.Flame) return;
        // With a line in the water the hand is the line's (Angling.Step).
        if (s.Angling.State != null) return;
        ItemKind held = Held.IsEmpty ? Items.Of(Items.None) : Items.Of(Held.Item);
        double dirX = input.AimX - Body.X, dirY = input.AimY - Body.Y;
        // A rod throws its line, once a press, if there is water where one points (decision 0157).
        if (held.Rod > 0)
        {
            if (heldSince == s.TickNo && SwallowedBy == 0 && s.Angling.Throw(held, input.AimX, input.AimY)) Used(held.Swing, dirX, dirY);
            return;
        }
        // An insect or a small animal is let go again, once a press (decision 0270).
        if (held.Frees.Length > 0)
        {
            if (heldSince != s.TickNo || SwallowedBy != 0 || !s.Nets.Frees(held, input.AimX, input.AimY)) return;
            Bag.Take(Slot, 1);
            Used(held.Swing, dirX, dirY);
            return;
        }
        // What is to be grilled, over any fire that is pointed at.
        if (held.Grills.Length > 0)
        {
            Grill(held, tx, ty, dirX, dirY);
            return;
        }
        // Out of a flask, a gulp to a press; held to fresh water it is filled again (decision 0286).
        if (held.Gulps > 0)
        {
            if (heldSince != s.TickNo || SwallowedBy != 0) return;
            if (Target != null && s.Trinkets.Fills(tx, ty))
            {
                Used(held.Swing, dirX, dirY);
                return;
            }
            if (Health >= MaxHealth) return;
            if (!s.Trinkets.Gulps(held.Gulps))
            {
                s.Sounds.At(Cues.WandDry, Body.X, Body.Y, 0.7);
                s.Note(new Note(NoteKind.Told, "Empty. Fill it at a pond, a brook or a spring"));
                return;
            }
            Mend(held.Drinks);
            s.Sounds.At(Cues.Drinks, Body.X, Body.Y);
            Used(held.Swing, dirX, dirY);
            return;
        }
        // Held up for as long as the button is down: one sees farther (the client's), or it turns to ore (Dowsing.cs).
        if (held.Trick is Trick.Looks or Trick.Dowses)
        {
            if (SwallowedBy == 0) Used(GameSession.Tick, dirX, dirY);
            return;
        }
        // Drunk: once a press, and only when something is missing. What gives a heart for good is taken in at once.
        if (held.Drinks > 0 || held.Hearts > 0 || held.Hurries > 0 || held.Meal != MealKind.None)
        {
            bool mends = held.Drinks > 0 && Health < MaxHealth, hurries = held.Hurries > 0 && Quick < 30, does = held.Meal != MealKind.None && !(held.Meal == Meal && MealFor > 30), cleans = held.Clears > 0 && (Ails(Ailment.Burns) || Ails(Ailment.Poisoned)), gives = held.Hearts > 0 && HeartsGiven < MostGiven;
            if (heldSince != s.TickNo || SwallowedBy != 0 || !(mends || hurries || does || gives || cleans)) return;
            Bag.Take(Slot, 1);
            Mend(held.Drinks * (held.Medicine && Bag.Has(Trick.Wraps) ? WrapsMend : 1));
            if (held.Clears > 0) Cleansed(held.Clears);
            Feed(held.Feeds * Lasting);
            Quick = Math.Max(Quick, held.Hurries * Lasting);
            if (held.Meal != MealKind.None) (Meal, MealFor) = (held.Meal, held.MealFor * Lasting);
            if (held.Hearts > 0) GiveHearts(held.Hearts);
            s.Sounds.At(held.Hearts > 0 ? Cues.HeartGiven : Cues.Drinks, Body.X, Body.Y);
            Used(held.Swing, dirX, dirY);
            return;
        }
        // A draught out of a chest (decision 0236), once a press.
        if (held.Draught != Draught.None)
        {
            if (heldSince != s.TickNo || SwallowedBy != 0 || !Drinks(held.Draught)) return;
            Bag.Take(Slot, 1);
            Used(held.Swing, dirX, dirY);
            return;
        }
        // What calls, sets up, rolls out or tells (Sim/Kit), once a press; some of it for a little Glow, and most of it once.
        if (held.Trick is Trick.Draws or Trick.Bridges or Trick.Tells or Trick.Wren or Trick.Cranes)
        {
            // (Cranes are thrown again and again while the button is held.)
            if (heldSince != s.TickNo && held.Trick != Trick.Cranes || SwallowedBy != 0) return;
            if (CostOf(held) > Glow)
            {
                s.Sounds.At(Cues.WandDry, Body.X, Body.Y, 0.7);
                return;
            }
            if (!s.Kit.Use(held.Trick, input.AimX, input.AimY)) return;
            Glow -= CostOf(held);
            if (held.Trick is not (Trick.Wren or Trick.Cranes)) Bag.Take(Slot, 1);
            Used(held.Swing, dirX, dirY);
            return;
        }
        // What has a trick and is not worn (decision 0211), once a press.
        if (held.Trick != Trick.None && held.Wear == Wear.None)
        {
            if (heldSince == s.TickNo && SwallowedBy == 0 && s.Trinkets.Use(held.Trick, input.AimX, input.AimY)) Used(held.Swing, dirX, dirY);
            return;
        }
        // It plays, once a press.
        if (held.Plays.Length > 0)
        {
            if (heldSince != s.TickNo) return;
            s.Sounds.At(held.Plays, Body.X, Body.Y);
            Used(held.Swing, dirX, dirY);
            return;
        }

        // Its needle points here from now on (decision 0205), once a press.
        if (held.Homes)
        {
            if (heldSince != s.TickNo) return;
            HomeIsHere();
            s.Sounds.At(Cues.CompassSet, Body.X, Body.Y);
            s.Note(new Note(NoteKind.Told, "Home is here now"));
            Used(held.Swing, dirX, dirY);
            return;
        }

        // It calls something, once a press, for a little Glow (decision 0168).
        if (held.Calls.Length > 0)
        {
            if (heldSince != s.TickNo) return;
            if (CostOf(held) > Glow)
            {
                s.Sounds.At(Cues.WandDry, Body.X, Body.Y, 0.7);
                return;
            }
            if (!s.Shore.Calls(held, input.AimX, input.AimY)) return;
            Glow -= CostOf(held);
            Used(held.Swing, dirX, dirY);
            return;
        }

        if (held.Places.Length > 0)
        {
            if (SwallowedBy != 0) return; // nothing is put down from inside a slime
            if (Target != null && Tiles.Named(held.Places) is { } kind && s.Building.Place(kind, tx, ty))
            {
                Bag.Take(Slot, 1);
                Used(PlaceTime, dirX, dirY);
            }
            return;
        }
        if (held.Offered.Length > 0)
        {
            // An offering is laid on what it is made for (decision 0122): the altar, on any of its tiles.
            if (Target == null || Tiles.Of(s.World.GetTile(TileLayer.Object, tx, ty)).Name is not { } on || !on.StartsWith(held.Offered, StringComparison.Ordinal) || !s.Waking.Offer(tx, ty)) return;
            Bag.Take(Slot, 1);
            Used(PlaceTime, dirX, dirY);
            return;
        }
        if (held.FullAfter > 0)
        {
            Draws(held);
            return;
        }
        int load = Bag.LoadOf(held);
        if (Bowshots.Looses(held, load < 0 ? Items.None : Bag[load].Item) is { } shot)
        {
            // (What is something else each time is one of them now, by luck: decision 0284.)
            if (shot.OneOf.Length > 0) shot = Shots.Named(shot.OneOf[s.Random.Below(shot.OneOf.Length)])!;
            // What comes back to the hand is thrown again once it is there (decision 0168).
            if (shot.Returns && s.Flight.IsOut(this)) return;
            // A wand takes its Glow (decision 0124), a gun a bullet (decision 0168), a bow an arrow (decision 0250); with too little there is a small dry sound, once a press, and nothing else.
            if (CostOf(held) > Glow || held.Loads.Length > 0 && load < 0)
            {
                Dry(held);
                return;
            }
            Glow -= CostOf(held);
            if (load >= 0) Bag.Take(load, 1);
            // What is itself thrown leaves the hand: as many as fly, or as many as there are (decision 0236).
            int many = held.Throws ? Math.Min(shot.Many, Bag[Slot].Count) : shot.Many;
            if (held.Throws) Bag.Take(Slot, many);
            // What flies over the floor is hit there where it can be, and not where it is seen (decision 0149).
            if (s.Dare.Aimed(input.AimX, input.AimY) is var (atX, atY)) (dirX, dirY) = (atX - Body.X, atY - Body.Y);
            for (int k = 0; k < many; k++)
            {
                double aside = (k - (many - 1) / 2.0) * shot.Fan, way = shot.BothWays && k % 2 == 1 ? -1 : 1;
                Shot loosed = s.Flight.Loose(shot, this, Body.X, Body.Y, way * (dirX - dirY * aside), way * (dirY + dirX * aside), heard: k == 0);
                // (One behind another; and two that come back, in from either side.)
                (loosed.Pace, loosed.Bend) = (1 - shot.Trails * k, -Math.Sign(aside) * shot.Bends);
            }
            // A crooked bow lets go of another, which goes where it likes (decision 0284).
            if (held.Strays > 0)
            {
                double strays = s.Random.Between(-1.0, 1.0) * held.Strays;
                s.Flight.Loose(shot, this, Body.X, Body.Y, dirX - dirY * strays, dirY + dirX * strays, heard: false);
            }
            Used(held.Swing / (1 + (held.Loads == Items.Arrows ? Bag.Of(static k => k.BowsSooner) : 0)), dirX, dirY);
            return;
        }
        BlowKind? blow = Blows.Named(held.Blow);
        if (blow == null && held.Harm <= 0) return;
        // With nothing to dig within reach and nothing to strike with, there is nothing to do.
        if (blow == null && (Target == null || s.Digging.TargetAt(tx, ty) == null)) return;
        if (s.Dare.Aimed(input.AimX, input.AimY) is var (himX, himY)) (dirX, dirY) = (himX - Body.X, himY - Body.Y);
        if (blow is { Then.Length: > 0 }) blow = NextInRow(held, blow);
        // An axe is a tool to a tree and to nothing else (decision 0196).
        int harm = held.Fells > 0 && Target != null && s.Digging.TargetAt(tx, ty) is { } stands && Tiles.IsTree(stands.Kind) ? held.Fells : held.Spade && Target != null && Tiles.IsEarthen(s.World.GetTile(TileLayer.Wall, tx, ty)) ? SpadeHarm : held.Lumps && Target != null && s.Digging.TargetAt(tx, ty) is { } lies && Tiles.IsLump(lies.Kind.Id) ? LumpHarm : held.Harm;
        // (Of a stroke that is cut short by the next, the rest is over at once.)
        if (swing is { Blow.Blade: not null } last) Ends(last);
        s.Feats.Begins();
        swing = new Swing(blow, harm, dirX, dirY, Target, (blow?.LandsAt ?? 0) + GameSession.Tick);
        (Struck, StruckX, StruckY, StruckMet) = (blow, dirX, dirY, -1);
        if (blow != null) s.Sounds.At(blow.Sound, Body.X, Body.Y, 0.8);
        // Whoever works on a block turns to the block: the pointer lies on open floor beside their feet for a moment once one is gone, and would turn them to a side (decision 0248).
        if (blow?.Blade == null && harm > 0) (dirX, dirY) = TowardsWork(tx, ty, dirX, dirY);
        // (Whoever wears a whetstone digs faster: what digs comes down oftener, and what only strikes does not.)
        Used((blow is { InRow: > 0 } or { Then.Length: > 0 } ? blow.Lasts : held.Swing) / (1 + Bag.Shore.Swings + (harm > 0 ? Bag.Of(static k => k.DigsFaster) + Sunned + (Drank(Draught.Miner) ? Draughts.MinerSooner : 0) : 0)), dirX, dirY);
        // From their right as it is seen, and the second of a row the other way (Scene.Swings.cs).
        if (blow?.Blade != null) swing = swing!.Value with { Side = (Heading == Heading.West ? -1 : 1) * (blow.Stroke == BlowStroke.Back ? -1 : 1) };
    }

    // There is nothing to shoot with: a dry sound, once a press, and a word of what is missing.
    void Dry(ItemKind held)
    {
        if (heldSince != s.TickNo) return;
        bool wants = held.Loads.Length > 0 && Bag.LoadOf(held) < 0;
        s.Sounds.At(wants && held.Loads == Items.Shot ? Cues.GunEmpty : Cues.WandDry, Body.X, Body.Y, 0.7);
        if (wants) s.Note(new Note(NoteKind.Told, $"No {held.Loads} left"));
    }

    /// <summary>How long after a stroke is over the next of its row may still begin, in seconds (decision 0244).</summary>
    public const double RowWaits = 0.40;

    /// <summary>The blow they struck last, and which way it was aimed, in art pixels from them: the client shows it. It decides nothing.</summary>
    public BlowKind? Struck { get; private set; }
    public double StruckX { get; private set; }
    public double StruckY { get; private set; }

    // A sword's strokes come in a row for as long as one goes on (decision 0244): from the right, from the left, and, if it has one, its own. Left off for a moment, or with another in the hand, one begins again.
    BlowKind NextInRow(ItemKind held, BlowKind first)
    {
        BlowKind next = first;
        if (rowOf == held.Id && inRow > 0)
        {
            BlowKind last = first;
            for (int k = 1; k < inRow && Blows.Named(last.Then) is { } on; k++) last = on;
            if (SinceUse <= last.Lasts + RowWaits && Blows.Named(last.Then) is { } follows) next = follows;
        }
        (rowOf, inRow) = (held.Id, next.Then.Length > 0 ? next.InRow + 1 : 0);
        return next;
    }

    // A step in goes with some of them: it begins a moment before the blow lands, and what stands in the way stops it.
    void StepsIn()
    {
        if (swing is not { Blow: { Steps: > 0 } blow } begun || SinceUse < blow.LandsAt - StepsBefore || SinceUse - GameSession.Tick >= blow.LandsAt - StepsBefore) return;
        double far = Math.Sqrt(begun.DirX * begun.DirX + begun.DirY * begun.DirY);
        if (far < 1e-6 || SwallowedBy != 0) return;
        Body.VX += begun.DirX / far * blow.Steps;
        Body.VY += begun.DirY / far * blow.Steps;
    }

    const double StepsBefore = 0.05;

    /// <summary>How long something is held over a fire until it is done, in seconds.</summary>
    public const double GrillTime = 1.1;

    // Held over a fire within reach it is done in a moment: one at a time, and the next as long as use is held.
    void Grill(ItemKind held, int tx, int ty, double dirX, double dirY)
    {
        if (Target == null || SwallowedBy != 0 || !Tiles.Of(s.World.GetTile(TileLayer.Object, tx, ty)).Fire || Items.Named(held.Grills) is not { } done) return;
        if (Fishes.Named(held.Name) is { Spared: true } spared)
        {
            if (heldSince == s.TickNo) s.Note(new Note(NoteKind.Told, spared.Smiles ? "It smiles at you. You cannot do it" : "Not this one. There may never be another"));
            return;
        }
        Bag.Take(Slot, 1);
        if (Bag.Add(done.Id, 1) > 0) s.Drops.Spawn(done.Id, 1, Body.X, Body.Y);
        s.Note(new Note(NoteKind.Made, Item: done.Id, Count: 1));
        s.Sounds.At(Cues.Sizzles, (tx + 0.5) * World.TS, (ty + 0.5) * World.TS);
        s.Errands.Did("grills");
        Used(GrillTime, dirX, dirY);
        Grilled = done.Id;
    }

    /// <summary>The seconds from their last use to when they can use what they hold again: the client's strokes keep to it. It decides nothing.</summary>
    public double UseLasts { get; private set; } = 0.35;

    /// <summary>What they hold over a fire, or did last, if they have done nothing else since: the client shows it there for as long as it takes. It decides nothing.</summary>
    public ushort Grilled { get; private set; }

    /// <summary>How many times its harm what they strike with does: by their skill, their rings and what they wear (decisions 0035, 0205 and 0211).</summary>
    public double Strikes => Times(Skill.Melee) * (1 + Bag.FromRings(RingGift.Melee) + Bag.Of(static k => k.Melee) + Sunned);

    void Land(Swing begun)
    {
        swing = null;
        int hit = begun.Blow == null ? 0 : s.Fighting.Blow(this, begun.Blow, begun.DirX, begun.DirY);
        if (hit > 0) Meets(begun.Blow!, hit, first: true);
        if (begun.Blow != null) Comes(begun, hit, over: true, lands: true);
        AlsoStrikes(begun, hit);
    }

    // Somebody has been hit by a blow of theirs: so many, and whether they are the first of this one.
    void Meets(BlowKind blow, int hit, bool first)
    {
        Train(Skill.Melee, Skills.MeleeExperience * hit);
        if (!first) return;
        StruckMet = Math.Round(SinceUse / GameSession.Tick);
        if (blow.Lands.Length > 0) s.Sounds.At(blow.Lands, Body.X, Body.Y);
    }

    // What a sword does beside that there is only one of (decision 0238), as it lands and once it is over.
    void Comes(in Swing begun, int hit, bool over, bool lands)
    {
        if (!Held.IsEmpty && Items.Of(Held.Item) is { Feat: not Feat.None } only && (only.Blow == begun.Blow!.Name || only.Blow == begun.Blow.RowOf)) s.Feats.Stroke(this, only, begun.Blow, begun.DirX, begun.DirY, hit, over, lands);
    }

    // What a blow strikes that is nobody, if it hit none.
    void AlsoStrikes(Swing begun, int hit)
    {
        // A hill that snores (decision 0241): what a pick meets there is no rock.
        if (hit == 0 && begun.Blow is { Name: "pick" } && s.OldShells.Knock(Body.X, Body.Y + Body.HalfH, begun.DirX, begun.DirY)) return;
        // The stones that bind the waking stone (decision 0122).
        if (hit == 0 && s.Waking.Struck(begun, Times(Skill.Digging)) is { } bound)
        {
            if (bound is Strike.Hurt or Strike.Broke) Train(Skill.Digging, Skills.DigExperience);
            else TooHard(((begun.DirX + Body.X) / World.TS, (begun.DirY + Body.Y) / World.TS));
            return;
        }
        // The blow also strikes the tile aimed at, if it is within reach and no creature was hit, unless what is there
        // began its time during this hold: what the hold left (a stump, chips) waits for a new press.
        if (hit > 0 || begun.Harm <= 0 || begun.Tile is not { } tile || KeptOff(tile.X, tile.Y)) return;
        ushort rock = s.World.GetTile(TileLayer.Wall, tile.X, tile.Y);
        Strike struck = s.Digging.Strike(tile.X, tile.Y, begun.Harm, Times(Skill.Digging) * s.Company.Digs, (Body.X, Body.Y));
        // (A great lump leaves a middling one, and that a small one: a hammer for ore takes them all at once, decision 0286.)
        if (begun.Harm == LumpHarm)
            for (int k = 0; k < Tiles.LumpSizes && Tiles.IsLump(s.World.GetTile(TileLayer.Object, tile.X, tile.Y)); k++) s.Digging.Strike(tile.X, tile.Y, LumpHarm, 1, (Body.X, Body.Y), heard: false);
        if (rock != Tiles.None && struck is Strike.Hurt or Strike.Broke) GoesAlong(tile.X, tile.Y, rock, struck == Strike.Broke);
        if (struck is Strike.Hurt or Strike.Broke) Train(Skill.Digging, Skills.DigExperience);
        if (struck == Strike.TooWeak) TooHard((tile.X + 0.5, tile.Y + 0.5));
    }

    // The tool rings off what is at a place, in tiles; the player is told why. (It threw them back a little until decision 0248.)
    void TooHard((double X, double Y) at)
    {
        string tool = Held.IsEmpty ? "bare hands" : "the " + Items.Of(Held.Item).Title.ToLowerInvariant();
        s.Note(new Note(NoteKind.TooHard, $"Too hard for {tool}.", Held.Item, X: Num.FloorToInt(at.X), Y: Num.FloorToInt(at.Y)));
    }

    /// <summary>
    /// True if a held use leaves a tile alone (decision 0066): what a strike would land on there began its time during
    /// this hold, so this hold made it (a stump, chips) or it began to grow meanwhile. A new press strikes it. A floor is
    /// left alone by every hold that did not begin on one (decision 0109).
    /// </summary>
    public bool KeptOff(int x, int y) =>
        (!heldFloor && s.Digging.TargetAt(x, y) is { Layer: TileLayer.Floor }) ||
        heldSince is { } since && s.Digging.TargetAt(x, y) is { } target && s.Growth.Began(target.Layer, x, y) is { } began && began >= since;

    /// <summary>The rest of what is held down now does nothing: what it was for is done.</summary>
    internal void Enough() => heldSpent = true;

    void Used(double wait, double towardsX, double towardsY)
    {
        (Wait, UseLasts) = (wait, wait);
        SinceUse = 0;
        Grilled = Items.None;
        if (towardsX != 0 || towardsY != 0) Heading = !Held.IsEmpty && Items.Of(Held.Item).Shoots.Length > 0 ? Points(towardsX, towardsY, Heading) : Towards(towardsX, towardsY, Heading);
    }

    /// <summary>
    /// Which way whoever points something a way is turned (decision 0249): to a side but for what is nearly straight up or down. Half way between, seen from behind or from before, both arms are on one side of them: "looks like two right hands, one drawing one holding" (the owner, 31 December 2026).
    /// </summary>
    public static Heading Points(double dx, double dy, Heading now) => dx == 0 && dy == 0 ? now : Towards(dx, 0.66 * dy, now);

    // Which way they turn who dig: to the nearest edge of what they work on; with nothing there to work on, where they point, but for a point beside their own feet, which turns nobody.
    (double X, double Y) TowardsWork(int tx, int ty, double dirX, double dirY)
    {
        const double beside = 0.9 * World.TS;
        if (Target == null || s.Digging.TargetAt(tx, ty) == null) return dirX * dirX + dirY * dirY > beside * beside ? (dirX, dirY) : (0, 0);
        double left = tx * World.TS, top = ty * World.TS;
        double toX = Math.Clamp(Body.X, left, left + World.TS) - Body.X, toY = Math.Clamp(Body.Y, top, top + World.TS) - Body.Y;
        if (toX == 0 || toY == 0) return (toX, toY);
        // Corner to corner with it they go on facing the one of the two ways they face already.
        bool side = Heading == (toX > 0 ? Heading.East : Heading.West), front = Heading == (toY > 0 ? Heading.South : Heading.North);
        return side ? (toX, 0) : front ? (0, toY) : (dirX, dirY);
    }

    /// <summary>Turns them to look some way.</summary>
    public void LookTo(double dx, double dy) => Heading = dx != 0 || dy != 0 ? Towards(dx, dy, Heading) : Heading;

    /// <summary>Leads them to a place, a step of it a tick, whatever is in the way: into a hot spring, to a cushion (decision 0137). They walk while they are led.</summary>
    internal void Lead(double x, double y)
    {
        double dx = x - Body.X, dy = y - Body.Y;
        Walking = Math.Abs(dx) + Math.Abs(dy) > 1e-6;
        if (Walking) LookTo(dx, dy);
        (Body.X, Body.Y, Body.VX, Body.VY) = (x, y, 0, 0);
    }

    /// <summary>Takes them along in a cart, to a place and facing the way it goes (Riding.cs, decision 0214), but for what they are at just then.</summary>
    internal void Rides(double x, double y, double dx, double dy)
    {
        (Body.X, Body.Y, Body.VX, Body.VY, Walking) = (x, y, 0, 0, false);
        if (!Busy) LookTo(dx, dy);
    }

    // The heading nearest a direction. Where it is as much one as another, the heading held is kept if it
    // is one of them, so that walking on a diagonal does not flicker between two.
    static Heading Towards(double x, double y, Heading now)
    {
        double across = Math.Abs(x), down = Math.Abs(y);
        Heading side = x > 0 ? Heading.East : Heading.West, front = y > 0 ? Heading.South : Heading.North;
        if (Math.Abs(across - down) < 1e-9) return now == side || now == front ? now : side;
        return across > down ? side : front;
    }
}
