// What the swords there is only one of do while somebody has them in the hand (decision 0238; Scene.Feats.cs is the hub): the watchers' lamp gives light as long as it is chosen. How they are swung is in Scene.Swings.cs, as every sword's is, and what flies from them in Scene.Feats.Shots.cs.

using Engine;
using Game.Art;
using Game.Content;
using Game.Sim;

namespace Game.Rendering;

public sealed partial class Scene
{
    void AddHeldRelic(GameSession session, double clock)
    {
        Player player = session.Player;
        if (player.Held.IsEmpty || Items.Of(player.Held.Item).Feat is not (not Feat.None and var feat)) return;
        if (FeatKinds.Of(feat) is { Lights: > 0 } lamp) Lights.Add(new MovingLight { X = PlayerX, Y = PlayerY, Reach = lamp.Lights, Colour = WardenLight, Strength = 0.80 + 0.03 * Math.Sin(clock * 5.1) });
        // The old whale is made as her sword is first chosen, not as she first leaps.
        if (feat == Feat.Whale) oldWhale ??= new StarWhale(66, 1.25);
    }
}
