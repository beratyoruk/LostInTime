"""3. bölüm - Geleceğin Laboratuvarı: neon platformlar, soğutma şelaleleri ve uyuyan reaktör.

blender --background --python Blender/lab.py -- background | loops | sprites | preview
"""
import os
import sys

sys.path.append(os.path.dirname(os.path.abspath(__file__)))
from kit import *

REACTOR = Vector((-7.6, 7.6, -0.8))
ACCENTS = ("cyan", "teal", "violet")


def materials():
    return dict(
        hull=textured("LabHull", "#C9D6EA", "#EEF4FF", scale=3, rough=0.32, metal=0.05, bump=0.03),
        tile=textured("LabTile", "#33476E", "#435A88", scale=4, rough=0.25, metal=0.3, bump=0.04),
        tile2=textured("LabTile2", "#2A3C60", "#384D77", scale=4, rough=0.25, metal=0.3, bump=0.04),
        dark=material("LabDark", "#131C33", rough=0.45, metal=0.5),
        metal=material("LabMetal", "#8FA3C8", rough=0.25, metal=0.9),
        orange=material("LabOrange", "#FF8A3D", rough=0.4),
        cyan=material("LabCyan", "#38D6FF", emit=5),
        teal=material("LabTeal", "#2DE2B6", emit=4.2),
        violet=material("LabViolet", "#A66BFF", emit=5),
        amber=material("LabAmber", "#FFB547", emit=4),
        screen=material("LabScreen", "#1B8FD6", emit=1.1),
        glass=glass_material("LabGlass", "#A8E6FF", 0.22))


def glass_material(name, color, alpha):
    mat = material(name, color, rough=0.06)
    shader = next(n for n in mat.node_tree.nodes if n.type == "BSDF_PRINCIPLED")
    shader.inputs["Alpha"].default_value = alpha
    return mat


def platform(ox, oy, index, m):
    """Altıgen pahlı, ışık şeritli yüzen platform."""
    neon = m[ACCENTS[index]]
    outline = [(-3.25, -2.85), (-2.85, -3.25), (2.85, -3.25), (3.25, -2.85), (3.25, 2.85), (2.85, 3.25), (-2.85, 3.25), (-3.25, 2.85)]
    for z0, z1, scale, mat in ((-0.34, 0.0, 1.0, m["hull"]), (-0.44, -0.34, 0.985, neon), (-0.95, -0.44, 0.95, m["hull"]), (-1.25, -0.95, 0.72, m["dark"])):
        prism([(ox + x * scale, oy + y * scale) for x, y in outline], z0, z1, mat, bevel=0.03 if mat is not neon else 0)
    for i in range(4):  # alttaki itici motorlar
        x, y = ox + (1.5 if i % 2 else -1.5), oy + (1.5 if i // 2 else -1.5)
        cylinder((x, y, -1.42), 0.42, 0.4, m["metal"], verts=32, bevel=0.03, top=0.55)
        cylinder((x, y, -1.64), 0.36, 0.06, neon, verts=32, top=0.36)
        point_light((x, y, -2.1), {"cyan": "#38D6FF", "teal": "#2DE2B6", "violet": "#A66BFF"}[ACCENTS[index]], 25, 0.3)


def tiles(ox, oy, index, m):
    """5x5 lazer ızgarası (oyun alanı) ve iki yürüme şeridi."""
    neon = m[ACCENTS[index]]
    for i in range(6):
        for j in range(6):
            x, y = ox - 2.5 + i, oy - 2.5 + j
            if i == 5 or j == 0:  # yürüme şeridi
                box((x, y, 0.015), (0.96, 0.96, 0.05), m["hull"], bevel=0.015)
                box((x, y, 0.042), (0.12, 0.5, 0.006) if i == 5 and j else (0.5, 0.12, 0.006), m["orange"])
            else:
                box((x, y, 0.015), (0.955, 0.955, 0.05), m["tile"] if (i + j) % 2 else m["tile2"], bevel=0.015)
                box((x, y, 0.041), (0.1, 0.1, 0.004), m["metal"], rot=(0, 0, math.pi / 4))
    for a, b in (((-3, -2), (2, -2)), ((2, -2), (2, 3)), ((-3, 3), (2, 3)), ((-3, -2), (-3, 3))):
        limb((ox + a[0], oy + a[1], 0.045), (ox + b[0], oy + b[1], 0.045), 0.02, neon, verts=8)


def console(loc, facing, m, rnd):
    """Eğik ekranlı kontrol masası."""
    with Group() as g:
        box((0, 0.05, 0.3), (1.2, 0.42, 0.6), m["hull"], bevel=0.04)
        box((0, -0.17, 0.3), (1.0, 0.03, 0.38), m["dark"], bevel=0.01)
        box((0, -0.02, 0.68), (1.16, 0.5, 0.06), m["dark"], rot=(math.radians(24), 0, 0), bevel=0.015)
        for i in range(5):
            for k in range(3):
                mat = m[rnd.choice(("cyan", "amber", "teal", "violet", "metal", "metal"))]
                box((-0.44 + i * 0.22, -0.14 + k * 0.12, 0.66 + k * 0.053), (0.13, 0.06, 0.02), mat, rot=(math.radians(24), 0, 0))
        monitor((0, 0.22, 1.25), 1.1, 0.68, m, rnd)
    g.place(loc, (0, 0, {"-y": 0, "+x": math.pi / 2}[facing]))


def monitor(loc, w, h, m, rnd):
    x, y, z = loc
    box((x, y, z), (w, 0.07, h), m["dark"], bevel=0.02)
    box((x, y - 0.04, z), (w - 0.08, 0.01, h - 0.08), m["screen"])
    kind = rnd.randint(0, 2)
    light = m[rnd.choice(("cyan", "teal", "amber"))]
    if kind == 0:  # sütun grafiği
        for i in range(8):
            bar = rnd.uniform(0.1, h - 0.24)
            box((x - w / 2 + 0.16 + i * (w - 0.3) / 7.4, y - 0.05, z - h / 2 + 0.1 + bar / 2), (0.07, 0.01, bar), light)
    elif kind == 1:  # dalga
        points = [(x - w / 2 + 0.1 + i * (w - 0.2) / 40, y - 0.052, z + math.sin(i * 0.5) * h * 0.24 * math.sin(i * 0.12 + 0.5)) for i in range(41)]
        tube(points, 0.012, light)
    else:  # hedef halkası
        for r in (0.24, 0.16, 0.07):
            ring((x, y - 0.05, z), r * h / 0.68, 0.012, light, rot=(math.pi / 2, 0, 0), segments=40)
    limb((x, y + 0.02, z - h / 2), (x, y + 0.02, z - h / 2 - 0.25), 0.04, m["metal"])


def tank(loc, height, color, m):
    """İçinde ışıklı sıvı olan cam tüp."""
    x, y, z = loc
    liquid = material("Liquid" + color, color, emit=1.6)
    cylinder((x, y, z + 0.1), 0.4, 0.2, m["hull"], verts=32, bevel=0.03)
    cylinder((x, y, z + 0.2 + height / 2), 0.33, height, m["glass"], verts=40, smooth=True)
    cylinder((x, y, z + 0.2 + height * 0.42), 0.27, height * 0.8, liquid, verts=40, smooth=True)
    for i in range(3):
        ring((x, y, z + 0.28 + i * height / 2.2), 0.34, 0.025, m["metal"], segments=40)
    cylinder((x, y, z + 0.28 + height), 0.4, 0.16, m["hull"], verts=32, bevel=0.03)
    cylinder((x, y, z + 0.42 + height), 0.2, 0.14, m["dark"], verts=24, bevel=0.02)
    point_light((x + 0.45, y - 0.45, z + 0.2 + height / 2), color, 14, 0.25)


def server(loc, w, h, facing, m, rnd):
    """Işıkları yanan sunucu dolabı."""
    with Group() as g:
        box((0, 0, h / 2), (w, 0.55, h), m["hull"], bevel=0.035)
        box((0, -0.27, h / 2), (w - 0.14, 0.03, h - 0.16), m["dark"], bevel=0.01)
        rows = int((h - 0.3) / 0.16)
        for r in range(rows):
            z = 0.18 + r * 0.16
            box((0, -0.29, z), (w - 0.2, 0.012, 0.012), m["metal"])
            for c in range(int((w - 0.24) / 0.1)):
                if rnd.random() < 0.55:
                    box((-w / 2 + 0.17 + c * 0.1, -0.292, z + 0.075), (0.045, 0.012, 0.035), m[rnd.choice(("cyan", "cyan", "teal", "amber", "violet"))])
    g.place(loc, (0, 0, {"-y": 0, "+x": math.pi / 2}[facing]))


def furnish(ox, oy, index, m, rnd):
    """Arka kenarlardaki cihazlar; her adada farklı."""
    color = ("#38D6FF", "#2DE2B6", "#A66BFF")[index]
    if index == 0:
        server((ox - 3.3, oy - 0.9, 0), 1.1, 2.1, "+x", m, rnd)
        server((ox - 3.3, oy + 0.3, 0), 1.1, 2.5, "+x", m, rnd)
        tank((ox - 3.25, oy + 1.5, 0), 1.7, color, m)
        tank((ox - 3.2, oy + 2.5, 0), 2.1, color, m)
        console((ox - 1.8, oy + 3.3, 0), "-y", m, rnd)
        console((ox - 0.4, oy + 3.3, 0), "-y", m, rnd)
        server((ox + 0.95, oy + 3.3, 0), 1.0, 1.7, "-y", m, rnd)
    elif index == 1:
        tank((ox - 3.25, oy - 0.8, 0), 1.3, color, m)
        console((ox - 3.3, oy + 0.45, 0), "+x", m, rnd)
        server((ox - 3.3, oy + 1.8, 0), 1.2, 1.9, "+x", m, rnd)
        tank((ox - 2.6, oy + 3.2, 0), 1.6, color, m)
        tank((ox - 1.6, oy + 3.25, 0), 1.2, color, m)
        console((ox - 0.2, oy + 3.3, 0), "-y", m, rnd)
        server((ox + 1.1, oy + 3.3, 0), 0.9, 1.3, "-y", m, rnd)
    else:
        console((ox - 3.3, oy - 0.7, 0), "+x", m, rnd)
        server((ox - 3.3, oy + 0.7, 0), 1.2, 2.2, "+x", m, rnd)
        tank((ox - 3.2, oy + 2.0, 0), 2.3, color, m)
        server((ox - 2.0, oy + 3.3, 0), 1.2, 2.6, "-y", m, rnd)
        server((ox - 0.75, oy + 3.3, 0), 1.0, 2.0, "-y", m, rnd)
        tank((ox + 0.45, oy + 3.25, 0), 1.4, color, m)
        tank((ox + 1.4, oy + 3.25, 0), 1.0, color, m)


def reactor(m):
    """Arkadaki dev reaktör: halkalar arasında yüzen çekirdek. Halkalar oyunda döner (loop)."""
    x, y, z = REACTOR
    prism([(x + 3.0 * math.cos(a), y + 3.0 * math.sin(a)) for a in (i * math.pi / 6 for i in range(12))], z - 0.5, z, m["hull"], bevel=0.05)
    prism([(x + 2.9 * math.cos(a), y + 2.9 * math.sin(a)) for a in (i * math.pi / 6 for i in range(12))], z - 0.62, z - 0.5, m["cyan"])
    prism([(x + 2.4 * math.cos(a), y + 2.4 * math.sin(a)) for a in (i * math.pi / 6 for i in range(12))], z - 1.2, z - 0.62, m["dark"], bevel=0.04)
    cylinder((x, y, z + 0.15), 1.5, 0.3, m["dark"], verts=48, bevel=0.05)
    cylinder((x, y, z + 0.4), 0.9, 0.3, m["metal"], verts=48, bevel=0.04, top=0.6)
    for i in range(4):  # çekirdeği tutan kollar
        a = math.pi / 4 + i * math.pi / 2
        p = [(x + r * math.cos(a), y + r * math.sin(a), z + h) for r, h in ((2.3, 0.0), (2.55, 1.2), (2.3, 2.6), (1.75, 3.5))]
        for a0, b0 in zip(p, p[1:]):
            limb(a0, b0, 0.13, m["hull"], verts=16)
            ball(b0, 0.17, m["orange"], detail=3, smooth=True)
        limb(p[-1], (x + 1.3 * math.cos(a), y + 1.3 * math.sin(a), z + 3.4), 0.06, m["metal"])
    core = ball((x, y, z + 2.15), 0.62, material("ReactorCore", "#8FF3FF", emit=7), detail=5, smooth=True)
    core.name = "ReactorCore"
    for i, (radius, thick, mat) in enumerate(((1.05, 0.05, "metal"), (1.35, 0.06, "hull"), (1.68, 0.05, "metal"))):
        pivot = bpy.data.objects.new(f"ReactorRing{i}", None)
        pivot.location = (x, y, z + 2.15)
        bpy.context.collection.objects.link(pivot)
        ring((0, 0, 0), radius, thick, m[mat], segments=96, parent=pivot)
        ring((0, 0, 0), radius + thick * 0.9, 0.014, m["cyan"], segments=96, parent=pivot)
        for k in range(6):
            a = k * math.pi / 3
            box((radius * math.cos(a), radius * math.sin(a), 0), (0.2, 0.26, 0.16), m["orange"] if k % 2 else m["dark"], rot=(0, 0, a), bevel=0.02, parent=pivot)
    pose_reactor(0.0)
    point_light((x + 1.4, y - 1.4, z + 2.2), "#6FE8FF", 420, 0.6)


def pose_reactor(t):
    """t: 0-1 döngü. Her halka kendi ekseninde tam sayıda 60° döner, böylece döngü kusursuz kapanır."""
    turn = t * math.pi / 3
    for i, (tilt, speed) in enumerate((((1.2, 0.3), 2), ((0.5, 1.1), -1), ((1.5, -0.6), 1))):
        pivot = bpy.data.objects.get(f"ReactorRing{i}")
        if pivot:
            pivot.rotation_euler = (Euler((tilt[0], tilt[1], 0)).to_matrix() @ Euler((0, 0, turn * speed)).to_matrix()).to_euler()
    core = bpy.data.objects.get("ReactorCore")
    if core:
        s = 1 + 0.07 * math.sin(2 * math.pi * t)
        core.scale = (s, s, s)


def skyline(m, rnd):
    """Aşağıda ve arkada, sisin içinde kaybolan gelecek şehri."""
    tower = textured("CityTower", "#16294A", "#22406B", scale=2, rough=0.5, metal=0.3, bump=0.05)
    window = material("CityWindow", "#7FD6FF", emit=1.5)
    warm = material("CityWindowWarm", "#FFC27A", emit=1.5)
    for i in range(46):
        sx, up = rnd.uniform(-12.5, 12.5), rnd.uniform(-9.5, -3.4)
        depth = 38 + rnd.uniform(0, 10)  # sis düzlemlerinin tamamen arkasında
        base = RIGHT * sx + UP * up + FORWARD * depth
        w, d, h = rnd.uniform(0.7, 1.5), rnd.uniform(0.7, 1.5), rnd.uniform(3, 7.5) * (1.25 if abs(sx) > 7 else 0.75)
        box((base.x, base.y, base.z + h / 2 - 7), (w, d, h + 14), tower)  # tabanı görselin altında kalır
        for k in range(int(h * 5)):
            if rnd.random() < 0.6:
                z = base.z + h - 0.2 - k * 0.19
                mat = warm if rnd.random() < 0.25 else window
                if rnd.random() < 0.5:
                    box((base.x + rnd.uniform(-0.3, 0.3) * w, base.y - d / 2 - 0.005, z), (rnd.uniform(0.1, 0.4) * w, 0.01, 0.05), mat)
                else:
                    box((base.x + w / 2 + 0.005, base.y + rnd.uniform(-0.3, 0.3) * d, z), (0.01, rnd.uniform(0.1, 0.4) * d, 0.05), mat)
        if rnd.random() < 0.4:
            limb((base.x, base.y, base.z + h), (base.x, base.y, base.z + h + 0.6), 0.02, m["metal"], verts=6)
            ball((base.x, base.y, base.z + h + 0.62), 0.05, m["amber"], detail=2)


def haze(center_up, height, color, strength, depth):
    """Şehrin altını örten yumuşak sis: aşağıdan yukarı saydamlaşan ışıklı düzlem."""
    mat = bpy.data.materials.new("Haze")
    mat.use_nodes = True
    tree = mat.node_tree
    tree.nodes.clear()
    coordinates = tree.nodes.new("ShaderNodeTexCoord")
    separate = tree.nodes.new("ShaderNodeSeparateXYZ")
    ramp = tree.nodes.new("ShaderNodeValToRGB")
    ramp.color_ramp.elements[0].color, ramp.color_ramp.elements[0].position = (strength,) * 3 + (1,), 0.15
    ramp.color_ramp.elements[1].color, ramp.color_ramp.elements[1].position = (0, 0, 0, 1), 0.95
    ramp.color_ramp.interpolation = "EASE"
    emission = tree.nodes.new("ShaderNodeEmission")
    emission.inputs[0].default_value = rgb(color)
    clear = tree.nodes.new("ShaderNodeBsdfTransparent")
    mix = tree.nodes.new("ShaderNodeMixShader")
    output = tree.nodes.new("ShaderNodeOutputMaterial")
    tree.links.new(coordinates.outputs["Generated"], separate.inputs[0])
    tree.links.new(separate.outputs["Y"], ramp.inputs[0])
    tree.links.new(ramp.outputs[0], mix.inputs[0])
    tree.links.new(clear.outputs[0], mix.inputs[1])
    tree.links.new(emission.outputs[0], mix.inputs[2])
    tree.links.new(mix.outputs[0], output.inputs[0])
    mesh = bpy.data.meshes.new("Haze")
    mesh.from_pydata([(-14, -height / 2, 0), (14, -height / 2, 0), (14, height / 2, 0), (-14, height / 2, 0)], [], [(0, 1, 2, 3)])
    mesh.materials.append(mat)
    plane = bpy.data.objects.new("Haze", mesh)
    plane.location = UP * center_up + FORWARD * depth
    plane.rotation_euler = (math.radians(60), 0, math.radians(45))
    only_camera(plane)
    bpy.context.collection.objects.link(plane)


def pipes(m):
    """Adaları reaktöre bağlayan kablolar."""
    for (sx, sy), mat in (((-SPACING + 1.2, 3.3), "cyan"), ((-3.3, 1.2), "teal"), ((-3.3, SPACING - 1.0), "violet"), ((-1.2, 3.3), "teal")):
        start = Vector((sx, sy, -0.6))
        end = Vector((REACTOR.x + (1.9 if sx > -5 else -0.4), REACTOR.y - 2.3 if sy < 5 else REACTOR.y - 0.2, REACTOR.z - 0.6))
        points = []
        for i in range(31):
            t = i / 30
            p = start.lerp(end, t)
            p.z -= 1.5 * math.sin(math.pi * t)
            points.append(p)
        tube(points, 0.085, m["dark"])
        tube([p + Vector((0.05, -0.05, 0.06)) for p in points], 0.018, m[mat])


def drones():
    rnd = random.Random(8)
    places = ((-13.2, 1.8, 2.8), (-4.4, 4.0, 2.4), (-9.5, -4.4, 0.6), (4.8, 3.6, 1.4), (-4.6, 12.6, 2.8), (3.6, 14.0, 1.6), (-3.8, -5.0, -0.4))
    return [{"Sprite": "drone", "Row": i % 2, "X": x, "Y": y, "Z": z, "Bob": 0.22, "Period": round(rnd.uniform(3.5, 6), 2)} for i, (x, y, z) in enumerate(places)]


def build():
    reset()
    rnd = random.Random(21)
    m = materials()
    yield "Işıklar"
    iso_camera(CENTER, WIDTH, HEIGHT)
    key_lights(key="#F2F7FF", key_strength=2.7, fill="#38BDF8", fill_strength=1.2, ambient="#4D7FD6", ambient_strength=0.55)
    sun((-0.8, 0.5, 0.35), "#7C5CFF", 1.0, angle=25)
    yield "Gece göğü"
    backdrop("#0A2C4A", "#0C1C40", "#140F36", center_up=CENTER[1], stars=260, seed=5, star_color="#BFE9FF", clouds="#1E6FA8")
    yield "Uzaktaki şehir"
    skyline(m, rnd)
    haze(-2.6, 7.0, "#1C8FC9", 0.75, 25)
    haze(-4.4, 4.0, "#5CE1E6", 0.45, 24)
    yield "Reaktör"
    reactor(m)
    yield "Kablolar"
    pipes(m)
    for index, (ox, oy) in enumerate(ISLANDS):
        name = f"Platform {index + 1}"
        yield f"{name}: gövde ve motorlar"
        platform(ox, oy, index, m)
        yield f"{name}: lazer ızgarası"
        tiles(ox, oy, index, m)
        yield f"{name}: cihazlar"
        furnish(ox, oy, index, m, rnd)
    save_decor(drones())


# ---------------------------------------------------------------- Oyunda hareket eden parçalar

def stage():
    reset()
    key_lights(key="#F2F7FF", key_strength=2.7, fill="#38BDF8", fill_strength=1.1, ambient="#7FA6E8", ambient_strength=0.6)
    return materials()


def sprites(pack):
    # Döner ayna (ve ışını bölen prizma): 0. kare "/" yönü, 12. kare "\" yönü
    for name, glass_color, rim in (("mirror", "#DFF6FF", "metal"), ("splitter", "#C79BFF", "violet")):
        m = stage()
        face = material("MirrorFace", glass_color, rough=0.04, metal=1.0 if name == "mirror" else 0.2, emit=0.12 if name == "mirror" else 0.9)
        base = cylinder((0, 0, 0.07), 0.38, 0.14, m["hull"], verts=48, bevel=0.03)
        ring((0, 0, 0.145), 0.31, 0.018, m["cyan" if name == "mirror" else "violet"], segments=64)
        pivot = bpy.data.objects.new("Pivot", None)
        bpy.context.collection.objects.link(pivot)
        cylinder((0, 0, 0.2), 0.17, 0.12, m["dark"], verts=32, bevel=0.02, parent=pivot)
        box((0, 0, 0.56), (0.86, 0.07, 0.66), m[rim] if name == "mirror" else m["metal"], bevel=0.03, parent=pivot)
        for side in (-1, 1):
            box((0, side * 0.038, 0.56), (0.74, 0.012, 0.54), face, bevel=0.004, parent=pivot)
            box((side * 0.41, 0, 0.56), (0.05, 0.12, 0.7), m["orange"], bevel=0.015, parent=pivot)
        shadow_catcher(0, 3)

        def pose(row, frame):
            pivot.rotation_euler.z = math.radians(45) - frame / 24 * math.pi
        quality(96, transparent=True)
        pack.sheet(name, None, 24, pose, (0, 0, 0.4), 224, 224, fps=60)

    # Lazer kaynağı: dört yön
    m = stage()
    pivot = bpy.data.objects.new("Pivot", None)
    bpy.context.collection.objects.link(pivot)
    cylinder((0, 0, 0.09), 0.40, 0.18, m["dark"], verts=8, bevel=0.03, parent=pivot)
    box((-0.08, 0, 0.45), (0.56, 0.5, 0.46), m["hull"], bevel=0.05, parent=pivot)
    cylinder((0.28, 0, 0.45), 0.17, 0.3, m["metal"], rot=(0, math.pi / 2, 0), verts=32, bevel=0.02, parent=pivot)
    cylinder((0.44, 0, 0.45), 0.10, 0.04, material("LaserRed", "#FF4D6D", emit=6), rot=(0, math.pi / 2, 0), verts=24, parent=pivot)
    for side in (-1, 1):
        box((-0.08, side * 0.255, 0.45), (0.36, 0.02, 0.07), m["orange"], parent=pivot)
    box((-0.08, 0, 0.69), (0.3, 0.26, 0.05), material("LaserRed", "#FF4D6D", emit=6), bevel=0.015, parent=pivot)
    shadow_catcher(0, 3)
    turns = {"Right": 0, "Up": 90, "Left": 180, "Down": 270}

    def pose_emitter(row, frame):
        pivot.rotation_euler.z = math.radians(turns[row])
    quality(96, transparent=True)
    pack.sheet("emitter", list(turns), 1, pose_emitter, (0, 0, 0.36), 224, 208)

    # Enerji küresi: sönük ve yanan
    m = stage()
    shell = material("OrbShell", "#2DE2B6", rough=0.1)
    shader = next(n for n in shell.node_tree.nodes if n.type == "BSDF_PRINCIPLED")
    cylinder((0, 0, 0.07), 0.36, 0.14, m["hull"], verts=48, bevel=0.03)
    cylinder((0, 0, 0.17), 0.2, 0.1, m["dark"], verts=32, bevel=0.02)
    orb = ball((0, 0, 0.5), 0.25, shell, detail=5, smooth=True)
    halo = ring((0, 0, 0.5), 0.36, 0.024, m["metal"], segments=64)
    shadow_catcher(0, 3)

    def pose_orb(row, frame):
        lit = row == "Lit"
        t = 2 * math.pi * frame / 16
        shader.inputs["Base Color"].default_value = rgb("#34FFC6" if lit else "#3E5D78")
        shader.inputs["Emission Color"].default_value = rgb("#34FFC6")
        shader.inputs["Emission Strength"].default_value = 3.2 + 0.8 * math.sin(t) if lit else 0.05
        halo.rotation_euler = (0.5 * math.sin(t), 0.5 * math.cos(t), 0)
        orb.location.z = 0.5 + (0.03 * math.sin(t) if lit else 0)
    quality(72, transparent=True)
    pack.sheet("orb", ["Off", "Lit"], 16, pose_orb, (0, 0, 0.36), 208, 208, fps=12)

    # Kristal engel
    m = stage()
    rock_mat = textured("CrystalRock", "#1D2A47", "#31456E", scale=5, rough=0.8, bump=0.5)
    gem = material("BlockGem", "#5B7BE0", rough=0.12, emit=0.35)
    rock((0, 0, 0.02), 0.4, rock_mat, scale=(1, 1, 0.45), seed=3, flat_top=False)
    rnd = random.Random(2)
    for i in range(9):
        a = i * 2.4
        r = 0.04 + 0.026 * i
        crystal((r * math.cos(a), r * math.sin(a), 0.05), rnd.uniform(0.45, 0.85) * (1 - 0.05 * i), 0.11, gem, rot=(-0.9 * r * math.sin(a) * 2, 0.9 * r * math.cos(a) * 2, a))
    shadow_catcher(0, 3)
    quality(128, transparent=True)
    pack.sheet("crystal", None, 1, lambda r, f: None, (0, 0, 0.38), 224, 224)

    # Işık köprüsü paneli
    m = stage()
    light = material("BridgeLight", "#4FE3FF", emit=1.3)
    shader = next(n for n in light.node_tree.nodes if n.type == "BSDF_PRINCIPLED")
    shader.inputs["Alpha"].default_value = 0.55
    pivot = bpy.data.objects.new("Pivot", None)
    bpy.context.collection.objects.link(pivot)
    box((0, 0, -0.04), (0.82, 1.2, 0.05), light, bevel=0.01, parent=pivot)
    for side in (-1, 1):
        box((0, side * 0.62, -0.05), (0.84, 0.07, 0.12), m["hull"], bevel=0.02, parent=pivot)
        box((0, side * 0.62, 0.015), (0.7, 0.025, 0.012), m["cyan"], parent=pivot)
    for i in range(3):
        box((-0.27 + i * 0.27, 0, -0.008), (0.02, 1.14, 0.006), m["cyan"], parent=pivot)

    def pose_bridge(row, frame):
        pivot.rotation_euler.z = 0 if row == "x" else math.pi / 2
    quality(96, transparent=True)
    pack.sheet("bridge", ["x", "y"], 1, pose_bridge, (0, 0, -0.05), 272, 176)

    # Devriye gezen küçük dron
    m = stage()
    body = ball((0, 0, 0), 0.17, m["hull"], scale=(1, 1, 0.8), detail=4, smooth=True)
    eyes = [ball((0.075, -0.115, 0.01), 0.07, m["cyan"], detail=3, smooth=True), ball((0.075, -0.115, 0.01), 0.07, m["amber"], detail=3, smooth=True)]
    ring((0, 0, 0), 0.19, 0.022, m["dark"], segments=48)
    rotors = []
    for i in range(4):
        a = math.pi / 4 + i * math.pi / 2
        x, y = 0.3 * math.cos(a), 0.3 * math.sin(a)
        limb((0.12 * math.cos(a), 0.12 * math.sin(a), 0), (x, y, 0.05), 0.02, m["metal"], verts=8)
        ring((x, y, 0.07), 0.12, 0.014, m["orange"], segments=32)
        rotors.append(box((x, y, 0.075), (0.22, 0.025, 0.008), m["dark"]))

    def pose_drone(row, frame):
        for i, eye in enumerate(eyes):
            eye.hide_render = i != int(row)
        for i, rotor in enumerate(rotors):
            rotor.rotation_euler.z = (1 if i % 2 else -1) * frame / 6 * math.pi
    quality(64, transparent=True)
    pack.sheet("drone", ["0", "1"], 6, pose_drone, (0, 0, 0), 176, 128, fps=24)


def main():
    pack = Pack("Scenes/Lab", "scene")
    jobs = arguments() or ["background", "loops", "sprites"]
    if {"background", "preview", "loops"} & set(jobs):
        open_or_build("Lab", build)
    if "background" in jobs or "preview" in jobs:
        render_background(pack)
    if "loops" in jobs:
        render_loop(pack, "reactor", around(REACTOR + Vector((0, 0, 2.15)), 640, 640), 24, pose_reactor, fps=12)
    if "sprites" in jobs:
        sprites(pack)


if __name__ == "__main__":
    main()
