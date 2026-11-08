"""
Generador de arte pixel art de Last Dawn (nivel 1).

- Hojas de animación procedurales a partir de las referencias aprobables de Pixel Engine
  (Assets/Art/**/References/*_reference.png). Una fila por animación, fotogramas del lienzo del personaje.
- Tileset del búnker (16x16), decoración, fondos de parallax, ciudad destruida, efectos (VFX) e iconos de HUD.

Uso:  python -I Tools/art/generate_art.py   (desde la raíz del proyecto)
No sustituye al arte definitivo: genera un set completo y coherente con las referencias, reemplazable por archivo.
"""
import json
import math
import os
import random

import numpy as np
from PIL import Image

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
ART = os.path.join(ROOT, "Assets", "Art")
rng = random.Random(1945)


def load(rel):
    return np.array(Image.open(os.path.join(ART, rel)).convert("RGBA"))


def save(arr, rel):
    path = os.path.join(ART, rel)
    os.makedirs(os.path.dirname(path), exist_ok=True)
    Image.fromarray(arr.astype(np.uint8), "RGBA").save(path)
    return path


def blank(w, h):
    return np.zeros((h, w, 4), np.uint8)


def paste(dst, src, x, y):
    """Pega src (RGBA) sobre dst en (x, y) = esquina superior izquierda, respetando alfa binaria."""
    h, w = src.shape[:2]
    H, W = dst.shape[:2]
    for sy in range(h):
        dy = y + sy
        if dy < 0 or dy >= H:
            continue
        row = src[sy]
        for sx in range(w):
            dx = x + sx
            if 0 <= dx < W and row[sx, 3] > 0:
                dst[dy, dx] = row[sx]


def trim(a):
    ys, xs = np.where(a[:, :, 3] > 0)
    return a[ys.min():ys.max() + 1, xs.min():xs.max() + 1], xs.min()


def nearest_resize(a, w, h):
    return np.array(Image.fromarray(a).resize((w, h), Image.NEAREST))


def tint(a, color, amount):
    out = a.copy()
    m = out[:, :, 3] > 0
    for c in range(3):
        out[:, :, c][m] = (out[:, :, c][m] * (1 - amount) + color[c] * amount).astype(np.uint8)
    return out


def shear_rows(a, y0, y1, xsplit, amp_left, amp_right):
    """Desplaza en x las filas [y0, y1) proporcionalmente a la distancia a y0 (piernas que se balancean)."""
    out = a.copy()
    out[y0:y1] = 0
    span = max(1, y1 - y0)
    for y in range(y0, y1):
        k = (y - y0) / span
        for x in range(a.shape[1]):
            if a[y, x, 3] == 0:
                continue
            amp = amp_left if x < xsplit else amp_right
            nx = x + int(round(amp * k))
            if 0 <= nx < a.shape[1]:
                out[y, nx] = a[y, x]
    return out


# ----------------------------------------------------------------------------------------------------------- personajes
class Figure:
    """Figura de un personaje: imagen recortada, cadera y punto de la mano (arma)."""

    def __init__(self, img, canvas_w, canvas_h, target_h, hip_ratio):
        fig, _ = trim(img)
        if target_h and fig.shape[0] != target_h:
            w = max(1, round(fig.shape[1] * target_h / fig.shape[0]))
            fig = nearest_resize(fig, w, target_h)
        self.img = fig
        self.cw, self.ch = canvas_w, canvas_h
        self.h, self.w = fig.shape[:2]
        self.hip = int(self.h * hip_ratio)
        self.x0 = (canvas_w - self.w) // 2
        # Punto del arma: píxel opaco más a la derecha entre el pecho y la cadera.
        band = fig[int(self.h * 0.35):self.hip + 4, :, 3] > 0
        cols = np.where(band.any(axis=0))[0]
        self.hand_x = int(cols.max()) if len(cols) else self.w - 1
        rows = np.where(band[:, self.hand_x])[0]
        self.hand_y = int(self.h * 0.35 + (rows.mean() if len(rows) else 0))

    def frame(self, body_dy=0, body_dx=0, leg_amp=(0, 0), leg_scale=1.0, tint_to=None, tint_amount=0.0):
        """Compone un fotograma: torso desplazado, piernas balanceadas o comprimidas."""
        fig = self.img
        upper = fig[:self.hip]
        legs = fig[self.hip:]
        if leg_scale != 1.0:
            nh = max(2, int(round(legs.shape[0] * leg_scale)))
            legs = nearest_resize(legs, legs.shape[1], nh)
        legs_full = blank(fig.shape[1], legs.shape[0])
        legs_full[:] = legs
        if leg_amp != (0, 0):
            legs_full = shear_rows(legs_full, 0, legs_full.shape[0], self.w // 2, leg_amp[0], leg_amp[1])
        total_h = upper.shape[0] + legs_full.shape[0]
        c = blank(self.cw, self.ch)
        top = self.ch - total_h
        paste(c, legs_full, self.x0, top + upper.shape[0])
        paste(c, upper, self.x0 + body_dx, top + body_dy)
        if tint_to is not None:
            c = tint(c, tint_to, tint_amount)
        return c, top + body_dy

    def hand(self, top, body_dx=0):
        return self.x0 + body_dx + self.hand_x, top + self.hand_y


def draw_px(c, pts, color):
    for x, y in pts:
        if 0 <= x < c.shape[1] and 0 <= y < c.shape[0]:
            c[y, x] = color


def muzzle_flash(c, x, y, size):
    core = (240, 255, 255, 255)
    glow = (103, 239, 246, 255)
    pts = [(x + i, y) for i in range(1, size + 3)] + [(x + 1, y - 1), (x + 1, y + 1), (x + 2, y - 2), (x + 2, y + 2)]
    draw_px(c, pts, glow)
    draw_px(c, [(x + i, y) for i in range(1, size)], core)


def slash_arc(c, cx, cy, r, start, end, thick=2):
    col = (236, 247, 248, 255)
    edge = (156, 175, 188, 255)
    for a in np.linspace(math.radians(start), math.radians(end), 40):
        for t in range(thick):
            rr = r - t
            x = int(round(cx + rr * math.cos(a)))
            y = int(round(cy - rr * math.sin(a)))
            draw_px(c, [(x, y)], col if t == 0 else edge)


def sheet(frames):
    h, w = frames[0].shape[:2]
    s = blank(w * len(frames), h)
    for i, f in enumerate(frames):
        s[:, i * w:(i + 1) * w] = f
    return s


def death_frames(fig, n=6):
    frames = []
    base, top = fig.frame()
    for i in range(n):
        k = i / (n - 1)
        if k < 0.5:
            f, _ = fig.frame(body_dx=-int(3 * k * 2), leg_scale=1 - 0.4 * k * 2, tint_to=(200, 60, 60), tint_amount=0.35 * (1 - k))
        else:
            lying = np.rot90(base, 1).copy()  # rotación de 90° (entera): tumbado en el suelo
            ys, xs = np.where(lying[:, :, 3] > 0)
            lying = lying[ys.min():ys.max() + 1, xs.min():xs.max() + 1]
            f = blank(fig.cw, fig.ch)
            paste(f, lying, max(0, (fig.cw - lying.shape[1]) // 2), fig.ch - lying.shape[0])
            if i == n - 1:
                f = tint(f, (30, 30, 35), 0.35)
        frames.append(f)
    return frames


def build_player(name, ref, is_alex):
    fig = Figure(load(ref), 64, 64, 56, 0.6)
    anims = {}
    anims["idle"] = [fig.frame(body_dy=d)[0] for d in (0, 0, 1, 1)]
    walk = []
    for i in range(6):
        s = math.sin(i / 6 * 2 * math.pi)
        walk.append(fig.frame(body_dy=0 if abs(s) > 0.5 else 1, leg_amp=(round(3 * s), round(-3 * s)))[0])
    anims["walk"] = walk
    run = []
    for i in range(6):
        s = math.sin(i / 6 * 2 * math.pi)
        run.append(fig.frame(body_dy=0 if abs(s) > 0.5 else 1, body_dx=1, leg_amp=(round(5 * s), round(-5 * s)))[0])
    anims["run"] = run
    anims["jump"] = [fig.frame(leg_scale=0.85, leg_amp=(-2, 2))[0], fig.frame(leg_scale=0.75, leg_amp=(-3, 1))[0]]
    anims["fall"] = [fig.frame(leg_amp=(2, -2))[0], fig.frame(leg_amp=(3, -1))[0]]
    anims["land"] = [fig.frame(body_dy=3, leg_scale=0.8)[0], fig.frame(body_dy=1, leg_scale=0.93)[0]]
    crouch = [fig.frame(leg_scale=0.42)[0], fig.frame(leg_scale=0.42, body_dy=1)[0]]
    anims["crouch"] = crouch
    anims["damage"] = [fig.frame(body_dx=-2, tint_to=(255, 255, 255), tint_amount=0.7)[0], fig.frame(body_dx=-1, tint_to=(220, 60, 60), tint_amount=0.3)[0]]
    anims["death"] = death_frames(fig)
    glow = (89, 187, 217, 255) if is_alex else (204, 185, 134, 255)
    inter = []
    for i in range(2):
        f, top = fig.frame(body_dx=1)
        hx, hy = fig.hand(top, 1)
        draw_px(f, [(hx + 1, hy - 1 - i), (hx + 2, hy - i)], glow)
        inter.append(f)
    anims["interact_start"] = [fig.frame()[0], fig.frame(body_dx=1)[0]]
    anims["interact_loop"] = inter
    anims["interact_end"] = [fig.frame(body_dx=1)[0], fig.frame()[0]]
    events = {}
    if is_alex:
        def shot(base_kwargs, flash):
            f, top = fig.frame(**base_kwargs)
            if flash:
                hx, hy = fig.hand(top, base_kwargs.get("body_dx", 0))
                muzzle_flash(f, hx, hy, 4)
            return f
        anims["aim_pistol"] = [shot({"body_dx": 1}, False)]
        anims["shoot_pistol"] = [shot({"body_dx": 1}, True), shot({"body_dx": 0}, False), shot({"body_dx": 0}, False)]
        anims["shoot_recovery"] = [shot({}, False), shot({"body_dy": 1}, False)]
        anims["shoot_walk"] = [shot({"leg_amp": (2, -2)}, True), shot({"leg_amp": (-2, 2)}, False)]
        anims["shoot_run"] = [shot({"leg_amp": (4, -4), "body_dx": 1}, True), shot({"leg_amp": (-4, 4), "body_dx": 1}, False)]
        anims["shoot_jump"] = [shot({"leg_scale": 0.8, "leg_amp": (-2, 2)}, True), shot({"leg_scale": 0.8}, False)]
        anims["shoot_crouch"] = [shot({"leg_scale": 0.42}, True), shot({"leg_scale": 0.42}, False)]
        for k in ("shoot_pistol", "shoot_walk", "shoot_run", "shoot_jump", "shoot_crouch"):
            events[k] = [{"frame": 0, "function": "OnShootFrame"}]
    else:
        def slash(kwargs, arc):
            f, top = fig.frame(**kwargs)
            if arc:
                hx, hy = fig.hand(top, kwargs.get("body_dx", 0))
                slash_arc(f, hx - 6, hy, 16, arc[0], arc[1])
            return f
        anims["horizontal_slash"] = [slash({"body_dx": -1}, None), slash({"body_dx": 2}, (60, -10)), slash({"body_dx": 2}, (20, -40)),
                                     slash({"body_dx": 1}, None)]
        anims["air_slash"] = [slash({"leg_scale": 0.8, "body_dx": -1}, None), slash({"leg_scale": 0.8, "body_dx": 2}, (60, -20)),
                              slash({"leg_scale": 0.8, "body_dx": 1}, (10, -50))]
        anims["attack_recovery"] = [slash({"body_dx": 1}, None), slash({}, None)]
        events["horizontal_slash"] = [{"frame": 1, "function": "OnSlashFrame"}]
        events["air_slash"] = [{"frame": 1, "function": "OnSlashFrame"}]
    for k in ("walk", "run"):
        events[k] = [{"frame": 1, "function": "OnFootstep"}, {"frame": 4, "function": "OnFootstep"}]
    events["land"] = [{"frame": 0, "function": "OnLand"}]
    prefix = name.lower()
    folder = f"Characters/{name}/Sheets"
    for k, frames in anims.items():
        save(sheet(frames), f"{folder}/{prefix}_{k}.png")
    # Cabeza para el HUD (16x16).
    head = fig.img[:16, max(0, fig.w // 2 - 10):fig.w // 2 + 6]
    icon = blank(16, 16)
    paste(icon, head, (16 - head.shape[1]) // 2, 0)
    save(icon, f"UI/{prefix}_icon.png")
    return {f"{prefix}_{k}": len(v) for k, v in anims.items()}, {f"{prefix}_{k}": v for k, v in events.items()}


def build_enemy(name, prefix, ref, cw, ch, move_state, lunge):
    img = load(ref)
    fig = Figure(img, cw, ch, None, 0.55)
    anims = {"idle": [fig.frame(body_dy=d)[0] for d in (0, 1)]}
    mv = []
    for i in range(4):
        s = math.sin(i / 4 * 2 * math.pi)
        mv.append(fig.frame(body_dy=0 if i % 2 else 1, leg_amp=(round(3 * s), round(-3 * s)))[0])
    anims[move_state.lower()] = mv
    atk = [fig.frame(body_dx=-2, body_dy=1)[0], fig.frame(body_dx=-1)[0], fig.frame(body_dx=lunge)[0], fig.frame(body_dx=lunge)[0],
           fig.frame(body_dx=1)[0]]
    anims["attack"] = atk
    anims["damage"] = [fig.frame(body_dx=-2, tint_to=(255, 255, 255), tint_amount=0.7)[0], fig.frame(body_dx=-1)[0]]
    base = fig.frame()[0]
    flipped = base[::-1].copy()  # boca arriba
    ys = np.where(flipped[:, :, 3].any(axis=1))[0]
    dead = blank(cw, ch)
    body = flipped[ys.min():ys.max() + 1]
    paste(dead, body, 0, ch - body.shape[0])
    anims["death"] = [fig.frame(tint_to=(255, 255, 255), tint_amount=0.6)[0], dead, tint(dead, (30, 30, 30), 0.3), tint(dead, (20, 20, 20), 0.6)]
    for k, frames in anims.items():
        save(sheet(frames), f"Enemies/{name}/Sheets/{prefix}_{k}.png")
    return {f"{prefix}_{k}": len(v) for k, v in anims.items()}, {f"{prefix}_attack": [{"frame": 2, "function": "OnAttackFrame"}]}


# ------------------------------------------------------------------------------------------------------ escenario y VFX
PAL = {
    "concrete_dark": (52, 55, 62), "concrete": (70, 72, 78), "concrete_light": (92, 95, 102),
    "metal_dark": (60, 66, 76), "metal": (95, 100, 110), "metal_light": (130, 138, 150),
    "rust": (120, 80, 55), "rust_dark": (84, 55, 40), "hazard": (196, 160, 40), "black": (18, 18, 22),
    "red": (190, 50, 45), "cyan": (89, 187, 217), "green": (90, 160, 80), "glass": (110, 150, 170),
}


def noise_tile(w, h, base, var, seed, cracks=0, rivets=False, top_highlight=None):
    r = random.Random(seed)
    t = blank(w, h)
    for y in range(h):
        for x in range(w):
            v = r.randint(-var, var)
            t[y, x] = (*[max(0, min(255, c + v)) for c in base], 255)
    for _ in range(cracks):
        x, y = r.randrange(w), r.randrange(h)
        for _ in range(r.randint(3, 7)):
            if 0 <= x < w and 0 <= y < h:
                t[y, x] = (*PAL["black"], 255)
            x += r.choice((-1, 0, 1))
            y += 1
    if rivets:
        for x, y in ((2, 2), (w - 3, 2), (2, h - 3), (w - 3, h - 3)):
            t[y, x] = (*PAL["metal_light"], 255)
            t[y + 1, x + 1] = (*PAL["black"], 255)
    if top_highlight:
        t[0, :] = (*top_highlight, 255)
        t[1, :] = (*[min(255, c - 15) for c in top_highlight], 255)
    return t


def build_tiles():
    tiles = {
        "tile_wall_concrete": noise_tile(16, 16, PAL["concrete_dark"], 4, 1, cracks=1),
        "tile_wall_panel": noise_tile(16, 16, PAL["metal_dark"], 3, 2, rivets=True),
        "tile_wall_industrial": noise_tile(16, 16, (44, 42, 38), 4, 3, cracks=1),
        "tile_floor": noise_tile(16, 16, PAL["concrete"], 5, 4, cracks=1, top_highlight=PAL["metal_light"]),
        "tile_ceiling": noise_tile(16, 16, PAL["concrete"], 5, 5, cracks=1),
        "tile_metal": noise_tile(16, 16, PAL["metal"], 4, 6, rivets=True, top_highlight=PAL["metal_light"]),
        "tile_rubble": noise_tile(16, 16, (110, 95, 80), 14, 7, cracks=2),
        "tile_rust_pipe": noise_tile(16, 16, PAL["rust"], 8, 8),
        "tile_door": noise_tile(16, 16, PAL["metal_dark"], 3, 9, rivets=True),
        "tile_collapse_wall": noise_tile(16, 16, (48, 40, 38), 6, 10, cracks=3),
    }
    # Banda de peligro en la puerta.
    d = tiles["tile_door"]
    for y in range(16):
        for x in range(16):
            if 6 <= y <= 9:
                d[y, x] = (*(PAL["hazard"] if ((x + y) // 3) % 2 == 0 else PAL["black"]), 255)
    # Tubería: bandas horizontales.
    p = tiles["tile_rust_pipe"]
    p[0:2] = (*PAL["rust_dark"], 255)
    p[14:16] = (*PAL["rust_dark"], 255)
    p[4:6, :, :3] = np.clip(p[4:6, :, :3].astype(int) + 30, 0, 255)
    for k, t in tiles.items():
        save(t, f"Environment/Tiles/{k}.png")
    return list(tiles)


def rect(c, x, y, w, h, col, a=255):
    c[max(0, y):y + h, max(0, x):x + w] = (*col, a)


def outline(c, col=PAL["black"]):
    m = c[:, :, 3] > 0
    edge = m & ~(np.roll(m, 1, 0) & np.roll(m, -1, 0) & np.roll(m, 1, 1) & np.roll(m, -1, 1))
    c[edge] = (*col, 255)


def build_props():
    props = {}
    # Cápsula de criostasis 2x3 u (64x96).
    for who, glass in (("alex", (80, 110, 150)), ("eva", (80, 140, 110))):
        c = blank(64, 96)
        rect(c, 4, 4, 56, 92, PAL["metal_dark"])
        rect(c, 10, 10, 44, 70, glass)
        for y in range(10, 80, 6):
            rect(c, 12, y, 40, 1, tuple(min(255, v + 25) for v in glass))
        rect(c, 4, 84, 56, 12, PAL["metal"])
        rect(c, 26, 86, 12, 4, PAL["cyan"])
        outline(c)
        props[f"prop_capsule_{who}"] = c
    t = blank(40, 48)  # terminal 1.25x1.5
    rect(t, 2, 0, 36, 48, PAL["metal_dark"])
    rect(t, 6, 4, 28, 20, (20, 50, 70))
    for y in range(7, 22, 4):
        rect(t, 9, y, rng.randint(8, 20), 1, PAL["cyan"])
    rect(t, 6, 30, 28, 4, PAL["metal"])
    rect(t, 10, 38, 4, 4, PAL["red"]); rect(t, 18, 38, 4, 4, PAL["green"])
    outline(t)
    props["prop_terminal"] = t
    pan = blank(32, 48)  # panel eléctrico 1x1.5
    rect(pan, 2, 0, 28, 48, PAL["metal_dark"])
    rect(pan, 6, 6, 20, 12, (30, 60, 90))
    for i in range(3):
        rect(pan, 7 + i * 7, 24, 4, 4, (PAL["red"], PAL["hazard"], PAL["cyan"])[i])
    rect(pan, 8, 34, 16, 2, PAL["hazard"])
    outline(pan)
    props["prop_panel"] = pan
    lev = blank(16, 40)  # palanca 0.5x1.25
    rect(lev, 2, 30, 12, 10, PAL["metal"])
    rect(lev, 7, 6, 3, 26, PAL["metal_light"])
    rect(lev, 4, 2, 9, 6, PAL["red"])
    outline(lev)
    props["prop_lever"] = lev
    gen = blank(48, 96)  # generador 1.5x3
    rect(gen, 2, 8, 44, 88, (85, 80, 70))
    for y in range(16, 90, 8):
        rect(gen, 6, y, 36, 2, (60, 56, 48))
    rect(gen, 14, 2, 20, 8, PAL["metal"])
    rect(gen, 18, 40, 12, 6, PAL["hazard"])
    outline(gen)
    props["prop_generator"] = gen
    bed = blank(64, 26)  # camilla 2x0.8
    rect(bed, 2, 4, 60, 6, (170, 180, 185))
    rect(bed, 6, 10, 3, 14, PAL["metal_light"]); rect(bed, 54, 10, 3, 14, PAL["metal_light"])
    outline(bed)
    props["prop_stretcher"] = bed
    cab = blank(40, 80)  # armario 1.25x2.5
    rect(cab, 2, 0, 36, 80, (120, 135, 140))
    rect(cab, 19, 2, 2, 76, (80, 90, 95))
    rect(cab, 14, 36, 3, 6, PAL["metal_dark"]); rect(cab, 23, 36, 3, 6, PAL["metal_dark"])
    outline(cab)
    props["prop_cabinet"] = cab
    crate = blank(32, 24)  # cajas 1x0.75
    rect(crate, 1, 1, 30, 22, (95, 85, 65))
    rect(crate, 1, 11, 30, 2, (70, 62, 48))
    outline(crate)
    props["prop_crate"] = crate
    car = blank(72, 29)  # vehículo 2.25x0.9
    rect(car, 2, 10, 68, 14, (90, 66, 54))
    rect(car, 16, 2, 34, 10, (70, 52, 44))
    rect(car, 20, 4, 12, 6, (40, 46, 52)); rect(car, 35, 4, 12, 6, (40, 46, 52))
    for wx in (12, 52):
        rect(car, wx, 22, 8, 7, (25, 25, 28))
    outline(car)
    props["prop_car_wreck"] = car
    for k, v in props.items():
        save(v, f"Environment/Props/{k}.png")
    return list(props)


def build_backgrounds():
    # Fondo lejano del búnker (tileable horizontal): siluetas de tanques, tuberías y vigas.
    w, h = 192, 160
    bg = blank(w, h)
    col = (30, 31, 37)
    for x in range(0, w, 48):
        rect(bg, x + 6, 40, 24, 120, col)
        rect(bg, x + 2, 34, 32, 8, (34, 35, 42))
    rect(bg, 0, 20, w, 6, (34, 35, 42))
    rect(bg, 0, 90, w, 4, (36, 37, 44))
    for x in range(0, w, 12):
        rect(bg, x, 26, 2, 64, (28, 29, 34))
    save(bg, "Environment/Backgrounds/bg_bunker_far.png")
    # Cielo y ciudad (exterior).
    sky = blank(64, 192)
    for y in range(192):
        k = y / 191
        c = tuple(int(a + (b - a) * k) for a, b in zip((96, 100, 108), (150, 152, 156)))
        sky[y, :] = (*c, 255)
    save(sky, "Environment/Backgrounds/bg_sky.png")
    city = blank(320, 192)
    x = 0
    while x < 320:
        bw, bh = rng.randint(28, 52), rng.randint(70, 180)
        shade = rng.randint(58, 80)
        rect(city, x, 192 - bh, bw, bh, (shade, shade + 2, shade + 6))
        for wy in range(192 - bh + 6, 188, 10):
            for wx in range(x + 4, x + bw - 4, 8):
                if rng.random() < 0.7:
                    rect(city, wx, wy, 4, 5, (35, 36, 40))
        # parte superior derrumbada
        for i in range(rng.randint(2, 5)):
            cx = x + rng.randint(0, bw - 6)
            city[192 - bh:192 - bh + rng.randint(6, 24), cx:cx + rng.randint(4, 10)] = 0
        x += bw + rng.randint(4, 14)
    save(city, "Environment/Backgrounds/bg_city_ruins.png")


def build_vfx():
    fx = {}
    # Chispas (4 fotogramas 8x8).
    s = blank(32, 8)
    for i in range(4):
        cx, cy = i * 8 + 4, 4
        r = 3 - (i if i < 3 else 2)
        draw_px(s, [(cx, cy)], (255, 255, 220, 255))
        for a in range(0, 360, 90):
            draw_px(s, [(cx + int(round(r * math.cos(math.radians(a + i * 20)))), cy + int(round(r * math.sin(math.radians(a + i * 20)))))],
                    (255, 200, 80, 255))
    fx["vfx_spark"] = s
    d = blank(64, 16)  # polvo
    for i in range(4):
        rr = 3 + i * 1.5
        for y in range(16):
            for x in range(16):
                if (x - 8) ** 2 + (y - 8) ** 2 <= rr * rr and rng.random() < 0.8 - i * 0.15:
                    d[y, i * 16 + x] = (150, 140, 125, 200 - i * 40)
    fx["vfx_dust"] = d
    st = blank(64, 16)  # vapor
    for i in range(4):
        rr = 4 + i * 1.3
        for y in range(16):
            for x in range(16):
                if (x - 8) ** 2 + (y - 9 + i) ** 2 <= rr * rr and rng.random() < 0.85:
                    st[y, i * 16 + x] = (225, 230, 235, 190 - i * 35)
    fx["vfx_steam"] = st
    db = blank(16, 4)  # escombros
    for i in range(4):
        rect(db, i * 4, 0, 3, 3, (110 - i * 10, 95 - i * 8, 80 - i * 6))
    fx["vfx_debris"] = db
    pl = blank(12, 6)  # proyectil de plasma con estela
    rect(pl, 0, 2, 6, 2, (40, 120, 200))
    rect(pl, 5, 2, 5, 2, (103, 239, 246))
    rect(pl, 9, 1, 3, 4, (236, 247, 248))
    fx["vfx_plasma_bolt"] = pl
    mf = blank(36, 12)  # fogonazo 3x12
    for i in range(3):
        muzzle_flash(mf, i * 12 + 1, 6, 6 - i * 2)
    fx["vfx_muzzle"] = mf
    im = blank(36, 12)  # impacto
    for i in range(3):
        cx = i * 12 + 6
        for a in range(0, 360, 45):
            rr = 2 + i * 2
            draw_px(im, [(cx + int(rr * math.cos(math.radians(a))), 6 + int(rr * math.sin(math.radians(a))))],
                    (103, 239, 246, 255) if i < 2 else (156, 175, 188, 255))
    fx["vfx_impact"] = im
    sl = blank(128, 32)  # filo de la katana (4 fotogramas)
    for i in range(4):
        slash_arc(sl, i * 32 + 6, 18, 14, 80 - i * 25, -10 - i * 15, thick=3 - (i // 2))
    fx["vfx_slash"] = sl
    for k, v in fx.items():
        save(v, f"VFX/{k}.png")
    return list(fx)


def build_ui():
    frame = blank(16, 16)
    rect(frame, 0, 0, 16, 16, (20, 22, 28))
    rect(frame, 1, 1, 14, 14, (8, 10, 14))
    frame[0, :] = (*PAL["metal_light"], 255)
    frame[:, 0] = (*PAL["metal_light"], 255)
    frame[15, :] = (*PAL["metal_dark"], 255)
    frame[:, 15] = (*PAL["metal_dark"], 255)
    save(frame, "UI/ui_frame.png")
    bar = blank(8, 8)
    rect(bar, 0, 0, 8, 8, (255, 255, 255))
    rect(bar, 0, 0, 8, 2, (255, 255, 255))
    bar[6:, :, :3] = 200
    save(bar, "UI/ui_bar_fill.png")


def main():
    frames, events = {}, {}
    f, e = build_player("Alex", "Characters/Alex/References/alex_reference.png", True)
    frames.update(f); events.update(e)
    f, e = build_player("Eva", "Characters/Eva/References/eva_reference.png", False)
    frames.update(f); events.update(e)
    f, e = build_enemy("MutatedRat", "rat", "Enemies/MutatedRat/References/rat_reference.png", 48, 32, "Run", 4)
    frames.update(f); events.update(e)
    f, e = build_enemy("GiantCockroach", "roach", "Enemies/GiantCockroach/References/roach_reference.png", 64, 40, "Walk", 6)
    frames.update(f); events.update(e)
    tiles = build_tiles()
    props = build_props()
    build_backgrounds()
    fx = build_vfx()
    build_ui()
    manifest = {"frames": frames, "events": events, "tiles": tiles, "props": props, "vfx": fx}
    with open(os.path.join(ART, "art_manifest.json"), "w", encoding="utf-8") as fh:
        json.dump(manifest, fh, indent=2)
    print(f"{len(frames)} animaciones, {len(tiles)} tiles, {len(props)} props, {len(fx)} vfx")


if __name__ == "__main__":
    # La animación v2 (más fotogramas) está en anim_v2.py; main() de este archivo es la versión anterior.
    import importlib.util as _u
    _s = _u.spec_from_file_location("ld_anim_v2", os.path.join(os.path.dirname(os.path.abspath(__file__)), "anim_v2.py"))
    _m = _u.module_from_spec(_s)
    _s.loader.exec_module(_m)
    _m.main()
