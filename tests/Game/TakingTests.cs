// What grows is in the grass and can be taken away (decision 0086, the owner's word of 18 December): each kind of
// thing in a natural place, struck with the tool that takes it, falls in its strokes, gives what its line says and
// leaves what its line says. The trees and their stump are here from step 5; the undergrowth, flowers and logs join as
// each is built.

using Engine;
using Engine.Testing;
using Game.Content;
using Game.Gen;
using Game.Sim;
using Game.Worlds;

namespace Tests.Game;

public static class TakingTests
{
    const int TS = World.TS;

    static readonly ushort[] Trees = [Tiles.LeafTree, Tiles.Birch, Tiles.GoldenBirch, Tiles.Spruce, Tiles.BareTree, Tiles.Greatfern];
    static readonly ushort[] Young = [Tiles.YoungTree, Tiles.YoungSpruce];

    static ushort ObjectAt(Play play, int x, int y) => play.World.GetTile(TileLayer.Object, x, y);

    // The player on sky grass with a thing two tiles east of them, holding an item or nothing.
    static Play Before(ushort thing, ushort held)
    {
        var play = new Play(new TextMap(
            "^^^^^^^^^^",
            "^@^^^^^^^^",
            "^^^^^^^^^^"));
        if (held != Items.None) play.Give(held).Hold(held);
        play.World.SetTile(TileLayer.Object, 4, 1, thing);
        return play.Stand(2.5, 1.5).PointAt(4, 1);
    }

    // How many strokes of an item's harm take a thing, struck straight (the swing's time is the player's: PlayTests).
    static int Strokes(ushort thing, ushort item)
    {
        Play play = Before(thing, Items.None);
        int strokes = 0;
        while (ObjectAt(play, 4, 1) == thing && strokes < 100)
        {
            if (play.Session.Digging.Strike(4, 1, Items.Of(item).Harm) == Strike.TooWeak) return -1;
            strokes++;
        }
        return strokes;
    }

    [Test]
    public static void ATreeIsFelledWithAPickAndLeavesItsStump()
    {
        foreach (ushort tree in Trees)
        {
            string name = Tiles.Of(tree).Name;
            Check.Equal(-1, Strokes(tree, Items.None), $"A bare hand rings off a {name}.");
            int stone = Strokes(tree, Items.StonePick), wood = Strokes(tree, Items.WoodPick);
            Check.That(stone is >= 4 and <= 6 && wood is >= 14 and <= 20, $"A stone pick fells a {name} in about five strokes and a wooden one in about seventeen ({stone} and {wood}).");

            // Played: the player holds a stone pick on it until it falls. The wood falls at their feet, the stump stands.
            Play play = Before(tree, Items.StonePick).Use();
            Check.That(play.StepUntil(() => ObjectAt(play, 4, 1) != tree, 10), $"Held on a {name}, a stone pick fells it.");
            Check.Equal(Tiles.TreeStump, ObjectAt(play, 4, 1), $"A felled {name} leaves its stump.");
            play.Use(false);
            Check.That(play.StepUntil(() => play.Player.Bag.CountOf(Items.Wood) > 0 && play.Session.Drops.All.Count == 0, 4), $"The wood a {name} gave fell at the feller's feet and is taken up.");
            int got = play.Player.Bag.CountOf(Items.Wood);
            TileKind kind = Tiles.Of(tree);
            Check.That(got >= kind.DropCount && got <= kind.DropsUpTo, $"A {name} gives {kind.DropCount} to {kind.DropsUpTo} wood ({got}).");

            // The stump stops feet, and a body walking into it is never inside it.
            play.Walk(1, 0).Step(2);
            Check.That(play.Player.Body.X + play.Player.Body.HalfW <= 4 * TS + 0.001, $"Feet stop at the stump ({play.Player.Body.X:0.0}).");
            play.Walk(0, 0);
        }
    }

    [Test]
    public static void AStumpIsDugForItsWoodAndIsGoneAndAYoungTreeLeavesNone()
    {
        TileKind stump = Tiles.Of(Tiles.TreeStump);
        Check.That(stump.Blocks && stump.Low, "A stump stops feet and lets a shot over.");
        Check.Equal(-1, Strokes(Tiles.TreeStump, Items.None), "A bare hand rings off a stump.");
        Play play = Before(Tiles.TreeStump, Items.StonePick).Use();
        Check.That(play.StepUntil(() => ObjectAt(play, 4, 1) == Tiles.None, 6), "A stone pick digs a stump out, and the tile is open.");
        play.Use(false).Walk(1, 0);
        Check.That(play.StepUntil(() => play.Player.Body.X > 4.4 * TS, 6), "Feet walk where the stump was.");
        Check.That(play.Player.Bag.CountOf(Items.Wood) is >= 1 and <= 2, $"It gave one or two wood ({play.Player.Bag.CountOf(Items.Wood)}).");
        Check.That(Growths.All.All(g => g.Tile != "tree-stump" && g.Becomes != "leaf-tree"), "No tree grows back of itself: a stump is a stump until it is dug.");

        foreach (ushort young in Young)
        {
            string name = Tiles.Of(young).Name;
            Check.Equal(-1, Strokes(young, Items.None), $"A bare hand rings off a {name}.");
            Check.That(Strokes(young, Items.StonePick) is >= 1 and <= 2, $"A stone pick takes a {name} in a stroke or two.");
            Play felled = Before(young, Items.WoodPick).Use();
            Check.That(felled.StepUntil(() => ObjectAt(felled, 4, 1) != young, 10), $"A wooden pick fells a {name}.");
            Check.Equal(Tiles.None, ObjectAt(felled, 4, 1), $"A {name} leaves nothing.");
        }
    }

    [Test]
    public static void AFellingHalfDoneIsSavedAndPlaysOnTheSame()
    {
        // Two strokes into a tree, the world is hashed; two plays that go on from there hash alike, and the tree falls
        // in the same number of strokes more. (A struck tile's hurt is not saved, decision 0024: a tree half felled and
        // left is whole again when the world is opened, as a wall half dug is.)
        Play a = Before(Tiles.Spruce, Items.StonePick), b = Before(Tiles.Spruce, Items.StonePick);
        foreach (Play play in new[] { a, b })
        {
            play.Use();
            play.StepUntil(() => play.Session.Digging.HealthLeft(4, 1) < Tiles.TreeHealth - 200, 5);
        }
        Check.Equal(a.Session.Hash(), b.Session.Hash(), "Two plays of a felling half done are the same play.");
        int ticksA = 0, ticksB = 0;
        while (ObjectAt(a, 4, 1) == Tiles.Spruce && ticksA < 600) { a.Session.Step(); ticksA++; }
        while (ObjectAt(b, 4, 1) == Tiles.Spruce && ticksB < 600) { b.Session.Step(); ticksB++; }
        Check.That(ticksA == ticksB && ticksA < 600, $"Both fell it on the same tick ({ticksA} and {ticksB}).");
        Check.Equal(a.Session.Hash(), b.Session.Hash(), "And are the same play after.");
    }

    [Test]
    public static void WhatATakenThingLeavesKeepsAWayAsItWas()
    {
        // Taking a thing never traps a body and never closes a way: what it leaves stops feet as it did, or is nothing.
        // What a timer brings back stops feet exactly as what it grew from (GrowthRules refuses any other line).
        foreach (TileKind kind in Tiles.All.Where(k => k.Layer == TileLayer.Object && k.Leaves.Length > 0))
        {
            TileKind left = Tiles.Named(kind.Leaves)!;
            Check.That(left.Blocks == kind.Blocks, $"What a {kind.Name} leaves, a {left.Name}, stops feet as it did.");
        }
        foreach (GrowthRule rule in Growths.All)
        {
            TileKind from = Tiles.Named(rule.Tile)!, to = Tiles.Named(rule.Becomes)!;
            Check.That(from.Blocks == to.Blocks && from.Low == to.Low, $"A {from.Name} grows into a {to.Name}, which stops feet and shots as it did.");
        }
    }
}
