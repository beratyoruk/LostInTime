"""Bütün bölümlerde kullanılan parçalar: zaman portalı, mum/meşale alevi.

Üretir: Assets/Scenes/Shared/*.png ve scene.json
"""
import os
import sys

sys.path.append(os.path.dirname(os.path.abspath(__file__)))
from kit import *


def swirl_material():
    """Dönen enerji girdabı. Dönüş, "Phase" düğümünün değeriyle yapılır; 0-1 arası tam döngüdür."""
    mat = bpy.data.materials.new("Swirl")
    mat.use_nodes = True
    tree = mat.node_tree
    tree.nodes.clear()

    def math_node(operation, a, b=None):
        node = tree.nodes.new("ShaderNodeMath")
        node.operation = operation
        for socket, value in zip(node.inputs, (a, b)):
            if value is None:
                continue
            if isinstance(value, (int, float)):
                socket.default_value = value
            else:
                tree.links.new(value, socket)
        return node.outputs[0]

    coordinates = tree.nodes.new("ShaderNodeTexCoord")
    separate = tree.nodes.new("ShaderNodeSeparateXYZ")
    tree.links.new(coordinates.outputs["Object"], separate.inputs[0])
    x, y = separate.outputs["X"], separate.outputs["Y"]
    radius = math_node("SQRT", math_node("ADD", math_node("MULTIPLY", x, x), math_node("MULTIPLY", y, y)))
    angle = math_node("ARCTAN2", y, x)
    phase = tree.nodes.new("ShaderNodeValue")
    phase.name = "Phase"
    turn = math_node("MULTIPLY", phase.outputs[0], 2 * math.pi)
    noise_node = tree.nodes.new("ShaderNodeTexNoise")
    noise_node.inputs["Scale"].default_value = 3.0
    tree.links.new(coordinates.outputs["Object"], noise_node.inputs["Vector"])
    wobble = math_node("MULTIPLY", noise_node.outputs[0], 2.0)
    spiral = math_node("ADD", math_node("ADD", math_node("MULTIPLY", angle, 3), math_node("MULTIPLY", radius, 9)), math_node("ADD", turn, wobble))
    fine = math_node("ADD", math_node("SUBTRACT", math_node("MULTIPLY", angle, 5), math_node("MULTIPLY", radius, 16)), math_node("MULTIPLY", turn, -1))
    wave = math_node("ADD", math_node("MULTIPLY", math_node("SINE", spiral), 0.34), math_node("MULTIPLY", math_node("SINE", fine), 0.13))
    value = math_node("ADD", math_node("ADD", wave, 0.72), math_node("MULTIPLY", radius, -0.42))
    ramp = tree.nodes.new("ShaderNodeValToRGB")
    ramp.color_ramp.elements[0].color, ramp.color_ramp.elements[0].position = rgb("#1B0F5E"), 0.0
    ramp.color_ramp.elements[1].color, ramp.color_ramp.elements[1].position = rgb("#EAFBFF"), 0.95
    ramp.color_ramp.elements.new(0.32).color = rgb("#6D28D9")
    ramp.color_ramp.elements.new(0.62).color = rgb("#38BDF8")
    tree.links.new(value, ramp.inputs[0])
    emission = tree.nodes.new("ShaderNodeEmission")
    emission.inputs["Strength"].default_value = 1.5
    tree.links.new(ramp.outputs[0], emission.inputs[0])
    output = tree.nodes.new("ShaderNodeOutputMaterial")
    tree.links.new(emission.outputs[0], output.inputs[0])
    return mat, phase


def portal(pack):
    reset()
    key_lights(key="#FFF4E6", key_strength=2.8, fill="#A7B4FF", fill_strength=1.0, ambient="#A9B0FF", ambient_strength=0.55)
    metal = material("PortalMetal", "#39406B", rough=0.3, metal=0.9)
    gold = material("Gold", "#E3B04B", rough=0.28, metal=1.0)
    light = material("PortalLight", "#7DD3FC", emit=5)
    stone = textured("PortalStone", "#3B3F63", "#5C628F", scale=4, rough=0.6, bump=0.3)
    swirl, phase = swirl_material()
    with Group() as g:  # +x yönüne bakan portal
        ring((0, 0, 1.08), 0.86, 0.13, metal, rot=(0, math.pi / 2, 0), segments=96)
        ring((0.05, 0, 1.08), 0.76, 0.05, gold, rot=(0, math.pi / 2, 0), segments=96)
        bpy.ops.mesh.primitive_circle_add(vertices=96, radius=0.8, fill_type="NGON", location=(0, 0, 1.08), rotation=(0, math.pi / 2, 0))
        bpy.context.object.data.materials.append(swirl)
        for i in range(12):
            a = i * math.pi / 6
            box((0.02, 0.99 * math.sin(a), 1.08 + 0.99 * math.cos(a)), (0.2, 0.09, 0.14), gold if i % 3 == 0 else metal, rot=(-a, 0, 0), bevel=0.015)
            if i % 3:
                ball((0.13, 0.87 * math.sin(a), 1.08 + 0.87 * math.cos(a)), 0.032, light, detail=2, smooth=True)
        box((0, 0, 0.06), (0.55, 1.35, 0.12), stone, bevel=0.03)
        box((0, 0, 0.15), (0.4, 0.95, 0.1), stone, bevel=0.03)
    lamp = point_light((0.7, 0, 1.0), "#7FB8FF", 45, radius=0.4)
    base = [(o, o.matrix_world.copy()) for o in g.objects + [lamp]]

    def pose(row, frame):
        phase.outputs[0].default_value = frame / 24
        angle = 0 if row == "x" else -math.pi / 2
        for obj, matrix in base:
            obj.matrix_world = Matrix.Rotation(angle, 4, "Z") @ matrix
    quality(96, transparent=True)
    pack.sheet("portal", ["x", "y"], 24, pose, (0, 0, 1.05), 352, 432, fps=16)


def flame(pack):
    """Titreyen alev: iç içe üç damla, her karede gürültüyle eğilir."""
    reset()
    world_color("#000000", 0)
    layers = [(material("FlameOut", "#FF6A1A", emit=1.4), 1.0), (material("FlameMid", "#FFB02E", emit=1.8), 0.66), (material("FlameIn", "#FFF3C4", emit=2.4), 0.36)]
    drops = []
    for i, (mat, size) in enumerate(layers):
        bpy.ops.mesh.primitive_uv_sphere_add(segments=24, ring_count=16, radius=1)
        obj = bpy.context.object
        obj.data.materials.append(mat)
        for polygon in obj.data.polygons:
            polygon.use_smooth = True
        obj.location = -FORWARD * i * 0.3  # iç katman kameraya daha yakın, hep görünür
        drops.append((obj, size, [v.co.copy() for v in obj.data.vertices]))

    def pose(row, frame):
        t = 2 * math.pi * frame / 16
        for obj, size, base in drops:
            stretch = 1 + 0.16 * math.sin(t) + 0.08 * math.sin(2 * t + 1)
            for vertex, co in zip(obj.data.vertices, base):
                h = (co.z + 1) / 2
                width = 0.105 * size * (1 - h ** 1.6) ** 0.8 if h < 1 else 0
                bend = h * h * (0.05 * math.sin(t + 0.6) + 0.025 * math.sin(3 * t))
                length = math.hypot(co.x, co.y) or 1
                k = width * min(1, math.sin(math.pi * min(1, h * 0.9 + 0.12)) * 1.25) / length if length > 1e-4 else 0
                vertex.co = (co.x * k + bend * 0.7, co.y * k + bend * 0.7, h * 0.34 * size * stretch)
            obj.data.update()
    quality(48, transparent=True)
    pack.sheet("flame", None, 16, pose, (0, 0, 0.17), 80, 112, fps=14)


if __name__ == "__main__":
    shared = Pack("Scenes/Shared", "scene")
    jobs = arguments() or ["portal", "flame"]
    if "portal" in jobs:
        portal(shared)
    if "flame" in jobs:
        flame(shared)
