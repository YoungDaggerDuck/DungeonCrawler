// How a slime is held at a moment (decision 0114), which SlimeArt paints: breathing as it stands, the parts of a hop, and
// what one kind alone does. Which one shows when is the scene's (Scene.Slimes.cs).

namespace Game.Art;

public enum SlimePose
{
    /// <summary>Standing: as it is, a little taller, a little wider, and with its eyes shut.</summary>
    Stand, Tall, Wide, Blink,

    /// <summary>A hop: down a little, down low, leaving the ground, through the air, coming down, flat on the ground, up again.</summary>
    Squat, Crouch, Launch, Rise, Fall, Splat, Gather,

    /// <summary>Struck.</summary>
    Hurt,

    /// <summary>Getting up from lying as a puddle, first and second.</summary>
    Wells, Stands,

    /// <summary>Round someone: two, for it wobbles.</summary>
    Holds, HoldsWide,

    /// <summary>Swelling before it bursts, more and more.</summary>
    Swells, SwellsMore, SwellsMost, SwellsFull,

    /// <summary>Drawing breath to spit, and spitting.</summary>
    Gapes, Spits,
}
