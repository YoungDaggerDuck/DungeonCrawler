// A lab for walls that know their own shape: every pixel gets how high it is, which way it faces and what it is made of; light comes after. Art pixels throughout.
#include <math.h>
#include <stdint.h>
#include <string.h>
#include <stdlib.h>
#define T 16
typedef struct { float x, y; } P2;
static inline uint32_t h32(int x, int y, int s) { uint32_t h = (uint32_t)x * 0x9E3779B1u ^ (uint32_t)y * 0x85EBCA77u ^ (uint32_t)s * 0xC2B2AE3Du; h ^= h >> 15; h *= 0x2C1B3C6Du; h ^= h >> 12; h *= 0x297A2D39u; h ^= h >> 15; return h; }
static inline float u01(int x, int y, int s) { return (h32(x, y, s) >> 8) / 16777216.0f; }
static inline float rr(int x, int y, int s, float a, float b) { return a + (b - a) * u01(x, y, s); }
static float vn(float x, float y, int s) { int ix = (int)floorf(x), iy = (int)floorf(y); float fx = x - ix, fy = y - iy; fx = fx * fx * (3 - 2 * fx); fy = fy * fy * (3 - 2 * fy);
  float a = u01(ix, iy, s), b = u01(ix + 1, iy, s), c = u01(ix, iy + 1, s), d = u01(ix + 1, iy + 1, s); return a + (b - a) * fx + (c - a) * fy + (a - b - c + d) * fx * fy; }
static inline int fdiv(int a, int b) { return a >= 0 ? a / b : -((-a + b - 1) / b); }
static inline float clampf(float v, float a, float b) { return v < a ? a : v > b ? b : v; }

// ---- one stone: planes that cut it out. dx, dy from its middle; gives how far it stands out and which way it faces there.
typedef struct { float x, y, a, b, p; int n; float ux[10], uy[10], s[10], g[10]; float tx, ty; float wx, wy, wd, wg; int id; float tone; } Stone;
static void hew(Stone *q, float x, float y, float a, float b, float p, int id, float cut, float tilt) {
  q->x = x; q->y = y; q->a = a; q->b = b; q->p = p; q->id = id; q->n = 8;
  for (int k = 0; k < 8; k++) {
    float th = k * 0.7853982f + rr(id, k, 101, -0.20f, 0.20f), c = cosf(th), s = sinf(th); int corner = k & 1;
    q->ux[k] = c; q->uy[k] = s; q->s[k] = (a * fabsf(c) + b * fabsf(s)) * (corner ? rr(id, k, 102, cut - 0.07f, cut + 0.07f) : rr(id, k, 103, 0.94f, 1.04f));
    q->g[k] = rr(id, k, 104, 1.05f, 1.75f) * (s < -0.5f ? 0.85f : 1.0f);                                    // (its upper side slopes more gently, so more of it is seen)
  }
  q->tx = rr(id, 0, 105, -tilt, tilt); q->ty = rr(id, 0, 106, -tilt, tilt * 0.6f);
  float w = rr(id, 0, 107, 0, 6.2832f); q->wx = cosf(w); q->wy = sinf(w); q->wd = rr(id, 0, 108, -0.10f, 0.35f) * (a < b ? a : b); q->wg = rr(id, 0, 109, 0.25f, 0.55f);
  q->tone = u01(id, 0, 110);
}
static inline float stands(const Stone *q, float px, float py, float *gx, float *gy) {
  float dx = px - q->x, dy = py - q->y, z = q->p - q->tx * dx - q->ty * dy; *gx = q->tx; *gy = q->ty;
  float w = dx * q->wx + dy * q->wy - q->wd; if (w > 0) { float z2 = q->p - q->tx * dx - q->ty * dy - q->wg * w; if (z2 < z) { z = z2; *gx = q->tx + q->wg * q->wx; *gy = q->ty + q->wg * q->wy; } }
  for (int k = 0; k < q->n; k++) { float z2 = (q->s[k] - dx * q->ux[k] - dy * q->uy[k]) * q->g[k]; if (z2 < z) { z = z2; *gx = q->g[k] * q->ux[k]; *gy = q->g[k] * q->uy[k]; } }
  return z;
}

// ---- the front of a row of rock, from x0 to x1 (its ends), F high; for v from -6 to F+2. z: how far out; g: slopes; id of the stone (0 none)
// kind 1: stones, hewn and upright. kind 2: earth, cut: tall planes turned this way and that, with stones in it.
typedef struct { int kind; float pitch, tall, small, out, cut, tilt; } Front;
static float stone_front(const Front *f, int row, int x0, int x1, int F, float px, float pv, float *gx, float *gy, int *id, float *tone) {
  float best = -9; *id = 0; *gx = *gy = 0; *tone = 0.5f;
  int col = (int)floorf(px / f->pitch);
  for (int layer = 0; layer < 3; layer++)
    for (int i = col - 2; i <= col + 2; i++) {
      int sid = (int)((h32(i, row, 700 + layer) | 1u) & 0x0fffffff); Stone q; float gxx, gyy, l, r;
      float off = layer == 1 ? 0.5f : 0.0f; l = (i + off) * f->pitch + rr(i, row, 710 + layer, -0.20f, 0.20f) * f->pitch; r = (i + 1 + off) * f->pitch + rr(i + 1, row, 710 + layer, -0.20f, 0.20f) * f->pitch;
      float mid = (l + r) / 2, half = (r - l) / 2; if (mid < x0 + 1 || mid > x1 - 1) continue;
      if (l < x0) { l = x0 - 0.3f; } if (r > x1) { r = x1 + 0.3f; } mid = (l + r) / 2; half = (r - l) / 2 - 0.15f; if (half < 1.6f) continue;
      int upright = u01(i, row, 720) < f->tall;
      if (layer == 0) { // the upper row; some of it stand from the foot to the top
        float top = rr(i, row, 721, -2.6f, 1.0f), low = upright ? rr(i, row, 722, F - 3.0f, F + 0.5f) : rr(i, row, 723, F * 0.50f, F * 0.62f);
        hew(&q, mid, (top + low) / 2, half, (low - top) / 2, f->out * (upright ? rr(i, row, 724, 0.95f, 1.15f) : rr(i, row, 725, 0.70f, 0.95f)), sid, f->cut, f->tilt);
      } else if (layer == 1) { // the lower row, which stands out more
        float top = rr(i, row, 731, F * 0.46f, F * 0.58f), low = rr(i, row, 732, F - 0.6f, F + 1.2f);
        hew(&q, mid, (top + low) / 2, half * rr(i, row, 733, 0.90f, 1.0f), (low - top) / 2, f->out * rr(i, row, 734, 0.85f, 1.10f), sid, f->cut, f->tilt);
      } else { // small ones, in between
        if (u01(i, row, 741) > f->small) continue; float s = rr(i, row, 742, 1.8f, 3.2f), y = rr(i, row, 743, F * 0.30f, F + 0.0f), x = l + rr(i, row, 744, 0.0f, 1.0f) * (r - l);
        if (x < x0 + s * 0.6f || x > x1 - s * 0.6f) continue; hew(&q, x, y, s, s * rr(i, row, 745, 0.75f, 1.05f), f->out * 0.62f, sid, f->cut, f->tilt * 1.4f);
      }
      float z = stands(&q, px, pv, &gxx, &gyy); if (z > best) { best = z; *gx = gxx; *gy = gyy; *id = sid; *tone = q.tone; }
    }
  return best;
}
// Rock, or earth, that is one mass and has broken: blocks side by side with clefts between them; each has a side turned one way, a broad face with an edge down it, a side turned the other way; and is cracked across, what is below standing out as a ledge.
typedef struct { float pitch, jag, out0, out1, side0, side1, cleft, closed, ridge, cracks, ledge, hangs, cap, stones, clods, rubble, tall; } Mass;
static float jagged(int i, int row, float v, float amp) { float q = v / 4.5f; int k = (int)floorf(q); float a = rr(i, row * 40 + k, 851, -amp, amp), b = rr(i, row * 40 + k + 1, 851, -amp, amp); return a + (b - a) * (q - k); }
static float cleft_at(const Mass *m, int i, int row, float v, int F) { return (i + rr(i, row, 852, -0.33f, 0.33f)) * m->pitch + rr(i, row, 853, -0.16f, 0.16f) * (v - F * 0.5f) + jagged(i, row, v, m->jag); }
// gives 0 nothing, 1 rock, 2 its top (seen past the edge), 3 a cleft, 4 a stone in it
static int mass_front(const Mass *m, int row, float x0, float x1, int freeW, int freeE, int F, float px, float pv, float *z, float *gx, float *gy, int *id, float *tone) {
  *z = 0; *gx = *gy = 0; *id = 0; *tone = 0.5f;
  // stones and clods at its foot, on the floor before it
  { int q = (int)floorf(px / 8.0f); float bz = 0.15f; int hit = 0; for (int j = q - 1; j <= q + 1; j++) { if (u01(j, row, 861) > m->rubble) continue; float r = rr(j, row, 862, 1.6f, 3.4f), mx = (j + rr(j, row, 863, 0.15f, 0.85f)) * 8.0f; if (mx < x0 + r * 0.5f || mx > x1 - r * 0.5f) continue; Stone s; hew(&s, mx, F - r * 0.55f + rr(j, row, 864, 0.2f, 2.0f), r, r * rr(j, row, 865, 0.70f, 0.92f), r * 0.9f, (int)(h32(j, row, 866) | 1u), 0.82f, 0.18f);
      float a, b, zz = stands(&s, px, pv, &a, &b); if (zz > bz) { bz = zz; hit = 1; *gx = a; *gy = b; *id = s.id; *tone = s.tone; } } if (hit) { *id &= 0x3fffffff; *z = m->out1 + bz; return m->stones > 0 ? (u01(*id, 3, 867) < 0.5f ? 4 : 1) : 1; } }
  if (pv > F) return 0;
  int c = (int)floorf(px / m->pitch), i = c - 2; float a = 0, b = 0;
  for (; i <= c + 2; i++) { a = cleft_at(m, i, row, pv, F); b = cleft_at(m, i + 1, row, pv, F); if (px >= a && px < b) break; }
  int lone = x1 - x0 < 20; if (lone) { a = x0 - 1; b = x1 + 1; i = (int)floorf((x0 + x1) * 0.5f / m->pitch); } int endW = 0, endE = 0; if (a < x0) { a = x0; endW = freeW; } if (b > x1) { b = x1; endE = freeE; }
  float am = (i + rr(i, row, 852, -0.33f, 0.33f)) * m->pitch, bm = (i + 1 + rr(i + 1, row, 852, -0.33f, 0.33f)) * m->pitch; if (lone) { am = x0; bm = x1; } if (am < x0) am = x0; if (bm > x1) bm = x1; float wide = bm - am, mid = (am + bm) / 2; if (wide < 1) wide = 1;
  // its top: each block's own height, a little aslant
  float top = rr(i, row, 871, -m->tall, m->tall * 0.45f) + rr(i, row, 872, -0.14f, 0.14f) * (px - mid); if (wide < 5) top += 1.2f; { float e = (endW ? px - x0 : 99), g = (endE ? x1 - px : 99); if (g < e) e = g; if (e < 2.5f) top += (2.5f - e) * 0.9f; }
  if (m->clods > 0) { int q = (int)floorf(px / 5.0f); float bz = 0.2f; int hit = 0; for (int j = q - 1; j <= q + 1; j++) { if (u01(j, row, 881) > m->clods) continue; Stone s; float mx = (j + rr(j, row, 882, 0.25f, 0.75f)) * 5.0f; if (mx < x0 + 1 || mx > x1 - 1) continue; hew(&s, mx, top + rr(j, row, 883, -0.4f, 1.4f), rr(j, row, 884, 2.4f, 3.8f), rr(j, row, 885, 1.7f, 2.9f), rr(j, row, 886, 1.6f, 2.8f), (int)(h32(j, row, 887) | 1u), 0.80f, 0.20f);
      float a1, b1, zz = stands(&s, px, pv, &a1, &b1); if (zz > bz) { bz = zz; hit = 1; *gx = a1; *gy = b1; *id = s.id; *tone = s.tone; } } if (hit) { *id &= 0x3fffffff; *z = m->out1 * 0.8f + bz; return 1; } }
  float cap = m->cap + rr(i, row, 873, -0.9f, 0.9f) + 0.8f * (vn(px / 3.5f, row * 2.0f, 874) - 0.5f) * 2;
  *id = (int)((h32(i, row, 875) | 1u) & 0x0fffffff); *tone = u01(i, row, 876);
  if (pv < top) { if (pv < top - cap) return 0; *gx = rr(i, row, 877, -0.10f, 0.10f); *gy = -3.2f; *z = m->out0; if (px - a < 0.7f && !endW) return 3; return 2; }
  // the cleft
  float cw = m->cleft * rr(i, row, 878, 0.6f, 1.25f), ce = m->cleft * rr(i + 1, row, 878, 0.6f, 1.25f), uw = u01(i, row, 879), ue = u01(i + 1, row, 879);
  int shutW = uw < m->closed || (uw < m->closed + 0.2f && pv > F * 0.6f) || (uw > 0.85f && pv < F * 0.4f), shutE = ue < m->closed || (ue < m->closed + 0.2f && pv > F * 0.6f) || (ue > 0.85f && pv < F * 0.4f);
  if (x1 - x0 < 20) { shutW = shutE = 1; } else if (x1 - x0 < 36) { if (am - x0 < 9) shutW = 1; if (x1 - bm < 9) shutE = 1; }
  float dl = px - a, dr = b - px; if (!endW && !shutW && dl < cw * 0.5f) return 3; if (!endE && !shutE && dr < ce * 0.5f) return 3;
  float out = rr(i, row, 891, m->out0, m->out1), wl = rr(i, row, 892, m->side0, m->side1), wr = rr(i, row, 893, m->side0, m->side1); if (endW) wl = 3.4f; if (endE) wr = 3.4f; if (wl > wide * 0.42f) wl = wide * 0.42f; if (wr > wide * 0.42f) wr = wide * 0.42f; if (shutW && !endW) wl *= 1.3f; if (shutE && !endE) wr *= 1.3f;
  float low = 0.5f, gl = (out - low) / (wl + 0.01f), gr = (out - low) / (wr + 0.01f), rx = am + wide * rr(i, row, 894, 0.30f, 0.70f), sl = rr(i, row, 895, 0.0f, m->ridge), sr = rr(i, row, 896, 0.04f, m->ridge * 1.2f), ty = rr(i, row, 897, -0.08f, 0.05f);
  // which of its pieces: cracked across, once or twice
  int n = u01(i, row, 898) < m->cracks ? (u01(i, row, 899) < m->cracks * 0.55f && F > 15 ? 2 : 1) : 0; float lift = 0, edge = 99; int piece = 0;
  for (int k = 0; k < n; k++) { float y = n == 1 ? rr(i, row, 900, F * 0.28f, F * 0.74f) : k == 0 ? rr(i, row, 900, F * 0.20f, F * 0.40f) : rr(i, row, 901, F * 0.55f, F * 0.80f); y += rr(i, row, 902 + k, -0.32f, 0.32f) * (px - mid) + 0.7f * (vn(px / 2.6f, i * 3.0f + k, 904) - 0.5f) * 2; float d = pv - y; if (d >= 0) { piece = k + 1; int over = u01(i, row, 905 + k) < m->hangs; lift += over ? -m->ledge * 0.7f : m->ledge * rr(i, row, 907 + k, 0.6f, 1.2f); edge = over ? -d : d; } }
  if (piece) { sl = rr(i, row * 7 + piece, 895, 0.0f, m->ridge); sr = rr(i, row * 7 + piece, 896, 0.04f, m->ridge * 1.2f); rx += rr(i, row * 7 + piece, 894, -0.12f, 0.12f) * wide; ty = rr(i, row * 7 + piece, 897, -0.08f, 0.05f); *tone = clampf(*tone + rr(i, row * 7 + piece, 876, -0.22f, 0.22f), 0, 0.999f); *id += piece * 7; }
  float zz = out - (px < rx ? sl * (rx - px) : sr * (px - rx)) - ty * (pv - F * 0.5f); *gx = px < rx ? -sl : sr; *gy = ty;
  float z2 = low + dl * gl; if (z2 < zz) { zz = z2; *gx = -gl; *gy = 0; } z2 = low + dr * gr; if (z2 < zz) { zz = z2; *gx = gr; *gy = 0; }
  if (edge >= 0 && edge < 1.7f) { *gy = -1.25f; zz -= (1.7f - edge) * 0.6f; } else if (edge < 0 && edge > -1.2f) { zz -= 0.8f; }
  if (pv - top < 1.1f) { *gy = -1.05f; *gx *= 0.6f; }
  zz += lift; if (zz < 0.35f) zz = 0.35f; *z = zz;
  // stones in it
  if (m->stones > 0) { int q = (int)floorf(px / 13.0f); float bz = 0.25f; int hit = 0; for (int j = q - 1; j <= q + 1; j++) for (int k = 0; k < 2; k++) { if (u01(j, row * 2 + k, 911) > m->stones) continue; Stone s; float r = rr(j, row * 2 + k, 912, 1.6f, 3.3f), mx = (j + rr(j, row * 2 + k, 913, 0.1f, 0.9f)) * 13.0f; if (mx < x0 + r || mx > x1 - r) continue; hew(&s, mx, rr(j, row * 2 + k, 914, F * 0.26f, F - 3.0f), r, r * rr(j, row * 2 + k, 915, 0.70f, 0.95f), r * 0.75f, (int)(h32(j, row * 2 + k, 916) | 1u), 0.82f, 0.22f);
      float a1, b1, z3 = stands(&s, px, pv, &a1, &b1); if (z3 > bz) { bz = z3; hit = 1; *gx = a1; *gy = b1; *id = s.id; *tone = s.tone; } } if (hit) { *id &= 0x3fffffff; *z = zz + bz; return 4; } }
  return 1;
}

// Earth that was dug into: clods as they come, in rows that lean on each other, the lower standing out further; the dark soil over the clay; stones in it, and the ends of roots.
typedef struct { float wide, high, out, round, stones, roots, soil, tall, rubble; } Clay;
static int clod(float px, float py, float cx, float cy, float a, float b, float p, int id, float *z, float *gx, float *gy) {
  // rounded, but in flat bits: which of eight ways and how steeply it faces, no finer
  float dx = (px - cx) / a, dy = (py - cy) / b, sq = powf(powf(fabsf(dx), 2.5f) + powf(fabsf(dy), 2.5f), 1.0f / 2.5f); if (sq >= 1) return 0; *z = p * sqrtf(1 - sq * sq * 0.92f);
  float r = sqrtf(dx * dx + dy * dy) + 1e-4f, st = sq < 0.42f ? 0.10f : sq < 0.70f ? 0.55f : sq < 0.88f ? 1.10f : 1.9f, an = atan2f(dy, dx) + rr(id, 1, 951, -0.35f, 0.35f), q = floorf(an / 0.7853982f + 0.5f) * 0.7853982f - rr(id, 1, 951, -0.35f, 0.35f); *gx = cosf(q) * st; *gy = sinf(q) * st; (void)r; return 1; }
static int clay_front(const Clay *m, int row, float x0, float x1, int freeW, int freeE, int F, float px, float pv, float *z, float *gx, float *gy, int *id, float *tone, int *stratum) {
  float best = 0.0f; int got = 0; *z = 0; *gx = *gy = 0; *tone = 0.5f; *stratum = 1; int rows = (int)(F / m->high + 0.5f); float hh = (float)F / rows;
  for (int k = rows; k >= 0; k--) { // from the foot up
    int foot = k == rows; float w = foot ? m->wide * 0.7f : m->wide; int c = (int)floorf(px / w);
    for (int j = c - 1; j <= c + 1; j++) { int hid = (int)((h32(j, row * 16 + k, 961) | 1u) & 0x0fffffff); float cx = (j + 0.5f + (k & 1 ? 0.5f : 0.0f) + rr(hid, 0, 962, -0.22f, 0.22f)) * w, a = w * rr(hid, 0, 963, 0.52f, 0.74f), b = hh * rr(hid, 0, 964, 0.62f, 0.92f), cy = (k + 0.5f) * hh + rr(hid, 0, 965, -1.0f, 1.0f), p = m->out * (0.75f + 0.45f * k / rows) * rr(hid, 0, 966, 0.8f, 1.15f);
      if (foot) { if (u01(hid, 0, 967) > m->rubble) continue; a *= 0.62f; b *= 0.50f; cy = F - b * 0.35f; p = m->out * 1.45f; }
      if (cx < x0 + 1.5f || cx > x1 - 1.5f) continue; if (cx - a < x0) { float l = x0 - 0.4f, r = cx + a; cx = (l + r) / 2; a = (r - l) / 2; } if (cx + a > x1) { float r = x1 + 0.4f, l = cx - a; cx = (l + r) / 2; a = (r - l) / 2; }
      if (k == 0) cy -= rr(hid, 0, 968, 0, m->tall); float zz, a1, b1; if (!clod(px, pv, cx, cy, a, b, p, hid, &zz, &a1, &b1)) continue; if (zz > best) { best = zz; got = 1; *z = zz; *gx = a1; *gy = b1; *id = hid; *tone = u01(hid, 0, 969); *stratum = foot ? 1 : cy < m->soil + 2.0f * (vn(cx / 9.0f, row * 3.3f, 970) - 0.5f) * 2 ? 0 : 1; } } }
  if (got || (pv >= 1 && pv < F)) { // stones, and roots that come out under the edge
    { int q = (int)floorf(px / 13.0f); float bz = 0.25f; int hit = 0; for (int j = q - 1; j <= q + 1; j++) for (int k = 0; k < 2; k++) { if (u01(j, row * 2 + k, 911) > m->stones) continue; Stone s; float r = rr(j, row * 2 + k, 912, 1.7f, 3.4f), mx = (j + rr(j, row * 2 + k, 913, 0.1f, 0.9f)) * 13.0f; if (mx < x0 + r || mx > x1 - r) continue; hew(&s, mx, rr(j, row * 2 + k, 914, F * 0.32f, F - 2.0f), r, r * rr(j, row * 2 + k, 915, 0.70f, 0.95f), r * 0.75f, (int)((h32(j, row * 2 + k, 916) | 1u) & 0x0fffffff), 0.82f, 0.22f);
      float a1, b1, z3 = stands(&s, px, pv, &a1, &b1); if (z3 > bz) { bz = z3; hit = 1; *gx = a1; *gy = b1; *id = s.id; *tone = s.tone; } } if (hit) { *z = best + bz; return 4; } }
    { int q = (int)floorf(px / 9.0f); for (int j = q - 1; j <= q + 1; j++) { if (u01(j, row, 981) > m->roots) continue; float len = rr(j, row, 982, 4.0f, F * 0.62f), at = (j + rr(j, row, 983, 0.2f, 0.8f)) * 9.0f + rr(j, row, 984, -0.25f, 0.25f) * pv + 1.3f * sinf(pv * 0.5f + j); if (pv > 0.5f && pv < len && fabsf(px - at) < (pv < len * 0.4f ? 0.75f : 0.5f)) { *z = best + 1.2f; *gx = 0; *gy = 0; *id = 5; *tone = 0.5f; return 5; } } }
  }
  if (!got) { if (pv >= 1 && pv < F) return 3; return 0; }
  return 1;
}

// A bank of soil: a dark crust along its top that stands out a little and has crumbled away under itself; below it clay, washed into flutes that lean and run together; stones in it; crumbs at its foot.
typedef struct { float flute, deep, crust, over, stones, roots, crumbs, tall, bulge, down, sharp, terrace; } Bank;
static float bank_at(const Bank *m, int row, float x, float v, int F, float *crust) {
  float y = m->crust + 1.7f * (vn(x / 5.2f, row * 2.7f, 1001) - 0.5f) * 2 + 0.8f * (vn(x / 2.3f, row * 2.7f, 1002) - 0.5f) * 2; *crust = y;
  float lean = 2.2f * (vn(x / 22.0f, row * 1.9f, 1003) - 0.5f) * 2, u = x + lean * (v / F) * 2.0f, n = vn(u / m->flute, v / m->down + row * 5.3f, 1004), r0 = 1 - fabsf(2 * n - 1), r = r0 * r0 * (3 - 2 * r0); r = m->sharp * r + (1 - m->sharp) * n;
  float n2 = vn(u / (m->flute * 0.48f), v / 9.0f + row * 3.7f, 1005), clay = m->deep * (0.72f * r + 0.40f * n2) + m->bulge * v / F; if (m->terrace > 0) { float y1 = F * 0.52f + 3.2f * (vn(x / 9.0f, row * 1.7f, 1008) - 0.5f) * 2 + 1.2f * (vn(x / 3.0f, row * 1.7f, 1009) - 0.5f) * 2, on = vn(x / 15.0f, row * 2.9f, 1010) > 0.40f; if (on) clay += m->terrace * clampf((v - y1) / 1.6f + 0.5f, 0, 1); }
  float hum = m->deep * 0.55f + m->over + 1.5f * vn(x / 3.6f, v / 3.4f + row * 2.1f, 1006) + 0.6f * vn(x / 7.0f, v / 5.0f + row, 1007);
  float t = clampf((v - y) / 0.9f + 0.5f, 0, 1); return hum + (clay - hum) * t;
}
static int bank_front(const Bank *m, int row, float x0, float x1, int freeW, int freeE, int F, float px, float pv, float *z, float *gx, float *gy, int *id, float *tone, int *stratum) {
  *z = 0; *gx = *gy = 0; *tone = 0.5f; *stratum = 1; *id = 1;
  { int q = (int)floorf(px / 6.5f); float bz = 0.15f; int hit = 0; for (int j = q - 1; j <= q + 1; j++) { if (u01(j, row, 1011) > m->crumbs) continue; float r = rr(j, row, 1012, 1.3f, 2.9f), mx = (j + rr(j, row, 1013, 0.15f, 0.85f)) * 6.5f; if (mx < x0 + r * 0.5f || mx > x1 - r * 0.5f) continue; Stone s; hew(&s, mx, F - r * 0.5f + rr(j, row, 1014, 0.1f, 1.8f), r, r * rr(j, row, 1015, 0.68f, 0.90f), r * 0.85f, (int)((h32(j, row, 1016) | 1u) & 0x0fffffff), 0.80f, 0.15f);
      float a, b, zz = stands(&s, px, pv, &a, &b); if (zz > bz) { bz = zz; hit = 1; *gx = a; *gy = b; *id = s.id; *tone = s.tone; } } if (hit) { *z = m->deep + m->bulge + bz; return u01(*id, 3, 1017) < 0.38f ? 4 : 1; } }
  if (pv > F) return 0;
  float top = -m->tall * vn(px / 6.0f, row * 4.1f, 1021) - 0.9f * vn(px / 2.4f, row * 4.1f, 1022) + 0.6f; { float e = freeW ? px - x0 : 99, g = freeE ? x1 - px : 99; if (g < e) e = g; if (e < 3) top += (3 - e) * 0.9f; }
  if (pv < top) return 0;
  float cr, zc = bank_at(m, row, px, pv, F, &cr), zl = bank_at(m, row, px - 0.8f, pv, F, &cr), zr = bank_at(m, row, px + 0.8f, pv, F, &cr), zu = bank_at(m, row, px, pv - 0.8f, F, &cr), zd = bank_at(m, row, px, pv + 0.8f, F, &cr); bank_at(m, row, px, pv, F, &cr);
  float a = -(zr - zl) / 1.6f, b = -(zd - zu) / 1.6f; if (freeW && px - x0 < 3.2f) a = -1.2f; if (freeE && x1 - px < 3.2f) a = 1.2f; if (pv - top < 1.0f) b = -1.1f;
  // in flat bits: eight ways, four steepnesses
  float st = sqrtf(a * a + b * b); if (st < 0.14f) { a = b = 0; } else { float an = floorf(atan2f(b, a) / 0.7853982f + 0.5f) * 0.7853982f, q = st < 0.34f ? 0.24f : st < 0.65f ? 0.50f : st < 1.1f ? 0.85f : 1.35f; a = cosf(an) * q; b = sinf(an) * q; }
  *gx = a; *gy = b; *z = zc; *stratum = pv < cr ? 0 : 1; *tone = *stratum ? vn(px / 6.0f, pv / 5.0f + row * 3.0f, 1023) : vn(px / 4.0f, pv / 3.0f + row, 1024);
  if (*stratum && m->stones > 0) { int q = (int)floorf(px / 13.0f); float bz = 0.25f; int hit = 0; for (int j = q - 1; j <= q + 1; j++) for (int k = 0; k < 2; k++) { if (u01(j, row * 2 + k, 911) > m->stones) continue; Stone s; float r = rr(j, row * 2 + k, 912, 1.7f, 3.5f), mx = (j + rr(j, row * 2 + k, 913, 0.1f, 0.9f)) * 13.0f; if (mx < x0 + r || mx > x1 - r) continue; hew(&s, mx, rr(j, row * 2 + k, 914, m->crust + 3.0f, F - 2.5f), r, r * rr(j, row * 2 + k, 915, 0.70f, 0.95f), r * 0.75f, (int)((h32(j, row * 2 + k, 916) | 1u) & 0x0fffffff), 0.82f, 0.22f);
      float a1, b1, z3 = stands(&s, px, pv, &a1, &b1); if (z3 > bz) { bz = z3; hit = 1; *gx = a1; *gy = b1; *id = s.id; *tone = s.tone; } } if (hit) { *z = zc + bz; return 4; } }
  { int q = (int)floorf(px / 11.0f); for (int j = q - 1; j <= q + 1; j++) { if (u01(j, row, 981) > m->roots) continue; float len = m->crust + rr(j, row, 982, 2.0f, 6.5f), at = (j + rr(j, row, 983, 0.2f, 0.8f)) * 11.0f + rr(j, row, 984, -0.22f, 0.22f) * pv + 0.8f * sinf(pv * 0.55f + j); if (pv > cr - 1.5f && pv < len && fabsf(px - at) < 0.5f) { *z = zc + 1.0f; *gx = *gy = 0; *id = 5; *tone = 0.5f; return 5; } } }
  return 1;
}

// ---- the map
typedef struct { int W, H; const uint8_t *wall; } Map;
static inline int at(const Map *m, int x, int y) { x = x < 0 ? 0 : x >= m->W ? m->W - 1 : x; y = y < 0 ? 0 : y >= m->H ? m->H - 1 : y; return m->wall[y * m->W + x]; }
static inline int faced(const Map *m, int x, int y) { return at(m, x, y) && !at(m, x, y + 1); }

enum { FLOOR = 0, FRONT = 1, TOP = 2, DARK = 3, CAP = 4 };
// Out: part, kind, z (how far out, or up), gx, gy, id, tone, v (row of the front), rim (how far in on a top). ys = screen rows from -M.
void shape(int W, int H, const uint8_t *wall, int M, int R, int F, const float *back /* silhouettes: how far inside, minus the setback */, const float *intop /* how far inside the top's own area */, const Front *fronts, const Mass *masses, const Clay *clays, const Bank *banks,
           float rimDeep, uint8_t *part, uint8_t *kind, float *z, float *gx, float *gy, int32_t *id, float *tone, float *vrow) {
  Map m = { W, H, wall }; int w = W * T, h = H * T + M;
  for (int sy = 0; sy < h; sy++) for (int x = 0; x < w; x++) {
    int y = sy - M, o = sy * w + x, tx = x / T; part[o] = FLOOR; kind[o] = 0; z[o] = 0; gx[o] = gy[o] = 0; id[o] = 0; tone[o] = 0.5f; vrow[o] = 0;
    int tb = fdiv(y, T), ta = fdiv(y + R, T), k = 0, row = -999, v = 0;
    // a front whose rows hold this pixel (it may hang over the top's line by some pixels: v from -6)
    for (int c = tb - 1; c <= tb + 1; c++) { int fv = y - ((c + 1) * T - F); if (at(&m, tx, c) && faced(&m, tx, c) && fv >= -7 && fv < F + 4) { row = c; v = fv; break; } }
    if (row != -999) {
      k = at(&m, tx, row); int x0 = tx, x1 = tx; while (x0 > 0 && at(&m, x0 - 1, row) == k && faced(&m, x0 - 1, row) && tx - x0 < 12) x0--; while (x1 < W - 1 && at(&m, x1 + 1, row) == k && faced(&m, x1 + 1, row) && x1 - tx < 12) x1++;
      float a, b, tn; int q; const Front *f = &fronts[k]; float e0 = x0 * T, e1 = (x1 + 1) * T; if (at(&m, x0 - 1, row)) e0 -= 6; if (at(&m, x1 + 1, row)) e1 += 6;
      if (f->kind == 1) { if (back[o] <= 0) continue; float zz = stone_front(f, row, (int)e0, (int)e1, F, x + 0.5f, v + 0.5f, &a, &b, &q, &tn); if (v >= 1 || zz > 0.25f) { part[o] = FRONT; kind[o] = k; z[o] = zz; gx[o] = a; gy[o] = b; id[o] = q; tone[o] = tn; vrow[o] = v; continue; } }
      else { int fw = !at(&m, x0 - 1, row), fe = !at(&m, x1 + 1, row); float zz; int st = 1, got = f->kind == 5 ? bank_front(&banks[k], row, e0, e1, fw, fe, F, x + 0.5f, v + 0.5f, &zz, &a, &b, &q, &tn, &st) : f->kind == 4 ? clay_front(&clays[k], row, e0, e1, fw, fe, F, x + 0.5f, v + 0.5f, &zz, &a, &b, &q, &tn, &st) : mass_front(&masses[k], row, e0, e1, fw, fe, F, x + 0.5f, v + 0.5f, &zz, &a, &b, &q, &tn); if (got == 5) tn = 9; else if (st == 0) tn += 4;
        if (got && (back[o] > 0 || v > F - 3) && !(v >= F && got == 3)) { part[o] = FRONT; kind[o] = k; z[o] = got == 3 ? 0.0f : zz; gx[o] = a; gy[o] = b; id[o] = got == 4 ? -(q & 0x7fffffff) : q; tone[o] = tn; vrow[o] = v; if (got == 2) part[o] = CAP; continue; }
        if (v >= 0 && v < F && back[o] > 0) { part[o] = FRONT; kind[o] = k; z[o] = 0; id[o] = 1; vrow[o] = v; continue; } }
    }
    if (back[o] <= 0 || at(&m, tx, ta) == 0) { if (back[o] <= 0 || tb == ta || !at(&m, tx, tb)) continue; }
    k = at(&m, tx, ta); if (!k) k = at(&m, tx, tb); if (!k) { for (int d = 1; d < 3 && !k; d++) { k = at(&m, fdiv(x + d * 3, T), ta); if (!k) k = at(&m, fdiv(x - d * 3, T), ta); } if (!k) k = 1; }
    part[o] = TOP; kind[o] = k;
    // Its worn edge: it turns down toward the side it shows, a stone at a time, each a little broader or less; then the dark.
    float in = intop[o]; float ex = 0, ey = 0; { int xl = x > 0 ? o - 1 : o, xr = x < w - 1 ? o + 1 : o, yu = sy > 0 ? o - w : o, yd = sy < h - 1 ? o + w : o; ex = -(intop[xr] - intop[xl]); ey = -(intop[yd] - intop[yu]); float n = sqrtf(ex * ex + ey * ey) + 1e-4f; ex /= n; ey /= n; }
    float along = fabsf(ex) > fabsf(ey) ? (float)y : (float)x; int side = fabsf(ex) > fabsf(ey) ? (ex > 0 ? 1 : 2) : (ey > 0 ? 3 : 4);
    int c = (int)floorf(along / 12.0f), best = c; float bd = 99, bd2 = 99; for (int j = c - 1; j <= c + 1; j++) { float q = (j + 0.5f + rr(j, side, 911, -0.34f, 0.34f)) * 12.0f, d = fabsf(along - q); if (d < bd) { bd2 = bd; bd = d; best = j; } else if (d < bd2) bd2 = d; }
    float deep = rimDeep + rr(best, side, 912, -0.7f, 0.7f) + 1.5f * (vn(x / 4.0f, y / 4.0f, 917) - 0.5f) * 2, joint = bd2 - bd;
    if (in > deep) { part[o] = DARK; continue; }
    float slope = in < 1.3f ? 1.9f : in < 2.6f ? 0.75f : 0.10f; gx[o] = ex * slope + rr(best, side, 913, -0.15f, 0.15f); gy[o] = ey * slope + rr(best, side, 914, -0.15f, 0.15f); z[o] = joint < 0.9f ? 0.2f : 1.5f - 0.2f * in; id[o] = (int)((h32(best, side, 915) | 1u) & 0x0fffffff); tone[o] = u01(best, side, 916);
  }
}

// ---- what grows on rock: moss that hangs over its top edge and lies on its ledges. `mossy` which kinds. id 1 << 29 marks it.
void moss(int W, int H, const uint8_t *wall, int M, int F, const float *intop, uint32_t mossy, float over, float ledges, uint8_t *part, const uint8_t *kind, float *z, float *gx, float *gy, int32_t *id, float *tone, const float *vrow) {
  int w = W * T, h = H * T + M;
  for (int y = 0; y < h; y++) for (int x = 0; x < w; x++) { int o = y * w + x; if (part[o] == FLOOR || !(mossy >> kind[o] & 1)) continue; float wy = y - M; int on = 0; float up = 0;
      if (part[o] == FRONT) { int row = fdiv((int)(wy - vrow[o]) + F, T); float hang = over * (0.35f + 1.3f * vn(x / 5.5f, row * 3.7f, 1201)) + 1.5f * (vn(x / 1.9f, row * 3.7f, 1202) - 0.4f), thick = vn(x / 17.0f, row * 1.3f, 1203); if (thick < 0.30f) hang *= 0.25f; if (vrow[o] < hang) { on = 1; up = 1 - vrow[o] / (hang + 0.5f); } else if (gy[o] < -0.8f && vn(x / 6.0f, wy / 6.0f, 1204) < ledges) { on = 1; up = 0.6f; } else if (vn(x / 4.2f, wy / 3.6f, 1205) > 0.80f && vrow[o] > F * 0.45f) { on = 1; up = 0.3f; } }
      else if (part[o] == CAP || (part[o] == TOP && intop[o] < 6)) { if (vn(x / 6.0f, wy / 6.0f, 1206) < 0.80f) { on = 1; up = 1; } }
      if (!on) continue; float n1 = vn(x / 1.7f, wy / 1.5f, 1207) - 0.5f, n2 = vn(x / 1.7f + 40, wy / 1.5f, 1207) - 0.5f; id[o] = 1 << 29; gx[o] = 1.3f * n1 * 2; gy[o] = -0.55f * up + 1.1f * n2 * 2 + 0.25f; z[o] += 1.6f; tone[o] = clampf(0.5f * vn(x / 3.1f, wy / 2.6f, 1208) + 0.5f * up, 0, 0.999f); }
}

// ---- metal in the rock: nuggets that sit in it, half out, on the front of a block that has it and over the edges its top shows. The same buffers; `ore` a number a tile, 0 none. id is set to 1 << 30 for metal, 1 << 30 | 1 for what is green of it.
static int nug(float px, float py, float cx, float cy, float r, int sid, float base, float *z, float *gx, float *gy) {
  float ra = r * rr(sid, 1, 1101, 0.90f, 1.15f), rb = r * rr(sid, 2, 1101, 0.78f, 1.0f), th = rr(sid, 3, 1101, -0.6f, 0.6f), c = cosf(th), s = sinf(th), dx = px - cx, dy = py - cy, u = (dx * c + dy * s) / ra, v = (-dx * s + dy * c) / rb, q = u * u + v * v; if (q >= 1.0f) return 0;
  float n = sqrtf(1 - q * 0.94f); *z = base + r * 0.95f * n; float a = u / ra * r / n, b = v / rb * r / n; *gx = clampf(a * c - b * s, -2.4f, 2.4f); *gy = clampf(a * s + b * c, -2.4f, 2.4f); return 1; }
void metal(int W, int H, const uint8_t *wall, const uint8_t *ore, int M, int R, int F, const float *intop, const float *back, float much, uint8_t *part, uint8_t *kind, float *z, float *gx, float *gy, int32_t *id, float *tone, float *vrow) {
  Map m = { W, H, wall }; int w = W * T, h = H * T + M;
  for (int ty = 0; ty < H; ty++) for (int tx = 0; tx < W; tx++) { if (!ore[ty * W + tx]) continue; int k = at(&m, tx, ty);
    if (faced(&m, tx, ty)) { int n = (int)(much * rr(tx, ty, 1102, 5.2f, 8.4f)); float cx0 = tx * T + rr(tx, ty, 1103, 4, 12), cy0 = rr(tx, ty, 1104, F * 0.30f, F * 0.62f);
      for (int j = 0; j < n; j++) { int sid = (int)((h32(tx * 16 + j, ty, 1105) | 1u) & 0x0fffffff); float r = j == 0 ? rr(sid, 0, 1106, 2.3f, 3.1f) : rr(sid, 0, 1106, 1.2f, 2.4f), an = rr(sid, 0, 1107, 0, 6.2832f), d = j == 0 ? 0 : rr(sid, 0, 1108, 3.2f, 9.5f), cx = cx0 + cosf(an) * d * 1.15f, cv = cy0 + sinf(an) * d * 0.85f; if (cv < 1.5f || cv > F - 2.5f) continue; int fx = (int)floorf(cx / T); if (!at(&m, fx, ty) || !faced(&m, fx, ty)) continue; if (at(&m, fx, ty) && fx != tx && !ore[ty * W + (fx < 0 ? 0 : fx >= W ? W - 1 : fx)] && r > 2.0f) continue;
        int y0 = (ty + 1) * T - F + M; int bo = (int)(cv + y0) * w + (int)cx; if (bo < 0 || bo >= w * h) continue; float base = z[bo] > 0.5f ? z[bo] * 0.55f : 1.2f;
        for (int y = (int)(cv - r - 1); y <= (int)(cv + r + 1); y++) for (int x = (int)(cx - r - 1); x <= (int)(cx + r + 1); x++) { int sy = y + y0; if (x < 0 || x >= w || sy < 0 || sy >= h || y < -2) continue; int o = sy * w + x; if (part[o] == FLOOR) continue; float zz, a, b; if (!nug(x + 0.5f, y + 0.5f, cx, cv, r, sid, base, &zz, &a, &b)) continue; if ((id[o] & (1 << 30)) && id[o] > 0 && z[o] > zz) continue; part[o] = FRONT; kind[o] = k; z[o] = zz; gx[o] = a; gy[o] = b; vrow[o] = y; tone[o] = u01(sid, 0, 1109); id[o] = (1 << 30) | (r < 2.0f && u01(sid, 0, 1110) < 0.36f ? 1 : 0); } } }
    // over the edges of its top
    for (int j = 0; j < 9; j++) { int sid = (int)((h32(tx * 16 + j, ty, 1120) | 1u) & 0x0fffffff); float r = rr(sid, 0, 1121, 1.3f, 2.6f), cx = tx * T + rr(sid, 0, 1122, 1.5f, 14.5f), cy = ty * T - R + rr(sid, 0, 1123, 1.0f, faced(&m, tx, ty) ? T - F + R - 0.5f : T - 0.5f); int o0 = ((int)cy + M) * w + (int)cx; if (o0 < 0 || o0 >= w * h) continue; float in = intop[o0]; if (in < 0.9f || in > 4.4f) continue; if (u01(sid, 0, 1124) > much * 0.85f) continue;
      for (int y = (int)(cy - r - 3); y <= (int)(cy + r + 3); y++) for (int x = (int)(cx - r - 3); x <= (int)(cx + r + 3); x++) { int sy = y + M; if (x < 0 || x >= w || sy < 0 || sy >= h) continue; int o = sy * w + x; float dd = (x + 0.5f - cx) * (x + 0.5f - cx) + (y + 0.5f - cy) * (y + 0.5f - cy); if (part[o] == DARK && dd < (r + 1.5f) * (r + 1.5f)) { part[o] = TOP; kind[o] = k; z[o] = 0.8f; gx[o] = 0; gy[o] = 0; tone[o] = u01(sid, 0, 1125); id[o] = 3; } }
      for (int y = (int)(cy - r - 1); y <= (int)(cy + r + 1); y++) for (int x = (int)(cx - r - 1); x <= (int)(cx + r + 1); x++) { int sy = y + M; if (x < 0 || x >= w || sy < 0 || sy >= h) continue; int o = sy * w + x; if (part[o] == FLOOR || part[o] == FRONT) continue; float zz, a, b; if (!nug(x + 0.5f, y + 0.5f, cx, cy, r, sid, 1.5f, &zz, &a, &b)) continue; part[o] = TOP; kind[o] = k; z[o] = zz; gx[o] = a * 0.9f; gy[o] = b * 0.9f; tone[o] = u01(sid, 0, 1109); id[o] = (1 << 30) | (r < 1.8f && u01(sid, 0, 1110) < 0.36f ? 1 : 0); } }
  }
}

// ---- how shut in each place is: from what stands higher round it. Same buffers; result 0 open .. 1 shut
void close_(int w, int h, const uint8_t *part, const float *z, float *shut) {
  static const int D[8][2] = { { 1, 0 }, { -1, 0 }, { 0, 1 }, { 0, -1 }, { 1, 1 }, { -1, 1 }, { 1, -1 }, { -1, -1 } };
  for (int y = 0; y < h; y++) for (int x = 0; x < w; x++) { int o = y * w + x; shut[o] = 0; if (part[o] == FLOOR || part[o] == DARK) continue; float s = 0;
      for (int k = 0; k < 8; k++) { float m = 0; for (int r = 1; r <= 3; r++) { int nx = x + D[k][0] * r, ny = y + D[k][1] * r; if (nx < 0 || ny < 0 || nx >= w || ny >= h) break; int p = ny * w + nx; if (part[p] == FLOOR || part[p] == DARK || (part[p] == TOP) != (part[o] == TOP)) continue; float e = (z[p] - (z[o] > 0 ? z[o] : 0)) / (r * (k > 3 ? 1.414f : 1.0f)); if (e > m) m = e; } s += m / (0.7f + m); } shut[o] = s / 8; }
}

// ---- light: for each place where its light is taken from (sx, sy on the floor), what comes from each lamp and which way it comes
static int clear_(const Map *m, float ax, float ay, float bx, float by) { float dx = bx - ax, dy = by - ay, d = sqrtf(dx * dx + dy * dy); int n = (int)(d / 3.0f) + 1; for (int i = 0; i <= n; i++) { float t = (float)i / n; if (at(m, (int)floorf((ax + dx * t) / T), (int)floorf((ay + dy * t) / T))) return 0; } return 1; }
static float curve(float s) { return s <= 0 ? 1 : s < 0.19f ? 1 - 0.11f * (s / 0.19f) : s < 0.41f ? 0.89f - 0.37f * ((s - 0.19f) / 0.22f) : s < 1 ? 0.52f * (1 - (s - 0.41f) / 0.59f) : 0; }
void light(int W, int H, const uint8_t *wall, int w, int h, const float *sx, const float *sy, int lamps, const float *lamp /* x y reach r g b power */, float *E, float *V) {
  Map m = { W, H, wall };
  for (int o = 0; o < w * h; o++) { float r = 0, g = 0, b = 0, vx = 0, vy = 0, sum = 0; if (sx[o] < -9000) { E[o * 3] = E[o * 3 + 1] = E[o * 3 + 2] = 0; V[o * 2] = V[o * 2 + 1] = 0; continue; }
    for (int k = 0; k < lamps; k++) { const float *q = lamp + k * 7; float dx = q[0] - sx[o], dy = q[1] - sy[o], d = sqrtf(dx * dx + dy * dy), f = curve(d / (q[2] * T)); if (f <= 0) continue; int c = 0; static const float J[5][2] = { { 0, 0 }, { 5, 0 }, { -5, 0 }, { 0, 5 }, { 0, -5 } }; for (int j = 0; j < 5; j++) c += clear_(&m, sx[o], sy[o], q[0] + J[j][0], q[1] + J[j][1]); if (!c) continue; f *= q[6] * c / 5.0f;
      r += q[3] * f; g += q[4] * f; b += q[5] * f; float lum = f * (0.3f * q[3] + 0.59f * q[4] + 0.11f * q[5]), e = d / (d + 14.0f); if (d > 0.01f) { vx += lum * dx / d * e; vy += lum * dy / d * e; } sum += lum; }
    E[o * 3] = r; E[o * 3 + 1] = g; E[o * 3 + 2] = b; V[o * 2] = sum > 0 ? vx / sum : 0; V[o * 2 + 1] = sum > 0 ? vy / sum : 0; }
}

// ---- the same room as a real one: every pixel's place in space, every lamp's too; light by angle and distance, shadow by a line drawn from the one to the other through the rock, and how open each place is to the air round it.
static float LEAN = 0, HIGH = 20;
void leans(float lean, float high) { LEAN = lean; HIGH = high; }
// Rock goes up to the roof: no light comes over it. Its front leans back by LEAN as far up as one sees it.
static int rock(const Map *m, float x, float y, float z, float high) { int tx = (int)floorf(x / T), ty = (int)floorf(y / T); if (!at(m, tx, ty)) return 0; if (at(m, tx, ty + 1)) return 1; float d = (ty + 1) * T - y, lim = z < HIGH ? LEAN * (z < 0 ? 0 : z) / HIGH : LEAN; return d > lim + 0.6f; }
void light3(int W, int H, const uint8_t *wall, int w, int h, float high, const float *X, const float *Y, const float *Z, const float *N, const uint8_t *live, int lamps, const float *lamp /* x y z reach r g b power */, int things, const float *thing /* x y radius height */, int skip, int rays, float wrap, float *E, float *A, float *F) {
  Map m = { W, H, wall }; static const float J[7][3] = { { 0, 0, 0 }, { 3, 0, 0 }, { -3, 0, 0 }, { 0, 3, 0 }, { 0, -3, 0 }, { 0, 0, 3 }, { 0, 0, -3 } };
  for (int o = 0; o < w * h; o++) { E[o * 3] = E[o * 3 + 1] = E[o * 3 + 2] = 0; A[o] = 1; if (F) F[o * 4] = F[o * 4 + 1] = F[o * 4 + 2] = F[o * 4 + 3] = 0; if (!live[o]) continue; float nx = N[o * 3], ny = N[o * 3 + 1], nz = N[o * 3 + 2], px = X[o] + nx * 1.2f, py = Y[o] + ny * 1.2f, pz = Z[o] + nz * 1.2f;
    for (int k = 0; k < lamps; k++) { const float *q = lamp + k * 8; float dx = q[0] - px, dy = q[1] - py, dz = q[2] - pz, d = sqrtf(dx * dx + dy * dy + dz * dz), f = curve(d / (q[3] * T)); if (f <= 0) continue; float c = (nx * dx + ny * dy + nz * dz) / d; c = (c + wrap) / (1 + wrap); if (c <= 0 && !F) continue; int see = 0;
      for (int j = 0; j < 7; j++) { float ex = dx + J[j][0], ey = dy + J[j][1], ez = dz + J[j][2]; int n = (int)(d / 1.5f), hit = 0; for (int i = 1; i < n && !hit; i++) { float t = (float)i / n, x = px + ex * t, y = py + ey * t, z = pz + ez * t; if (rock(&m, x, y, z, high)) hit = 1; else for (int g = 0; g < things && !hit; g++) { if (g == skip) continue; const float *u = thing + g * 4; float ax = x - u[0], ay = (y - u[1]) * 1.4f; if (z < u[3] && ax * ax + ay * ay < u[2] * u[2]) hit = 1; } } if (!hit) see++; }
      f *= q[7] * see / 7.0f; if (F) { F[o * 4] += q[4] * f; F[o * 4 + 1] += q[5] * f; F[o * 4 + 2] += q[6] * f; float hx = dx / d, hy = dy / d * 0.8f + 0.35f, hz = dz / d + 0.5f, hn = sqrtf(hx * hx + hy * hy + hz * hz), sp = (nx * hx + ny * hy + nz * hz) / hn; if (sp > 0) { sp *= sp; sp *= sp; sp *= sp; F[o * 4 + 3] += f * sp; } } if (c <= 0) continue; f *= c; E[o * 3] += q[4] * f; E[o * 3 + 1] += q[5] * f; E[o * 3 + 2] += q[6] * f; }
    int open = 0, all = 0; for (int i = 0; i < rays; i++) { float a = i * 2.39996f, u = (i + 0.5f) / rays, r = sqrtf(1 - u * u), vx = cosf(a) * r, vy = sinf(a) * r, vz = u; float c = vx * nx + vy * ny + vz * nz; if (c < 0) { vx = -vx; vy = -vy; vz = -vz; } if (vz < -0.2f) continue; all++; int hit = 0; for (float t = 1.2f; t < 8.0f && !hit; t += 1.2f) if (rock(&m, px + vx * t, py + vy * t, pz + vz * t, high) || pz + vz * t < -0.5f) hit = 1; if (!hit) open++; } A[o] = all ? (float)open / all : 1; }
}

// ---- light in real space, but not yet turned into tones: how much comes to each place and from which way, with every shadow in its true shape. (How a stone takes it is the painter's business.)
void light4(int W, int H, const uint8_t *wall, int w, int h, float high, const float *X, const float *Y, const float *Z, const uint8_t *live, int lamps, const float *lamp /* x y z reach r g b power */, int things, const float *thing, int skip, float *E, float *V) {
  Map m = { W, H, wall }; static const float J[7][3] = { { 0, 0, 0 }, { 2.5f, 0, 0 }, { -2.5f, 0, 0 }, { 0, 2.5f, 0 }, { 0, -2.5f, 0 }, { 0, 0, 3 }, { 0, 0, -3 } };
  for (int o = 0; o < w * h; o++) { float r = 0, g = 0, b = 0, vx = 0, vy = 0, sum = 0; if (live[o]) { float px = X[o], py = Y[o], pz = Z[o];
      for (int k = 0; k < lamps; k++) { const float *q = lamp + k * 8; float dx = q[0] - px, dy = q[1] - py, dz = q[2] - pz, d = sqrtf(dx * dx + dy * dy), f = curve(d / (q[3] * T)); if (f <= 0) continue; int see = 0;
        for (int j = 0; j < 7; j++) { float ex = dx + J[j][0], ey = dy + J[j][1], ez = dz + J[j][2]; int n = (int)(d / 1.5f) + 1, hit = 0; for (int i = 1; i < n && !hit; i++) { float t = (float)i / n, x = px + ex * t, y = py + ey * t, z = pz + ez * t; if (rock(&m, x, y, z, high)) hit = 1; else for (int u = 0; u < things && !hit; u++) { if (u == skip) continue; const float *a = thing + u * 4; float ax = x - a[0], ay = (y - a[1]) * 1.4f; if (z < a[3] && ax * ax + ay * ay < a[2] * a[2]) hit = 1; } } if (!hit) see++; }
        if (!see) continue; f *= q[7] * see / 7.0f; r += q[4] * f; g += q[5] * f; b += q[6] * f; float lum = f * (0.3f * q[4] + 0.59f * q[5] + 0.11f * q[6]), e = d / (d + 14.0f); if (d > 0.01f) { vx += lum * dx / d * e; vy += lum * dy / d * e; } sum += lum; } }
    E[o * 3] = r; E[o * 3 + 1] = g; E[o * 3 + 2] = b; V[o * 2] = sum > 0 ? vx / sum : 0; V[o * 2 + 1] = sum > 0 ? vy / sum : 0; }
}
