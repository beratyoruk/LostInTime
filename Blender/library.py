"""1. bölüm - Kayıp Kütüphane: boşlukta yüzen dev kitapların üstündeki adalar.

blender --background --python Blender/library.py -- background | loops | sprites | preview
"""
import os
import sys

sys.path.append(os.path.dirname(os.path.abspath(__file__)))
from kit import *

COVERS = (("#7A1F32", "#9C3144"), ("#123F55", "#1D5F78"), ("#3B2A7A", "#5741A6"))


def giant_book(ox, oy, index, gold, pages, rnd):
    """Ada: kapağının üstünde yürünen dev kitap."""
    dark, light = COVERS[index]
    cover = textured(f"Leather{index}", dark, light, scale=7, rough=0.5, bump=0.35)
    book((ox, oy, -0.62), (6.5, 6.5, 1.24), cover, pages, trim=None, spine="-y", bevel=0.05, thickness=0.16)
    # Kapaktaki yaldızlı çerçeve ve ortadaki halı/parke
    for sx, sy, w, d in ((0, -1, 6.2, 0.05), (0, 1, 6.2, 0.05), (-1, 0, 0.05, 6.2), (1, 0, 0.05, 6.2)):
        box((ox + sx * 3.1, oy + sy * 3.1, 0.0), (w, d, 0.03), gold)
    for sx in (-1, 1):
        for sy in (-1, 1):
            box((ox + sx * 3.0, oy + sy * 3.0, -0.02), (0.5, 0.5, 0.07), gold, bevel=0.02)
    for x in (-2.0, 0, 2.0):  # sırttaki yaldızlı bantlar
        box((ox + x, oy - 3.26, -0.62), (0.12, 0.05, 1.27), gold, bevel=0.015)
    # Altındaki küçük kitap yığını ve kaya
    stone = textured("LibraryRock", "#2B2447", "#4B3F73", scale=1.6, rough=0.9, bump=0.6)
    rock((ox, oy, -1.24), 2.6, stone, scale=(1, 1, 0.85), seed=index + 1, flat_top=True)
    covers = book_materials()
    for _ in range(9):
        a, r = rnd.uniform(0, 6.28), rnd.uniform(1.6, 2.9)
        book((ox + r * math.cos(a), oy + r * math.sin(a), rnd.uniform(-1.75, -1.4)),
             (rnd.uniform(0.6, 1.1), rnd.uniform(0.7, 1.2), rnd.uniform(0.16, 0.3)), rnd.choice(covers), pages,
             rot=(rnd.uniform(-0.2, 0.2), rnd.uniform(-0.2, 0.2), rnd.uniform(0, 3)), spine=rnd.choice(("-y", "+x")))


def planks(ox, oy, rnd):
    """Kapağa gömülü 6x6 parke zemin: her kare farklı yönde döşenmiştir."""
    woods = [textured(f"Parquet{i}", d, l, scale=1.7, rough=0.34, bump=0.06, stretch=s)
             for i, (d, l, s) in enumerate((("#8A5530", "#A96B3E", (7, 0.7, 1)), ("#7C4A29", "#9C6138", (0.7, 7, 1)),
                                            ("#94602F", "#B5783F", (7, 0.7, 1)), ("#80502C", "#A0683B", (0.7, 7, 1))))]
    for i in range(6):
        for j in range(6):
            x, y = ox - 2.5 + i, oy - 2.5 + j
            turn = (i + j) % 2
            for k in range(4):
                offset = -0.375 + k * 0.25
                size = (0.235, 0.97, 0.06) if turn == 0 else (0.97, 0.235, 0.06)
                position = (x + offset, y, -0.012) if turn == 0 else (x, y + offset, -0.012)
                box(position, size, woods[rnd.choice((0, 2)) if turn == 0 else rnd.choice((1, 3))], bevel=0.008)


def rug(ox, oy, color, gold):
    """Bulmaca alanının ortasındaki yuvarlak halı ve büyülü işaretler."""
    cloth = textured("Rug" + color, color, color, scale=60, rough=0.95, bump=0.3)
    cylinder((ox - 0.5, oy + 0.5, 0.025), 1.25, 0.02, cloth, verts=64)
    ring((ox - 0.5, oy + 0.5, 0.036), 1.17, 0.025, gold, scale=(1, 1, 0.3))
    ring((ox - 0.5, oy + 0.5, 0.036), 0.75, 0.015, gold, scale=(1, 1, 0.3))
    for i in range(8):
        a = i * math.pi / 4
        box((ox - 0.5 + 0.96 * math.cos(a), oy + 0.5 + 0.96 * math.sin(a), 0.038), (0.16, 0.16, 0.012), gold, rot=(0, 0, a + math.pi / 4))


def globe(loc, wood, gold):
    x, y, z = loc
    cylinder((x, y, z + 0.05), 0.2, 0.1, wood, verts=20, bevel=0.02)
    limb((x, y, z + 0.1), (x, y, z + 0.32), 0.03, gold)
    ball((x, y, z + 0.58), 0.24, textured("Globe", "#1C5B8A", "#7FB069", scale=5, rough=0.35, bump=0), detail=4, smooth=True)
    ring((x, y, z + 0.58), 0.28, 0.014, gold, rot=(math.pi / 2, 0.4, 0.8))


def pile(x, y, z, count, rnd, pages):
    covers = book_materials()
    for _ in range(count):
        h = rnd.uniform(0.08, 0.14)
        book((x, y, z + h / 2), (rnd.uniform(0.4, 0.55), rnd.uniform(0.45, 0.6), h), rnd.choice(covers), pages,
             rot=(0, 0, rnd.uniform(-0.4, 0.4)), spine=rnd.choice(("-y", "+x")), bevel=0.01)
        z += h
    return z


def build():
    """Sahneyi adım adım kurar. Her yield, birazdan eklenecek parçanın adıdır (canlı pencerede görünür)."""
    reset()
    rnd = random.Random(12)
    decor = []
    gold = material("Gold", "#E3B04B", rough=0.28, metal=1.0)
    pages = pages_material()
    wood = textured("ShelfWood", "#5A3219", "#8A5329", scale=1.5, rough=0.42, bump=0.08, stretch=(7, 7, 0.7))
    warm = material("Warm", "#FFC46B", emit=7)
    wax = material("Wax", "#F6E7C8", rough=0.5)

    yield "Işıklar"
    iso_camera(CENTER, WIDTH, HEIGHT)
    key_lights(key="#FFE3C2", key_strength=3.1, fill="#8A6CFF", fill_strength=1.2, ambient="#7C6CF0", ambient_strength=0.55)
    sun((-0.8, 0.6, 0.35), "#FF9ECF", 0.9, angle=25)
    yield "Gökyüzü ve yıldızlar"
    backdrop("#0B0A2A", "#2C1F6B", "#8A3F8F", center_up=CENTER[1], stars=520, seed=3, star_color="#FFE9C9", clouds="#E07BB0")
    yield "Gökyüzündeki dev saat"
    sky_clock((0, 6.6), 4.3, "#FFC98A", 0.42)
    yield "Arkadaki dev ışıklı kitap"
    landmark(gold, pages, wood, rnd, warm)

    for index, (ox, oy) in enumerate(ISLANDS):
        name = f"Ada {index + 1}"
        yield f"{name}: dev kitap"
        giant_book(ox, oy, index, gold, pages, rnd)
        yield f"{name}: parke zemin"
        planks(ox, oy, rnd)
        yield f"{name}: halı"
        rug(ox, oy, ("#5B1730", "#0F3B52", "#33207A")[index], gold)
        # Arka kenarlardaki kitaplıklar: sol arka kenar +x'e, sağ arka kenar -y'ye bakar
        left_heights = ((2.0, 2.7), (1.9, 2.5), (2.6, 2.1))[index]
        for n, h in enumerate(left_heights):
            yield f"{name}: sol raf {n + 1}"
            shelf((ox - 3.32, oy - 0.45 + n * 2.0, 0), 1.9, h, "+x", wood, rnd)
        right_heights = ((2.5, 1.9), (2.3, 1.8), (2.9, 2.2))[index]
        for n, h in enumerate(right_heights):
            yield f"{name}: sağ raf {n + 1}"
            shelf((ox - 1.75 + n * 2.0, oy + 3.32, 0), 1.9, h, "-y", wood, rnd)
        yield f"{name}: fenerler ve mumlar"
        lantern((ox - 3.3, oy - 0.45, left_heights[0] + 0.1), warm, gold, scale=1.15, power=26)
        lantern((ox + 0.25, oy + 3.3, right_heights[1] + 0.1), warm, gold, scale=1.15, power=26)
        top = pile(ox - 3.3, oy + 1.7, left_heights[1] + 0.11, 3, rnd, pages)
        decor.append(("flame", candle((ox - 3.3, oy + 1.7, top), wax, 0.22)))
        decor.append(("flame", candle((ox - 1.9, oy + 3.3, right_heights[0] + 0.11), wax, 0.3)))
        decor.append(("flame", candle((ox - 1.65, oy + 3.25, right_heights[0] + 0.11), wax, 0.2, power=3)))

    yield "Küreler ve kitap yığınları"
    globe((ISLANDS[0][0] - 1.1, ISLANDS[0][1] + 2.75, 0), wood, gold)
    globe((ISLANDS[2][0] - 2.75, ISLANDS[2][1] + 2.5, 0), wood, gold)
    pile(-2.7, 2.6, 0, 5, rnd, pages)
    pile(ISLANDS[0][0] - 2.65, 2.4, 0, 4, rnd, pages)
    pile(ISLANDS[2][0] - 1.0, SPACING + 2.65, 0, 4, rnd, pages)
    yield "Uzaktaki küçük adalar"
    far_islands(rnd, wood, warm, gold)
    save_decor([{"Sprite": name, "X": p[0], "Y": p[1], "Z": p[2]} for name, p in decor] + floating_books())


BOOK_AT = Vector((-7.6, 7.6, 0.6))


def landmark(gold, pages, wood, rnd, warm):
    """Arkadaki dev açık kitap: sayfalarından ışık ve harfler yükselir."""
    cover = textured("GreatCover", "#5C1230", "#8E2444", scale=6, rough=0.5, bump=0.3)
    light = material("GreatLight", "#FFD88A", emit=3.2)
    rock(BOOK_AT + Vector((0, 0, -0.75)), 2.9, textured("LibraryRock", "#2B2447", "#4B3F73"), scale=(1.15, 1.15, 0.6), seed=9, flat_top=True)
    with Group() as g:  # kameraya bakan açık kitap: iki kanat
        for side in (-1, 1):
            with Group() as wing:
                box((side * 1.42, 0.10, 0), (2.8, 0.14, 3.3), cover, bevel=0.05)
                box((side * 1.36, -0.12, 0), (2.62, 0.36, 3.05), pages, bevel=0.03)
                for i in range(9):  # yazı satırları
                    width = rnd.uniform(1.2, 2.0)
                    box((side * 1.36 - (2.0 - width) / 2, -0.31, 1.15 - i * 0.28), (width, 0.02, 0.055), light)
                for sx in (0.12, 2.62):
                    for sz in (-1.5, 1.5):
                        box((side * sx + side * 0.05, 0.08, sz), (0.36, 0.2, 0.36), gold, bevel=0.03)
            wing.place((0, 0, 0), (0, 0, side * math.radians(-17)))
    g.place(BOOK_AT + Vector((0, 0, 1.05)), (math.radians(-16), 0, math.radians(45)))
    point_light(BOOK_AT + Vector((1.6, -1.6, 1.4)), "#FFC26B", 260, radius=0.6)
    for a in range(7):
        angle = math.radians(45 + a * 30)
        p = BOOK_AT + Vector((2.6 * math.cos(angle + 3.5), 2.6 * math.sin(angle + 3.5), -0.7))
        pile(p.x, p.y, p.z, rnd.randint(2, 5), rnd, pages)


def far_islands(rnd, wood, warm, gold):
    """Uzaktaki küçük kitaplık adaları derinlik verir."""
    stone = textured("LibraryRock", "#2B2447", "#4B3F73")
    for x, y, z, s in ((-15.2, 3.8, 1.5, 0.75), (-2.5, 17.2, 0.6, 0.8), (-12.8, 11.6, 1.2, 0.6), (-9.0, 14.6, 2.0, 0.55), (-6.0, -6.6, -2.2, 0.7), (6.8, 5.0, -2.4, 0.7)):
        with Group() as g:
            rock((0, 0, 0), 1.5, stone, scale=(1, 1, 0.8), seed=x, flat_top=True)
            shelf((-0.5, 0.35, 0), 1.4, 1.9, "-y", wood, rnd)
            shelf((0.75, 0.3, 0), 0.9, 1.3, "-y", wood, rnd)
            lantern((0.75, 0.3, 1.42), warm, gold, scale=1.3, power=0)
        g.place((x, y, z), (0, 0, math.radians(rnd.uniform(0, 80))), s)
        point_light((x + 0.4 * s, y - 0.4 * s, z + 1.7 * s), "#FFB04D", 16 * s, 0.1)


# ---------------------------------------------------------------- Oyunda hareket eden parçalar

GLOWS = ("#FF5C7A", "#38BDF8", "#FBBF24", "#A78BFA", "#34D399")


def sprites(pack):
    # Bulmaca kitapları: kapalıdan (kare 0) açık ve ışıklıya (kare 11)
    reset()
    key_lights(key="#FFF0DC", key_strength=2.8, fill="#A79BFF", fill_strength=1.0, ambient="#A9A0FF", ambient_strength=0.6)
    gold = material("Gold", "#E3B04B", rough=0.28, metal=1.0)
    pages = material("PuzzlePages", "#FFF3D6", rough=0.8)
    root = bpy.data.objects.new("Root", None)
    bpy.context.collection.objects.link(root)
    wings, covers, lights = [], [], []
    for side in (-1, 1):
        wing = bpy.data.objects.new("Wing", None)
        bpy.context.collection.objects.link(wing)
        wing.parent = root
        wings.append((side, wing))
        cover = bpy.data.materials.new("PuzzleCover")
        cover.use_nodes = True
        covers.append(next(n for n in cover.node_tree.nodes if n.type == "BSDF_PRINCIPLED"))
        covers[-1].inputs["Roughness"].default_value = 0.4
        light = bpy.data.materials.new("PuzzleLight")
        light.use_nodes = True
        lights.append(next(n for n in light.node_tree.nodes if n.type == "BSDF_PRINCIPLED"))
        box((side * 0.33, 0, 0.02), (0.66, 0.9, 0.045), cover, bevel=0.015, parent=wing)
        box((side * 0.31, 0, 0.085), (0.58, 0.82, 0.09), pages, bevel=0.01, parent=wing)
        box((side * 0.31, 0, 0.133), (0.50, 0.74, 0.006), light, parent=wing)
        for sx in (0.59, ):
            for sy in (-0.38, 0.38):
                box((side * sx, sy, 0.018), (0.14, 0.14, 0.062), gold, bevel=0.01, parent=wing)
        ring((side * 0.33, 0, -0.006), 0.17, 0.022, gold, parent=wing, segments=32)
    spine = cylinder((0, 0, 0.02), 0.05, 0.9, gold, rot=(math.pi / 2, 0, 0), verts=16, smooth=True, parent=root)

    def pose_book(row, frame):
        t = frame / 11
        smooth = t * t * (3 - 2 * t)
        color = rgb(GLOWS[int(row)])
        for shader in covers:
            shader.inputs["Base Color"].default_value = color
        for shader in lights:
            shader.inputs["Base Color"].default_value = color
            shader.inputs["Emission Color"].default_value = tuple(0.45 + 0.55 * c for c in color[:3]) + (1,)
            shader.inputs["Emission Strength"].default_value = 2.6 * smooth
        for side, wing in wings:  # kapalıyken kapaklar birbirine değer, açılınca neredeyse düz olur
            wing.rotation_euler = (0, -side * math.radians(88 - 74 * smooth), 0)
            wing.location = (side * 0.02 * (1 - smooth), 0, 0)
        # Kitap kameraya dönük, hafif yatık durur
        root.matrix_world = Matrix.Translation((0, 0, 0.35 - 0.12 * smooth)) @ Euler((math.radians(18 + 10 * smooth), 0, math.radians(45))).to_matrix().to_4x4()

    quality(96, transparent=True)
    pack.sheet("book", [str(i) for i in range(5)], 12, pose_book, (0, 0, 0.45), 288, 256, fps=24)

    # Kaide
    reset()
    key_lights(key="#FFF0DC", key_strength=2.6, fill="#A79BFF", fill_strength=1.0, ambient="#A9A0FF", ambient_strength=0.55)
    gold = material("Gold", "#E3B04B", rough=0.28, metal=1.0)
    marble = textured("Pedestal", "#3A2B63", "#57458A", scale=3, rough=0.35, bump=0.1)
    cylinder((0, 0, 0.05), 0.42, 0.10, marble, verts=8, bevel=0.02)
    cylinder((0, 0, 0.26), 0.24, 0.34, marble, verts=8, bevel=0.02, top=0.2)
    cylinder((0, 0, 0.46), 0.34, 0.08, marble, verts=8, bevel=0.02)
    ring((0, 0, 0.505), 0.27, 0.02, gold, segments=48)
    ring((0, 0, 0.105), 0.33, 0.015, gold, segments=48)
    shadow_catcher(0, 3)
    quality(128, transparent=True)
    pack.sheet("pedestal", None, 1, lambda r, f: None, (0, 0, 0.25), 272, 224)

    # Köprü kitapları: iki yön, üç farklı kapak
    reset()
    key_lights(key="#FFE9D0", key_strength=2.6, fill="#A79BFF", fill_strength=1.0, ambient="#A9A0FF", ambient_strength=0.55)
    gold = material("Gold", "#E3B04B", rough=0.28, metal=1.0)
    pages = pages_material(scale=20)
    variants = []
    for dark, light in COVERS:
        cover = textured("Bridge" + dark, dark, light, scale=9, rough=0.5, bump=0.25)
        variants.append(book((0, 0, -0.13), (0.84, 1.35, 0.26), cover, pages, trim=gold, spine="-y", bevel=0.02))

    def pose_bridge(row, frame):
        for i, group in enumerate(variants):
            for obj in group.objects:
                obj.hide_render = i != frame
        angle = 0 if row == "x" else math.pi / 2
        for obj in variants[frame].objects:
            base = obj.get("base")
            if base is None:
                bpy.context.view_layer.update()
                obj["base"] = [v for r in obj.matrix_world for v in r]
                base = obj["base"]
            matrix = Matrix([base[0:4], base[4:8], base[8:12], base[12:16]])
            obj.matrix_world = Matrix.Rotation(angle, 4, "Z") @ matrix

    quality(128, transparent=True)
    pack.sheet("bridge", ["x", "y"], 3, pose_bridge, (0, 0, -0.13), 288, 192)

    # Boşlukta süzülen kitaplar (yaşayan arka plan)
    reset()
    key_lights(key="#FFE3C2", key_strength=2.3, fill="#8A6CFF", fill_strength=1.2, ambient="#6C5CE0", ambient_strength=0.5)
    pages = pages_material(scale=24)
    groups = []
    for i, color in enumerate(("#9B2C3B", "#1F6F78", "#C98A2B", "#4B3A9B")):
        cover = textured("Float" + color, color, color, scale=20, rough=0.5, bump=0.2)
        groups.append(book((0, 0, 0), (0.5, 0.66, 0.15), cover, pages, rot=(0.5 - 0.3 * i, 0.35 * i - 0.4, 0.7 * i), bevel=0.012))

    def pose_float(row, frame):
        for i, group in enumerate(groups):
            for obj in group.objects:
                obj.hide_render = i != int(row)
    quality(96, transparent=True)
    pack.sheet("floating", ["0", "1", "2", "3"], 1, pose_float, (0, 0, 0), 192, 176)


def floating_books():
    rnd = random.Random(5)
    places = ((-4.4, 3.2, 1.6), (-4.6, 1.4, 0.4), (-3.4, 5.6, 1.4), (-9.6, 5.6, 1.6), (-5.4, 11.2, 1.7), (-14.4, 0.4, 0.8),
              (-12.6, -3.6, -1.2), (4.6, 4.4, -0.6), (4.8, 10.6, -0.8), (-4.8, -4.2, -0.8), (0.6, 15.2, 1.2))
    return [{"Sprite": "floating", "Row": i % 4, "X": x, "Y": y, "Z": z, "Bob": 0.16, "Period": round(rnd.uniform(4, 7), 2)}
            for i, (x, y, z) in enumerate(places)]


def main():
    pack = Pack("Scenes/Library", "scene")
    jobs = arguments() or ["background", "sprites"]
    if "background" in jobs or "preview" in jobs:
        open_or_build("Library", build)
        render_background(pack)
    if "sprites" in jobs:
        sprites(pack)


if __name__ == "__main__":
    main()
