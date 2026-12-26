"""2. bölüm - Zaman Küpü: Tik dev bir küpün içinde hapistir; zemin ve iki duvar üç bulmacadır.

blender --background --python Blender/cube.py -- background | discs | sprites | preview
"""
import os
import sys

sys.path.append(os.path.dirname(os.path.abspath(__file__)))
from kit import *

# Ölçüler CubeScene.cs ile aynıdır
C = 6.4            # küpün iç kenarı
PITCH = 1.3        # disk aralığı
FLOOR_U, FLOOR_V = 0.2, 1.0      # zemindeki ızgaranın başlangıcı (x, y)
LEFT_U, LEFT_V = 1.0, 0.6        # sol duvar (y, z)
RIGHT_U, RIGHT_V = 0.2, 0.6      # sağ duvar (x, z)
HATCH = (4.1, 4.5)               # kapının ortası (x, z), sağ duvarda
CENTER = (4.525, 2.55)

FACES = {  # yüz: (yüzeydeki (u, v, derinlik) noktasını dünyaya çeviren fonksiyon, normal)
    "floor": (lambda u, v, d=0: (u, v, d), (0, 0, 1)),
    "left": (lambda u, v, d=0: (d, u, v), (1, 0, 0)),
    "right": (lambda u, v, d=0: (u, C - d, v), (0, -1, 0))}


def face_matrix(face):
    """Yerel x = u, y = v, z = yüzeyden dışarı."""
    point, normal = FACES[face]
    origin = Vector(point(0, 0))
    u, v = Vector(point(1, 0)) - origin, Vector(point(0, 1)) - origin
    return Matrix.Translation(origin) @ Matrix((u, v, Vector(normal))).transposed().to_4x4()


def materials():
    return dict(
        wall=textured("CubeWall", "#2A3A74", "#4A63B4", scale=2.6, rough=0.42, metal=0.35, bump=0.12),
        plate=textured("CubePlate", "#3A4C8E", "#6178C6", scale=5, rough=0.36, metal=0.4, bump=0.1),
        dark=material("CubeDark", "#0E1430", rough=0.5, metal=0.4),
        metal=material("CubeMetal", "#7C8BC4", rough=0.25, metal=0.95),
        gold=material("Gold", "#E3B04B", rough=0.28, metal=1.0),
        cyan=material("NeonCyan", "#38D6FF", emit=5),
        violet=material("NeonViolet", "#A855FF", emit=5),
        soft=material("ConduitOff", "#4A5A92", rough=0.3, metal=0.6))


def panel(face, u, v, w, h, mat, lift=0.0, thick=0.08, bevel=0.03):
    """Yüzeye yapışık plaka; (u, v) plakanın ortası."""
    with Group() as g:
        box((u, v, lift + thick / 2), (w, h, thick), mat, bevel=bevel)
    move(g.objects, face_matrix(face))


def socket(face, u, v, m):
    """Diskin oturduğu yuva: köşeleri vidalı kare plaka ve halka."""
    with Group() as g:
        box((u, v, 0.03), (PITCH - 0.05, PITCH - 0.05, 0.06), m["plate"], bevel=0.025)
        cylinder((u, v, 0.062), 0.615, 0.012, m["dark"], verts=64)
        ring((u, v, 0.065), 0.625, 0.022, m["metal"], segments=64)
        for sx in (-1, 1):
            for sy in (-1, 1):
                cylinder((u + sx * 0.54, v + sy * 0.54, 0.07), 0.035, 0.03, m["gold"], verts=6)
    move(g.objects, face_matrix(face))


def conduit(face, points, m):
    """Enerjinin yüzler arasında aktığı oluk. Parlak hâlini oyun çizer."""
    with Group() as g:
        for (u1, v1), (u2, v2) in zip(points, points[1:]):
            limb((u1, v1, 0.05), (u2, v2, 0.05), 0.06, m["soft"])
            ball((u2, v2, 0.05), 0.075, m["metal"], detail=3, smooth=True)
    move(g.objects, face_matrix(face))


def build():
    reset()
    rnd = random.Random(7)
    m = materials()
    yield "Işıklar"
    iso_camera(CENTER, WIDTH, HEIGHT)
    key_lights(key="#EAF1FF", key_strength=3.3, fill="#A855FF", fill_strength=1.5, ambient="#4F6BD8", ambient_strength=0.8)
    point_light((4.1, 4.9, 4.4), "#FFB45C", 70, 0.4)  # kapıdan sızan sıcak ışık
    point_light((5.6, 0.8, 2.2), "#C77DFF", 45, 0.4)
    sun((-0.7, 0.5, 0.4), "#38D6FF", 0.7, angle=25)
    yield "Boyutlar arası boşluk"
    backdrop("#050816", "#0F2350", "#3A1F78", center_up=CENTER[1], center_right=CENTER[0], stars=380, seed=11, star_color="#CFE8FF", clouds="#2E8FBF")
    yield "Arkadaki iç içe küpler (tesserakt)"
    tesseract(m)

    yield "Küpün zemini"
    t = 0.55
    box((C / 2, C / 2, -t / 2), (C + 2 * t, C + 2 * t, t), m["wall"], bevel=0.06)
    yield "Sol duvar"
    box((-t / 2, C / 2, C / 2 - t / 2), (t, C + 2 * t, C + t), m["wall"], bevel=0.06)
    yield "Sağ duvar"
    box((C / 2, C + t / 2, C / 2 - t / 2), (C + 2 * t, t, C + t), m["wall"], bevel=0.06)
    yield "Neon kenarlar"
    edges(m, t)
    yield "Dış kabuktaki paneller"
    shell(m, t, rnd)

    for face, u0, v0, title in (("floor", FLOOR_U, FLOOR_V, "Zemin"), ("left", LEFT_U, LEFT_V, "Sol duvar"), ("right", RIGHT_U, RIGHT_V, "Sağ duvar")):
        yield f"{title}: disk yuvaları"
        for i in range(4):
            for j in range(4):
                if face == "right" and i >= 2 and j >= 2:
                    continue  # kapının yeri
                socket(face, u0 + (i + 0.5) * PITCH, v0 + (j + 0.5) * PITCH, m)
    yield "Yürüme şeritleri"
    lanes(m)
    yield "Enerji kaynağı ve oluklar"
    source(m)
    y1, z1 = FLOOR_V + 2.5 * PITCH, LEFT_V + 2.5 * PITCH
    conduit("floor", [(FLOOR_U, y1), (0.02, y1)], m)
    conduit("left", [(y1, 0.02), (y1, LEFT_V)], m)
    conduit("left", [(LEFT_U + 4 * PITCH, z1), (C - 0.02, z1)], m)
    conduit("right", [(0.02, z1), (RIGHT_U, z1)], m)
    yield "Kaçış kapısı"
    hatch_frame(m)
    yield "Duvarlardaki saat kabartmaları"
    engravings(m)
    yield "Çevrede süzülen küpler"
    outside_cubes(m, rnd)
    yield "Kırık cam parçaları"
    shards(rnd)
    save_decor(minicubes())


def edges(m, t):
    """Küpün kesik kenarlarını ve iç köşelerini izleyen ışık çizgileri."""
    e = 0.035
    top = C + 0.01
    lines = [((C + t, -t, 0.02), (C + t, C + t, 0.02), "cyan"), ((-t, -t, 0.02), (C + t, -t, 0.02), "cyan"),
             ((-t, -t, top), (-t, C + t, top), "violet"), ((-t, C + t, top), (C + t, C + t, top), "violet"),
             ((-t, -t, 0.02), (-t, -t, top), "violet"), ((C + t, C + t, 0.02), (C + t, C + t, top), "violet")]
    for a, b, color in lines:
        limb(a, b, e, m[color], verts=8)
    for a, b in (((0.05, 0, 0.05), (0.05, C - 0.05, 0.05)), ((0, C - 0.05, 0.05), (C, C - 0.05, 0.05)), ((0.05, C - 0.05, 0), (0.05, C - 0.05, C))):
        limb(a, b, 0.045, m["metal"], verts=10)
        limb(Vector(a) + Vector((0.03, -0.03, 0.03)), Vector(b) + Vector((0.03, -0.03, 0.03)), 0.02, m["cyan"], verts=8)
    for corner in ((C + t, -t, 0), (-t, -t, 0), (C + t, C + t, 0), (-t, -t, C), (-t, C + t, C), (C + t, C + t, C)):
        box(corner, (0.26, 0.26, 0.26), material("CornerGold", "#F2B84B", rough=0.45, metal=0.2), bevel=0.04)
    for z in (1.4, 4.6):
        point_light((0.5, C - 0.5, z), "#38D6FF", 35, 0.3)


def shell(m, t, rnd):
    """Zeminin görünen iki ön kenarındaki paneller ve borular."""
    for i in range(8):
        w = (C + 2 * t) / 8
        for side in ("front", "right"):
            c = -t + (i + 0.5) * w
            loc = (c, -t - 0.01, -t / 2) if side == "front" else (C + t + 0.01, c, -t / 2)
            size = (w - 0.12, 0.05, t - 0.16) if side == "front" else (0.05, w - 0.12, t - 0.16)
            box(loc, size, m["plate"], bevel=0.015)
            if rnd.random() < 0.5:
                loc = (c, -t - 0.05, -t / 2) if side == "front" else (C + t + 0.05, c, -t / 2)
                size = (0.3, 0.02, 0.05) if side == "front" else (0.02, 0.3, 0.05)
                box(loc, size, m[rnd.choice(("cyan", "violet"))])
    for i in range(4):  # altındaki enerji çekirdeği
        box((C / 2, C / 2, -t - 0.18 - i * 0.34), (C - 1.0 - i * 1.5, C - 1.0 - i * 1.5, 0.3), m["wall"] if i % 2 else m["dark"], bevel=0.05)
        s = (C - 1.0 - i * 1.5) / 2
        for a, b in (((-s, -s), (s, -s)), ((s, -s), (s, s))):
            limb((C / 2 + a[0], C / 2 + a[1], -t - 0.34 - i * 0.34), (C / 2 + b[0], C / 2 + b[1], -t - 0.34 - i * 0.34), 0.022, m["violet"], verts=6)


def lanes(m):
    """Tik'in durduğu ön şeritler."""
    for i in range(6):
        panel("floor", 0.5 + i * 1.08, 0.5, 1.02, 0.9, m["plate"], thick=0.05, bevel=0.02)
        for k in range(3):
            panel("floor", 0.5 + i * 1.08, 0.25 + k * 0.25, 0.7, 0.05, m["dark"], lift=0.045, thick=0.015, bevel=0.004)
    for i in range(5):
        panel("floor", 5.9, 1.55 + i * 1.08, 0.9, 1.02, m["plate"], thick=0.05, bevel=0.02)
    for i in range(5):
        panel("left", 0.5, 0.75 + i * 1.12, 0.86, 1.05, m["plate"], thick=0.05, bevel=0.02)
        panel("right", 5.9, 0.75 + i * 1.12, 0.86, 1.05, m["plate"], thick=0.05, bevel=0.02)


def source(m):
    """Enerjinin çıktığı kristal kaynak (zeminin sağ kenarı)."""
    y = FLOOR_V + 0.5 * PITCH
    x = 5.95
    cylinder((x, y, 0.12), 0.36, 0.16, m["dark"], verts=8, bevel=0.03)
    ring((x, y, 0.2), 0.3, 0.04, m["gold"], segments=48)
    crystal((x, y, 0.18), 0.72, 0.17, material("SourceCrystal", "#6FE8FF", emit=2.6), sides=6)
    for i in range(4):
        a = i * math.pi / 2 + 0.6
        crystal((x + 0.17 * math.cos(a), y + 0.17 * math.sin(a), 0.18), 0.34, 0.07, material("SourceCrystal", "#6FE8FF", emit=2.6),
                rot=(-0.45 * math.sin(a), 0.45 * math.cos(a), 0))
    conduit("floor", [(x - 0.3, y), (FLOOR_U + 4 * PITCH, y)], m)
    point_light((x - 0.3, y - 0.3, 0.9), "#6FE8FF", 30, 0.2)


def hatch_frame(m):
    """Yuvarlak kapının çerçevesi. Kapının kanatları ayrı bir animasyondur (hatch)."""
    u, v = HATCH
    with Group() as g:
        box((u, v, 0.03), (2 * PITCH - 0.06, 2 * PITCH - 0.06, 0.06), m["plate"], bevel=0.03)
        ring((u, v, 0.08), 1.14, 0.11, m["gold"], segments=96)
        ring((u, v, 0.12), 1.02, 0.03, m["violet"], segments=96)
        for i in range(24):
            a = i * math.pi / 12
            box((u + 1.14 * math.cos(a), v + 1.14 * math.sin(a), 0.17), (0.06, 0.05, 0.06), m["metal"], rot=(0, 0, a), bevel=0.01)
        for sx in (-1, 1):
            for sy in (-1, 1):
                cylinder((u + sx * 1.08, v + sy * 1.08, 0.08), 0.08, 0.08, m["gold"], verts=6, bevel=0.01)
        cylinder((u, v, 0.062), 1.03, 0.02, m["dark"], verts=96)
        limb((u + 0.5 * PITCH, v - PITCH, 0.05), (u + 0.5 * PITCH, v - 0.96, 0.05), 0.06, m["soft"])
    move(g.objects, face_matrix("right"))


def engravings(m):
    """Duvarların üst boşluklarına kazınmış ince saat çizgileri."""
    for face, u, v, r in (("left", 3.6, 6.12, 0.17), ("right", 2.8, 6.12, 0.17)):
        with Group() as g:
            for i in range(9):
                ring((u - 2.0 + i * 0.5, v, 0.01), r * (1 if i % 4 == 0 else 0.45), 0.014, m["gold"] if i % 4 == 0 else m["metal"], segments=32)
                if i % 4 == 0:
                    limb((u - 2.0 + i * 0.5, v, 0.02), (u - 2.0 + i * 0.5, v + 0.11, 0.02), 0.011, m["gold"], verts=6)
                    limb((u - 2.0 + i * 0.5, v, 0.02), (u - 1.92 + i * 0.5, v, 0.02), 0.011, m["gold"], verts=6)
        move(g.objects, face_matrix(face))


def tesseract(m):
    """Küpün arkasında, birbirine bağlı iç içe iki tel küp."""
    faint = material("TesseractLine", "#4FA8FF", emit=0.85)
    fainter = material("TesseractLine2", "#8A5BFF", emit=0.75)
    center = RIGHT * CENTER[0] + UP * (CENTER[1] + 0.2) + FORWARD * 40
    rotation = Euler((0.35, 0.3, 0.6)).to_matrix()
    outer = [center + rotation @ Vector((x, y, z)) * 5.4 for x in (-1, 1) for y in (-1, 1) for z in (-1, 1)]
    inner = [center + rotation @ Vector((x, y, z)) * 3.6 for x in (-1, 1) for y in (-1, 1) for z in (-1, 1)]
    for points, mat, r in ((outer, faint, 0.017), (inner, fainter, 0.014)):
        for a in range(8):
            for bit in (1, 2, 4):
                if not a & bit:
                    only_camera(limb(points[a], points[a | bit], r, mat, verts=6))
    for a, b in zip(outer, inner):
        only_camera(limb(a, b, 0.01, fainter, verts=6))


def neon_cube(loc, size, m, rot=(0, 0, 0), neon="cyan"):
    with Group() as g:
        box((0, 0, 0), (1, 1, 1), m["wall"], bevel=0.05)
        for axis in range(3):
            for s in (-1, 1):
                p = [0, 0, 0]
                p[axis] = s * 0.5
                dims = [0.66, 0.66, 0.66]
                dims[axis] = 0.05
                box(p, dims, m["plate"], bevel=0.02)
        h = 0.5
        for a in range(8):
            c = [h if a & b else -h for b in (1, 2, 4)]
            for k, bit in enumerate((1, 2, 4)):
                if not a & bit:
                    d = list(c)
                    d[k] = h
                    limb(c, d, 0.014, m[neon], verts=6)
    g.place(loc, rot, size)
    return g


def outside_cubes(m, rnd):
    """Boşluktaki büyük küpler: aynı hapishaneden başkaları da var."""
    for x, y, z, size, neon in ((-7.6, 2.6, 0.2, 2.3, "violet"), (-4.6, -3.2, -1.4, 1.5, "cyan"), (10.8, 9.4, -2.2, 2.2, "cyan"),
                                (3.2, 13.6, 2.0, 1.9, "violet"), (12.6, 5.2, -3.8, 1.2, "violet"), (-9.8, 6.4, 3.0, 1.2, "cyan"),
                                (7.0, 14.4, -1.2, 1.1, "cyan"), (-3.4, -5.6, 0.6, 0.8, "violet"), (-2.2, 9.8, 5.0, 0.9, "cyan"), (1.4, 12.4, 6.4, 0.8, "violet")):
        neon_cube((x, y, z), size, m, rot=(rnd.uniform(-0.5, 0.5), rnd.uniform(-0.5, 0.5), rnd.uniform(0, 1.5)), neon=neon)


def shards(rnd):
    """Tik içeri düştüğünde kırılan ön camın parçaları."""
    glass = bpy.data.materials.new("ShardGlass")
    glass.use_nodes = True
    shader = next(n for n in glass.node_tree.nodes if n.type == "BSDF_PRINCIPLED")
    shader.inputs["Base Color"].default_value = rgb("#8FD8FF")
    shader.inputs["Roughness"].default_value = 0.08
    shader.inputs["Alpha"].default_value = 0.35
    shader.inputs["Emission Color"].default_value = rgb("#38BDF8")
    shader.inputs["Emission Strength"].default_value = 0.25
    for i in range(26):
        s = rnd.uniform(0.1, 0.34)
        points = [(s * rnd.uniform(0.6, 1.2) * math.cos(a), s * rnd.uniform(0.6, 1.2) * math.sin(a), 0) for a in (0, 2.0, 4.1)]
        mesh = bpy.data.meshes.new("Shard")
        mesh.from_pydata(points, [], [(0, 1, 2)])
        mesh.materials.append(glass)
        obj = bpy.data.objects.new("Shard", mesh)
        along = rnd.uniform(-0.5, 7.0)
        out = rnd.uniform(0.9, 2.2)
        obj.location = (along, -0.55 - out, rnd.uniform(-1.2, 1.6)) if i % 2 else (C + 0.55 + out, along, rnd.uniform(-1.8, 0.4))
        obj.rotation_euler = [rnd.uniform(0, 3) for _ in range(3)]
        bpy.context.collection.objects.link(obj)
        solid = obj.modifiers.new("Kalınlık", "SOLIDIFY")
        solid.thickness = 0.025


def minicubes():
    """Oyunda küpün çevresinde dönen küçük küpler."""
    rnd = random.Random(4)
    items = []
    for i, (x, y, z) in enumerate(((-3.0, 0.6, 3.6), (-3.4, 3.4, 6.2), (2.0, 10.2, 5.6), (8.6, 8.0, 1.0), (9.0, 2.0, -1.0), (3.0, -3.0, -0.4), (-1.8, -2.6, 1.6), (6.4, 10.8, 3.4))):
        items.append({"Sprite": "minicube", "Row": i % 2, "X": x, "Y": y, "Z": z, "Bob": round(rnd.uniform(0.15, 0.4), 2), "Period": round(rnd.uniform(5, 9), 2)})
    return items


# ---------------------------------------------------------------- Oyunda hareket eden parçalar

SIDES = {"Straight": ("up", "down"), "Corner": ("up", "right"), "Tee": ("up", "right", "left"), "Cross": ("up", "right", "down", "left")}
VECTORS = {"up": (0, 1), "right": (1, 0), "down": (0, -1), "left": (-1, 0)}


def disc_parts(face):
    """Tek bir disk. Dönen kök nesneyi ve verilen tür/dönüş için onu hazırlayan fonksiyonu döndürür."""
    body = material("DiscBody", "#26346E", rough=0.45, metal=0.1)
    groove = material("DiscGroove", "#070B1E", rough=0.7)
    off = material("DiscChannel", "#A3B1EA", rough=0.35, metal=0.1)
    lit_material = material("DiscChannelLit", "#7DF3FF", emit=3.6)
    rim = material("DiscRim", "#7C8BC4", rough=0.3, metal=0.4)
    gold = material("Gold", "#E3B04B", rough=0.28, metal=1.0)
    root = bpy.data.objects.new("Root", None)
    bpy.context.collection.objects.link(root)
    cylinder((0, 0, 0.05), 0.585, 0.10, body, verts=96, bevel=0.018, parent=root)
    ring((0, 0, 0.1), 0.555, 0.016, rim, segments=96, parent=root)
    kinds, channels = {}, []
    for name, sides in SIDES.items():
        parts = kinds[name] = []
        for side in sides:
            x, y = VECTORS[side]
            w, d = (0.32, 0.575) if x == 0 else (0.575, 0.32)
            parts.append(box((x * 0.2875, y * 0.2875, 0.1), (w, d, 0.012), groove, parent=root))
            w, d = (0.18, 0.57) if x == 0 else (0.57, 0.18)
            channels.append(box((x * 0.285, y * 0.285, 0.112), (w, d, 0.02), off, bevel=0.006, parent=root))
            parts.append(channels[-1])
        parts.append(cylinder((0, 0, 0.104), 0.21, 0.018, groove, verts=48, parent=root))
        channels.append(cylinder((0, 0, 0.116), 0.135, 0.02, off, verts=48, parent=root))
        parts.append(channels[-1])
        parts.append(ring((0, 0, 0.116), 0.19, 0.02, gold, segments=48, parent=root))
    base = face_matrix(face)
    base.translation = (0, 0, 0)

    def pose(row, frame, place=(0, 0, 0)):
        kind, lit = row.removesuffix("Lit"), row.endswith("Lit")
        for name, parts in kinds.items():
            for part in parts:
                part.hide_render = part.hide_viewport = name != kind
        for channel in channels:
            channel.data.materials[0] = lit_material if lit else off
        root.matrix_world = Matrix.Translation(place) @ base @ Matrix.Rotation(-2 * math.pi * frame / 24, 4, "Z")  # saat yönü
    return root, pose


def show_discs():
    """Stüdyo için: diskleri küpün içinde yerlerine dizer (kaydedilmez, render bunları ayrı çeker)."""
    rnd = random.Random(3)
    for face, u0, v0 in (("floor", FLOOR_U, FLOOR_V), ("left", LEFT_U, LEFT_V), ("right", RIGHT_U, RIGHT_V)):
        for i in range(4):
            for j in range(4):
                if face == "right" and i >= 2 and j >= 2:
                    continue
                pose = disc_parts(face)[1]
                row = rnd.choice(list(SIDES)) + ("Lit" if j == 1 else "")
                pose(row, 6 * rnd.randrange(4), FACES[face][0](u0 + (i + 0.5) * PITCH, v0 + (j + 0.5) * PITCH, 0.05))


def discs(pack):
    """Döner diskler: 3 yüz x 4 tür x (sönük, enerjili) x 24 dönüş karesi."""
    for face, size, center in (("floor", (232, 136), (0, 0, 0.05)), ("left", (160, 208), (0.05, 0, 0)), ("right", (160, 208), (0, -0.05, 0))):
        reset()
        key_lights(key="#EAF1FF", key_strength=2.8, fill="#A855FF", fill_strength=1.0, ambient="#8FA2F0", ambient_strength=0.8)
        pose = disc_parts(face)[1]
        period = {"Straight": 12, "Cross": 6}
        rows = [k + s for s in ("", "Lit") for k in SIDES]
        quality(40, transparent=True)
        pack.sheet("disc_" + face, rows, 24, pose, center, *size, fps=60, period=lambda row: period.get(row.removesuffix("Lit"), 24))


def sprites(pack):
    # Kapı: sekiz bıçaklı diyafram açılır, arkasında portal belirir
    from shared import swirl_material
    for name, frames in (("hatch", 16), ("hatch_open", 24)):
        reset()
        m = materials()
        key_lights(key="#EAF1FF", key_strength=2.6, fill="#A855FF", fill_strength=1.1, ambient="#6F86E8", ambient_strength=0.6)
        blade_mat = textured("Blade", "#54639F", "#8391CC", scale=6, rough=0.28, metal=0.8, bump=0.05)
        swirl, phase = swirl_material()
        world = face_matrix("right")
        world.translation = (0, 0, 0)
        with Group() as g:
            bpy.ops.mesh.primitive_circle_add(vertices=96, radius=1.0, fill_type="NGON", location=(0, 0, 0.074))
            bpy.context.object.data.materials.append(swirl)
        move(g.objects, world)
        # Çerçevenin dışına taşan bıçaklar görünmesin
        mesh = bpy.data.meshes.new("Mask")
        count = 96
        verts = [(r * math.cos(2 * math.pi * i / count), r * math.sin(2 * math.pi * i / count), 0.12) for r in (0.99, 4.0) for i in range(count)]
        mesh.from_pydata(verts, [], [(i, (i + 1) % count, count + (i + 1) % count, count + i) for i in range(count)])
        mask = bpy.data.objects.new("Mask", mesh)
        mask.is_holdout = True
        mask.matrix_world = world
        bpy.context.collection.objects.link(mask)
        blades = []
        for i in range(8):
            a = i * math.pi / 4
            pivot = bpy.data.objects.new("Pivot", None)
            bpy.context.collection.objects.link(pivot)
            local = Matrix.Rotation(a, 4, "Z") @ Matrix.Translation((1.06, 0, 0.08 + i * 0.002))
            bmesh_ = bpy.data.meshes.new("Blade")
            pts = [(0.05, -0.55), (0.05, 0.5), (-0.55, 0.42), (-1.12, 0.0), (-0.75, -0.42)]
            v = [(x, y, z) for z in (0, 0.02) for x, y in pts]
            n = len(pts)
            bmesh_.from_pydata(v, [], [tuple(range(n))[::-1], tuple(range(n, 2 * n))] + [(k, (k + 1) % n, n + (k + 1) % n, n + k) for k in range(n)])
            bmesh_.materials.append(blade_mat)
            blade = bpy.data.objects.new("Blade", bmesh_)
            blade.parent = pivot
            bpy.context.collection.objects.link(blade)
            blades.append((pivot, local))

        def pose(row, frame):
            opened = frame / 15 if name == "hatch" else 1.0
            phase.outputs[0].default_value = frame / 24
            smooth = opened * opened * (3 - 2 * opened)
            for pivot, local in blades:
                pivot.matrix_world = world @ local @ Matrix.Rotation(-math.radians(100) * smooth, 4, "Z")
        quality(64, transparent=True)
        pack.sheet(name, None, frames, pose, (0, 0, 0), 304, 352, fps=16)

    reset()
    m = materials()
    key_lights(key="#EAF1FF", key_strength=2.6, fill="#A855FF", fill_strength=1.1, ambient="#6F86E8", ambient_strength=0.6)
    pair = [neon_cube((0, 0, 0), 0.42, m, neon="cyan"), neon_cube((0, 0, 0), 0.3, m, neon="violet")]
    bpy.context.view_layer.update()
    base = [[(o, o.matrix_world.copy()) for o in g.objects] for g in pair]

    def pose_cube(row, frame):
        turn = Matrix.Rotation(math.radians(24), 4, "X") @ Matrix.Rotation(frame / 24 * math.pi / 2, 4, "Z") @ Matrix.Rotation(math.radians(35), 4, "Y")
        for i, group in enumerate(base):
            for obj, matrix in group:
                obj.hide_render = i != int(row)
                obj.matrix_world = turn @ matrix
    quality(64, transparent=True)
    pack.sheet("minicube", ["0", "1"], 24, pose_cube, (0, 0, 0), 144, 144, fps=8)


def main():
    pack = Pack("Scenes/Cube", "scene")
    jobs = arguments() or ["background", "discs", "sprites"]
    if "background" in jobs or "preview" in jobs:
        open_or_build("Cube", build)
        render_background(pack, CENTER)
    if "discs" in jobs:
        discs(pack)
    if "sprites" in jobs:
        sprites(pack)


if __name__ == "__main__":
    main()
