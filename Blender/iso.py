"""İzometrik sahnelerin ortak altyapısı: kamera, ışık, kare kare render, sprite sayfası ve ışıma.

Bütün bölümler aynı kamerayla çekilir. Bu sayede ayrı ayrı render edilen parçalar (robot, ayna,
taş blok...) oyunda sahnenin üzerine piksel piksel oturur. Oyun tarafındaki karşılığı IsoCamera.cs.
"""
import json
import math
import os
import struct
import sys
import time
import zlib

sys.path.append(os.path.dirname(os.path.abspath(__file__)))
import bpy
import numpy as np
from mathutils import Matrix, Vector
from common import *

PPU = 160                       # 4K sahnede 1 birimin (1 kare kenarının) piksel karşılığı
WIDTH, HEIGHT = 3840, 2160
RIGHT = Vector((0.70710678, 0.70710678, 0))
UP = Vector((-0.35355339, 0.35355339, 0.8660254))
FORWARD = Vector((-0.61237244, 0.61237244, -0.5))
TEMP = os.path.join(os.environ.get("TEMP", "/tmp"), "lostintime_render_%d" % os.getpid())


# ---------------------------------------------------------------- Kamera ve ışık

def project(point):
    """Dünya noktasını ekran düzlemine (birim cinsinden sağ, yukarı) çevirir."""
    point = Vector(point)
    return point.dot(RIGHT), point.dot(UP)


def iso_camera(center, width, height):
    """center: ekran düzlemindeki orta nokta (birim). Aynı sahnenin herhangi bir parçasını çeker."""
    scene = bpy.context.scene
    camera_object = scene.camera
    if camera_object is None:
        data = bpy.data.cameras.new("IsoCamera")
        data.type = "ORTHO"
        data.clip_end = 400
        camera_object = bpy.data.objects.new("IsoCamera", data)
        scene.collection.objects.link(camera_object)
        scene.camera = camera_object
    camera_object.data.ortho_scale = max(width, height) / PPU
    camera_object.location = RIGHT * center[0] + UP * center[1] - FORWARD * 100
    camera_object.rotation_euler = (math.radians(60), 0, math.radians(45))
    scene.render.resolution_x = width
    scene.render.resolution_y = height


def sun(direction, color, strength, angle=6.0, shadow=True):
    """direction: ışığın geldiği yön."""
    data = bpy.data.lights.new("Sun", "SUN")
    data.color = rgb(color)[:3]
    data.energy = strength
    data.angle = math.radians(angle)
    data.use_shadow = shadow
    obj = bpy.data.objects.new("Sun", data)
    obj.rotation_euler = Vector(direction).to_track_quat("Z", "Y").to_euler()
    bpy.context.collection.objects.link(obj)
    return obj


def key_lights(key="#FFF4E6", key_strength=3.2, fill="#7C8CFF", fill_strength=0.9, ambient="#8FA0FF", ambient_strength=0.5):
    """Bütün sahnelerde ana ışık aynı yönden gelir; robotun gölgesi her bölümde doğru görünür."""
    world_color(ambient, ambient_strength)
    sun((-0.25, -0.85, 1.15), key, key_strength, angle=7)
    sun((0.9, 0.5, 0.55), fill, fill_strength, angle=30)


def backdrop(bottom, middle, top, center_up=2.0, center_right=0.0, stars=0, seed=1, star_color="#FFFFFF", clouds=None):
    """Sahnenin arkasındaki renk geçişi (uzay, gökyüzü). Yalnızca kamera görür, ışık vermez."""
    mat = bpy.data.materials.new("Backdrop")
    mat.use_nodes = True
    tree = mat.node_tree
    tree.nodes.clear()
    coordinates = tree.nodes.new("ShaderNodeTexCoord")
    separate = tree.nodes.new("ShaderNodeSeparateXYZ")
    noise = tree.nodes.new("ShaderNodeTexNoise")
    noise.inputs["Scale"].default_value = 2.2
    noise.inputs["Detail"].default_value = 6
    add = tree.nodes.new("ShaderNodeMath")
    add.operation = "MULTIPLY_ADD"
    add.inputs[1].default_value = 0.35
    ramp = tree.nodes.new("ShaderNodeValToRGB")
    ramp.color_ramp.elements[0].color = rgb(bottom)
    ramp.color_ramp.elements[0].position = 0.12
    ramp.color_ramp.elements[1].color = rgb(top)
    ramp.color_ramp.elements[1].position = 1.0
    ramp.color_ramp.elements.new(0.55).color = rgb(middle)
    emission = tree.nodes.new("ShaderNodeEmission")
    output = tree.nodes.new("ShaderNodeOutputMaterial")
    tree.links.new(coordinates.outputs["Generated"], separate.inputs[0])
    tree.links.new(coordinates.outputs["Generated"], noise.inputs["Vector"])
    tree.links.new(noise.outputs[0], add.inputs[0])
    offset = tree.nodes.new("ShaderNodeMath")
    offset.operation = "SUBTRACT"
    offset.inputs[1].default_value = 0.17
    tree.links.new(separate.outputs["Y"], offset.inputs[0])
    tree.links.new(offset.outputs[0], add.inputs[2])
    tree.links.new(add.outputs[0], ramp.inputs[0])
    color = ramp.outputs[0]
    if clouds:  # nebula: seyrek, yumuşak renkli bulutlar
        cloud = tree.nodes.new("ShaderNodeTexNoise")
        cloud.inputs["Scale"].default_value = 3.4
        cloud.inputs["Detail"].default_value = 9
        cloud.inputs["Distortion"].default_value = 0.7
        cloud.inputs["Roughness"].default_value = 0.55
        tree.links.new(coordinates.outputs["Generated"], cloud.inputs["Vector"])
        mask = tree.nodes.new("ShaderNodeValToRGB")
        mask.color_ramp.elements[0].position, mask.color_ramp.elements[0].color = 0.5, (0, 0, 0, 1)
        mask.color_ramp.elements[1].position, mask.color_ramp.elements[1].color = 0.82, (0.55, 0.55, 0.55, 1)
        tree.links.new(cloud.outputs[0], mask.inputs[0])
        mix = tree.nodes.new("ShaderNodeMix")
        mix.data_type = "RGBA"
        tree.links.new(mask.outputs[0], next(s for s in mix.inputs if s.name == "Factor" and s.type == "VALUE"))
        tree.links.new(color, next(s for s in mix.inputs if s.name == "A" and s.type == "RGBA"))
        next(s for s in mix.inputs if s.name == "B" and s.type == "RGBA").default_value = rgb(clouds)
        color = next(s for s in mix.outputs if s.type == "RGBA")
    tree.links.new(color, emission.inputs[0])
    tree.links.new(emission.outputs[0], output.inputs[0])

    mesh = bpy.data.meshes.new("Backdrop")
    w, h = 26, 15
    mesh.from_pydata([(-w / 2, -h / 2, 0), (w / 2, -h / 2, 0), (w / 2, h / 2, 0), (-w / 2, h / 2, 0)], [], [(0, 1, 2, 3)])
    mesh.materials.append(mat)
    plane = bpy.data.objects.new("Backdrop", mesh)
    plane.location = RIGHT * center_right + UP * center_up + FORWARD * 60
    plane.rotation_euler = (math.radians(60), 0, math.radians(45))
    only_camera(plane)
    bpy.context.collection.objects.link(plane)

    if stars:
        import random
        rnd = random.Random(seed)
        glow = [material(f"Star{i}", star_color, emit=e) for i, e in enumerate((0.35, 0.8, 1.6))]
        for _ in range(stars):
            x, y = rnd.uniform(-12, 12) + center_right, rnd.uniform(-6.75, 6.75) + center_up
            size = rnd.choice((0.007, 0.007, 0.01, 0.01, 0.013, 0.02))
            star = ball(RIGHT * x + UP * y + FORWARD * 58, size, rnd.choice(glow), detail=1)
            only_camera(star)
    return plane


def sky_clock(center, radius, color, strength):
    """Gökyüzünde silik, dev bir saat kadranı: oyunun zaman teması."""
    glow_material = material("SkyClock", color, emit=strength)
    parts = []
    basis = Matrix((RIGHT, UP, -FORWARD)).transposed().to_4x4()
    for r, w in ((1.0, 0.012), (0.93, 0.005), (0.66, 0.006)):
        parts.append(ring((0, 0, 0), radius * r, radius * w, glow_material, segments=128))
    for i in range(60):
        a = i * math.pi / 30
        length = 0.13 if i % 5 == 0 else 0.04
        r = radius * (0.915 - length / 2)
        parts.append(box((r * math.sin(a), r * math.cos(a), 0), (radius * (0.016 if i % 5 == 0 else 0.006), radius * length, 0.01), glow_material, rot=(0, 0, -a)))
    for angle, length, width in ((math.radians(-52), 0.5, 0.022), (math.radians(38), 0.78, 0.014)):
        parts.append(box((radius * length / 2 * math.sin(angle), radius * length / 2 * math.cos(angle), 0), (radius * width, radius * length, 0.01), glow_material, rot=(0, 0, -angle)))
    bpy.context.view_layer.update()
    for part in parts:
        part.matrix_world = Matrix.Translation(RIGHT * center[0] + UP * center[1] + FORWARD * 56) @ basis @ part.matrix_world
        only_camera(part)


def only_camera(obj):
    for name in ("visible_diffuse", "visible_glossy", "visible_transmission", "visible_volume_scatter", "visible_shadow"):
        setattr(obj, name, False)


def shadow_catcher(z=0.0, size=6.0, normal=(0, 0, 1)):
    """Görünmez zemin: yalnızca üzerine düşen gölge PNG'ye yazılır."""
    bpy.ops.mesh.primitive_plane_add(size=size, location=Vector(normal) * z)
    plane = bpy.context.object
    plane.rotation_euler = Vector(normal).to_track_quat("Z", "Y").to_euler()
    plane.is_shadow_catcher = True
    return plane


# ---------------------------------------------------------------- Render ve görüntü dosyaları

def quality(samples, transparent):
    setup_render(64, 64, samples=samples, transparent=transparent)
    scene = bpy.context.scene
    scene.render.use_persistent_data = True
    scene.cycles.use_adaptive_sampling = True
    scene.cycles.adaptive_threshold = 0.02
    scene.cycles.max_bounces = 8
    scene.cycles.sample_clamp_indirect = 4
    scene.render.image_settings.compression = 5


def render_pixels(center, width, height):
    """Verilen parçayı render edip (yükseklik, genişlik, 4) uint8 dizisi olarak döndürür."""
    os.makedirs(TEMP, exist_ok=True)
    path = os.path.join(TEMP, "frame.png")
    iso_camera(center, width, height)
    bpy.context.scene.render.filepath = path
    bpy.ops.render.render(write_still=True)
    return read_png(path)


def read_png(path):
    image = bpy.data.images.load(path, check_existing=False)
    image.colorspace_settings.name = "Non-Color"
    image.alpha_mode = "CHANNEL_PACKED"
    width, height = image.size
    data = np.empty(width * height * 4, dtype=np.float32)
    image.pixels.foreach_get(data)
    bpy.data.images.remove(image)
    pixels = data.reshape(height, width, 4)[::-1]
    return np.rint(pixels * 255).astype(np.uint8)


def write_png(path, pixels):
    os.makedirs(os.path.dirname(path), exist_ok=True)
    height, width, channels = pixels.shape
    if channels == 4:  # tamamen saydam piksellerin rengi sıfırlanır, dosya küçülür
        pixels = pixels.copy()
        pixels[pixels[..., 3] == 0] = 0
    # Paeth yerine "Sub" filtresi: numpy ile hızlı ve iyi sıkışır
    filtered = pixels.astype(np.int16)
    filtered[:, 1:] -= pixels[:, :-1].astype(np.int16)
    rows = np.empty((height, 1 + width * channels), dtype=np.uint8)
    rows[:, 0] = 1
    rows[:, 1:] = (filtered & 255).astype(np.uint8).reshape(height, -1)

    def chunk(kind, data):
        return struct.pack(">I", len(data)) + kind + data + struct.pack(">I", zlib.crc32(kind + data))

    with open(path, "wb") as file:
        file.write(b"\x89PNG\r\n\x1a\n")
        file.write(chunk(b"IHDR", struct.pack(">IIBBBBB", width, height, 8, 6 if channels == 4 else 2, 0, 0, 0)))
        file.write(chunk(b"IDAT", zlib.compress(rows.tobytes(), 9)))
        file.write(chunk(b"IEND", b""))


def write_jpg(path, pixels, jpg_quality=95):
    os.makedirs(os.path.dirname(path), exist_ok=True)
    height, width = pixels.shape[:2]
    image = bpy.data.images.new("Out", width, height, alpha=False)
    image.colorspace_settings.name = "Non-Color"
    data = np.ones((height, width, 4), dtype=np.float32)
    data[..., :3] = pixels[::-1, :, :3] / 255
    image.pixels.foreach_set(data.ravel())
    image.filepath_raw = path
    image.file_format = "JPEG"
    image.save(filepath=path, quality=jpg_quality)
    bpy.data.images.remove(image)


# ---------------------------------------------------------------- Işıma (bloom)

def _blur(values, radius):
    """Üç kez kutu bulanıklığı = Gauss'a çok yakın sonuç, büyük yarıçapta bile hızlı."""
    for axis in (0, 1):
        for _ in range(3):
            padded = np.concatenate([np.repeat(values.take([0], axis), radius + 1, axis), values,
                                     np.repeat(values.take([-1], axis), radius, axis)], axis)
            total = np.cumsum(padded, axis=axis, dtype=np.float32)
            n = values.shape[axis]
            values = (total.take(range(2 * radius + 1, 2 * radius + 1 + n), axis) - total.take(range(0, n), axis)) / (2 * radius + 1)
    return values


GLOW_PAD = 224  # ışımanın yayılabildiği en büyük uzaklık (piksel, 8'in katı)


def glow(pixels, strength=1.0):
    """Parlak ve renkli yüzeylerin çevresine ışık halesi ekler."""
    image = pixels[..., :3].astype(np.float32) / 255
    height, width = image.shape[:2]
    result = image.copy()
    peak = image.max(axis=2, keepdims=True)
    bright = image * np.clip((peak - 0.72) / 0.28, 0, 1) ** 1.5
    for step, radius, weight in ((2, 4, 0.35), (4, 8, 0.32), (8, 9, 0.38)):
        h, w = (height + step - 1) // step, (width + step - 1) // step
        padded = np.pad(bright, ((0, h * step - height), (0, w * step - width), (0, 0)), mode="edge")
        small = padded.reshape(h, step, w, step, 3).mean(axis=(1, 3))
        small = _blur(small, radius)
        # Çift doğrusal büyütme
        ys = np.clip((np.arange(height) + 0.5) / step - 0.5, 0, h - 1)
        xs = np.clip((np.arange(width) + 0.5) / step - 0.5, 0, w - 1)
        y0, x0 = ys.astype(int), xs.astype(int)
        y1, x1 = np.minimum(y0 + 1, h - 1), np.minimum(x0 + 1, w - 1)
        fy, fx = (ys - y0)[:, None, None].astype(np.float32), (xs - x0)[None, :, None].astype(np.float32)
        rows0 = small[y0] * (1 - fy) + small[y1] * fy
        halo = rows0[:, x0] * (1 - fx) + rows0[:, x1] * fx
        result = 1 - (1 - result) * (1 - np.clip(halo * weight * strength, 0, 1))  # "screen" karışımı
    return np.rint(np.clip(result, 0, 1) * 255).astype(np.uint8)


# ---------------------------------------------------------------- Sprite sayfaları

def soften_edges(sheet, width, height, margin=30):
    """Karenin kenarına değen gölgeler düz bir çizgiyle kesilmesin diye kenara doğru soldurulur."""
    x, y = np.arange(width), np.arange(height)
    distance = np.minimum(np.minimum(x, width - 1 - x)[None, :], np.minimum(y, height - 1 - y)[:, None])
    t = np.clip(distance / margin, 0, 1)
    fade = np.tile(t * t * (3 - 2 * t), (sheet.shape[0] // height, sheet.shape[1] // width))
    is_shadow = (sheet[..., :3].max(axis=2) < 14) & (sheet[..., 3] < 250)  # gölge: siyah ve yarı saydam
    sheet[..., 3] = np.where(is_shadow, np.rint(sheet[..., 3] * fade), sheet[..., 3]).astype(np.uint8)
    return sheet



class Pack:
    """Bir klasördeki sprite sayfalarını ve oyunun okuduğu .json bilgisini birlikte yazar."""

    def __init__(self, folder, name):
        self.folder = os.path.join(ASSETS, *folder.split("/"))
        self.path = os.path.join(self.folder, name + ".json")
        os.makedirs(self.folder, exist_ok=True)
        self.info = {"PixelsPerUnit": PPU, "Sprites": {}, "Loops": {}}
        if os.path.exists(self.path):
            with open(self.path, encoding="utf-8") as file:
                self.info.update(json.load(file))

    def save(self):
        with open(self.path, "w", encoding="utf-8") as file:
            json.dump(self.info, file, indent=1, ensure_ascii=False)

    def sheet(self, name, rows, frames, pose, center, width, height, anchor=(0, 0, 0), fps=12, period=None):
        """rows: satır adları. pose(satır, kare) sahneyi ayarlar. center: karenin ortasına gelecek dünya noktası."""
        start = time.time()
        rows = rows or ["default"]
        sheet = np.zeros((height * len(rows), width * frames, 4), dtype=np.uint8)
        # Çapa noktası tam piksele otursun diye kare merkezi yuvarlanır
        cx, cy = project(center)
        ax, ay = project(anchor)
        anchor_x = round(width / 2 + (ax - cx) * PPU)
        anchor_y = round(height / 2 - (ay - cy) * PPU)
        exact = (ax - (anchor_x - width / 2) / PPU, ay + (anchor_y - height / 2) / PPU)
        for r, row in enumerate(rows):
            unique = period(row) if period else frames  # simetrik parçada kareler tekrar eder
            for f in range(frames):
                if f >= unique:
                    sheet[r * height:(r + 1) * height, f * width:(f + 1) * width] = sheet[r * height:(r + 1) * height, (f - unique) * width:(f - unique + 1) * width]
                    continue
                pose(row, f)
                sheet[r * height:(r + 1) * height, f * width:(f + 1) * width] = render_pixels(exact, width, height)
        edge = max(int(sheet[:, 0::width, 3].max()), int(sheet[:, width - 1::width, 3].max()),
                   int(sheet[0::height, :, 3].max()), int(sheet[height - 1::height, :, 3].max()))
        write_png(os.path.join(self.folder, name + ".png"), soften_edges(sheet, width, height))
        self.info["Sprites"][name] = {"File": name + ".png", "Width": width, "Height": height, "Frames": frames,
                                      "Rows": rows, "AnchorX": anchor_x, "AnchorY": anchor_y, "Fps": fps}
        self.save()
        print(f"RENDERED: {name} {len(rows)}x{frames} ({time.time() - start:.0f} sn)" + (f"  UYARI kenara değiyor ({edge})" if edge > 40 else ""))


def orientation(normal, front):
    """Tik'i verilen yüzeye diken dönüş. normal: yüzeyin dışarı yönü, front: yüzünün baktığı yön."""
    z = Vector(normal).normalized()
    y = -Vector(front).normalized()
    x = y.cross(z)
    return Matrix((x, y, z)).transposed().to_4x4()
