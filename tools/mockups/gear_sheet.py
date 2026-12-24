# Two sheets for the owner of what is worn (23 December 2026): the old armour beside the same drawn again, and both sets on the explorer; and what the Blushgrove gives, for what, and what each does. The art is gear.py's and look_items.py's; this only lays it out, in the interface's frame and letters.
#
#   python3 -W ignore tools/mockups/gear_sheet.py out-folder

import os
import sys

import numpy as np
from PIL import Image, ImageDraw, ImageFont

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import gear as W  # noqa: E402
import gifts as Q  # noqa: E402
import look_items as I  # noqa: E402
from blushgrove_stress import DAY, ground, lay  # noqa: E402
from kit import ramp  # noqa: E402
from look_player import LOOKS, figure  # noqa: E402
from wonderkit import FONT  # noqa: E402

INK, CREAM, LAVENDER, GOLD = (30, 26, 46), (255, 246, 230), (196, 188, 220), (255, 236, 170)
LEAF, LASH, STONE = I.LEAF, I.LASH, I.STONE
# the pictures the game had until now (decision 0115), kept here to be set beside the new
OLD = {
    "Moss hood": ["................", ".....tttts......", "...ttttttsss....", "..tttttssssss...", ".ttttsssssssss..", ".tttssssssssssr.", ".ttssrrrrrrsssr.", ".tssrqqqqqqrssr.", ".tssqppppppqssr.", ".tssqppppppqssr.", ".sssqppppppqsrr.", ".sssrqqqqqqrsrr.", "..sssRRMMMssrr..", "..rrss.RM.srrr..", "...rrr....rrr...", "................"],
    "Moss tunic": ["................", "...tt......ss...", "..tttsq..qsssr..", ".ttttsqqqqsssrr.", "tttttssRMsssssrr", "ttttsssRMsssssrr", "ttttsssRMsssssrr", "tts.sssssssss.rr", "sss.ssssssssr.rr", "....ssssssssr...", "....333RR3332...", "....222MM2222...", "...ttssssssrr...", "...tsssssssrr...", "...rrrrrrrrrr...", "................"],
    "Moss leggings": ["................", "...3333RR332....", "...2222MM222....", "..tttssssssrr...", "..tttssssssrr...", "..ttssssssrrr...", "..ttss..sssrr...", "..ttss..sssrr...", "..ttss..sssrr...", "..ttss..sssrr...", "..ssss..ssrrr...", "..ssrr..srrrr...", ".4443...4443....", ".44433..44433...", ".22222..22222...", "................"],
    "Pebble charm": ["....RR....MM....", "...R........M...", "..R..........M..", "..R..........M..", "..R..........M..", "...R........M...", "....RR....MM....", "......RRMM......", ".....ERRMMC.....", "....EEEDDDCC....", "...EFFEDttDCC...", "...EFEDttsDCC...", "...EEDDtsDCCB...", "....DDDDDCCB....", ".....CCCCBB.....", "................"],
    "Glowcap crown": ["................", "......aAAa......", ".....aAWWAa.....", ".....AWWAAA.....", ".....cddddc.....", ".aAa...Bb...aAa.", "aAWAa..Bb..aAWAa", "cdddc..Bb..cdddc", "..Bb...Bb...Bb..", "..BbhH.BbhH.Bb..", ".hHHHHhHHHHhHHh.", ".HHMHHHHMHHHHMM.", ".MHMMHMMHHMMHMg.", ".gMMMMMMMMMMMgg.", "..gggg.gggg.gg..", "................"],
}
_CROWN = dict(zip("cdaAWbBgMHh", ramp("#0f4a52", "#15707a", "#2ab1a8", "#66e6c8", "#c8fff0", "#9a8c90", "#d3c6b4", "#1b4a33", "#2b6637", "#67a53c", "#95c544")))


def well(im, s, x, y, k, side=20):
    """A thing in its slot, `k` to one."""
    d = ImageDraw.Draw(im); w = side * k; d.rectangle((x, y, x + w - 1, y + w - 1), fill=(17, 14, 27)); d.rectangle((x, y, x + w - 1, y + k // 2 - 1), fill=(51, 45, 73)); d.rectangle((x, y, x + k // 2 - 1, y + w - 1), fill=(51, 45, 73)); d.rectangle((x, y + w - k // 2, x + w - 1, y + w - 1), fill=(107, 106, 138)); d.rectangle((x + w - k // 2, y, x + w - 1, y + w - 1), fill=(107, 106, 138))
    a = np.asarray(im).copy(); m = np.kron(s.on[:16], np.ones((k, k), bool)); q = a[y + 2 * k:y + 18 * k, x + 2 * k:x + 18 * k]; q[m] = np.kron(s.rgb[:16], np.ones((k, k, 1)))[m]; im.paste(Image.fromarray(a))


def say(im, x, y, text, size, colour, anchor="la"): ImageDraw.Draw(im).text((x, y), text, font=ImageFont.truetype(FONT, size), fill=colour, anchor=anchor)


def stage(put, w, high, k):
    """Things on the game's own grass, `k` to one."""
    return Image.fromarray(np.clip(lay(ground(w, high), np.ones((high, w, 3), np.float32) * DAY, put), 0, 255).astype(np.uint8)).resize((w * k, high * k), 0)


def round_(who, y, x0=0, step=22):
    """Somebody from the front, the side and the back, and two steps of their walk."""
    out = []
    for i, (way, at) in enumerate((("front", None), ("side", None), ("back", None), ("side", 0), ("side", 2))): f = figure(who, way, at, None); f.cast = None; out.append((f, x0 + 14 + step * i, y))
    return out


def armour():
    new = dict(I.goods()); im = Image.new("RGB", (1240, 1560), INK); say(im, 40, 26, "The old armour, drawn again", 64, GOLD); say(im, 40, 122, "Before", 40, LAVENDER); say(im, 40, 372, "Now", 40, LAVENDER)
    for n, (name, rows) in enumerate(OLD.items()):
        x = 200 + 204 * n; was = I.sprite(rows, _CROWN if name == "Glowcap crown" else None); well(im, was, x, 110, 9); well(im, new[name.lower()], x, 318, 9); say(im, x + 90, 516, name, 24, CREAM, "ma")
    for n, (name, who) in enumerate((("Moss set", W.MOSSY), ("Blossom set", W.BLOSSOM[2]))): y = 590 + 320 * n; im.paste(stage(round_(who, 33), 116, 40, 7), (386, y)); say(im, 40, y + 96, name, 56, GOLD); say(im, 40, y + 160, "2, 4 and 3 armour" if n == 0 else "3, 5 and 4 armour", 32, LAVENDER)
    y = 1230; im.paste(stage([(q[0], q[1], q[2]) for q in round_(W.CROWNED, 33)], 116, 40, 7), (386, y)); say(im, 40, y + 96, "Glowcap crown", 48, GOLD); say(im, 40, y + 156, "Any piece goes", 32, LAVENDER); say(im, 40, y + 190, "with any other", 32, LAVENDER); return im


GIVES = (("Blossom hat", "From the old man, for his tea", "3 armour. Your light reaches 2 tiles further"), ("Blossom robe", "From the chest, for the bells' tune", "5 armour. Glow fills twice as fast"), ("Blossom sandals", "From the fox, for the last lantern", "4 armour. You walk a tenth faster"),
         ("Koi pearl", "From the koi, for their crumbs", "Trinket. What you dig flies to you from 4 tiles away"), ("Heart of the old cherry", "From the old cherry, once it wakes", "One more heart, for good"), ("Flask of tea", "From the old man, each time you bring leaves", "Drink it anywhere: 4 hearts"))


def rewards():
    im = Image.new("RGB", (1240, 1800), INK); say(im, 40, 26, "What the Blushgrove gives", 64, GOLD); put = round_(W.BLOSSOM[2], 38, 8, 26); c = Q.cheer(Q.DRESSED[3]); put.append((c, 150, 38)); im.paste(stage(put, 166, 46, 7), (39, 112))
    for n, (name, whence, does) in enumerate(GIVES): y = 470 + 184 * n + (112 if n > 2 else 0); well(im, W.item(name), 40, y, 8); say(im, 232, y + 2, name, 48, CREAM); say(im, 232, y + 58, whence, 40, LAVENDER); say(im, 232, y + 104, does, 40, GOLD)
    y = 470 + 184 * 3 - 2; say(im, 232, y, "All three worn: a heart comes back every ten seconds,", 40, (255, 176, 196)); say(im, 232, y + 42, "and petals follow your steps", 40, (255, 176, 196)); y = 470 + 184 * 6 + 118; say(im, 40, y, "And the hot spring fills all your hearts whenever you sit in it.", 40, LAVENDER); return im


if __name__ == "__main__":
    armour().save(os.path.join(sys.argv[1], "armour-old-and-new.png")); rewards().save(os.path.join(sys.argv[1], "blushgrove-rewards.png"))
