// What one of the enemies of the wide world is seen doing (decision 0256). foes/poses.py names them by the same names, each figure those it has; FoePictures.cs finds a figure's picture for one of them, and Scene.Foes.cs says which of them shows at a moment.

namespace Game.Art;

public enum FoePose
{
    /// <summary>Standing.</summary>
    Stand,

    /// <summary>Eight steps of a walk.</summary>
    Walk0, Walk1, Walk2, Walk3, Walk4, Walk5, Walk6, Walk7,

    /// <summary>On its way to being ready, and ready to strike or to let fly.</summary>
    Ready0, Ready,

    /// <summary>The blow: half of the way, all of it, and coming back from it.</summary>
    Strike0, Strike1, Strike2,

    /// <summary>Falling apart, twelve pictures of it; lying there with its light on; and with its light out.</summary>
    Down0, Down1, Down2, Down3, Down4, Down5, Down6, Down7, Down8, Down9, Down10, Down11, Lies, Out,

    /// <summary>Wings up, level, and down.</summary>
    Fly0, Fly1, Fly2,

    /// <summary>Lying there as what it is taken for.</summary>
    Hides,

    /// <summary>Laughing at somebody, two pictures of it; and sitting on the ground, by a fire.</summary>
    Laugh0, Laugh1, Sits,

    /// <summary>Struck, or springing back: thrown back with its arms flung out, its face to whoever it was.</summary>
    Hurt,

    /// <summary>For one that can do two things: making ready for the other one, and doing it; and standing with what it carries out, or gone (decision 0265).</summary>
    Other0, Other1, Empty,

    /// <summary>A hand held out, and something coming into it: two pictures of it (decision 0275).</summary>
    Takes0, Takes1,
}
