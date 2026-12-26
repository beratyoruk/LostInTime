"""Logo, kilit simgeleri ve uygulama simgesi.

Üretir: Assets/Icons/Logo.png, Locked.png, Unlocked.png ve LostInTime/app.ico
"""
import math
import os
import struct
import sys

sys.path.append(os.path.dirname(os.path.abspath(__file__)))
import bpy
import numpy as np
from common import *

FONT = "C:/Windows/Fonts/seguibl.ttf"


def _blur(channel, radius):
    """Üç kez kutu bulanıklığı ≈ Gauss bulanıklığı."""
    kernel = 2 * radius + 1
    for _ in range(3):
        for axis in (0, 1):
            pad = [(0, 0), (0, 0)]
            pad[axis] = (radius + 1, radius)
            total = np.cumsum(np.pad(channel, pad), axis=axis)
            channel = (np.take(total, range(kernel, total.shape[axis]), axis=axis)
                       - np.take(total, range(0, total.shape[axis] - kernel), axis=axis)) / kernel
    return channel


def add_glow(relative_path, color, radius, strength):
    """Saydam render'ın arkasına neon parlaması ekler."""
    path = os.path.join(ASSETS, *relative_path.split("/"))
    image = bpy.data.images.load(path)
    width, height = image.size
    pixels = np.empty(width * height * 4, dtype=np.float32)
    image.pixels.foreach_get(pixels)
    pixels = pixels.reshape(height, width, 4)
    alpha = pixels[..., 3]
    glow = np.clip((_blur(alpha, radius) + _blur(alpha, radius // 3)) * strength, 0, 1)
    tint = np.array([int(color[i:i + 2], 16) / 255 for i in (1, 3, 5)], dtype=np.float32)
    out_alpha = alpha + glow * (1 - alpha)
    rgb_out = (pixels[..., :3] * alpha[..., None] + tint * (glow * (1 - alpha))[..., None]) / np.maximum(out_alpha, 1e-5)[..., None]
    image.pixels.foreach_set(np.dstack([rgb_out, out_alpha]).astype(np.float32).ravel())
    image.filepath_raw = path
    image.file_format = "PNG"
    image.save()


def logo():
    """LOST IN TIME yazısı; O harfinin yerinde bir saat vardır."""
    reset()
    face = material("Face", "#EDE9FE", rough=0.3, emit=0.55)
    side = material("Side", "#7C3AED", rough=0.35, emit=0.35)
    cyan = material("Cyan", "#38BDF8", emit=1.5)
    dark = material("Dark", "#0B1020", rough=0.3)

    def letters(content, left):
        obj = text(content, (0, 0, 0), 1.0, face, extrude=0.10, bevel=0.012, font=FONT, spacing=1.04)
        obj.data.materials.append(side)
        obj.data.align_x = "LEFT"
        obj.data.align_y = "BOTTOM_BASELINE"
        bpy.context.view_layer.update()
        first = min(corner[0] for corner in obj.bound_box)
        last = max(corner[0] for corner in obj.bound_box)
        obj.location.x = left - first
        return left + last - first

    x = letters("L", 0)
    radius = 0.385
    center = x + 0.06 + radius
    ring((center, 0, 0.35), radius - 0.075, 0.085, face, rot=(math.pi / 2, 0, 0), segments=64)
    cylinder((center, 0.02, 0.35), radius - 0.09, 0.05, dark, rot=(math.pi / 2, 0, 0), verts=48)
    for i in range(12):
        a = i * math.pi / 6
        r = radius - 0.175
        box((center + r * math.sin(a), -0.02, 0.35 + r * math.cos(a)), (0.016, 0.02, 0.045), cyan, rot=(0, a, 0))
    limb((center, -0.04, 0.35), (center, -0.04, 0.53), 0.02, cyan)
    limb((center, -0.04, 0.35), (center + 0.12, -0.04, 0.29), 0.02, cyan)
    end = letters("ST IN TIME", center + radius + 0.06)

    world_color("#FFFFFF", 0.5)
    area_light((end / 2, -5, 4), (end / 2, 0, 0.3), "#FFFFFF", 260, 4)
    area_light((0, -2, -2.5), (end / 2, 0, 0.3), "#A855F7", 220, 3)
    cam = camera((end / 2, -14, 0.36), (end / 2, 0, 0.36))
    cam.data.type = "ORTHO"
    cam.data.ortho_scale = end + 0.55
    setup_render(1600, 380, samples=96, transparent=True)
    save_blend("Logo")
    render("Icons/Logo.png")
    add_glow("Icons/Logo.png", "#8B5CF6", 30, 0.62)


def padlock(is_locked):
    reset()
    metal = material("Steel", "#B9C4E8", rough=0.25, metal=0.9)
    body = material("Body", "#7C5CE0" if is_locked else "#1FAE59", rough=0.35, metal=0.25)
    dark = material("Dark", "#0B1020", rough=0.4)
    trim = material("Trim", "#38BDF8" if is_locked else "#A7F3D0", emit=1.2)

    box((0, 0, -0.35), (1.5, 0.6, 1.2), body, bevel=0.14)
    box((0, -0.29, -0.86), (1.1, 0.06, 0.06), trim)
    cylinder((0, -0.31, -0.27), 0.15, 0.06, dark, rot=(math.pi / 2, 0, 0), smooth=False)
    box((0, -0.31, -0.48), (0.11, 0.06, 0.3), dark)

    # Açık kilitte halka yukarı kalkar ve yana döner
    lift, turn = (0.0, 0.0) if is_locked else (0.30, math.radians(-38))
    pivot = bpy.data.objects.new("Pivot", None)
    pivot.location = (0.45, 0, 0)
    pivot.rotation_euler = (0, 0, turn)
    bpy.context.collection.objects.link(pivot)
    points = [(0, 0, -0.1 + lift), (0, 0, 0.55 + lift)]
    points += [(-0.45 + 0.45 * math.cos(a), 0, 0.55 + lift + 0.45 * math.sin(a))
               for a in (math.pi * i / 16 for i in range(1, 16))]
    points += [(-0.9, 0, 0.55 + lift), (-0.9, 0, 0.2 + lift)]
    if is_locked:
        points[-1] = (-0.9, 0, -0.1)
    tube(points, 0.11, metal, parent=pivot)

    world_color("#C7D2FE", 0.6)
    area_light((-3, -4, 4), (0, 0, 0), "#FFFFFF", 380, 2.5)
    area_light((3, -2, 1), (0, 0, 0), "#38BDF8", 160, 2)
    camera((-2.0, -7, 1.6), (0, 0, 0.12), lens=82)
    setup_render(384, 384, samples=96, transparent=True)
    name = "Locked" if is_locked else "Unlocked"
    save_blend(name)
    render(f"Icons/{name}.png")


def app_icon():
    """Tik'in yüzünden app.ico üretir (16-256 piksel)."""
    import robot
    robot.build("Idle")
    camera((-1.6, -8, 1.95), (0.0, 0, 1.70), lens=155)
    setup_render(256, 256, samples=96, transparent=True)
    path = os.path.join(bpy.app.tempdir, "icon.png")
    bpy.context.scene.render.filepath = path
    bpy.ops.render.render(write_still=True)

    frames = []
    for size in (256, 64, 48, 32, 16):
        image = bpy.data.images.load(path, check_existing=False)
        image.scale(size, size)
        frame_path = os.path.join(bpy.app.tempdir, f"icon{size}.png")
        image.filepath_raw = frame_path
        image.file_format = "PNG"
        image.save()
        with open(frame_path, "rb") as file:
            frames.append((size, file.read()))

    header = struct.pack("<HHH", 0, 1, len(frames))
    offset = 6 + 16 * len(frames)
    entries = b""
    for size, data in frames:
        entries += struct.pack("<BBBBHHII", size % 256, size % 256, 0, 0, 1, 32, len(data), offset)
        offset += len(data)
    with open(os.path.join(ROOT, "LostInTime", "app.ico"), "wb") as file:
        file.write(header + entries + b"".join(data for _, data in frames))
    print("RENDERED: app.ico")


if __name__ == "__main__":
    logo()
    padlock(True)
    padlock(False)
    app_icon()
