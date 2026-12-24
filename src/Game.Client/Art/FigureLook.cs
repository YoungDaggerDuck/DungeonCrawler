// Who a figure is: the palette its parts are painted with (FigureArt.cs), and what is worn, which brings parts of its own (decision 0138).

using Engine.Graphics;
using Game.Content;

namespace Game.Art;

public sealed record FigureLook(string Name, Pal Palette)
{
    // The parts that what is worn brings, by facing (Facing's order), and its arm; nothing where nothing is worn there.
    internal FigurePart[]? Heads { get; private init; }
    internal FigurePart[]? Bodies { get; private init; }
    internal string[]? Arm { get; private init; }

    /// <summary>True under a broad brim: whoever holds something up holds it further off.</summary>
    internal bool Brimmed { get; private init; }

    /// <summary>The player with what they wear on their head, body and legs (Items.None for nothing). What has no picture of its own as worn is not seen.</summary>
    public static FigureLook Wearing(ushort head, ushort body, ushort legs)
    {
        WornHead? hat = head switch { Items.BlossomHat => WornDrawings.BlossomHat, Items.MossHood => WornDrawings.MossHood, Items.GlowcapCrown => WornDrawings.GlowcapCrown, _ => null };
        WornBody? robe = body switch { Items.BlossomRobe => WornDrawings.BlossomRobe, Items.MossTunic => WornDrawings.MossTunic, _ => null };
        WornLegs? shoes = legs switch { Items.BlossomSandals => WornDrawings.BlossomSandals, Items.MossLeggings => WornDrawings.MossLeggings, _ => null };
        if (hat == null && robe == null && shoes == null) return Player;
        Pal tones = Player.Palette.With([]);
        FigurePart[]? heads = null, bodies = null;
        const int across = FigureArt.LaidFeetX, down = FigureArt.LaidFeetY;
        if (hat != null)
        {
            string[] Its(string[] rows) => Moved(rows, 0x4E00);
            Take(hat.Tones, 0x4E00);
            heads = ByFacing(new(across + hat.X, down + hat.Y, Its(hat.Front)), new(across + hat.X, down + hat.Y, Its(hat.Side)), new(across + hat.X, down + hat.Y, Its(hat.Back)));
        }
        if (robe != null)
        {
            string[] Its(string[] rows) => Moved(rows, 0x5000);
            Take(robe.Tones, 0x5000);
            Take(robe.Sleeve, 0);
            bodies = ByFacing(new(across + robe.At[0].X, down + robe.At[0].Y, Its(robe.Front)), new(across + robe.At[1].X, down + robe.At[1].Y, Its(robe.Side)), new(across + robe.At[2].X, down + robe.At[2].Y, Its(robe.Back)));
        }
        if (shoes != null) Take(shoes.Tones, 0);
        return new FigureLook($"player {head} {body} {legs}", tones) { Heads = heads, Bodies = bodies, Arm = robe?.Arm, Brimmed = hat?.Front.Max(r => r.Length) > 14 };

        // A part keeps letters of its own: they are moved to signs no other part has.
        void Take(string of, int to)
        {
            foreach (string tone in of.Split(' ')) tones[(char)(to + tone[0])] = Rgba.Hex("#" + tone[1..]);
        }

        static string[] Moved(string[] rows, int to) => [.. rows.Select(r => string.Concat(r.Select(c => c == '.' ? c : (char)(to + c))))];

        static FigurePart[] ByFacing(FigurePart front, FigurePart side, FigurePart back)
        {
            var parts = new FigurePart[3];
            (parts[(int)Facing.Front], parts[(int)Facing.Side], parts[(int)Facing.Back]) = (front, side, back);
            return parts;
        }
    }

    /// <summary>
    /// The player: the explorer, the owner's choice of four (decision 0113; tools/mockups/look_player.py). A shock of chestnut
    /// hair with brass goggles pushed up in it, a red neckerchief, a cream shirt under a leather waistcoat, blue trousers.
    /// The cream and the blue stand off the cave's clay and the meadow's green alike, and the glass of the goggles shows which
    /// way they face.
    /// </summary>
    public static readonly FigureLook Player = new("player", new Pal
    {
        // Hair, from its shade to its light.
        { 'n', "#50251e" }, { 'N', "#874625" }, { 'M', "#c47a3a" },
        // The goggles: their brass, their glass, its glint. And the strap, which is the waistcoat's leather; a buckle.
        { 'h', "#c98a34" }, { 'g', "#1f6d78" }, { 'l', "#3fb4b8" }, { 'L', "#b4f2ea" },
        { 'b', Art.Palette.Leather[1] }, { 'B', "#8a4e30" }, { 'G', Art.Palette.Flame[4] },
        // Skin: lit, shaded, deep; the cheek; the eyes.
        { 's', "#f6c391" }, { 'S', "#d99468" }, { 'd', Art.Palette.Skin[1] }, { 'x', "#ef9a7c" }, { 'e', "#2e1a2c" },
        // Neckerchief.
        { 'o', "#8a2338" }, { 'y', "#cc3a42" }, { 'Y', "#f4705a" },
        // Shirt, from its shade to its light.
        { 'u', "#9a8c90" }, { 't', "#c4b3a2" }, { 'T', "#e6d9c2" }, { 'V', "#fbf3df" },
        // Trousers and boots.
        { 'q', "#1f2450" }, { 'p', "#2f3f7c" }, { 'P', "#4a62a8" },
        { 'j', "#38202a" }, { 'K', "#5a3230" }, { 'J', "#84503a" },
    });
}
