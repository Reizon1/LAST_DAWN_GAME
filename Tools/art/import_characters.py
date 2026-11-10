"""
Integra las animaciones definitivas de Alex y Eva (zip «Personajes e Animaciones») en el pipeline de arte.

Qué hace:
1. Recupera los píxeles nativos de cada hoja. El arte original es pixel art de 32x40 px por fotograma, pero varias
   hojas llegan ampliadas a escalas no enteras (x3,5 - x12) y algo suavizadas. Para cada hoja se estima la escala de
   la rejilla de píxeles (coherencia de fase de los bordes de color) y, para cada celda, la fase; después se toma el
   color del centro de cada bloque. Las hojas de 32x40 se cortan directamente.
2. Usa solo la mitad superior de las hojas que traen las dos orientaciones (mirando a la derecha); el juego voltea
   el sprite con flipX.
3. Limpia ruido (motas sueltas y la barra negra que se cuela en algunas celdas) y binariza el alfa.
4. Coloca cada fotograma en un lienzo de 96x64 px: pies (fila más baja con píxeles) en el borde inferior y el cuerpo
   centrado con un ancla común por hoja de origen, para que el movimiento del dibujo se conserve.
5. Escribe una hoja horizontal por clip en Assets/Art/Characters/<Nombre>/Sheets/<clip>.png con los nombres que ya
   usan los Animator Controllers, y actualiza fotogramas, fps y eventos en Assets/Art/art_manifest.json.
   Después, en Unity: «Last Dawn/Arte/Importar todas las hojas» (o reconstruir el nivel).

La tabla CLIPS indica qué fotogramas de qué hoja forman cada clip: es lo que hay que tocar para ajustar una animación.

Uso: python -I Tools/art/import_characters.py [carpeta con los PNG del zip]
(por defecto Tools/art/source/personajes, donde se guardan los originales del zip sin modificar)
"""
import json
import os
import sys

import numpy as np
from PIL import Image

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
ART = os.path.join(ROOT, "Assets", "Art")
MANIFEST = os.path.join(ART, "art_manifest.json")

# Lienzo de cada fotograma en Unity (ancho x alto). Ancho de 96 px para que quepa la katana extendida.
CANVAS_W, CANVAS_H = 96, 64
NATIVE_H = 40  # alto del personaje en el arte original

# Hojas de origen: nombre -> (archivo, columnas, filas totales, filas usadas, escala aproximada o None si ya es nativa)
SOURCES = {
    "alex_walk_src": ("sidescrolling_2d_animation_sheet (1)walk.png", 16, 1, 1, None),
    "alex_attack_src": ("sidescrolling_2d_animation_sheet (2)disparo attack.png", 16, 1, 1, None),
    "alex_hurt_src": ("sidescrolling_2d_animation_sheet (3)Muerte y dano.png", 16, 1, 1, None),
    "alex_idle_src": ("sidescrolling_2d_animation_sheeti__est de idle.png", 8, 1, 1, None),
    "alex_jump_src": ("spritecanvas-jump-73dbb408.png", 8, 14, 7, 4.03),
    "alex_crouch_src": ("spritecanvas-48e3cc49-89b7-4b1c-8e29-222b64f1b181-fb58ea57.png", 8, 14, 7, 6.4),
    "eva_idle_src": ("spritecanvas-idle-c101c95b.png", 6, 12, 6, 6.1),
    "eva_walk_src": ("spritecanvas-walk-a671ca28.png", 6, 12, 6, 6.14),
    "eva_attack_src": ("spritecanvas-attack-ad076762.png", 8, 14, 7, 3.78),
    "eva_jump_src": ("spritecanvas-jump-51197621.png", 6, 12, 6, 4.2),
    "eva_crouch_src": ("sprite_agacharse_x12_384x480.png", 6, 7, 7, 12.0),
    "eva_death_src": ("sprite_muerte_256x224.png", 6, 6, 6, 3.52),
}

# Hojas en las que las motas sueltas son ruido (en el ataque de Eva son chispas y se conservan).
KEEP_SPARKS = {"eva_attack_src", "alex_attack_src"}


def rng(a, b, step=1):
    """Fotogramas de a a b, ambos incluidos."""
    return list(range(a, b + 1, step))


# Clip -> (hoja, fotogramas, fps, eventos {fotograma: función}). Fps y eventos se copian al manifiesto.
CLIPS = {
    # ---------- Alex: pistola de plasma ----------
    "alex_idle": ("alex_idle_src", rng(0, 7), 8, {}),
    "alex_walk": ("alex_walk_src", rng(0, 15), 14, "footsteps"),
    "alex_run": ("alex_walk_src", rng(0, 15), 22, "footsteps"),  # sin hoja de carrera: la caminata más rápida
    "alex_jump": ("alex_jump_src", rng(27, 31), 14, {}),
    "alex_fall": ("alex_jump_src", rng(36, 39), 10, {}),
    "alex_land": ("alex_jump_src", [41, 42, 43, 45, 46], 18, {0: "OnLand"}),
    "alex_crouch_start": ("alex_crouch_src", rng(9, 15), 20, {}),
    "alex_crouch": ("alex_crouch_src", rng(16, 39), 10, {}),
    "alex_crouch_end": ("alex_crouch_src", rng(41, 45), 20, {}),
    # Caminar agachado: no viene en el arte; se genera desde la postura agachada (ver crouch_walk).
    "alex_crouch_walk": ("crouchwalk:alex_crouch_src:24", None, 14, "footsteps"),
    "alex_damage": ("alex_hurt_src", [2, 3, 4, 3], 14, {}),
    "alex_death": ("alex_hurt_src", rng(2, 15), 10, {}),
    "alex_interact_start": ("alex_crouch_src", rng(9, 15), 18, {}),
    "alex_interact_loop": ("alex_crouch_src", rng(16, 27), 10, {}),
    "alex_interact_end": ("alex_crouch_src", rng(41, 45), 18, {}),
    # Disparo (revisión nov. 2026): levanta el arma (2-3, 0,1 s = PlasmaPistolConfig.raiseTime) y después sale el
    # disparo; mientras sigue disparando mantiene el arma en alto (3) y cada disparo es el fogonazo 4-7, que vuelve
    # a la postura de apuntado. Al dejar de disparar baja el arma (13-15).
    "alex_aim_pistol": ("alex_attack_src", [2, 3], 20, {}),
    "alex_aim_hold": ("alex_attack_src", [3], 8, {}),
    "alex_shoot_pistol": ("alex_attack_src", [4, 5, 6, 7], 20, {0: "OnShootFrame"}),
    "alex_shoot_recovery": ("alex_attack_src", [13, 14, 15], 14, {}),
    # En movimiento: torso de apuntado o de disparo sobre las piernas de la caminata.
    "alex_aim_walk": ("composite:alex_attack_src:alex_walk_src", [(3, l) for l in rng(0, 15)], 14, "footsteps"),
    "alex_aim_run": ("composite:alex_attack_src:alex_walk_src", [(3, l) for l in rng(0, 15)], 22, "footsteps"),
    "alex_shoot_walk": ("composite:alex_attack_src:alex_walk_src", list(zip([4, 5, 6, 7], rng(0, 6, 2))), 16, {0: "OnShootFrame"}),
    "alex_shoot_run": ("composite:alex_attack_src:alex_walk_src", list(zip([4, 5, 6, 7], rng(0, 6, 2))), 22, {0: "OnShootFrame"}),
    "alex_shoot_jump": ("alex_jump_src", rng(31, 34), 16, {0: "OnShootFrame"}),
    "alex_shoot_crouch": ("alex_crouch_src", [20, 22, 24], 16, {0: "OnShootFrame"}),
    # ---------- Eva: katana ----------
    "eva_idle": ("eva_idle_src", rng(0, 34), 12, {}),
    "eva_walk": ("eva_walk_src", rng(4, 33), 20, "footsteps"),
    "eva_run": ("eva_walk_src", rng(4, 33), 28, "footsteps"),  # sin hoja de carrera: la caminata más rápida
    "eva_jump": ("eva_jump_src", rng(10, 13), 14, {}),
    "eva_fall": ("eva_jump_src", rng(15, 18), 10, {}),
    "eva_land": ("eva_jump_src", [19, 20, 22, 23], 16, {0: "OnLand"}),
    "eva_crouch_start": ("eva_crouch_src", rng(2, 9), 20, {}),
    "eva_crouch": ("eva_crouch_src", rng(10, 34), 10, {}),
    "eva_crouch_end": ("eva_crouch_src", rng(35, 40), 20, {}),
    "eva_crouch_walk": ("crouchwalk:eva_crouch_src:20", None, 14, "footsteps"),
    "eva_damage": ("eva_death_src", [5, 7, 9, 7], 14, {}),
    "eva_death": ("eva_death_src", [9, 11, 12, 13, 14, 16, 18, 20, 21, 22, 23, 24], 10, {}),
    "eva_interact_start": ("eva_crouch_src", rng(2, 9), 18, {}),
    "eva_interact_loop": ("eva_crouch_src", rng(10, 21), 10, {}),
    "eva_interact_end": ("eva_crouch_src", rng(35, 40), 18, {}),
    # Tajo horizontal (revisión nov. 2026): katana en alto (22), atrás (23), hacia delante (24) y extendida (30).
    # Se evitan los fotogramas 25-29: sus chispas tapan media hoja y parecía que chocaba contra algo (el efecto
    # del filo ya lo pone el juego). Impacto en el fotograma 3 a 37,5 fps = 0,08 s = KatanaConfig.windup; la
    # animación empieza al empezar el tajo (KatanaAttack.SlashStarted). Duración 0,27 s ≈ anticipación + recuperación.
    "eva_horizontal_slash": ("eva_attack_src", [22, 23, 24] + rng(30, 36), 37.5, {3: "OnSlashFrame"}),
    "eva_air_slash": ("eva_attack_src", [22, 23, 24] + rng(30, 34), 37.5, {3: "OnSlashFrame"}),
    "eva_attack_recovery": ("eva_attack_src", rng(44, 49), 16, {}),
}

# Fila (desde arriba, en el fotograma nativo con los pies abajo) donde se corta el cuerpo para combinar el torso
# del disparo con las piernas de la caminata.
WAIST_FROM_BOTTOM = 15
FEET_ROWS = 6     # filas inferiores (pies) que se toman enteras de la caminata
LEGS_FRONT = 7    # columnas por delante del centro que aún son piernas o abrigo


# ------------------------------------------------------------------ recuperación de píxeles

def _prep(cell):
    c = cell.astype(float)
    c[c[:, :, 3] < 128] = 0
    return c


def _fit_axis(c, s0, span, steps=401):
    """Escala y fase de la rejilla en el eje x de `c`: la buena concentra los bordes de color en una sola fase."""
    edges = np.abs(np.diff(c, axis=1)).sum(axis=2) > 40
    pos = (np.nonzero(edges)[1] + 1).astype(float)
    if len(pos) < 10:
        return 0.0, s0, 0.0
    best = (0.0, s0, 0.0)
    for s in (np.linspace(s0 - span, s0 + span, steps) if span > 0 else [s0]):
        m = np.exp(2j * np.pi * pos / s).mean()
        if abs(m) > best[0]:
            best = (abs(m), s, (np.angle(m) / (2 * np.pi) * s) % s)
    return best


def _cells(img, cols, rows, use):
    h, w = img.shape[:2]
    ch, cw = h / rows, w / cols
    return [img[int(round(r * ch)):int(round((r + 1) * ch)), int(round(c * cw)):int(round((c + 1) * cw))]
            for r in range(use) for c in range(cols)]


def _sheet_scale(cells, s0):
    """Escala común de la hoja: mediana ponderada de las estimaciones más fiables de cada celda."""
    est = []
    for cell in cells:
        c = _prep(cell)
        if c[:, :, 3].max() == 0:
            continue
        est.append(_fit_axis(c, s0, s0 * 0.04)[:2])
        est.append(_fit_axis(c.transpose(1, 0, 2), s0, s0 * 0.04)[:2])
    est.sort(key=lambda x: -x[0])
    est = sorted(est[:max(4, len(est) // 3)], key=lambda x: x[1])
    w = np.cumsum([x[0] for x in est])
    return est[int(np.searchsorted(w, w[-1] / 2))][1]


def _sample(cell, s):
    c = _prep(cell)
    if c[:, :, 3].max() == 0:
        return None
    ox = _fit_axis(c, s, 0)[2]
    oy = _fit_axis(c.transpose(1, 0, 2), s, 0)[2]
    nx, ny = int(round(cell.shape[1] / s)), int(round(cell.shape[0] / s))
    xs = (ox + (np.arange(nx) + 0.5) * s).astype(int)
    ys = (oy + (np.arange(ny) + 0.5) * s).astype(int)
    out = np.zeros((ny, nx, 4), np.uint8)
    sub = cell[np.clip(ys, 0, cell.shape[0] - 1)][:, np.clip(xs, 0, cell.shape[1] - 1)]
    inside = (ys < cell.shape[0])[:, None] & (xs < cell.shape[1])[None, :]
    out[inside] = sub[inside]
    return out


def _components(mask):
    """Etiquetas de componentes conexas (8 vecinos) sin dependencias externas."""
    lab = np.zeros(mask.shape, int)
    n = 0
    for y, x in zip(*np.nonzero(mask)):
        if lab[y, x]:
            continue
        n += 1
        stack = [(y, x)]
        lab[y, x] = n
        while stack:
            cy, cx = stack.pop()
            for dy in (-1, 0, 1):
                for dx in (-1, 0, 1):
                    ny, nx = cy + dy, cx + dx
                    if 0 <= ny < mask.shape[0] and 0 <= nx < mask.shape[1] and mask[ny, nx] and not lab[ny, nx]:
                        lab[ny, nx] = n
                        stack.append((ny, nx))
    return lab, n


def _clean(fr, keep_sparks):
    """Alfa binario; quita motas y piezas sueltas que no forman parte del personaje (salvo chispas del ataque)."""
    fr = fr.copy()
    fr[:, :, 3] = np.where(fr[:, :, 3] >= 128, 255, 0)
    lab, n = _components(fr[:, :, 3] > 0)
    if n == 0:
        return fr
    sizes = np.bincount(lab.ravel())[1:]
    main = int(np.argmax(sizes)) + 1
    for k in range(1, n + 1):
        if k == main:
            continue
        ys, xs = np.nonzero(lab == k)
        thin_bar = (xs.max() - xs.min() <= 3) and (ys.max() - ys.min() >= fr.shape[0] * 0.6)
        if thin_bar or (not keep_sparks and sizes[k - 1] <= 6) or sizes[k - 1] <= 1:
            fr[lab == k] = 0
    fr[fr[:, :, 3] == 0] = 0
    return fr


def load_source(folder, key):
    name, cols, rows, use, s0 = SOURCES[key]
    img = np.array(Image.open(os.path.join(folder, name)).convert("RGBA"))
    cells = _cells(img, cols, rows, use)
    if s0 is None:
        frames = [c.copy() for c in cells]
    else:
        s = _sheet_scale(cells, s0)
        frames = [f for f in (_sample(c, s) for c in cells) if f is not None]
        print(f"  {key}: escala {s:.3f}, {len(frames)} fotogramas")
    return [_clean(f, key in KEEP_SPARKS) for f in frames]


# ------------------------------------------------------------------ montaje en el lienzo

def _bbox(fr):
    ys, xs = np.nonzero(fr[:, :, 3])
    return ys.min(), ys.max(), xs.min(), xs.max()


def anchor_x(fr):
    """Centro del cuerpo: centro de la cabeza (cuarto superior de la silueta) del primer fotograma de la hoja."""
    y0, y1, _, _ = _bbox(fr)
    ys, xs = np.nonzero(fr[y0:y0 + max(4, (y1 - y0) // 4), :, 3])
    return int(round(xs.mean()))


def place(fr, ax):
    """Pies en el borde inferior del lienzo y el ancla de la hoja en el centro horizontal."""
    _, y1, _, _ = _bbox(fr)
    canvas = np.zeros((CANVAS_H, CANVAS_W, 4), np.uint8)
    dy = CANVAS_H - 1 - y1
    dx = CANVAS_W // 2 - ax
    h, w = fr.shape[:2]
    for y in range(h):
        ty = y + dy
        if not 0 <= ty < CANVAS_H:
            continue
        for x in range(w):
            tx = x + dx
            if 0 <= tx < CANVAS_W and fr[y, x, 3]:
                canvas[ty, tx] = fr[y, x]
    lost = int((fr[:, :, 3] > 0).sum() - (canvas[:, :, 3] > 0).sum())
    if lost:
        print(f"    aviso: {lost} px fuera del lienzo")
    return canvas


def composite(top, legs):
    """Torso de `top` sobre las piernas de `legs` (ambos ya en el lienzo, con los pies alineados).
    En la caminata Alex lleva la pistola baja, delante del cuerpo: por encima de los pies (FEET_ROWS) solo se toma
    de `legs` lo que queda detrás de LEGS_FRONT, para que no aparezca una segunda pistola."""
    cut = CANVAS_H - WAIST_FROM_BOTTOM
    out = np.zeros_like(legs)
    out[cut:] = legs[cut:]
    out[cut:CANVAS_H - FEET_ROWS, CANVAS_W // 2 + LEGS_FRONT + 1:] = 0
    mask = top[:cut, :, 3] > 0
    out[:cut][mask] = top[:cut][mask]
    return out


# Caminar agachado: los dos pies del fotograma agachado (rectángulos en el lienzo de 96x64: x0, x1 incluidos, desde la
# fila y0 hasta abajo) se mueven en un ciclo de 8 pasos. El pie apoyado retrocede y el que avanza se levanta 1 px;
# el cuerpo baja 1 px cuando los pies se cruzan. light_stays: los píxeles claros (la katana de Eva) no se mueven.
CROUCH_FEET = {
    "alex_crouch_src": {"back": (29, 43, 60), "front": (45, 51, 60), "light_stays": False},
    "eva_crouch_src": {"back": (39, 47, 60), "front": (49, 54, 60), "light_stays": True},
}
FRONT_X = [2, 1, 0, -1, -2, -1, 0, 1]
FRONT_UP = [0, 0, 0, 0, 0, 1, 1, 1]
BACK_X = FRONT_X[4:] + FRONT_X[:4]
BACK_UP = FRONT_UP[4:] + FRONT_UP[:4]
BOB = [0, 0, 1, 0, 0, 0, 1, 0]


def crouch_walk(frame, key):
    cfg = CROUCH_FEET[key]
    alpha = frame[:, :, 3] > 0
    rgb = frame[:, :, :3].astype(int)
    light = (rgb.mean(axis=2) > 120) & (rgb.max(axis=2) - rgb.min(axis=2) < 40)

    def mask(rect):
        x0, x1, y0 = rect
        m = np.zeros(alpha.shape, bool)
        m[y0:, x0:x1 + 1] = True
        m &= alpha
        if cfg["light_stays"]:
            m &= ~light
        return m

    back, front = mask(cfg["back"]), mask(cfg["front"])
    body = alpha & ~back & ~front
    out = []
    for t in range(len(FRONT_X)):
        canvas = np.zeros_like(frame)
        bob = BOB[t]
        ys, xs = np.nonzero(body)
        ty = np.minimum(ys + bob, CANVAS_H - 1)
        canvas[ty, xs] = frame[ys, xs]
        for m, dx, up in ((back, BACK_X[t], BACK_UP[t]), (front, FRONT_X[t], FRONT_UP[t])):
            ys, xs = np.nonzero(m)
            tx, ty = xs + dx, ys - up
            ok = (tx >= 0) & (tx < CANVAS_W) & (ty >= 0)
            canvas[ty[ok], tx[ok]] = frame[ys[ok], xs[ok]]
        out.append(canvas)
    return out


def footsteps(frames):
    """Fotogramas de apoyo: máximos de separación de los pies (anchura de las 3 filas inferiores)."""
    spans = []
    for f in frames:
        xs = np.nonzero(f[-3:, :, 3].any(axis=0))[0]
        spans.append(xs.max() - xs.min() if len(xs) else 0)
    n = len(spans)
    peaks = [i for i in range(n) if spans[i] >= spans[i - 1] and spans[i] > spans[(i + 1) % n]]
    peaks.sort(key=lambda i: -spans[i])
    return sorted(peaks[:2]) or [0]


def main():
    src = sys.argv[1] if len(sys.argv) > 1 else os.path.join(ROOT, "Tools", "art", "source", "personajes")
    print("Recuperando fotogramas nativos...")
    raw = {k: load_source(src, k) for k in SOURCES}
    placed = {k: [place(f, anchor_x(v[0])) for f in v] for k, v in raw.items()}

    with open(MANIFEST, encoding="utf-8") as fh:
        manifest = json.load(fh)
    for clip, (source, idx, fps, events) in CLIPS.items():
        if source.startswith("crouchwalk:"):
            _, key, base = source.split(":")
            frames = crouch_walk(placed[key][int(base)], key)
        elif source.startswith("composite:"):
            _, top_key, legs_key = source.split(":")
            frames = [composite(placed[top_key][t], placed[legs_key][l]) for t, l in idx]
        else:
            frames = [placed[source][i] for i in idx]
        if events == "footsteps":
            events = {i: "OnFootstep" for i in footsteps(frames)}
        sheet = np.concatenate(frames, axis=1)
        who = "Alex" if clip.startswith("alex") else "Eva"
        folder = os.path.join(ART, "Characters", who, "Sheets")
        os.makedirs(folder, exist_ok=True)
        Image.fromarray(sheet, "RGBA").save(os.path.join(folder, clip + ".png"))
        manifest["frames"][clip] = len(frames)
        manifest["fps"][clip] = fps
        if events:
            manifest["events"][clip] = [{"frame": int(f), "function": fn} for f, fn in sorted(events.items())]
        else:
            manifest["events"].pop(clip, None)
        print(f"  {clip}: {len(frames)} fotogramas a {fps} fps")
    with open(MANIFEST, "w", encoding="utf-8") as fh:
        json.dump(manifest, fh, indent=2, ensure_ascii=False)
    print("Hojas de personajes escritas; manifiesto actualizado.")


if __name__ == "__main__":
    main()
