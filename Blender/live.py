"""Canlı stüdyo: sahneler açık duran Blender penceresinde adım adım kurulur.

Sağdaki "Stüdyo" sekmesinden duraklatılıp devam ettirilebilir. Duraklatınca parçalar elle de
taşınabilir; kaydedilen .blend dosyası render'da aynen kullanılır.

Kullanım: blender --factory-startup --python Blender/live.py -- library
"""
import importlib
import os
import sys
import traceback

FOLDER = os.path.dirname(os.path.abspath(__file__))
sys.path.append(FOLDER)
import bpy

# Dışarıdan verilen küçük komutların okunduğu klasör (yalnızca geliştirme sırasında)
JOBS = os.environ.get("LIVE_JOBS")
STEP_SECONDS = 0.7

state = {"steps": None, "paused": False, "label": "", "scene": "", "count": 0}


def viewport():
    for window in bpy.context.window_manager.windows:
        for area in window.screen.areas:
            if area.type == "VIEW_3D":
                region = next(r for r in area.regions if r.type == "WINDOW")
                return dict(window=window, area=area, region=region)
    return None


def say(text):
    view = viewport()
    if view:
        view["area"].header_text_set(text)
        for area in view["window"].screen.areas:
            area.tag_redraw()


def look(shading="MATERIAL"):
    """Oyundaki kameradan bakar; kalabalık simgeleri gizler."""
    view = viewport()
    space = view["area"].spaces.active
    space.shading.type = shading
    if shading == "MATERIAL":
        space.shading.use_scene_lights = True
        space.shading.use_scene_world = True
    space.overlay.show_extras = space.overlay.show_floor = space.overlay.show_axis_x = space.overlay.show_axis_y = False
    space.overlay.show_relationship_lines = space.overlay.show_cursor = space.overlay.show_outline_selected = True
    space.show_region_ui = True
    if bpy.context.scene.camera:
        space.region_3d.view_perspective = "CAMERA"
        with bpy.context.temp_override(**view):
            bpy.ops.view3d.view_center_camera()


def load(name):
    """Betiklerin son hâlini yükler ve sahnenin kurulum adımlarını döndürür."""
    for module in ("common", "iso", "kit", name):
        if module in sys.modules:
            importlib.reload(sys.modules[module])
        else:
            importlib.import_module(module)
    return sys.modules["kit"].construct(sys.modules[name].build())


def start(name):
    state.update(scene=name, steps=load(name), paused=False, label="", count=0)


def finish():
    state["steps"] = None
    kit = sys.modules["kit"]
    kit.save_blend(state["scene"].capitalize())
    say(f"{state['scene'].upper()}  ·  Kurulum bitti ({state['count']} adım). Orta fare tuşu: dön, Shift + orta: kaydır, Numpad 0: oyun kamerası")


def advance():
    """Zamanlayıcı: bir sonraki parçayı ekler."""
    if state["steps"] is None or state["paused"]:
        return 0.3
    try:
        with bpy.context.temp_override(**viewport()):
            label = next(state["steps"], None)
        state["count"] += 1
        if label is None:
            finish()
            return 0.3
        state["label"] = label
        if state["count"] == 2:
            look()
        say(f"{state['scene'].upper()}  ·  {state['count']}. adım  →  {label}")
    except Exception:
        report(traceback.format_exc())
        say("Hata oluştu, düzeltiliyor...")
        state["steps"] = None
    return STEP_SECONDS


def report(text):
    print(text, flush=True)
    if JOBS:
        with open(os.path.join(JOBS, "log.txt"), "a", encoding="utf-8") as file:
            file.write(text + "\n")


def shot(path):
    view = viewport()
    with bpy.context.temp_override(**view):
        bpy.ops.screen.screenshot(filepath=path)


def poll():
    path = os.path.join(JOBS, "job.py")
    if os.path.exists(path):
        with open(path, encoding="utf-8") as file:
            code = file.read()
        os.remove(path)
        try:
            with bpy.context.temp_override(**viewport()):
                exec(compile(code, "job", "exec"), globals())
            report("OK " + code.strip().splitlines()[0])
        except Exception:
            report(traceback.format_exc())
    return 0.4


class STUDIO_OT_pause(bpy.types.Operator):
    bl_idname = "studio.pause"
    bl_label = "Duraklat / Devam"

    def execute(self, context):
        state["paused"] = not state["paused"]
        say(f"{state['scene'].upper()}  ·  " + ("DURAKLATILDI. Parçaları taşıyabilir, silebilirsin." if state["paused"] else "Devam ediyor"))
        return {"FINISHED"}


class STUDIO_OT_restart(bpy.types.Operator):
    bl_idname = "studio.restart"
    bl_label = "Baştan kur"

    def execute(self, context):
        start(state["scene"])
        return {"FINISHED"}


class STUDIO_OT_camera(bpy.types.Operator):
    bl_idname = "studio.camera"
    bl_label = "Oyun kamerasına dön"

    def execute(self, context):
        look(viewport()["area"].spaces.active.shading.type)
        return {"FINISHED"}


class STUDIO_OT_real(bpy.types.Operator):
    bl_idname = "studio.real"
    bl_label = "Gerçek ışıkla göster"

    def execute(self, context):
        space = viewport()["area"].spaces.active
        if space.shading.type == "RENDERED":
            look("MATERIAL")
        else:
            sys.modules["iso"].quality(64, transparent=False)
            sys.modules["iso"].iso_camera(sys.modules[state["scene"]].CENTER, 3840, 2160)
            context.scene.cycles.use_preview_denoising = True
            context.scene.cycles.preview_samples = 64
            look("RENDERED")
        return {"FINISHED"}


class STUDIO_PT_panel(bpy.types.Panel):
    bl_label = "Lost In Time - Canlı Stüdyo"
    bl_space_type = "VIEW_3D"
    bl_region_type = "UI"
    bl_category = "Stüdyo"

    def draw(self, context):
        column = self.layout.column(align=False)
        column.scale_y = 1.5
        column.label(text=state["label"] or "Hazır")
        column.operator("studio.pause", icon="PLAY" if state["paused"] else "PAUSE")
        column.operator("studio.real", icon="SHADING_RENDERED")
        column.operator("studio.camera", icon="CAMERA_DATA")
        column.operator("studio.restart", icon="FILE_REFRESH")


def bring_to_front():
    """Pencereyi bir kez öne getirir."""
    if sys.platform != "win32":
        return
    import ctypes
    user32 = ctypes.windll.user32
    handles = []
    proc = ctypes.WINFUNCTYPE(ctypes.c_bool, ctypes.c_void_p, ctypes.c_void_p)

    def visit(handle, _):
        pid = ctypes.c_ulong()
        user32.GetWindowThreadProcessId(ctypes.c_void_p(handle), ctypes.byref(pid))
        if pid.value == os.getpid() and user32.IsWindowVisible(ctypes.c_void_p(handle)):
            handles.append(handle)
        return True
    user32.EnumWindows(proc(visit), None)
    for handle in handles:
        user32.ShowWindow(ctypes.c_void_p(handle), 6)  # küçült
        user32.ShowWindow(ctypes.c_void_p(handle), 3)  # büyüt


def panel_tab():
    """Sağdaki sekmelerden "Stüdyo"yu öne alır (bölge ilk kez çizildikten sonra mümkün)."""
    for region in viewport()["area"].regions:
        if region.type == "UI":
            try:
                region.active_panel_category = "Stüdyo"
            except (AttributeError, TypeError, RuntimeError) as error:
                report(str(error))


def begin():
    names = sys.argv[sys.argv.index("--") + 1:] if "--" in sys.argv else []
    bring_to_front()
    panel_tab()
    if names:
        start(names[0])
    bpy.app.timers.register(advance, first_interval=1.0)
    if JOBS:
        bpy.app.timers.register(poll, first_interval=1.0)


bpy.context.preferences.view.show_splash = False
bpy.context.preferences.view.show_developer_ui = False
for cls in (STUDIO_OT_pause, STUDIO_OT_restart, STUDIO_OT_camera, STUDIO_OT_real, STUDIO_PT_panel):
    bpy.utils.register_class(cls)
viewport()["area"].spaces.active.show_region_ui = True
bpy.app.timers.register(begin, first_interval=1.5)
