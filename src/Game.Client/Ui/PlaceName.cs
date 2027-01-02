// The name of the biome felt where the player stands (decision 0060), shown at the top of the window as they come
// into it (PlaceNameView.cs draws it). It reads the session's felt biome at the player's tile each frame of real time.
// Once the biome felt has been another for Hold seconds running, its title shows for Shows seconds, then fades out
// over Fades; the hold keeps a border, which runs along a chunk's edge, from naming the two biomes in turn as the player
// walks along it. A world is begun where it is, unnamed: the first frame settles on the biome felt there. A place
// where nothing is felt and no map says (a world made by hand) is named nothing. It keeps no list and makes nothing a
// frame: a title is the table's own string. The song played follows the same biome, settled the same way (Biome).
// A site (decision 0213) is no biome and has no song: its name shows once, as the map takes it in, and while the player is
// in it the rock or the land it is made of is not named over it.

using Engine;
using Game.Art;
using Game.Sim;
using Game.Worlds;

namespace Game.Ui;

public sealed class PlaceName
{
    /// <summary>Seconds a biome must be felt before it is named, how long its name shows, and how long it fades.</summary>
    public const double Hold = 1, Shows = 3, Fades = 0.5;

    bool settled;
    int named, coming = -2, places;
    double held, left;

    /// <summary>The name showing, or fading: the felt biome's title.</summary>
    public string Text { get; private set; } = "";

    /// <summary>
    /// The biome settled on, by its place in the tables: the one named last, once felt for Hold seconds running (the
    /// first frame's at once); -1 for none, or before the first frame. The music follows it (Playing).
    /// </summary>
    public int Biome => settled ? named : -1;

    /// <summary>True while the name shows, or fades.</summary>
    public bool Showing => left > 0;

    /// <summary>How much of the name shows, from 1 down to 0 as it fades.</summary>
    public double Fade => Math.Clamp(left / Fades, 0, 1);

    /// <summary>A frame's real seconds go by, with the player standing where the session says.</summary>
    public void Frame(double seconds, GameSession session)
    {
        left = Math.Max(0, left - seconds);
        Player player = session.Player;
        int felt = session.Felt.At(Num.FloorToInt(player.Body.X / World.TS), Num.FloorToInt(player.Body.Y / World.TS));
        if (!settled)
        {
            (settled, named, places) = (true, felt, session.Chart.Places.Count);
            return;
        }
        bool inSite = session.Chart.Inside == Chart.Ashore || session.Generation.Plan is { } plan && session.Chart.Inside is >= 0 and var kind && plan.Structures.All[kind].Kind.Small;
        if (session.Chart.Places.Count > places && inSite) (Text, left) = (MapArt.TitleOf(MapArt.AsSeen(session, session.Chart.Places[^1])), Shows + Fades);
        places = session.Chart.Places.Count;
        if (felt == named)
        {
            (coming, held) = (-2, 0);
            return;
        }
        if (felt != coming) (coming, held) = (felt, 0);
        held += seconds;
        if (held < Hold) return;
        (named, coming, held) = (felt, -2, 0);
        if (felt < 0 || inSite) return;
        Text = session.Rules.Biomes[felt].Kind.Title;
        left = Shows + Fades;
    }

    /// <summary>Forgets what was named, for a session attached afresh: its first frame settles again.</summary>
    public void Reset() => (settled, coming, held, left, Text) = (false, -2, 0, 0, "");
}
