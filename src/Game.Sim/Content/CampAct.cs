// What one of them is about in their camp while nobody disturbs them (CampPlan.cs; decisions 0216 and 0258).

namespace Game.Content;

public enum CampAct
{
    /// <summary>They sit by the fire; stand and warm their hands; stand and keep watch; rummage in what they have; walk up and down before a tent.</summary>
    Sits, Warms, Watches, Rummages, Strolls,

    /// <summary>They are up in the tower, and see farther than anybody.</summary>
    Perches,

    /// <summary>They are in their hut by day too, and come out when it gets loud.</summary>
    Within,
}
