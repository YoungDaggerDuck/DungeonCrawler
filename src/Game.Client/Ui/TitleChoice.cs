// What was chosen on the title menu in a frame (TitleMenu.cs), for Running (Game.Client/Program) to carry out.
namespace Game.Ui;

public enum TitleChoice
{
    /// <summary>Nothing yet.</summary>
    None,

    /// <summary>Go on with the world played last.</summary>
    Continue,

    /// <summary>Show the new-world page, with a name and a seed offered.</summary>
    NewWorld,

    /// <summary>Begin a new world with the name and the seed typed.</summary>
    Begin,

    /// <summary>Close the game.</summary>
    Quit,
}
