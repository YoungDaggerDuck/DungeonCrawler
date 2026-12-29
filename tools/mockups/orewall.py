# Coal, iron and lodestone as they lie in a wall (milestone 27, decision 0203): carved, as the gems beside them are (gemrock.py; the owner, 29 December 2026: "This is really good!") and as the lumps of the same ore on the floor (orerocks.py; "This is good!"), and not drawn by hand.
#
# Each lies in a hollow broken out of the rock, its front at most a little out of it: coal in black blocks side by side, a seam that runs on from one block of the wall into the next; iron in broad low blocks, bare metal on top and rust down their sides; lodestone in eight faces, one
# bright edge to each. Seen exactly from the height the game looks from, a flat tone to a side. Six pictures of each; export_gems.py writes them out.
#
#   python3 -W ignore tools/mockups/orewall.py out.png

import sys

import numpy as np

import gemrock as G
from gemrock import F, R, Solid, chip, cut, drawn, octa, unit

ROCK = dict(rimstone=R("#12262a #1d3a3c #2e5656 #41706e #5c9389 #74ab9a #8cc7b3 #b9e2c9"), slate=R("#101a2f #1a2a49 #263b63 #2f4a78 #395a8d #47709f #5480b4 #6f9acb"))
HOLE = dict(rimstone=R("#0a1416 #101e20 #172a2c #20393b #2c4c4c #3d6664 #5c9389 #8cc7b3"), slate=R("#070b16 #0c1424 #131f36 #1a2a49 #263b63 #325080 #41659c #577fba"))
RAMPS = dict(
    coal=R("#14161f #1c1f2b #252937 #333950 #4a5272 #7681a6 #b4c0dc #e6ecf8"),
    bare=R("#50576f #69728d #828ca8 #a0aac3 #ccd4e6 #e4e9f4 #f2f5fb #ffffff"), rust=R("#2c1c27 #41272c #5b3431 #78453a #96604c #b58468 #c99a78 #d8b090"),
    iron=R("#2c1c27 #41272c #5b3431 #78453a #96604c #b58468 #c99a78 #d8b090"),
    lode=R("#11131c #171a25 #232838 #3a4260 #6272a0 #9db0dc #dbe6fb #ffffff"))
LIES = dict(coal="rimstone", iron="slate", lode="slate")


def block(stuff, at, half, turn=0.6, tilt=(0.0, 0.0), seed=0, knocked=4, own=0.0):
    """A block of ore: six sides, the corners knocked off here and there."""
    rng = np.random.default_rng(300 + seed); c, s = np.cos(turn), np.sin(turn); M = np.array([[c, -s, 0], [s, c, 0], [0, 0, 1.0]]); a, b = tilt
    M = np.array([[1, 0, 0], [0, np.cos(a), -np.sin(a)], [0, np.sin(a), np.cos(a)]]) @ np.array([[np.cos(b), 0, np.sin(b)], [0, 1, 0], [-np.sin(b), 0, np.cos(b)]]) @ M; h = np.array(half, F); N, D = [], []
    for k in range(3):
        for g in (1, -1): n = np.zeros(3); n[k] = g; N.append(n); D.append(h[k])
    for k in rng.permutation(8)[:knocked]:
        q = np.array([1 if k & 1 else -1, 1 if k & 2 else -1, 1 if k & 4 else -1], F); n = unit(q / h); N.append(n); D.append(n @ (q * h) * (0.74 + 0.12 * rng.random()))
    t = Solid(stuff, at, np.array(N) @ M.T, D, np.full(len(D), own)); up = t.N[:, 2]; t.of = ["bare" if u > 0.62 else "rust" for u in up] if stuff == "iron" else None
    if stuff == "iron": t.own = np.where(up > 0.62, -1.5, 0.3)
    return t


def rusted(seed):
    """Rust that has run down an iron block's sides from its bare top, and up over the edge of that: a tooth here and there, by the column."""
    def after(out, who, face, K):
        rng = np.random.default_rng(900 + seed); H, w = who.shape; bare, rust = RAMPS["bare"], RAMPS["rust"]; tone = out.copy()
        is_bare = (who >= 4) & (np.abs(out[..., 2] - out[..., 0]) < 60) & (out[..., 2] > out[..., 0]); is_rust = (who >= 4) & ~is_bare; a = rng.random(w)
        for y in range(1, H):
            for x in range(w):
                if is_rust[y, x] and is_bare[y - 1, x] and who[y, x] == who[y - 1, x]:
                    if a[x] < 0.34: tone[y, x] = bare[2]                                        # metal shows through a pixel farther down
                    elif a[x] > 0.62: tone[y - 1, x] = rust[4]                                 # rust has eaten in over the edge
                    if a[x] > 0.86 and is_bare[y - 2, x]: tone[y - 2, x] = rust[3]
        out[:] = tone
    return after


def coal(k):
    rng = np.random.default_rng(40 + k); T, C = [], []; n = (4, 3, 4, 3, 4, 3)[k]; xs = np.linspace(-6.0, 6.0, n) + 1.0 * (rng.random(n) - 0.5); big = rng.permutation(n)
    for j, x in enumerate(xs):
        r = (2.6, 2.3, 1.9, 1.6)[big[j]] * (1.10 if n == 3 else 1.0); z = 7.4 + 3.0 * (rng.random() - 0.5) + (1.2 if j % 2 else -1.0); turn = 0.35 + 0.85 * rng.random(); y = -0.55 * r
        T.append(block("coal", (x, y, z), (r, r * 0.95, r * (0.86 + 0.24 * rng.random())), turn, (0.16 * (rng.random() - 0.5), 0.30 * (rng.random() - 0.5)), 10 * k + j, 4, -0.95)); C.append(cut((x, 0.4, z), (r * 1.55, r * 1.3, r * 1.62), 7 * k + j, 12, 0.26))
    for j in range(2): x = float(rng.uniform(-6, 6)); T.append(chip((x, -0.3, 2.6 + 1.6 * rng.random()), 1.0 + 0.4 * rng.random(), 50 + 3 * k + j))
    return T, C, None


def iron(k):
    rng = np.random.default_rng(60 + k); T, C = [], []; places = (((-4.4, 9.8, 0.62), (3.4, 5.6, 0.52)), ((4.2, 10.4, 0.60), (-2.6, 6.2, 0.50), (-6.0, 12.0, 0.36)), ((-1.0, 7.4, 0.60), (5.4, 11.6, 0.40)), ((-0.8, 7.6, 0.92), (5.6, 11.8, 0.40)), ((1.2, 8.8, 0.88), (-5.2, 5.4, 0.46)), ((-1.6, 6.6, 0.90), (4.8, 10.8, 0.52)))[k]       # (few and small ones; then one that is larger, with a small one by it)
    for j, (x, z, q) in enumerate(places):
        h = (3.7 * q, 2.5 * q, 2.0 * q + 0.3); T.append(block("iron", (x, -0.9 * q, z), h, 0.50 * (rng.random() - 0.5) + (0.25 if rng.random() < 0.5 else -0.25), (0.10 * (rng.random() - 0.5), 0.16 * (rng.random() - 0.5)), 20 * k + j, 5)); C.append(cut((x, 0.5, z), (h[0] * 1.36, h[1] * 1.25, h[2] * 1.80), 40 + 5 * k + j, 12, 0.24))
    return T, C, rusted(k)


def lode(k):
    rng = np.random.default_rng(80 + k); T, C = [], []; places = (((-3.6, 9.2, 3.0), (4.2, 6.4, 2.5)), ((3.4, 9.2, 2.9), (-4.0, 7.0, 2.5)), ((-1.0, 7.4, 3.1), (5.4, 11.2, 2.1)), ((-0.6, 8.2, 4.7), (6.0, 11.8, 1.9)), ((1.0, 8.4, 4.6), (-5.8, 6.0, 2.2)), ((-1.4, 7.8, 4.7), (5.2, 10.8, 2.4)))[k]
    for j, (x, z, r) in enumerate(places):
        T.append(octa("lode", (x, -0.42 * r, z), r, 0.45 + 0.55 * rng.random(), (0.24 * (rng.random() - 0.5), 0.16, 1.0), 0.86)); C.append(cut((x, 0.4, z), (r * 1.10, r * 1.0, r * 1.10), 80 + 5 * k + j, 12, 0.20)); T[-1].own = np.full(8, -1.35)
    return T, C, None


MADE = dict(coal=coal, iron=iron, lode=lode)
def picture(kind, k): T, C, after = MADE[kind](k); return drawn(T, C, rock=ROCK[LIES[kind]], hole=HOLE[LIES[kind]], ramps=RAMPS, tint=0.0, line=2.2 if kind == "lode" else 1.0, after=after)


if __name__ == "__main__":
    from PIL import Image
    S = 9; all_ = [(kind, picture(kind, k)) for kind in MADE for k in range(6)]; H, w = all_[0][1][0].shape[:2]; o = np.zeros((3 * (H + 2) + 2, 6 * (w + 2) + 2, 3))
    for i, (kind, (rgb, who, _)) in enumerate(all_):
        a, b = 2 + (i // 6) * (H + 2), 2 + (i % 6) * (w + 2); base = ROCK[LIES[kind]]; o[a:a + H, b:b + w] = base[2]; o[a:a + 22, b:b + w] = base[3]; m = who >= 2; o[a:a + H, b:b + w][m] = rgb[m]
    Image.fromarray(np.clip(o, 0, 255).astype(np.uint8)).resize((o.shape[1] * S, o.shape[0] * S), 0).save(sys.argv[1]); print(o.shape)
