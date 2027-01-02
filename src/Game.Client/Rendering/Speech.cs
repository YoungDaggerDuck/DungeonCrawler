// What somebody out in the world is saying (milestone 29, decision 0215): the words, since when, and to which side the bubble over their head leans. Scene.Speech.cs draws it. It is the client's: what is said is told once, and nothing of it is kept.

using Game.Content;

namespace Game.Rendering;

public sealed class Speech
{
    public string Words { get; private set; } = "";
    public double Since { get; private set; } = -99;

    /// <summary>To which side it leans, 9 while that has not been settled; and how much of it is seen just now.</summary>
    public int Leans { get; set; } = 9;
    public double Shown { get; set; } = 1;

    public void Say(string words, double now) => (Words, Since, Leans, Shown) = (TavernTalk.Plain(words), now, 9, 1);

    /// <summary>True while it is being said, and for as long as it stands there.</summary>
    public bool Stands(double now) => Words.Length > 0 && now >= Since && now - Since < TavernTalk.Lasts(Words);
}
