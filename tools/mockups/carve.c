// Looks at a thing carved from rounds (carve.py) as the game sees things (docs/art/view.md): what lies on the ground is true to the ground, a height goes straight up the screen. It says for every look what it met: which round, where, how
// the skin lies there, how open the place is, whether the sun reaches it, and how much of a fire's light does. sculpt.c does the like for the little folk; this has what things need beside: cloth that hangs, stones by the hundred, walls
// higher than anybody, a fire in the middle of it, and the shadow it throws on the ground.
//
//   cc -O3 -march=native -ffast-math -shared -fPIC -o libcarve.so carve.c -lm

#include <math.h>
#include <stdlib.h>
#include <string.h>

enum { LIMB, EGG, BENT, DISC, RING, BOX, TURNED, CLOTH, DRAPE };
typedef struct { float type, group, op, k, a[36]; } Round;                        // op: 0 joins, 1 is cut out, 2 keeps only what is within
typedef struct { float x, y, z; } V;

static inline V sub(V a, V b) { return (V){a.x - b.x, a.y - b.y, a.z - b.z}; }
static inline float dot(V a, V b) { return a.x * b.x + a.y * b.y + a.z * b.z; }
static inline float len(V a) { return sqrtf(dot(a, a)); }
static inline float clampf(float x, float a, float b) { return x < a ? a : x > b ? b : x; }
static inline V in(const float *m, V p) { V q = {p.x - m[0], p.y - m[1], p.z - m[2]}; return (V){m[3] * q.x + m[4] * q.y + m[5] * q.z, m[6] * q.x + m[7] * q.y + m[8] * q.z, m[9] * q.x + m[10] * q.y + m[11] * q.z}; }  // a place told from a round's own middle and axes

static const float *sheets; static int sheetW, sheetH;                            // the lie of every cloth, one after the other: how high (CLOTH) or how far forward (DRAPE) it is over a grid

static float lie(int k, float u, float v)
{
    u = clampf(u, 0, 1) * (sheetW - 1); v = clampf(v, 0, 1) * (sheetH - 1); int i = (int)u, j = (int)v; if (i > sheetW - 2) i = sheetW - 2; if (j > sheetH - 2) j = sheetH - 2; float a = u - i, b = v - j; const float *s = sheets + (long)k * sheetW * sheetH + (long)j * sheetW + i;
    return (s[0] * (1 - a) + s[1] * a) * (1 - b) + (s[sheetW] * (1 - a) + s[sheetW + 1] * a) * b;
}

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
            float best = 1e9f, at = 0; V q0 = {a[0], a[1], a[2]}; float r0 = a[3]; const int n = 8;
            for (int i = 1; i <= n; i++)
            {
                float u = (float)i / n, w0 = (1 - u) * (1 - u), w1 = 2 * u * (1 - u), w2 = u * u, s; V q1 = {a[0] * w0 + a[4] * w1 + a[8] * w2, a[1] * w0 + a[5] * w1 + a[9] * w2, a[2] * w0 + a[6] * w1 + a[10] * w2}; float r1 = a[3] * w0 + a[7] * w1 + a[11] * w2;
                float d = limb(p, q0, q1, r0, r1, &s); if (d < best) { best = d; at = (i - 1 + s) / n; } q0 = q1; r0 = r1;
            }
            *t = at; return best;
        }
        case EGG: { V q = in(a, p); float k0 = sqrtf(q.x * q.x / (a[12] * a[12]) + q.y * q.y / (a[13] * a[13]) + q.z * q.z / (a[14] * a[14])), x = q.x / (a[12] * a[12]), y = q.y / (a[13] * a[13]), z = q.z / (a[14] * a[14]), k1 = sqrtf(x * x + y * y + z * z); return k1 < 1e-5f ? -fminf(a[12], fminf(a[13], a[14])) : k0 * (k0 - 1) / k1; }
        case DISC: { V q = in(a, p); float r = sqrtf(q.x * q.x + q.y * q.y * a[15]), z = q.z + a[14] * (r / a[12]) * (r / a[12]); float dx = r - a[12] + a[13], dz = fabsf(z); return (sqrtf(fmaxf(dx, 0) * fmaxf(dx, 0) + dz * dz) - a[13]) * 0.8f; }
        case RING: { V q = in(a, p); float r = sqrtf(q.x * q.x + q.y * q.y * a[14]) - a[12]; *t = atan2f(q.y, q.x); return (sqrtf(r * r + q.z * q.z) - a[13]) * 0.85f; }
        case BOX: { V q = in(a, p); float x = fabsf(q.x) - a[12] + a[15], y = fabsf(q.y) - a[13] + a[15], z = fabsf(q.z) - a[14] + a[15]; float ox = fmaxf(x, 0), oy = fmaxf(y, 0), oz = fmaxf(z, 0); return sqrtf(ox * ox + oy * oy + oz * oz) + fminf(fmaxf(x, fmaxf(y, z)), 0) - a[15]; }
        case TURNED:
        {
            V q = in(a, p); int n = (int)a[13]; const float *w = a + 14; float r = sqrtf(q.x * q.x + q.y * q.y / (a[12] * a[12])), z = q.z, R = w[1];
            if (z <= w[0]) R = w[1]; else if (z >= w[2 * n - 2]) R = w[2 * n - 1]; else for (int i = 1; i < n; i++) if (z < w[2 * i]) { float u = (z - w[2 * i - 2]) / (w[2 * i] - w[2 * i - 2]); u = u * u * (3 - 2 * u) * 0.5f + u * 0.5f; R = w[2 * i - 1] + (w[2 * i + 1] - w[2 * i - 1]) * u; break; }
            float side = (r - R) * 0.72f, end = fmaxf(z - w[2 * n - 2], w[0] - z); return side > 0 && end > 0 ? sqrtf(side * side + end * end) : fmaxf(side, end);
        }
        case CLOTH:                                                               // lies over x0..x1, y0..y1 as high as its sheet says, so thick
        {
            float dx = fmaxf(a[0] - p.x, p.x - a[1]), dy = fmaxf(a[2] - p.y, p.y - a[3]), h = lie((int)a[4], (p.x - a[0]) / (a[1] - a[0]), (p.y - a[2]) / (a[3] - a[2])); float d = (fabsf(p.z - h) - a[5]) * 0.6f, e = fmaxf(dx, dy);
            return e > 0 && d > 0 ? sqrtf(e * e + d * d) : fmaxf(e, d);
        }
        case DRAPE:                                                               // hangs over x0..x1, z0..z1 as far forward as its sheet says; its lower edge goes up by scallops
        {
            float u = (p.x - a[0]) / (a[1] - a[0]), foot = a[2] + (a[6] > 0 ? a[7] * fabsf(sinf(3.14159265f * u * a[6])) * -1.0f + a[7] : 0); float dx = fmaxf(a[0] - p.x, p.x - a[1]), dz = fmaxf(foot - p.z, p.z - a[3]), f = lie((int)a[4], u, (p.z - a[2]) / (a[3] - a[2])); float d = (fabsf(p.y - f) - a[5]) * 0.6f, e = fmaxf(dx, dz * 0.7f);
            return e > 0 && d > 0 ? sqrtf(e * e + d * d) : fmaxf(e, d);
        }
    }
    return 1e9f;
}

#define MOST 1600
static struct { float x, y, z, r; } ball[MOST], round_[MOST]; static int first[MOST + 1], groups;       // the ball each group and each round lies within: what is further off than something already met need not be asked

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
            case DISC: r = (a[12] + a[13] + fabsf(a[14])) * fmaxf(1, 1 / sqrtf(a[15])); break;
            case RING: r = (a[12] + a[13]) * fmaxf(1, 1 / sqrtf(a[14])); break;
            case BOX: r = sqrtf(a[12] * a[12] + a[13] * a[13] + a[14] * a[14]); break;
            case TURNED: { int m = (int)a[13]; float lo = a[14], hi = a[14 + 2 * m - 2], w = 0, c = (lo + hi) / 2; for (int q = 0; q < m; q++) w = fmaxf(w, a[15 + 2 * q]); w *= fmaxf(1, a[12]); x += a[9] * c; y += a[10] * c; z += a[11] * c; r = sqrtf(w * w + (hi - lo) * (hi - lo) / 4); break; }
            case CLOTH: { const float *s = sheets + (long)a[4] * sheetW * sheetH; float lo = 1e9f, hi = -1e9f; for (long q = 0; q < (long)sheetW * sheetH; q++) { lo = fminf(lo, s[q]); hi = fmaxf(hi, s[q]); } x = (a[0] + a[1]) / 2; y = (a[2] + a[3]) / 2; z = (lo + hi) / 2; r = len((V){(a[1] - a[0]) / 2, (a[3] - a[2]) / 2, (hi - lo) / 2 + a[5]}); break; }
            case DRAPE: { const float *s = sheets + (long)a[4] * sheetW * sheetH; float lo = 1e9f, hi = -1e9f; for (long q = 0; q < (long)sheetW * sheetH; q++) { lo = fminf(lo, s[q]); hi = fmaxf(hi, s[q]); } x = (a[0] + a[1]) / 2; z = (a[2] + a[3]) / 2; y = (lo + hi) / 2; r = len((V){(a[1] - a[0]) / 2, (hi - lo) / 2 + a[5], (a[3] - a[2]) / 2}); break; }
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

// The groups that can lie along one column of looks: found once for a tile of the picture, so that a wall of three hundred stones costs what the few by the look do.
static float some(const Round *R, const int *list, int many, V p, int *who, float *along)
{
    float best = 1e9f; int bw = -1; float ba = 0;
    for (int q = 0; q < many; q++)
    {
        int g = list[q]; if (0.7f * off(p, ball[g].x, ball[g].y, ball[g].z, ball[g].r) > best) continue;
        float d = 1e9f, near = 1e9f; int w = first[g]; float at = 0;
        for (int i = first[g]; i < first[g + 1]; i++)
        {
            int op = (int)R[i].op; float k = R[i].k; if (op == 0 && d < 9e8f && 0.7f * off(p, round_[i].x, round_[i].y, round_[i].z, round_[i].r) > d + k) continue;
            float t, e = far_(&R[i], p, &t);
            if (op == 0) { if (e < near) { near = e; w = i; at = t; } if (d > 9e8f) d = e; else if (k > 0) { float h = fmaxf(k - fabsf(d - e), 0) / k; d = fminf(d, e) - h * h * k * 0.25f; } else d = fminf(d, e); }
            else { float c = op == 1 ? -e : e; if (k > 0) { float h = fmaxf(k - fabsf(d - c), 0) / k; d = fmaxf(d, c) + h * h * k * 0.25f; } else d = fmaxf(d, c); }
        }
        if (d < best) { best = d; bw = w; ba = at; }
    }
    if (who) { *who = bw; *along = ba; }
    return best;
}

static float lit_(const Round *R, const int *all, V p, V N, V L, float reach)
{
    float lit = 1; for (float q = 0.7f; q < reach;) { float e = some(R, all, groups, (V){p.x + N.x * 0.35f + L.x * q, p.y + N.y * 0.35f + L.y * q, p.z + N.z * 0.35f + L.z * q}, 0, 0); if (e < 0.02f) return 0; lit = fminf(lit, 5.0f * e / q); q += fmaxf(e, 0.3f); } return clampf(lit, 0, 1);
}

// w by h pixels, s by s looks to each; the thing's foot at column ox and row oy; `top` as high as anything of it is. Fires: x, y, z and how far each reaches. out: hit, round, x, y, z, nx, ny, nz, open, sun, along, fire.
void look(const Round *R, int n, const float *cloths, int cw, int ch, int w, int h, int s, float ox, float oy, float deep, float top, const float *sun, const float *fires, int burning, float *out)
{
    sheets = cloths; sheetW = cw; sheetH = ch; bounds(R, n); float nrm = 1.0f / sqrtf(1 + deep * deep); V d = {0, -nrm, -deep * nrm}, L = {sun[0], sun[1], sun[2]}; int *all = malloc(sizeof(int) * (groups + 1)), *list = malloc(sizeof(int) * (groups + 1)); for (int g = 0; g < groups; g++) all[g] = g; const int T = 8;
    for (int tj = 0; tj < h; tj += T) for (int ti = 0; ti < w; ti += T)
    {
        int many = 0; float X0 = ti - ox, X1 = ti + T - ox, S0 = tj - oy, S1 = tj + T - oy;
        for (int g = 0; g < groups; g++) { float r = ball[g].r * 1.05f + 0.8f, m = deep * ball[g].y - ball[g].z, e = r * sqrtf(1 + deep * deep); if (ball[g].x + r > X0 && ball[g].x - r < X1 && m + e > S0 && m - e < S1) list[many++] = g; }
        if (!many) continue;
        for (int j = tj * s; j < (tj + T) * s && j < h * s; j++) for (int i = ti * s; i < (ti + T) * s && i < w * s; i++)
        {
            float *o = out + 12 * ((long)j * w * s + i), X = (i + 0.5f) / s - ox, S = (j + 0.5f) / s - oy; V p = {X, (S + top) / deep, top}; o[0] = 0; float t = 0; int hit = 0; V q = p;
            for (int m = 0; m < 260; m++) { q = (V){p.x, p.y + d.y * t, p.z + d.z * t}; if (q.z < -0.6f) break; float e = some(R, list, many, q, 0, 0); if (e < 0.025f) { hit = 1; break; } t += fmaxf(e * 0.8f, 0.02f); }
            if (!hit || q.z < -0.3f) continue;
            p = q; int who; float along; some(R, list, many, p, &who, &along); const float e = 0.14f;
            V N = {some(R, list, many, (V){p.x + e, p.y, p.z}, 0, 0) - some(R, list, many, (V){p.x - e, p.y, p.z}, 0, 0), some(R, list, many, (V){p.x, p.y + e, p.z}, 0, 0) - some(R, list, many, (V){p.x, p.y - e, p.z}, 0, 0), some(R, list, many, (V){p.x, p.y, p.z + e}, 0, 0) - some(R, list, many, (V){p.x, p.y, p.z - e}, 0, 0)};
            float l = len(N) + 1e-9f; N.x /= l; N.y /= l; N.z /= l; float open = 0, wgt = 0;
            for (int k = 1; k <= 6; k++) { float r = 0.85f * k, c = 1.0f / k; V a = {p.x + N.x * r, p.y + N.y * r, p.z + N.z * r}; float e2 = fminf(some(R, all, groups, a, 0, 0), a.z + 0.4f); open += c * clampf(e2 / r, 0, 1); wgt += c; }
            float fire = 0; for (int k = 0; k < burning; k++) { const float *f = fires + 4 * k; V to = {f[0] - p.x, f[1] - p.y, f[2] - p.z}; float far = len(to) + 1e-4f; if (far > f[3] * 2.6f) continue; V F = {to.x / far, to.y / far, to.z / far}; float face = dot(N, F); if (face <= -0.15f) continue; fire += fmaxf(face, 0.12f) * lit_(R, all, p, N, F, far - 1.5f) / (1 + (far / f[3]) * (far / f[3]) * 2.2f); }
            o[0] = 1; o[1] = who; o[2] = p.x; o[3] = p.y; o[4] = p.z; o[5] = N.x; o[6] = N.y; o[7] = N.z; o[8] = open / wgt; o[9] = lit_(R, all, p, N, L, 60); o[10] = along; o[11] = fire;
        }
    }
    free(all); free(list);
}

// Which pixels of the flat ground lie in its shadow: out is w by h, 0 to 1.
void shadow(const Round *R, int n, const float *cloths, int cw, int ch, int w, int h, float ox, float oy, const float *sun, float *out)
{
    sheets = cloths; sheetW = cw; sheetH = ch; bounds(R, n); int *all = malloc(sizeof(int) * (groups + 1)); for (int g = 0; g < groups; g++) all[g] = g; V L = {sun[0], sun[1], sun[2]};
    for (int j = 0; j < h; j++) for (int i = 0; i < w; i++)
    {
        float in_ = 0; for (int k = 0; k < 4; k++) { V p = {i + 0.25f + 0.5f * (k & 1) - ox, j + 0.25f + 0.5f * (k >> 1) - oy, 0.05f}; int hit = 0; for (float q = 0.2f; q < 130;) { float e = some(R, all, groups, (V){p.x + L.x * q, p.y + L.y * q, p.z + L.z * q}, 0, 0); if (e < 0.05f) { hit = 1; break; } q += fmaxf(e * 0.9f, 0.3f); } in_ += hit; }
        out[j * w + i] = in_ / 4;
    }
    free(all);
}
