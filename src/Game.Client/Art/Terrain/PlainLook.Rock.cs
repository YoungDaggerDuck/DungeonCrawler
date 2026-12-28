// The grounds that go with the rocks of the layers (decision 0180), each drawn in its own hand as the owner chose them on 28 December 2026: slate and deeprock (tools/mockups/shells.py: `slate`, `deep`), sandstone (stonefloors.py: `stone_plates`, "Sandstone is
// great!"), marble (marblecaves.py: `floor`, "Much much much better!"). The hub is PlainLook.cs, the other sheets are in PlainLook.Hands.cs.
//
// What he had said of floors before: a floor is one tone and no more than a step or two about it, drawn finely, with calm between; nothing tells where a tile ends; and of marble: no shading at all.

using Engine;

namespace Game.Art.Terrain;

public sealed partial class PlainLook
{
    static byte[] EachPixel(Func<int, int, byte> of)
    {
        var sheet = new byte[Across * Across];
        Parallel.For(0, Across, y =>
        {
            for (int x = 0; x < Across; x++) sheet[y * Across + x] = of(x, y);
        });
        return sheet;
    }

    // Leaves of slate, broad ones and in places finer ones too, all of them leaning a little.
    byte[] PaintLeaves()
    {
        PieceField broad = new(Woven, 101, 21, 0.82, 24, 9, 0, 27), fine = new(Woven, 105, 10.5, 0.82, 49, 17, 0, 55);
        return EachPixel((x, y) =>
        {
            double mx = x + 2.6 * Bit(x, y, 11, 111), my = y + 2.2 * Bit(x, y, 9, 112), t = Body;
            for (int k = 0; k < 2; k++)
            {
                double strong = k == 0 ? 1 : 0.55 * Smooth(0.56, 0.62, Field(x, y, 21, 106));
                if (strong <= 0) continue;
                Piece p = (k == 0 ? broad : fine).At(mx, my);
                bool over = p.Own > p.Next, up = 0.6 * p.DirX + p.DirY < -0.1;
                t += strong * 0.9 * (p.Own - 0.5);
                if (over && up && p.Edge < 1.0) t += 1.5 * strong;
                if (!over && up && p.Edge < 1.25) t -= 2.3 * strong;
                if (over && !up && p.Edge < 0.7) t -= 0.8 * strong;
            }
            return Tone(t);
        });
    }

    // Bands as in agate, close together here and gone there, over a broad bloom of light; and flecks of gold where the bands are.
    byte[] PaintAgate()
    {
        double High(int x, int y) => 5.4 * Field(x, y, 58, 50, 121) + 1.5 * Field(x, y, 21, 122) + 0.25 * Field(x, y, 8, 123);
        return EachPixel((x, y) =>
        {
            double there = Field(x, y, 34, 28, 124);
            if (there > 0.52 && Hash.Hash2(x, y, Salt + 151) > 0.9966) return Steps;
            if (there > 0.52 && Hash.Hash2(Wrap(x - 1, Across), y, Salt + 151) > 0.9966 && Hash.Hash2(x, y, Salt + 152) > 0.5) return Steps + 1;
            double high = High(x, y), q = high * 2.6, sx = (High(x + 1, y) - High(x - 1, y)) / 2, sy = (High(x, y + 1) - High(x, y - 1)) / 2, steep = Math.Sqrt(sx * sx + sy * sy) * 2.6 + 1e-4, w = 0.62 * steep;
            q -= Math.Floor(q);
            double band = q < 1.6 * w ? 1.3 : q > 0.24 && q < 0.24 + 1.4 * w ? 0.8 : q > 0.40 && q < 0.40 + 1.4 * w ? -1.0 : 0;
            return Tone(Body + 3.0 * (Field(x, y, 40, 31, 125) - 0.5) + band * Smooth(0.44, 0.58, there));
        });
    }

    // Plates large and small pressed together. Here and there feet have worn a joint away, whole, so that two plates have become one, and where several are gone there is a smooth place which is still plainly of them; in one plate of some, very faint, the
    // layers it is made of; and in a large one now and then a crack.
    byte[] PaintPlates(out Pieces pieces)
    {
        PieceField plates = PieceField.Upright(Woven, 301, 13.5, 0.80, 1.06, 0.45, (9.0, 15.0), (1.0, 6.5)), cracks = PieceField.Upright(Woven, 341, 15, 0.9);
        double Gone(double u, double v)
        {
            (double x, double y) = plates.Place(u, v);
            return Smooth(0.68, 0.78, Field(x, y, 33, 311));
        }
        int all = Across * Across;
        Pieces whole = new(new sbyte[all], new sbyte[all], new bool[all]) { NextX = new sbyte[all], NextY = new sbyte[all] };
        byte[] sheet = EachPixel((x, y) =>
        {
            int at = y * Across + x;
            Piece p = plates.At(x + 2.0 * Bit(x, y, 10, 307) + 0.8 * Bit(x, y, 4, 308), y + 2.0 * Bit(x, y, 10, 309) + 0.8 * Bit(x, y, 4, 310));
            double lit = -(0.6 * p.DirX + 0.8 * p.DirY), wear = Gone((p.MidX + p.NextX) / 2, (p.MidY + p.NextY) / 2) * Smooth(0.12, 0.3, p.Pair(2)), there = 1 - Gone(p.MidX, p.MidY);
            double joint = Math.Clamp(1.15 - wear - (wear > 0.02 && Field(x, y, 8, 313) > 0.56 ? 0.55 : 0), 0, 1);
            (double du, double dv) = plates.Place(p.U, p.V);
            (whole.MiddleX[at], whole.MiddleY[at], whole.In[at]) = ((sbyte)Math.Clamp(Math.Round(du), -127, 127), (sbyte)Math.Clamp(Math.Round(dv), -127, 127), true);
            if (p.Edge < 0.7 && joint < 0.5)
            {
                (double nu, double nv) = plates.Place(p.U - (p.NextX - p.MidX), p.V - (p.NextY - p.MidY));
                (whole.NextX![at], whole.NextY![at]) = ((sbyte)Math.Clamp(Math.Round(nu), -127, 127), (sbyte)Math.Clamp(Math.Round(nv), -127, 127));
            }
            double t = Body + 1.35 * (p.Own - 0.5) * (0.35 + 0.65 * there) + 0.35 * Bit(x, y, 46, 312);
            if (Piece.Number(p.Own, 5) < 0.16 && p.Edge > 2.2 && there > 0.5)
            {
                // Its layers: curves five pixels apart, a hundred and two down the sheet and forty-one across.
                double way = y * 102.0 / Across + x * 41.0 / Across + (22 * Field(x, y, 58, 325) + 6 * Field(x, y, 19, 326)) / 5, wave = Math.Sin(way * 2 * Math.PI);
                t += 0.5 * (wave > 0.66 ? 1 : wave < -0.72 ? -1 : 0);
            }
            if (p.Large > 11 && p.Edge > 1.5 && Field(x, y, 9, 341) > 0.44)
            {
                Piece c = cracks.At(x + 1.6 * Bit(x, y, 9, 345), y + 1.6 * Bit(x, y, 9, 347));
                if (c.Pair() < 0.13) t += c.Edge < 0.55 ? -1.15 : c.Edge < 1.5 && 0.6 * c.DirX + 0.8 * c.DirY < 0 ? 0.6 : 0;
            }
            if (p.Edge < 0.7) t -= 1.9 * joint;
            else
            {
                if (p.Edge < 1.7 && lit > 0.1) t += 1.35 * joint;
                if (p.Edge is >= 1.7 and < 2.7 && lit > 0.45) t += 0.45 * joint;
                if (p.Edge < 1.6 && lit < -0.35) t -= 0.65 * joint;
            }
            return Tone(t);
        });
        pieces = whole;
        return sheet;
    }

    // One flat stone; its veins, faint, plain and dark; a speck, by itself or two together, and a white one. The bits: the three veins, the speck, the white speck.
    byte[] PaintMarble()
    {
        byte[] veins = MarbleVeins.Draw(Woven, 401, fine: false);
        return EachPixel((x, y) =>
        {
            int vein = veins[y * Across + x];
            if (vein > 0) return (byte)(Steps + vein - 1);
            if (Hash.Hash2(x, y, Salt + 406) < 1 / 330.0) return Steps + 4;
            return Hash.Hash2(x, y, Salt + 405) < 1 / 230.0 || Hash.Hash2(Wrap(x - 1, Across), y, Salt + 405) < 1 / 520.0 ? (byte)(Steps + 3) : (byte)Body;
        });
    }
}
