// How it stands with one clearing of those a folk may live in (Camps.cs; decisions 0216 and 0258): who is there, since when, how far their camp has grown, and who of them is alive. There is one of it to every clearing near home from the first, and one to each farther off from when somebody comes near it; all of it is saved and hashed.

using Game.Content;

namespace Game.Sim;

public sealed class Camp
{
    /// <summary>Its number, from 1: what a creature of it has as Mob.Camp.</summary>
    public required int Number { get; init; }

    /// <summary>The corner of its clearing, in tiles, and which layout that is (CampPlan.Layouts).</summary>
    public required int X { get; init; }
    public required int Y { get; init; }
    public required int Shape { get; init; }

    /// <summary>True for a clearing on home's land: one of those they move between.</summary>
    public bool NearHome { get; init; }

    public CampLayout Layout => CampPlan.Layouts[Shape];

    /// <summary>In which land it lies.</summary>
    public CampLand Land { get; init; }

    /// <summary>Who lives there, or did last; and what they make of the place.</summary>
    public CampFolk Folk { get; set; }
    public CampSetting Setting => Layout.Of(Folk);

    /// <summary>Since which hour of the world they have been here (Calendar's hours, from the first day's midnight; before a world began it is under 0); nothing for a clearing that is empty.</summary>
    public double? Since { get; set; }

    /// <summary>At which hour the last of them fell, if they have been beaten and are not back.</summary>
    public double? Beaten { get; set; }

    /// <summary>The hour somebody was last near it.</summary>
    public double Seen { get; set; }

    /// <summary>The hour their last tent there came down, if one ever did: for some days nobody settles there again if there is anywhere else.</summary>
    public double? Left { get; set; }

    /// <summary>What has been set up in it: the stage of what stands there (0 for nothing), and which of its posts have somebody alive, a bit to a post.</summary>
    public int Stage { get; set; }
    public int Alive { get; set; }

    /// <summary>True while its people are in the world, because the player is near enough.</summary>
    public bool Here { get; set; }

    /// <summary>For how many seconds one or another of them has been after somebody; for how many more the bell is heard; and for how many more they are where it hangs, to see who rang it.</summary>
    public double Alarm { get; set; }
    public double Rings { get; set; }
    public double Lured { get; set; }

    /// <summary>True once whoever wears one of their masks has been found out (Trick.Masks), until they have been left alone.</summary>
    public bool Angry { get; set; }

    /// <summary>How long until a fire nobody tends goes out, in seconds.</summary>
    public double Dims { get; set; }

    /// <summary>Who is in its cage: 0 nobody, 1 somebody of the tavern's, 2 a beast.</summary>
    public int Captive { get; set; }

    /// <summary>True for a camp with somebody of it about, or a tent they will come back to.</summary>
    public bool Lived => Since != null;
}
