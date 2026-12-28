// Rocks with a front of their own (decision 0190, round three), and what lies or grows on rock. Included by relief.c. Each front is a function of the place alone: px along the world, pv down from the brim (0) to the foot (F).
typedef struct { int gen; float q[24]; int cover; float c[16]; } Kind;
static Kind KINDS[16]; static uint8_t *MAT = 0;
void set_kind(int k, const Kind *v) { KINDS[k] = *v; }
void set_mat(uint8_t *m) { MAT = m; }
static float wav(float x, int y, int s, float a) { return a * (vn(x, y * 3.7f, s) - 0.5f) * 2; }

// Where a row of pieces is parted: the i-th line between two, for a layer of its own salt.
static float part_at(int i, int row, int layer, float pitch, float stray) { return (i + 0.5f * (layer & 1) + rr(i, row * 8 + layer, 3001, -stray, stray)) * pitch; }
static int piece_of(float px, int row, int layer, float pitch, float stray, float x0, float x1, float *a, float *b) {
  int c = (int)floorf(px / pitch), i = c - 2; for (; i <= c + 2; i++) { *a = part_at(i, row, layer, pitch, stray); *b = part_at(i + 1, row, layer, pitch, stray); if (px >= *a && px < *b) break; }
  if (*a < x0) { *a = x0; } if (*b > x1) { *b = x1; } return i; }

// gen 1: rock in ledges, each standing out farther than the one over it, so that its upper side is seen. q: 0 layers, 1 pitch, 2 stray, 3 ledge, 4 how uneven, 5 side, 6 how much a side turns, 7 joints shut, 8 arc (a ledge bulges toward us), 9 round (its whole front turns), 10 tall, 11 foot, 12 undercut, 13 tilt, 14 share of splits, 15 pale lip
static int ledges(const float *q, int row, float x0, float x1, int fw, int fe, int F, float px, float pv, float *z, float *gx, float *gy, int *id, float *tone) {
  int n = (int)q[0]; *z = 0; *gx = *gy = 0; *id = 0; *tone = 0.5f; float a, b;
  for (int k = n - 1; k >= 0; k--) {
    int i = piece_of(px, row, k, q[1] * (k == 0 ? 1.0f : 0.92f), q[2], x0, x1, &a, &b), s = row * 8 + k; float wide = b - a, mid = (a + b) / 2, u = (px - mid) / (wide * 0.5f + 0.01f), base = k == 0 ? 0 : F * (k + rr(row, k, 3010, -0.10f, 0.10f)) / n;
    float y = base + rr(i, s, 3011, -q[4], q[4]) + rr(i, s, 3012, -q[13], q[13]) * (px - mid) + wav(px / 5.0f, s, 3013, q[4] * 0.45f), e = fminf(px - a, b - px); if (k == 0) y = rr(i, s, 3014, -q[10], q[10] * 0.35f) + wav(px / 4.0f, s, 3013, 0.6f);
    if (e < 1.2f) y += 1.0f; int endW = fw && px - x0 < 3.0f, endE = fe && x1 - px < 3.0f; if (fw && px - x0 < 1.2f) y += 1.2f; if (fe && x1 - px < 1.2f) y += 1.2f;
    if (pv < y) continue;
    if (k == n - 1) { float deep = F + rr(i, s, 3015, -q[11], q[11] * 0.4f) + wav(px / 3.0f, s, 3016, 0.7f); if (e < 1.0f) deep -= 2.0f; else if (e < 2.0f) deep -= 0.8f; if (pv > deep) return 0; }
    *id = (int)((h32(i, s, 3017) | 1u) & 0x01ffffff); *tone = u01(i, s, 3018); *z = 2.5f + k * 1.6f;
    // the line where the next layer begins, for the shade under this one's edge
    float under = 99; if (k < n - 1) { float a2, b2; int j = piece_of(px, row, k + 1, q[1] * 0.92f, q[2], x0, x1, &a2, &b2), s2 = row * 8 + k + 1; under = F * (k + 1 + rr(row, k + 1, 3010, -0.10f, 0.10f)) / n + rr(j, s2, 3011, -q[4], q[4]) + rr(j, s2, 3012, -q[13], q[13]) * (px - (a2 + b2) / 2) + wav(px / 5.0f, s2, 3013, q[4] * 0.45f) - pv; }
    float ledge = (k == 0 ? 1.0f : q[3] * rr(i, s, 3019, 0.7f, 1.3f)) + q[8] * sqrtf(fmaxf(0, 1 - u * u)), d = pv - y;
    if (d < ledge) { *gy = -1.35f; *gx = 0.35f * u; if (k > 0 && d < 0.9f) *z -= 1.2f; if (q[16] > 0) *id |= d > ledge - 1.0f ? 1 << 27 : 1 << 25; return 1; }
    if (q[15] > 0 && k > 0 && d < ledge + 1.0f && fabsf(u) < 0.80f + 0.12f * u01((int)px, s, 3027)) { *gy = -0.7f; *gx = 0.8f * u; *id |= 1 << 27; return 1; }      // its lip
    float shutW = u01(i, s, 3020), shutE = u01(i + 1, s, 3020); int endL = a <= x0 + 0.01f, endR = b >= x1 - 0.01f;
    if (!endL && shutW > q[7] && px - a < 0.6f) return 3; if (!endR && shutE > q[7] && b - px < 0.6f) return 3;
    float wl = q[5] * rr(i, s, 3021, 0.7f, 1.4f), wr = q[5] * rr(i, s, 3022, 0.7f, 1.4f); if (wl > wide * 0.4f) wl = wide * 0.4f; if (wr > wide * 0.4f) wr = wide * 0.4f;
    *gx = rr(i, s, 3023, -0.10f, 0.10f) + q[9] * (u < -0.62f ? -0.95f : u < -0.22f ? -0.42f : u < 0.22f ? 0 : u < 0.62f ? 0.42f : 0.95f); *gy = 0.03f;
    if (px - a < wl || endW) { *gx = -q[6]; *z -= 0.5f; } else if (b - px < wr || endE) { *gx = q[6]; *z -= 0.5f; }
    else if (u01(i, s, 3024) < q[14]) { float at = mid + rr(i, s, 3025, -0.22f, 0.22f) * wide + (pv - y) * rr(i, s, 3026, -0.35f, 0.35f); if (px >= at && px < at + 1) *gx = -0.75f; else *gx += px < at ? -0.16f : 0.22f; }
    if (under < q[12]) { *gy = 0.75f; *z -= 1.0f; } else if (under < q[12] + 1.4f) *gy = 0.30f;
    if (k == n - 1 && F - pv < 1.6f) *gy = 0.35f;
    return 1; }
  return 0; }

// gen 2: stone that dripping water has left. Down from the brim hang drips, broad where they begin, so that two make an arch; up from the ground under each has grown what fell from it; and some of them have met, a pillar with a waist. Between them the rock behind, in shade.
// q: 0 pitch, 1 stray, 2 shortest, 3 longest (shares of F), 4 narrowest, 5 broadest (half a drip, in pixels), 6 share of pillars, 7 share of what has grown up, 8 its height at the most, 9 tall, 10 foot, 11 turn, 12 wet lights
static int drips(const float *q, int row, float x0, float x1, int fw, int fe, int F, float px, float pv, float *z, float *gx, float *gy, int *id, float *tone) {
  *z = 0; *gx = *gy = 0; *id = 0; *tone = 0.5f; float bz = -1; int c = (int)floorf(px / q[0]), s = row * 8;
  for (int i = c - 1; i <= c + 1; i++) { float cx = (i + 0.5f + rr(i, s, 3111, -q[1], q[1])) * q[0], w = rr(i, s, 3112, q[4], q[5]); if (cx < x0 + 1.5f || cx > x1 - 1.5f) continue; if (cx - w < x0 + 0.5f) cx = x0 + w * 0.9f; if (cx + w > x1 - 0.5f) cx = x1 - w * 0.9f;
    int pillar = u01(i, s, 3118) < q[6]; float len = pillar ? F * rr(i, s, 3119, 0.44f, 0.58f) : F * rr(i, s, 3113, q[2], q[3]), deep = F + rr(i, s, 3102, -q[10], q[10] * 0.4f), high = pillar ? F - len + 0.2f : fminf(q[8] * rr(i, s, 3101, 0.45f, 1), F - len - 2.5f), top = rr(i, s, 3114, -q[9], q[9] * 0.35f), r = w * 0.95f, lit = u01(i, s, 3117);
    { // what hangs
      float t = pv / len, ww = w * (pillar ? 1.12f - 0.40f * t : 1.12f - 0.26f * t) + (pv < 5 ? (5 - pv) * (5 - pv) * 0.13f : 0), e = 0; if (!pillar && pv > len - r) { e = (pv - len + r) / r; ww = e >= 1 ? 0 : ww * sqrtf(1 - e * e); } float u = ww > 0 ? (px - cx) / ww : 9; if (fabsf(u) < 1 && pv >= top + u * u && pv <= (pillar ? len + 1 : len)) { float zz = 3.4f + sqrtf(1 - u * u);
        if (zz > bz) { bz = zz; *z = zz; *gx = q[11] * u; *gy = pv - top < 1.1f ? -1.05f : e > 0.35f ? 0.9f * e : 0.0f; *tone = pillar ? 0.5f : t < 0.26f ? 0.1f : t < 0.56f ? 0.5f : 0.8f; *id = (int)((h32(i, s, 3115) | 1u) & 0x01ffffff); if (!pillar && lit < q[12] && pv > len - r * 1.5f && pv < len - r * 1.5f + 2.0f && px - cx > -0.55f * w && px - cx <= -0.55f * w + 1) *id |= 1 << 27; } } }
    if (high > 1.5f && (pillar || u01(i, s, 3103) < q[7])) { // what has grown up under it
      float up = deep - pv, t = up / high, ww = w * ((pillar ? 0.72f : 0.85f) + (pillar ? 0.75f : 0.60f) * (1 - t) * (1 - t)), e = 0, r2 = w * 0.8f; if (!pillar && up > high - r2) { e = (up - high + r2) / r2; ww = e >= 1 ? 0 : ww * sqrtf(1 - e * e); } float u = ww > 0 ? (px - cx) / ww : 9; if (fabsf(u) < 1 && up >= (fabsf(u) > 0.8f ? 1.2f : 0) && up <= high) { float zz = 3.8f + sqrtf(1 - u * u);
        if (zz > bz) { bz = zz; *z = zz; *gx = q[11] * u; *gy = pillar ? 0.0f : e > 0.55f ? -1.25f : e > 0 ? -0.55f : up < 1.5f ? 0.4f : 0.02f; *tone = pillar ? 0.5f : 0.8f; *id = (int)((h32(i, s, 3104) | 1u) & 0x01ffffff); if (!pillar && lit > 1 - q[12] && e > 0.2f && e < 0.8f && px - cx > -0.45f * w && px - cx <= -0.45f * w + 2) *id |= 1 << 27; } } } }
  if (bz > 0) return 1; if (pv < 1.2f) return 0; float back = F + rr((int)floorf(px / 7), s, 3120, -3.0f, -1.0f); if (pv > back) return 0;
  // the rock behind: a few soft folds
  int k = (int)floorf(px / 4.0f); *gx = (px - (k + 0.5f) * 4.0f) * 0.22f; *gy = 0.1f; *z = 1.0f; *tone = 0.05f; *id = (1 << 26) | 9; return 1; }

// gen 3: lava that ran and stiffened: tongues side by side and one over the other, each smooth where it came from, with a round toe, and wrinkled into two or three ropes before that. q: 0 pitch, 1 stray, 2 round of the toe (pixels), 3 rope, 4 tall, 5 foot, 6 turn, 7 share of plain ones, 8 shortest of the upper (share of F), 9 longest
static int lava(const float *q, int row, float x0, float x1, int fw, int fe, int F, float px, float pv, float *z, float *gx, float *gy, int *id, float *tone) {
  *z = 0; *gx = *gy = 0; *id = 0; *tone = 0.5f; float bz = -1; int c = (int)floorf(px / q[0]);
  for (int l = 0; l < 2; l++) for (int i = c - 2; i <= c + 2; i++) { int s = row * 8 + l; float cx = (i + 0.5f + 0.5f * l + rr(i, s, 3211, -q[1], q[1])) * q[0], w = q[0] * rr(i, s, 3212, 0.50f, 0.74f), len = l == 0 ? F + rr(i, s, 3213, -q[5], q[5] * 0.4f) : F * rr(i, s, 3213, q[8], q[9]), top = rr(i, s, 3214, -q[4], q[4] * 0.3f);
      if (cx < x0 + 2 || cx > x1 - 2) continue; float l0 = cx - w, r0 = cx + w; if (l0 < x0) l0 = x0; if (r0 > x1) r0 = x1; cx = (l0 + r0) / 2; w = (r0 - l0) / 2; float u = (px - cx) / w; if (fabsf(u) >= 1) continue; float k = sqrtf(1 - u * u), end = len - q[2] * (1 - k) - (l == 0 && fabsf(u) > 0.9f ? 1 : 0); if (pv < top + u * u || pv > end) continue;
      float zz = (l ? 4.0f : 2.7f) + 1.2f * k + 0.02f * rr(i, s, 3219, 0, 1); if (zz <= bz) continue; bz = zz; *z = zz; *id = (int)((h32(i, s, 3215) | 1u) & 0x01ffffff); *tone = u01(i, s, 3216); float r = end - pv; int many = u01(i, s, 3218) < q[7] ? 0 : 1 + (int)(2.5f * u01(i, s, 3220));
      *gx = q[6] * (fabsf(u) < 0.25f ? 0.4f * u : u); *gy = r < 1.0f ? 0.95f : r < 2.4f ? 0.45f : 0.0f; float y = 2.2f; for (int n = 0; n < many; n++) { float th = q[3] * rr(i * 8 + n, s, 3217, 0.75f, 1.25f), d = r - y; if (d >= 0 && d < th) { *gy = d < 1.0f ? 0.55f : d > th - 1.0f ? -0.80f : -0.1f; } y += th; } if (pv - top < 1.1f) *gy = -1.05f; }
  if (bz > 0) return 1; if (pv < 0.5f || pv > F - 3.6f) return 0; return 3; }

static int kind_front(int k, const Mass *m, int row, float x0, float x1, int fw, int fe, int F, float px, float pv, float *z, float *gx, float *gy, int *id, float *tone) {
  const Kind *q = &KINDS[k];
  if (q->gen == 1) return ledges(q->q, row, x0, x1, fw, fe, F, px, pv, z, gx, gy, id, tone);
  if (q->gen == 2) return drips(q->q, row, x0, x1, fw, fe, F, px, pv, z, gx, gy, id, tone);
  if (q->gen == 3) return lava(q->q, row, x0, x1, fw, fe, F, px, pv, z, gx, gy, id, tone);
  int got = mass_front(m, row, x0, x1, fw, fe, F, px, pv, z, gx, gy, id, tone); if (*id > 0) *id = (*id & (1 << 28)) | (*id & 0x01ffffff) | 1;
  // bubbles that burst as it stiffened: a large one or two and small ones about them, dark under their upper edge and lit where they look up. q: 0 share of the places that have them, 1 how far apart those are, 2 how many small ones at the most
  if (got == 1 && q->q[0] > 0 && *gy > -0.9f) { static const char *const art[] = { ".kkk.|kkkkk|kkkkk|lkkkl|.lll.", ".kk..|kkkk.|kkkkk|.lkkl|..ll.", ".kk.|kkkk|lkkl|.ll.", ".kkk|kkkk|lkkl|.ll.", ".kk|kkk|lkl|.l.", "kk|kk|ll", ".k|kk|.l", "k|l", "kk|.l" }; const float *h = q->q; int g = (int)floorf(px / h[1]);
    for (int c = g - 1; c <= g + 1; c++) { if (u01(c, row, 3401) > h[0]) continue; float cx = (c + rr(c, row, 3402, 0.25f, 0.75f)) * h[1], cy = rr(c, row, 3403, 5.5f, F - 6.0f); int many = 2 + (int)((h[2] - 0.01f) * u01(c, row, 3404));
      for (int n = 0; n < many; n++) { int a = n == 0 ? (int)(3.99f * u01(c, row, 3405)) : n == 1 ? 2 + (int)(2.99f * u01(c, row, 3406)) : 5 + (int)(3.99f * u01(c * 8 + n, row, 3407)); float an = 6.2832f * (n * 0.381f + u01(c, row, 3408)), far = n == 0 ? 0 : rr(c * 8 + n, row, 3409, 5.0f, 8.0f); int x = (int)floorf(cx + cosf(an) * far * 1.2f) - 2, y = (int)floorf(cy + sinf(an) * far * 0.8f) - 2, u = (int)floorf(px) - x, v = (int)floorf(pv) - y; if (u < 0 || v < 0 || u > 4 || v > 4 || y < 2 || y > F - 6) continue;
        const char *p = art[a]; int cu = 0, cv = 0; for (; *p; p++) { if (*p == '|') { cv++; cu = 0; continue; } if (cu == u && cv == v) break; cu++; } if (!*p || *p == '.') continue; if (*p == 'k') { *z = 0; return 3; } *id |= 1 << 27; return 1; } } }
  return got; }

// What grows on rock or lies on it, in cushions along every line that looks up: its brim (line 0) and its ledges. c: 0 pitch, 1 narrowest, 2 broadest, 3 shortest it hangs, 4 longest, 5 how far it stands over the line, 6 share of the brim, 7 share of the ledges, 8 how long a patch is,
// 9 how much shorter it hangs from a ledge, 10 teeth (blades), 11 share of the foot that has a heap, 12 how high a heap, 13 crust: share of the front it whitens from the foot up, 14 how high a crust. Marked by id: 1 << 29 what grows; bit 26 the rock just under it, in its shade; bit 25 crust.
static int cushion(const float *c, int row, int line, float px, float d, int xi, float share, float shorter, float *gx, float *gy, float *tone, int *shade) {
  int j0 = (int)floorf(px / c[0]); float bs = 0, low = -99, bu = 0, btop = 0; int bj = 0; *shade = 0;
  for (int j = j0 - 1; j <= j0 + 1; j++) { int s = row * 8 + line; float cx = (j + 0.5f + rr(j, s, 3302, -0.30f, 0.30f)) * c[0]; if (vn(cx / c[8], s * 3.1f, 3301) > share) continue; float a = rr(j, s, 3303, c[1], c[2]), u = (px - cx) / a; if (fabsf(u) >= 1) continue; float k = sqrtf(1 - u * u);
    if (k > bs) { bs = k; bu = u; bj = j; float len = rr(j, s, 3304, 0, 1); len = (c[3] + (c[4] - c[3]) * len * len) * shorter; low = len * (0.40f + 0.60f * k); btop = -c[5] * k; } }
  if (bs <= 0) return 0; if (c[10] > 0) low += c[10] * (u01(xi, row * 8 + line, 3305) - 0.35f) * (u01(xi, row * 8 + line, 3306) < 0.75f ? 1 : 1.7f);
  if (d < btop) return 0; if (d > low) { *shade = d < low + 1.0f; return 0; } float t = (d - btop) / (low - btop + 0.01f), deep = low - btop; *gx = 0.95f * bu;
  // round: where it turns back over the edge a little darker, then its light side, then down into its own shade
  *gy = deep < 2.6f ? (t < 0.6f ? -1.0f : 0.0f) : d - btop < 0.8f && deep > 4.5f ? -0.45f : t < 0.22f ? -1.05f : -1.15f + 2.0f * (t - 0.22f); if (deep >= 2.6f && low - d < 1.0f) *gy = 0.95f; *tone = u01(bj, row * 8 + line, 3307); return 1; }
// The same from above: cushions side by side, each light on the side that looks up and left, dark where it dips to the next.
static void carpet(float x, float y, float wide, float high, int s, float *gx, float *gy, float *tone) {
  int i0 = (int)floorf(x / wide), j0 = (int)floorf(y / high); float best = 9; for (int j = j0 - 1; j <= j0 + 1; j++) for (int i = i0 - 1; i <= i0 + 1; i++) { float cx = (i + 0.5f + 0.5f * (j & 1) + rr(i, j, s, -0.28f, 0.28f)) * wide, cy = (j + 0.5f + rr(i, j, s + 1, -0.25f, 0.25f)) * high, u = (x - cx) / wide * 1.5f, v = (y - cy) / high * 1.5f, d = u * u + v * v;
    if (d < best) { best = d; *gx = 0.9f * u; *gy = 1.0f * v - 0.1f; *tone = u01(i, j, s + 2); } } }
void cover(int W, int H, const uint8_t *wall, int M, int F, const float *intop, uint8_t *part, uint8_t *kind, float *z, float *gx, float *gy, int32_t *id, float *tone, float *vrow) {
  Map m = { W, H, wall }; int w = W * T, h = H * T + M;
  for (int ty = 0; ty < H; ty++) for (int tx = 0; tx < W; tx++) { int k = at(&m, tx, ty); if (!k || k > 15 || !KINDS[k].cover) continue; const float *c = KINDS[k].c; int y0 = (ty + 1) * T - F + M;
    if (faced(&m, tx, ty)) for (int x = tx * T; x < tx * T + T; x++) { float line[5]; int n = 0, was = 0;
      for (int v = -7; v < F - 1 && n < 5; v++) { int o = (y0 + v) * w + x; if (y0 + v < 0) continue; int on = part[o] == FRONT || part[o] == CAP; if (!on) { was = 0; continue; } int up = gy[o] < -0.9f; if (n == 0) { line[n++] = v; was = 1; } else if (up && !was && v > line[0] + 3) line[n++] = v; was = up; }
      for (int q = 0; q < n; q++) for (int v = (int)line[q] - 4; v < line[q] + 12 && v < F + 3; v++) { int o = (y0 + v) * w + x; if (y0 + v < 0 || y0 + v >= h) continue; if (part[o] == FLOOR || (id[o] > 0 && (id[o] & (1 << 28)))) continue; float a, b, t; int sh, got = cushion(c, ty, q, x + 0.5f, v - line[q] + 0.5f, x, q ? c[7] : c[6], q ? c[9] : 1, &a, &b, &t, &sh);
          if (got) { if (part[o] == DARK || part[o] == TOP) { if (q) continue; } part[o] = FRONT; kind[o] = k; vrow[o] = v; id[o] = 1 << 29; gx[o] = a; gy[o] = b; z[o] = fmaxf(z[o], 2.0f) + 1.2f; tone[o] = t; } else if (sh && part[o] == FRONT && id[o] != (1 << 29)) id[o] |= 1 << 26; }
      // blades of the grass before it, over its foot (c 15: how much of it)
      if (c[15] > 0) { int f = -99; for (int v = F + 3; v > 4; v--) { int o = (y0 + v) * w + x; if (y0 + v < h && part[o] == FRONT) { f = v; break; } } if (f > 0 && u01(x, ty, 3341) < c[15] * (0.55f + 0.9f * vn(x / 5.0f, ty * 1.3f, 3342))) { int hi = 1 + (int)(3.2f * u01(x, ty, 3343) * u01(x, ty, 3344) + 0.55f); for (int v = f - hi + 1; v <= f; v++) { int o = (y0 + v) * w + x; id[o] = 1 << 29; gx[o] = 0; gy[o] = v == f - hi + 1 ? -1.1f : 0.35f; tone[o] = u01(x, ty, 3345); z[o] = 5; } } }
      // heaps at its foot, and a crust that goes up from it
      if (c[11] > 0) { int j0 = (int)floorf(x / 11.0f); for (int j = j0 - 1; j <= j0 + 1; j++) { if (u01(j, ty, 3311) > c[11]) continue; float cx = (j + 0.5f + rr(j, ty, 3312, -0.3f, 0.3f)) * 11.0f, a = rr(j, ty, 3313, 4.0f, 8.0f), u = (x + 0.5f - cx) / a; if (fabsf(u) >= 1) continue; float hi = c[12] * rr(j, ty, 3314, 0.6f, 1.3f) * (1 - u * u), lo = F + 1.6f * (1 - u * u);
            for (int v = (int)(F - hi); v < lo; v++) { int o = (y0 + v) * w + x; if (y0 + v >= h) continue; if (v < F - 1 && part[o] == FLOOR) continue; part[o] = FRONT; kind[o] = k; vrow[o] = v; id[o] = 1 << 29; float t = (v - (F - hi)) / (lo - F + hi); gx[o] = u < -0.4f ? -0.45f : u < 0.4f ? 0 : 0.5f; gy[o] = t < 0.45f ? -1.0f : -0.45f; z[o] = 5.5f; tone[o] = u01(j, ty, 3315); } } }
      if (c[13] > 0) for (int v = 0; v < F + 3; v++) { int o = (y0 + v) * w + x; if (y0 + v >= h || part[o] != FRONT || id[o] == (1 << 29)) continue; float hi = c[14] * (0.25f + 1.2f * vn(x / 7.0f, ty * 2.9f, 3321)) + 1.6f * (vn(x / 2.0f, ty * 2.9f, 3322) - 0.5f); if (vn(x / 15.0f, ty * 1.7f, 3323) < c[13] && F - v < hi) id[o] |= 1 << 25; } }
    // on its top
    for (int y = ty * T; y < ty * T + T; y++) for (int x = tx * T; x < tx * T + T; x++) { int o = (y - 10 + M) * w + x; if (y - 10 + M < 0 || part[o] != TOP || id[o] == (1 << 29)) continue; if (vn(x / (c[8] * 0.55f), y / (c[8] * 0.55f), 3331) > c[6] * 0.98f) continue; id[o] = 1 << 29; carpet(x + 0.5f, y + 0.5f, 5.5f, 3.6f, 3340, &gx[o], &gy[o], &tone[o]); }
  } }
