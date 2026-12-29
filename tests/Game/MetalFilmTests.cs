// A film of the first metals, as somebody meets them (milestone 26): a vein of copper dug with a stone pick, bars melted and a pick, a sword and armour of copper made of them; tin dug out of rimstone, which copper opens; bronze, an anvil and armour of that; and slate, which only bronze opens. It is played in a real world by a
// script, an order at a time. build/shots/metal/film/ has a folder for each scene; tools/film.sh joins them.

using Engine;
using Engine.Graphics;
using Engine.Testing;
using Game.Content;
using Game.Gen;
using Game.Sim;
using Game.Worlds;

namespace Tests.Game;

public static class MetalFilmTests
{
    [GpuTest]
    public static void FromOreToBronze(Renderer2D renderer)
    {
        GameSession session = NewGame.Start(2);
        session.Spawning.Quiet = true;
        using var film = new Film(renderer, session, false, ["metal", "film"]) { Step = Film.Watched ? Film.Every : 30 };
        Hands h = film.Hands;
        World w = h.World;
        var story = new OreStory(film);
        film.Cut();

        story.Bags((Items.StonePick, 1), (Items.Torch, 40));
        story.At(-24, -4);
        Check.That(story.Before(Tiles.StoneCopper, out (int X, int Y) copper), "There is a vein of copper not far from home that one can stand before.");
        story.Stands(copper, Items.StonePick);
        film.Scene("01-copper");
        h.For(0.5);
        story.Go(copper.X, copper.Y + 1);
        story.Follows(Tiles.StoneCopper, Items.StonePick, copper, 2);
        Check.That(story.Has(Items.CopperOre) > 0, "It gives ore.");

        story.Bags((Items.StonePick, 1), (Items.Torch, 40), (Items.CopperOre, 60), (Items.Named("wood")!.Id, 60), (Items.Moss, 30));
        story.Smithy();
        film.Scene("02-at-the-furnace");
        h.PointAtTile(-1, -1).For(0.5);
        story.Makes("copper-bar", 6, 2.0);
        story.Makes("copper-bar", 6, 1.4);
        story.Makes("copper-bar", 12, 0.3);
        h.PointAtTile(1, -1).For(0.4);
        story.Makes("copper-pick", 1, 0.7);
        story.Makes("copper-sword", 1, 0.7);
        story.Dresses("copper-helmet", "copper-breastplate", "copper-leggings");
        h.PointAtTile(0, 4).For(1.6);
        Check.Equal("copper", h.Player.Bag.WornSet?.Name ?? "", "All three pieces of copper are made and worn.");

        story.Bags((Items.CopperPick, 1), (Items.Arm(ArmKind.Sword, Metal.Copper), 1), (Items.Torch, 40));
        film.Cut();
        h.Say("/go rimstone-pools").For(12);
        (int X, int Y) tin = story.Opened(Tiles.RimstoneTin, Tiles.RimstoneGround);
        story.Stands(tin, Items.CopperPick);
        film.Scene("03-tin");
        h.For(0.5);
        story.Go(tin.X, tin.Y + 1);
        story.Follows(Tiles.RimstoneTin, Items.CopperPick, tin, 4);
        Check.That(story.Has(Items.TinOre) > 0, "Copper opens rimstone, and there is tin in it.");

        story.Bags((Items.CopperPick, 1), (Items.Arm(ArmKind.Sword, Metal.Copper), 1), (Items.Anvil, 1), (Items.CopperOre, 80), (Items.TinOre, 60), (Items.Named("wood")!.Id, 60), (Items.Moss, 30));
        story.Smithy();
        film.Scene("04-bronze");
        h.PointAtTile(-1, -1).For(0.4);
        story.Makes("bronze-bar", 12, 1.8);
        story.Makes("bronze-bar", 24, 0.8);
        h.Hold(Items.Anvil).PointAtTile(2, 0).For(0.3).Click().For(0.6);
        h.Hold(Items.CopperPick).PointAtTile(2, 0);
        story.Makes("bronze-pick", 1, 1.5);
        story.Dresses("bronze-helmet", "bronze-breastplate", "bronze-leggings");
        story.Makes("bronze-hammer", 1, 0.4);
        h.PointAtTile(0, 4).For(1.6);
        Check.Equal("bronze", h.Player.Bag.WornSet?.Name ?? "", "And all three of bronze.");

        story.Bags((Items.BronzePick, 1), (Items.Arm(ArmKind.Hammer, Metal.Bronze), 1), (Items.Torch, 40));
        film.Cut();
        h.Say("/go slate-hollow").For(12);
        Check.That(story.Before(Tiles.SlateWall, out (int X, int Y) slate), "There is slate that one can stand before.");
        story.Stands(slate, Items.BronzePick);
        film.Scene("05-into-the-slate");
        h.For(0.5);
        story.Go(slate.X, slate.Y + 1);
        story.Follows(Tiles.SlateWall, Items.BronzePick, slate, 4);
        Check.That(!w.IsWall(slate.X, slate.Y), "Bronze opens it.");
        film.Cut();
    }
}
