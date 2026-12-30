// What there is to be seen and heard of the singing stones (Chimes.Told; decision 0224).

namespace Game.Sim;

public enum ChimeMoment
{
    /// <summary>The great one hums, and one of the five answers (the number is which note; the place is where that stands); somebody rings one, and it was the right one, or was asked for nothing; or it was not.</summary>
    Hums, Rings, Wrong,

    /// <summary>It has heard its song so far (the number is how often); it begins to open; and it is open. The place is the great one's.</summary>
    Answers, Trembles, Opens,
}
