# How the explorer stands in a stroke: the arm goes round them at the height of their chest, as an arm does, and all of them goes with it.
import math

from figs import figure, seen, save, X as EX
rad = math.radians
CHEST = 7.0                                                              # how high over their feet a level stroke goes round
MID = dict(side=(0.6, 0.0), west=(-0.6, 0.0), front=(0.0, 0.0), back=(0.0, 0.0))


def hand_at(way, th, out=8.6, high=0.0):
    """Where the hand is, seen from their feet, when the arm points that way (degrees, as seen), and how near us: on a round lying level about their chest, so half of it is behind them."""
    c, s = math.cos(rad(th)), math.sin(rad(th)); return MID[way][0] + c * out, -CHEST - 2.0 - high + s * out * (.40 if s > 0 and way in ("side", "west") else .50 if s > 0 else .62), s * 8.0


def pose(way, th, w, side, two=False, out=8.6, high=0.0, deep=1.0, quiet=False):
    """w: -1 wound up, 1 gone right through. side: 1 as the clock turns."""
    m = -1 if way == "west" else 1; u = (w + 1) / 2; k = EX.hand(way); x, y, near = hand_at(way, th, out, high); hands = {k: seen(x, y, near)}
    if two: x2, y2, n2 = hand_at(way, th + side * 14, out - 2.2, high - .4); hands[-k] = seen(x2, y2, n2 + .5)
    elif way in ("side", "west"): hands[-k] = seen(m * (4.5 - 11.0 * u), -6.2 - 2.2 * u, 5.0 if w < 0 else 3.0)
    else: hands[-k] = seen((8.5 if way == "front" else -8.5) * (.8 + .2 * abs(w)), -5.6 - 2.2 * u, 1.5 - 3 * w if way == "front" else -1.0)
    kw = dict(hands=hands, far=1.35, stance=(2.2 + 1.8 * max(0, w)) * deep, nod=(-2 + 6 * u) * (0 if way == "back" else 1), beat=round(u * .5, 2))
    if way in ("side", "west"): kw["roll"] = m * (3 + 10 * w) * deep if w > 0 else m * 8 * w * deep
    else: kw["lean"] = (8 if way == "front" else -7) * w * deep; kw["roll"] = -side * 4.0 * w * deep
    return dict(way=way, twist=26 * w * side * deep, **kw)
