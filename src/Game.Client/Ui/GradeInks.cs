// How rare a fish is, in a word and a colour (FishGrade; decision 0159): one ink for the paper of the book, and one that reads on the dark of a card or a note.

using Engine.Graphics;
using Game.Content;

namespace Game.Ui;

public static class GradeInks
{
    static readonly Rgba[] paper = [Rgba.Hex("#8a6f50"), Rgba.Hex("#4f8a34"), Rgba.Hex("#2f6cae"), Rgba.Hex("#8a45b4"), Rgba.Hex("#c07a12")];
    static readonly Rgba[] dark = [Rgba.Hex("#d0c8b8"), Rgba.Hex("#96ce84"), Rgba.Hex("#70b0f0"), Rgba.Hex("#d08cf4"), Rgba.Hex("#ffce5c")];
    static readonly string[] words = ["Common", "Now and then", "Rare", "Very rare", "Hardly anybody has seen one"];

    public static Rgba OnPaper(FishGrade grade) => paper[(int)grade];
    public static Rgba OnDark(FishGrade grade) => dark[(int)grade];
    public static string Word(FishGrade grade) => words[(int)grade];
}
