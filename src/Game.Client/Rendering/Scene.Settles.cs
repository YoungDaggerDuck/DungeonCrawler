// What has settled on whoever is in the scene (decision 0178; Scene.cs is the hub): ash on the player's hair or hat and shoulders after a walk through silver grass, on a friend's, on the back of a beast that came after them. How much of it there is their steps say (Life/Settlings.cs); where it lies the shape of them says
// (Art/Settling/SettleMap.cs); it is a picture of its own laid over theirs, so nobody's own pictures know of it. And what goes is seen to go: the very flakes that are gone from a hat are the ones that fall from it, each from its own place and height.

using Engine;
using Engine.Graphics;
using Game.Art;
using Game.Content;
using Game.Life;
using Game.Sim;
using Game.Worlds;

namespace Game.Rendering;

public sealed partial class Scene
{
    /// <summary>What lies on whom: for tests, and for a film that begins in the middle.</summary>
    public Settlings Settlings { get; } = new();

    /// <summary>How much of all there is room for a blow shakes off; and the most flakes that fall at once.</summary>
    const double ShakenByABlow = 0.22;
    const int MostFlakes = 70;

    readonly Mulberry32 flakes = new(0xF1A4E5);
    bool playerWasHit;

    // What the ground under a place throws up at a step: nothing, if there is a floor over it.
    static SettleKind? ThrownUpAt(World world, double x, double y)
    {
        int tx = Num.FloorToInt(x / World.TS), ty = Num.FloorToInt(y / World.TS);
        return world.GetTile(TileLayer.Floor, tx, ty) != Tiles.None ? null : SettleKinds.ThrownUpBy(world.GetTile(TileLayer.Ground, tx, ty));
    }

    // The player's: their figure is the mover just put there. `shows` is false while something else is seen of them than themselves (a flash of white, a slime).
    void SettleOnPlayer(GameSession session, in FigureLook look, Heading heading, FigurePose pose, FigurePose legs, int up, bool shows = true)
    {
        Player player = session.Player;
        Settlings.Lying lies = Settlings.Goes(Settlings.You, PlayerX, PlayerY, ThrownUpAt(session.World, PlayerX, PlayerY + player.Body.HalfH - 1), session.Clock);
        bool hit = player.FlashFor > 0;
        if (hit && !playerWasHit && lies.Level > 0) lies = Settlings.Shake(Settlings.You, ShakenByABlow) with { Was = lies.Was };
        playerWasHit = hit;
        if (lies.Kind is not { } kind) return;
        if (lies.Was > lies.Level) Flakes(art.SettlesOn(look, heading), kind, lies, Movers[^1], player.Body.X - player.PreviousX, player.Body.Y - player.PreviousY);
        if (lies.Level > 0 && shows) Movers.Add(LaidOver(Movers[^1], art.Settled(look, heading, pose, legs, up, kind, lies.Level)));
    }

    // All that lies on the player goes at once: they are ravens, or they have sat down. Of the first one sees it go.
    void ShakeOffPlayer(GameSession session, in FigureLook look, bool seen)
    {
        Settlings.Lying lies = Settlings.On(Settlings.You);
        if (lies is not { Level: > 0, Kind: { } kind }) return;
        Settlings.Shake(Settlings.You, 1);
        if (seen) Flakes(art.SettlesOn(look, session.Player.Heading), kind, new Settlings.Lying(kind, 0, lies.Level), new Mover { X = PlayerX, Y = PlayerY + session.Player.Body.HalfH }, 0, 0);
    }

    // Anybody else's, by their number and by the picture of them standing.
    void SettleOn(int who, World world, in Seen standing, in Seen now, double clock, bool shows)
    {
        Mover mover = Movers[^1];
        Settlings.Lying lies = Settlings.Goes(who, mover.X, mover.Y, ThrownUpAt(world, mover.X, mover.Y - 2), clock);
        if (lies.Kind is not { } kind || Math.Abs(mover.X - PlayerX) > seenX + 32 || Math.Abs(mover.Y - PlayerY) > seenY + 40) return;
        if (lies.Was > lies.Level && art.SettlesOn(standing) is { } map) Flakes(map, kind, lies, mover, 0, 0);
        if (lies.Level > 0 && shows && art.Settled(standing, now, kind, lies.Level) is { } over) Movers.Add(LaidOver(mover, over));
    }

    // A picture of what lies on somebody, just before theirs, in the same water and over the same ground.
    static Mover LaidOver(in Mover of, PixelCanvas what) => new()
    {
        Picture = what, OriginX = SettleField.FeetX, OriginY = SettleField.FeetY, X = of.X, Y = of.Y, H = of.H, Sunk = of.Sunk, Seen = of.Seen, Depth = (of.Depth != 0 ? of.Depth : of.Y) + 0.02, Order = of.Order, Id = of.Id + LaidId,
    };

    const int LaidId = 1 << 20;

    // What has just gone from somebody falls: each flake from where it lay. They keep a little of the way whoever wore them went, and the air takes them a little east.
    void Flakes(SettleMap map, SettleKind kind, in Settlings.Lying lies, in Mover of, double goesX, double goesY)
    {
        byte[] rank = map.Rank(kind);
        double from = SettleArt.LimitOf(kind, lies.Level), to = SettleArt.LimitOf(kind, lies.Was);
        int many = 0;
        for (int i = 0; i < rank.Length && many < MostFlakes; i++)
        {
            if (rank[i] == 0 || rank[i] <= from || rank[i] > to) continue;
            many++;
            double up = map.Up[i], x = of.X + i % SettleField.Wide - SettleField.FeetX, y = of.Y + i / SettleField.Wide - SettleField.FeetY + up;
            Temple.Dust.Add(new Dust.Speck
            {
                X = x, Y = y, H = up + of.H, VX = 6 + 22 * goesX + 10 * (flakes.Between(0.0, 1.0) - 0.5), VY = 14 * goesY, VH = -4 - 10 * flakes.Between(0.0, 1.0), Weight = 16, Lasts = 1.1 + 0.9 * flakes.Between(0.0, 1.0), Colour = kind.Tones[^(1 + flakes.Below(3))], Size = 1,
            });
        }
    }
}
