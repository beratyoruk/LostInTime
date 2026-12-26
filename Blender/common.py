"""LOST IN TIME - bütün Blender betiklerinin ortak yardımcıları.

Çalıştırma (proje klasöründe):
    blender --background --python Blender/robot.py
"""
import math
import os

import bmesh
import bpy
from mathutils import Vector

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
ASSETS = os.path.join(ROOT, "LostInTime", "Assets")
SCENES = os.path.join(ROOT, "Blender", "scenes")

_materials = {}
_cubes = {}


def reset():
    """Boş bir sahne açar. Pencereli Blender'da arayüz bozulmasın diye yalnızca içindekiler silinir."""
    if bpy.app.background:
        bpy.ops.wm.read_factory_settings(use_empty=True)
    else:
        for collection in (bpy.data.objects, bpy.data.meshes, bpy.data.curves, bpy.data.lights, bpy.data.cameras,
                           bpy.data.materials, bpy.data.collections, bpy.data.worlds):
            bpy.data.batch_remove(list(collection))
    _materials.clear()
    _cubes.clear()
    world = bpy.data.worlds.new("World")
    bpy.context.scene.world = world


def rgb(hex_code):
    """#RRGGBB rengini Blender'ın kullandığı doğrusal (linear) renge çevirir."""
    values = [int(hex_code.lstrip("#")[i:i + 2], 16) / 255 for i in (0, 2, 4)]
    return tuple(v / 12.92 if v <= 0.04045 else ((v + 0.055) / 1.055) ** 2.4 for v in values) + (1.0,)


def material(name, color, rough=0.55, metal=0.0, emit=0.0, glass=0.0):
    """Tek satırda malzeme. emit > 0 ise yüzey ışık yayar, glass > 0 ise camdır."""
    if name in _materials:
        return _materials[name]
    mat = bpy.data.materials.new(name)
    mat.use_nodes = True
    shader = next(n for n in mat.node_tree.nodes if n.type == "BSDF_PRINCIPLED")
    shader.inputs["Base Color"].default_value = rgb(color)
    shader.inputs["Roughness"].default_value = rough
    shader.inputs["Metallic"].default_value = metal
    if glass:
        shader.inputs["Transmission Weight"].default_value = glass
    if emit:
        shader.inputs["Emission Color"].default_value = rgb(color)
        shader.inputs["Emission Strength"].default_value = emit
    _materials[name] = mat
    return mat


def world_color(color, strength):
    world = bpy.context.scene.world
    world.use_nodes = True
    tree = world.node_tree
    background = next((n for n in tree.nodes if n.type == "BACKGROUND"), None)
    if background is None:
        background = tree.nodes.new("ShaderNodeBackground")
        output = tree.nodes.new("ShaderNodeOutputWorld")
        tree.links.new(background.outputs[0], output.inputs[0])
    background.inputs[0].default_value = rgb(color)
    background.inputs[1].default_value = strength


def finish(obj, mat, name=None, smooth=False, bevel=0.0, parent=None):
    if mat:
        obj.data.materials.clear()
        obj.data.materials.append(mat)
    if name:
        obj.name = name
    if hasattr(obj.data, "polygons"):
        obj.data.polygons.foreach_set("use_smooth", [smooth] * len(obj.data.polygons))
    if bevel:
        modifier = obj.modifiers.new("Bevel", "BEVEL")
        modifier.width = bevel
        modifier.segments = 2
    if parent:
        obj.parent = parent
    return obj


def box(loc, size, mat, rot=(0, 0, 0), bevel=0.0, parent=None):
    """Hızlı kutu. Aynı malzemeli kutular tek bir mesh'i paylaşır (binlerce kitap için)."""
    key = mat.name if not bevel else None
    mesh = _cubes.get(key) if key else None
    if mesh is None:
        mesh = bpy.data.meshes.new("Cube")
        h = 0.5
        verts = [(x, y, z) for x in (-h, h) for y in (-h, h) for z in (-h, h)]
        faces = [(0, 1, 3, 2), (4, 6, 7, 5), (0, 4, 5, 1), (2, 3, 7, 6), (0, 2, 6, 4), (1, 5, 7, 3)]
        if bevel:  # pah kırma düzgün çalışsın diye ölçek mesh'e uygulanır
            verts = [(x * size[0], y * size[1], z * size[2]) for x, y, z in verts]
        mesh.from_pydata(verts, [], faces)
        mesh.materials.append(mat)
        if key:
            _cubes[key] = mesh
    obj = bpy.data.objects.new("Box", mesh)
    obj.location = loc
    obj.rotation_euler = rot
    if bevel:
        modifier = obj.modifiers.new("Bevel", "BEVEL")
        modifier.width = bevel
        modifier.segments = 2
    else:
        obj.scale = size
    if parent:
        obj.parent = parent
    bpy.context.collection.objects.link(obj)
    return obj


def _place(mesh, name, loc, rot):
    """Hazır mesh'ten nesne oluşturur. bpy.ops'tan çok daha hızlıdır (pencere donmaz)."""
    obj = bpy.data.objects.new(name, mesh)
    obj.location = loc
    obj.rotation_euler = rot
    bpy.context.collection.objects.link(obj)
    return obj


def cylinder(loc, radius, depth, mat, rot=(0, 0, 0), verts=24, bevel=0.0, smooth=False, parent=None, top=None):
    """top verilirse üst yarıçapı farklı olan kesik koni."""
    shape = bmesh.new()
    bmesh.ops.create_cone(shape, cap_ends=True, segments=verts, radius1=radius, radius2=radius if top is None else top, depth=depth)
    mesh = bpy.data.meshes.new("Cylinder")
    shape.to_mesh(mesh)
    shape.free()
    return finish(_place(mesh, "Cylinder", loc, rot), mat, smooth=smooth, bevel=bevel, parent=parent)


def ball(loc, radius, mat, scale=(1, 1, 1), detail=3, smooth=False, parent=None):
    shape = bmesh.new()
    bmesh.ops.create_icosphere(shape, subdivisions=detail, radius=radius)
    mesh = bpy.data.meshes.new("Icosphere")
    shape.to_mesh(mesh)
    shape.free()
    obj = _place(mesh, "Icosphere", loc, (0, 0, 0))
    obj.scale = scale
    return finish(obj, mat, smooth=smooth, parent=parent)


def ring(loc, major, minor, mat, rot=(0, 0, 0), scale=(1, 1, 1), parent=None, segments=64, smooth=True):
    sides = 12
    verts = []
    for i in range(segments):
        a = 2 * math.pi * i / segments
        for k in range(sides):
            b = 2 * math.pi * k / sides
            r = major + minor * math.cos(b)
            verts.append((r * math.cos(a), r * math.sin(a), minor * math.sin(b)))
    faces = [(i * sides + k, ((i + 1) % segments) * sides + k, ((i + 1) % segments) * sides + (k + 1) % sides, i * sides + (k + 1) % sides)
             for i in range(segments) for k in range(sides)]
    mesh = bpy.data.meshes.new("Torus")
    mesh.from_pydata(verts, [], faces)
    obj = _place(mesh, "Torus", loc, rot)
    obj.scale = scale
    return finish(obj, mat, smooth=smooth, parent=parent)


def limb(start, end, radius, mat, parent=None, verts=12):
    """İki nokta arasına silindir (kol, bacak, boru)."""
    start, end = Vector(start), Vector(end)
    direction = end - start
    rotation = direction.to_track_quat("Z", "Y").to_euler()
    return cylinder((start + end) / 2, radius, direction.length, mat, rot=rotation, verts=verts, smooth=True, parent=parent)


def tube(points, radius, mat, parent=None):
    """Noktalardan geçen yumuşak boru (ağız, kablo...)."""
    curve = bpy.data.curves.new("Tube", "CURVE")
    curve.dimensions = "3D"
    curve.bevel_depth = radius
    curve.bevel_resolution = 4
    curve.use_fill_caps = True
    spline = curve.splines.new("POLY")
    spline.points.add(len(points) - 1)
    for point, co in zip(spline.points, points):
        point.co = (*co, 1)
    obj = bpy.data.objects.new("Tube", curve)
    curve.materials.append(mat)
    bpy.context.collection.objects.link(obj)
    if parent:
        obj.parent = parent
    return obj


def text(content, loc, size, mat, rot=(math.pi / 2, 0, 0), extrude=0.05, bevel=0.0, font=None, parent=None, spacing=1.0):
    curve = bpy.data.curves.new("Text", "FONT")
    curve.body = content
    curve.size = size
    curve.extrude = extrude
    curve.bevel_depth = bevel
    curve.space_character = spacing
    curve.align_x = "CENTER"
    curve.align_y = "CENTER"
    if font and os.path.exists(font):
        curve.font = bpy.data.fonts.load(font)
    curve.materials.append(mat)
    obj = bpy.data.objects.new("Text", curve)
    obj.location = loc
    obj.rotation_euler = rot
    bpy.context.collection.objects.link(obj)
    if parent:
        obj.parent = parent
    return obj


def area_light(loc, target, color, power, size):
    data = bpy.data.lights.new("Area", "AREA")
    data.color = rgb(color)[:3]
    data.energy = power
    data.size = size
    obj = bpy.data.objects.new("Area", data)
    obj.location = loc
    obj.rotation_euler = (Vector(target) - Vector(loc)).to_track_quat("-Z", "Y").to_euler()
    obj.visible_camera = False
    bpy.context.collection.objects.link(obj)
    return obj


def point_light(loc, color, power, radius=0.1):
    data = bpy.data.lights.new("Point", "POINT")
    data.color = rgb(color)[:3]
    data.energy = power
    data.shadow_soft_size = radius
    obj = bpy.data.objects.new("Point", data)
    obj.location = loc
    bpy.context.collection.objects.link(obj)
    return obj


def camera(loc, target, lens=50):
    data = bpy.data.cameras.new("Camera")
    data.lens = lens
    obj = bpy.data.objects.new("Camera", data)
    obj.location = loc
    obj.rotation_euler = (Vector(target) - Vector(loc)).to_track_quat("-Z", "Y").to_euler()
    bpy.context.collection.objects.link(obj)
    bpy.context.scene.camera = obj
    return obj


def fog(center, size, density, color="#FFFFFF"):
    """Işık huzmelerini görünür yapan ince sis."""
    mat = bpy.data.materials.new("Fog")
    mat.use_nodes = True
    tree = mat.node_tree
    tree.nodes.clear()
    volume = tree.nodes.new("ShaderNodeVolumeScatter")
    volume.inputs["Color"].default_value = rgb(color)
    volume.inputs["Density"].default_value = density
    output = tree.nodes.new("ShaderNodeOutputMaterial")
    tree.links.new(volume.outputs[0], output.inputs["Volume"])
    return box(center, size, mat)


def _use_gpu(scene):
    preferences = bpy.context.preferences.addons["cycles"].preferences
    for backend in ("OPTIX", "CUDA", "HIP", "ONEAPI"):
        try:
            preferences.compute_device_type = backend
        except TypeError:
            continue
        preferences.refresh_devices()
        devices = [d for d in preferences.devices if d.type == backend]
        if devices:
            for device in preferences.devices:
                device.use = device.type == backend
            scene.cycles.device = "GPU"
            print("RENDER:", backend, devices[0].name)
            return
    print("RENDER: CPU")


def setup_render(width, height, samples=128, transparent=False, exposure=0.0):
    scene = bpy.context.scene
    scene.render.engine = "CYCLES"
    _use_gpu(scene)
    scene.cycles.samples = samples
    scene.cycles.use_denoising = True
    scene.render.resolution_x = width
    scene.render.resolution_y = height
    scene.render.resolution_percentage = 100
    scene.render.film_transparent = transparent
    scene.render.image_settings.file_format = "PNG"
    scene.render.image_settings.color_mode = "RGBA" if transparent else "RGB"
    scene.view_settings.exposure = exposure
    for transform in ("Khronos PBR Neutral", "Standard"):
        try:
            scene.view_settings.view_transform = transform
            break
        except TypeError:
            continue


def bloom(strength=0.6, size=0.5):
    """Parlak yüzeylerin çevresine ışıma ekler (compositor > Glare > Bloom)."""
    scene = bpy.context.scene
    try:
        tree = bpy.data.node_groups.new("Bloom", "CompositorNodeTree")
        scene.compositing_node_group = tree
        tree.interface.new_socket("Image", in_out="OUTPUT", socket_type="NodeSocketColor")
        layers = tree.nodes.new("CompositorNodeRLayers")
        glare = tree.nodes.new("CompositorNodeGlare")
        output = tree.nodes.new("NodeGroupOutput")
        glare.inputs["Type"].default_value = "Bloom"
        glare.inputs["Strength"].default_value = strength
        glare.inputs["Size"].default_value = size
        glare.inputs["Threshold"].default_value = 1.0
        tree.links.new(layers.outputs["Image"], glare.inputs["Image"])
        tree.links.new(glare.outputs["Image"], output.inputs[0])
    except (AttributeError, KeyError, TypeError) as error:
        print("BLOOM atlandı:", error)


def save_blend(name):
    os.makedirs(SCENES, exist_ok=True)
    bpy.context.preferences.filepaths.save_version = 0
    bpy.ops.wm.save_as_mainfile(filepath=os.path.join(SCENES, name + ".blend"), compress=True)


def render(relative_path):
    path = os.path.join(ASSETS, *relative_path.split("/"))
    os.makedirs(os.path.dirname(path), exist_ok=True)
    bpy.context.scene.render.filepath = path
    bpy.ops.render.render(write_still=True)
    print("RENDERED:", relative_path)
