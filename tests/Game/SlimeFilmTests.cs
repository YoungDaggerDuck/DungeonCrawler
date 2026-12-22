// The slimes filmed in the real window (decision 0114), each where it belongs and doing what it does to a player who plays with
// keys and the pointer: build/shots/slimes/film/<name>/, a frame of the window for each fifteenth of a second. The film is for
// the eye; what each does is held by SlimeTests.

using Engine.Graphics;
using Engine.Testing;
using Game.Art;
using Game.Content;
using Game.Rendering;
using Game.Sim;
using Game.Worlds;
using Microsoft.Xna.Framework.Input;

namespace Tests.Game;

public static class SlimeFilmTests
{
    const int TS = World.TS;

    sealed class Take : IDisposable
    {
        readonly WindowShots window;
        int saved;

        public Hands H { get; }
        public int X { get; }
        public int Y { get; }

        /// <summary>A room to film in: where a line of the console takes one, 17 tiles by 9 swept clear, lit by torches.</summary>
        public Take(Renderer2D renderer, ArtLibrary art, string name, string go, ushort wall, ushort ground)
        {
            string folder = Repo.PathOf("build", "shots", "slimes", "film", name);
            if (Directory.Exists(folder)) Directory.Delete(folder, true);
            H = new Hands(NewGame.Start(1), art);
            H.Session.Spawning.Quiet = true;
            window = new WindowShots(renderer, art, H, folder);
            if (go.Length > 0) H.Say(go).For(0.6);
            (X, Y) = ((int)Math.Floor(H.Player.Body.X / TS), (int)Math.Floor(H.Player.Body.Y / TS));
            foreach (Mob mob in H.Session.Mobs.All.ToList()) H.Session.Fighting.Land(mob, new Hit(10000, 0, 0, H.Player));
            for (int y = -5; y <= 5; y++)
                for (int x = -9; x <= 9; x++)
                {
                    bool rim = Math.Abs(x) == 9 || Math.Abs(y) == 5;
                    if (rim && wall == Tiles.None) continue;
                    H.World.SetTile(TileLayer.Object, X + x, Y + y, Tiles.None);
                    // The place's own ground where it has one; the ground named where there was rock, water or a pit.
                    if (H.World.IsWall(X + x, Y + y) || Tiles.NoFooting(H.World.GetTile(TileLayer.Ground, X + x, Y + y))) H.World.SetTile(TileLayer.Ground, X + x, Y + y, ground);
                    H.World.SetTile(TileLayer.Wall, X + x, Y + y, rim ? wall : Tiles.None);
                }
            if (wall != Tiles.None)
                foreach ((int x, int y) in new[] { (-6, -4), (-1, -4), (6, -4), (-7, 3), (-2, 4), (3, 4), (7, 3) }) H.World.SetTile(TileLayer.Object, X + x, Y + y, Tiles.Torch);
            (ushort, int)[] carried = [(Items.StoneSword, 1), (Items.StonePick, 1), (Items.WoodBow, 1), (Items.Torch, 12), (Items.Wood, 14), (Items.Gel, 6), (Items.Stone, 23), (Items.WoodSword, 1)];
            for (int i = 0; i < Bag.Hotbar; i++) H.Player.Bag.Put(i, i < carried.Length ? new ItemStack(carried[i].Item1, carried[i].Item2) : ItemStack.Empty);
            H.Tap(Keys.D1).RestPointer();
        }

        public Take Stand(double x, double y) { H.Player.StandAt((X + x) * TS, (Y + y) * TS); H.For(1.2); return this; }
        public Mob Bring(ushort slime, double x, double y) => H.Session.Mobs.Spawn(slime, (X + x) * TS, (Y + y) * TS);

        public Take Roll(double seconds)
        {
            for (int i = 0; i < (int)Math.Round(seconds * 15); i++)
            {
                for (int k = 0; k < 4; k++) H.Frame();
                window.Save($"{saved++:000}", pointer: false);
            }
            return this;
        }

        public bool RollUntil(Func<bool> done, double atMost)
        {
            for (int i = 0; i < (int)(atMost * 15) && !done(); i++) Roll(1 / 15.0);
            return done();
        }

        public Take Walk(Keys key, double seconds) { H.Down(key); Roll(seconds); H.Up(key); return this; }

        /// <summary>Walks up to a creature, as a player does with four keys, until it is within reach or is dead.</summary>
        public Take Near(Mob at, double atMost)
        {
            for (int i = 0; i < (int)(atMost * 15) && at.Alive; i++)
            {
                double dx = at.Body.X - H.Player.Body.X, dy = at.Body.Y - H.Player.Body.Y;
                foreach ((Keys key, bool down) in new[] { (Keys.D, dx > 9), (Keys.A, dx < -9), (Keys.S, dy > 9), (Keys.W, dy < -9) })
                    if (down) H.Down(key); else H.Up(key);
                if (dx * dx + dy * dy < 20 * 20) break;
                Roll(1 / 15.0);
            }
            foreach (Keys key in new[] { Keys.W, Keys.A, Keys.S, Keys.D }) H.Up(key);
            return this;
        }

        /// <summary>Goes after a creature and strikes till it is dead.</summary>
        public Take Finish(Mob at)
        {
            for (int i = 0; i < 14 && at.Alive; i++) Near(at, 2).Strike(at, 0.4);
            return this;
        }

        public Take Strike(Mob at, double seconds)
        {
            H.PointAt(at.Body.X / TS, at.Body.Y / TS).Button();
            Roll(seconds);
            H.Button(false).RestPointer();
            return this;
        }

        public void Dispose() => window.Dispose();
    }

    [GpuTest]
    public static void TheFiveSlimesFilmed(Renderer2D renderer)
    {
        var art = new ArtLibrary();

        using (var moss = new Take(renderer, art, "1-moss", "", Tiles.EarthWall, Tiles.EarthGround))
        {
            moss.Stand(-3.5, 0.5);
            Mob slime = moss.Bring(Creatures.MossSlime, 3.2, 0.5);
            Check.That(moss.RollUntil(() => slime.State == MobState.Attack && !slime.WindingUp, 5), "The moss slime comes and leaps.");
            moss.RollUntil(() => slime.State != MobState.Attack, 2);
            moss.RollUntil(() => slime.State == MobState.Attack && !slime.WindingUp, 6);
            moss.Walk(Keys.W, 0.55);
            moss.Finish(slime);
            moss.Roll(0.8);
        }
        using (var petal = new Take(renderer, art, "2-petal", "/go meadow", Tiles.None, Tiles.SkyGrass))
        {
            petal.Stand(-3.5, 0.5);
            Mob slime = petal.Bring(Creatures.PetalSlime, 1.8, 0.5);
            petal.RollUntil(() => Math.Abs(slime.Body.X - petal.H.Player.Body.X) < 1.7 * TS, 5);
            for (int i = 0; i < 6 && slime.Alive; i++) petal.Strike(slime, 0.6);
            Check.That(!slime.Alive, "The petal slime is killed.");
            petal.Roll(0.9);
            for (int i = 0; i < 12; i++)
            {
                Mob? next = petal.H.Session.Mobs.All.Where(m => m.Alive && m.Kind.Family == "slime").OrderBy(m => Math.Abs(m.Body.X - petal.H.Player.Body.X) + Math.Abs(m.Body.Y - petal.H.Player.Body.Y)).FirstOrDefault();
                if (next == null) break;
                petal.Near(next, 1).Strike(next, 0.4);
            }
            petal.Roll(0.8);
        }
        using (var puddle = new Take(renderer, art, "3-puddle", "/go mossdeep", Tiles.MossrockWall, Tiles.Loam))
        {
            puddle.H.Hold(Items.WoodSword);
            puddle.Stand(-6.5, 0.5);
            Mob slime = puddle.Bring(Creatures.PuddleSlime, 0.5, 0.5);
            puddle.Roll(0.8);
            puddle.H.Down(Keys.D);
            Check.That(puddle.RollUntil(() => puddle.H.Player.SwallowedBy != 0, 4), "The puddle takes the player in.");
            puddle.H.Up(Keys.D);
            puddle.Roll(1.2);
            puddle.H.PointAt(slime.Body.X / TS + 2, slime.Body.Y / TS).Button();
            Check.That(puddle.RollUntil(() => puddle.H.Player.SwallowedBy == 0, 4), "And is struck off.");
            puddle.H.Button(false).RestPointer();
            puddle.Roll(0.7).Finish(slime);
            puddle.Roll(0.6);
        }
        using (var ember = new Take(renderer, art, "4-ember", "/go cinderways", Tiles.BasaltWall, Tiles.Ash))
        {
            ember.Stand(-4.5, 0.5);
            Mob slime = ember.Bring(Creatures.EmberSlime, 2.8, 0.5);
            Check.That(ember.RollUntil(() => slime.WindingUp, 8), "The ember slime comes and swells.");
            ember.Roll(0.3).Walk(Keys.W, 0.5);
            ember.H.Down(Keys.A);
            ember.RollUntil(() => slime.State == MobState.Dying, 2);
            ember.H.Up(Keys.A);
            ember.Roll(2.4);
        }
        using (var bone = new Take(renderer, art, "5-bone", "/go barrow", Tiles.StoneWall, Tiles.StoneGround))
        {
            bone.Stand(-3.5, 0.5);
            Mob slime = bone.Bring(Creatures.BoneSlime, 3.5, 0.5);
            Check.That(bone.RollUntil(() => bone.H.Session.Flight.All.Count > 0, 5), "The bone slime spits its skull.");
            bone.Walk(Keys.W, 0.4).Finish(slime);
            bone.Roll(1);
        }
    }
}
