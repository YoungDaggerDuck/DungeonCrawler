// What there is to be seen and heard in the house of yesterday (Yesterdays.Told; decision 0227).

namespace Game.Sim;

public enum YesterMoment
{
    /// <summary>The lantern is taken off its stone, and its light goes out over the hall; it is put back, or has gone back by itself, for whoever had it has left.</summary>
    Taken, Back,

    /// <summary>Somebody has eaten with them; the chest is open, and all of them wave; the light is out; and it burns again.</summary>
    Eats, Waves, Out, Burns,
}
