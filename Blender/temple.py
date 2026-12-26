"""4. bölüm - Unutulmuş Tapınak: gün batımında bulutların üstünde yüzen kum ve turkuaz tapınak.

blender --background --python Blender/temple.py -- background | loops | sprites | preview
"""
import os
import sys

sys.path.append(os.path.dirname(os.path.abspath(__file__)))
from kit import *

PYRAMID = Vector((-7.9, 7.9, -1.5))
FALLS = ((-10.4, -3.2, "-y"), (3.2, 7.6, "+x"))  # şelalelerin çıktığı yerler


def materials():
    return dict(
        stone=textured("SandStone", "#B98A52", "#E8C48A", scale=3.2, rough=0.85, bump=0.35),
        stone2=textured("SandStone2", "#A87A48", "#D6AE74", scale=3.2, rough=0.85, bump=0.35),
        pale=textured("PaleStone", "#D9BC8A", "#F6E3BC", scale=4, rough=0.8, bump=0.25),
        dark=textured("DarkStone", "#5E4335", "#8A6549", scale=2.4, rough=0.9, bump=0.5),
        rock=textured("TempleRock", "#6B4638", "#A9724E", scale=1.8, rough=0.95, bump=0.6),
        sand=textured("Sand", "#D9A75E", "#F2CE8C", scale=9, rough=0.95, bump=0.2),
        turquoise=textured("Turquoise", "#12868C", "#2FC4BE", scale=6, rough=0.35, metal=0.1, bump=0.1),
        gold=material("Gold", "#E3B04B", rough=0.28, metal=1.0),
        glyph=material("TempleGlyph", "#4FF2E0", emit=3.2),
        leaf=textured("PalmLeaf", "#1E6B4A", "#46A56A", scale=8, rough=0.6, bump=0.1),
        leaf2=textured("PalmLeaf2", "#2A7F53", "#6FBF6B", scale=8, rough=0.6, bump=0.1),
        trunk=textured("PalmTrunk", "#5F4027", "#8E6640", scale=10, rough=0.9, bump=0.5),
        red=textured("Banner", "#8E2F2B", "#B8443A", scale=12, rough=0.8, bump=0.1),
        water=water_material())


# ---------------------------------------------------------------- Parçalar

def hieroglyph(kind, m, size=0.2):
    """Yüzeye kabartma tek işaret (x-z düzleminde, -y yönüne bakar)."""
    gold = m["gold"]
    s = size
    if kind == 0:  # güneş
        ring((0, 0, 0), s * 0.36, s * 0.07, gold, rot=(math.pi / 2, 0, 0), segments=24)
        ball((0, 0, 0), s * 0.13, gold, detail=2)
    elif kind == 1:  # su
        for k in range(3):
            tube([(-s * 0.42 + i * s * 0.12, 0, s * (0.22 - k * 0.22) + (s * 0.07 if i % 2 else 0)) for i in range(8)], s * 0.035, gold)
    elif kind == 2:  # göz
        tube([(s * 0.45 * math.cos(a), 0, s * 0.22 * math.sin(a)) for a in (i * math.pi / 8 for i in range(17))], s * 0.04, gold)
        ball((0, 0, 0), s * 0.12, m["glyph"], detail=2)
        limb((s * 0.05, 0, -s * 0.2), (s * 0.2, 0, -s * 0.46), s * 0.035, gold, verts=6)
    elif kind == 3:  # kum saati
        for a, b in (((-1, 1), (1, 1)), ((1, 1), (-1, -1)), ((-1, -1), (1, -1)), ((1, -1), (-1, 1))):
            limb((a[0] * s * 0.28, 0, a[1] * s * 0.38), (b[0] * s * 0.28, 0, b[1] * s * 0.38), s * 0.04, gold, verts=6)
    elif kind == 4:  # yaşam anahtarı
        ring((0, 0, s * 0.24), s * 0.17, s * 0.045, gold, rot=(math.pi / 2, 0, 0), segments=20)
        limb((0, 0, s * 0.06), (0, 0, -s * 0.44), s * 0.05, gold, verts=6)
        limb((-s * 0.24, 0, -s * 0.04), (s * 0.24, 0, -s * 0.04), s * 0.045, gold, verts=6)
    else:  # basamak
        for k in range(3):
            box((-s * 0.25 + k * s * 0.25, 0, -s * 0.3 + k * s * 0.14), (s * 0.22, s * 0.12, s * (0.2 + k * 0.28)), gold)


def side_point(ox, oy, side, along, z, out=0.0):
    """Adanın görünen iki yan yüzündeki nokta."""
    return (ox + along, oy - 3.15 - out, z) if side == "-y" else (ox + 3.15 + out, oy + along, z)


def side_angle(side):
    return (0, 0, 0 if side == "-y" else math.pi / 2)


def base(ox, oy, index, m, rnd):
    """Taş gövde, altındaki kaya ve yanlardaki hiyeroglif kuşağı."""
    outline = [(-3.1, -3.15), (3.15, -3.15), (3.15, 3.1), (1.8, 3.1), (1.8, 3.78), (-3.78, 3.78), (-3.78, -1.8), (-3.1, -1.8)]
    prism([(ox + x, oy + y) for x, y in outline], -0.22, -0.02, m["pale"], bevel=0.04)
    prism([(ox + x * 0.985, oy + y * 0.985) for x, y in outline], -0.86, -0.22, m["stone2"], bevel=0.03)
    prism([(ox + x * 1.0, oy + y * 1.0) for x, y in outline], -1.02, -0.86, m["pale"], bevel=0.04)
    rock((ox, oy + 0.1, -1.0), 3.35, m["rock"], scale=(0.98, 0.98, 0.72), seed=index * 5 + 2, rough=0.4, flat_top=True)
    for side in ("-y", "+x"):
        with Group() as g:
            box((0, 0, 0), (6.0, 0.05, 0.4), m["turquoise"], bevel=0.01)
            for k in range(13):
                with Group() as sign:
                    hieroglyph(rnd.randint(0, 5), m, 0.34)
                sign.place((-2.76 + k * 0.46, -0.035, 0))
        g.place(side_point(ox, oy, side, 0, -0.54, -0.03), side_angle(side))
    for k in range(12):  # kenardan sarkan kopuk taşlar
        side = rnd.choice(("-y", "+x"))
        p = side_point(ox, oy, side, rnd.uniform(-2.9, 2.9), rnd.uniform(-1.35, -1.05), -0.2)
        box(p, [rnd.uniform(0.25, 0.6) for _ in range(3)], m[rnd.choice(("dark", "stone2"))], rot=[rnd.uniform(-0.3, 0.3) for _ in range(3)], bevel=0.04)


def floor(ox, oy, m, rnd):
    """6x6 oyun alanı: her kare ayrı bir taş."""
    for i in range(6):
        for j in range(6):
            x, y = ox - 2.5 + i, oy - 2.5 + j
            mat = m["stone"] if (i + j) % 2 else m["pale"]
            box((x, y, -0.03 + rnd.uniform(-0.006, 0.006)), (0.965, 0.965, 0.07), mat, rot=(0, 0, rnd.uniform(-0.006, 0.006)), bevel=0.018)
            if rnd.random() < 0.3:  # oyma çerçeve
                for dx, dy, w, d in ((0, 0.33, 0.7, 0.03), (0, -0.33, 0.7, 0.03), (0.33, 0, 0.03, 0.7), (-0.33, 0, 0.03, 0.7)):
                    box((x + dx, y + dy, 0.002), (w, d, 0.012), m["stone2"])
    for _ in range(9):  # köşelere birikmiş kum
        x, y = rnd.uniform(-3.0, -1.6), rnd.uniform(1.5, 3.2)
        ball((ox + x, oy + y, -0.02), rnd.uniform(0.18, 0.45), m["sand"], scale=(1, 1, 0.16), detail=3, smooth=True)


def column(loc, height, m, broken=False):
    x, y, z = loc
    box((x, y, z + 0.1), (0.72, 0.72, 0.2), m["pale"], bevel=0.03)
    cylinder((x, y, z + 0.26), 0.3, 0.14, m["turquoise"], verts=24, bevel=0.02)
    count = max(1, round((height - 0.3) / 0.42))
    for i in range(count):
        cylinder((x, y, z + 0.33 + (i + 0.5) * 0.42), 0.235, 0.41, m["stone"] if i % 2 else m["pale"], verts=16, bevel=0.015)
        if i % 3 == 1:
            ring((x, y, z + 0.33 + (i + 1) * 0.42), 0.24, 0.03, m["gold"], segments=32)
    top = z + 0.33 + count * 0.42
    if broken:
        rock((x + 0.03, y, top), 0.24, m["stone"], scale=(1, 1, 0.5), seed=x + y, detail=2)
        return top
    cylinder((x, y, top + 0.17), 0.24, 0.34, m["turquoise"], verts=16, top=0.42, bevel=0.01)
    for k in range(8):  # lotus yaprakları
        a = k * math.pi / 4
        crystal((x + 0.25 * math.cos(a), y + 0.25 * math.sin(a), top + 0.02), 0.34, 0.06, m["gold"], rot=(-0.45 * math.sin(a), 0.45 * math.cos(a), 0), sides=4)
    box((x, y, top + 0.42), (0.8, 0.8, 0.16), m["pale"], bevel=0.03)
    return top + 0.5


def cat(loc, facing, m, scale=1.0):
    """Oturan kedi heykeli; turkuaz gözleri parlar."""
    with Group() as g:
        box((0, 0.05, 0.1), (0.62, 0.92, 0.2), m["turquoise"], bevel=0.03)
        box((0, 0.05, 0.22), (0.54, 0.84, 0.06), m["gold"], bevel=0.02)
        ball((0, 0.18, 0.5), 0.27, m["dark"], scale=(0.92, 1.05, 1.05), detail=4, smooth=True)
        cylinder((0, -0.02, 0.72), 0.23, 0.72, m["dark"], verts=32, top=0.13, rot=(0.18, 0, 0), smooth=True)
        for side in (-1, 1):
            limb((side * 0.11, -0.15, 0.78), (side * 0.12, -0.24, 0.28), 0.06, m["dark"])
            ball((side * 0.12, -0.3, 0.28), 0.075, m["dark"], scale=(1, 1.3, 0.7), detail=3, smooth=True)
            cylinder((side * 0.115, -0.09, 1.325), 0.085, 0.17, m["dark"], rot=(0, side * 0.2, 0), verts=20, top=0.012)
            cylinder((side * 0.113, -0.125, 1.315), 0.05, 0.12, m["gold"], rot=(0.1, side * 0.2, 0), verts=16, top=0.006)
            ball((side * 0.082, -0.262, 1.16), 0.035, m["glyph"], scale=(1.35, 0.6, 0.9), detail=3, smooth=True)
        ball((0, -0.1, 1.13), 0.185, m["dark"], scale=(1, 0.98, 0.92), detail=4, smooth=True)
        ball((0, -0.25, 1.075), 0.075, m["dark"], scale=(1, 1, 0.75), detail=3, smooth=True)
        ring((0, -0.055, 0.93), 0.155, 0.04, m["gold"], rot=(0.25, 0, 0), segments=32)
        ball((0, -0.22, 0.88), 0.05, m["glyph"], detail=3, smooth=True)
        tube([(0.24, 0.3, 0.3), (0.33, 0.05, 0.3), (0.3, -0.25, 0.3), (0.2, -0.36, 0.32)], 0.045, m["dark"])
    g.place(loc, (0, 0, {"-y": 0, "+x": math.pi / 2, "front": math.pi / 4}[facing]), scale)


def brazier(loc, m, height=0.75):
    """Ayaklı ateş çanağı. Alevi oyunda ayrı çizilir."""
    x, y, z = loc
    box((x, y, z + 0.06), (0.4, 0.4, 0.12), m["pale"], bevel=0.02)
    cylinder((x, y, z + height / 2), 0.1, height, m["stone2"], verts=12, bevel=0.01)
    ring((x, y, z + height * 0.6), 0.11, 0.025, m["gold"], segments=24)
    cylinder((x, y, z + height + 0.08), 0.12, 0.18, m["gold"], verts=24, top=0.27, bevel=0.01)
    cylinder((x, y, z + height + 0.17), 0.23, 0.03, material("Coal", "#2A0F08", rough=0.9), verts=24)
    point_light((x, y, z + height + 0.62), "#FF9A3D", 24, 0.12)
    return (round(x, 3), round(y, 3), round(z + height + 0.17, 3))


def palm(loc, height, m, rnd, scale=1.0):
    """Kavisli gövdeli palmiye."""
    x, y, z = loc
    lean = rnd.uniform(0, 2 * math.pi)
    bend = 0.35 * scale
    points = []
    for i in range(9):
        t = i / 8
        points.append(Vector((x + bend * t * t * math.cos(lean), y + bend * t * t * math.sin(lean), z + height * t)))
    for i, (a, b) in enumerate(zip(points, points[1:])):
        direction = (b - a).to_track_quat("Z", "Y").to_euler()
        cylinder((a + b) / 2, (0.085 - 0.004 * i) * scale, (b - a).length * 1.08, m["trunk"], rot=direction, verts=10, top=(0.11 - 0.005 * i) * scale)
    top = points[-1]
    for k in range(11):
        a = k * 2 * math.pi / 11 + rnd.uniform(-0.15, 0.15)
        length = rnd.uniform(0.75, 1.0) * scale
        droop = rnd.uniform(0.5, 0.95) if k % 2 else rnd.uniform(0.1, 0.45)
        verts, faces = [], []
        steps = 9
        for i in range(steps + 1):
            t = i / steps
            r = length * t
            h = 0.28 * scale * math.sin(t * 2.0) - droop * scale * t * t
            w = 0.15 * scale * math.sin(math.pi * min(1, t * 0.9 + 0.1)) * (0.75 if i % 2 else 1.0) + 0.005
            c = top + Vector((r * math.cos(a), r * math.sin(a), h))
            side = Vector((-math.sin(a), math.cos(a), 0)) * w
            verts += [c - side - Vector((0, 0, w * 0.5)), c + Vector((0, 0, 0)), c + side - Vector((0, 0, w * 0.5))]
            if i:
                n = 3 * i
                faces += [(n - 3, n - 2, n + 1, n), (n - 2, n - 1, n + 2, n + 1)]
        mesh = bpy.data.meshes.new("Leaf")
        mesh.from_pydata([tuple(v) for v in verts], [], faces)
        mesh.materials.append(m["leaf" if k % 2 else "leaf2"])
        leaf = bpy.data.objects.new("Leaf", mesh)
        bpy.context.collection.objects.link(leaf)
    for k in range(3):
        ball(top + Vector((0.09 * math.cos(k * 2.1), 0.09 * math.sin(k * 2.1), -0.08)) * scale if scale == 1 else top, 0.06 * scale, m["trunk"], detail=2, smooth=True)


def pot(loc, scale, mat, m):
    x, y, z = loc
    ball((x, y, z + 0.17 * scale), 0.17 * scale, mat, scale=(1, 1, 1.05), detail=4, smooth=True)
    cylinder((x, y, z + 0.36 * scale), 0.075 * scale, 0.12 * scale, mat, verts=20, top=0.11 * scale)
    ring((x, y, z + 0.2 * scale), 0.168 * scale, 0.015 * scale, m["gold"], segments=32)


def wall(loc, facing, width, height, m, rnd):
    """Taş bloklardan örülmüş, üstü yıkık alçak duvar."""
    with Group() as g:
        rows = round(height / 0.3)
        for r in range(rows):
            x = -width / 2 + (0.18 if r % 2 else 0)
            while x < width / 2 - 0.12:
                w = min(rnd.uniform(0.34, 0.6), width / 2 - x)
                if r < rows - 2 or rnd.random() < 0.6 - 0.25 * (r - rows + 2):
                    box((x + w / 2, rnd.uniform(-0.015, 0.015), 0.15 + r * 0.3), (w - 0.02, 0.34, 0.285), m[rnd.choice(("stone", "stone2", "stone", "pale"))], bevel=0.025)
                x += w
    g.place(loc, (0, 0, {"-y": 0, "+x": math.pi / 2}[facing]))


def banner(loc, facing, m, height=1.1):
    with Group() as g:
        box((0, 0, height / 2), (0.46, 0.03, height), m["red"])
        for z in (0.12, height - 0.1):
            box((0, -0.02, z), (0.46, 0.02, 0.05), m["gold"])
        with Group() as sign:
            hieroglyph(2, m, 0.36)
        sign.place((0, -0.03, height * 0.55))
    g.place(loc, (0, 0, {"-y": 0, "+x": math.pi / 2}[facing]))


def furnish(ox, oy, index, m, rnd):
    """Adanın arka iki kenarındaki süsler. Her ada farklıdır; alevlerin yerlerini döndürür."""
    flames = []
    left, back = ox - 3.4, oy + 3.42
    if index == 0:
        column((left, oy - 1.35, 0), 1.9, m)
        cat((left, oy - 0.25, 0), "+x", m)
        flames.append(brazier((left, oy + 0.7, 0), m))
        wall((left, oy + 1.85, 0), "+x", 1.5, 1.2, m, rnd)
        column((left, back, 0), 2.6, m)
        palm((ox - 2.45, back + 0.1, 0), 1.9, m, rnd, 1.05)
        wall((ox - 1.2, back, 0), "-y", 1.7, 1.5, m, rnd)
        banner((ox - 1.2, back - 0.2, 0.2), "-y", m)
        flames.append(brazier((ox + 0.05, back, 0), m))
        column((ox + 1.15, back, 0), 1.2, m, broken=True)
        pot((ox + 0.52, back - 0.12, 0), 1.0, m["turquoise"], m)
    elif index == 1:
        flames.append(brazier((left, oy - 1.35, 0), m))
        column((left, oy - 0.45, 0), 1.35, m, broken=True)
        pot((left + 0.12, oy + 0.2, 0), 1.1, m["red"], m)
        pot((left - 0.1, oy + 0.55, 0), 0.8, m["turquoise"], m)
        cat((left, oy + 1.3, 0), "+x", m, 1.05)
        palm((left + 0.05, oy + 2.5, 0), 1.5, m, rnd, 0.95)
        column((ox - 2.5, back, 0), 2.1, m)
        wall((ox - 1.35, back, 0), "-y", 1.3, 0.95, m, rnd)
        cat((ox - 0.15, back, 0), "-y", m, 1.05)
        flames.append(brazier((ox + 0.7, back, 0), m))
        column((ox + 1.4, back, 0), 0.8, m, broken=True)
    else:
        column((left, oy - 1.3, 0), 1.3, m, broken=True)
        flames.append(brazier((left, oy - 0.45, 0), m))
        wall((left, oy + 0.7, 0), "+x", 1.4, 1.4, m, rnd)
        banner((left + 0.2, oy + 0.7, 0.2), "+x", m)
        column((left, oy + 1.95, 0), 2.3, m)
        palm((left + 0.05, back - 0.1, 0), 2.2, m, rnd, 1.15)
        column((ox - 2.0, back, 0), 2.7, m)
        cat((ox - 0.95, back, 0), "-y", m, 1.1)
        column((ox + 0.05, back, 0), 2.7, m)
        box((ox - 0.97, back, 3.02), (2.9, 0.62, 0.22), m["pale"], bevel=0.04)
        box((ox - 0.97, back, 3.2), (2.6, 0.52, 0.16), m["turquoise"], bevel=0.03)
        flames.append(brazier((ox + 0.95, back, 0), m))
        pot((ox + 1.45, back - 0.05, 0), 0.9, m["turquoise"], m)
    return flames


def spout(x, y, side, m):
    """Suyun aktığı taş ağız ve şelale."""
    z = -0.62
    with Group() as g:
        box((0, -0.05, 0.05), (1.25, 0.3, 0.72), m["pale"], bevel=0.05)
        box((0, -0.22, 0.0), (0.95, 0.1, 0.42), m["dark"], bevel=0.02)
        box((0, -0.36, -0.23), (1.12, 0.36, 0.1), m["stone"], bevel=0.03)
        for sx in (-1, 1):
            box((sx * 0.55, -0.34, -0.1), (0.12, 0.34, 0.3), m["stone"], bevel=0.03)
        ball((0, -0.24, 0.33), 0.1, m["glyph"], detail=3, smooth=True)
        ring((0, -0.22, 0.33), 0.14, 0.03, m["gold"], rot=(math.pi / 2, 0, 0), segments=32)
        box((0, -0.3, -0.13), (0.95, 0.4, 0.05), m["water"])
    g.place((x, y, z), side_angle(side))
    out = (0, -1, 0) if side == "-y" else (1, 0, 0)
    waterfall(Vector((x, y, z - 0.1)) + Vector(out) * 0.45, out, 0.95, 5.2, m["water"], reach=0.35)


def pyramid(m, rnd):
    """Arkadaki basamaklı piramit, tepesinde güneş mührü."""
    x, y, z = PYRAMID
    rock((x, y, z - 0.1), 4.3, m["rock"], scale=(1, 1, 0.6), seed=31, rough=0.35, flat_top=True)
    prism([(x + 3.5 * math.cos(a), y + 3.5 * math.sin(a)) for a in (i * math.pi / 8 for i in range(16))], z - 0.3, z, m["sand"], bevel=0.05)
    size, level = 5.0, 0.0
    step = 0.52
    for i in range(6):
        box((x, y, z + level + step / 2), (size, size, step), m["stone" if i % 2 else "stone2"], bevel=0.04)
        box((x, y, z + level + step - 0.05), (size + 0.1, size + 0.1, 0.1), m["pale"], bevel=0.03)
        for side in ("-y", "+x"):  # basamaklardaki turkuaz taşlar
            count = int((size - 1.7) / 0.5)
            for k in range(count):
                for s in (-1, 1):
                    along = s * (0.95 + k * 0.5 / 2)
                    if abs(along) < size / 2 - 0.15:
                        p = (x + along, y - size / 2 - 0.005, z + level + 0.22) if side == "-y" else (x + size / 2 + 0.005, y + along, z + level + 0.22)
                        box(p, (0.13, 0.03, 0.13) if side == "-y" else (0.03, 0.13, 0.13), m["turquoise"])
        level += step
        size -= 0.66
    half, total = 2.5, level
    for side in ("-y", "+x"):  # merdivenler
        steps = 24
        with Group() as g:
            for i in range(steps):
                h = total * (i + 1) / steps
                out = half + 0.35 - (half + 0.35 - size / 2 - 0.1) * i / (steps - 1)
                box((0, -out / 2 - 0.05, h - 0.06), (0.86, out, 0.12), m["pale"], bevel=0.01)
            for sx in (-1, 1):
                a = Vector((sx * 0.5, -half - 0.4, 0.12))
                b = Vector((sx * 0.5, -size / 2 - 0.15, total + 0.1))
                limb(a, b, 0.09, m["turquoise"], verts=8)
                ball(a, 0.15, m["gold"], detail=3, smooth=True)
        g.place((x, y, z), side_angle(side))
    top = z + total
    for sx in (-0.55, 0.55):  # tepedeki açık tapınak
        for sy in (-0.55, 0.55):
            cylinder((x + sx, y + sy, top + 0.42), 0.1, 0.84, m["pale"], verts=16, bevel=0.01)
            ring((x + sx, y + sy, top + 0.75), 0.11, 0.025, m["gold"], segments=24)
    box((x, y, top + 0.92), (1.6, 1.6, 0.16), m["turquoise"], bevel=0.03)
    cylinder((x, y, top + 1.22), 0.95, 0.46, m["pale"], rot=(0, 0, math.pi / 4), verts=4, top=0.12, bevel=0.02)
    cylinder((x, y, top + 1.5), 0.13, 0.2, material("SunTip", "#FFC84A", rough=0.4, emit=0.6), rot=(0, 0, math.pi / 4), verts=4, top=0.01)
    crystal((x, y, top + 0.05), 0.72, 0.2, material("TempleHeart", "#5CFFEA", emit=5), sides=6)
    point_light((x + 0.9, y - 0.9, top + 0.5), "#4FF2E0", 90, 0.3)
    cat((x + 2.75, y - 2.75, z), "front", m, 1.2)
    for dx, dy in ((-2.95, -2.75), (2.75, 2.95)):
        cat((x + dx, y + dy, z), "front", m, 1.9)


def sun_disc(m):
    """Gökyüzündeki dev güneş ve saat kadranı."""
    disc = material("TempleSun", "#FFE3A6", emit=1.0)
    obj = cylinder((0, 0, 0), 2.35, 0.01, disc, verts=128)
    basis = Matrix((RIGHT, UP, -FORWARD)).transposed().to_4x4()
    obj.matrix_world = Matrix.Translation(RIGHT * 0 + UP * 7.0 + FORWARD * 57) @ basis
    only_camera(obj)
    sky_clock((0, 7.0), 3.5, "#FFDFA0", 0.75)


def far_ruins(m, rnd):
    """Uzakta yüzen küçük harabeler."""
    for x, y, z, s in ((-15.4, 3.6, 1.7, 0.8), (-2.6, 17.4, 0.7, 0.8), (-9.4, 15.6, 2.4, 0.5), (6.9, 5.2, -2.3, 0.75), (-5.6, -7.0, -2.3, 0.8)):
        with Group() as g:
            rock((0, 0, 0), 1.6, m["rock"], scale=(1, 1, 0.75), seed=x, flat_top=True)
            cylinder((0, 0, 0.02), 1.35, 0.1, m["sand"], verts=24, bevel=0.03)
            column((-0.6, 0.5, 0.05), 1.7, m)
            column((0.4, 0.6, 0.05), 1.7, m)
            box((-0.1, 0.55, 2.25), (1.9, 0.6, 0.18), m["pale"], bevel=0.03)
            column((0.75, -0.45, 0.05), 0.8, m, broken=True)
            palm((-0.75, -0.45, 0.05), 1.2, m, rnd, 0.75)
        g.place((x, y, z), (0, 0, rnd.uniform(-0.3, 0.5)), s)


def cloud_sea(m, rnd):
    white = material("CloudWarm", "#FFE6CC", rough=1.0, emit=0.12)
    for right, up, size in ((-11.2, -3.6, 1.5), (-8.2, -4.1, 1.3), (-5.2, -3.9, 1.1), (-2.0, -4.3, 1.1), (1.6, -4.25, 1.2), (4.9, -3.9, 1.25), (8.0, -4.0, 1.5), (11.0, -3.3, 1.6), (-10.6, 0.6, 0.7), (10.9, 1.2, 0.75), (-4.9, 8.4, 0.55), (5.4, 8.7, 0.6), (-9.6, 8.5, 0.6), (10.4, 8.2, 0.5)):
        cloud(right, up, rnd.uniform(24, 34), size, white, rnd)


def debris():
    """Havada asılı duran taş parçaları (oyunda yavaşça inip kalkar)."""
    rnd = random.Random(6)
    places = ((-13.2, 0.2, 1.4), (-4.5, 3.3, 1.6), (-9.8, -4.4, -0.2), (4.6, 4.2, 0.2), (-4.7, 12.4, 2.2), (4.5, 12.6, 0.0), (-4.3, -4.0, -0.9))
    return [{"Sprite": "debris", "Row": i % 3, "X": x, "Y": y, "Z": z, "Bob": 0.18, "Period": round(rnd.uniform(4.5, 8), 2)} for i, (x, y, z) in enumerate(places)]


def build():
    reset()
    rnd = random.Random(17)
    m = materials()
    yield "Gün batımı ışığı"
    iso_camera(CENTER, WIDTH, HEIGHT)
    key_lights(key="#FFE0B0", key_strength=3.0, fill="#3FC9C9", fill_strength=1.3, ambient="#6FB7C9", ambient_strength=0.45)
    yield "Gökyüzü"
    backdrop("#F2A65A", "#3E9FA0", "#0D4560", center_up=CENTER[1], stars=70, seed=9, star_color="#FFF3D6", clouds="#F7C58A")
    sun_disc(m)
    yield "Bulut denizi"
    cloud_sea(m, rnd)
    yield "Büyük piramit"
    pyramid(m, rnd)
    decor = debris()
    for index, (ox, oy) in enumerate(ISLANDS):
        name = f"Avlu {index + 1}"
        yield f"{name}: taş gövde ve hiyeroglifler"
        base(ox, oy, index, m, rnd)
        yield f"{name}: yer taşları"
        floor(ox, oy, m, rnd)
        yield f"{name}: sütunlar, heykeller, palmiyeler"
        decor += [{"Sprite": "flame", "X": x, "Y": y, "Z": z} for x, y, z in furnish(ox, oy, index, m, rnd)]
    yield "Şelaleler"
    for x, y, side in FALLS:
        spout(x, y, side, m)
    yield "Uzaktaki harabeler"
    far_ruins(m, rnd)
    save_decor(decor)


# ---------------------------------------------------------------- Oyunda hareket eden parçalar

def stage():
    reset()
    key_lights(key="#FFE0B0", key_strength=3.0, fill="#3FC9C9", fill_strength=1.2, ambient="#8FC4D0", ambient_strength=0.55)
    return materials()


def sprites(pack):
    # İtilen taş blok. Off: sönük, Lit: mührün üzerinde (altın ışık)
    def block(m, light):
        with Group() as g:
            box((0, 0, 0.4), (0.84, 0.84, 0.8), m["stone2"], bevel=0.05)
            for z in (0.07, 0.73):
                box((0, 0, z), (0.88, 0.88, 0.12), m["pale"], bevel=0.03)
            box((0, 0, 0.797), (0.56, 0.56, 0.02), m["turquoise"], bevel=0.008)
            for angle in (0, math.pi / 2, math.pi, -math.pi / 2):
                with Group() as face:
                    box((0, -0.425, 0.4), (0.5, 0.02, 0.42), m["turquoise"], bevel=0.006)
                    ring((0, -0.44, 0.4), 0.13, 0.025, light, rot=(math.pi / 2, 0, 0), segments=32)
                    ball((0, -0.44, 0.4), 0.045, light, detail=2)
                face.place((0, 0, 0), (0, 0, angle))
            ring((0, 0, 0.81), 0.17, 0.028, light, segments=40)
            ball((0, 0, 0.81), 0.06, light, scale=(1, 1, 0.5), detail=3, smooth=True)
        return g

    def glowing():
        light = material("BlockLight", "#FFD36B", rough=0.3)
        return light, next(n for n in light.node_tree.nodes if n.type == "BSDF_PRINCIPLED")

    m = stage()
    light, shader = glowing()
    block(m, light)
    shadow_catcher(0, 4)

    def pose_block(row, frame):
        lit = row == "Lit"
        shader.inputs["Base Color"].default_value = rgb("#FFD36B" if lit else "#8A6A3A")
        shader.inputs["Emission Color"].default_value = rgb("#FFC24A")
        shader.inputs["Emission Strength"].default_value = 4.5 if lit else 0.0
    quality(128, transparent=True)
    pack.sheet("block", ["Off", "Lit"], 1, pose_block, (0, 0, 0.36), 256, 272)

    # Bulmaca çözülünce blok zemine gömülür; zeminin altı görünmez (holdout)
    m = stage()
    light, shader = glowing()
    pose_block("Lit", 0)
    group = block(m, light)
    bpy.context.view_layer.update()
    start = [(o, o.matrix_world.copy()) for o in group.objects]
    bpy.ops.mesh.primitive_plane_add(size=6, location=(0, 0, 0.0))
    bpy.context.object.is_holdout = True

    def pose_sink(row, frame):
        t = (frame + 1) / 12
        for obj, matrix in start:
            obj.matrix_world = Matrix.Translation((0, 0, -0.795 * t * t * (3 - 2 * t))) @ matrix
    quality(72, transparent=True)
    pack.sheet("block_sink", None, 12, pose_sink, (0, 0, 0.36), 256, 272, fps=14)

    # Yerdeki mühür
    m = stage()
    light = material("SealLight", "#4FF2E0", rough=0.3)
    seal_shader = next(n for n in light.node_tree.nodes if n.type == "BSDF_PRINCIPLED")
    box((0, 0, 0.012), (0.9, 0.9, 0.03), m["turquoise"], bevel=0.01)
    box((0, 0, 0.022), (0.74, 0.74, 0.03), m["dark"], bevel=0.01)
    ring((0, 0, 0.04), 0.28, 0.022, light, segments=48)
    ring((0, 0, 0.04), 0.1, 0.02, light, segments=32)
    for k in range(8):
        a = k * math.pi / 4
        limb((0.15 * math.cos(a), 0.15 * math.sin(a), 0.04), (0.24 * math.cos(a), 0.24 * math.sin(a), 0.04), 0.012, light, verts=6)
    for sx in (-1, 1):
        for sy in (-1, 1):
            box((sx * 0.4, sy * 0.4, 0.035), (0.1, 0.1, 0.03), m["gold"], bevel=0.008)

    def pose_seal(row, frame):
        pulse = 0.5 + 0.5 * math.sin(2 * math.pi * frame / 16)
        seal_shader.inputs["Base Color"].default_value = rgb("#4FF2E0")
        seal_shader.inputs["Emission Color"].default_value = rgb("#4FF2E0")
        seal_shader.inputs["Emission Strength"].default_value = 0.7 + 2.6 * pulse
    quality(64, transparent=True)
    pack.sheet("seal", None, 16, pose_seal, (0, 0, 0), 240, 136, fps=10)

    # Yolu kapatan sütunlar
    m = stage()
    rnd = random.Random(12)
    variants = []
    with Group() as g:
        column((0, 0, 0), 0.75, m, broken=True)
    variants.append(g)
    with Group() as g:  # küçük dikilitaş
        box((0, 0, 0.08), (0.74, 0.74, 0.16), m["pale"], bevel=0.03)
        cylinder((0, 0, 0.55), 0.36, 0.8, m["stone"], verts=4, top=0.25, rot=(0, 0, math.pi / 4))
        cylinder((0, 0, 1.04), 0.25, 0.2, m["gold"], verts=4, top=0.01, rot=(0, 0, math.pi / 4))
        for angle in (0, math.pi / 2):
            with Group() as sign:
                hieroglyph(2, m, 0.34)
            sign.place((0, 0, 0), (-0.1, 0, 0))
            sign.place((0, -0.235, 0.6))
            move(sign.objects, Matrix.Rotation(angle, 4, "Z"))
    variants.append(g)
    with Group() as g:  # yıkıntı
        for k in range(9):
            a = k * 2.4
            r = 0.06 + 0.03 * k
            box((r * math.cos(a), r * math.sin(a), 0.14 + (0.3 if k < 3 else 0.0)), [rnd.uniform(0.24, 0.4) for _ in range(3)], m[rnd.choice(("stone", "stone2", "pale"))], rot=[rnd.uniform(-0.5, 0.5) for _ in range(3)], bevel=0.03)
        box((0.05, 0, 0.62), (0.3, 0.3, 0.3), m["turquoise"], rot=(0.4, 0.3, 0.5), bevel=0.03)
    variants.append(g)
    shadow_catcher(0, 4)

    def pose_pillar(row, frame):
        for i, group in enumerate(variants):
            for obj in group.objects:
                obj.hide_render = i != frame
    quality(128, transparent=True)
    pack.sheet("pillar", None, 3, pose_pillar, (0, 0, 0.45), 256, 320)

    # Köprü taşları
    m = stage()
    variants = []
    for k in range(3):
        with Group() as g:
            box((0, 0, -0.09), (0.86, 1.06, 0.16), m["pale" if k % 2 else "stone"], bevel=0.035)
            box((0, 0, -0.005), (0.6, 0.8, 0.012), m["stone2"], bevel=0.004)
            for side in (-1, 1):
                box((0, side * 0.46, -0.003), (0.7, 0.05, 0.014), m["glyph"])
            rock((0.05 * (k - 1), 0, -0.17), 0.36, m["rock"], scale=(1, 1.15, 0.65), seed=k + 40, flat_top=True, detail=3)
        variants.append(g)
    bpy.context.view_layer.update()
    first = [[(o, o.matrix_world.copy()) for o in g.objects] for g in variants]

    def pose_bridge(row, frame):
        turn = Matrix.Rotation(0 if row == "x" else math.pi / 2, 4, "Z")
        for i, group in enumerate(first):
            for obj, matrix in group:
                obj.hide_render = i != frame
                obj.matrix_world = turn @ matrix
    quality(96, transparent=True)
    pack.sheet("bridge", ["x", "y"], 3, pose_bridge, (0, 0, -0.16), 288, 208)

    # Havada asılı taşlar
    m = stage()
    pieces = [rock((0, 0, 0), 0.3, m["rock"], scale=(1, 0.8, 0.9), seed=3, detail=3),
              box((0, 0, 0), (0.42, 0.34, 0.3), m["stone"], rot=(0.4, 0.5, 0.3), bevel=0.04),
              cylinder((0, 0, 0), 0.2, 0.36, m["pale"], rot=(0.9, 0.3, 0), verts=16, bevel=0.02)]

    def pose_debris(row, frame):
        for i, piece in enumerate(pieces):
            piece.hide_render = i != int(row)
    quality(96, transparent=True)
    pack.sheet("debris", ["0", "1", "2"], 1, pose_debris, (0, 0, 0), 144, 144)


def main():
    pack = Pack("Scenes/Temple", "scene")
    jobs = arguments() or ["background", "loops", "sprites"]
    if {"background", "preview", "loops"} & set(jobs):
        open_or_build("Temple", build)
    if "background" in jobs or "preview" in jobs:
        render_background(pack)
    if "loops" in jobs:
        for i, (x, y, side) in enumerate(FALLS):
            left, top = pixel((x, y, -0.5))
            render_loop(pack, f"waterfall{i + 1}", (left - 190 - (60 if side == "-y" else -60), top - 60, 380, 860), 24, pose_water, fps=12, samples=40)
    if "sprites" in jobs:
        sprites(pack)


if __name__ == "__main__":
    main()
