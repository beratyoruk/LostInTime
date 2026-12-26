"""Tik'in yapılışını Blender penceresinde canlı gösterir (render almaz, dosyalara dokunmaz).

1) Parçalar gri olarak tek tek eklenir  2) Malzemeler sırayla giydirilir  3) Animasyonlar oynar
Kullanım: blender --factory-startup --python Blender/show_tik.py
"""
import math
import os
import sys

sys.path.append(os.path.dirname(os.path.abspath(__file__)))
import bpy
from mathutils import Euler, Matrix
from common import _materials
from iso import *
from tik import FLOOR, create_tik, pose_idle, pose_push, pose_walk, reset_pose

NAMES = {
    "Shell": "Kabuk: açık renk, yarı mat boya", "Purple": "Halkalar ve ayaklar: mor boya",
    "Joint": "Eklemler: koyu metal", "Visor": "Vizör: parlak siyah cam", "Eye": "Göz: ışık yayan mavi",
    "EyeCore": "Göz bebeği", "Glint": "Göz parıltısı", "Energy": "Enerji: ışık yayan mor",
    "Glass": "Enerji tüpü: saydam cam", "Dial": "Göğüsteki saatin kadranı"}
SHOTS = os.environ.get("TIK_SHOTS")  # yalnızca deneme için: pencerenin görüntüsünü kaydeder

state = {}


def viewport():
    for window in bpy.context.window_manager.windows:
        for area in window.screen.areas:
            if area.type == "VIEW_3D":
                return window, area
    return None, None


def message(text):
    _, area = viewport()
    if area:
        area.header_text_set(text)


def shot(name):
    window, area = viewport()
    if SHOTS and window:
        with bpy.context.temp_override(window=window, area=area):
            bpy.ops.screen.screenshot(filepath=os.path.join(SHOTS, name + ".png"))


def build():
    for obj in list(bpy.data.objects):
        bpy.data.objects.remove(obj)
    _materials.clear()
    key_lights(key="#FFF6EA", key_strength=2.9, fill="#A9BCFF", fill_strength=0.8, ambient="#D3DAFF", ambient_strength=0.55)
    sun((0.6, 0.9, 0.5), "#C9A8FF", 1.1, angle=20)
    parts = create_tik("Idle")
    reset_pose(parts, Matrix.Identity(4))
    clay = bpy.data.materials.new("Gri (malzemesiz)")
    clay.use_nodes = True
    pieces = [o for o in bpy.data.objects if o.type in ("MESH", "CURVE")]
    state.update(parts=parts, clay=clay, pieces=pieces, dress=[(o, o.data.materials[0]) for o in pieces])


def animate():
    """Oyundaki bekleme, yürüme ve itme hareketlerini zaman çizelgesine anahtar kare olarak yazar."""
    parts, scene, frame = state["parts"], bpy.context.scene, 1
    clips = [("Bekleme", pose_idle, FLOOR["-y"], 72, 1)]
    clips += [("Yürüme", pose_walk, direction, 36, 2) for direction in FLOOR.values()]
    clips += [("İtme", pose_push, FLOOR["-y"], 48, 2)]
    for name, pose, front, length, loops in clips:
        scene.timeline_markers.new(name, frame=frame)
        for i in range(length):
            reset_pose(parts, orientation((0, 0, 1), front))
            pose(parts, (i * loops / length) % 1)
            for part in parts.values():
                for channel in ("location", "rotation_euler", "scale"):
                    part.keyframe_insert(channel, frame=frame + i)
        frame += length
    scene.frame_start, scene.frame_end, scene.render.fps = 1, frame - 1, 24
    scene.frame_set(1)


def show():
    """Zamanlayıcı bu üreteci adım adım ilerletir; her "yield" kaç saniye bekleneceğini söyler."""
    window, area = viewport()
    with bpy.context.temp_override(window=window, area=area):
        if window.screen.is_animation_playing:
            bpy.ops.screen.animation_cancel()
    bpy.context.scene.frame_set(1)
    for obj, _ in state["dress"]:
        obj.data.materials[0] = state["clay"]
        obj.hide_viewport = True
    message("TİK  ·  1/3  Parçalar kuruluyor")
    yield 2.0
    for index, (obj, _) in enumerate(state["dress"], 1):
        obj.hide_viewport = False
        message(f"TİK  ·  1/3  Parçalar kuruluyor  ({index}/{len(state['dress'])})")
        yield 0.22
    shot("1_gri")
    yield 1.5
    for name, description in NAMES.items():
        message(f"TİK  ·  2/3  Malzeme giydiriliyor  →  {description}")
        for obj, mat in state["dress"]:
            if mat.name == name:
                obj.data.materials[0] = mat
        yield 1.8
    shot("2_giyinik")
    message("TİK  ·  3/3  Oyundaki animasyonlar  (Boşluk: durdur / oynat, orta fare tuşu: etrafında dön)")
    with bpy.context.temp_override(window=window, area=area):
        bpy.ops.screen.animation_play()
    yield 5.0
    shot("3_animasyon")


def start():
    steps = state["steps"] = show()

    def tick():
        if state["steps"] is not steps:
            return None  # yeniden başlatıldı, eski gösteri dursun
        return next(steps, None)
    bpy.app.timers.register(tick, first_interval=1.0)


class TIK_OT_replay(bpy.types.Operator):
    bl_idname = "tik.replay"
    bl_label = "Baştan izle"

    def execute(self, context):
        start()
        return {"FINISHED"}


class TIK_PT_panel(bpy.types.Panel):
    bl_label = "Tik"
    bl_space_type = "VIEW_3D"
    bl_region_type = "UI"
    bl_category = "Tik"

    def draw(self, context):
        self.layout.operator("tik.replay", icon="FILE_REFRESH")


def prepare_view():
    _, area = viewport()
    space = area.spaces.active
    space.shading.type = "MATERIAL"
    space.shading.use_scene_lights = True
    space.shading.use_scene_world = True
    space.overlay.show_extras = False          # ışık ve eklem simgeleri kalabalık etmesin
    space.overlay.show_relationship_lines = False
    space.show_region_ui = True
    view = space.region_3d
    view.view_perspective = "PERSP"
    view.view_location = (0, 0, 0.62)
    view.view_distance = 3.4
    view.view_rotation = Euler((math.radians(74), 0, math.radians(28))).to_quaternion()
    for region in area.regions:
        if region.type == "UI":
            try:
                region.active_panel_category = "Tik"
            except (AttributeError, TypeError):
                pass


bpy.context.preferences.view.show_splash = False
for cls in (TIK_OT_replay, TIK_PT_panel):
    bpy.utils.register_class(cls)
build()
animate()
bpy.ops.object.select_all(action="DESELECT")
prepare_view()
start()
