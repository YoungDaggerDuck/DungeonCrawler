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
typedef struct { float pitch, jag, out0, out1, side0, side1, cleft, closed, ridge, cracks, ledge, hangs, cap, stones, clods, rubble, tall, stray, foot, big, brim; } Mass;
static float jagged(int i, int row, float v, float amp) { float q = v / 4.5f; int k = (int)floorf(q); float a = rr(i, row * 40 + k, 851, -amp, amp), b = rr(i, row * 40 + k + 1, 851, -amp, amp); return a + (b - a) * (q - k); }
static float cleft_at(const Mass *m, int i, int row, float v, int F) { return (i + rr(i, row, 852, -m->stray, m->stray)) * m->pitch + rr(i, row, 853, -0.16f, 0.16f) * (v - F * 0.5f) + jagged(i, row, v, m->jag); }
// gives 0 nothing, 1 rock, 2 its top (seen past the edge), 3 a cleft, 4 a stone in it
static int mass_front(const Mass *m, int row, float x0, float x1, int freeW, int freeE, int F, float px, float pv, float *z, float *gx, float *gy, int *id, float *tone) {
  *z = 0; *gx = *gy = 0; *id = 0; *tone = 0.5f;
  // stones and clods at its foot, on the floor before it
  { const float each = m->foot > 0 ? 12.0f : 8.0f; int q = (int)floorf(px / each); float bz = 0.15f; int hit = 0; for (int j = q - 1; j <= q + 1; j++) { if (u01(j, row, 861) > m->rubble * (m->foot > 0 ? 1.4f : 1.0f) || (m->foot > 0 && (j & 1) && u01(j - 1, row, 861) <= m->rubble * 1.4f && u01(j, row, 868) < 0.75f)) continue; float r = rr(j, row, 862, 1.6f, 3.4f) * m->big, mx = (j + rr(j, row, 863, 0.15f, 0.85f)) * each; if (mx < x0 + r * 0.5f || mx > x1 - r * 0.5f) continue; Stone s; hew(&s, mx, F - r * 0.55f + rr(j, row, 864, 0.2f, 2.0f), r, r * rr(j, row, 865, 0.70f, 0.92f), r * 0.9f, (int)(h32(j, row, 866) | 1u), 0.82f, 0.18f);
      float a, b, zz = stands(&s, px, pv, &a, &b); if (zz > bz) { bz = zz; hit = 1; *gx = a; *gy = b; *id = s.id; *tone = s.tone; } } if (hit) { *id &= 0x0fffffff; if (m->foot > 0) { *id |= 1 << 28; float st = sqrtf(*gx * *gx + *gy * *gy); if (st > 0.45f) { float an = floorf(atan2f(*gy, *gx) / 0.7853982f + 0.5f) * 0.7853982f; *gx = cosf(an) * 0.85f; *gy = sinf(an); *gy *= *gy > 0 ? 0.55f : 0.95f; } else { *gx = 0; *gy = -0.10f; } } *z = m->out1 + bz; return m->stones > 0 ? (u01(*id, 3, 867) < (m->foot > 0 ? 0.3f : 0.5f) ? 4 : 1) : 1; } }
  if (pv > F) return 0;
  int c = (int)floorf(px / m->pitch), i = c - 2; float a = 0, b = 0;
  for (; i <= c + 2; i++) { a = cleft_at(m, i, row, pv, F); b = cleft_at(m, i + 1, row, pv, F); if (px >= a && px < b) break; }
  if (m->foot > 0) { float p = a < x0 ? x0 : a, q = b > x1 ? x1 : b, l = px - p, r = q - px, e = l < r ? l : r, deep = rr(i, row, 2061, -m->foot, m->foot * 0.5f) + 0.7f * (vn(px / 3.0f, row * 3.0f, 2062) - 0.5f) * 2; if (e < 1.0f) deep -= 2.4f; else if (e < 2.0f) deep -= 1.2f; else if (e < 3.0f) deep -= 0.5f; if (pv > F + deep) return 0; }
  int lone = x1 - x0 < 20; if (lone) { a = x0 - 1; b = x1 + 1; i = (int)floorf((x0 + x1) * 0.5f / m->pitch); } int endW = 0, endE = 0; if (a < x0) { a = x0; endW = freeW; } if (b > x1) { b = x1; endE = freeE; }
  float am = (i + rr(i, row, 852, -m->stray, m->stray)) * m->pitch, bm = (i + 1 + rr(i + 1, row, 852, -m->stray, m->stray)) * m->pitch; if (lone) { am = x0; bm = x1; } if (am < x0) am = x0; if (bm > x1) bm = x1; float wide = bm - am, mid = (am + bm) / 2; if (wide < 1) wide = 1;
  // its top: each block's own height, a little aslant
  float top = rr(i, row, 871, -m->tall, m->tall * 0.45f) + rr(i, row, 872, -0.14f, 0.14f) * (px - mid); if (wide < 5) top += 1.2f; if (m->brim > 0) top += m->brim * (vn(px / 3.2f, row * 5.0f, 2091) - 0.5f) * 2 + (px - am < 2.0f || bm - px < 2.0f ? 0.6f : 0.0f); { float e = (endW ? px - x0 : 99), g = (endE ? x1 - px : 99); if (g < e) e = g; if (e < 2.5f) top += (2.5f - e) * 0.9f; }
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

// Stones as somebody would draw them: few, large and round, each a flat face with an edge that turns away all round it, and thin joints between. Points scattered as stones are laid, each stone what lies nearest its own, no larger than itself.
typedef struct { float wide, high, stray, a, b, round, edge, joint, tone, upright, tall, crack, cap, pebbles, drip, foot; } Pill;
typedef struct { float x, y, a, b, r; int id; } Peb;
static float rbox(float dx, float dy, float a, float b, float r) { float qx = fabsf(dx) - (a - r), qy = fabsf(dy) - (b - r), ox = qx > 0 ? qx : 0, oy = qy > 0 ? qy : 0, in = qx > qy ? qx : qy; if (in > 0) in = 0; return r - (sqrtf(ox * ox + oy * oy) + in); }
static int pebs(const Pill *m, int row, float x0, float x1, int F, float px, Peb *out) {
  int n = 0, rows = (int)(F / m->high + 0.5f); if (rows < 1) rows = 1; float hh = (float)F / rows; int c = (int)floorf(px / m->wide);
  for (int k = 0; k < rows; k++) for (int j = c - 2; j <= c + 2; j++) { int id = (int)((h32(j, row * 16 + k, 1301) | 1u) & 0x0fffffff); float x = (j + 0.5f + (k & 1 ? 0.5f : 0) + rr(id, 0, 1302, -m->stray, m->stray)) * m->wide, y = (k + 0.5f) * hh + rr(id, 0, 1303, -m->stray, m->stray) * hh * 0.7f, a = m->wide * m->a * rr(id, 0, 1304, 0.86f, 1.12f), b = hh * m->b * rr(id, 0, 1305, 0.88f, 1.12f);
      if (k == 0 && rows > 1 && u01(id, 0, 1306) < m->upright) { y = F * 0.5f; b = F * 0.52f; a *= 0.86f; }
      if (m->drip > 0) { float len = rr(id, 0, 1307, 1 - m->drip, 1.05f) * F; y = len * 0.5f - 1.0f; b = len * 0.5f + 1.0f; a = m->wide * m->a * rr(id, 0, 1304, 0.80f, 1.25f); }
      if (k == 0) { float up = rr(id, 0, 1308, -m->tall * 0.35f, m->tall); y -= up * 0.5f; b += up * 0.5f; }
      if (x < x0 + 2 || x > x1 - 2) continue; if (x - a < x0) { float l = x0, r = x + a; x = (l + r) / 2; a = (r - l) / 2; } if (x + a > x1) { float r = x1, l = x - a; x = (l + r) / 2; a = (r - l) / 2; }
      out[n].x = x; out[n].y = y; out[n].a = a; out[n].b = b; out[n].r = m->round < a ? (m->round < b ? m->round : b) : a; out[n].id = id; n++; }
  if (m->foot > 0) { float w = m->wide * 1.5f; int d = (int)floorf(px / w); for (int j = d - 2; j <= d + 2; j++) { int id = (int)((h32(j, row, 1311) | 1u) & 0x0fffffff); if (u01(id, 0, 1312) > m->foot) continue; float a = w * rr(id, 0, 1313, 0.34f, 0.56f), b = rr(id, 0, 1314, 2.6f, 4.8f), x = (j + 0.5f + rr(id, 0, 1315, -0.25f, 0.25f)) * w; if (x - a < x0 || x + a > x1) continue; out[n].x = x; out[n].y = F - b * 0.55f; out[n].a = a; out[n].b = b; out[n].r = b < a ? b : a; out[n].id = -id; n++; } }
  return n; }
static float pill_in(const Peb *q, int n, float px, float pv, int *who, float joint) { // how far inside its stone a place lies
  float best = -99; int w = -1; for (int k = 0; k < n; k++) { float d = rbox(px - q[k].x, pv - q[k].y, q[k].a, q[k].b, q[k].r) + (q[k].id < 0 ? 6 : 0); if (d > best && (q[k].id > 0 || d > 6)) { best = d; w = k; } } *who = w; if (w < 0) return -1; if (q[w].id < 0) best -= 6;
  if (q[w].id > 0) for (int k = 0; k < n; k++) { if (k == w) continue; float d = rbox(px - q[k].x, pv - q[k].y, q[k].a, q[k].b, q[k].r); if (q[k].id < 0) { if (d > -1.2f) best = best < -d - joint * 0.5f ? best : -d - joint * 0.5f; continue; } float e = (rbox(px - q[w].x, pv - q[w].y, q[w].a, q[w].b, q[w].r) - d) * 0.5f - joint * 0.5f; if (e < best) best = e; }
  return best; }
static int pill_front(const Pill *m, int row, float x0, float x1, int freeW, int freeE, int F, float px, float pv, float *z, float *gx, float *gy, int *id, float *tone) {
  Peb q[24]; int n = pebs(m, row, x0, x1, F, px, q), w, w2; *z = 0; *gx = *gy = 0; *id = 1; *tone = 0.5f; float d = pill_in(q, n, px, pv, &w, m->joint); if (pv > F) return 0; if (w < 0 || d <= 0) { if (pv < 0) return 0; return pv < F ? 3 : 0; }
  *id = abs(q[w].id); *tone = 0.5f + (u01(*id, 0, 1321) - 0.5f) * m->tone; *z = 2.0f + (d < m->edge ? d : m->edge);
  if (d < m->edge) { float e = 0.6f, gX = pill_in(q, n, px + e, pv, &w2, m->joint) - pill_in(q, n, px - e, pv, &w2, m->joint), gY = pill_in(q, n, px, pv + e, &w2, m->joint) - pill_in(q, n, px, pv - e, &w2, m->joint), an = floorf(atan2f(-gY, -gX) / 0.7853982f + 0.5f) * 0.7853982f, st = d < m->edge * 0.5f ? 1.15f : 0.55f; *gx = cosf(an) * st; *gy = sinf(an) * st; }
  else if (m->crack > 0 && u01(*id, 0, 1322) < m->crack && q[w].id > 0) { float t = rr(*id, 0, 1323, 0, 6.28f), cx = q[w].x + rr(*id, 0, 1324, -0.3f, 0.3f) * q[w].a, cy = q[w].y + rr(*id, 0, 1325, -0.3f, 0.3f) * q[w].b, u = (px - cx) * cosf(t) + (pv - cy) * sinf(t), v = -(px - cx) * sinf(t) + (pv - cy) * cosf(t); if (u > 0 && u < 5.5f && fabsf(v - 0.8f * sinf(u * 0.9f)) < 0.55f) { *z = 1.5f; return 3; } }
  if (m->pebbles > 0) { int c = (int)floorf(px / 11.0f); for (int j = c - 1; j <= c + 1; j++) for (int k = 0; k < 2; k++) { if (u01(j, row * 2 + k, 1331) > m->pebbles) continue; float r = rr(j, row * 2 + k, 1332, 1.6f, 2.9f), x = (j + rr(j, row * 2 + k, 1333, 0.15f, 0.85f)) * 11.0f, y = rr(j, row * 2 + k, 1334, 4.0f, F - 3.0f); if (x < x0 + r || x > x1 - r) continue; float dd = rbox(px - x, pv - y, r, r * 0.82f, r * 0.8f); if (dd <= 0) continue; *id = (int)((h32(j, row * 2 + k, 1335) | 1u) & 0x0fffffff); *z += 1.6f + dd; if (dd < 1.05f) { float an = floorf(atan2f((pv - y) / 0.82f, px - x) / 0.7853982f + 0.5f) * 0.7853982f; *gx = cosf(an) * 1.0f; *gy = sinf(an) * 1.0f; } else { *gx = *gy = 0; } *tone = u01(*id, 0, 1336); return 4; } }
  return 1; }

// Rock that has broken into blocks, in as few and as flat pieces as say it: a block has a side turned one way, a face, a side turned the other way; some are broken across, and what is below stands out; some have lost a corner. Each block has its own height and its own depth in the ground.
typedef struct { float pitch, stray, lean, jag, cleft, shut, side0, side1, turn, cracks, ledge, chips, tall, foot, boulders, big0, big1, crust, stones, bank, soft; } Block;
static float kink(int i, int row, float v, float amp) { float q = (v + 3.0f) / 8.0f; int k = (int)floorf(q); float a = rr(i, row * 40 + k, 2051, -amp, amp), b = rr(i, row * 40 + k + 1, 2051, -amp, amp); return a + (b - a) * (q - k); }
static float edge_at(const Block *m, int i, int row, float v, int F) { return (i + rr(i, row, 2052, -m->stray, m->stray)) * m->pitch + rr(i, row, 2053, -m->lean, m->lean) * (v - F * 0.5f) + kink(i, row, v, m->jag); }
// how deep the foot of a wall reaches at a place along it: a block's own, and round at its corners
static float base_at(const Block *m, int row, float x0, float x1, int freeW, int freeE, int F, float px, int *who) {
  int c = (int)floorf(px / m->pitch), i = c - 2; float a = 0, b = 0; for (; i <= c + 2; i++) { a = edge_at(m, i, row, F - 1.0f, F); b = edge_at(m, i + 1, row, F - 1.0f, F); if (px >= a && px < b) break; }
  if (x1 - x0 < 20) { a = x0; b = x1; i = (int)floorf((x0 + x1) * 0.5f / m->pitch); } if (a < x0) a = x0; if (b > x1) b = x1; *who = i; float deep = rr(i, row, 2061, -m->foot, m->foot * 0.6f), l = px - a, r = b - px, e = l < r ? l : r; if (e < 1.0f) deep -= 1.6f; else if (e < 2.0f) deep -= 0.7f; (void)freeW; (void)freeE; return F + deep; }
static int block_front(const Block *m, int row, float x0, float x1, int freeW, int freeE, int F, float px, float pv, float *z, float *gx, float *gy, int *id, float *tone) {
  *z = 0; *gx = *gy = 0; *id = 0; *tone = 0.5f;
  // stones half sunk in the ground before it
  if (m->boulders > 0) { int q = (int)floorf(px / 11.0f); float bz = 0.12f; int hit = 0; for (int j = q - 1; j <= q + 1; j++) { if (u01(j, row, 2161) > m->boulders) continue; float r = rr(j, row, 2162, m->big0, m->big1), mx = (j + rr(j, row, 2163, 0.15f, 0.85f)) * 11.0f; if (mx < x0 + r * 0.6f || mx > x1 - r * 0.6f) continue; Stone s; float low = F + rr(j, row, 2164, 0.8f, 2.6f), hy = r * rr(j, row, 2165, 0.72f, 0.95f); hew(&s, mx, low - hy * 0.72f, r, hy, r * 0.8f, (int)((h32(j, row, 2166) | 1u) & 0x0fffffff), 0.84f, 0.06f); if (pv > low) continue;
      float a, b, zz = stands(&s, px, pv, &a, &b); if (zz > bz) { bz = zz; hit = 1; float st = sqrtf(a * a + b * b); if (st > 0.3f) { float an = floorf(atan2f(b, a) / 0.7853982f + 0.5f) * 0.7853982f; a = cosf(an) * 0.95f; b = sinf(an) * 0.95f; } else a = b = 0; *gx = a; *gy = b; *id = s.id; *tone = s.tone; } } if (hit) { *z = 6 + bz; return m->stones > 0 ? 4 : 1; } }
  // loose stuff of the ground that lies against it
  if (m->bank > 0) { int q = (int)floorf(px / 13.0f); for (int j = q - 1; j <= q + 1; j++) { if (u01(j, row, 2171) > m->bank) continue; float half = rr(j, row, 2172, 4.0f, 8.5f), mx = (j + rr(j, row, 2173, 0.2f, 0.8f)) * 13.0f, high = rr(j, row, 2174, 2.0f, 4.2f), d = (px - mx) / half; if (fabsf(d) >= 1) continue; float up = high * sqrtf(1 - d * d) + 0.8f * (vn(px / 2.3f, j * 5.0f, 2175) - 0.5f) * 2; if (pv >= F - up && pv < F + 1.6f * sqrtf(1 - d * d)) { *z = 5 + (pv - F + up) * 0.4f; *gy = pv - (F - up) < 1.2f ? -1.0f : -0.35f; *gx = d < -0.5f ? -0.5f : d > 0.5f ? 0.5f : 0; *id = (int)((h32(j, row, 2176) | 1u) & 0x0fffffff); *tone = u01(j, row, 2177); return 6; } } }
  int c = (int)floorf(px / m->pitch), i = c - 2; float a = 0, b = 0; for (; i <= c + 2; i++) { a = edge_at(m, i, row, pv, F); b = edge_at(m, i + 1, row, pv, F); if (px >= a && px < b) break; }
  int lone = x1 - x0 < 20; if (lone) { a = x0 - 1; b = x1 + 1; i = (int)floorf((x0 + x1) * 0.5f / m->pitch); } int endW = 0, endE = 0; if (a < x0) { a = x0; endW = freeW; } if (b > x1) { b = x1; endE = freeE; }
  float am = (i + rr(i, row, 2052, -m->stray, m->stray)) * m->pitch, bm = (i + 1 + rr(i + 1, row, 2052, -m->stray, m->stray)) * m->pitch; if (lone) { am = x0; bm = x1; } if (am < x0) am = x0; if (bm > x1) bm = x1; float wide = bm - am, mid = (am + bm) / 2; if (wide < 1) wide = 1;
  int who; float base = base_at(m, row, x0, x1, freeW, freeE, F, px, &who); if (pv > base) return 0;
  float top = rr(i, row, 2071, -m->tall, m->tall * 0.4f) + rr(i, row, 2072, -0.10f, 0.10f) * (px - mid); { float e = (endW ? px - x0 : 99), g = (endE ? x1 - px : 99); if (g < e) e = g; if (e < 2.5f) top += (2.5f - e) * 0.9f; }
  // clods along its top
  if (m->crust > 0) { int q = (int)floorf(px / 7.0f); float bz = 0.2f; int hit = 0; for (int j = q - 1; j <= q + 1; j++) { if (u01(j, row, 2081) > m->crust) continue; float mx = (j + rr(j, row, 2082, 0.25f, 0.75f)) * 7.0f; if (mx < x0 + 1 || mx > x1 - 1) continue; Stone s; hew(&s, mx, top + rr(j, row, 2083, -0.2f, 1.6f), rr(j, row, 2084, 3.0f, 4.8f), rr(j, row, 2085, 1.9f, 2.9f), 2.4f, (int)((h32(j, row, 2087) | 1u) & 0x0fffffff), 0.84f, 0.05f); float a1, b1, zz = stands(&s, px, pv, &a1, &b1); if (zz > bz) { bz = zz; hit = 1; float st = sqrtf(a1 * a1 + b1 * b1); if (st > 0.3f) { float an = floorf(atan2f(b1, a1) / 0.7853982f + 0.5f) * 0.7853982f; a1 = cosf(an) * 0.85f; b1 = sinf(an) * 0.85f; } else a1 = b1 = 0; *gx = a1; *gy = b1; *id = s.id; *tone = s.tone; } } if (hit) { *z = 5 + bz; return 1; } }
  *id = (int)((h32(i, row, 2075) | 1u) & 0x0fffffff); *tone = u01(i, row, 2076);
  if (pv < top) { float cap = 1.6f + rr(i, row, 2073, -0.4f, 0.8f); if (pv < top - cap) return 0; *gy = -3.2f; *z = 3; return 2; }
  float cw = m->cleft * rr(i, row, 2078, 0.7f, 1.2f), ce = m->cleft * rr(i + 1, row, 2078, 0.7f, 1.2f); int shutW = u01(i, row, 2079) < m->shut, shutE = u01(i + 1, row, 2079) < m->shut; if (lone) shutW = shutE = 1;
  float dl = px - a, dr = b - px; if (!endW && !shutW && dl < cw * 0.5f) return 3; if (!endE && !shutE && dr < ce * 0.5f) return 3;
  // broken across, once
  int piece = 0; float at = 99; if (u01(i, row, 2098) < m->cracks && wide > 6) { float y = rr(i, row, 2100, F * 0.34f, F * 0.62f) + rr(i, row, 2102, -0.28f, 0.28f) * (px - mid) + (px > mid + rr(i, row, 2103, -2.0f, 2.0f) ? rr(i, row, 2104, -1.4f, 1.4f) : 0); at = pv - y; if (at >= 0) { piece = 1; *id += 7; *tone = clampf(*tone + rr(i, row, 2106, -0.34f, 0.34f), 0, 0.999f); } }
  float wl = rr(i * 3 + piece, row, 2092, m->side0, m->side1) + rr(i * 3 + piece, row, 2094, -0.09f, 0.09f) * (pv - F * 0.5f), wr = rr(i * 3 + piece, row, 2093, m->side0, m->side1) + rr(i * 3 + piece, row, 2095, -0.09f, 0.09f) * (pv - F * 0.5f); if (endW) wl = 3.0f; if (endE) wr = 3.0f; if (wl > wide * 0.36f) wl = wide * 0.36f; if (wr > wide * 0.36f) wr = wide * 0.36f;
  float out = 3.2f + piece * 0.9f; *z = out; *gx = rr(i * 3 + piece, row, 2096, -0.10f, 0.10f); *gy = 0;
  if (dl < wl) { *gx = -m->turn * (endW ? 1.25f : 1.0f); *z = out - (wl - dl) * 0.7f; } else if (dr < wr) { *gx = m->turn * (endE ? 1.25f : 1.0f); *z = out - (wr - dr) * 0.7f; }
  // a corner that is off
  float ch = u01(i, row, 2110); if (!piece && ch < m->chips) { int west = u01(i, row, 2111) < 0.5f; float size = rr(i, row, 2112, 4.0f, 7.0f), e = (west ? px - am : bm - px) + (pv - top) * rr(i, row, 2113, 0.7f, 1.4f); if (e < size) { *gx = west ? -0.62f : 0.62f; *gy = -0.75f; *z = out - 0.6f; } }
  if (at >= 0 && at < m->ledge) { *gy = -1.25f; *gx *= 0.4f; } else if (at < 0 && at > -1.0f) { *z -= 1.4f; }
  if (pv - top < 1.1f) { *gy = -1.05f; *gx *= 0.5f; }
  if (*z < 0.35f) *z = 0.35f;
  if (m->stones > 0) { int q = (int)floorf(px / 15.0f); float bz = 0.25f; int hit = 0; for (int j = q - 1; j <= q + 1; j++) { if (u01(j, row, 2121) > m->stones) continue; float r = rr(j, row, 2122, 2.2f, 3.4f), mx = (j + rr(j, row, 2123, 0.1f, 0.9f)) * 15.0f; if (mx < x0 + r || mx > x1 - r) continue; Stone s; hew(&s, mx, rr(j, row, 2124, F * 0.28f, F * 0.72f), r, r * rr(j, row, 2125, 0.72f, 0.92f), r * 0.75f, (int)((h32(j, row, 2126) | 1u) & 0x0fffffff), 0.84f, 0.05f); float a1, b1, z3 = stands(&s, px, pv, &a1, &b1); if (z3 > bz) { bz = z3; hit = 1; float st = sqrtf(a1 * a1 + b1 * b1); if (st > 0.3f) { float an = floorf(atan2f(b1, a1) / 0.7853982f + 0.5f) * 0.7853982f; a1 = cosf(an) * 0.95f; b1 = sinf(an) * 0.95f; } else a1 = b1 = 0; *gx = a1; *gy = b1; *id = s.id; *tone = s.tone; } } if (hit) { *z = 4 + bz; return 4; } }
  return 1; }

// The game's own lumps (TerrainPainter.Faces.cs, Rock), number for number, on a front as high as F: a few large flat lumps with dark joints. What was painted light or dark in them faces that way now.
typedef struct { float up, down, side, tall, lip, wide, high, bevel, joint, stray, pebbles, clods, face; } Lumps;
static int lump_near(const Lumps *m, int row, int x0, int x1, float x, float y, float *out_d, float *cx, float *cy, uint32_t *hh, float *jx, float *jy) {
  const float lw = m->wide, lh = m->high; int salt = (int)h32(row, 0xFACE, 0x5EED); int r = (int)floorf(y / lh); float d1 = 1e9f, d2 = 1e9f, ax = 0, ay = 0, bx = 0, by = 0; uint32_t h1 = 0;
  for (int j = r - 1; j <= r + 1; j++) { float along = (j & 1) ? lw / 2 : 0; int col = (int)floorf((x - along) / lw); for (int i = col - 1; i <= col + 1; i++) { uint32_t h = h32(i, j, salt); float px = i * lw + along + lw / 2 + ((h & 0xFF) / 255.0f - 0.5f) * 2 * m->stray * lw, py = j * lh + lh / 2 + (((h >> 8) & 0xFF) / 255.0f - 0.5f) * 2 * m->stray * lh; if (px < x0 || px >= x1) continue; float dx = x - px, dy = y - py, d = dx * dx + dy * dy; if (d < d1) { d2 = d1; bx = ax; by = ay; d1 = d; ax = px; ay = py; h1 = h; } else if (d < d2) { d2 = d; bx = px; by = py; } } }
  if (d1 > 1e8f) { *out_d = 9; *cx = x; *cy = y; *hh = 7; *jx = *jy = 0; return 0; } float ex = bx - ax, ey = by - ay, ap = sqrtf(ex * ex + ey * ey); *out_d = d2 > 1e8f ? 99 : (d2 - d1) / (2 * ap); *cx = ax; *cy = ay; *hh = h1; *jx = ex / ap; *jy = ey / ap; return 1; }
static int lump_front(const Lumps *m, int row, float x0, float x1, int freeW, int freeE, int F, float px, float pv, float *z, float *gx, float *gy, int *id, float *tone) {
  float phase = u01(row, 0, 0xFA5E) * m->high, cx, cy; uint32_t h; float d, jx, jy; *z = 0; *gx = *gy = 0; *id = 1; *tone = 0.5f; if (pv >= F) return 0;
  lump_near(m, row, (int)x0, (int)x1, px, pv + phase, &d, &cx, &cy, &h, &jx, &jy); int own = (h >> 16) % 7; float t = own == 0 ? 0.17f : own >= 5 ? 0.83f : 0.5f;
  float up = rr((int)(h & 0xffff), row, 1402, -m->tall, m->tall * 0.4f) + (d < 2.5f ? (2.5f - d) * 0.6f : 0); { float e = freeW ? px - x0 : 99, g = freeE ? x1 - px : 99; if (g < e) e = g; if (e < 2.5f) up += (2.5f - e) * 0.9f; }
  if (m->clods > 0) { int q = (int)floorf(px / 5.5f); float bz = 0.2f; int hit = 0; for (int j = q - 1; j <= q + 1; j++) { if (u01(j, row, 881) > m->clods) continue; Stone s; float mx = (j + rr(j, row, 882, 0.25f, 0.75f)) * 5.5f; if (mx < x0 + 1 || mx > x1 - 1) continue; hew(&s, mx, rr(j, row, 883, -1.0f, 1.2f), rr(j, row, 884, 2.6f, 4.0f), rr(j, row, 885, 1.9f, 3.0f), 2.2f, (int)((h32(j, row, 887) | 1u) & 0x0fffffff), 0.86f, 0.05f); float a1, b1, zz = stands(&s, px, pv, &a1, &b1); if (zz > bz) { bz = zz; hit = 1; *gx = a1 * 0.7f; *gy = b1 * 0.7f; *id = s.id; *tone = s.tone; } } if (hit) { *z = 4 + bz; return 1; } }
  if (pv < up) return 0;
  if (m->pebbles > 0) { int c = (int)floorf(px / 12.0f); for (int j = c - 1; j <= c + 1; j++) for (int k = 0; k < 2; k++) { if (u01(j, row * 2 + k, 1331) > m->pebbles) continue; float r = rr(j, row * 2 + k, 1332, 1.7f, 3.0f), x = (j + rr(j, row * 2 + k, 1333, 0.15f, 0.85f)) * 12.0f, y = rr(j, row * 2 + k, 1334, 5.0f, F - 3.5f); if (x < x0 + r || x > x1 - r) continue; float dd = rbox(px - x, pv - y, r, r * 0.82f, r * 0.8f); if (dd <= 0) continue; *id = (int)((h32(j, row * 2 + k, 1335) | 1u) & 0x0fffffff); *z = 3.6f + dd; if (dd < 1.05f) { float an = floorf(atan2f((pv - y) / 0.82f, px - x) / 0.7853982f + 0.5f) * 0.7853982f; *gx = cosf(an) * 0.9f; *gy = sinf(an) * 0.9f; } else { *gx = *gy = 0; } *tone = u01(*id, 0, 1336); return 4; } }
  *id = (int)((h | 1u) & 0x0fffffff); *tone = t; *z = 2 + (d < 2 ? d : 2); if (d < m->joint) { *z = 0; return 3; }
  float across = px - cx, down = pv + phase - cy, half = -(m->wide + m->high) * 0.25f, s = across + 2 * down, s2 = -across + 2 * down;
  if (pv - up < 1.2f) { *gy = -m->lip; } else if (d < m->joint + m->bevel) { float an = floorf(atan2f(jy, jx) / 0.7853982f + 0.5f) * 0.7853982f; *gx = cosf(an) * m->face; *gy = sinf(an) * m->face; } else if (s < half) { *gx = -m->side; *gy = -m->up; } else if (s2 < half) { *gx = m->side; *gy = -m->up; } else if (down * 3 > m->high) { *gy = m->down; *gx = across > 3 ? 0.25f : across < -3 ? -0.25f : 0; }
  if (freeW && px - x0 < 2) { *gx = -1.0f; } if (freeE && x1 - px < 2) { *gx = 1.0f; } return 1; }

// ---- the map
typedef struct { int W, H; const uint8_t *wall; } Map;
static inline int at(const Map *m, int x, int y) { x = x < 0 ? 0 : x >= m->W ? m->W - 1 : x; y = y < 0 ? 0 : y >= m->H ? m->H - 1 : y; return m->wall[y * m->W + x]; }
static inline int faced(const Map *m, int x, int y) { return at(m, x, y) && !at(m, x, y + 1); }

enum { FLOOR = 0, FRONT = 1, TOP = 2, DARK = 3, CAP = 4 };
#include "kinds.c"
static int SLABS = 0; void slabs(int v) { SLABS = v; }
// Out: part, kind, z (how far out, or up), gx, gy, id, tone, v (row of the front), rim (how far in on a top). ys = screen rows from -M.
void shape(int W, int H, const uint8_t *wall, int M, int R, int F, const float *back /* silhouettes: how far inside, minus the setback */, const float *intop /* how far inside the top's own area */, const Front *fronts, const Mass *masses, const Clay *clays, const Bank *banks, const Pill *pills, const Lumps *lumps, const Block *blocks,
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
      else { int fw = !at(&m, x0 - 1, row), fe = !at(&m, x1 + 1, row); float zz; MATV = MAT ? MAT + o : 0; int st = 1, got = f->kind == 20 ? kind_front(k, &masses[k], row, e0, e1, fw, fe, F, x + 0.5f, v + 0.5f, &zz, &a, &b, &q, &tn) : f->kind == 8 ? block_front(&blocks[k], row, e0, e1, fw, fe, F, x + 0.5f, v + 0.5f, &zz, &a, &b, &q, &tn) : f->kind == 7 ? lump_front(&lumps[k], row, e0, e1, fw, fe, F, x + 0.5f, v + 0.5f, &zz, &a, &b, &q, &tn) : f->kind == 6 ? pill_front(&pills[k], row, e0, e1, fw, fe, F, x + 0.5f, v + 0.5f, &zz, &a, &b, &q, &tn) : f->kind == 5 ? bank_front(&banks[k], row, e0, e1, fw, fe, F, x + 0.5f, v + 0.5f, &zz, &a, &b, &q, &tn, &st) : f->kind == 4 ? clay_front(&clays[k], row, e0, e1, fw, fe, F, x + 0.5f, v + 0.5f, &zz, &a, &b, &q, &tn, &st) : mass_front(&masses[k], row, e0, e1, fw, fe, F, x + 0.5f, v + 0.5f, &zz, &a, &b, &q, &tn); if (got == 5) tn = 9; else if (st == 0) tn += 4;
        if (got && (back[o] > 0 || v > F - 3) && !(v >= F && got == 3)) { part[o] = FRONT; kind[o] = k; z[o] = got == 3 ? 0.0f : zz; gx[o] = a; gy[o] = b; id[o] = got == 4 ? -(q & 0x7fffffff) : q; tone[o] = tn; vrow[o] = v; if (got == 2) part[o] = CAP; if (got == 6) part[o] = 5; continue; }
        if ((f->kind == 8 || f->kind == 20 || (f->kind == 3 && masses[k].foot > 0)) && v > F - 6) continue;
        if (v >= 0 && v < F && back[o] > 0) { part[o] = FRONT; kind[o] = k; z[o] = 0; id[o] = 1; vrow[o] = v; continue; } }
    }
    if (back[o] <= 0 || at(&m, tx, ta) == 0) { if (back[o] <= 0 || tb == ta || !at(&m, tx, tb)) continue; }
    k = at(&m, tx, ta); if (!k) k = at(&m, tx, tb); if (!k) { for (int d = 1; d < 3 && !k; d++) { k = at(&m, fdiv(x + d * 3, T), ta); if (!k) k = at(&m, fdiv(x - d * 3, T), ta); } if (!k) k = 1; }
    part[o] = TOP; kind[o] = k;
    // Its worn edge: it turns down toward the side it shows, a stone at a time, each a little broader or less; then the dark.
    float in = intop[o]; float ex = 0, ey = 0; { int xl = x > 0 ? o - 1 : o, xr = x < w - 1 ? o + 1 : o, yu = sy > 0 ? o - w : o, yd = sy < h - 1 ? o + w : o; ex = -(intop[xr] - intop[xl]); ey = -(intop[yd] - intop[yu]); float n = sqrtf(ex * ex + ey * ey) + 1e-4f; ex /= n; ey /= n; }
    float along = fabsf(ex) > fabsf(ey) ? (float)y : (float)x; int side = fabsf(ex) > fabsf(ey) ? (ex > 0 ? 1 : 2) : (ey > 0 ? 3 : 4);
    int c = (int)floorf(along / 12.0f), best = c; float bd = 99, bd2 = 99; for (int j = c - 1; j <= c + 1; j++) { float q = (j + 0.5f + rr(j, side, 911, -0.34f, 0.34f)) * 12.0f, d = fabsf(along - q); if (d < bd) { bd2 = bd; bd = d; best = j; } else if (d < bd2) bd2 = d; }
    float deep = rimDeep + rr(best, side, 912, -0.7f, 0.7f) + 1.5f * (vn(x / 4.0f, y / 4.0f, 917) - 0.5f) * 2, joint = 9;
    if (SLABS) { joint = (bd2 - bd) * 0.5f; deep = rimDeep + rr(best, side, 912, -0.9f, 0.45f) + 0.5f * (vn(x / 4.0f, y / 4.0f, 917) - 0.5f) * 2 - (joint < 1 ? 1 : 0); if (in < 1.3f) joint = 9; else if (joint < 0.6f) joint = 0; else joint = 9; }
    if (in > deep) { part[o] = DARK; continue; }
    float slope = in < 1.3f ? 1.9f : SLABS ? 0.0f : in < 2.6f ? 0.75f : 0.10f; gx[o] = ex * slope + rr(best, side, 913, -0.15f, 0.15f); gy[o] = ey * slope + rr(best, side, 914, -0.15f, 0.15f); z[o] = joint < 0.9f ? 0.2f : 1.5f - 0.2f * in; id[o] = (int)((h32(best, side, 915) | 1u) & 0x01ffffff); tone[o] = u01(best, side, 916);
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
// Ore that is in the rock: hollows in its front in which the metal sits, deeper than the stone round it. Drawn by hand, a letter to a pixel, and each letter says which way that pixel faces, so that light from any side shows it as a hollow:
//   k the dark under the stone's upper edge   < > the hollow's sides, which are stone and look into it   _ the stone's lower edge, in the light   s a splinter of stone across it
//   1 metal in the shade of the edge   2 metal   3 a grain that is lighter   4 metal that looks up into the light   5 the brightest of it   g green, in the corners of the hollow
static const char *const pockets[] = {
  // large
  "..kkkk...|.k1221kk.|k1233s21k|<2334s22>|<2345s33>|.g244_34>|..___.__.",
  "......kkk|...kkk12>|.kk12233>|k1223s33>|<2s3345>.|<344.4g..|.___.__..",
  "kkk......|<12kkk...|<2332s1k.|.<3s3322k|..<33s45>|...g4344>|....____.",
  "..kkkk..|.k1222k.|.<23s21k|<s23332>|<33s345>|<344g44>|.___.__.",
  ".kkkk....|k1221k.k.|<233>k12k|<34>k1233>|.__.<2345>|....g444.|.....___.",
  "...kkkk.|.kk1221k|k122s33>|<2s3345>|<334s4>.|.g4.__..|..__....",
  // middling
  ".kkk..|k1221k|<2332>|.3543>|.____.", "..kkk.|.k122k|<2s33>|<3s45>|.___g.", ".kkkk.|k1221k|<23s2>|<45s3>|.__.__", "...kk|.kk2>|k123>|<34g.|.__..", "kk...|<2kk.|<332k|.g45>|..__.", "kkk.|<12k|<23>|<s4>|<34>|.__.",
  // small
  ".kk.|k12k|<34>|.__.", ".kkk|k123|<345|.___", "kk.|23>|__.", ".kk|k2>|<4>|.__", ".kk.|<2k.|.<3>|..__",
  // over the brim: its first row on the top, its second the edge itself
  ".2332.|<4554>|k1222k|.k12k.", ".32...|<454>.|k122k.|.k2k..", ".23.32.|<45s44>|k12s21k|.k2.kk.", ".223.|<454>|k12k.|.k3k.|..__." };
static const int pocketFrom[5] = { 0, 6, 12, 17, 21 };
void lodged(int W, int H, const uint8_t *wall, const uint8_t *ore, int M, int R, int F, const float *intop, float much, uint8_t *part, uint8_t *kind, float *z, float *gx, float *gy, int32_t *id, float *tone, float *vrow) {
  Map m = { W, H, wall }; int w = W * T, h = H * T + M; static const int size[6] = { 3, 0, 1, 1, 2, 2 }; static const float share[6] = { 0.50f, 1.0f, 1.0f, 0.55f, 0.50f, 0.30f };
  for (int ty = 0; ty < H; ty++) for (int tx = 0; tx < W; tx++) { if (!ore[ty * W + tx]) continue; int k = at(&m, tx, ty);
    if (faced(&m, tx, ty)) { int y0 = (ty + 1) * T - F + M, bx[8], by[8], bw[8], bh[8], have = 0;
      for (int j = 0; j < 6; j++) { if (u01(tx * 8 + j, ty, 2300) > much * share[j]) continue; int q = size[j], n = pocketFrom[q + 1] - pocketFrom[q]; const char *art = pockets[pocketFrom[q] + (int)(n * u01(tx * 8 + j, ty, 2301))]; int flip = u01(tx * 8 + j, ty, 2302) < 0.5f, wide = 0, high = 1; { int c = 0; for (const char *p = art; *p; p++) { if (*p == '|') { high++; c = 0; } else if (++c > wide) wide = c; } }
        float best = -1e9f; int at_x = 0, at_y = 0; for (int e = 0; e < 70; e++) { int x = tx * T + (int)((T - wide + 1) * u01(tx * 8 + j, ty * 64 + e, 2303)), y = 2 + (int)((F - 4 - high - 2 + 1) * u01(tx * 8 + j, ty * 64 + e, 2304)); if (q == 3) { y = -1; int top = 9; for (int v = -4; v < 5; v++) { int o = (v + y0) * w + x + wide / 2; if (part[o] == FRONT) { top = v; break; } } if (top > 4) continue; y = top - 1; } float score = 0; int bad = 0; for (int i = 0; i < have; i++) if (x < bx[i] + bw[i] + 1 && x + wide + 1 > bx[i] && y < by[i] + bh[i] && y + high > by[i]) bad = 1; if (bad) continue;
          for (int v = 0; v < high; v++) for (int u = 0; u < wide; u++) { int o = (y + v + y0) * w + x + u; if (part[o] != FRONT || (id[o] > 0 && (id[o] & (1 << 28)) && id[o] < (1 << 29))) score -= 3; else if (z[o] < 0.4f) score -= q == 3 ? 0.8f : 0.45f; } score -= 0.5f * (fabsf(x + wide * 0.5f - tx * T - 8) * (q == 0 ? 1.0f : 0.25f) + (q == 3 ? 0 : fabsf(y + high * 0.5f - F * 0.46f) * (q == 0 ? 0.6f : 0.15f))); if (score > best) { best = score; at_x = x; at_y = y; } } if (best < (q == 0 ? -40 : -20)) continue;
        bx[have] = at_x; by[have] = at_y; bw[have] = wide; bh[have] = high; have++; int u = 0, v = 0; for (const char *p = art; *p; p++) { if (*p == '|') { v++; u = 0; continue; } char c = *p; int x = at_x + (flip ? wide - 1 - u : u), y = at_y + v; u++; if (c == '.') continue; int o = (y + y0) * w + x; if (x < 0 || x >= w || part[o] == FLOOR || (part[o] != FRONT && q != 3)) continue; if (q == 3 && v == 0) { if (c < '1' || c > '5') continue; part[o] = TOP; kind[o] = k; z[o] = 1.2f; gx[o] = 0; gy[o] = 0; tone[o] = 0.5f; id[o] = (1 << 30) | (c == '3' ? 4 : 0); continue; } if (flip) c = c == '<' ? '>' : c == '>' ? '<' : c; if (id[o] > 0 && (id[o] & (1 << 28)) && id[o] < (1 << 29)) continue; vrow[o] = y;
          if (c == 'k') { z[o] = 0; id[o] = 1; } else if (c == '<') { gx[o] = 1.0f; gy[o] = 0.1f; z[o] = 2.2f; id[o] = 5; } else if (c == '>') { gx[o] = -1.0f; gy[o] = 0.1f; z[o] = 2.2f; id[o] = 5; } else if (c == '_') { gx[o] = 0; gy[o] = -1.2f; z[o] = 3.0f; id[o] = 5; } else if (c == 's') { gx[o] = 0; gy[o] = -0.3f; z[o] = 3.2f; id[o] = 5; }
          else { part[o] = FRONT; kind[o] = k; z[o] = 2.0f; gx[o] = 0; gy[o] = c == '1' ? 0.95f : c == '4' || c == '5' ? -0.75f : c == '3' ? -0.05f : 0.05f; tone[o] = 0.5f; id[o] = (1 << 30) | (c == 'g' ? 1 : 0) | (c == '1' ? 2 : 0) | (c == '3' ? 4 : 0) | (c == '5' ? 8 : 0) | (c == '4' ? 16 : 0); } } } }
    // in the worn edge of its top: flat pieces, level with the stone
    for (int j = 0; j < (faced(&m, tx, ty) ? 3 : 6); j++) { int sid = (int)((h32(tx * 16 + j, ty, 2250) | 1u) & 0x0fffffff); float a = rr(sid, 0, 2251, 1.2f, 2.3f), b = a * rr(sid, 0, 2252, 0.55f, 0.8f), cx = tx * T + rr(sid, 0, 2253, 2.0f, 14.0f), cy = ty * T - R + rr(sid, 0, 2254, 1.0f, faced(&m, tx, ty) ? T - F + R - 1.0f : T - 1.0f); int o0 = ((int)cy + M) * w + (int)cx; if (o0 < 0 || o0 >= w * h || part[o0] == FLOOR) continue; float in0 = intop[o0]; if (in0 < 0.8f || in0 > 3.6f || u01(sid, 0, 2255) > much * 0.7f) continue;
      for (int y = (int)(cy - b - 1); y <= (int)(cy + b + 1); y++) for (int x = (int)(cx - a - 1); x <= (int)(cx + a + 1); x++) { int sy = y + M; if (x < 0 || x >= w || sy < 0 || sy >= h) continue; int o = sy * w + x; if (part[o] != TOP) continue; float dx = (x + 0.5f - cx) / a, dy = (y + 0.5f - cy) / b; if (dx * dx + dy * dy > 1.0f || intop[o] < 0.9f || intop[o] > 3.4f) continue; part[o] = TOP; kind[o] = k; z[o] = 1.2f; gx[o] = 0; gy[o] = dy < -0.2f ? 0.5f : -0.2f; tone[o] = u01(sid, 0, 2256); id[o] = (1 << 30) | (dy < -0.35f ? 2 : 0); } }
  }
}
// The same ore, and it follows the rock: tall pieces run down a groove between two blocks, bent as that is bent; flat ones lie along a break across a block; small ones sit in what is left of the grooves; and one lies in a face now and then.
static const char *const tall_[] = {
  ".kkk.|k12k.|<12k.|<23s>|k2s3>|<333>|.<34>|.<45>|..g_.", "..kk.|.k12k|.<23>|<233>|<3s3>|<34k.|<45>.|._g..", ".kk..|k12k.|<232>|<s33>|.<34>|.<43>|.<5g.|..__.",   // long
  ".kk.|k12k|<23>|<s3>|<45>|.__.", ".kk.|k12>|<33>|<34>|k5g.|.__.", ".kk.|<12k|<23>|.<4>|.<5>|..g.",                                                          // middling
  "kk.|<2>|<4>|.__", ".kk|<1>|<3>|<5>|._.", ".k.|<2>|<3>|_g." };                                                                                             // small
static const char *const flat_[] = {
  "..kkkk...|.k1221kk.|k1233s21k|<2334s22>|<2345s33>|.g244_34>|..___.__.", "......kkk|...kkk12>|.kk12233>|k1223s33>|<2s3345>.|<344.4g..|.___.__..", "kkk......|<12kkk...|<2332s1k.|.<3s3322k|..<33s45>|...g4344>|....____.", "...kkkk.|.kk1221k|k122s33>|<2s3345>|<334s4>.|.g4.__..|..__....",
  "..kkk..|kk122kk|<23s32>|.<345g.|..___..", ".kkk...|k122kkk|<33s22>|.g<453>|...___.", "...kkk.|kkk221k|<22s33>|<354>g.|.___...",
  ".kkk|k123|<345|.___", "kkk.|<23k|.45>|.__." };
static int art_size(const char *p, int *high) { int c = 0, wide = 0; *high = 1; for (; *p; p++) { if (*p == '|') { (*high)++; c = 0; } else if (++c > wide) wide = c; } return wide; }
static void letter(char c, int o, int k, int y, uint8_t *part, uint8_t *kind, float *z, float *gx, float *gy, int32_t *id, float *tone, float *vrow) {
  vrow[o] = y; if (c == 'k') { z[o] = 0; id[o] = 1; gx[o] = gy[o] = 0; } else if (c == '<' || c == '>') { gx[o] = c == '<' ? 1.0f : -1.0f; gy[o] = 0.1f; z[o] = 2.2f; id[o] = 5; } else if (c == '_') { gx[o] = 0; gy[o] = -1.2f; z[o] = 3.0f; id[o] = 5; } else if (c == 's') { gx[o] = 0; gy[o] = -0.3f; z[o] = 3.2f; id[o] = 5; }
  else { part[o] = FRONT; kind[o] = k; z[o] = 2.0f; gx[o] = 0; gy[o] = c == '1' ? 0.95f : c == '4' || c == '5' ? -0.75f : c == '3' ? -0.05f : 0.05f; tone[o] = 0.5f; id[o] = (1 << 30) | (c == 'g' ? 1 : 0) | (c == '1' ? 2 : 0) | (c == '3' ? 4 : 0) | (c == '5' ? 8 : 0) | (c == '4' ? 16 : 0); } }
static float break_at(const Mass *m, int i, int row, float px, int F) { // the first break across a block, or -1
  if (u01(i, row, 898) >= m->cracks) return -1; int n = u01(i, row, 899) < m->cracks * 0.55f && F > 15 ? 2 : 1; float am = (i + rr(i, row, 852, -m->stray, m->stray)) * m->pitch, bm = (i + 1 + rr(i + 1, row, 852, -m->stray, m->stray)) * m->pitch, mid = (am + bm) / 2; float y = n == 1 ? rr(i, row, 900, F * 0.28f, F * 0.74f) : rr(i, row, 901, F * 0.55f, F * 0.80f); int k = n - 1; return y + rr(i, row, 902 + k, -0.32f, 0.32f) * (px - mid) + 0.7f * (vn(px / 2.6f, i * 3.0f + k, 904) - 0.5f) * 2; }
void grooved(int W, int H, const uint8_t *wall, const uint8_t *ore, int M, int R, int F, const float *intop, const Mass *masses, float much, uint8_t *part, uint8_t *kind, float *z, float *gx, float *gy, int32_t *id, float *tone, float *vrow) {
  Map mp = { W, H, wall }; int w = W * T, h = H * T + M; uint8_t *taken = calloc(w * h, 1);
  for (int ty = 0; ty < H; ty++) for (int tx = 0; tx < W; tx++) { if (!ore[ty * W + tx]) continue; int k = at(&mp, tx, ty); const Mass *m = &masses[k];
    if (faced(&mp, tx, ty)) { int y0 = (ty + 1) * T - F + M, i0 = (int)floorf(tx * T / m->pitch) - 1, have = 0;
      // where grooves run through the tile, by how near its middle
      int gi[4], gn = 0; for (int i = i0; i <= i0 + 4 && gn < 4; i++) { float x = cleft_at(m, i, ty, F * 0.5f, F); if (x > tx * T + 1.5f && x < tx * T + T - 1.5f) gi[gn++] = i; }
      for (int j = 0; j < 9; j++) { // 0 long in a groove, 1 middling in the next or the same, 2 along a break or in a face, 3 middling, 4.. small ones in the grooves
        float chance = j == 0 ? 1 : j == 1 ? 0.85f : j == 2 ? 0.75f : j == 3 ? 0.35f : 0.42f; if (u01(tx * 16 + j, ty, 2400) > chance * much) continue;
        int up = gn > 0 && j != 2, size = j == 0 ? 0 : j == 1 || j == 3 ? 1 : 2; const char *art; int flip = u01(tx * 16 + j, ty, 2402) < 0.5f, wide, high;
        if (up) art = tall_[size * 3 + (int)(2.999f * u01(tx * 16 + j, ty, 2401))]; else art = size == 0 || j == 2 ? flat_[u01(tx * 16 + j, ty, 2405) < 0.5f ? (int)(3.999f * u01(tx * 16 + j, ty, 2401)) : 4 + (int)(2.999f * u01(tx * 16 + j, ty, 2401))] : flat_[(size == 1 ? 4 : 7) + (int)((size == 1 ? 2.999f : 1.999f) * u01(tx * 16 + j, ty, 2401))];
        wide = art_size(art, &high); if (flip && !up) flip = 1;
        float best = -1e9f; int bx = 0, by = 0, bi = -1; for (int e = 0; e < 60; e++) { int y = 1 + (int)((F - 3 - high) * u01(tx * 16 + j, ty * 64 + e, 2404)), i = up ? gi[(int)(gn * 0.999f * u01(tx * 16 + j, ty * 64 + e, 2406))] : i0 + (int)(3.999f * u01(tx * 16 + j, ty * 64 + e, 2406)), x; float score = 0;
          if (up) { x = (int)roundf(cleft_at(m, i, ty, y + high * 0.5f, F) - wide * 0.5f); score -= fabsf(x + wide * 0.5f - tx * T - 8) * (size == 0 ? 0.8f : 0.3f); } else { x = tx * T + (int)((T - wide + 1) * u01(tx * 16 + j, ty * 64 + e, 2403)); float mid = x + wide * 0.5f, br = -1; for (int q = i0; q <= i0 + 4; q++) if (cleft_at(m, q, ty, y, F) <= mid && cleft_at(m, q + 1, ty, y, F) > mid) { i = q; br = break_at(m, q, ty, mid, F); } if (br >= 0) score += 6 - 3 * fabsf(y + high * 0.42f - br); else i = -1; }
          if (x < tx * T || x + wide > tx * T + T) { if (x < tx * T - 1 || x + wide > tx * T + T + 1) continue; score -= 2; } int bad = 0;
          int u = 0, v = 0; for (const char *p = art; *p; p++) { if (*p == '|') { v++; u = 0; continue; } int xx = x + (flip ? wide - 1 - u : u), o = (y + v + y0) * w + xx; char c = *p; u++; if (c == '.' || xx < 0 || xx >= w) continue; if (taken[o]) bad++; if (part[o] != FRONT || (id[o] > 0 && (id[o] & (1 << 28)) && id[o] < (1 << 29))) score -= 1.5f; else if (!up && z[o] < 0.4f) score -= 1.2f; }
          if (bad) continue; if (score > best) { best = score; bx = x; by = y; bi = i; } }
        if (best < (size == 0 ? -30 : -11)) continue; have++;
        // laid row by row (or, along a break, column by column), each moved as the groove goes
        float ref = up ? cleft_at(m, bi, ty, by + high * 0.5f, F) : bi >= 0 ? break_at(m, bi, ty, bx + wide * 0.5f, F) : 0; int u = 0, v = 0;
        for (const char *p = art; *p; p++) { if (*p == '|') { v++; u = 0; continue; } char c = *p; int xx = bx + (flip ? wide - 1 - u : u), y = by + v; u++; if (c == '.') continue; if (up) xx += (int)roundf(cleft_at(m, bi, ty, by + v + 0.5f, F) - ref); else if (bi >= 0) { float d = break_at(m, bi, ty, xx + 0.5f, F) - ref; y += (int)roundf(d < -2 ? -2 : d > 2 ? 2 : d); }
          int o = (y + y0) * w + xx; if (xx < 0 || xx >= w || y < 0 || part[o] == FLOOR || part[o] == TOP || part[o] == DARK || (id[o] > 0 && (id[o] & (1 << 28)) && id[o] < (1 << 29))) continue; if (flip) c = c == '<' ? '>' : c == '>' ? '<' : c; if (at(&mp, xx / T, ty) != k) continue; letter(c, o, k, y, part, kind, z, gx, gy, id, tone, vrow); taken[o] = 1; if (xx + 1 < w) taken[o + 1] = 1; if (xx > 0) taken[o - 1] = 1; } }
      // over the brim, where a groove comes up to it
      if (u01(tx, ty, 2420) < 0.55f * much) { static const char *const brim[] = { ".2332.|<4554>|k1222k|.k12k.", ".32...|<454>.|k122k.|.k2k..", ".223.|<454>|k12k.|.k3k.|..__." }; const char *art = brim[(int)(2.999f * u01(tx, ty, 2421))]; int high, wide = art_size(art, &high); float cx = gn ? cleft_at(m, gi[(int)(gn * 0.999f * u01(tx, ty, 2422))], ty, 2, F) : tx * T + rr(tx, ty, 2422, 4, 12); int x = (int)roundf(cx - wide * 0.5f); if (x < tx * T) x = tx * T; if (x + wide > tx * T + T) x = tx * T + T - wide; int top = 9; for (int v = -4; v < 5; v++) if (part[(v + y0) * w + x + wide / 2] == FRONT) { top = v; break; }
        if (top < 5) { int u = 0, v = 0; for (const char *p = art; *p; p++) { if (*p == '|') { v++; u = 0; continue; } char c = *p; int xx = x + u, y = top - 1 + v, o = (y + y0) * w + xx; u++; if (c == '.' || part[o] == FLOOR || taken[o]) continue; if (v == 0) { if (c < '1' || c > '5') continue; part[o] = TOP; kind[o] = k; z[o] = 1.2f; gx[o] = gy[o] = 0; tone[o] = 0.5f; id[o] = (1 << 30) | (c == '3' ? 4 : 0); continue; } if (part[o] != FRONT && part[o] != CAP && part[o] != TOP) continue; part[o] = FRONT; kind[o] = k; letter(c, o, k, y, part, kind, z, gx, gy, id, tone, vrow); } } } }
    for (int j = 0; j < (faced(&mp, tx, ty) ? 2 : 6); j++) { int sid = (int)((h32(tx * 16 + j, ty, 2250) | 1u) & 0x0fffffff); float a = rr(sid, 0, 2251, 1.2f, 2.3f), b = a * rr(sid, 0, 2252, 0.55f, 0.8f), cx = tx * T + rr(sid, 0, 2253, 2.0f, 14.0f), cy = ty * T - R + rr(sid, 0, 2254, 1.0f, faced(&mp, tx, ty) ? T - F + R - 1.0f : T - 1.0f); int o0 = ((int)cy + M) * w + (int)cx; if (o0 < 0 || o0 >= w * h || part[o0] == FLOOR) continue; float in0 = intop[o0]; if (in0 < 0.8f || in0 > 3.6f || u01(sid, 0, 2255) > much * 0.7f) continue;
      for (int y = (int)(cy - b - 1); y <= (int)(cy + b + 1); y++) for (int x = (int)(cx - a - 1); x <= (int)(cx + a + 1); x++) { int sy = y + M; if (x < 0 || x >= w || sy < 0 || sy >= h) continue; int o = sy * w + x; if (part[o] != TOP) continue; float dx = (x + 0.5f - cx) / a, dy = (y + 0.5f - cy) / b; if (dx * dx + dy * dy > 1.0f || intop[o] < 0.9f || intop[o] > 3.4f) continue; part[o] = TOP; kind[o] = k; z[o] = 1.2f; gx[o] = 0; gy[o] = dy < -0.2f ? 0.5f : -0.2f; tone[o] = u01(sid, 0, 2256); id[o] = (1 << 30) | (dy < -0.35f ? 2 : 0); } }
  }
  free(taken);
}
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
