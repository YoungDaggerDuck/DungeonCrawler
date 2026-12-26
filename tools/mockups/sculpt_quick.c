// The same as sculpt.c, for a figure of very many rounds (raven_king.py): along the looks of one small square of the picture only those rounds are asked that can lie there. What is met is the same.
//
// Looks at somebody sculpted from rounds (sculpt.py) as the game does, from high up, and says for every look what it met: which round, where, how the skin lies there, how open it is to the sky, and whether the sun reaches it.
// A round is one of: a limb between two places, an egg, a bent limb (a curve through three places), a disc, a ring, a box, a turned profile. Rounds of one group flow into each other by the amount each says; groups only meet.
//
//   cc -O3 -march=native -ffast-math -shared -fPIC -o libquick.so sculpt_quick.c -lm

#include <math.h>

enum { LIMB, EGG, BENT, DISC, RING, BOX, TURNED };
typedef struct { float type, group, op, k, a[36]; } Round;                        // op: 0 joins, 1 is cut out, 2 keeps only what is within
typedef struct { float x, y, z; } V;

static inline V sub(V a, V b) { return (V){a.x - b.x, a.y - b.y, a.z - b.z}; }
static inline float dot(V a, V b) { return a.x * b.x + a.y * b.y + a.z * b.z; }
static inline float len(V a) { return sqrtf(dot(a, a)); }
static inline float clampf(float x, float a, float b) { return x < a ? a : x > b ? b : x; }
static inline V in(const float *m, V p) { V q = {p.x - m[0], p.y - m[1], p.z - m[2]}; return (V){m[3] * q.x + m[4] * q.y + m[5] * q.z, m[6] * q.x + m[7] * q.y + m[8] * q.z, m[9] * q.x + m[10] * q.y + m[11] * q.z}; }  // a place told from a round's own middle and axes

static float limb(V p, V a, V b, float r1, float r2, float *t)
{
    V ba = sub(b, a), pa = sub(p, a); float l = dot(ba, ba), h = l > 1e-6f ? clampf(dot(pa, ba) / l, 0, 1) : 0; *t = h;
    return len((V){pa.x - ba.x * h, pa.y - ba.y * h, pa.z - ba.z * h}) - (r1 + (r2 - r1) * h);
}

static float far_(const Round *o, V p, float *t)
{
    const float *a = o->a; *t = 0;
    switch ((int)o->type)
    {
        case LIMB: return limb(p, (V){a[0], a[1], a[2]}, (V){a[4], a[5], a[6]}, a[3], a[7], t);
        case BENT:
        {
            float best = 1e9f, at = 0; V q0 = {a[0], a[1], a[2]}; float r0 = a[3]; const int n = 7;
            for (int i = 1; i <= n; i++)
            {
                float u = (float)i / n, w0 = (1 - u) * (1 - u), w1 = 2 * u * (1 - u), w2 = u * u, s; V q1 = {a[0] * w0 + a[4] * w1 + a[8] * w2, a[1] * w0 + a[5] * w1 + a[9] * w2, a[2] * w0 + a[6] * w1 + a[10] * w2}; float r1 = a[3] * w0 + a[7] * w1 + a[11] * w2;
                float d = limb(p, q0, q1, r0, r1, &s); if (d < best) { best = d; at = (i - 1 + s) / n; } q0 = q1; r0 = r1;
            }
            *t = at; return best;
        }
        case EGG: { V q = in(a, p); float k0 = sqrtf(q.x * q.x / (a[12] * a[12]) + q.y * q.y / (a[13] * a[13]) + q.z * q.z / (a[14] * a[14])), x = q.x / (a[12] * a[12]), y = q.y / (a[13] * a[13]), z = q.z / (a[14] * a[14]), k1 = sqrtf(x * x + y * y + z * z); return k1 < 1e-5f ? -fminf(a[12], fminf(a[13], a[14])) : k0 * (k0 - 1) / k1; }
        case DISC: { V q = in(a, p); float r = sqrtf(q.x * q.x + q.y * q.y * a[15]), z = q.z + a[14] * (r / a[12]) * (r / a[12]); float dx = r - a[12] + a[13], dz = fabsf(z); return (sqrtf(fmaxf(dx, 0) * fmaxf(dx, 0) + dz * dz) - a[13]) * 0.8f; }  // broad, thick, how far its rim hangs
        case RING: { V q = in(a, p); float r = sqrtf(q.x * q.x + q.y * q.y * a[14]) - a[12]; return (sqrtf(r * r + q.z * q.z) - a[13]) * 0.92f; }
        case BOX: { V q = in(a, p); float x = fabsf(q.x) - a[12] + a[15], y = fabsf(q.y) - a[13] + a[15], z = fabsf(q.z) - a[14] + a[15]; float ox = fmaxf(x, 0), oy = fmaxf(y, 0), oz = fmaxf(z, 0); return sqrtf(ox * ox + oy * oy + oz * oz) + fminf(fmaxf(x, fmaxf(y, z)), 0) - a[15]; }
        case TURNED:                                                                // about an upright line: a[12] how deep to its breadth, a[13] how many, then height and breadth, from the foot up
        {
            V q = in(a, p); int n = (int)a[13]; const float *w = a + 14; float r = sqrtf(q.x * q.x + q.y * q.y / (a[12] * a[12])), z = q.z, R = w[1];
            if (z <= w[0]) R = w[1]; else if (z >= w[2 * n - 2]) R = w[2 * n - 1]; else for (int i = 1; i < n; i++) if (z < w[2 * i]) { float u = (z - w[2 * i - 2]) / (w[2 * i] - w[2 * i - 2]); u = u * u * (3 - 2 * u) * 0.5f + u * 0.5f; R = w[2 * i - 1] + (w[2 * i + 1] - w[2 * i - 1]) * u; break; }
            float side = (r - R) * 0.80f, end = fmaxf(z - w[2 * n - 2], w[0] - z); return side > 0 && end > 0 ? sqrtf(side * side + end * end) : fmaxf(side, end);
        }
    }
    return 1e9f;
}

#define MOST 400
static struct { float x, y, z, r; } ball[MOST], round_[MOST]; static int first[MOST + 1], groups, unseen[MOST], hides, looking;                   // the ball each group and each round lies within: what is further off than something already met need not be asked

static void bounds(const Round *R, int n)
{
    groups = 0;
    for (int i = 0; i < n; i++)
    {
        const float *a = R[i].a; float x = a[0], y = a[1], z = a[2], r = 0;
        switch ((int)R[i].type)
        {
            case LIMB: x = (a[0] + a[4]) / 2; y = (a[1] + a[5]) / 2; z = (a[2] + a[6]) / 2; r = len((V){a[0] - x, a[1] - y, a[2] - z}) + fmaxf(a[3], a[7]); break;
            case BENT: x = (a[0] + a[4] + a[8]) / 3; y = (a[1] + a[5] + a[9]) / 3; z = (a[2] + a[6] + a[10]) / 3; for (int q = 0; q < 12; q += 4) r = fmaxf(r, len((V){a[q] - x, a[q + 1] - y, a[q + 2] - z})); r += fmaxf(a[3], fmaxf(a[7], a[11])); break;
            case EGG: r = fmaxf(a[12], fmaxf(a[13], a[14])); break;
            case DISC: r = a[12] + a[13] + fabsf(a[14]); break;
            case RING: r = a[12] + a[13]; break;
            case BOX: r = sqrtf(a[12] * a[12] + a[13] * a[13] + a[14] * a[14]); break;
            case TURNED: { int m = (int)a[13]; float lo = a[14], hi = a[14 + 2 * m - 2], w = 0, c = (lo + hi) / 2; for (int q = 0; q < m; q++) w = fmaxf(w, a[15 + 2 * q]); x += a[9] * c; y += a[10] * c; z += a[11] * c; r = sqrtf(w * w + (hi - lo) * (hi - lo) / 4); break; }
        }
        round_[i].x = x; round_[i].y = y; round_[i].z = z; round_[i].r = r;
    }
    for (int i = 0; i < n;)
    {
        int b = i; float x = 0, y = 0, z = 0, r = 0, soft = 0; int m = 0; for (; i < n && R[i].group == R[b].group; i++) if (R[i].op == 0) { x += round_[i].x; y += round_[i].y; z += round_[i].z; m++; soft = fmaxf(soft, R[i].k); }
        if (m) { x /= m; y /= m; z /= m; } for (int q = b; q < i; q++) if (R[q].op == 0) r = fmaxf(r, len((V){round_[q].x - x, round_[q].y - y, round_[q].z - z}) + round_[q].r);
        ball[groups].x = x; ball[groups].y = y; ball[groups].z = z; ball[groups].r = r + soft * 0.8f + 0.2f; first[groups++] = b;
    }
    first[groups] = n;
}

static inline float off(V p, float x, float y, float z, float r) { return len((V){p.x - x, p.y - y, p.z - z}) - r; }

static float all_(const Round *R, int n, V p, int *who, float *along)
{
    float best = 1e9f; int bw = -1; float ba = 0;
    for (int g = 0; g < groups; g++)
    {
        if ((looking && unseen[(int)R[first[g]].group]) || 0.8f * off(p, ball[g].x, ball[g].y, ball[g].z, ball[g].r) > best) continue;
        float d = 1e9f, near = 1e9f; int w = first[g]; float at = 0;
        for (int i = first[g]; i < first[g + 1]; i++)
        {
            int op = (int)R[i].op; float k = R[i].k; if (op == 0 && d < 9e8f && 0.8f * off(p, round_[i].x, round_[i].y, round_[i].z, round_[i].r) > d + k) continue;
            float t, e = far_(&R[i], p, &t);
            if (op == 0) { if (e < near) { near = e; w = i; at = t; } if (d > 9e8f) d = e; else if (k > 0) { float h = fmaxf(k - fabsf(d - e), 0) / k; d = fminf(d, e) - h * h * k * 0.25f; } else d = fminf(d, e); }
            else { float c = op == 1 ? -e : e; if (k > 0) { float h = fmaxf(k - fabsf(d - c), 0) / k; d = fmaxf(d, c) + h * h * k * 0.25f; } else d = fmaxf(d, c); }
        }
        if (d < best) { best = d; bw = w; ba = at; }
    }
    if (who) { *who = bw; *along = ba; }
    return best;
}

// The rounds that can lie along one square of looks, group by group.
static int here[MOST], hereFirst[MOST + 1], hereGroup[MOST], heres;

static float some(const Round *R, V p, int *who, float *along)
{
    float best = 1e9f; int bw = -1; float ba = 0;
    for (int h_ = 0; h_ < heres; h_++)
    {
        int g = hereGroup[h_]; if (0.8f * off(p, ball[g].x, ball[g].y, ball[g].z, ball[g].r) > best) continue;
        float d = 1e9f, near = 1e9f; int w = first[g]; float at = 0;
        for (int q = hereFirst[h_]; q < hereFirst[h_ + 1]; q++)
        {
            int i = here[q], op = (int)R[i].op; float k = R[i].k; if (op == 0 && d < 9e8f && 0.8f * off(p, round_[i].x, round_[i].y, round_[i].z, round_[i].r) > d + k) continue;
            float t, e = far_(&R[i], p, &t);
            if (op == 0) { if (e < near) { near = e; w = i; at = t; } if (d > 9e8f) d = e; else if (k > 0) { float h = fmaxf(k - fabsf(d - e), 0) / k; d = fminf(d, e) - h * h * k * 0.25f; } else d = fminf(d, e); }
            else if (d < 9e8f) { float c = op == 1 ? -e : e; if (k > 0) { float h = fmaxf(k - fabsf(d - c), 0) / k; d = fmaxf(d, c) + h * h * k * 0.25f; } else d = fmaxf(d, c); }
        }
        if (d < best) { best = d; bw = w; ba = at; }
    }
    if (who) { *who = bw; *along = ba; }
    return best;
}

// Groups that are not seen, though the light still finds them: what a part of somebody looks like with the rest of them there, but not in the way.
void hide(const int *g, int n) { for (int i = 0; i < MOST; i++) unseen[i] = 0; for (int i = 0; i < n; i++) unseen[g[i]] = 1; hides = n > 0; }

// w by h pixels, s by s looks to each; the foot of the figure at column ox (its middle) and row oy. out: hit, round, x, y, z, nx, ny, nz, open, sun, along.
void look(const Round *R, int n, int w, int h, int s, float ox, float oy, float deep, const float *sun, float *out)
{
    float nrm = 1.0f / sqrtf(1 + deep * deep); V d = {0, -nrm, -deep * nrm}, L = {sun[0], sun[1], sun[2]}; bounds(R, n); float x0 = 1e9f, x1 = -1e9f, y0 = 1e9f, y1 = -1e9f, top = 58; for (int g = 0; g < groups; g++) { float r = ball[g].r * 1.1f + 0.5f, m = deep * ball[g].y - ball[g].z, e = r * sqrtf(1 + deep * deep); x0 = fminf(x0, ball[g].x - r); x1 = fmaxf(x1, ball[g].x + r); y0 = fminf(y0, m - e); y1 = fmaxf(y1, m + e); top = fmaxf(top, ball[g].z + ball[g].r + 1); }
    const int T = 6; float slope = sqrtf(1 + deep * deep);
    for (int tj = 0; tj < h; tj += T) for (int ti = 0; ti < w; ti += T)
    {
        heres = 0; int m_ = 0; float X0 = ti - ox, X1 = ti + T - ox, S0 = tj - oy, S1 = tj + T - oy;
        for (int g = 0; g < groups; g++)
        {
            if (hides && unseen[(int)R[first[g]].group]) continue;
            int any = 0, from = m_;
            for (int q = first[g]; q < first[g + 1]; q++)
            {
                if ((int)R[q].op != 0) { here[m_++] = q; continue; }
                float r = round_[q].r * 1.05f + R[q].k + 0.6f, m = deep * round_[q].y - round_[q].z, e = r * slope;
                if (round_[q].x + r > X0 && round_[q].x - r < X1 && m + e > S0 && m - e < S1) { here[m_++] = q; any = 1; }
            }
            if (!any) { m_ = from; continue; }
            hereGroup[heres] = g; hereFirst[heres++] = from; hereFirst[heres] = m_;
        }
        if (!heres) { for (int j = tj * s; j < (tj + T) * s && j < h * s; j++) for (int i = ti * s; i < (ti + T) * s && i < w * s; i++) out[11 * (j * w * s + i)] = 0; continue; }
    for (int j = tj * s; j < (tj + T) * s && j < h * s; j++) for (int i = ti * s; i < (ti + T) * s && i < w * s; i++)
    {
        float *o = out + 11 * (j * w * s + i), X = (i + 0.5f) / s - ox, S = (j + 0.5f) / s - oy, z0 = top; looking = hides; V p = {X, (S + z0) / deep, z0}; o[0] = 0; if (X < x0 || X > x1 || S < y0 || S > y1) continue; float t = 0; int hit = 0;
        for (int m = 0; m < 160; m++)
        {
            V q = {p.x, p.y + d.y * t, p.z + d.z * t}; if (q.z < -0.6f) break;
            float e = some(R, q, 0, 0); if (e < 0.02f) { hit = 1; p = q; break; } t += fmaxf(e * 0.85f, 0.02f);
        }
        if (!hit || p.z < -0.3f) continue;
        int who; float along; some(R, p, &who, &along); const float e = 0.12f; V N = {some(R, (V){p.x + e, p.y, p.z}, 0, 0) - some(R, (V){p.x - e, p.y, p.z}, 0, 0), some(R, (V){p.x, p.y + e, p.z}, 0, 0) - some(R, (V){p.x, p.y - e, p.z}, 0, 0), some(R, (V){p.x, p.y, p.z + e}, 0, 0) - some(R, (V){p.x, p.y, p.z - e}, 0, 0)}; float l = len(N) + 1e-9f; N.x /= l; N.y /= l; N.z /= l;
        looking = 0; float open = 0, wgt = 0; for (int q = 1; q <= 5; q++) { float r = 0.7f * q, k = 1.0f / q; float e2 = all_(R, n, (V){p.x + N.x * r, p.y + N.y * r, p.z + N.z * r}, 0, 0); open += k * clampf(e2 / r, 0, 1); wgt += k; }
        float lit = 1; for (float q = 0.6f; q < 22;) { float e2 = all_(R, n, (V){p.x + N.x * 0.25f + L.x * q, p.y + N.y * 0.25f + L.y * q, p.z + N.z * 0.25f + L.z * q}, 0, 0); if (e2 < 0.02f) { lit = 0; break; } lit = fminf(lit, 5.0f * e2 / q); q += fmaxf(e2, 0.25f); }
        o[0] = 1; o[1] = who; o[2] = p.x; o[3] = p.y; o[4] = p.z; o[5] = N.x; o[6] = N.y; o[7] = N.z; o[8] = open / wgt; o[9] = clampf(lit, 0, 1); o[10] = along;
    }
    }
}
