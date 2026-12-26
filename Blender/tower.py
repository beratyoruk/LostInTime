"""5. bölüm - Saat Kulesi: şafakta bulutların üstünde durmuş dev saat ve dişli platformlar.

blender --background --python Blender/tower.py -- background | loops | sprites | preview
"""
import os
import sys

sys.path.append(os.path.dirname(os.path.abspath(__file__)))
from kit import *

TOWER = Vector((-7.7, 7.7, -1.5))
CLOCK_Z = 2.35           # kadranın kule üzerindeki yüksekliği
CLOCK_RADIUS = 1.55
ACCENTS = ("#FF8FB1", "#FFB547", "#C084FC")


def materials():
    return dict(
        brass=textured("Brass", "#B07A2A", "#E9BC5C", scale=5, rough=0.3, metal=0.95, bump=0.04),
        copper=textured("Copper", "#8E4A2C", "#CF7F4F", scale=5, rough=0.34, metal=0.9, bump=0.05),
        gold=material("Gold", "#E3B04B", rough=0.28, metal=1.0),
        steel=textured("Steel", "#4C5578", "#7480A8", scale=6, rough=0.35, metal=0.85, bump=0.05),
        navy=textured("Navy", "#1D2350", "#2F3A7A", scale=4, rough=0.35, metal=0.25, bump=0.05),
        plate=textured("GearPlate", "#232A55", "#343E78", scale=5, rough=0.4, metal=0.5, bump=0.05),
        ivory=textured("Ivory", "#D9CDB8", "#F7EFDF", scale=3, rough=0.55, bump=0.08),
        marble=textured("Marble", "#C9BEDD", "#F1EAFB", scale=2, rough=0.3, bump=0.03),
        roof=textured("Roof", "#3B2F7A", "#5A49AE", scale=7, rough=0.5, bump=0.25),
        dark=material("TowerDark", "#12142E", rough=0.6),
        wood=textured("ClockWood", "#5A2E1C", "#8C4F2E", scale=2.2, rough=0.5, bump=0.15, stretch=(1, 1, 0.25)),
        face=material("ClockFace", "#FFF1CF", rough=0.6, emit=0.55),
        warm=material("TowerWarm", "#FFC46B", emit=4),
        sand=material("HourSand", "#FFB84D", emit=0.9),
        glass=glass("TowerGlass", "#CFE6FF", 0.2))


def glass(name, color, alpha):
    mat = material(name, color, rough=0.05)
    next(n for n in mat.node_tree.nodes if n.type == "BSDF_PRINCIPLED").inputs["Alpha"].default_value = alpha
    return mat


# ---------------------------------------------------------------- Dişli

def gear_mesh(radius, teeth, thickness, mat, holes=0, hub=0.24):
    """Yatay dişli. radius: diş ortasından geçen çember; bütün dişlilerin diş boyu aynıdır (GearPuzzle.cs)."""
    step = 2 * math.pi / teeth
    outline = []
    for i in range(teeth):
        a = i * step
        for r, offset in ((radius - 0.105, -0.36), (radius - 0.02, -0.25), (radius + 0.085, -0.13), (radius + 0.085, 0.13), (radius - 0.02, 0.25), (radius - 0.105, 0.36)):
            outline.append((r * math.cos(a + offset * step), r * math.sin(a + offset * step)))
    obj = prism(outline, -thickness / 2, thickness / 2, mat, bevel=0.018)
    if holes:  # hafifletme delikleri
        inner, outer = hub + 0.09, radius - 0.24
        middle, size = (inner + outer) / 2, (outer - inner) / 2
        for k in range(holes):
            a = (k + 0.5) * 2 * math.pi / holes
            bpy.ops.mesh.primitive_cylinder_add(vertices=32, radius=min(size, middle * math.sin(math.pi / holes) * 0.82), depth=thickness * 3, location=(middle * math.cos(a), middle * math.sin(a), 0))
            cutter = bpy.context.object
            cut = obj.modifiers.new("Delik", "BOOLEAN")
            cut.operation, cut.object = "DIFFERENCE", cutter
            cutter.hide_render = True
            cutter.hide_set(True)
            cutter.parent = obj
        obj.modifiers.move(0, len(obj.modifiers) - 1)
    return obj


def bake(obj):
    """Değiştiricileri mesh'e uygular, gizli kesicileri siler (sahne hafif kalsın)."""
    bpy.context.view_layer.update()
    mesh = bpy.data.meshes.new_from_object(obj.evaluated_get(bpy.context.evaluated_depsgraph_get()))
    cutters = list(obj.children)
    obj.modifiers.clear()
    obj.data = mesh
    if cutters:
        bpy.data.batch_remove(cutters)
    return obj


def gear(radius, teeth, thickness, mat, rim, holes=0, hub=0.24):
    """Göbeği ve kabartma halkası olan dişli; tek bir üst nesneye bağlı."""
    root = bpy.data.objects.new("GearRoot", None)
    bpy.context.collection.objects.link(root)
    wheel = bake(gear_mesh(radius, teeth, thickness, mat, holes, hub))
    parts = [wheel, ring((0, 0, thickness / 2), radius - 0.16, 0.028, rim, segments=72),
             cylinder((0, 0, 0.02), hub, thickness + 0.06, rim, verts=32, bevel=0.015),
             cylinder((0, 0, thickness / 2 + 0.05), hub * 0.55, 0.06, mat, verts=6, bevel=0.01)]
    for part in parts:
        part.parent = root
    return root


# ---------------------------------------------------------------- Platformlar

def platform(ox, oy, index, m):
    """Dev bir dişlinin üzerine oturan mermer platform."""
    accent = material("Accent%d" % index, ACCENTS[index], emit=4.5)
    outline = [(-3.25, -2.95), (-2.95, -3.25), (2.95, -3.25), (3.25, -2.95), (3.25, 2.95), (2.95, 3.25), (-2.95, 3.25), (-3.25, 2.95)]
    prism([(ox + x, oy + y) for x, y in outline], -0.3, -0.01, m["ivory"], bevel=0.05)
    prism([(ox + x * 1.004, oy + y * 1.004) for x, y in outline], -0.2, -0.13, m["brass"])
    prism([(ox + x * 0.95, oy + y * 0.95) for x, y in outline], -0.62, -0.3, m["navy"], bevel=0.03)
    prism([(ox + x * 0.953, oy + y * 0.953) for x, y in outline], -0.5, -0.45, accent)
    big = bake(gear_mesh(3.72, 48, 0.34, m["brass"], 0))
    big.location = (ox, oy, -0.86)
    big.scale = (1, 1, 1)
    lower = bake(gear_mesh(2.6, 36, 0.4, m["copper"], 0))
    lower.location = (ox, oy, -1.24)
    cylinder((ox, oy, -1.7), 1.5, 0.6, m["navy"], verts=48, bevel=0.05, top=1.75)
    cylinder((ox, oy, -2.05), 0.8, 0.22, m["brass"], verts=48, bevel=0.03, top=1.35)
    cylinder((ox, oy, -2.6), 0.12, 0.95, m["steel"], verts=24, top=0.55)
    ball((ox, oy, -3.15), 0.22, accent, detail=4, smooth=True)
    for sx, sy in ((-1, -1), (1, -1), (1, 1), (-1, 1)):
        cylinder((ox + sx * 3.0, oy + sy * 3.0, 0.03), 0.16, 0.08, m["brass"], verts=8, bevel=0.015)


def floor(ox, oy, index, m):
    """Dişli tahtası (5x5) ve iki mermer yürüme şeridi."""
    box((ox - 0.5, oy + 0.5, 0.0), (4.96, 4.96, 0.05), m["plate"], bevel=0.02)
    for a, b in (((-3, -2), (2, -2)), ((2, -2), (2, 3)), ((-3, 3), (2, 3)), ((-3, -2), (-3, 3))):
        limb((ox + a[0], oy + a[1], 0.03), (ox + b[0], oy + b[1], 0.03), 0.035, m["brass"], verts=10)
    for r in (2.25, 2.12, 1.2):  # tahtaya kazınmış kadran
        ring((ox - 0.5, oy + 0.5, 0.024), r, 0.008, m["steel"], segments=128)
    for i in range(12):
        a = i * math.pi / 6
        box((ox - 0.5 + 1.98 * math.cos(a), oy + 0.5 + 1.98 * math.sin(a), 0.027), (0.2 if i % 3 else 0.32, 0.03, 0.006), m["steel"], rot=(0, 0, a))
    for i in range(6):
        for j in range(6):
            if i == 5 or j == 0:
                x, y = ox - 2.5 + i, oy - 2.5 + j
                box((x, y, 0.0), (0.965, 0.965, 0.06), m["marble"] if (i + j) % 2 else m["navy"], bevel=0.015)
    for sx in (-2.72, 1.72):
        for sy in (-1.72, 2.72):
            cylinder((ox + sx, oy + sy, 0.04), 0.09, 0.05, m["brass"], verts=6, bevel=0.01)


# ---------------------------------------------------------------- Süsler

def turn(facing):
    return (0, 0, {"-y": 0, "+x": math.pi / 2}[facing])


def dial(radius, m, hands=True, angles=(-0.5, 0.9)):
    """Dikey saat kadranı (x-z düzleminde, -y yönüne bakar)."""
    cylinder((0, 0, 0), radius, 0.06, m["face"], rot=(math.pi / 2, 0, 0), verts=96)
    ring((0, -0.02, 0), radius, radius * 0.075, m["brass"], rot=(math.pi / 2, 0, 0), segments=96)
    for i in range(12):
        a = i * math.pi / 6
        length = radius * (0.2 if i % 3 == 0 else 0.12)
        r = radius * 0.86 - length / 2
        box((r * math.sin(a), -0.045, r * math.cos(a)), (radius * (0.07 if i % 3 == 0 else 0.045), 0.02, length), m["dark"], rot=(0, a, 0))
    if hands:
        for angle, length, width in ((angles[0], 0.5, 0.075), (angles[1], 0.75, 0.05)):
            box((radius * length / 2 * math.sin(angle), -0.065, radius * length / 2 * math.cos(angle)), (radius * width, 0.02, radius * length), m["dark"], rot=(0, angle, 0))
        ball((0, -0.07, 0), radius * 0.08, m["brass"], detail=3, smooth=True)


def grandfather_clock(loc, facing, height, m, rnd):
    """Sarkaçlı ayaklı saat."""
    with Group() as g:
        box((0, 0, 0.14), (0.78, 0.56, 0.28), m["wood"], bevel=0.03)
        box((0, 0, height * 0.42), (0.6, 0.44, height * 0.62), m["wood"], bevel=0.02)
        box((0, -0.21, height * 0.42), (0.42, 0.04, height * 0.5), m["dark"], bevel=0.01)
        limb((0, -0.235, height * 0.64), (0, -0.235, height * 0.33), 0.014, m["gold"], verts=8)
        cylinder((0, -0.24, height * 0.3), 0.105, 0.03, m["gold"], rot=(math.pi / 2, 0, 0), verts=32)
        box((0, 0, height * 0.84), (0.78, 0.54, height * 0.26), m["wood"], bevel=0.03)
        with Group() as face:
            dial(0.27, m, angles=(rnd.uniform(0, 6), rnd.uniform(0, 6)))
        face.place((0, -0.28, height * 0.84))
        cylinder((0, 0, height * 0.99 + 0.04), 0.5, 0.24, m["roof"], rot=(0, 0, math.pi / 4), verts=4, top=0.12)
        ball((0, 0, height + 0.18), 0.06, m["gold"], detail=3, smooth=True)
    g.place(loc, turn(facing))


def hourglass(loc, scale, m, level=0.5):
    """Işıklı kumu olan kum saati."""
    with Group() as g:
        for z in (0.05, 1.15):
            cylinder((0, 0, z), 0.36, 0.1, m["brass"], verts=32, bevel=0.02)
        for k in range(3):
            a = k * 2 * math.pi / 3 + 0.5
            limb((0.29 * math.cos(a), 0.29 * math.sin(a), 0.1), (0.29 * math.cos(a), 0.29 * math.sin(a), 1.1), 0.026, m["copper"], verts=10)
        cylinder((0, 0, 0.35), 0.25, 0.5, m["glass"], verts=32, top=0.03, smooth=True)
        cylinder((0, 0, 0.85), 0.03, 0.5, m["glass"], verts=32, top=0.25, smooth=True)
        cylinder((0, 0, 0.1 + level * 0.16), 0.22, level * 0.32, m["sand"], verts=32, top=0.22 - 0.15 * level)
        cylinder((0, 0, 0.72), 0.03, 0.22, m["sand"], verts=32, top=0.12)
        limb((0, 0, 0.15), (0, 0, 0.62), 0.008, m["sand"], verts=6)
    g.place(loc, scale=scale)
    point_light(Vector(loc) + Vector((0.3, -0.3, 0.6)) * scale, "#FFB84D", 10, 0.15)


def lamp(loc, height, m):
    """Yuvarlak camlı sokak lambası."""
    x, y, z = loc
    cylinder((x, y, z + 0.08), 0.18, 0.16, m["brass"], verts=8, bevel=0.02)
    cylinder((x, y, z + height / 2), 0.05, height, m["steel"], verts=12)
    ring((x, y, z + height * 0.7), 0.065, 0.02, m["brass"], segments=20)
    cylinder((x, y, z + height + 0.02), 0.07, 0.08, m["brass"], verts=16, top=0.13)
    ball((x, y, z + height + 0.2), 0.16, m["warm"], detail=4, smooth=True)
    cylinder((x, y, z + height + 0.38), 0.12, 0.08, m["brass"], verts=16, top=0.02)
    point_light((x + 0.05, y - 0.05, z + height + 0.2), "#FFC46B", 26, 0.17)


def gear_wall(loc, facing, m, rnd, sizes):
    """Duvara takılı, birbirine geçmiş süs dişlileri."""
    with Group() as g:
        width = 2 * sum(sizes) * 0.92
        box((0, 0.12, max(sizes) + 0.1), (width, 0.16, 2 * max(sizes) + 0.2), m["navy"], bevel=0.03)
        box((0, 0.12, 2 * max(sizes) + 0.25), (width + 0.12, 0.28, 0.1), m["brass"], bevel=0.02)
        x = -width / 2 + sizes[0] * 0.95
        previous = None
        for i, r in enumerate(sizes):
            if previous:
                x += (previous + r) * 0.86
            teeth = max(8, round(r * 16))
            with Group() as wheel:
                gear(r - 0.06, teeth, 0.1, m["copper" if i % 2 else "brass"], m["steel"], holes=5 if r > 0.45 else 0, hub=r * 0.24)
            wheel.place((x, -0.04 - 0.07 * (i % 2), max(sizes) + 0.1 + (0.12 if i % 2 else -0.05)), (math.pi / 2, rnd.uniform(0, 1), 0))
            previous = r
    g.place(loc, turn(facing))


def pipes(loc, facing, width, m, rnd):
    """Buhar boruları ve göstergeler."""
    with Group() as g:
        for i in range(3):
            x = -width / 2 + (i + 0.5) * width / 3
            h = rnd.uniform(0.9, 1.6)
            limb((x, 0.05, 0), (x, 0.05, h), 0.1, m["copper"], verts=20)
            ball((x, 0.05, h), 0.115, m["copper"], detail=4, smooth=True)
            if i < 2:
                limb((x, 0.05, h * 0.75), (x + width / 3, 0.05, h * 0.75), 0.07, m["copper"], verts=16)
            for z in (0.12, h * 0.5):
                ring((x, 0.05, z), 0.115, 0.03, m["brass"], segments=24)
            with Group() as gauge:
                dial(0.15, m, angles=(rnd.uniform(0, 6), rnd.uniform(0, 6)))
            gauge.place((x, -0.1, h * 0.82))
    g.place(loc, turn(facing))


def bell(loc, m):
    x, y, z = loc
    for s in (-0.45, 0.45):
        limb((x + s, y, z), (x + s, y, z + 1.5), 0.07, m["navy"], verts=12)
        ball((x + s, y, z + 1.52), 0.1, m["brass"], detail=3, smooth=True)
    limb((x - 0.5, y, z + 1.42), (x + 0.5, y, z + 1.42), 0.055, m["brass"], verts=12)
    cylinder((x, y, z + 0.95), 0.34, 0.5, m["gold"], verts=40, top=0.17, smooth=True)
    ball((x, y, z + 1.2), 0.17, m["gold"], detail=4, smooth=True)
    ring((x, y, z + 0.71), 0.335, 0.035, m["gold"], segments=48)
    ball((x, y, z + 0.66), 0.075, m["copper"], detail=3, smooth=True)


def furnish(ox, oy, index, m, rnd):
    left, back = ox - 3.42, oy + 3.42
    if index == 0:
        lamp((left, oy - 1.4, 0), 1.5, m)
        gear_wall((left, oy - 0.1, 0), "+x", m, rnd, (0.62, 0.42))
        grandfather_clock((left, oy + 1.45, 0), "+x", 2.1, m, rnd)
        pipes((left, oy + 2.65, 0), "+x", 1.2, m, rnd)
        grandfather_clock((ox - 2.45, back, 0), "-y", 2.4, m, rnd)
        hourglass((ox - 1.5, back - 0.05, 0), 1.0, m)
        gear_wall((ox - 0.1, back, 0), "-y", m, rnd, (0.45, 0.7))
        lamp((ox + 1.45, back, 0), 1.3, m)
    elif index == 1:
        hourglass((left, oy - 1.25, 0), 0.95, m, 0.75)
        pipes((left, oy - 0.05, 0), "+x", 1.3, m, rnd)
        lamp((left, oy + 1.0, 0), 1.5, m)
        bell((left + 0.05, oy + 2.1, 0), m)
        grandfather_clock((ox - 2.3, back, 0), "-y", 1.9, m, rnd)
        gear_wall((ox - 0.85, back, 0), "-y", m, rnd, (0.55, 0.38))
        hourglass((ox + 0.45, back, 0), 0.9, m, 0.3)
        lamp((ox + 1.35, back, 0), 1.0, m)
    else:
        lamp((left, oy - 1.4, 0), 1.3, m)
        grandfather_clock((left, oy - 0.45, 0), "+x", 2.0, m, rnd)
        gear_wall((left, oy + 1.15, 0), "+x", m, rnd, (0.7, 0.45))
        grandfather_clock((left, oy + 2.75, 0), "+x", 2.7, m, rnd)
        grandfather_clock((ox - 2.0, back, 0), "-y", 2.5, m, rnd)
        bell((ox - 0.75, back, 0), m)
        pipes((ox + 0.45, back, 0), "-y", 1.2, m, rnd)
        hourglass((ox + 1.5, back, 0), 0.85, m, 0.6)
    for point in ((left + 0.1, back - 0.02),):  # arka köşedeki sütun
        tall = 2.2 if index != 1 else 0.7  # ortadaki sütun büyük saati kapatmasın
        cylinder((point[0], point[1], tall / 2), 0.16, tall, m["ivory"], verts=20, bevel=0.01)
        for z in (0.1, tall):
            cylinder((point[0], point[1], z), 0.26, 0.2, m["brass"], verts=8, bevel=0.03)
        ball((point[0], point[1], tall + 0.25), 0.18, material("Accent%d" % index, ACCENTS[index], emit=4.5), detail=4, smooth=True)


# ---------------------------------------------------------------- Dev saat kulesi

def clock_tower(m, rnd):
    """Kameraya dönük kule. Akrep, yelkovan ve dişliler oyunda döner (loop: clock)."""
    front = -1.95
    with Group() as g:
        box((0, 0, 0.0), (3.8, 3.8, 9.0), m["ivory"], bevel=0.05)
        for sx in (-1, 1):
            for sy in (-1, 1):
                cylinder((sx * 1.9, sy * 1.9, 0.0), 0.24, 9.0, m["navy"], verts=20)
                for z in (-1.5, 0.4, 2.4, 4.3):
                    cylinder((sx * 1.9, sy * 1.9, z), 0.33, 0.2, m["brass"], verts=20, bevel=0.03)
                cylinder((sx * 1.9, sy * 1.9, 4.95), 0.36, 1.1, m["roof"], verts=20, top=0.02)
                ball((sx * 1.9, sy * 1.9, 5.55), 0.08, m["gold"], detail=3, smooth=True)
        for z in (0.35, 4.4):
            box((0, 0, z), (4.1, 4.1, 0.2), m["brass"], bevel=0.04)
        cylinder((0, 0, 5.0), 2.75, 1.1, m["roof"], rot=(0, 0, math.pi / 4), verts=4, top=0.25)
        cylinder((0, 0, 5.72), 0.2, 0.42, m["gold"], verts=16, top=0.02)
        box((0, front - 0.02, CLOCK_Z), (3.5, 0.12, 3.6), m["navy"], bevel=0.03)
        for sx in (-1, 1):  # kadranın köşe süsleri
            for sz in (-1, 1):
                with Group() as corner:
                    gear(0.34, 8, 0.08, m["brass"], m["copper"], hub=0.1)
                corner.place((sx * 1.42, front - 0.12, CLOCK_Z + sz * 1.45), (math.pi / 2, 0, 0))
        with Group() as face:
            dial(CLOCK_RADIUS, m, hands=False)
            for i in range(60):
                a = i * math.pi / 30
                r = CLOCK_RADIUS * 0.9
                box((r * math.sin(a), -0.045, r * math.cos(a)), (0.018, 0.02, 0.06), m["dark"], rot=(0, a, 0))
            ring((0, -0.04, 0), CLOCK_RADIUS * 0.52, 0.018, m["brass"], rot=(math.pi / 2, 0, 0), segments=96)
        face.place((0, front - 0.14, CLOCK_Z))
        for name, length, width, back in (("HandHour", 0.52, 0.13, 0.12), ("HandMinute", 0.82, 0.085, 0.16)):
            pivot = bpy.data.objects.new(name, None)
            pivot.location = (0, front - (0.24 if name == "HandHour" else 0.28), CLOCK_Z)
            bpy.context.collection.objects.link(pivot)
            tip = CLOCK_RADIUS * length
            mesh = bpy.data.meshes.new(name)
            outline = [(-width * 0.4, -back), (width * 0.4, -back), (width * 0.5, tip * 0.6), (width * 0.95, tip * 0.68), (0, tip), (-width * 0.95, tip * 0.68), (-width * 0.5, tip * 0.6)]
            n = len(outline)
            mesh.from_pydata([(x, y, z) for y in (-0.02, 0.02) for x, z in outline], [], [tuple(range(n)), tuple(range(n, 2 * n))[::-1]] + [(i, n + i, n + (i + 1) % n, (i + 1) % n) for i in range(n)])
            mesh.materials.append(m["dark"])
            hand = bpy.data.objects.new(name + "Mesh", mesh)
            hand.parent = pivot
            bpy.context.collection.objects.link(hand)
        ball((0, front - 0.3, CLOCK_Z), 0.12, m["gold"], detail=4, smooth=True)
        for i in range(3):  # kemerli pencereler
            for sz in (-1.4,):
                box(((i - 1) * 1.05, front, sz), (0.55, 0.1, 1.1), m["dark"], bevel=0.02)
                box(((i - 1) * 1.05, front - 0.03, sz), (0.42, 0.08, 0.95), m["warm"])
                box(((i - 1) * 1.05, front - 0.08, sz), (0.05, 0.06, 1.0), m["brass"])
                box(((i - 1) * 1.05, front - 0.08, sz), (0.46, 0.06, 0.05), m["brass"])
    g.place(TOWER, (0, 0, math.pi / 4))
    pose_clock(0.0)
    center = TOWER + Vector((1.9, -1.9, CLOCK_Z))
    point_light(center + Vector((0.9, -0.9, 0.3)), "#FFD48A", 160, 0.8)
    # kulenin iki yanındaki dev dişliler
    for side, radius, mat in ((-1, 1.9, "brass"), (1, 1.55, "copper")):
        with Group() as wheel:
            gear(radius, round(radius * 14), 0.35, m[mat], m["steel"], holes=6, hub=0.4)
        wheel.place(TOWER + RIGHT * side * (3.35 if side < 0 else 3.2) + Vector((-0.5, 0.5, 0.9 + 0.3 * side)), (math.pi / 2, 0.2, math.pi / 4))
        root = next(o for o in wheel.objects if o.name.startswith("GearRoot"))
        root.name = "TowerGearLeft" if side < 0 else "TowerGearRight"


def pose_clock(t):
    """t: 0-1 döngü. t = 0 durmuş saat (12'ye beş kala)."""
    for name, start, turns in (("HandHour", -0.09, 1), ("HandMinute", -math.pi / 6, 2)):
        pivot = bpy.data.objects.get(name)
        if pivot:
            pivot.rotation_mode = "XYZ"
            angle = start + 2 * math.pi * turns * t
            facing = Matrix.Rotation(math.pi / 4, 4, "Z") @ Matrix.Rotation(angle, 4, "Y")
            location = pivot.matrix_world.translation.copy()
            pivot.matrix_world = Matrix.Translation(location) @ facing


def small_islands(m, rnd):
    """Uzakta süzülen saat parçaları."""
    for x, y, z, s in ((-15.6, 3.4, 1.8, 0.75), (-2.4, 17.6, 0.8, 0.8), (6.9, 5.4, -2.3, 0.75), (-5.8, -6.9, -2.3, 0.75), (-9.6, 15.8, 2.3, 0.5)):
        with Group() as g:
            disc = bake(gear_mesh(1.5, 20, 0.3, m["brass"], 0))
            disc.location.z = -0.2
            cylinder((0, 0, -0.02), 1.3, 0.1, m["navy"], verts=40, bevel=0.02)
            cylinder((0, 0, -0.7), 0.5, 0.8, m["copper"], verts=24, top=1.0)
            grandfather_clock((-0.35, 0.35, 0.03), "-y", 2.0, m, rnd)
            hourglass((0.65, 0.3, 0.03), 0.9, m)
            lamp((-0.1, -0.7, 0.03), 0.9, m)
        g.place((x, y, z), (0, 0, rnd.uniform(-0.3, 0.6)), s)


def cloud_sea(rnd):
    pink = material("CloudPink", "#FFD9EC", rough=1.0, emit=0.12)
    for right, up, size in ((-11.0, -3.5, 1.6), (-7.8, -4.1, 1.35), (-4.9, -3.8, 1.15), (-1.8, -4.3, 1.1), (1.7, -4.2, 1.2), (5.0, -3.9, 1.3), (8.1, -4.0, 1.5), (11.2, -3.4, 1.6), (-10.8, 1.0, 0.75), (10.8, 0.6, 0.8), (-5.2, 8.6, 0.6), (5.6, 8.4, 0.65), (-9.2, 8.7, 0.7), (10.0, 8.6, 0.6), (-4.4, 0.0, 0.5), (4.6, 0.2, 0.5)):
        cloud(right, up, rnd.uniform(24, 34), size, pink, rnd)


def floating_gears():
    rnd = random.Random(3)
    places = ((-13.4, 0.4, 1.6), (-4.4, 3.4, 1.9), (-9.6, -4.6, 0.0), (4.7, 4.4, 0.4), (-4.6, 12.2, 2.4), (4.6, 12.8, 0.2), (-4.4, -4.2, -0.8), (-12.4, 4.6, 3.4), (1.0, 14.4, 2.6))
    return [{"Sprite": "minigear", "Row": i % 3, "X": x, "Y": y, "Z": z, "Bob": 0.2, "Period": round(rnd.uniform(4, 8), 2)} for i, (x, y, z) in enumerate(places)]


def build():
    reset()
    rnd = random.Random(29)
    m = materials()
    yield "Şafak ışığı"
    iso_camera(CENTER, WIDTH, HEIGHT)
    key_lights(key="#FFE6CC", key_strength=3.0, fill="#C084FC", fill_strength=1.3, ambient="#9A8CF0", ambient_strength=0.5)
    yield "Gökyüzü"
    backdrop("#F3A6C4", "#7B5BC9", "#1D1C5C", center_up=CENTER[1], stars=200, seed=15, star_color="#FFF6E6", clouds="#E59AD0")
    yield "Bulut denizi"
    cloud_sea(rnd)
    yield "Dev saat kulesi"
    clock_tower(m, rnd)
    for index, (ox, oy) in enumerate(ISLANDS):
        name = f"Platform {index + 1}"
        yield f"{name}: mermer gövde ve dev dişli"
        platform(ox, oy, index, m)
        yield f"{name}: dişli tahtası"
        floor(ox, oy, index, m)
        yield f"{name}: saatler, borular, lambalar"
        furnish(ox, oy, index, m, rnd)
    yield "Uzaktaki saat adaları"
    small_islands(m, rnd)
    save_decor(floating_gears())


# ---------------------------------------------------------------- Oyunda hareket eden parçalar

SIZES = {"S": (0.5, 8, 4, 0.17), "M": (1.0, 16, 4, 0.24), "L": (1.5, 24, 6, 0.3)}  # yarıçap, diş, delik, göbek


def stage():
    reset()
    key_lights(key="#FFE6CC", key_strength=3.0, fill="#C084FC", fill_strength=1.2, ambient="#B3A8F5", ambient_strength=0.6)
    return materials()


def sprites(pack):
    # Dişliler. Bir satır = delik deseninin tekrar ettiği açı (S, M: 90°, L: 60°), 24 kare
    for size, (radius, teeth, holes, hub) in SIZES.items():
        m = stage()
        violet = textured("MotorViolet", "#6A3FD0", "#9B6BFF", scale=6, rough=0.3, metal=0.6, bump=0.04)
        core = material("MotorCore", "#D9B8FF", emit=5)
        shining = textured("TargetGold", "#E0A52E", "#FFE08A", scale=6, rough=0.2, metal=1.0, bump=0.03, emit=0.18)
        kinds = {"Brass": (m["copper"] if size == "M" else m["brass"], m["steel"], None)}
        if size != "L":
            kinds["Motor"] = (violet, m["gold"], core)
        if size == "M":
            kinds["Target"] = (shining, m["ivory"], m["warm"])
        groups = {}
        for name, (body, rim, light) in kinds.items():
            with Group() as g:
                root = gear(radius, teeth, 0.2, body, rim, holes=holes if size != "S" else 0, hub=hub)
                if size == "S":  # küçük dişlide delik yerine dört nokta
                    for k in range(4):
                        a = k * math.pi / 2
                        cylinder((0.28 * math.cos(a), 0.28 * math.sin(a), 0.1), 0.035, 0.02, rim, verts=12, parent=root)
                if light:
                    cylinder((0, 0, 0.18), hub * 0.6, 0.05, light, verts=32, parent=root)
                    ring((0, 0, 0.12), radius - 0.16, 0.02, light, segments=72, parent=root)
            root.location.z = 0.2
            groups[name] = (root, [root] + list(root.children_recursive))
        shadow_catcher(0.03, 5)
        period = math.pi / 2 if size != "L" else math.pi / 3

        def pose(row, frame):
            for name, (root, objects) in groups.items():
                for obj in objects:
                    obj.hide_render = name != row
                root.rotation_euler.z = frame / 24 * period
        quality(56, transparent=True)
        width = {"S": 240, "M": 416, "L": 576}[size]
        height = {"S": 168, "M": 256, "L": 336}[size]
        pack.sheet("gear" + size, list(kinds), 24, pose, (0.06, 0.06, 0.16), width, height, fps=24)

    # Boş pim
    m = stage()
    cylinder((0, 0, 0.05), 0.17, 0.06, m["brass"], verts=32, bevel=0.012)
    cylinder((0, 0, 0.2), 0.065, 0.3, m["steel"], verts=20, bevel=0.012)
    ball((0, 0, 0.35), 0.068, m["warm"], detail=3, smooth=True)
    shadow_catcher(0.026, 3)
    quality(128, transparent=True)
    pack.sheet("peg", None, 1, lambda r, f: None, (0, 0, 0.16), 112, 128)

    # Köprü parçası
    m = stage()
    glow_line = material("BridgeGlow", "#FFC46B", emit=3)
    pivot = bpy.data.objects.new("Pivot", None)
    bpy.context.collection.objects.link(pivot)
    box((0, 0, -0.07), (0.86, 1.05, 0.12), m["navy"], bevel=0.03, parent=pivot)
    box((0, 0, -0.005), (0.62, 0.78, 0.02), m["marble"], bevel=0.01, parent=pivot)
    for side in (-1, 1):
        box((0, side * 0.5, -0.03), (0.86, 0.07, 0.14), m["brass"], bevel=0.02, parent=pivot)
        box((0, side * 0.42, 0.0), (0.7, 0.025, 0.012), glow_line, parent=pivot)
    under = bake(gear_mesh(0.36, 10, 0.1, m["copper"], 0))
    under.location, under.parent = (0, 0, -0.19), pivot

    def pose_bridge(row, frame):
        pivot.rotation_euler.z = 0 if row == "x" else math.pi / 2
    quality(96, transparent=True)
    pack.sheet("bridge", ["x", "y"], 1, pose_bridge, (0, 0, -0.1), 272, 192)

    # Gökyüzünde dönen küçük dişliler
    m = stage()
    trio = []
    for mat, radius, teeth in (("brass", 0.34, 10), ("copper", 0.26, 8), ("steel", 0.3, 9)):
        root = gear(radius, teeth, 0.09, m[mat], m["gold" if mat != "brass" else "steel"], hub=0.1)
        trio.append((root, teeth, [root] + list(root.children_recursive)))

    def pose_mini(row, frame):
        for i, (root, teeth, objects) in enumerate(trio):
            for obj in objects:
                obj.hide_render = i != int(row)
            root.rotation_euler = (Euler((1.1 - 0.5 * i, 0.4 * i - 0.2, 0.6)).to_matrix() @ Matrix.Rotation(frame / 12 * 2 * math.pi / teeth, 3, "Z")).to_euler()
    quality(72, transparent=True)
    pack.sheet("minigear", ["0", "1", "2"], 12, pose_mini, (0, 0, 0), 160, 160, fps=12)


def main():
    pack = Pack("Scenes/Tower", "scene")
    jobs = arguments() or ["background", "loops", "sprites"]
    if {"background", "preview", "loops"} & set(jobs):
        open_or_build("Tower", build)
    if "background" in jobs or "preview" in jobs:
        render_background(pack)
    if "loops" in jobs:
        center = TOWER + Vector((1.45, -1.45, CLOCK_Z))
        render_loop(pack, "clock", around(center, 560, 500), 30, pose_clock, fps=12)
    if "sprites" in jobs:
        sprites(pack)


if __name__ == "__main__":
    main()
