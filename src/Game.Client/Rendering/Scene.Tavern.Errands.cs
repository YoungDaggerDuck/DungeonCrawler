// What the errands have changed at the tavern (decision 0156; Scene.Tavern.cs is the hub): over the bar the bell of the Captain's ship, which rings once as the sun goes down, and Grandfather in oils, in a frame; on the bar a glass box (Scene.Bowls.cs). What has been done is Game.Sim's Errands to say.

using Engine.Graphics;
using Game.Art;
using Game.Content;
using Game.Sim;

namespace Game.Rendering;

public sealed partial class Scene
{
    // Where they hang, in pixels from the hollow's corner: the bell's arm at the right end of the shelf, the picture in the middle of it; and the foot of the shelf, which they belong to.
    const int BellX = 477, BellY = 81, PaintingX = 416, PaintingY = 71, ShelfFoot = 108;

    void AddEarned(GameSession session)
    {
        ErrandState birger = session.Errands["birger"];
        AddGlassBox(session, birger, session.Clock);
        if (birger.Past("bell"))
        {
            // It swings out for some seconds after it was struck.
            double since = session.Tavern.BellFor, swing = since < 0 ? 0 : Math.Sin(since * 6.4) * Math.Max(0, 1 - since / 4.2);
            PixelCanvas bell = art.Fish.Hung(swing < -0.25 ? 1 : swing > 0.25 ? 3 : 2);
            Put(bell, null, 0, 0, BellX, BellY, ShelfFoot + 0.3, id: 80);
        }
        if (birger.Past("grandfather"))
        {
            PixelCanvas painting = art.Fish.Hung(0);
            Put(painting, null, painting.Width / 2, 0, PaintingX, PaintingY, ShelfFoot + 0.2, id: 81);
        }
    }
}
