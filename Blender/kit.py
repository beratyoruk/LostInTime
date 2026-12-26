"""Sahnelerde ortak kullanılan malzeme ve modeller: ahşap, taş, kitap, raf, kaya, kristal, fener..."""
import math
import os
import random
import sys

sys.path.append(os.path.dirname(os.path.abspath(__file__)))
import bmesh
import bpy
from mathutils import Euler, Matrix, Vector, noise
from common import _materials
from iso import *

# Bütün "ada" sahnelerinin yerleşimi: üç bulmaca adası V biçiminde dizilir (IslandScene.cs ile aynı)
SPACING = 9.0
ISLANDS = [(-SPACING, 0.0), (0.0, 0.0), (0.0, SPACING)]
CENTER = (0.0, 2.7)  # 4K görselin ekran düzlemindeki ortası


# ---------------------------------------------------------------- Dokulu malzemeler

def textured(name, dark, light, scale=4.0, rough=0.6, metal=0.0, bump=0.25, kind="noise", stretch=(1, 1, 1), emit=0.0):
    """İki renk arasında değişen, hafif pürüzlü malzeme. kind: noise (taş, deri) veya wood (damarlı ahşap)."""
    if name in _materials:
        return _materials[name]
    mat = bpy.data.materials.new(name)
    mat.use_nodes = True
    tree = mat.node_tree
    shader = next(n for n in tree.nodes if n.type == "BSDF_PRINCIPLED")
    shader.inputs["Roughness"].default_value = rough
    shader.inputs["Metallic"].default_value = metal
    coordinates = tree.nodes.new("ShaderNodeNewGeometry")
    mapping = tree.nodes.new("ShaderNodeMapping")
    mapping.inputs["Scale"].default_value = stretch
    tree.links.new(coordinates.outputs["Position"], mapping.inputs["Vector"])
    noise_node = tree.nodes.new("ShaderNodeTexNoise")
    noise_node.inputs["Scale"].default_value = scale
    noise_node.inputs["Detail"].default_value = 8
    noise_node.inputs["Roughness"].default_value = 0.6
    tree.links.new(mapping.outputs[0], noise_node.inputs["Vector"])
    value = noise_node.outputs[0]
    if kind == "wood":
        wave = tree.nodes.new("ShaderNodeTexWave")
        wave.inputs["Scale"].default_value = scale
        wave.inputs["Distortion"].default_value = 6
        wave.inputs["Detail"].default_value = 3
        tree.links.new(mapping.outputs[0], wave.inputs["Vector"])
        value = wave.outputs[1]
    ramp = tree.nodes.new("ShaderNodeValToRGB")
    ramp.color_ramp.elements[0].color, ramp.color_ramp.elements[0].position = rgb(dark), 0.3
    ramp.color_ramp.elements[1].color, ramp.color_ramp.elements[1].position = rgb(light), 0.72
    tree.links.new(value, ramp.inputs[0])
    tree.links.new(ramp.outputs[0], shader.inputs["Base Color"])
    if emit:
        tree.links.new(ramp.outputs[0], shader.inputs["Emission Color"])
        shader.inputs["Emission Strength"].default_value = emit
    if bump:
        bump_node = tree.nodes.new("ShaderNodeBump")
        bump_node.inputs["Strength"].default_value = bump
        bump_node.inputs["Distance"].default_value = 0.05
        tree.links.new(value, bump_node.inputs["Height"])
        tree.links.new(bump_node.outputs[0], shader.inputs["Normal"])
    _materials[name] = mat
    return mat


def pages_material(name="Pages", color="#F3E3BF", line="#B9975C", axis="Z", scale=9.0):
    """Kitap sayfalarının yandan görünüşü: ince yatay çizgiler."""
    if name in _materials:
        return _materials[name]
    mat = material(name, color, rough=0.85)
    tree = mat.node_tree
    shader = next(n for n in tree.nodes if n.type == "BSDF_PRINCIPLED")
    geometry = tree.nodes.new("ShaderNodeNewGeometry")
    wave = tree.nodes.new("ShaderNodeTexWave")
    wave.bands_direction = axis
    wave.inputs["Scale"].default_value = scale
    wave.inputs["Distortion"].default_value = 0.6
    ramp = tree.nodes.new("ShaderNodeValToRGB")
    ramp.color_ramp.elements[0].color = rgb(line)
    ramp.color_ramp.elements[1].color, ramp.color_ramp.elements[1].position = rgb(color), 0.45
    tree.links.new(geometry.outputs["Position"], wave.inputs["Vector"])
    tree.links.new(wave.outputs[1], ramp.inputs[0])
    tree.links.new(ramp.outputs[0], shader.inputs["Base Color"])
    return mat


# ---------------------------------------------------------------- Genel şekiller

def move(objects, matrix):
    """Verilen nesneleri birlikte taşır / döndürür."""
    bpy.context.view_layer.update()
    for obj in objects:
        if obj.parent is None:
            obj.matrix_world = matrix @ obj.matrix_world


class Group:
    """with Group() as g: ... bloğunda oluşturulan bütün nesneleri toplar."""

    def __enter__(self):
        self._before = set(bpy.data.objects)
        self.objects = []
        return self

    def __exit__(self, *_):
        self.objects = [o for o in bpy.data.objects if o not in self._before]

    def place(self, loc=(0, 0, 0), rot=(0, 0, 0), scale=1.0):
        move(self.objects, Matrix.Translation(loc) @ Euler(rot).to_matrix().to_4x4() @ Matrix.Scale(scale, 4))
        return self


def rock(loc, radius, mat, scale=(1, 1, 1), seed=0, rough=0.35, detail=4, flat_top=False):
    """Gürültüyle bozulmuş kaya. flat_top: üstü düz (yüzen ada tabanı)."""
    bpy.ops.mesh.primitive_ico_sphere_add(subdivisions=detail, radius=1, location=loc)
    obj = bpy.context.object
    offset = Vector((seed * 7.13, seed * 3.7, seed * 1.9))
    for vertex in obj.data.vertices:
        p = vertex.co.normalized()
        bump = noise.fractal(p * 1.6 + offset, 0.9, 2.1, 5) * rough
        ridge = abs(noise.noise(p * 3.1 + offset)) * rough * 0.5
        vertex.co = p * (1 + bump - ridge)
        if flat_top and vertex.co.z > 0:
            vertex.co.z = 0
    obj.scale = Vector(scale) * radius
    return finish(obj, mat, smooth=False)


def crystal(loc, height, radius, mat, rot=(0, 0, 0), sides=6):
    """Sivri uçlu kristal."""
    mesh = bpy.data.meshes.new("Crystal")
    ring_low = [(radius * 0.8 * math.cos(a), radius * 0.8 * math.sin(a), 0) for a in (2 * math.pi * i / sides for i in range(sides))]
    ring_high = [(radius * math.cos(a), radius * math.sin(a), height * 0.7) for a in (2 * math.pi * i / sides for i in range(sides))]
    verts = ring_low + ring_high + [(0, 0, height)]
    faces = [tuple(range(sides))[::-1]]
    for i in range(sides):
        j = (i + 1) % sides
        faces += [(i, j, sides + j, sides + i), (sides + i, sides + j, 2 * sides)]
    mesh.from_pydata(verts, [], faces)
    mesh.materials.append(mat)
    obj = bpy.data.objects.new("Crystal", mesh)
    obj.location, obj.rotation_euler = loc, rot
    bpy.context.collection.objects.link(obj)
    return obj


# ---------------------------------------------------------------- Kitaplar ve raflar

def book(loc, size, cover, pages, rot=(0, 0, 0), trim=None, spine="-y", bevel=0.02, thickness=None):
    """Yatay duran kitap. size = (x, y, z). spine: sırtın baktığı yön."""
    w, d, h = size
    t = thickness or min(0.12, h * 0.16)
    with Group() as g:
        box((0, 0, h / 2 - t / 2), (w, d, t), cover, bevel=bevel)
        box((0, 0, -h / 2 + t / 2), (w, d, t), cover, bevel=bevel)
        inset = min(w, d) * 0.035
        if spine in ("-y", "+y"):
            side = -1 if spine == "-y" else 1
            box((0, side * (d / 2 - t / 2), 0), (w, t, h), cover, bevel=bevel)
            box((0, -side * inset / 2, 0), (w - 2 * inset, d - inset - t, h - 2 * t), pages)
        else:
            side = -1 if spine == "-x" else 1
            box((side * (w / 2 - t / 2), 0, 0), (t, d, h), cover, bevel=bevel)
            box((-side * inset / 2, 0, 0), (w - inset - t, d - 2 * inset, h - 2 * t), pages)
        if trim:
            corner = min(w, d) * 0.16
            for sx in (-1, 1):
                for sy in (-1, 1):
                    box((sx * (w / 2 - corner / 2), sy * (d / 2 - corner / 2), h / 2 - t / 2), (corner, corner, t * 1.25), trim, bevel=bevel * 0.7)
    return g.place(loc, rot)


BOOK_COLORS = ("#9B2C3B", "#1F6F78", "#C98A2B", "#4B3A9B", "#2F7D4F", "#B0532E", "#35508F", "#7B2D6B", "#D8C9A3", "#5A3524")


def book_materials():
    return [textured("Cover%d" % i, c, c, scale=30, rough=0.55, bump=0.15) for i, c in enumerate(BOOK_COLORS)]


def shelf(loc, width, height, facing, wood, rnd, depth=0.55, rows=None, glow=None):
    """Dolu kitaplık. facing: ön yüzünün baktığı yön ("+x" veya "-y")."""
    covers = book_materials()
    gold = material("Gold", "#E3B04B", rough=0.28, metal=1.0)
    rows = rows or max(2, round(height / 0.62))
    with Group() as g:  # -y yönüne bakan raf olarak kurulur
        t = 0.07
        box((0, depth / 2 - 0.03, height / 2), (width, 0.06, height), wood)
        for sx in (-1, 1):
            box((sx * (width / 2 - t / 2), 0, height / 2), (t, depth, height), wood, bevel=0.015)
        box((0, -0.02, height + 0.05), (width + 0.16, depth + 0.12, 0.12), wood, bevel=0.03)
        box((0, -0.02, 0.05), (width + 0.1, depth + 0.08, 0.12), wood, bevel=0.03)
        step = (height - 0.1) / rows
        for r in range(rows):
            z = 0.1 + r * step
            if r:
                box((0, 0, z), (width - t, depth - 0.04, 0.05), wood, bevel=0.01)
            x = -width / 2 + t + 0.03
            while x < width / 2 - t - 0.12:
                kind = rnd.random()
                if kind < 0.05:  # boşluk
                    x += rnd.uniform(0.08, 0.2)
                    continue
                if kind < 0.10 and x < width / 2 - 0.55:  # yatık kitap yığını
                    z2 = z + 0.03
                    for _ in range(rnd.randint(2, 3)):
                        h = rnd.uniform(0.06, 0.09)
                        box((x + 0.2, -0.04, z2 + h / 2), (0.36, 0.3, h), rnd.choice(covers), rot=(0, 0, rnd.uniform(-0.15, 0.15)))
                        z2 += h
                    x += 0.44
                    continue
                w = rnd.uniform(0.05, 0.11)
                h = rnd.uniform(0.6, 0.88) * (step - 0.08)
                lean = rnd.uniform(-0.12, 0.12) if rnd.random() < 0.12 else 0
                box((x + w / 2, -0.05 + rnd.uniform(-0.02, 0.03), z + 0.03 + h / 2), (w, depth * 0.62, h), rnd.choice(covers), rot=(0, lean, 0))
                if rnd.random() < 0.35:
                    box((x + w / 2, -0.05 - depth * 0.31, z + 0.03 + h * 0.75), (w * 1.02, 0.02, 0.025), gold)
                x += w + 0.006
    angle = {"-y": 0, "+x": math.pi / 2}[facing]
    return g.place(loc, (0, 0, angle))


def lantern(loc, warm, metal, scale=1.0, power=18, hang=0.0):
    """Işık saçan fener. hang > 0 ise yukarıdan zincirle asılıdır."""
    with Group() as g:
        cylinder((0, 0, 0.03), 0.13, 0.06, metal, verts=12, bevel=0.01)
        ball((0, 0, 0.2), 0.095, warm, scale=(1, 1, 1.25), detail=3, smooth=True)
        for i in range(4):
            a = math.pi / 4 + i * math.pi / 2
            limb((0.11 * math.cos(a), 0.11 * math.sin(a), 0.05), (0.1 * math.cos(a), 0.1 * math.sin(a), 0.36), 0.011, metal, verts=6)
        cylinder((0, 0, 0.41), 0.14, 0.1, metal, verts=12, top=0.03)
        if hang:
            limb((0, 0, 0.45), (0, 0, 0.45 + hang), 0.008, metal, verts=6)
    g.place(loc, scale=scale)
    if power:
        point_light(Vector(loc) + Vector((0, 0, 0.22 * scale)), "#FFB04D", power, radius=0.12)
    return g


def candle(loc, wax, height=0.3, radius=0.05, power=6):
    """Mum. Alevi oyunda ayrı bir animasyon olarak çizilir (Decor listesindeki "flame")."""
    cylinder((loc[0], loc[1], loc[2] + height / 2), radius, height, wax, verts=16, bevel=0.012, smooth=False)
    point_light((loc[0], loc[1], loc[2] + height + 0.12), "#FF9A3D", power, radius=0.05)
    return (round(loc[0], 3), round(loc[1], 3), round(loc[2] + height, 3))


# ---------------------------------------------------------------- Sahnenin yazdırılması

def arguments():
    return sys.argv[sys.argv.index("--") + 1:] if "--" in sys.argv else []


def write_card(folder, pixels):
    """Bölüm seçme ekranındaki küçük görsel: 4x4 pikselin ortalaması."""
    small = pixels[..., :3].reshape(HEIGHT // 4, 4, WIDTH // 4, 4, 3).mean(axis=(1, 3))
    write_jpg(os.path.join(folder, "card.jpg"), np.rint(small).astype(np.uint8), 92)


def render_background(pack, center=CENTER, samples=160, glow_strength=1.0):
    """Sahnenin 4K görseli. "preview" verilirse yarı boyutta, düşük kaliteyle geçici klasöre yazar."""
    scene = bpy.context.scene
    if "preview" in arguments():
        quality(40, transparent=False)
        scene.render.resolution_percentage = 50
        pixels = render_pixels(center, WIDTH, HEIGHT)
        folder = os.environ.get("PREVIEW", TEMP)
        write_jpg(os.path.join(folder, os.path.basename(pack.folder) + ".jpg"), glow(pixels, glow_strength), 92)
        print("RENDERED: önizleme")
        return
    start = time.time()
    quality(samples, transparent=False)
    pixels = render_pixels(center, WIDTH, HEIGHT)
    pixels = glow(pixels, glow_strength)
    write_jpg(os.path.join(pack.folder, "background.jpg"), pixels, 95)
    write_card(pack.folder, pixels)
    pack.info["Background"] = {"File": "background.jpg", "CenterX": center[0], "CenterY": center[1]}
    pack.info["Decor"] = json.loads(scene.get("decor", "[]"))
    pack.save()
    print(f"RENDERED: arka plan ({time.time() - start:.0f} sn)")


def render_loop(pack, name, rect, frames, pose, center=CENTER, samples=48, fps=12, columns=6, glow_strength=1.0):
    """Arka planın hareketli bir bölgesi. rect = 4K görselde (sol, üst, genişlik, yükseklik) piksel."""
    start = time.time()
    quality(samples, transparent=False)
    left, top, width, height = rect
    pad = 96  # ışıma bölgenin dışından da gelebilsin
    rows = math.ceil(frames / columns)
    sheet = np.zeros((rows * height, columns * width, 3), dtype=np.uint8)
    cx = center[0] + (left + width / 2 - WIDTH / 2) / PPU
    cy = center[1] - (top + height / 2 - HEIGHT / 2) / PPU
    for f in range(frames):
        pose(f / frames)
        bpy.context.view_layer.update()
        pixels = glow(render_pixels((cx, cy), width + 2 * pad, height + 2 * pad), glow_strength)[pad:-pad, pad:-pad, :3]
        r, c = divmod(f, columns)
        sheet[r * height:(r + 1) * height, c * width:(c + 1) * width] = pixels
    write_jpg(os.path.join(pack.folder, name + ".jpg"), sheet, 92)
    pack.info["Loops"][name] = {"File": name + ".jpg", "X": left, "Y": top, "Width": width, "Height": height,
                                "Frames": frames, "Columns": columns, "Fps": fps}
    pack.save()
    print(f"RENDERED: döngü {name} ({time.time() - start:.0f} sn)")


def pixel(point, center=CENTER):
    """Dünya noktasının 4K görseldeki pikseli (döngü bölgelerini belirlemek için)."""
    x, y = project(point)
    return round(WIDTH / 2 + (x - center[0]) * PPU), round(HEIGHT / 2 - (y - center[1]) * PPU)


def around(point, width, height, center=CENTER):
    x, y = pixel(point, center)
    return (max(0, x - width // 2), max(0, y - height // 2), width, height)


# ---------------------------------------------------------------- Adım adım kurulum

def construct(generator):
    """Kurulum üretecini ilerletir. Her adımın parçaları kendi adıyla bir koleksiyona konur."""
    for label in generator:
        start_step(label)
        yield label


def start_step(label):
    scene = bpy.context.scene
    collection = bpy.data.collections.new(label)
    scene.collection.children.link(collection)
    layer = bpy.context.view_layer
    layer.active_layer_collection = layer.layer_collection.children[collection.name]


def open_or_build(name, build):
    """Canlı pencerede kurulup kaydedilen sahne varsa onu açar (elle yapılan değişiklikler korunur)."""
    path = os.path.join(SCENES, name + ".blend")
    if "rebuild" not in arguments() and os.path.exists(path):
        bpy.ops.wm.open_mainfile(filepath=path)
        return
    for _ in construct(build()):
        pass
    save_blend(name)


def save_decor(items):
    """Oyunda hareket edecek süslerin listesi. Sahnenin içinde saklanır, render sırasında scene.json'a yazılır."""
    bpy.context.scene["decor"] = json.dumps(items)


# ---------------------------------------------------------------- Bulut, şelale, çokgen gövde

def prism(points, z0, z1, mat, bevel=0.0):
    """Üstten görünüşü verilen çokgen olan düz levha."""
    n = len(points)
    mesh = bpy.data.meshes.new("Prism")
    mesh.from_pydata([(x, y, z0) for x, y in points] + [(x, y, z1) for x, y in points], [],
                     [tuple(range(n))[::-1], tuple(range(n, 2 * n))] + [(i, (i + 1) % n, n + (i + 1) % n, n + i) for i in range(n)])
    mesh.materials.append(mat)
    obj = bpy.data.objects.new("Prism", mesh)
    bpy.context.collection.objects.link(obj)
    if bevel:
        modifier = obj.modifiers.new("Bevel", "BEVEL")
        modifier.width, modifier.segments = bevel, 2
    return obj


def cloud(right, up, depth, size, mat, rnd):
    """Ekran düzleminde (right, up) konumunda bulut: toplar tek gövdede eritilip yumuşatılır."""
    base = RIGHT * right + UP * up + FORWARD * depth
    shape = bmesh.new()
    count = rnd.randint(7, 10)
    for i in range(count):
        t = i / (count - 1) * 2 - 1
        r = size * (0.62 - 0.36 * abs(t)) * rnd.uniform(0.85, 1.2)
        p = RIGHT * (t * size * 1.6) + UP * (r * 0.5 + rnd.uniform(-0.05, 0.05) * size) + FORWARD * rnd.uniform(-0.5, 0.5) * size
        bmesh.ops.create_icosphere(shape, subdivisions=3, radius=r, matrix=Matrix.Translation(p))
        for _ in range(3):  # yüzeydeki küçük kabarıklıklar
            q = p + Vector([rnd.uniform(-1, 1) for _ in range(3)]).normalized() * r * 0.8
            bmesh.ops.create_icosphere(shape, subdivisions=2, radius=r * rnd.uniform(0.3, 0.5), matrix=Matrix.Translation(q))
    mesh = bpy.data.meshes.new("Cloud")
    shape.to_mesh(mesh)
    shape.free()
    mesh.materials.append(mat)
    obj = bpy.data.objects.new("Cloud", mesh)
    obj.location = base
    bpy.context.collection.objects.link(obj)
    melt = obj.modifiers.new("Erit", "REMESH")
    melt.mode, melt.voxel_size, melt.use_smooth_shade = "VOXEL", size * 0.05, True
    soft = obj.modifiers.new("Yumuşat", "SMOOTH")
    soft.factor, soft.iterations = 0.5, 7
    return obj


def water_material(name="Waterfall", dark="#1AA7B8", light="#D8FFFA", emit=0.55):
    """Aşağı akan su. "Flow" düğümünün fazı 0'dan 2π'ye gidince döngü kusursuz kapanır."""
    if name in _materials:
        return _materials[name]
    mat = bpy.data.materials.new(name)
    mat.use_nodes = True
    tree = mat.node_tree
    shader = next(n for n in tree.nodes if n.type == "BSDF_PRINCIPLED")
    shader.inputs["Roughness"].default_value = 0.2
    uv = tree.nodes.new("ShaderNodeUVMap")
    mapping = tree.nodes.new("ShaderNodeMapping")
    mapping.inputs["Scale"].default_value = (2.6, 0.55, 1)
    flow = tree.nodes.new("ShaderNodeTexWave")
    flow.name = "Flow"
    flow.bands_direction = "Y"
    flow.inputs["Scale"].default_value = 1.1
    flow.inputs["Distortion"].default_value = 9
    flow.inputs["Detail"].default_value = 3
    flow.inputs["Detail Scale"].default_value = 1.6
    ramp = tree.nodes.new("ShaderNodeValToRGB")
    ramp.color_ramp.elements[0].color, ramp.color_ramp.elements[0].position = rgb(dark), 0.25
    ramp.color_ramp.elements[1].color, ramp.color_ramp.elements[1].position = rgb(light), 0.95
    split = tree.nodes.new("ShaderNodeSeparateXYZ")
    fade = tree.nodes.new("ShaderNodeValToRGB")  # alta doğru sis olup kaybolur
    fade.color_ramp.elements[0].color, fade.color_ramp.elements[0].position = (0, 0, 0, 1), 0.0
    fade.color_ramp.elements[1].color, fade.color_ramp.elements[1].position = (0.92, 0.92, 0.92, 1), 0.55
    lift = tree.nodes.new("ShaderNodeMapRange")
    lift.inputs["From Min"].default_value, lift.inputs["From Max"].default_value = 0, 5
    tree.links.new(uv.outputs[0], mapping.inputs["Vector"])
    tree.links.new(mapping.outputs[0], flow.inputs["Vector"])
    tree.links.new(flow.outputs[1], ramp.inputs[0])
    tree.links.new(ramp.outputs[0], shader.inputs["Base Color"])
    tree.links.new(ramp.outputs[0], shader.inputs["Emission Color"])
    shader.inputs["Emission Strength"].default_value = emit
    tree.links.new(uv.outputs[0], split.inputs[0])
    tree.links.new(split.outputs["Y"], lift.inputs["Value"])
    tree.links.new(lift.outputs[0], fade.inputs[0])
    tree.links.new(fade.outputs[0], shader.inputs["Alpha"])
    _materials[name] = mat
    return mat


def pose_water(t):
    for mat in bpy.data.materials:
        if mat.use_nodes and "Flow" in mat.node_tree.nodes:
            mat.node_tree.nodes["Flow"].inputs["Phase Offset"].default_value = 2 * math.pi * t


def waterfall(top, out, width, height, mat, reach=0.55):
    """top: suyun çıktığı nokta, out: çıkış yönü. Öne doğru kavis yaparak dökülür. v = 5 üstte, 0 altta."""
    out, side = Vector(out), Vector((-out[1], out[0], 0))
    steps, columns = 28, 8
    verts, faces, coordinates = [], [], []
    for i in range(steps + 1):
        t = i / steps
        drop = height * t
        forward = reach * (1 - (1 - min(1, drop / (reach * 2.2))) ** 2)
        spread = width * (1 + 0.25 * t)
        for k in range(columns + 1):
            s = k / columns - 0.5
            bulge = 0.12 * math.cos(s * math.pi)
            verts.append(Vector(top) + out * (forward + bulge) + side * (s * spread) - Vector((0, 0, drop)))
            coordinates.append((s * width, 5 * (1 - t)))
    for i in range(steps):
        for k in range(columns):
            a = i * (columns + 1) + k
            faces.append((a, a + 1, a + columns + 2, a + columns + 1))
    mesh = bpy.data.meshes.new("Waterfall")
    mesh.from_pydata([tuple(v) for v in verts], [], faces)
    layer = mesh.uv_layers.new(name="UVMap")
    for loop in mesh.loops:
        layer.data[loop.index].uv = coordinates[loop.vertex_index]
    for polygon in mesh.polygons:
        polygon.use_smooth = True
    mesh.materials.append(mat)
    obj = bpy.data.objects.new("Waterfall", mesh)
    bpy.context.collection.objects.link(obj)
    return obj
