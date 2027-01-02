# What goes with a net (decision 0270), by hand, in few tones, the light from the upper left: two nets, glass, a dome of it and a lamp of fireflies as they lie in the bag and as they stand in the world, and two small things of Linnea's. export_nets.py writes them out.
#
#   PYTHONDONTWRITEBYTECODE=1 python3 -W ignore tools/mockups/netthings.py out.png        a sheet of them

import os
import sys

HERE = os.path.dirname(os.path.abspath(__file__)); sys.path[:0] = [HERE, os.path.join(HERE, "foes")]
import critters as Q  # noqa: E402
from critters import S_, T5, bug  # noqa: E402

S_.update(pale=T5("6a8a86 8cb4aa b8dccc dcf4e4 ffffff"), steel=T5("5a6680 8090ac b0c0d4 dce8f0 ffffff"), ash2=T5("3a343c 524a54 6e6670 908892 b4aeb6"), silver=T5("8c96a8 b0bccc d0dae4 eaf0f6 ffffff"), deep=T5("164a58 1f6878 30909a 62c0bc a8e6d8"), cork=T5("5a3a2a 7e5638 a87a4c cc a06a eccc9a".replace("cc a06a", "cca06a")))

NET = ("...ooooo........", "..oxmxmxo.......", ".oxmxmxmxo......", ".omxmxmxmo......", ".oxmxmxmxo......", ".oomxmxmoo......", "..xoooooo.......", "..mxmx..hh......", "..xmxm...hh.....", "...xm.....hh....", "...m.......hh...", "............hh..", ".............hh.", "..............hh")
def net(silk=False):
    """In the bag: a hoop, a bag of mesh, a pole. Of silk: a wider hoop, and nearly white."""
    if not silk: return bug(NET, dict(o="gold", m=("white", 3), x=("white", 1), h="brown"))[0]
    rows = ("...oooooo.......", "..oxmxmxmo......", ".oxmxmxmxmo.....", "oxmxmxmxmxo.....", "omxmxmxmxmo.....", "oxmxmxmxmxo.....", ".oxmxmxmxo......", "..oooooooo......", "..mxmxm..hh.....", "..xmxmx...hh....", "...xmxm....hh...", "....xm......hh..", ".....m.......hh.", "..............h.")
    return bug(rows, dict(o="pale", m=("white", 4), x=("steel", 2), h="sand"))[0]


def glass():
    """Two panes, one before the other."""
    return bug(("......gggggg....", "......gWwwwg....", "......gwwwwg....", "...kkkkkkwwg....", "...kLLlllkwg....", "...kLllllkwg....", "...kllllLkwg....", "...klllLLkgg....", "...klllLlk......", "...kkkkkkk......"), dict(g=("wing", 1), w=("wing", 2), W=("wing", 4), k=("wing", 1), l=("wing", 3), L=("wing", 4)))[0]
def looking_glass():
    return bug(("...oooo.......", "..oLLlwo......", ".oLLlwwwo.....", ".oLlwwwwo.....", ".olwwwwlo.....", ".owwwwllo.....", "..owwllo......", "...oooohh.....", "........hh....", ".........hh...", "..........hh..", "...........h.."), dict(o="gold", L=("wing", 4), l=("wing", 3), w=("wing", 2), h="brown"))[0]
def pin():
    """The beetle off her hat, in gold, on its pin."""
    return bug(("...a....a...", "....a..a....", "....kkkk....", "...gGkkgg...", "..gGGggggg..", "..gGGgkggg..", "..gGggkggg..", "..ggggkggd..", "...gggkgd...", "....ggkd....", "......s.....", "......s.....", "......s....."), dict(g="gold", d=("gold", 1), k=("gold", 0), a=("gold", 1), s=("steel", 3)))[0]


DOMES = ("moss", "sand", "ash2", "silver", "deep", "slate", "olive")                                                            # on what each stands: grass, sand, ash, silver grass, water, slate, earth
def dome(floor="moss"): return Q.dome(({}, {}), floor)[0] | {k: (214, 234, 236) for k in ((-14, -6), (-13, -7), (-12, -7))}
def small_dome():
    """As it lies in the bag: lower, or it would stand out of its slot."""
    im = dome(); return {(r + 4 if r < -10 else r, c): q for (r, c), q in im.items() if not -10 <= r < -6}
def shine(): """What of the glass is before whoever is in it."""; return {k: (255, 255, 255) for k in ((-14, -6), (-13, -7), (-12, -7))} | {(-9, 3): (214, 234, 236), (-8, 3): (214, 234, 236)}


JAR = ("......rrrr......", "....rr....rr....", "...r........r...", "...r.cccccc.r...", "...rcCCCCccdr...", "....cCcccddd....", ".....wwsss......", "...wWg...gss....", "..wW......gss...", "..wW.......gs...", "..W........gs...", "..w........gs...", "..w........gs...", "..w........gs...", "..wg......ggs...", "...wgggggggs....", "....sssssss.....")
def jar(): """A jar with a cork and a handle of cord: what is in it is the game's own, and alive."""; return bug(JAR, dict(r=("cork", 1), c="cork", d=("cork", 1), w=("wing", 3), W=("wing", 4), g=("wing", 1), s=("wing", 1)))[0]
def lamp():
    """In the bag, three lights in it."""
    im = jar()
    for r, c in ((-9, -2), (-6, 1), (-5, -3)): im.update({(r, c): (240, 255, 134), (r, c + 1): (208, 232, 74), (r + 1, c): (168, 200, 50), (r - 1, c): (251, 255, 196)})
    return im


BAG = [("Net", lambda: net()), ("SilkNet", lambda: net(True)), ("Glass", glass), ("Dome", small_dome), ("Lamp", lamp), ("LookingGlass", looking_glass), ("Pin", pin)]
WORLD = [("Domes%d" % k, (lambda f=f: dome(f))) for k, f in enumerate(DOMES)] + [("Shine", shine), ("Jar", jar)]


if __name__ == "__main__":
    from PIL import Image
    z, cell = 12, 24; each = BAG + WORLD; sheet = Image.new("RGB", (8 * cell, ((len(each) - 1) // 8 + 1) * cell), (58, 52, 62))
    for i, (n, f) in enumerate(each):
        for (r, c), q in f().items(): sheet.putpixel((i % 8 * cell + 12 + c, i // 8 * cell + 22 + r), tuple(int(v) for v in q[:3]))
    sheet.resize((sheet.width * z, sheet.height * z), 0).save(sys.argv[1]); print(len(each), sheet.size)
