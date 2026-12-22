// The three stones that bind the waking stone (decision 0122), shown in the corner while it is awake in place of a bar of health, since it is freed and never hurt: a cuff, the mask, a cuff, each whole, cracked or an empty place where
// it was. A cuff bears the sign of its hand. Layout.Hud.cs says where; the pictures are TempleDrawings'.

using Engine;
using Engine.Graphics;
using Game.Art;
using Game.Sim;

namespace Game.Ui;

public static class BindingsView
{
    public static void Draw(IPainter painter, ArtLibrary art, Layout layout, WakingState st)
    {
        int s = layout.Scale;
        Rect at = layout.Bindings;
        const int down = (Layout.MaskHigh - Layout.CuffSide) / 2;
        One(0, Cuff(st.Hands[0]), 0, down);
        One(2, st.Broken, Layout.CuffSide + 4, 0);
        One(1, Cuff(st.Hands[1]), Layout.CuffSide + 4 + Layout.MaskWide + 4, down);

        void One(int which, int broken, int x, int y)
        {
            PixelCanvas picture = art.Binding(which, broken).Colour;
            painter.DrawImage(picture, at.X + x * s, at.Y + y * s, picture.Width * s, picture.Height * s);
        }
    }

    static int Cuff(StoneHand hand) => hand.Cuff <= 0 ? 2 : hand.Cuff < Waking.CuffHolds ? 1 : 0;
}
