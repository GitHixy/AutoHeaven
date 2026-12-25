"""
Generates AutoHeaven's icon (icon.png, 512x512).

Same panel language as AutoPalace and the other GitHixy plugins - deep-navy glass and brass - so they
read as siblings. The subject: Heaven-on-High, a five-storey pagoda in front of the moon with the beacon's light
on top, and the same brass "play" badge for the autopilot.

Run from the repository root:  python tools/make_icon.py
"""
from PIL import Image, ImageDraw, ImageFilter

INK_TOP = (0x1A, 0x24, 0x3A)
INK_BOTTOM = (0x05, 0x08, 0x0F)
GOLD = (0xD6, 0xB0, 0x68)
GOLD_BRIGHT = (0xF6, 0xDE, 0xA2)
GOLD_DEEP = (0x8A, 0x6A, 0x2E)
CRYSTAL = (0x6F, 0xB8, 0xE0)
CRYSTAL_HOT = (0xD8, 0xF2, 0xFF)
LINE = (0x2C, 0x38, 0x4D)

SS = 4
SIZE = 512
CORNER = 112


def S(v):
    return int(round(v * SS))


def layer():
    return Image.new('RGBA', (SIZE * SS, SIZE * SS), (0, 0, 0, 0))


def background():
    img = Image.new('RGBA', (SIZE * SS, SIZE * SS))
    d = ImageDraw.Draw(img)
    for y in range(SIZE * SS):
        t = y / (SIZE * SS - 1)
        c = tuple(int(INK_TOP[i] + (INK_BOTTOM[i] - INK_TOP[i]) * t) for i in range(3))
        d.line([(0, y), (SIZE * SS, y)], fill=c + (255,))
    glow = layer()
    g = ImageDraw.Draw(glow)
    g.ellipse([S(130), S(170), S(382), S(470)], fill=CRYSTAL + (90,))
    glow = glow.filter(ImageFilter.GaussianBlur(S(55)))
    img.alpha_composite(glow)
    return img


def storey(d, y, half, roof):
    """One storey, from its roof's ridge at y: the upturned roof, then the lit wall under it."""
    d.rectangle([S(256 - half + 14), S(y + roof), S(256 + half - 14), S(y + roof + 26)], fill=(0x24, 0x32, 0x4C, 255))
    for x in range(-1, 2):
        d.rectangle([S(256 + x * half * 0.5 - 6), S(y + roof + 6), S(256 + x * half * 0.5 + 6), S(y + roof + 22)], fill=GOLD_BRIGHT + (255,))
    eave = y + roof
    left = [(256 - half * 0.45, y), (256 - half * 0.75, y + roof * 0.62), (256 - half - 22, eave - 12), (256 - half - 6, eave + 4), (256, eave + 4), (256, y)]
    d.polygon([(S(px), S(py)) for px, py in left], fill=CRYSTAL_HOT + (255,))
    d.polygon([(S(512 - px), S(py)) for px, py in left], fill=CRYSTAL + (255,))


def main():
    img = background()

    # The moon behind the tower.
    moon = layer()
    ImageDraw.Draw(moon).ellipse([S(126), S(76), S(386), S(336)], fill=CRYSTAL + (120,))
    img.alpha_composite(moon.filter(ImageFilter.GaussianBlur(S(12))))
    disc = layer()
    ImageDraw.Draw(disc).ellipse([S(136), S(86), S(376), S(326)], fill=(0x22, 0x3A, 0x5A, 255), outline=CRYSTAL_HOT + (210,), width=S(3))
    img.alpha_composite(disc)

    # The pagoda, from the ground up so that each roof covers the storey above it.
    tower = layer()
    td = ImageDraw.Draw(tower)
    for y, half, roof in ((328, 96, 32), (272, 82, 32), (218, 68, 30), (166, 55, 28), (116, 42, 26)):
        storey(td, y, half, roof)
    td.line([(S(256), S(70)), (S(256), S(118))], fill=GOLD + (255,), width=S(6))
    img.alpha_composite(tower)
    light = layer()
    ImageDraw.Draw(light).ellipse([S(232), S(46), S(280), S(94)], fill=GOLD_BRIGHT + (200,))
    img.alpha_composite(light.filter(ImageFilter.GaussianBlur(S(10))))
    top = layer()
    ImageDraw.Draw(top).ellipse([S(247), S(61), S(265), S(79)], fill=GOLD_BRIGHT + (255,))
    img.alpha_composite(top)

    # Brass plinth.
    base = layer()
    bd0 = ImageDraw.Draw(base)
    bd0.rounded_rectangle([S(176), S(384), S(336), S(410)], S(6), fill=GOLD + (255,))
    bd0.rounded_rectangle([S(146), S(408), S(366), S(434)], S(6), fill=GOLD_DEEP + (255,), outline=GOLD + (255,), width=S(3))
    img.alpha_composite(base)

    # Autopilot badge.
    badge = layer()
    bd = ImageDraw.Draw(badge)
    bd.ellipse([S(352), S(352), S(472), S(472)], fill=(0x13, 0x19, 0x26, 255), outline=GOLD + (255,), width=S(8))
    bd.polygon([(S(396), S(380)), (S(396), S(444)), (S(448), S(412))], fill=GOLD_BRIGHT + (255,))
    img.alpha_composite(badge)

    # Rounded panel with a thin border.
    mask = Image.new('L', img.size, 0)
    ImageDraw.Draw(mask).rounded_rectangle([0, 0, SIZE * SS - 1, SIZE * SS - 1], S(CORNER), fill=255)
    out = Image.new('RGBA', img.size, (0, 0, 0, 0))
    out.paste(img, (0, 0), mask)
    ImageDraw.Draw(out).rounded_rectangle([S(3), S(3), SIZE * SS - S(4), SIZE * SS - S(4)], S(CORNER - 3), outline=LINE + (255,), width=S(5))

    out.resize((SIZE, SIZE), Image.LANCZOS).save('icon.png')
    print('icon.png written')


if __name__ == '__main__':
    main()
