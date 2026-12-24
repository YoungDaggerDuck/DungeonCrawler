// What somebody of the tavern can be seen doing (decision 0142): each is a picture from every side it can be told apart from. The order is that of ACTS in tools/mockups/export_folk.py, which writes them; Own is the first of six that go round, of what is only theirs (she
// knits, he plays), and of one who has none it is them standing.
// Of the Stranger, who sits behind a table of his own and does nothing else, Sit and the six after it are what of him is over its board, as he sits still and in each of the six that are only his.

namespace Game.Art;

public enum FolkAct
{
    Stand, Walk, Walk1, Walk2, Walk3, Walk4, Walk5,
    Shut, Say, Tell, Point, Laugh, Glad, Drink, Hold, Cheer, Wave, Waves,
    Sit, SitShut, SitSay, SitTell, SitPoint, SitLaugh, SitDrink, SitHold, SitCheer,
    Own, Own1, Own2, Own3, Own4, Own5,
}

public static class FolkActs
{
    /// <summary>The same done sitting down, if they sit.</summary>
    public static FolkAct Seated(this FolkAct act, bool sits) => !sits ? act : act switch
    {
        FolkAct.Stand => FolkAct.Sit, FolkAct.Shut => FolkAct.SitShut, FolkAct.Say => FolkAct.SitSay, FolkAct.Tell => FolkAct.SitTell, FolkAct.Point => FolkAct.SitPoint,
        FolkAct.Laugh or FolkAct.Glad => FolkAct.SitLaugh, FolkAct.Drink => FolkAct.SitDrink, FolkAct.Hold => FolkAct.SitHold, FolkAct.Cheer => FolkAct.SitCheer, _ => act,
    };
}
