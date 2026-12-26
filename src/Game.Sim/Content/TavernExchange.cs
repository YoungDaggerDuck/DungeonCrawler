// A few words two people of the tavern have with one another (decision 0143; the owner: "alive with NPCs also talking to each other"): who the two are (nobody named: anybody), and what is said, turn by turn, whoever begins first. TavernTalk.Among.cs has them all.
//
// A line may begin with a mark of how it is taken: ~ the other laughs at it, * the other is glad of it, ! it is said loud.

namespace Game.Content;

public sealed record TavernExchange(Folk A, Folk B, string[] Lines)
{
    /// <summary>From and until which hour of the day it may be said.</summary>
    public double From { get; init; }
    public double Until { get; init; } = 24;

    /// <summary>Only while Ebbe plays, or only while he does not; 0 for either.</summary>
    public int Music { get; init; }

    /// <summary>Only out of doors (1), or only within (2); 0 for either.</summary>
    public int Where { get; init; }

    /// <summary>What is said, without its mark; and the mark, a space for none.</summary>
    public string Says(int line) => Marked(line) ? Lines[line][1..] : Lines[line];
    public char Mark(int line) => Marked(line) ? Lines[line][0] : ' ';
    bool Marked(int line) => Lines[line][0] is '~' or '*' or '!';
}
