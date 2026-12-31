# What has small slots of its own beside the bag (decision 0250): coins of copper, silver and gold, nine pixels across, seen from high up as they lie, each with a mark of its own; and arrows. Drawn small on purpose, never shrunk: the owner, 31 December 2026, of coins: "these should be smaller than regular
# items both when dropped and in inventory slots".
#
#   python3 -I tools/mockups/smallthings.py sheet.png      a sheet of them, large

import sys

# From the darkest to the lightest: the side of the rim in shade, its lit side, what is sunk, the face, its lit edge, a glint.
COPPER = ["#4a2324", "#7a3c2c", "#a4552f", "#d17c43", "#f0aa6c", "#ffe0b4"]
SILVER = ["#3c4460", "#626d8c", "#8c99b6", "#bcc9dc", "#e2ebf6", "#ffffff"]
GOLD = ["#5f3020", "#96591f", "#c98a26", "#f2bf3c", "#ffe07a", "#fff8d0"]

# A coin, a mark cut into its face: one bar, two bars, a crown. '5' is a glint, '0' the side in shade.
FACES = {
    "copper": [
        "..44443..",
        ".4533332.",
        "453324332",
        "433324332",
        "433324322",
        "133333220",
        "012222200",
        ".0101000.",
        "..01000..",
    ],
    "silver": [
        "..44443..",
        ".4533332.",
        "452432432",
        "432432432",
        "432432422",
        "133333220",
        "012222200",
        ".0101000.",
        "..01000..",
    ],
    "gold": [
        "..44443..",
        ".4533332.",
        "452323232",
        "432222232",
        "434444422",
        "133333220",
        "012222200",
        ".0101000.",
        "..01000..",
    ],
}
COINS = [("copper", COPPER), ("silver", SILVER), ("gold", GOLD)]


def coin(name):
    tones = dict(COINS)[name]; out = {}
    for r, row in enumerate(FACES[name]):
        for c, letter in enumerate(row):
            if letter != ".": out[(r, c)] = tones[int(letter)]
    return out


# The same as they stand beside a number, five pixels across.
TINY = [".454.", "45332", "43321", "43221", ".210."]


def tiny(name):
    tones = dict(COINS)[name]
    return {(r, c): tones[int(letter)] for r, row in enumerate(TINY) for c, letter in enumerate(row) if letter != "."}


# an arrow as it lies in its slot, its head to the upper right: a head of stone, a shaft of wood lit along its upper side, two feathers.
ARROW = [
    "..........hH",
    ".........hhg",
    "........hggg",
    ".......hgggj",
    ".......wsgj.",
    "......wsd...",
    ".....wsd....",
    "..Ffwsd.....",
    ".FfwsdR.....",
    "FfwsdRr.....",
    "fwsdRr......",
    ".sdRr.......",
]
ARROW_TONES = {"h": "#e4e9ee", "H": "#ffffff", "g": "#a9b4c2", "j": "#5f6b80", "w": "#e2b375", "s": "#b57b46", "d": "#6f432c", "f": "#f6efe2", "F": "#cfc4b6", "R": "#d8514a", "r": "#8e2f3a"}


def arrow():
    return {(r, c): ARROW_TONES[letter] for r, row in enumerate(ARROW) for c, letter in enumerate(row) if letter != "."}


if __name__ == "__main__":
    from PIL import Image
    pics = [coin("copper"), coin("silver"), coin("gold"), arrow()]
    big = 14; im = Image.new("RGB", (4 * 19 * big, 20 * big), "#3a3f52")
    for k, pic in enumerate(pics):
        for (r, c), tone in pic.items():
            im.paste(tone, ((k * 19 + 2 + c) * big, (2 + r) * big, (k * 19 + 3 + c) * big, (3 + r) * big))
    small = im.resize((im.width // big * 3, im.height // big * 3), Image.NEAREST)
    out = Image.new("RGB", (im.width, im.height + small.height + 10), "#3a3f52"); out.paste(im, (0, 0)); out.paste(small, (0, im.height + 10)); out.save(sys.argv[1])
