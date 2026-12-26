"""Tik'in oyun içi animasyonları: bekleme, yürüme, itme, sevinme ve üzülme.

Üretir: Assets/Robot/*.png, floor.json ve walls.json
Kullanım: blender --background --python Blender/tik.py -- floor   (yerdeki animasyonlar)
          blender --background --python Blender/tik.py -- walls   (Zaman Küpü: duvarda yürüme)
"""
import math
import os
import sys

sys.path.append(os.path.dirname(os.path.abspath(__file__)))
from iso import *
from robot import VISOR, VISOR_Y, HEAD_Z, open_mouth, visor_arc, visor_front

SCALE = 0.56
HIP, SHOULDER = 0.44, 0.92


def empty(name, loc=(0, 0, 0), parent=None):
    obj = bpy.data.objects.new(name, None)
    obj.location = loc
    obj.parent = parent
    bpy.context.collection.objects.link(obj)
    return obj


def create_tik(expression="Idle", hands=None):
    """Robotu eklemleriyle birlikte kurar. Parçalar bağlı oldukları eklem döndükçe hareket eder."""
    shell = material("Shell", "#F1F3FF", rough=0.32)
    purple = material("Purple", "#7C4DF0", rough=0.35)
    joint = material("Joint", "#2A3358", rough=0.45, metal=0.6)
    visor = material("Visor", "#070B1C", rough=0.12)
    eye = material("Eye", "#2BC0FF", emit=1.3)
    core = material("EyeCore", "#0B2A5C", rough=0.2)
    white = material("Glint", "#FFFFFF", emit=4)
    energy = material("Energy", "#A855FF", emit=1.9)
    glass = material("Glass", "#E9DDFF", rough=0.02, glass=1.0)
    dial = material("Dial", "#EAF6FF", emit=0.8)

    parts = {"root": empty("Root")}
    parts["body"] = body = empty("Body", parent=parts["root"])

    cylinder((0, 0, 0.72), 0.31, 0.62, shell, verts=20, bevel=0.07, top=0.40, parent=body, smooth=False)
    ring((0, 0, 0.98), 0.395, 0.035, purple, segments=32, parent=body)
    ring((0, 0, 0.44), 0.325, 0.035, purple, segments=32, parent=body)
    cylinder((0, 0, 1.08), 0.15, 0.16, joint, parent=body)
    cylinder((0, -0.375, 0.74), 0.155, 0.05, purple, rot=(math.radians(83), 0, 0), verts=32, parent=body)
    cylinder((0, -0.402, 0.745), 0.125, 0.03, dial, rot=(math.radians(83), 0, 0), verts=32, parent=body)
    box((0, -0.425, 0.785), (0.022, 0.016, 0.085), visor, rot=(math.radians(-7), 0, 0), parent=body)
    box((0.032, -0.422, 0.742), (0.07, 0.016, 0.022), visor, parent=body)

    # Sırttaki enerji tüpü
    tank = empty("Tank", (0, 0.44, 0.84), body)
    tank.rotation_euler = (math.radians(-8), 0, 0)
    cylinder((0, 0, 0), 0.19, 0.56, glass, verts=32, smooth=True, parent=tank)
    cylinder((0, 0, 0), 0.13, 0.5, energy, verts=24, smooth=True, parent=tank)
    for z in (-0.31, 0.31):
        cylinder((0, 0, z), 0.215, 0.10, purple, verts=24, bevel=0.02, parent=tank)
    cylinder((0, -0.2, 0), 0.06, 0.2, joint, rot=(math.pi / 2, 0, 0), parent=tank)

    # Bacaklar kalçadan, kollar omuzdan döner
    for side, name in ((-1, "leg_l"), (1, "leg_r")):
        leg = parts[name] = empty(name, (side * 0.17, 0, HIP), parts["root"])
        limb((0, 0, 0), (0, 0, -0.27), 0.07, joint, parent=leg)
        ball((0, -0.05, -0.335), 0.165, purple, scale=(1, 1.25, 0.72), detail=3, smooth=True, parent=leg)
    hands = hands or ((-0.62, -0.16, 0.52), (0.62, -0.16, 0.52))
    for side, name, hand in ((-1, "arm_l", hands[0]), (1, "arm_r", hands[1])):
        arm = parts[name] = empty(name, (side * 0.40, 0, SHOULDER), body)
        local = Vector(hand) - Vector((side * 0.40, 0, SHOULDER))
        elbow = local / 2 + Vector((side * 0.09, -0.01, -0.05))
        ball((0, 0, 0), 0.105, purple, detail=3, smooth=True, parent=arm)
        limb((0, 0, 0), elbow, 0.052, joint, parent=arm)
        ball(elbow, 0.066, joint, detail=2, smooth=True, parent=arm)
        limb(elbow, local, 0.052, joint, parent=arm)
        ball(local, 0.13, shell, detail=3, smooth=True, parent=arm)
        ring(elbow * 0.22 + local * 0.78, 0.07, 0.028, purple, segments=20, parent=arm,
             rot=(local - elbow).to_track_quat("Z", "Y").to_euler())

    head = parts["head"] = empty("Head", (0, 0, HEAD_Z), body)
    ball((0, 0, 0), 0.65, shell, scale=(1.08, 1.0, 0.94), detail=4, smooth=True, parent=head)
    ball((0, VISOR_Y, 0), 1.0, visor, scale=VISOR, detail=5, smooth=True, parent=head)
    ring((0, -0.44, 0), 0.485, 0.05, purple, rot=(math.pi / 2, 0, 0), scale=(1, 0.88, 1), parent=head)
    ring((0, 0.0, 0), 0.655, 0.022, purple, rot=(math.pi / 2, 0, 0), scale=(1.08, 0.94, 1), parent=head)
    for side in (-1, 1):
        cylinder((side * 0.70, 0, 0), 0.20, 0.14, purple, rot=(0, math.pi / 2, 0), verts=24, bevel=0.03, parent=head)
        cylinder((side * 0.775, 0, 0), 0.10, 0.03, eye, rot=(0, math.pi / 2, 0), verts=24, parent=head)
    antenna = parts["antenna"] = empty("Antenna", (0, 0, 0.56), head)
    limb((0, 0, 0), (0, 0, 0.27), 0.028, joint, parent=antenna)
    ball((0, 0, 0.33), 0.09, energy, detail=3, smooth=True, parent=antenna)

    face = parts["face"] = empty("Face", (0, 0, 0.05), head)
    if expression == "Happy":
        tube([(a, b, c - 0.05) for a, b, c in visor_arc(0, 0.06, 0.36, 0.17)], 0.045, eye, parent=face)
        open_mouth(0, -0.13, 0.27, 0.15, eye, head)
    else:
        y = visor_front(0, 0.05)
        look = -0.06 if expression == "Sad" else 0
        ball((0, y + 0.01, 0), 0.235, eye, scale=(1, 0.22, 1), detail=5, smooth=True, parent=face)
        ball((0, y - 0.026, look), 0.125, core, scale=(1, 0.28, 1), detail=4, smooth=True, parent=face)
        ball((-0.05, y - 0.066, look + 0.055), 0.036, white, scale=(1, 0.4, 1), smooth=True, parent=face)
        ball((0.05, y - 0.062, look - 0.045), 0.018, white, scale=(1, 0.4, 1), smooth=True, parent=face)
        if expression == "Sad":
            lid = material("Lid", "#070B1C", rough=1.0)
            ball((0, y + 0.05, 0.20), 0.25, lid, scale=(1.05, 0.44, 0.62), detail=4, smooth=True, parent=face)
            tube(visor_arc(0, -0.31, 0.18, 0.06), 0.019, eye, parent=head)
        else:
            tube(visor_arc(0, -0.245, 0.17, -0.05), 0.019, eye, parent=head)
    return parts


def reset_pose(parts, matrix):
    parts["root"].matrix_world = matrix @ Matrix.Scale(SCALE, 4)
    parts["body"].location = (0, 0, 0)
    for name, part in parts.items():
        if name != "root":
            part.rotation_euler = (0, 0, 0)
    parts["face"].scale = (1, 1, 1)
    parts["leg_l"].location.z = parts["leg_r"].location.z = HIP


def pose_idle(parts, t):
    """t: 0-1 arası döngü. Nefes alma, etrafa bakma, göz kırpma."""
    wave = math.sin(2 * math.pi * t)
    parts["body"].location.z = 0.018 * wave
    parts["arm_l"].rotation_euler = (0.06 * wave, 0.05 * wave, 0)
    parts["arm_r"].rotation_euler = (0.06 * wave, -0.05 * wave, 0)
    parts["head"].rotation_euler = (0.03 * wave, 0, 0.20 * math.sin(2 * math.pi * t + 0.6))
    parts["antenna"].rotation_euler = (0, 0.16 * math.sin(4 * math.pi * t), 0)
    blink = max(0.0, 1 - abs(t - 0.72) / 0.05)
    parts["face"].scale = (1, 1, 1 - 0.88 * blink)


def pose_walk(parts, t, swing=0.62):
    step = math.sin(2 * math.pi * t)
    parts["leg_l"].rotation_euler.x = swing * step
    parts["leg_r"].rotation_euler.x = -swing * step
    parts["leg_l"].location.z = HIP + 0.09 * max(0, math.cos(2 * math.pi * t))
    parts["leg_r"].location.z = HIP + 0.09 * max(0, -math.cos(2 * math.pi * t))
    parts["arm_l"].rotation_euler.x = -0.55 * step
    parts["arm_r"].rotation_euler.x = 0.55 * step
    parts["body"].location.z = 0.05 * abs(math.cos(2 * math.pi * t))
    parts["body"].rotation_euler = (0.07, 0.04 * step, 0)
    parts["head"].rotation_euler = (-0.05, -0.03 * step, 0)
    parts["antenna"].rotation_euler.x = 0.25 * math.sin(4 * math.pi * t)


def pose_push(parts, t):
    pose_walk(parts, t, swing=0.5)
    parts["arm_l"].rotation_euler.x = parts["arm_r"].rotation_euler.x = 0.05 * math.sin(4 * math.pi * t)
    parts["body"].rotation_euler = (0.24, 0, 0)
    parts["head"].rotation_euler = (-0.14, 0, 0)


def pose_happy(parts, t):
    jump = math.sin(math.pi * ((2 * t) % 1.0))
    parts["root"].matrix_world = parts["root"].matrix_world @ Matrix.Translation((0, 0, 0.42 * jump))
    parts["leg_l"].rotation_euler.x = parts["leg_r"].rotation_euler.x = 0.35 * jump
    parts["arm_l"].rotation_euler.y = 0.3 * math.sin(4 * math.pi * t)
    parts["arm_r"].rotation_euler.y = -0.3 * math.sin(4 * math.pi * t)
    parts["head"].rotation_euler = (-0.12, 0.08 * math.sin(2 * math.pi * t), 0)


def pose_sad(parts, t):
    wave = math.sin(2 * math.pi * t)
    parts["body"].location.z = -0.02 + 0.01 * wave
    parts["head"].rotation_euler = (0.26 + 0.02 * wave, 0.06, 0)
    parts["antenna"].rotation_euler.x = 0.5


FLOOR = {"+x": (1, 0, 0), "-x": (-1, 0, 0), "+y": (0, 1, 0), "-y": (0, -1, 0)}
CAMERA_SIDE = -FORWARD


def facing_camera(normal):
    normal = Vector(normal)
    return (CAMERA_SIDE - normal * CAMERA_SIDE.dot(normal)).normalized()


def stage(expression, hands=None):
    reset()
    key_lights(key="#FFF6EA", key_strength=2.9, fill="#A9BCFF", fill_strength=0.8, ambient="#D3DAFF", ambient_strength=0.55)
    sun((0.6, 0.9, 0.5), "#C9A8FF", 1.1, angle=20)
    return create_tik(expression, hands)


def main():
    arguments = sys.argv[sys.argv.index("--") + 1:] if "--" in sys.argv else ["floor"]
    preview = "preview" in arguments
    pack = Pack("Robot", "walls" if "walls" in arguments else "floor")
    width, height = 288, 352

    def animate(name, parts, rows, frames, pose, normal=(0, 0, 1), size=(width, height), lift=0.62, fps=12):
        def apply(row, frame):
            reset_pose(parts, orientation(normal, rows[row]))
            pose(parts, frame / frames)
            bpy.context.view_layer.update()
        quality(24 if preview else 96, transparent=True)
        pack.sheet(name, list(rows), 3 if preview else frames, apply, Vector(normal) * lift, *size, fps=fps)

    up = (0, 0, 1)
    if "floor" in arguments:
        parts = stage("Idle")
        animate("idle", parts, {"camera": facing_camera(up)}, 36, pose_idle, fps=12)
        animate("walk", parts, FLOOR, 12, pose_walk, fps=16)
        save_blend("Tik")
        parts = stage("Idle", hands=((-0.34, -0.74, 0.86), (0.34, -0.74, 0.86)))
        animate("push", parts, FLOOR, 12, pose_push, fps=14)
        parts = stage("Happy", hands=((-0.86, -0.12, 1.42), (0.86, -0.12, 1.42)))
        animate("happy", parts, {"camera": facing_camera(up)}, 20, pose_happy, size=(288, 416), lift=0.78, fps=20)
        parts = stage("Sad", hands=((-0.48, -0.16, 0.38), (0.48, -0.16, 0.38)))
        animate("sad", parts, {"camera": facing_camera(up)}, 12, pose_sad, fps=8)
    if "walls" in arguments:
        parts = stage("Idle")
        # Zaman Küpü: Tik sol duvarda (x) ve sağ duvarda (y) yürür
        for wall, normal, directions in (
                ("wallx", (1, 0, 0), {"+y": (0, 1, 0), "-y": (0, -1, 0), "+z": (0, 0, 1), "-z": (0, 0, -1)}),
                ("wally", (0, -1, 0), {"+x": (1, 0, 0), "-x": (-1, 0, 0), "+z": (0, 0, 1), "-z": (0, 0, -1)})):
            animate("idle_" + wall, parts, {"camera": facing_camera(normal)}, 24, pose_idle, normal, (368, 368), 0.62, fps=12)
            animate("walk_" + wall, parts, directions, 12, pose_walk, normal, (368, 368), 0.62, fps=16)


if __name__ == "__main__":
    main()
