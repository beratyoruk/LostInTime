"""Oyunun kahramanı Tik: tek gözlü, sırtında enerji tüpü olan küçük robot.

Üretir: Assets/Characters/Idle.png, Happy.png, Sad.png, Thinking.png
        Blender/scenes/Robot_<ifade>.blend
"""
import math
import os
import sys

sys.path.append(os.path.dirname(os.path.abspath(__file__)))
import bpy
from common import *

HEAD_Z = 1.62
VISOR_Y, VISOR = -0.30, (0.50, 0.42, 0.44)  # vizörün merkezi ve yarıçapları


def visor_front(x, z, lift=0.0):
    """Vizör yüzeyindeki (x, z) noktasının y koordinatı. Göz ve ağız buraya oturur."""
    inside = max(0.0, 1 - (x / VISOR[0]) ** 2 - (z / VISOR[2]) ** 2)
    return VISOR_Y - VISOR[1] * math.sqrt(inside) - lift


def visor_arc(center_x, center_z, width, height, count=18):
    """Vizör üzerinde yay. height > 0 ise ortası yukarıda (∩), < 0 ise aşağıda (∪)."""
    points = []
    for i in range(count + 1):
        t = -1 + 2 * i / count
        x, z = center_x + t * width / 2, center_z + height * (1 - t * t)
        points.append((x, visor_front(x, z, 0.012), z))
    return points


def open_mouth(center_x, top_z, width, depth, mat, head):
    """Gülümseyen açık ağız: vizör yüzeyine oturan dolu yarım daire."""
    count = 20
    edge = [(center_x - width / 2 + width * i / count, top_z) for i in range(count + 1)]
    edge += [(center_x + width / 2 * math.cos(a), top_z - depth * math.sin(a))
             for a in (math.pi * i / count for i in range(1, count))]
    points = [(center_x, top_z - depth * 0.4)] + edge
    mesh = bpy.data.meshes.new("Mouth")
    faces = [(0, i, i % (len(points) - 1) + 1) for i in range(1, len(points))]
    mesh.from_pydata([(x, visor_front(x, z, 0.014), z) for x, z in points], [], faces)
    mesh.materials.append(mat)
    obj = bpy.data.objects.new("Mouth", mesh)
    obj.parent = head
    bpy.context.collection.objects.link(obj)


def build(expression):
    reset()
    shell = material("Shell", "#C9D3FF", rough=0.35)
    purple = material("Purple", "#7C4DF0", rough=0.35)
    joint = material("Joint", "#2A3358", rough=0.45, metal=0.6)
    visor = material("Visor", "#070B1C", rough=0.12)
    eye = material("Eye", "#22B4F5", emit=1.05)
    eye_core = material("EyeCore", "#0B2A5C", rough=0.2)
    white = material("Glint", "#FFFFFF", emit=4)
    energy = material("Energy", "#A24BFF", emit=1.7)
    lid = material("Lid", "#070B1C", rough=1.0)
    glass = material("Glass", "#E9DDFF", rough=0.02, glass=1.0)
    dial = material("Dial", "#EAF6FF", emit=0.7)

    # ---- Gövde
    cylinder((0, 0, 0.72), 0.31, 0.62, shell, verts=14, bevel=0.07, top=0.40)
    ring((0, 0, 0.98), 0.395, 0.035, purple, segments=28)
    ring((0, 0, 0.44), 0.325, 0.035, purple, segments=28)
    cylinder((0, 0, 1.08), 0.15, 0.16, joint)

    # Göğüsteki saat: zaman temasının simgesi
    cylinder((0, -0.375, 0.74), 0.155, 0.05, purple, rot=(math.radians(83), 0, 0), verts=32, smooth=False)
    cylinder((0, -0.402, 0.745), 0.125, 0.03, dial, rot=(math.radians(83), 0, 0), verts=32)
    box((0, -0.425, 0.785), (0.022, 0.016, 0.085), visor, rot=(math.radians(-7), 0, 0))
    box((0.032, -0.422, 0.742), (0.07, 0.016, 0.022), visor)

    # ---- Sırttaki enerji tüpü (sol omzun arkasından görünür)
    tank = bpy.data.objects.new("Tank", None)
    bpy.context.collection.objects.link(tank)
    tank.location = (-0.50, 0.42, 0.86)
    tank.rotation_euler = (math.radians(-6), math.radians(-14), 0)
    cylinder((0, 0, 0), 0.19, 0.62, glass, verts=32, smooth=True, parent=tank)
    cylinder((0, 0, 0), 0.115, 0.56, energy, verts=24, smooth=True, parent=tank)
    for z in (-0.34, 0.34):
        cylinder((0, 0, z), 0.215, 0.11, purple, verts=20, bevel=0.02, parent=tank)
    cylinder((0, 0, 0.42), 0.07, 0.08, joint, parent=tank)
    limb((-0.15, 0.25, 0.8), (-0.46, 0.4, 0.8), 0.05, joint)

    # ---- Bacaklar
    for side in (-1, 1):
        limb((side * 0.16, 0, 0.42), (side * 0.18, 0, 0.16), 0.07, joint)
        ball((side * 0.19, -0.05, 0.10), 0.165, purple, scale=(1, 1.25, 0.72), detail=3)

    # ---- Kollar: ifadeye göre el konumu (x, y, z)
    hands = {
        "Idle": ((-0.66, -0.18, 0.52), (0.66, -0.18, 0.52)),
        "Happy": ((-0.86, -0.12, 1.42), (0.86, -0.12, 1.42)),
        "Sad": ((-0.48, -0.16, 0.38), (0.48, -0.16, 0.38)),
        "Thinking": ((-0.60, -0.20, 0.50), (0.25, -0.74, 1.10)),
    }[expression]
    for side, hand in zip((-1, 1), hands):
        shoulder = (side * 0.40, 0, 0.92)
        middle = [(a + b) / 2 for a, b in zip(shoulder, hand)]
        elbow = (middle[0] + side * 0.10, middle[1] - 0.02, middle[2] - 0.06)
        ball(shoulder, 0.105, purple, detail=2)
        limb(shoulder, elbow, 0.052, joint)
        ball(elbow, 0.066, joint, detail=2)
        limb(elbow, hand, 0.052, joint)
        ball(hand, 0.125, shell, detail=2)
        ring(tuple((e * 0.22 + h * 0.78) for e, h in zip(elbow, hand)), 0.07, 0.028, purple, segments=20,
             rot=(Vector(hand) - Vector(elbow)).to_track_quat("Z", "Y").to_euler())

    # ---- Baş: bütün parçalar boş bir nesneye bağlı, böylece birlikte eğilir
    head = bpy.data.objects.new("Head", None)
    bpy.context.collection.objects.link(head)
    head.location = (0, 0, HEAD_Z)
    ball((0, 0, 0), 0.65, shell, scale=(1.08, 1.0, 0.94), detail=3, parent=head)
    ball((0, VISOR_Y, 0), 1.0, visor, scale=VISOR, detail=5, smooth=True, parent=head)
    ring((0, -0.44, 0), 0.485, 0.05, purple, rot=(math.pi / 2, 0, 0), scale=(1, 0.88, 1), parent=head)
    for side in (-1, 1):
        cylinder((side * 0.70, 0, 0), 0.20, 0.14, purple, rot=(0, math.pi / 2, 0), verts=16, bevel=0.03, parent=head)
        cylinder((side * 0.775, 0, 0), 0.10, 0.03, eye, rot=(0, math.pi / 2, 0), verts=16, parent=head)
    limb((0, 0, 0.58), (0.05, 0, 0.84), 0.028, joint, parent=head)
    ball((0.055, 0, 0.90), 0.085, energy, detail=3, smooth=True, parent=head)

    # ---- Yüz
    eye_x, eye_z = 0, 0.05
    if expression == "Happy":
        tube(visor_arc(0, 0.06, 0.36, 0.17), 0.045, eye, parent=head)
        open_mouth(0, -0.13, 0.27, 0.15, eye, head)
    else:
        radius = 0.235
        y = visor_front(eye_x, eye_z)
        ball((eye_x, y + 0.01, eye_z), radius, eye, scale=(1, 0.22, 1), detail=5, smooth=True, parent=head)
        look_x, look_z = {"Thinking": (0.06, 0.075), "Sad": (0, -0.07)}.get(expression, (0, 0))
        ball((eye_x + look_x, y - 0.026, eye_z + look_z), 0.125, eye_core, scale=(1, 0.28, 1), detail=4, smooth=True, parent=head)
        ball((eye_x + look_x - 0.05, y - 0.066, eye_z + look_z + 0.055), 0.036, white, scale=(1, 0.4, 1), smooth=True, parent=head)
        ball((eye_x + look_x + 0.05, y - 0.062, eye_z + look_z - 0.045), 0.018, white, scale=(1, 0.4, 1), smooth=True, parent=head)

        if expression == "Idle":
            tube(visor_arc(0, -0.245, 0.17, -0.05), 0.019, eye, parent=head)
        elif expression == "Sad":
            # Yarı kapalı göz kapağı, aşağı bakan ağız ve gözyaşı
            ball((0, y + 0.05, eye_z + 0.20), 0.25, lid, scale=(1.05, 0.44, 0.62), detail=4, smooth=True, parent=head)
            tube(visor_arc(0, -0.31, 0.18, 0.06), 0.019, eye, parent=head)
            tear = material("Tear", "#7DD3FC", emit=1.8)
            ball((0.20, visor_front(0.20, -0.17, 0.02), -0.17), 0.042, tear, scale=(0.85, 0.6, 1.35), smooth=True, parent=head)
        else:
            tube([(x, visor_front(x, z, 0.012), z) for x, z in ((-0.10, -0.25), (0.0, -0.235), (0.07, -0.21))], 0.019, eye, parent=head)

    head.rotation_euler = {
        "Idle": (0, 0, 0),
        "Happy": (math.radians(-8), math.radians(-4), 0),
        "Sad": (math.radians(13), math.radians(5), 0),
        "Thinking": (math.radians(-5), math.radians(9), math.radians(5)),
    }[expression]

    if expression == "Thinking":
        font = "C:/Windows/Fonts/seguibl.ttf"
        text("?", (-0.98, -0.1, 2.22), 0.62, energy, extrude=0.05, bevel=0.012, font=font,
             rot=(math.pi / 2, math.radians(14), math.radians(-24)))

    # ---- Işıklar ve kamera
    world_color("#8FA5FF", 0.30)
    area_light((-3.2, -4.2, 4.2), (0, 0, 1.1), "#FFFFFF", 330, 2.5)
    area_light((3.6, -2.8, 1.6), (0, 0, 1.1), "#7CC8FF", 130, 2.5)
    area_light((2.6, 3.4, 3.2), (0, 0, 1.3), "#A66BFF", 420, 1.6)
    area_light((-3.0, 3.0, 2.0), (0, 0, 1.3), "#38BDF8", 300, 1.6)
    angle = math.radians(-24)
    camera((8 * math.sin(angle), -8 * math.cos(angle), 1.75), (0.03, 0, 1.28), lens=108)


if __name__ == "__main__":
    names = [a for a in sys.argv[sys.argv.index("--") + 1:]] if "--" in sys.argv else []
    for name in names or ("Idle", "Happy", "Sad", "Thinking"):
        build(name)
        setup_render(1000, 1000, samples=128, transparent=True)
        save_blend("Robot_" + name)
        render(f"Characters/{name}.png")
