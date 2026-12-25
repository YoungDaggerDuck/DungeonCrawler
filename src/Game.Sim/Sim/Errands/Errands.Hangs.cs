// What an errand has to do with fishing (Errands.cs is the hub; Angling.Caught.cs asks): what hangs on the line only because somebody has sent the player for it, before anything else would; which fish bites oftener because it is asked for; and what a catch counts for.
// The bell of a ship lies far out in the sea; boots are everywhere; and Grandfather comes twice, the first time only to be seen.

using Game.Content;

namespace Game.Sim;

public sealed partial class Errands
{
    /// <summary>How far from its shore the sea is dark enough, in tiles.</summary>
    public const int FarOut = 3;

    /// <summary>One time in so many it is a boot, for whoever is out after boots.</summary>
    public const int BootOneIn = 3;

    /// <summary>What is on a line because somebody has sent the player for it: a fish or a thing. Nothing if there is none here and now.</summary>
    internal (FishKind? Fish, ushort Thing)? Hangs(AnglingState line)
    {
        ErrandState birger = this["birger"];
        if (birger is not { Taken: true, Now: { } now } || Ready(birger)) return null;
        bool night = Fishes.Grandfather.BitesAt(s.Tavern.Hour);
        switch (now.Name)
        {
            case "two-boots" when s.Random.Below(BootOneIn) == 0:
                return (null, Items.OldBoot);
            case "bell" when line.Water == FishWater.Sea && s.Angling.FarOut(line.ToX, line.ToY, FarOut):
                return (null, Items.ShipsBell);
            case "something-big" when line.Water == FishWater.Still && night:
            case "grandfather" when line.Water == FishWater.Still && night && s.Player.Bag.CountInSlots(Items.Cheese) > 0:
                return (Fishes.Grandfather, Items.None);
            case GotAway when line.Water == FishWater.Still && night && Beside():
                return (Fishes.Named("black-moon"), Items.None);
            default:
                return null;
        }
    }

    /// <summary>True while what is on the line cannot be held by any line: the first time Grandfather takes it.</summary>
    internal bool Slips(AnglingState line) => line.Fish == Fishes.Grandfather && this["birger"] is { Taken: true, Now.Name: "something-big" };

    /// <summary>True for a fish that somebody has asked for, by its name.</summary>
    internal bool Wants(FishKind kind)
    {
        foreach (ErrandState line in lines)
            if (line is { Taken: true, Now: { } now } && !Ready(line) && (now.Kind == ErrandKind.Bring && now.What == kind.Name || now.Kind == ErrandKind.Deed && now.What.StartsWith("fish:", StringComparison.Ordinal) && now.What.AsSpan(5).SequenceEqual(kind.Name))) return true;
        return false;
    }

    /// <summary>A fish is in the hand, so many centimetres long: for all it counts for.</summary>
    internal void Caught(FishKind fish, int cm)
    {
        Did("fish");
        foreach (ErrandState line in lines)
        {
            if (line is not { Taken: true, Now: { Kind: ErrandKind.Deed } now }) continue;
            bool before = Ready(line);
            // One of a kind; one at night; and the longest there has been yet.
            if (now.What.StartsWith("fish:", StringComparison.Ordinal) && now.What.AsSpan(5).SequenceEqual(fish.Name) || now.What == AtNight && Night) line.Done = Math.Min(now.Count, line.Done + 1);
            else if (now.What == Longest) line.Done = Math.Min(now.Count, Math.Max(line.Done, cm));
            else if (now.What != Kinds) continue;
            if (!before && Ready(line) && (now.What != Kinds || s.Angling.Caught(fish).Count == 1)) Told();
        }
    }

    /// <summary>The deeds of a night's fishing, which begins again with the sun, and of one long fish, whose count is its centimetres.</summary>
    public const string AtNight = "night-fish", Longest = "long";

    bool Night => s.Tavern.Hour is >= 19 or < 5;

    // The sun is up: what was to be done in one night begins again.
    void Dawns()
    {
        if (Night) return;
        foreach (ErrandState line in lines)
            if (line is { Taken: true, Done: > 0, Now: { What: AtNight } now } && line.Done < now.Count)
            {
                line.Done = 0;
                s.Note(new Note(NoteKind.Told, "The sun is up. One begins again."));
            }
    }

    /// <summary>Grandfather has been in the player's arms: they let him go, and he leaves them a whisker.</summary>
    internal void Met()
    {
        s.Player.Bag.TakeOut(Items.Cheese, 1, s.Player.Slot);
        s.Giving.Give(Items.Whisker, s.Player.Body.X, s.Player.Body.Y - 16);
    }
}
