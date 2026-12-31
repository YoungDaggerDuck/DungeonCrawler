// The small signs of what a good meal does (decision 0157), beside the droplets at the corner of the screen: each as large as a heart. Ui/MealsView.cs shows them.

using Engine.Graphics;
using Game.Content;

namespace Game.Art;

public sealed class MealArt
{
    readonly PixelCanvas?[] made = new PixelCanvas?[Enum.GetValues<MealKind>().Length];

    static readonly IReadOnlyDictionary<char, Rgba> tones = new Pal
    {
        { 'y', "#ffcc48" }, { 'Y', "#fff2a8" }, { 'o', "#f0962c" }, { 'r', "#e8504c" }, { 'R', "#ffb8a8" }, { 'b', "#4a9ee0" }, { 'B', "#b4e4ff" }, { 'g', "#a9a9bc" }, { 'G', "#eef0f6" }, { 'd', "#63586f" }, { 'w', "#ad7848" }, { 'W', "#e0b478" }, { 'n', "#6ea690" }, { 'N', "#cae4c8" },
    };

    /// <summary>The sign of a kind of meal.</summary>
    public PixelCanvas Of(MealKind kind) => made[(int)kind] ??= Sprites.Sprite(kind switch
    {
        MealKind.Sight => ["....y....", ".y..y..y.", "..yYYYy..", "yyYYYYYyy", "..yYYYy..", ".y..y..y.", "....y...."],
        MealKind.Glow => ["....B....", "...BbB...", "..BbbbB..", ".BbBbbbB.", ".bBbbbbb.", "..bbbbb..", "...bbb..."],
        MealKind.Stout => [".GGG.GGG.", ".GnnGNNg.", ".GnnGNNg.", ".gNNgnng.", "..NNgnn..", "...Ngn...", "....g...."],
        MealKind.Digs => [".gGGGg...", "g...wGg..", "...wW.Gg.", "..wW...g.", ".wW....g.", "wW.......", "W........"],
        MealKind.Blows => [".......GG", "......GGg", ".....GGg.", "w...GGg..", ".w.GGg...", "..wWg....", ".wW.w...."],
        MealKind.Strides => ["..wwww...", "..wWWw...", "..wWww...", "o.wWwwww.", ".owWWWWww", "oo.wwwwww", "..d.d..dd"],
        MealKind.Feast => ["....y....", "....Y....", "..yYYYy..", "yYYYYYYYy", "..YYYYY..", "..YyoyY..", ".yo...oy."],
        MealKind.Luck => ["...yyyy..", "..yYYyyo.", ".yYyooyyo", ".yYyoyyyo", ".yYyyyyyo", "..yyyyoo.", "...oooo.."],
        MealKind.Sprouts => ["..rrrrr..", ".rrRrrrr.", "rrrrrrRrr", "rRrrrrrrr", "...wWw...", "...wWw...", "..wwwww.."],
        _ => [".rr...rr.", "rRrr.rrrr", "rRrrrrrrr", "rrrrrrrrr", ".rrrrrrr.", "...rrr...", "....r...."],
    }, tones);

    readonly PixelCanvas?[] draughts = new PixelCanvas?[Draughts.Count];

    /// <summary>The sign of a draught (decision 0236): a stone, a pick, a gem with an eye in it, a wave with somebody's foot on it, a horned head.</summary>
    public PixelCanvas Of(Draught what) => draughts[(int)what] ??= Sprites.Sprite(what switch
    {
        Draught.Stoneskin => ["..GGGg...", ".GGggggd.", "GGgggdggd", "Gggdggggd", "ggggggddd", ".gggdddd.", "..ddddd.."],
        Draught.Miner => [".oooooW..", "oyYYyoWW.", "oyyyyo..W", "oyyyyo..W", "oyyyyoWW.", "oyyyyo...", ".oooo...."],
        Draught.OreSight => ["....Y....", "..yyYyy..", ".yYGGGYy.", "yYGdddGYy", ".yYGdGYy.", "..yyyyy..", "....o...."],
        Draught.WaterWalk => ["..ww.....", "..www....", "..wwwww..", ".........", ".BB...BB.", "BbbBBBbbB", "bb.bbb.bb"],
        _ => ["G.......G", "GG.rrr.GG", ".GrRrrrG.", "..rrrrr..", "..rYrYr..", "...rrr...", "...rrr..."],
    }, tones);

    static readonly IReadOnlyDictionary<char, Rgba> ailing = new Pal
    {
        { 'r', "#d8402c" }, { 'o', "#f08a2c" }, { 'y', "#ffcc48" }, { 'Y', "#fff6c4" }, { 'g', "#4a9e48" }, { 'G', "#86d85c" }, { 'L', "#d8ffb0" }, { 'k', "#2c5a34" }, { 's', "#8a68c0" }, { 'S', "#c8a8f0" }, { 'b', "#b4c8d8" }, { 'B', "#e8f2f8" },
    };

    readonly PixelCanvas?[] ails = new PixelCanvas?[Ailments.Count];

    /// <summary>The sign of what ails somebody (decision 0256): a flame, a drop with bubbles in it, a snail.</summary>
    public PixelCanvas Of(Ailment what) => ails[(int)what] ??= Sprites.Sprite(what switch
    {
        Ailment.Burns => ["....r....", "...ror...", "..rroo.r.", ".rrooorr.", ".royyoor.", ".ryYYyor.", "..ryYyr.."],
        Ailment.Poisoned => ["....G....", "...GGg.L.", "..GLGgg..", ".GLGGggg.", ".GGGkgkg.", ".gGGgggg.", "..ggggg.."],
        _ => ["..sss....", ".sSSSs.B.", "sSsssSsB.", "sSsSsSsBb", "sSssSSsbb", ".sSSSsbbb", "bbbbbbbb."],
    }, ailing);

    /// <summary>The same for what is not a meal of its own: a bowl for somebody well fed, a pepper for somebody quick.</summary>
    public PixelCanvas Bowl => bowl ??= Sprites.Sprite(["..G...G..", "...G.G...", ".oyoroyo.", "rrrrrrrrr", "rRrrrrrrr", ".rrrrrrr.", "..rrrrr.."], tones);
    public PixelCanvas Pepper => pepper ??= Sprites.Sprite([".......nN", "......nn.", ".rrr.rr..", "rRrrrrr..", "rrrrrr...", ".rrrr....", "..rr....."], tones);
    PixelCanvas? bowl, pepper;
}
