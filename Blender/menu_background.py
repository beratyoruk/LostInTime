"""Giriş ekranının ve menülerin arka planı: boşluktaki zaman geçidi.

Üretir: Assets/Backgrounds/GameBackground.png (1920x1080)
Kullanım: blender --background --python Blender/menu_background.py
"""
import math
import os
import random
import sys

sys.path.append(os.path.dirname(os.path.abspath(__file__)))
import bpy
from common import *

ROMAN = ("XII", "I", "II", "III", "IV", "V", "VI", "VII", "VIII", "IX", "X", "XI")
SERIF = "C:/Windows/Fonts/georgiab.ttf"


def gear(center, radius, teeth, mat, thickness=0.2, turn=0.0):
    """Kameraya bakan dişli çark."""
    x, y, z = center
    ring(center, radius * 0.82, radius * 0.13, mat, rot=(math.pi / 2, 0, 0), smooth=False, segments=teeth * 2)
    ring(center, radius * 0.24, radius * 0.08, mat, rot=(math.pi / 2, 0, 0), smooth=False, segments=20)
    for i in range(teeth):
        a = turn + 2 * math.pi * i / teeth
        box((x + radius * math.cos(a), y, z + radius * math.sin(a)),
            (radius * 0.24, thickness, radius * 0.18), mat, rot=(0, -a, 0))
    for i in range(5):
        a = turn + 2 * math.pi * i / 5
        box((x + radius * 0.52 * math.cos(a), y, z + radius * 0.52 * math.sin(a)),
            (radius * 0.52, thickness * 0.6, radius * 0.09), mat, rot=(0, -a, 0))


def clock_marks(center, radius, mat, size, y_offset=-0.1):
    """Daire üzerine Roma rakamları."""
    x, y, z = center
    for i, numeral in enumerate(ROMAN):
        a = math.pi / 2 - i * math.pi / 6
        text(numeral, (x + radius * math.cos(a), y + y_offset, z + radius * math.sin(a)), size, mat,
             rot=(math.pi / 2, math.pi / 2 - a, 0), extrude=0.02, font=SERIF)


def sparkles(count, area, colors, sizes=(0.012, 0.035), seed=5):
    """Havada uçuşan parlak tozlar. area: ((x0, x1), (y0, y1), (z0, z1))"""
    rng = random.Random(seed)
    for _ in range(count):
        size = rng.uniform(*sizes)
        box([rng.uniform(*axis) for axis in area], (size,) * 3, rng.choice(colors),
            rot=[rng.uniform(0, 3) for _ in range(3)])


def portal():
    reset()
    rng = random.Random(42)
    brass = material("Brass", "#E0A84A", rough=0.4, metal=0.15)
    steel = material("Steel", "#3A4570", rough=0.35, metal=0.8)
    rock = material("Rock", "#2B2A4C", rough=0.9)
    rock_top = material("RockTop", "#4A4577", rough=0.8)
    violet = material("Violet", "#8B5CF6", emit=5)
    cyan = material("Cyan", "#38BDF8", emit=5)
    ink = material("Ink", "#C4B5FD", emit=2.2)

    center = (0, 9, 2.6)
    for i, (radius, color, power) in enumerate((
            (3.05, "#1B1452", 0.9), (2.5, "#3B1E9A", 1.1), (1.9, "#6D3BE8", 1.3), (1.25, "#4B8BFA", 1.7), (0.62, "#BFE8FF", 2.6))):
        cylinder((0, 9.5 - i * 0.05, 2.6), radius, 0.03, material(f"P{i}", color, emit=power), rot=(math.pi / 2, 0, 0), verts=96)
    for arm in range(3):  # girdap kolları
        points = []
        for k in range(46):
            a = arm * 2 * math.pi / 3 + k * 0.145
            r = 0.45 + k * 0.055
            points.append((r * math.cos(a), 9.15, 2.6 + r * math.sin(a)))
        tube(points, 0.028, cyan if arm else ink)
    ring(center, 3.4, 0.24, steel, rot=(math.pi / 2, 0, 0), smooth=False, segments=60)
    ring((0, 8.8, 2.6), 3.18, 0.05, violet, rot=(math.pi / 2, 0, 0))
    ring((0, 8.8, 2.6), 3.64, 0.05, cyan, rot=(math.pi / 2, 0, 0))
    clock_marks((0, 8.75, 2.6), 4.05, ink, 0.5, y_offset=0)
    ring((0, 9.1, 2.6), 4.5, 0.07, brass, rot=(math.pi / 2, 0, 0))
    for i in range(60):
        a = i * math.pi / 30
        long = i % 5 == 0
        box((4.5 * math.cos(a), 9.0, 2.6 + 4.5 * math.sin(a)), (0.3 if long else 0.14, 0.06, 0.05), brass, rot=(0, -a, 0))

    gear((-5.3, 10.2, 4.7), 1.55, 18, brass, turn=0.1)
    gear((-7.4, 10.4, 3.0), 1.15, 14, steel, turn=0.2)
    gear((5.6, 10.2, 0.9), 1.7, 20, steel)
    gear((7.6, 10.5, 2.9), 1.2, 14, brass, turn=0.12)
    gear((5.9, 11.5, 5.9), 0.95, 12, brass)
    gear((-5.8, 11.0, 0.4), 0.95, 12, brass, turn=0.3)

    # Boşlukta süzülen kaya adası ve parçalar
    cylinder((0, 7.0, -0.95), 0.9, 1.2, rock, verts=11, top=3.4)
    cylinder((0, 7.0, -0.31), 3.45, 0.1, rock_top, verts=11)
    ring((0, 7.0, -0.24), 2.1, 0.03, cyan)
    ring((0, 7.0, -0.24), 1.5, 0.02, violet)
    for i in range(70):
        a = rng.uniform(0, 2 * math.pi)
        r = rng.uniform(4.6, 9.5)
        s = rng.uniform(0.08, 0.5)
        ball((r * math.cos(a), rng.uniform(6, 12), 2.6 + r * 0.62 * math.sin(a)), s, rng.choice((rock, rock, rock_top)),
             scale=(1, rng.uniform(0.6, 1), rng.uniform(0.5, 1.2)), detail=1)
    sparkles(420, ((-10, 10), (3, 15), (-3, 9)), (violet, cyan, ink), sizes=(0.012, 0.045))

    world_color("#0C0A2A", 0.7)
    point_light((0, 8.0, 2.6), "#7C5CFF", 900, 1.2)
    area_light((-6, 2, 7), (0, 9, 2), "#8B5CF6", 700, 4)
    area_light((7, 2, 4), (0, 9, 2), "#38BDF8", 480, 4)
    area_light((0, 1, 8), (0, 10, 3), "#FFE3C2", 420, 5)
    fog((0, 9, 2.6), (24, 11, 14), 0.012, "#B9A8FF")
    return (0, -2.4, 2.35), (0, 9, 2.6), 27


if __name__ == "__main__":
    is_preview = "preview" in sys.argv
    position, target, lens = portal()
    camera(position, target, lens=lens)
    setup_render(960 if is_preview else 1920, 540 if is_preview else 1080, samples=48 if is_preview else 220)
    bloom()
    save_blend("GameBackground")
    render("Backgrounds/GameBackground.png")
