"""
Last Dawn — personajes Hi-Bit (Alex y Eva) generados desde cero.

Cada fotograma se dibuja a partir de un esqueleto 2D:
- Piernas con cinemática inversa de dos huesos: el tobillo se coloca donde debe pisar y la rodilla se resuelve sola.
  En caminar y correr el pie apoyado retrocede exactamente a la velocidad del personaje en el juego (sin patinar).
- Talón y punta: el pie gira sobre el talón al apoyar y sobre la punta al despegar.
- Altura de cadera calculada desde las piernas: el balanceo vertical sale de la propia zancada.
- Coleta de Eva con física secundaria (verlet): retraso, rebote y viento al correr.
- Sombreado de pixel art por material (rampas de 4-5 tonos), contorno selectivo y líneas internas entre miembros.

Lienzo 64x64 (Personajes_Animaciones.md §8.4), personaje de ~56 px, pies en la última fila (pivote en los pies).
Salida: Assets/Art/Characters/<Alex|Eva>/Sheets/<clip>.png (tira horizontal) y art_manifest.json (fotogramas, fps, eventos).
Uso: python -I Tools/art/hibit_characters.py [--preview <carpeta>]
"""
import json
import math
import os
import sys

import numpy as np
from PIL import Image

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
ART = os.path.join(ROOT, "Assets", "Art")
W = H = 64
PPU = 32

# Velocidades del juego (PlayerMovementConfig) para que la zancada coincida con el desplazamiento.
WALK_SPEED_PX = 3.0 * PPU
RUN_SPEED_PX = 5.5 * PPU
# Boca de la pistola respecto a los pies (PlasmaPistolConfig.muzzleOffset / crouchMuzzleOffset).
MUZZLE = (0.75 * PPU, 1.05 * PPU)
MUZZLE_CROUCH = (0.75 * PPU, 0.45 * PPU)

# Proporciones (px).
THIGH, SHIN, ANKLE_H = 13.0, 12.5, 3.0
TORSO, NECK = 15.0, 2.0
UPPER_ARM, FOREARM = 10.0, 9.0
LEG_REACH = THIGH + SHIN - 0.05

# Centros de píxel en coordenadas de mundo (x = 0 en el centro del lienzo, y = 0 en el borde inferior).
_cols = np.arange(W) - W / 2 + 0.5
_rows = (H - 1 - np.arange(H)) + 0.5
X, Y = np.meshgrid(_cols, _rows)


# ------------------------------------------------------------------------------------------------ geometría
def rot(v, deg):
    a = math.radians(deg)
    c, s = math.cos(a), math.sin(a)
    return (v[0] * c - v[1] * s, v[0] * s + v[1] * c)


def add(a, b):
    return (a[0] + b[0], a[1] + b[1])


def sub(a, b):
    return (a[0] - b[0], a[1] - b[1])


def mul(a, k):
    return (a[0] * k, a[1] * k)


def down_dir(deg):
    """Dirección de un miembro: 0 = hacia abajo, 90 = hacia delante, 180 = hacia arriba."""
    a = math.radians(deg)
    return (math.sin(a), -math.cos(a))


def lerp(a, b, t):
    if isinstance(a, tuple):
        return tuple(lerp(x, y, t) for x, y in zip(a, b))
    if a is None or b is None:
        return b if t >= 0.5 else a
    return a + (b - a) * t


def ease(t):
    return 0.5 - 0.5 * math.cos(math.pi * max(0.0, min(1.0, t)))


def ease_out(t):
    return math.sin(max(0.0, min(1.0, t)) * math.pi / 2)


def ease_in(t):
    return 1 - math.cos(max(0.0, min(1.0, t)) * math.pi / 2)


def capsule(a, b, r0, r1=None):
    r1 = r0 if r1 is None else r1
    abx, aby = b[0] - a[0], b[1] - a[1]
    ll = abx * abx + aby * aby
    if ll < 1e-6:
        return (X - a[0]) ** 2 + (Y - a[1]) ** 2 <= r0 * r0
    t = np.clip(((X - a[0]) * abx + (Y - a[1]) * aby) / ll, 0, 1)
    d = np.hypot(X - a[0] - t * abx, Y - a[1] - t * aby)
    return d <= r0 + (r1 - r0) * t


def poly(points):
    inside = np.zeros(X.shape, bool)
    n = len(points)
    for i in range(n):
        x1, y1 = points[i]
        x2, y2 = points[(i + 1) % n]
        if y1 == y2:
            continue
        cond = (Y >= min(y1, y2)) & (Y < max(y1, y2))
        xi = x1 + (Y - y1) * (x2 - x1) / (y2 - y1)
        inside ^= cond & (X < xi)
    return inside


def ellipse(c, rx, ry, ang=0.0):
    dx, dy = X - c[0], Y - c[1]
    a = math.radians(-ang)
    u = dx * math.cos(a) - dy * math.sin(a)
    v = dx * math.sin(a) + dy * math.cos(a)
    return (u / rx) ** 2 + (v / ry) ** 2 <= 1.0


def local_poly(origin, ang, pts):
    return poly([add(origin, rot(p, ang)) for p in pts])


def ring_sector(c, r0, r1, a0, a1):
    """Sector de corona (para la estela del tajo). Ángulos en grados, sentido antihorario desde +x."""
    dx, dy = X - c[0], Y - c[1]
    r = np.hypot(dx, dy)
    ang = np.degrees(np.arctan2(dy, dx))
    lo, hi = min(a0, a1), max(a0, a1)
    span = hi - lo
    rel = np.mod(ang - lo, 360)
    m = (r >= r0) & (r <= r1) & (rel <= span)
    # Posición dentro del arco (0 = inicio a0, 1 = final a1) para el degradado de la estela.
    k = rel / max(span, 1e-3)
    if a0 > a1:
        k = 1 - k
    return m, k


def two_bone(root, target, l1, l2, bend):
    """IK de dos huesos. bend = +1 rodilla/codo hacia +x relativo a la recta raíz-objetivo."""
    d = sub(target, root)
    dist = math.hypot(*d)
    dist = max(1e-3, min(dist, l1 + l2 - 1e-3))
    a = math.atan2(d[1], d[0])
    cosb = (l1 * l1 + dist * dist - l2 * l2) / (2 * l1 * dist)
    b = math.acos(max(-1, min(1, cosb)))
    # Elegir el lado de flexión.
    a1 = a + b * bend
    mid = (root[0] + l1 * math.cos(a1), root[1] + l1 * math.sin(a1))
    end_dir = (math.cos(a), math.sin(a))
    end = (root[0] + end_dir[0] * dist, root[1] + end_dir[1] * dist)
    return mid, end


# ------------------------------------------------------------------------------------------------ materiales
class Mat:
    def __init__(self, ramp, outline=True, shiny=False):
        self.ramp = [tuple(c) for c in ramp]
        self.outline = outline
        self.shiny = shiny


def palette_alex():
    return {
        "skin": Mat([(66, 38, 34), (138, 88, 68), (186, 128, 98), (216, 164, 130)]),
        "hair": Mat([(20, 17, 18), (38, 31, 30), (58, 47, 42), (80, 66, 58)]),
        "top": Mat([(26, 30, 40), (46, 53, 68), (70, 80, 100), (98, 110, 134)]),
        "top2": Mat([(26, 30, 40), (38, 44, 58), (54, 62, 80), (70, 80, 100)]),
        "pants": Mat([(22, 22, 28), (38, 39, 47), (56, 58, 68), (76, 79, 90)]),
        "boots": Mat([(14, 14, 18), (26, 26, 32), (40, 40, 48), (58, 58, 68)]),
        "metal": Mat([(26, 30, 40), (78, 88, 104), (128, 138, 156), (182, 192, 208), (228, 234, 242)], shiny=True),
        "tech": Mat([(16, 52, 100), (34, 112, 196), (84, 184, 240), (196, 238, 255)], outline=False),
        "glove": Mat([(14, 14, 18), (30, 32, 40), (46, 50, 62), (66, 72, 88)]),
    }


def palette_eva():
    return {
        "skin": Mat([(62, 36, 32), (130, 82, 64), (178, 120, 92), (210, 156, 122)]),
        "hair": Mat([(16, 13, 14), (32, 25, 25), (52, 40, 38), (74, 58, 52)]),
        "top": Mat([(24, 32, 22), (44, 58, 38), (68, 84, 54), (96, 112, 74)]),
        "top2": Mat([(26, 28, 32), (46, 50, 56), (70, 74, 82), (98, 104, 114)]),
        "pants": Mat([(22, 26, 22), (38, 44, 38), (56, 64, 54), (76, 86, 72)]),
        "boots": Mat([(14, 14, 16), (26, 26, 30), (40, 40, 46), (58, 58, 66)]),
        "metal": Mat([(40, 44, 52), (112, 120, 132), (168, 176, 188), (218, 224, 232), (248, 250, 252)], outline=False, shiny=True),
        "tech": Mat([(66, 58, 42), (116, 104, 78), (166, 152, 114), (204, 192, 154)]),  # arena: correas y detalles
        "glove": Mat([(14, 14, 16), (28, 30, 32), (44, 48, 50), (64, 68, 70)]),
        "smear": Mat([(140, 148, 160), (190, 198, 208), (226, 232, 238), (250, 252, 255)], outline=False),
    }


# ------------------------------------------------------------------------------------------------ lienzo
def shift(m, dr, dc):
    out = np.zeros_like(m)
    h, w = m.shape
    rs, re = max(0, -dr), min(h, h - dr)
    cs, ce = max(0, -dc), min(w, w - dc)
    out[rs:re, cs:ce] = m[rs + dr:re + dr, cs + dc:ce + dc]
    return out


class Canvas:
    def __init__(self, pal):
        self.pal = pal
        self.mat = np.full((H, W), "", dtype=object)
        self.tone = np.zeros((H, W), int)
        self.group = np.full((H, W), -1, int)
        self.order = 0

    def draw(self, mask, mat, group, dark=0, flat=None, tone_map=None):
        if not mask.any():
            return
        m = self.pal[mat]
        # Distancia al borde hacia la luz (arriba-izquierda) y hacia la sombra (abajo-derecha).
        lit = ~shift(mask, -1, -1) | (~shift(mask, -1, 0) & ~shift(mask, 0, -1))
        sh1 = ~shift(mask, 1, 1) | (~shift(mask, 1, 0) & ~shift(mask, 0, 1))
        sh2 = ~shift(mask, 2, 2) | ~shift(mask, 2, 0)
        tone = np.full(mask.shape, 2)
        if flat is None:
            tone[sh2] = 2 if mask.sum() < 40 else 1
            tone[sh1] = 1
            tone[lit & ~sh1] = 3
            if m.shiny:
                tone[lit & ~shift(mask, -1, -1) & ~shift(mask, -2, -2)] = 4
        else:
            tone[:] = flat
        if tone_map is not None:
            tone = np.where(tone_map >= 0, tone_map, tone)
        tone = np.clip(tone - dark, 0, len(m.ramp) - 1)
        self.mat[mask] = mat
        self.tone[mask] = tone[mask]
        self.group[mask] = group

    def finish(self, outline_groups=True):
        filled = self.mat != ""
        img = np.zeros((H, W, 4), np.uint8)
        tone = self.tone.copy()
        # Contorno exterior: tono 0; en el lado iluminado, tono 1 (contorno coloreado).
        edge = filled & (~shift(filled, -1, 0) | ~shift(filled, 1, 0) | ~shift(filled, 0, -1) | ~shift(filled, 0, 1))
        lit_edge = filled & (~shift(filled, -1, 0) | ~shift(filled, 0, -1)) & shift(filled, 1, 0) & shift(filled, 0, 1)
        # Líneas internas entre grupos: el grupo de delante marca su borde sobre el de detrás.
        inner = np.zeros_like(filled)
        if outline_groups:
            g = self.group
            for dr, dc in ((-1, 0), (1, 0), (0, -1), (0, 1)):
                ng = shift(g + 2, dr, dc) - 2
                inner |= filled & (ng >= 0) & (ng < g)
        for r in range(H):
            for c in range(W):
                if not filled[r, c]:
                    continue
                m = self.pal[self.mat[r, c]]
                t = tone[r, c]
                if m.outline:
                    if edge[r, c]:
                        t = 1 if lit_edge[r, c] else 0
                    elif inner[r, c]:
                        t = min(t, 1) if t > 1 else 0
                img[r, c] = (*m.ramp[t], 255)
        return img


# ------------------------------------------------------------------------------------------------ esqueleto y dibujo
BASE_POSE = {
    "hip": (0.0, 27.0), "lean": 2.0, "head": 0.0,
    "ln": (4.0, ANKLE_H, 0.0), "lf": (-4.0, ANKLE_H, 0.0),       # tobillos (x, y, inclinación del pie)
    "an": (18.0, 30.0), "af": (-8.0, 20.0),                      # brazos (hombro, codo)
    "hn": None, "hf": None,                                      # IK de mano (opcional)
    "wpn": None,                                                 # ángulo absoluto del arma (opcional)
    "wrist": 0.0, "eyes": 1.0, "smear": None, "kneel": 0.0,
}


def P(**kw):
    p = dict(BASE_POSE)
    p.update(kw)
    return p


def blend(a, b, t):
    out = {}
    for k in set(a) | set(b):
        va, vb = a.get(k, BASE_POSE.get(k)), b.get(k, BASE_POSE.get(k))
        if k == "smear":
            out[k] = vb if t >= 0.5 else va
        elif va is None or vb is None:
            out[k] = vb if t >= 0.5 else va
        else:
            out[k] = lerp(va, vb, t)
    return out


def keys(frames, n, easing=ease):
    """Interpola una lista [(fotograma, pose)] en n fotogramas."""
    out = []
    for i in range(n):
        for j in range(len(frames) - 1):
            f0, p0 = frames[j]
            f1, p1 = frames[j + 1]
            if f0 <= i <= f1:
                out.append(blend(p0, p1, easing((i - f0) / max(1e-6, f1 - f0))))
                break
        else:
            out.append(dict(frames[-1][1]))
    return out


HEEL = (-2.6, -ANKLE_H)
TOE = (6.0, -ANKLE_H)


def foot_points(ankle, pitch):
    """Polígono de la bota en espacio de mundo. pitch > 0: punta arriba."""
    pts = [(-2.6, -3.0), (6.3, -3.0), (6.3, -1.5), (4.0, -0.4), (1.8, 0.6), (1.8, 3.2), (-2.4, 3.2), (-3.0, 0.4)]
    return [add(ankle, rot(p, pitch)) for p in pts]


def skeleton(p):
    s = {}
    hip = p["hip"]
    lean = p["lean"]
    up = rot((0, 1), -lean)
    s["hip"] = hip
    s["chest"] = add(hip, mul(up, TORSO))
    s["shoulder"] = add(hip, mul(up, TORSO - 2.5))
    s["neck"] = add(s["chest"], mul(up, NECK - 0.5))
    s["head_ang"] = -(lean * 0.55 + p["head"])
    s["up"] = up
    for side, sx in (("n", 0.8), ("f", -0.8)):
        hroot = add(hip, rot((sx, -1.0), -lean * 0.3))
        ax, ay, pitch = p["l" + side]
        knee, ankle = two_bone(hroot, (ax, ay), THIGH, SHIN, +1 if ax <= hroot[0] + 30 else -1)
        # Rodilla siempre hacia delante (+x): si la IK la deja atrás, se refleja.
        line = sub((ax, ay), hroot)
        cross = line[0] * (knee[1] - hroot[1]) - line[1] * (knee[0] - hroot[0])
        if cross < 0:
            knee, ankle = two_bone(hroot, (ax, ay), THIGH, SHIN, -1)
        s["hroot" + side] = hroot
        s["knee" + side] = knee
        s["ankle" + side] = ankle
        s["pitch" + side] = pitch
        sh = add(s["shoulder"], rot((0.6 if side == "n" else -1.0, 0.3 if side == "f" else 0.0), -lean))
        s["sh" + side] = sh
        target = p["h" + side]
        if target is not None:
            # Codo hacia abajo/atrás: flexión con el codo por debajo de la recta hombro-mano.
            elbow, hand = two_bone(sh, target, UPPER_ARM, FOREARM, -1)
            if elbow[1] > (sh[1] + hand[1]) / 2 + 0.5 and abs(hand[0] - sh[0]) > 3:
                elbow, hand = two_bone(sh, target, UPPER_ARM, FOREARM, +1)
        else:
            u, e = p["a" + side]
            elbow = add(sh, mul(down_dir(u), UPPER_ARM))
            hand = add(elbow, mul(down_dir(u + e), FOREARM))
        s["elbow" + side] = elbow
        s["hand" + side] = hand
        fd = sub(hand, elbow)
        s["fore_ang" + side] = math.degrees(math.atan2(fd[1], fd[0]))
    return s


def head_local(s, pt):
    return add(s["neck"], add(rot((0, 1.2), s["head_ang"]), rot(pt, s["head_ang"])))


def draw_leg(cv, s, side, dark, group):
    hroot, knee, ankle, pitch = s["hroot" + side], s["knee" + side], s["ankle" + side], s["pitch" + side]
    cv.draw(capsule(hroot, knee, 3.4, 2.9) | capsule(knee, ankle, 2.8, 2.1), "pants", group, dark)
    # Rodillera / pliegue de la rodilla.
    cv.draw(ellipse(knee, 1.6, 1.6), "pants", group, dark, flat=3 - dark)
    boot = poly(foot_points(ankle, pitch))
    cv.draw(boot | capsule(ankle, add(ankle, rot((0, 3.0), pitch)), 2.4), "boots", group, dark)
    sole = poly([add(ankle, rot(q, pitch)) for q in [(-2.6, -3.0), (6.3, -3.0), (6.3, -2.0), (-2.7, -2.0)]])
    cv.draw(sole & boot, "boots", group, dark, flat=0)


def draw_arm(cv, s, side, dark, group, sleeve="top", glove="glove", pad=False):
    sh, el, hd = s["sh" + side], s["elbow" + side], s["hand" + side]
    cv.draw(capsule(sh, el, 2.6, 2.2) | capsule(el, hd, 2.2, 1.8), sleeve, group, dark)
    if pad:
        cv.draw(ellipse(add(sh, (0, 0.6)), 3.3, 2.8, s["head_ang"]), "top2", group, dark)
    cv.draw(capsule(add(el, mul(sub(hd, el), 0.55)), hd, 2.1), glove, group, dark)
    cv.draw(ellipse(hd, 2.0, 2.0), glove, group, dark)


def draw_torso(cv, s, who, group):
    hip, chest, up = s["hip"], s["chest"], s["up"]
    lean_ang = math.degrees(math.atan2(up[0], up[1]))
    right = rot(up, -90)
    # Pelvis y pantalón.
    cv.draw(capsule(add(hip, mul(up, 0.5)), add(hip, mul(up, 2.5)), 4.3), "pants", group)
    # Torso: ancho de cadera 9 px, pecho 11 px.
    pts = [add(hip, add(mul(right, -4.2), mul(up, 1.5))), add(hip, add(mul(right, 4.0), mul(up, 1.5))),
           add(chest, add(mul(right, 4.6), mul(up, -2.0))), add(chest, add(mul(right, 3.0), mul(up, 0.6))),
           add(chest, add(mul(right, -3.4), mul(up, 0.6))), add(chest, add(mul(right, -5.0), mul(up, -2.5)))]
    body = poly(pts)
    cv.draw(body, "top", group)
    # Cinturón con hebilla y bolsa.
    belt = body & poly([add(hip, add(mul(right, -6), mul(up, 2.0))), add(hip, add(mul(right, 6), mul(up, 2.0))),
                        add(hip, add(mul(right, 6), mul(up, 4.0))), add(hip, add(mul(right, -6), mul(up, 4.0)))])
    cv.draw(belt, "boots" if who == "alex" else "tech", group, flat=1)
    cv.draw(ellipse(add(hip, add(mul(right, 3.2), mul(up, 3.0))), 0.9, 0.9), "metal", group, flat=3)
    pouch = poly([add(hip, add(mul(right, -4.6), mul(up, 0.4))), add(hip, add(mul(right, -1.6), mul(up, 0.4))),
                  add(hip, add(mul(right, -1.6), mul(up, 3.6))), add(hip, add(mul(right, -4.6), mul(up, 3.6)))])
    cv.draw(pouch, "boots" if who == "alex" else "tech", group)
    if who == "alex":
        # Chaqueta reforzada: panel del pecho y cremallera técnica con luz azul.
        cv.draw(body & poly([add(chest, add(mul(right, 0.5), mul(up, -2.0))), add(chest, add(mul(right, 4.6), mul(up, -2.0))),
                             add(chest, add(mul(right, 4.0), mul(up, -8.0))), add(chest, add(mul(right, 0.5), mul(up, -8.0)))]),
                "top2", group)
        cv.draw(capsule(add(chest, add(mul(right, 2.6), mul(up, -4.0))), add(chest, add(mul(right, 2.6), mul(up, -4.1))), 0.6),
                "tech", group, flat=2)
        # Cuello alto de la chaqueta.
        cv.draw(capsule(add(chest, mul(up, -0.4)), add(chest, add(mul(right, 1.5), mul(up, 0.6))), 2.1), "top", group)
    else:
        # Armadura ligera: placa pectoral y correa en diagonal (arena).
        plate = body & poly([add(chest, add(mul(right, -1.0), mul(up, -1.2))), add(chest, add(mul(right, 4.8), mul(up, -1.6))),
                             add(chest, add(mul(right, 4.4), mul(up, -9.0))), add(chest, add(mul(right, -1.0), mul(up, -9.0)))])
        cv.draw(plate, "top2", group)
        cv.draw(body & capsule(add(chest, add(mul(right, -3.5), mul(up, -0.5))), add(hip, add(mul(right, 3.5), mul(up, 4.5))), 0.7),
                "tech", group, flat=2)
        cv.draw(capsule(add(chest, mul(up, -0.4)), add(chest, add(mul(right, 1.2), mul(up, 0.4))), 1.9), "top2", group)


def draw_head(cv, s, who, group, eyes=1.0):
    hl = lambda pt: head_local(s, pt)
    ang = s["head_ang"]
    cv.draw(capsule(add(s["neck"], rot((0, -0.6), ang)), hl((0.3, 0.5)), 2.0), "skin", group)
    skull = ellipse(hl((0.0, 5.6)), 4.4 if who == "alex" else 4.1, 5.1, ang)
    face = local_poly(s["neck"], ang, [(0.5, 1.4), (4.2, 2.4), (4.9, 4.4), (5.6, 5.4), (4.6, 6.0), (4.4, 8.6), (0.5, 9.5)])
    head = skull | face
    cv.draw(head, "skin", group)
    if who == "alex":
        hair = head & (local_poly(s["neck"], ang, [(-6, 7.6), (2.5, 9.0), (4.8, 10.8), (4.8, 13.5), (-6, 13.5)]) |
                       local_poly(s["neck"], ang, [(-6, 1.0), (-1.2, 1.0), (-0.8, 8.0), (-6, 8.0)]))
        cv.draw(hair, "hair", group)
        # Barba corta.
        beard = head & local_poly(s["neck"], ang, [(-0.6, 1.0), (5.5, 1.5), (5.6, 4.4), (4.0, 4.0), (2.4, 4.6), (0.2, 5.2)])
        cv.draw(beard, "hair", group, flat=2)
        cv.draw(head & local_poly(s["neck"], ang, [(3.2, 3.5), (5.2, 3.5), (5.2, 3.9), (3.2, 3.9)]), "skin", group, flat=1)
        # Visor tecnológico sobre la frente.
        visor = local_poly(s["neck"], ang, [(-3.2, 9.4), (5.2, 9.0), (5.4, 10.9), (-3.2, 11.3)])
        cv.draw(visor, "metal", group)
        cv.draw(local_poly(s["neck"], ang, [(1.6, 9.5), (5.2, 9.3), (5.3, 10.6), (1.6, 10.8)]), "tech", group,
                tone_map=np.full((H, W), -1))
    else:
        hair = head & (local_poly(s["neck"], ang, [(-6, 8.0), (1.0, 9.6), (3.6, 10.0), (5.0, 9.0), (5.4, 11.2), (4.6, 13.5), (-6, 13.5)]) |
                       local_poly(s["neck"], ang, [(-6, 2.5), (-1.6, 2.5), (-1.0, 8.4), (-6, 8.4)]))
        cv.draw(hair, "hair", group)
        # Cicatriz en la mejilla.
        sc = hl((3.2, 4.2))
        cv.draw(capsule(sc, hl((3.9, 3.5)), 0.45), "skin", group, flat=3)
    # Ojo (cerrado = línea) y oreja.
    e = hl((3.3, 6.7))
    if eyes > 0.5:
        cv.draw(ellipse(e, 0.6, 0.75, ang), "hair", group, flat=0)
    else:
        cv.draw(capsule(add(e, rot((-0.6, 0), ang)), add(e, rot((0.6, 0), ang)), 0.35), "hair", group, flat=0)
    cv.draw(ellipse(hl((3.0, 7.8)), 0.9, 0.35, ang), "hair", group, flat=1)  # ceja
    cv.draw(ellipse(hl((-0.6, 5.6)), 0.9, 1.3, ang), "skin", group, flat=1)  # oreja


def draw_pistol(cv, s, group, ang):
    hd = s["handn"]
    o = add(hd, rot((-0.6, 0.6), ang))
    L = lambda pts: local_poly(o, ang, pts)
    cv.draw(L([(-0.4, -3.6), (1.6, -3.6), (2.4, 0.2), (0.0, 0.2)]), "glove", group)            # empuñadura
    cv.draw(L([(-1.6, 0.0), (7.0, 0.0), (7.0, 2.8), (-1.2, 3.2)]), "metal", group)             # cuerpo
    cv.draw(L([(7.0, 0.6), (9.4, 0.6), (9.4, 2.2), (7.0, 2.2)]), "metal", group)               # cañón
    cv.draw(L([(1.6, 1.0), (5.6, 1.0), (5.6, 2.0), (1.6, 2.0)]), "tech", group, flat=2)        # célula de plasma
    cv.draw(L([(8.6, 0.8), (9.4, 0.8), (9.4, 2.0), (8.6, 2.0)]), "tech", group, flat=3)        # boca
    cv.draw(ellipse(hd, 2.0, 2.0), "glove", group)                                            # mano sobre la empuñadura


def pistol_muzzle(hand, ang):
    o = add(hand, rot((-0.6, 0.6), ang))
    return add(o, rot((9.4, 1.4), ang))


def draw_katana(cv, s, group, ang, behind_hand=True):
    hd = s["handn"]
    L = lambda pts: local_poly(hd, ang, pts)
    cv.draw(capsule(add(hd, rot((-5.0, 0), ang)), add(hd, rot((0.6, 0), ang)), 1.0), "glove", group, flat=1)  # tsuka
    blade_pts = [(2.6, -0.9)] + [(2.6 + i * 2.4, -0.9 + 0.012 * (i * 2.4) ** 2) for i in range(1, 11)] + \
                [(28.2, 0.9 + 0.012 * 25.6 ** 2), (26.4, 1.0 + 0.012 * 24 ** 2)] + \
                [(2.6 + i * 2.4, 0.9 + 0.012 * (i * 2.4) ** 2) for i in range(10, 0, -1)] + [(2.6, 0.9)]
    blade = L(blade_pts)
    # Filo claro en el borde inferior y grabado discreto.
    edge = blade & ~shift(blade, 1, 0)
    tm = np.full((H, W), -1)
    tm[blade] = 2
    tm[edge] = 4
    tm[blade & ~shift(blade, -1, 0)] = 1
    cv.draw(blade, "metal", group, tone_map=tm)
    cv.draw(ellipse(add(hd, rot((1.8, 0), ang)), 0.9, 1.9, ang), "top2", group, flat=1)  # tsuba
    cv.draw(ellipse(hd, 2.0, 2.0), "glove", group)


def draw_ponytail(cv, chain, group):
    m = np.zeros((H, W), bool)
    n = len(chain)
    for i in range(n - 1):
        r0 = 2.3 - 1.2 * i / (n - 1)
        r1 = 2.3 - 1.2 * (i + 1) / (n - 1)
        m |= capsule(chain[i], chain[i + 1], r0, r1)
    cv.draw(m, "hair", group)


def draw_smear(cv, smear, group):
    c, r0, r1, a0, a1 = smear
    m, k = ring_sector(c, r0, r1, a0, a1)
    if not m.any():
        return
    # Estela: más clara y gruesa al final (donde está la hoja), se deshace con trama al principio.
    rr = np.hypot(X - c[0], Y - c[1])
    width = (r1 - r0)
    thick = rr >= r1 - width * np.clip(k * 1.2, 0.15, 1.0)
    dither = (k < 0.35) & (((np.arange(W)[None, :] + np.arange(H)[:, None]) % 2) == 0)
    mask = m & thick & ~dither
    tm = np.full((H, W), -1)
    tm[mask] = np.where(k[mask] > 0.6, 3, np.where(k[mask] > 0.3, 2, 1))
    tm[mask & (rr >= r1 - 1.2)] = 3
    cv.draw(mask, "smear", group, tone_map=tm)


GROUPS = {"farleg": 0, "fararm": 1, "hair": 2, "torso": 3, "nearleg": 4, "head": 5, "smear": 6, "weapon": 7, "neararm": 8}


def render(pose, who, pal, chain=None):
    s = skeleton(pose)
    cv = Canvas(pal)
    draw_leg(cv, s, "f", 1, GROUPS["farleg"])
    draw_arm(cv, s, "f", 1, GROUPS["fararm"], pad=(who == "eva"))
    if chain is not None:
        draw_ponytail(cv, chain, GROUPS["hair"])
    draw_torso(cv, s, who, GROUPS["torso"])
    draw_leg(cv, s, "n", 0, GROUPS["nearleg"])
    draw_head(cv, s, who, GROUPS["head"], pose.get("eyes", 1.0))
    if pose.get("smear"):
        draw_smear(cv, pose["smear"], GROUPS["smear"])
    if who == "alex":
        ang = pose["wpn"] if pose["wpn"] is not None else s["fore_angn"] + pose.get("wrist", 0.0)
        draw_arm(cv, s, "n", 0, GROUPS["neararm"])
        draw_pistol(cv, s, GROUPS["neararm"], ang)
    else:
        ang = pose["wpn"] if pose["wpn"] is not None else s["fore_angn"] + pose.get("wrist", 0.0)
        draw_katana(cv, s, GROUPS["weapon"], ang)
        draw_arm(cv, s, "n", 0, GROUPS["neararm"], pad=True)
        cv.draw(ellipse(s["handn"], 2.0, 2.0), "glove", GROUPS["neararm"])
    return cv.finish(), s


# ------------------------------------------------------------------------------------------------ coleta (física secundaria)
def ponytail_anchor(s):
    return head_local(s, (-3.6, 10.2))


def simulate_ponytail(skels, loop, wind=0.0, rest_dir=(-0.35, -1.0), segs=6, seg_len=2.1, warm=None):
    anchors = [ponytail_anchor(s) for s in skels]
    n = len(anchors)
    d = rest_dir
    norm = math.hypot(*d)
    d = (d[0] / norm, d[1] / norm)
    pts = [add(anchors[0], mul(d, seg_len * i)) for i in range(segs)]
    prev = list(pts)
    if warm is not None:
        pts, prev = [tuple(p) for p in warm[0]], [tuple(p) for p in warm[1]]
        delta = sub(anchors[0], pts[0])
        pts = [add(p, delta) for p in pts]
        prev = [add(p, delta) for p in prev]
    out = []
    passes = 4 if loop else 1
    for it in range(passes):
        for f in range(n):
            a = anchors[f]
            new = [a]
            for i in range(1, segs):
                vel = mul(sub(pts[i], prev[i]), 0.78)
                acc = (wind * -0.45 * (i / segs), -0.42)
                new.append(add(add(pts[i], vel), acc))
            prev = pts
            # Restricciones de longitud y rigidez hacia la dirección de reposo cerca de la raíz.
            for _ in range(4):
                new[0] = a
                for i in range(1, segs):
                    v = sub(new[i], new[i - 1])
                    L = math.hypot(*v) or 1e-6
                    new[i] = add(new[i - 1], mul(v, seg_len / L))
                    stiff = 0.22 * (1 - i / segs)
                    target = add(new[i - 1], mul(d, seg_len))
                    new[i] = lerp(new[i], target, stiff)
            pts = new
            if it == passes - 1:
                out.append(list(pts))
    return out, (pts, prev)


# ------------------------------------------------------------------------------------------------ marcha (caminar/correr)
def gait_feet(phase, cycle_px, stance, lift, center=1.0, run=False):
    """Posición del tobillo (x, y, pitch) de un pie en su fase [0,1). Apoyo: el pie retrocede a la velocidad del cuerpo."""
    A = cycle_px * stance  # excursión durante el apoyo = velocidad * tiempo de apoyo
    if phase < stance:
        k = phase / stance
        x = center + A / 2 - A * k
        # Apoyo de talón al inicio, pie plano, despegue sobre la punta al final.
        if k < 0.12:
            pitch = 14 * (1 - k / 0.12)
        elif k > 0.72:
            pitch = -34 * ((k - 0.72) / 0.28) ** 1.4
        else:
            pitch = 0.0
        if pitch > 0:  # pivote en el talón
            heel = (x + HEEL[0], 0.0)
            ankle = sub(heel, rot(HEEL, pitch))
        elif pitch < 0:  # pivote en la punta
            toe = (x + TOE[0], 0.0)
            ankle = sub(toe, rot(TOE, pitch))
        else:
            ankle = (x, ANKLE_H)
        return (ankle[0], ankle[1], pitch)
    k = (phase - stance) / (1 - stance)
    if run:
        # Talón hacia el glúteo al principio, rodilla hacia delante después.
        x = center - A / 2 + A * ease(k) - 7 * math.sin(math.pi * min(1, k * 1.6)) * (1 - k)
        y = ANKLE_H + 4 + lift * math.sin(math.pi * k) ** 0.8 + 6 * math.sin(math.pi * min(1, k * 1.8)) * (1 - k)
    else:
        x = center - A / 2 + A * ease(k)
        y = ANKLE_H + 1.0 + lift * math.sin(math.pi * k) ** 1.2
    pitch = -34 * (1 - k) ** 2 + 12 * k ** 2
    return (x, y, pitch)


def hip_height_for(feet, hip_x, lean, max_h, slack):
    """Altura de cadera máxima que permiten los pies apoyados (las piernas casi estiradas en el apoyo medio)."""
    h = max_h
    for (ax, ay, _) in feet:
        dx = ax - (hip_x + 0.0)
        if abs(dx) < LEG_REACH:
            h = min(h, ay + 1.0 + math.sqrt(LEG_REACH ** 2 - dx * dx) - slack)
    return h


def locomotion(n, run, upper, cycle_px):
    """Poses de caminar o correr. upper(t, phase_near) devuelve los ajustes del tren superior."""
    stance = 0.36 if run else 0.58
    lift = 9.0 if run else 4.0
    poses = []
    for i in range(n):
        t = i / n
        pn, pf = t, (t + 0.5) % 1
        fn = gait_feet(pn, cycle_px, stance, lift, center=2.0 if run else 1.5, run=run)
        ff = gait_feet(pf, cycle_px, stance, lift, center=2.0 if run else 1.5, run=run)
        lean = 13.0 if run else 4.0
        hip_x = 3.0 if run else 1.0
        planted = [f for f, ph in ((fn, pn), (ff, pf)) if ph < stance]
        if run:
            # Correr: compresión en el apoyo medio, punto alto en la fase de vuelo.
            if planted:
                ph = pn if pn < stance else pf
                hy = 25.2 - 2.2 * math.sin(math.pi * ph / stance)
            else:
                ph = ((pn - stance) if pn >= stance else (pf - stance)) / (0.5 - stance)
                hy = 25.2 + 1.6 * math.sin(math.pi * min(1, max(0, ph)))
            hy = min(hy, hip_height_for(planted, hip_x, lean, 30, 0.8)) if planted else hy
        else:
            hy = hip_height_for(planted, hip_x, lean, 27.6, 1.1)
        hy = round(hy * 2) / 2
        p = P(hip=(hip_x, hy), lean=lean, ln=fn, lf=ff)
        p.update(upper(t, pn))
        poses.append(p)
    # Suavizado de la altura de cadera para quitar escalones.
    hs = [p["hip"][1] for p in poses]
    for i, p in enumerate(poses):
        y = (hs[i - 1] + 2 * hs[i] + hs[(i + 1) % n]) / 4
        p["hip"] = (p["hip"][0], round(y))
    return poses


# ------------------------------------------------------------------------------------------------ clips
CROUCH = dict(hip=(-2.0, 12.0), lean=34.0, head=-22.0, ln=(7.0, ANKLE_H, 0.0), lf=(-9.0, 1.6, -62.0))
AIR_TUCK = dict(ln=(5.0, 13.0, -10.0), lf=(-4.0, 10.0, -30.0))


def idle_upper(who, k):
    if who == "alex":
        return dict(an=(14 + 2 * k, 34 + 3 * k), af=(-10 - 2 * k, 24), wrist=-50)
    return dict(an=(26 + 2 * k, 38 + 2 * k), af=(-12 - 2 * k, 28), wpn=-38 + 3 * k)


def clip_idle(who, n=16):
    out = []
    for i in range(n):
        b = math.sin(2 * math.pi * i / n)
        k = (b + 1) / 2
        p = P(hip=(0.0, 27.0 - round(0.5 + 0.5 * b * 1.0) * 0.0 - (1 if b < -0.35 else 0)), lean=2 + 1.2 * k,
              ln=(4.5, ANKLE_H, 0.0), lf=(-5.0, ANKLE_H, 0.0), head=-1.5 * k)
        p.update(idle_upper(who, k))
        out.append(p)
    return out


def walk_upper(who):
    def f(t, pn):
        sw = math.cos(2 * math.pi * pn)  # brazo cercano adelantado cuando la pierna lejana va delante
        if who == "alex":
            return dict(an=(10 - 18 * sw, 30 + 8 * max(0, -sw)), af=(-6 + 22 * sw, 22 + 10 * max(0, sw)), wrist=-45, head=-1)
        return dict(an=(22 - 10 * sw, 34), af=(-4 + 24 * sw, 24 + 12 * max(0, sw)), wpn=-38 - 6 * sw, head=-1)
    return f


def run_upper(who):
    def f(t, pn):
        sw = math.cos(2 * math.pi * pn)
        if who == "alex":
            return dict(an=(20 - 40 * sw, 70 + 20 * max(0, -sw)), af=(-10 + 48 * sw, 74 + 16 * max(0, sw)), wrist=-30, head=-6)
        return dict(an=(30 - 22 * sw, 50), af=(-10 + 50 * sw, 76 + 14 * max(0, sw)), wpn=-58 - 8 * sw, head=-6)
    return f


def clip_jump(who, n=6):
    up = dict(an=(150, 20), af=(120, 30)) if who == "alex" else dict(an=(120, 10), af=(140, 30))
    k0 = P(hip=(0.0, 24.0), lean=10, ln=(4.0, ANKLE_H + 2.5, -40.0), lf=(-3.0, ANKLE_H + 1.0, -30.0),
           an=(40, 30), af=(30, 30), head=-4)
    k1 = P(hip=(0.0, 28.5), lean=4, ln=(3.0, 6.0, -50.0), lf=(-4.0, 3.5, -55.0), **up)
    k2 = P(hip=(0.0, 29.0), lean=-2, **AIR_TUCK, **up)
    k2["an"] = (up["an"][0] - 20, up["an"][1] + 30)
    if who == "eva":
        k0["wpn"], k1["wpn"], k2["wpn"] = -60, 20, 10
    else:
        k0["wrist"] = k1["wrist"] = k2["wrist"] = -40
    return keys([(0, k0), (2, k1), (5, k2)], n)


def clip_fall(who, n=6):
    out = []
    for i in range(n):
        w = math.sin(2 * math.pi * i / n)
        p = P(hip=(0.0, 29.0), lean=-2 + w, ln=(5.0 + w, 4.0, 10.0), lf=(-3.0 - w, 7.0, -25.0),
              an=(125 + 10 * w, 25), af=(145 - 10 * w, 30), head=4)
        if who == "eva":
            p["wpn"] = 30 + 5 * w
        else:
            p["wrist"] = -50
        out.append(p)
    return out


def clip_land(who, n=6):
    base = idle_upper(who, 0.5)
    k0 = P(hip=(0.0, 19.0), lean=14, head=-8, ln=(6.0, ANKLE_H, 0.0), lf=(-6.0, ANKLE_H, 0.0), an=(60, 40), af=(50, 40))
    k1 = P(hip=(0.0, 17.0), lean=18, head=-10, ln=(6.0, ANKLE_H, 0.0), lf=(-6.0, ANKLE_H, 0.0), an=(55, 50), af=(45, 45))
    k3 = P(hip=(0.0, 27.5), lean=1, ln=(4.5, ANKLE_H, 0.0), lf=(-5.0, ANKLE_H, 0.0), **base)
    if who == "eva":
        k0["wpn"], k1["wpn"] = -20, -30
    else:
        k0["wrist"] = k1["wrist"] = -40
    return keys([(0, k0), (1, k1), (5, k3)], n, ease_out)


def clip_crouch(who, n=8):
    out = []
    for i in range(n):
        b = math.sin(2 * math.pi * i / n)
        p = P(**CROUCH)
        p["hip"] = (-2.0, 12.0 - (1 if b < -0.5 else 0))
        p["lean"] = 34 + b
        if who == "alex":
            p.update(an=(52, 40 + 2 * b), af=(30, 50), wrist=-30)
        else:
            p.update(an=(60, 30 + 2 * b), af=(30, 50), wpn=-8 + 3 * b)
        out.append(p)
    return out


def clip_damage(who, n=6):
    base = idle_upper(who, 0.5)
    k0 = P(hip=(-3.0, 25.0), lean=-16, head=14, ln=(4.0, ANKLE_H, 0.0), lf=(-6.0, ANKLE_H, 0.0), an=(70, 40), af=(110, 30))
    k1 = P(hip=(-4.0, 24.0), lean=-20, head=16, ln=(4.0, ANKLE_H, 10.0), lf=(-6.0, ANKLE_H, 0.0), an=(80, 50), af=(125, 30))
    k4 = P(hip=(0.0, 26.5), lean=4, ln=(4.5, ANKLE_H, 0.0), lf=(-5.0, ANKLE_H, 0.0), **base)
    for k in (k0, k1):
        if who == "eva":
            k["wpn"] = 10
        else:
            k["wrist"] = -60
        k["eyes"] = 0.0
    return keys([(0, k0), (1, k1), (5, k4)], n, ease_out)


def clip_death(who, n=14):
    a = P(hip=(-3.0, 25.0), lean=-18, head=16, ln=(4.0, ANKLE_H, 0.0), lf=(-6.0, ANKLE_H, 0.0), an=(80, 50), af=(120, 30), eyes=0.0)
    b = P(hip=(-2.0, 16.0), lean=10, head=-25, ln=(6.0, ANKLE_H, 0.0), lf=(-7.0, 1.6, -62.0), an=(10, 10), af=(5, 10), eyes=0.0)
    c = P(hip=(4.0, 7.0), lean=-60, head=-10, ln=(16.0, ANKLE_H, 0.0), lf=(10.0, ANKLE_H, 0.0), an=(160, 20), af=(170, 10), eyes=0.0)
    d = P(hip=(6.0, 4.0), lean=-86, head=-4, ln=(20.0, ANKLE_H, 30.0), lf=(16.0, 4.0, 0.0), an=(175, 0), af=(185, 0), eyes=0.0)
    e = P(hip=(6.0, 4.0), lean=-84, head=-6, ln=(22.0, ANKLE_H, 20.0), lf=(18.0, 4.0, 0.0), an=(172, 0), af=(182, 0), eyes=0.0)
    for k in (a, b, c, d, e):
        if who == "eva":
            k["wpn"] = {id(a): 20, id(b): -70, id(c): 150, id(d): 175, id(e): 176}[id(k)]
        else:
            k["wrist"] = -40
    return keys([(0, a), (3, b), (5, b), (8, c), (10, d), (11, e), (13, d)], n)


def clip_interact(who, part):
    reach = dict(hn=(14.0, 34.0), hf=(11.0, 31.0), lean=8, hip=(0.0, 26.5), ln=(5.0, ANKLE_H, 0.0), lf=(-5.0, ANKLE_H, 0.0))
    if who == "eva":
        reach["wpn"] = -80
    else:
        reach["wrist"] = 60
    idle = clip_idle(who, 16)[0]
    if part == "start":
        return keys([(0, idle), (3, P(**reach))], 4, ease_out)
    if part == "end":
        return keys([(0, P(**reach)), (3, idle)], 4, ease)
    out = []
    for i in range(8):
        w = math.sin(2 * math.pi * i / 8)
        p = P(**reach)
        p["hn"] = (14.0 + 0.5 * w, 34.0 + 1.5 * w)
        p["hf"] = (11.0 - 0.5 * w, 31.0 - 1.5 * w)
        p["hip"] = (0.0, 26.5 - (0.5 if w > 0.5 else 0))
        out.append(p)
    return out


# --- Alex: pistola
def aim_pose(base, muzzle, kick=0.0, back=0.0):
    """Coloca la mano para que la boca del arma quede en `muzzle` con el arma horizontal (más el retroceso)."""
    p = dict(base)
    ang = kick
    o_off = rot((-0.6, 0.6), ang)
    tip = add(o_off, rot((9.4, 1.4), ang))
    hand = sub(muzzle, tip)
    p["hn"] = (hand[0] - back, hand[1])
    p["wpn"] = ang
    return p


def clip_aim(n=4):
    idle = clip_idle("alex", 16)[0]
    aim = aim_pose(P(hip=(0.0, 27.0), lean=0, ln=(5.0, ANKLE_H, 0.0), lf=(-6.0, ANKLE_H, 0.0), af=(-14, 24)), MUZZLE)
    return keys([(0, idle), (3, aim)], n, ease_out)


RECOIL = [(0, 0.0, 0.0), (1, 16.0, 2.5), (2, 20.0, 3.0), (3, 12.0, 2.0), (4, 6.0, 1.0), (5, 2.0, 0.5), (6, 0.0, 0.0), (7, 0.0, 0.0)]


def clip_shoot(n=8):
    base = P(hip=(0.0, 27.0), lean=0, ln=(5.0, ANKLE_H, 0.0), lf=(-6.0, ANKLE_H, 0.0), af=(-14, 24))
    out = []
    for i in range(n):
        _, kick, back = RECOIL[i]
        p = aim_pose(base, MUZZLE, kick, back)
        p["lean"] = -2.5 * back / 3.0
        p["hip"] = (-0.5 * back, 27.0)
        p["head"] = 2 * back / 3
        out.append(p)
    return out


def clip_shoot_recovery(n=4):
    a = clip_shoot()[-1]
    return keys([(0, a), (3, clip_idle("alex", 16)[0])], n)


def recoil_overlay(poses, muzzle_fn, frames=8):
    out = []
    for i, p in enumerate(poses):
        _, kick, back = RECOIL[min(i, len(RECOIL) - 1)] if i < frames else (0, 0.0, 0.0)
        q = aim_pose(p, muzzle_fn(p), kick, back)
        out.append(q)
    return out


def clip_shoot_move(run, n=16):
    cycle = 80.0 if run else 44.0
    poses = locomotion(n, run, walk_upper("alex") if not run else run_upper("alex"), cycle)
    # Boca a la altura de la cadera según el balanceo (+ la del arma relativa a los pies).
    return recoil_overlay(poses, lambda p: (MUZZLE[0] + (4 if run else 1), MUZZLE[1] + (p["hip"][1] - 27.0)))


def clip_shoot_jump(n=6):
    base = dict(clip_fall("alex", 6)[0])
    base.update(AIR_TUCK)
    base["hip"] = (0.0, 28.0)
    out = []
    for i in range(n):
        _, kick, back = RECOIL[i]
        out.append(aim_pose(base, (MUZZLE[0], MUZZLE[1] + 1), kick, back))
    return out


def clip_shoot_crouch(n=6):
    base = P(**CROUCH)
    base["af"] = (30, 50)
    out = []
    for i in range(n):
        _, kick, back = RECOIL[i]
        p = aim_pose(base, MUZZLE_CROUCH, kick, back)
        p["lean"] = CROUCH["lean"] - back
        out.append(p)
    return out


# --- Eva: katana
def clip_slash(n=12):
    guard = P(hip=(0.0, 26.5), lean=6, ln=(6.0, ANKLE_H, 0.0), lf=(-6.0, ANKLE_H, 0.0), an=(26, 38), af=(-12, 28), wpn=-38)
    wind = P(hip=(-2.0, 25.0), lean=-8, head=4, ln=(6.0, ANKLE_H, 0.0), lf=(-7.0, ANKLE_H, 0.0),
             an=(150, 60), af=(-30, 30), wpn=120)
    wind2 = P(hip=(-2.5, 24.5), lean=-10, head=6, ln=(7.0, ANKLE_H, 0.0), lf=(-7.0, ANKLE_H, 0.0),
              an=(160, 70), af=(-35, 30), wpn=135)
    hit = P(hip=(3.0, 23.5), lean=18, head=-4, ln=(12.0, ANKLE_H, 0.0), lf=(-7.0, ANKLE_H, -20.0),
            an=(88, 4), af=(-40, 30), wpn=2)
    follow = P(hip=(3.5, 23.0), lean=22, head=-6, ln=(12.0, ANKLE_H, 0.0), lf=(-7.0, ANKLE_H, -24.0),
               an=(60, 0), af=(-30, 40), wpn=-42)
    settle = P(hip=(2.0, 24.0), lean=16, head=-3, ln=(12.0, ANKLE_H, 0.0), lf=(-7.0, ANKLE_H, -10.0),
               an=(46, 20), af=(-18, 34), wpn=-55)
    rec = P(hip=(1.0, 26.0), lean=7, ln=(8.0, ANKLE_H, 0.0), lf=(-6.0, ANKLE_H, 0.0), an=(28, 36), af=(-12, 28), wpn=-40)
    poses = keys([(0, wind), (1, wind2), (2, hit), (3, follow), (5, settle), (8, rec), (11, guard)], n)
    sh = (5.0, 39.0)
    poses[2]["smear"] = (sh, 13.0, 27.5, 120.0, 0.0)
    poses[3]["smear"] = (sh, 15.0, 27.0, 40.0, -45.0)
    poses[4]["smear"] = (sh, 17.0, 26.0, -10.0, -58.0)
    return poses


def clip_air_slash(n=9):
    air = dict(AIR_TUCK)
    wind = P(hip=(0.0, 29.0), lean=-10, head=4, an=(165, 50), af=(140, 20), wpn=110, **air)
    hit = P(hip=(1.0, 28.0), lean=14, head=-6, an=(95, 0), af=(-20, 30), wpn=-8, **air)
    follow = P(hip=(1.0, 28.0), lean=18, head=-8, an=(50, 0), af=(-20, 30), wpn=-70, **air)
    fall = dict(clip_fall("eva", 6)[0])
    poses = keys([(0, wind), (1, wind), (2, hit), (3, follow), (8, fall)], n)
    sh = (4.0, 41.0)
    poses[2]["smear"] = (sh, 13.0, 27.0, 110.0, -10.0)
    poses[3]["smear"] = (sh, 15.0, 26.0, 20.0, -70.0)
    return poses


def clip_attack_recovery(n=4):
    a = clip_slash()[-1]
    return keys([(0, a), (3, clip_idle("eva", 16)[0])], n)


# ------------------------------------------------------------------------------------------------ montaje
def build(who):
    pal = palette_alex() if who == "alex" else palette_eva()
    walk_cycle, run_cycle = 44.0, 80.0
    clips = {
        "idle": (clip_idle(who), 10, True, 0.0),
        "walk": (locomotion(16, False, walk_upper(who), walk_cycle), 16 * WALK_SPEED_PX / walk_cycle, True, 0.6),
        "run": (locomotion(16, True, run_upper(who), run_cycle), 16 * RUN_SPEED_PX / run_cycle, True, 1.6),
        "jump": (clip_jump(who), 16, False, 0.0),
        "fall": (clip_fall(who), 12, True, -0.6),
        "land": (clip_land(who), 20, False, 0.0),
        "crouch": (clip_crouch(who), 10, True, 0.0),
        "damage": (clip_damage(who), 16, False, 0.4),
        "death": (clip_death(who), 14, False, 0.0),
        "interact_start": (clip_interact(who, "start"), 16, False, 0.0),
        "interact_loop": (clip_interact(who, "loop"), 12, True, 0.0),
        "interact_end": (clip_interact(who, "end"), 16, False, 0.0),
    }
    if who == "alex":
        clips.update({
            "aim_pistol": (clip_aim(), 20, False, 0.0),
            "shoot_pistol": (clip_shoot(), 24, False, 0.0),
            "shoot_recovery": (clip_shoot_recovery(), 16, False, 0.0),
            "shoot_walk": (clip_shoot_move(False), 16 * WALK_SPEED_PX / walk_cycle, False, 0.6),
            "shoot_run": (clip_shoot_move(True), 16 * RUN_SPEED_PX / run_cycle, False, 1.6),
            "shoot_jump": (clip_shoot_jump(), 20, False, 0.0),
            "shoot_crouch": (clip_shoot_crouch(), 20, False, 0.0),
        })
    else:
        clips.update({
            "horizontal_slash": (clip_slash(), 24, False, 0.3),
            "air_slash": (clip_air_slash(), 24, False, 0.0),
            "attack_recovery": (clip_attack_recovery(), 16, False, 0.0),
        })
    folder = "Alex" if who == "alex" else "Eva"
    frames, fps, report = {}, {}, {}
    idle_state = None
    if who == "eva":
        idle_skels = [skeleton(p) for p in clips["idle"][0]]
        _, idle_state = simulate_ponytail(idle_skels, True)
    for name, (poses, rate, loop, wind) in clips.items():
        skels = [skeleton(p) for p in poses]
        chains = [None] * len(poses)
        if who == "eva":
            chains, _ = simulate_ponytail(skels, loop, wind, warm=None if loop else idle_state)
        imgs = [render(p, who, pal, chains[i])[0] for i, p in enumerate(poses)]
        sheet = np.concatenate(imgs, axis=1)
        path = os.path.join(ART, "Characters", folder, "Sheets", f"{who}_{name}.png")
        Image.fromarray(sheet, "RGBA").save(path)
        frames[f"{who}_{name}"] = len(imgs)
        fps[f"{who}_{name}"] = round(rate, 2)
        report[name] = imgs
    return frames, fps, report


def check(who, report):
    """Pies en la última fila en las animaciones con apoyo; paleta de 24-32 colores."""
    grounded = ["idle", "walk", "run", "land", "crouch", "damage", "interact_loop"]
    errors = []
    colors = set()
    for name, imgs in report.items():
        for i, im in enumerate(imgs):
            a = im[:, :, 3] > 0
            colors.update(map(tuple, im[a][:, :3]))
            rows = np.where(a.any(axis=1))[0]
            if name in grounded and name != "run" and rows.max() != H - 1:
                errors.append(f"{who}_{name}[{i}] flota: última fila {rows.max()}")
            if a[:, 0].any() or a[:, -1].any() or a[0].any():
                errors.append(f"{who}_{name}[{i}] toca el borde del lienzo")
        if name == "run":
            lows = [np.where((im[:, :, 3] > 0).any(axis=1))[0].max() for im in imgs]
            if max(lows) != H - 1:
                errors.append(f"{who}_run nunca toca el suelo")
    return errors, len(colors)


EVENTS_COMMON = {
    "walk": [{"frame": 4, "function": "OnFootstep"}, {"frame": 12, "function": "OnFootstep"}],
    "run": [{"frame": 3, "function": "OnFootstep"}, {"frame": 11, "function": "OnFootstep"}],
    "land": [{"frame": 0, "function": "OnLand"}],
}


def main():
    preview = sys.argv[sys.argv.index("--preview") + 1] if "--preview" in sys.argv else None
    manifest_path = os.path.join(ART, "art_manifest.json")
    with open(manifest_path, encoding="utf-8") as fh:
        manifest = json.load(fh)
    for key in ("frames", "fps", "events"):
        manifest[key] = {k: v for k, v in manifest[key].items() if not k.startswith(("alex_", "eva_"))}
    all_errors = []
    for who in ("alex", "eva"):
        frames, fps, report = build(who)
        manifest["frames"].update(frames)
        manifest["fps"].update(fps)
        for clip, ev in EVENTS_COMMON.items():
            manifest["events"][f"{who}_{clip}"] = ev
        if who == "alex":
            for clip in ("shoot_pistol", "shoot_walk", "shoot_run", "shoot_jump", "shoot_crouch"):
                manifest["events"][f"alex_{clip}"] = [{"frame": 0, "function": "OnShootFrame"}]
        else:
            # KatanaConfig.windup = 0,08 s → fotograma 2 a 24 fps (0,083 s).
            for clip in ("horizontal_slash", "air_slash"):
                manifest["events"][f"eva_{clip}"] = [{"frame": 2, "function": "OnSlashFrame"}]
        errors, ncol = check(who, report)
        all_errors += errors
        print(f"{who}: {len(frames)} clips, {sum(frames.values())} fotogramas, {ncol} colores")
        if preview:
            os.makedirs(preview, exist_ok=True)
            for name, imgs in report.items():
                big = [Image.fromarray(im, "RGBA").resize((W * 4, H * 4), Image.NEAREST) for im in imgs]
                bg = [Image.new("RGBA", b.size, (58, 62, 70, 255)) for b in big]
                for b, f in zip(bg, big):
                    b.alpha_composite(f)
                    for x in range(0, b.size[0]):
                        b.putpixel((x, b.size[1] - 1), (200, 80, 60, 255))
                strip = Image.new("RGBA", (W * 4 * len(big), H * 4))
                for i, b in enumerate(bg):
                    strip.paste(b, (i * W * 4, 0))
                strip.save(os.path.join(preview, f"{who}_{name}.png"))
                d = 1000 / manifest["fps"][f"{who}_{name}"]
                bg[0].save(os.path.join(preview, f"{who}_{name}.gif"), save_all=True, append_images=bg[1:],
                           duration=int(d), loop=0, disposal=2)
    with open(manifest_path, "w", encoding="utf-8") as fh:
        json.dump(manifest, fh, indent=2)
    for e in all_errors:
        print("AVISO:", e)


if __name__ == "__main__":
    main()
