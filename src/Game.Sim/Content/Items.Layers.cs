// What the layers of rock give (milestone 25, decision 0180; Items.cs is the hub, and has their numbers): each rock as a block, to be set down again wherever one likes, and the three picks that break them.

namespace Game.Content;

public static partial class Items
{
    static ItemKind[] OfTheLayers() =>
    [
        new() { Id = CopperPick, Name = "copper-pick", Title = "Copper pick", Stack = 1, Harm = 240, Swing = 0.35, Blow = "pick", Worth = 120, Says = "Breaks rimstone" },
        new() { Id = BronzePick, Name = "bronze-pick", Title = "Bronze pick", Stack = 1, Harm = 380, Swing = 0.35, Blow = "pick", Worth = 260, Says = "Breaks slate, and marble" },
        new() { Id = IronPick, Name = "iron-pick", Title = "Iron pick", Stack = 1, Harm = 560, Swing = 0.35, Blow = "pick", Worth = 480, Says = "Breaks deeprock" },
        new() { Id = Rimstone, Name = "rimstone", Title = "Rimstone", Plural = "Rimstone", Places = "rimstone-wall", Worth = 3 },
        new() { Id = Slate, Name = "slate", Title = "Slate", Plural = "Slate", Places = "slate-wall", Worth = 5 },
        new() { Id = Deeprock, Name = "deeprock", Title = "Deeprock", Plural = "Deeprock", Places = "deeprock-wall", Worth = 8 },
        new() { Id = Sandstone, Name = "sandstone", Title = "Sandstone", Plural = "Sandstone", Places = "sandstone-wall", Worth = 3 },
        new() { Id = WhiteMarble, Name = "white-marble", Title = "White marble", Plural = "White marble", Places = "white-marble-wall", Worth = 10 },
        new() { Id = RoseMarble, Name = "rose-marble", Title = "Rose marble", Plural = "Rose marble", Places = "rose-marble-wall", Worth = 12 },
        new() { Id = NavyMarble, Name = "navy-marble", Title = "Navy marble", Plural = "Navy marble", Places = "navy-marble-wall", Worth = 25 },
        new() { Id = IronOre, Name = "iron-ore", Title = "Iron ore", Plural = "Iron ore", Worth = 35 },
    ];
}
