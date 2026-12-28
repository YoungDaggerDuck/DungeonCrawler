// The buttons of a chest's window, in their order (Layout.ChestButtons; decision 0169).

namespace Game.Ui;

public enum ChestButton
{
    /// <summary>Everything out; everything in; only what the chest has some of already; and the chest put in order.</summary>
    TakeAll,
    PutAll,
    Alike,
    Sort,
}
