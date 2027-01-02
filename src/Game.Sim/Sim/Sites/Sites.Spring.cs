// Warm water in the rock (Sites.cs is the hub; the owner, 30 December 2026: "hot spring: no need for interaction - you just walk in and it heals - no drop things into it. Maybe shallower, more see-through water and some bubbles"). One wades in to the shins, and for as long as one is in it
// hearts come back one after another, and Glow with them, whatever else one does.

using Engine;
using Game.Content;
using Game.Worlds;

namespace Game.Sim;

public sealed partial class Sites
{
    /// <summary>How often a heart comes back to whoever is in it, in seconds, and how much Glow with it.</summary>
    public const double HeartEvery = 0.7, GlowEach = 8;

    // For how long the player has been in it since the last heart, in seconds.
    double wadesFor;

    /// <summary>True while the player stands in a hot spring.</summary>
    public bool InSpring => s.Player.Alive && !s.Player.IsGoing && !s.Player.IsRavens && Under(s.Player.Body) == Tiles.HotSpring;

    // The ground under somebody's feet that they are in: nothing where a floor lies over it.
    ushort Under(in Body body)
    {
        int x = Num.FloorToInt(body.X / TS), y = Num.FloorToInt((body.Y + body.HalfH - 1) / TS);
        return s.World.GetTile(TileLayer.Floor, x, y) == Tiles.None ? s.World.GetTile(TileLayer.Ground, x, y) : Tiles.None;
    }

    void StepSprings(double dt)
    {
        if (!InSpring)
        {
            wadesFor = 0;
            return;
        }
        wadesFor += dt;
        if (wadesFor < HeartEvery - dt / 2) return;
        wadesFor = 0;
        Player player = s.Player;
        player.Glow = Math.Min(GlowStore.Most, player.Glow + GlowEach);
        if (player.Health >= player.MaxHealth) return;
        player.Mend(Player.PerHeart);
        s.Sounds.At(Cues.HeartFills, player.Body.X, player.Body.Y);
        Tell(SiteMoment.Mends, player.Body.X, player.Body.Y - 12);
    }
}
