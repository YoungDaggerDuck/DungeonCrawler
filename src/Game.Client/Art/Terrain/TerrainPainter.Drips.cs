// Rock that dripping water has left: rimstone (decision 0190; DripLook.cs says what it is like). The walls' hub is TerrainPainter.Walls.cs, and how a carved front becomes a picture is in TerrainPainter.Carving.cs. The lab it was drawn in
// is tools/mockups/relief (kinds.c, `drips`).
//
// A front of it is things side by side, some twenty pixels each, told by their place along the world; each is a few drips, stubs or a fall of stone. Whatever stands out farthest at a place is what is seen there. Behind them all is the
// rock itself, in folds, in its own shade; along the brim is one lip that all of it hangs from.

using Engine;

namespace Game.Art.Terrain;

public static partial class TerrainPainter
{
    const byte ADrip = 0, AStub = 1, AFall = 2;

    // One of them: its middle and how broad it is to each side, how long, how much it bends, how far out it stands, a number of its own, and what it is.
    readonly record struct Drip(float X, float Half, float Long, float Bend, float Stands, int Id, byte Kind);

    // The most there are in one thing, and in all the things a tile's front can see.
    const int DripsInOne = 9, DripsNear = 45;

    static int DripsOf(DripLook d, int i, int row, in RockRun run, Span<Drip> into)
    {
        int line = row * 8 + 3, id = (int)(Hash.Bits(i, line, 3203) & 0x00FFFFFF) | 1, many = 0;
        float middle = (i + 0.5f + Of(i, line, 3201, -0.22f, 0.22f)) * d.Pitch, what = Of(i, line, 3202);
        (float west, float east) = (run.West, run.East);
        int Put(Span<Drip> to, int have, float x, float half, float length, byte kind, float stands, int k)
        {
            if (x <= west + 1 || x >= east - 1) return have;
            if (x - half < west) x = west + half * 0.85f;
            if (x + half > east) x = east - half * 0.85f;
            to[have] = new Drip(x, half, length, Of(id, k, 3204, -d.Bend, d.Bend), stands, id + k * 7919 & 0x00FFFFFF, kind);
            return have + 1;
        }
        const float high = FrontHigh;
        if (what < d.Falls)
        {
            float half = d.Fall * Of(id, 1, 3205, 0.78f, 1.15f);
            many = Put(into, many, middle, half, high, AFall, 4.2f, 1);
            if (Of(id, 2, 3205) < 0.6f) many = Put(into, many, middle + half + Of(id, 3, 3205, 2, 4), Of(id, 4, 3205, 1.3f, 2.2f), high * Of(id, 5, 3205, 0.24f, 0.46f), ADrip, 2.6f, 2);
            return many;
        }
        if (what < d.Falls + d.Opens)
        {
            for (int k = 0; k < 2; k++) many = Put(into, many, middle + Of(id, 10 + k, 3205, -8, 8), Of(id, 12 + k, 3205, 0.9f, 1.8f), high * Of(id, 14 + k, 3205, 0.20f, 0.48f), ADrip, 2.2f, k);
            return Put(into, many, middle + Of(id, 16, 3205, -5, 5), Of(id, 17, 3205, 2.8f, 4.6f), Of(id, 18, 3205, 3.6f, 6.4f), AStub, 5, 5);
        }
        // A great drip, small ones to either side of it in turn, and what grew up from the floor under it.
        float broad = Of(id, 1, 3206, d.Half), length = high * Of(id, 2, 3206, d.Long), side = Of(id, 4, 3206) < 0.5f ? -1 : 1;
        many = Put(into, many, middle, broad, length, ADrip, 4.4f, 1);
        int small = 1 + (int)(2.3f * Of(id, 3, 3206));
        for (int k = 0; k < small; k++, side = -side)
        {
            float half = Of(id, 24 + k, 3206, 1.2f, 2.5f) * (1 - 0.15f * k);
            many = Put(into, many, middle + side * (broad * 0.75f + Of(id, 20 + k, 3206, 1.2f, 3.0f) + 2.4f * (k / 2)), half, high * Of(id, 28 + k, 3206, 0.18f, 0.44f) + half, ADrip, 3.4f - 0.3f * k, 6 + k);
        }
        float up = Math.Min(high - length - 1.5f, broad * Of(id, 5, 3206, 1.1f, 1.9f));
        if (up > 2.2f) many = Put(into, many, middle + Of(id, 6, 3206, -1.4f, 1.4f), broad * Of(id, 7, 3206, 0.75f, 1.05f) + 1, up, AStub, 6, 12);
        if (Of(id, 8, 3206) < 0.55f) many = Put(into, many, middle - side * (broad + Of(id, 9, 3206, 1.5f, 4.5f)), Of(id, 10, 3206, 2.0f, 3.4f), Of(id, 11, 3206, 3.0f, 5.6f), AStub, 5.4f, 13);
        return many;
    }

    // All that can be seen between two places along a row, those that stand out farthest first.
    static int DripsAlong(DripLook d, int row, in RockRun run, float from, float to, Span<Drip> into)
    {
        int many = 0;
        for (int i = (int)MathF.Floor(from / d.Pitch) - 1; i <= (int)MathF.Floor(to / d.Pitch) + 1 && many + DripsInOne <= into.Length; i++)
        {
            int had = many;
            many += DripsOf(d, i, row, run, into[many..]);
            for (int k = had; k < many; k++)
                if (into[k].X + 1.8f * into[k].Half + 3 < from || into[k].X - 1.8f * into[k].Half - 3 > to) into[k--] = into[--many];
        }
        // (Few, and nearly in order: each is put before those that stand out less.)
        for (int k = 1; k < many; k++)
        {
            Drip own = into[k];
            int at = k;
            for (; at > 0 && into[at - 1].Stands < own.Stands; at--) into[at] = into[at - 1];
            into[at] = own;
        }
        return many;
    }

    // How far a side of something round is turned, in three flat sides.
    static float SideOf(float u, int id)
    {
        float off = Of(id, 1, 3184, -0.10f, 0.10f);
        return u < -0.34f + off ? -0.95f : u < 0.30f + off ? 0.02f : 1.05f;
    }

    // Where the rock behind ends over the floor at a place along it, in pixels down from the front's top line.
    static float DripFoot(DripLook d, int row, float px) => FrontHigh - 0.8f - d.Foot * Value(px / 5.0f, row * 1.9f, 3162);

    static void CarveDrips(in Around a, int tx, int ty, DripLook d, in Carving c)
    {
        RockRun run = RunOf(a, tx, ty, d);
        int first = tx * TS - CarveSide;
        Span<Drip> space = stackalloc Drip[DripsNear];
        ReadOnlySpan<Drip> drips = space[..DripsAlong(d, ty, run, first, first + CarveWide, space)];
        for (int u = 0; u < CarveWide; u++)
        {
            float px = first + u + 0.5f;
            if (px < run.West || px >= run.East) continue;
            float end = Math.Min(run.FreeWest ? px - run.West : 99, run.FreeEast ? run.East - px : 99), top = Math.Min(0, 0.9f - d.Tall * Value(px / 6.0f, ty * 4.3f, 3160)) + (end < 2.5f ? (2.5f - end) * 0.9f : 0);
            if (c.Thin) top = Math.Max(top, 0);
            float lip = d.Lip * (0.35f + 1.3f * Value(px / 5.0f, ty * 3.3f, 3213)), foot = DripFoot(d, ty, px), low = FrontHigh * 0.52f + 4.5f * Waver(px / 5.0f, ty * 1.3f, 3164);
            for (int v = (int)MathF.Ceiling(top - 0.5f); v < CarveHigh - CarveOver; v++)
            {
                if (v < -CarveOver) continue;
                float pv = v + 0.5f;
                int at = (v + CarveOver) * CarveWide + u;
                bool seen = false;
                foreach (ref readonly Drip drip in drips)
                {
                    if (MathF.Abs(px - drip.X) > drip.Half * 1.7f + 3 || !OfDrip(d, drip, px, pv, top, out float east, out float south, out float tone, out bool pale)) continue;
                    c.Set(at, BlockPart, drip.Stands, east, south, tone);
                    if (pale) c.Mark[at] = Pale;
                    seen = true;
                    break;
                }
                if (seen) continue;
                bool brim = pv - top < 1.1f;
                if (pv < lip)
                {
                    c.Set(at, BlockPart, 2.4f, 0.5f * Waver(px / 3.0f, ty * 1.1f, 3214), brim ? -1.05f : lip - pv < 1.1f ? 0.75f : 0.1f, 0.4f);
                    continue;
                }
                if (pv > foot) continue;
                float fold = px / 7.5f + 1.1f * Value(px / 11.0f, ty * 2.3f, 3163) + 0.25f * Value(pv / 5.0f, px / 16.0f, 3165);
                fold -= MathF.Floor(fold);
                c.Set(at, BlockPart, 0.8f, fold < 0.30f ? -0.45f : fold < 0.66f ? 0 : 0.55f, 0.08f, pv > low ? 0.4f : 0.05f);
                c.Mark[at] = Shady;
            }
        }
    }

    // Whether a drip, a stub or a fall is at a place, and what of it.
    static bool OfDrip(DripLook d, in Drip o, float px, float pv, float top, out float east, out float south, out float tone, out bool pale)
    {
        (east, south, tone, pale) = (0, 0, 0.5f, false);
        if (o.Kind == ADrip)
        {
            float t = pv / o.Long, left = o.Long - pv, tip = o.Half * (o.Half > 2.6f ? 0.72f : 0.8f);
            if (t >= 1) return false;
            float half = o.Half * (0.98f - 0.42f * t) + (o.Half > 1.8f ? 0.35f * Waver(pv / 2.4f + (o.Id & 63), 3.3f, 3185) : 0) + (pv < 4 ? (4 - pv) * (4 - pv) * 0.10f : 0);
            if (left < tip) half *= MathF.Sqrt(Math.Max(0, 1 - (1 - left / tip) * (1 - left / tip)));
            float u = (px - o.X - o.Bend * t * t * 1.5f) / half;
            if (half < 0.35f || MathF.Abs(u) >= 1) return false;
            float youth = t + 0.10f * (Of(o.Id, (int)MathF.Floor(px), 3188) - 0.5f);
            (east, south, tone) = (SideOf(u, o.Id), pv - top < 1.1f ? -1.05f : left < 1 ? 0.6f : 0, youth < 0.34f ? 0.4f : youth < 0.62f ? 0.6f : 0.9f);
            pale = o.Half > 1.7f && Of(o.Id, 4, 3189) < d.Wet && MathF.Abs(left - tip * 1.25f) < (o.Half > 3 ? 1.3f : 0.6f) && u > -0.74f && u < -0.74f + 1.1f / half;
            return true;
        }
        if (o.Kind == AStub)
        {
            float up = FrontHigh + Of(o.Id, 5, 3190, -0.8f, 1.0f) - pv, t = 1 - up / o.Long, half = o.Half * (0.46f * t * t + 0.64f * MathF.Sqrt(Math.Max(0, t))) + 0.1f, u = (px - o.X) / half, under = o.Long - up;
            if (up < 0 || t <= 0 || MathF.Abs(u) >= 1 || up < 1 && MathF.Abs(u) > 0.8f) return false;
            (east, south) = (SideOf(u, o.Id) * (under < 1.6f ? 0.5f : 1), under < 1.5f ? -1.2f : under < 2.6f ? -0.5f : up < 1.3f ? 0.35f : 0);
            tone = under < 2.6f ? 0.9f : t < 0.6f ? 0.6f : 0.4f;
            pale = o.Half > 2.4f && Of(o.Id, 6, 3191) < d.Wet && under >= 0.9f && under < 2 && u > -0.62f && u < 0.05f;
            return true;
        }
        // A fall of stone: folds side by side, in two tiers and what is under them, each tier ending in lobes over the next.
        {
            float y = pv / FrontHigh, waist = MathF.Abs(y - 0.42f) * 2, half = o.Half * (0.80f + 0.26f * waist * waist) + 0.6f * Waver(pv / 3.4f + (o.Id & 63), 5.1f, 3207), u = (px - o.X) / half;
            if (MathF.Abs(u) >= 1 || pv > FrontHigh + Of(o.Id, 5, 3190, -0.6f, 0.8f) - (MathF.Abs(u) > 0.86f ? 1.6f : 0)) return false;
            int folds = 3 + (int)(1.9f * Of(o.Id, 7, 3208));
            float along = (u + 1) * 0.5f * folds + 0.35f * Waver(pv / 6.0f, (o.Id & 31) + u, 3209);
            int k = (int)MathF.Floor(along), fold = o.Id + k * 131 & 0x00FFFFFF;
            float g = (along - k) * 2 - 1;
            (east, south, tone) = (0.62f * SideOf(g, fold) + (u < -0.62f ? -0.45f : u > 0.62f ? 0.55f : 0), pv - top < 1.1f ? -1.05f : 0, 0.6f);
            for (int tier = 0; tier < 2; tier++)
            {
                float edge = FrontHigh * (tier == 0 ? Of(o.Id, 8, 3210, 0.30f, 0.42f) : Of(o.Id, 9, 3210, 0.64f, 0.76f)) + Of(fold, 10 + tier, 3211, -1.6f, 1.8f) + 1.8f * (1 - g * g), under = pv - edge;
                if (under is < 0 and > -1.1f) (pale, tone) = (pale || Of(fold, 12 + tier, 3212) < 0.55f && g > -0.6f && g < 0, 0.9f);
                else if (under is < 0 and > -3.4f) tone = 0.9f;
                else if (under is >= 0 and < 1.2f) (south, tone) = (0.8f, 0.05f);
                else if (under is >= 1.4f and < 3) (south, tone) = (0.15f, 0.4f);
            }
            if (FrontHigh - pv < 1.4f) south = 0.35f;
            return true;
        }
    }
}
