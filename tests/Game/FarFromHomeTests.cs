// What is small and many (chips, stings, flakes) is left out where no window reaches, and that is asked in the world's own places (Scene.OffScreen): asked in a place's, as it once was, all of it was seen only near the middle of the world and nobody noticed for days. So: what is seen near home is seen far
// from it.

using Engine.Testing;
using Game.Content;
using Game.Sim;
using Game.Worlds;
using Microsoft.Xna.Framework.Input;
using Tests.Support;

namespace Tests.Game;

public static class FarFromHomeTests
{
    [Test]
    public static void ChipsFlyWhereverOneDigs()
    {
        var h = new Hands(NewGame.Start(1));
        foreach ((int x, int y) in new[] { (0, 0), (150, -90), (-260, 210) })
        {
            h.Say($"/go {x} {y}").For(0.6);
            // A block of stone right beside them, whatever the land is made of there.
            int px = (int)Math.Floor(h.Player.Body.X / World.TS), py = (int)Math.Floor(h.Player.Body.Y / World.TS);
            h.World.SetTile(TileLayer.Object, px + 1, py, Tiles.None);
            h.World.SetTile(TileLayer.Wall, px + 1, py, Tiles.StoneWall);
            h.For(0.1);
            int most = 0;
            h.Session.Digging.Strike(px + 1, py, 110);
            for (int k = 0; k < 6; k++)
            {
                h.Frame();
                most = Math.Max(most, h.Playing.Scene.Temple.Dust.Count);
            }
            Check.That(most > 0, $"Chips fly where one digs, at {px}, {py} as at home: {most} were seen.");
            h.For(1);
        }
    }
}
