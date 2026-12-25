// Which of the things somebody of the tavern does (FolkAct.cs) looks how while they sit.

namespace Game.Art;

public static class FolkActs
{
    /// <summary>The same done sitting down, if they sit.</summary>
    public static FolkAct Seated(this FolkAct act, bool sits) => !sits ? act : act switch
    {
        FolkAct.Stand => FolkAct.Sit, FolkAct.Shut => FolkAct.SitShut, FolkAct.Say => FolkAct.SitSay, FolkAct.Tell => FolkAct.SitTell, FolkAct.Point => FolkAct.SitPoint,
        FolkAct.Laugh or FolkAct.Glad => FolkAct.SitLaugh, FolkAct.Drink => FolkAct.SitDrink, FolkAct.Hold => FolkAct.SitHold, FolkAct.Cheer => FolkAct.SitCheer, _ => act,
    };
}
