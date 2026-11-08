"""
Animación v2 de Last Dawn: más fotogramas por ciclo y movimiento real a partir de las referencias.

- Cada pierna se mueve por separado (avance y elevación del pie), con rebote e inclinación del torso.
- Aplastamiento y estiramiento en saltos y aterrizajes; retroceso en el disparo; barrido del tajo en 6 fases.
- Enemigos con ondulación de la cola (rata) y antenas (cucaracha), patas alternas y ataques en 10–14 fotogramas.
- Escribe los fotogramas por segundo y los eventos de animación en art_manifest.json (sincronizados con la lógica).

Uso: python -I Tools/art/generate_art.py   (llama a este módulo)
"""
import importlib.util
import json
import math
import os

import numpy as np

_spec = importlib.util.spec_from_file_location("ld_art", os.path.join(os.path.dirname(os.path.abspath(__file__)), "generate_art.py"))
G = importlib.util.module_from_spec(_spec)
_spec.loader.exec_module(G)

blank, paste, tint, nearest_resize, load, save, sheet, draw_px = G.blank, G.paste, G.tint, G.nearest_resize, G.load, G.save, G.sheet, G.draw_px
muzzle_flash, slash_arc, Figure = G.muzzle_flash, G.slash_arc, G.Figure
TAU = 2 * math.pi


def _shift_rows(img, offsets):
    out = blank(img.shape[1], img.shape[0])
    for r in range(img.shape[0]):
        off = offsets(r)
        for x in range(img.shape[1]):
            nx = x + off
            if img[r, x, 3] and 0 <= nx < img.shape[1]:
                out[r, nx] = img[r, x]
    return out


def pose(fig, body_dx=0, body_dy=0, lean=0, front=(0, 0), back=(0, 0), squash=0, tint_to=None, tint_amount=0.0, leg_scale=1.0):
    """
    Fotograma con control fino. front/back = (avance del pie en x, elevación del pie en px).
    lean = píxeles que avanza la cabeza respecto a la cadera. squash > 0 aplasta, < 0 estira.
    Devuelve (fotograma, y del borde superior del torso) para colocar el fogonazo o el arco.
    """
    img = fig.img
    upper = img[:fig.hip]
    if lean:
        hu = upper.shape[0]
        upper = _shift_rows(upper, lambda r: int(round(lean * (1 - r / max(1, hu)))))
    legs = img[fig.hip:]
    if leg_scale != 1.0:
        legs = nearest_resize(legs, legs.shape[1], max(2, int(round(legs.shape[0] * leg_scale))))
    cols = np.where((legs[:, :, 3] > 0).any(axis=0))[0]
    split = int((cols.min() + cols.max()) / 2) if len(cols) else img.shape[1] // 2
    lh = legs.shape[0]
    legs_out = blank(img.shape[1], lh)
    for side, (dx, lift) in (("back", back), ("front", front)):
        part = legs.copy()
        if side == "back":
            part[:, split:] = 0
        else:
            part[:, :split] = 0
        if lift >= 1:
            part = nearest_resize(part, part.shape[1], max(2, lh - int(round(lift))))
        moved = _shift_rows(part, lambda r: int(round(dx * r / max(1, lh - 1))))
        paste(legs_out, moved, 0, 0)
    pad = 8
    comp = blank(img.shape[1] + pad * 2, upper.shape[0] + lh + pad)
    paste(comp, legs_out, pad, pad + upper.shape[0])
    paste(comp, upper, pad + body_dx, pad + body_dy)
    ys, xs = np.where(comp[:, :, 3] > 0)
    comp = comp[ys.min():ys.max() + 1]
    torso_from_top = pad + min(0, body_dy) - ys.min()
    if squash:
        nh = max(4, comp.shape[0] - int(squash))
        nw = max(4, comp.shape[1] + (int(squash) // 2) * 2)
        comp = nearest_resize(comp, nw, nh)
    c = blank(fig.cw, fig.ch)
    x = fig.x0 - pad - (comp.shape[1] - (img.shape[1] + pad * 2)) // 2
    top = fig.ch - comp.shape[0]
    paste(c, comp, x, top)
    if tint_to is not None:
        c = tint(c, tint_to, tint_amount)
    return c, top + max(0, torso_from_top + body_dy)


def cyc(n):
    return [i / n for i in range(n)]


def legs_cycle(p, amp, lift):
    a = math.sin(TAU * p)
    lf = max(0.0, math.sin(TAU * p + math.pi / 2)) * lift
    lb = max(0.0, -math.sin(TAU * p + math.pi / 2)) * lift
    return (round(amp * a), lf), (round(-amp * a), lb)


# Fotogramas por segundo. Ataques sincronizados con la lógica:
# tajo: fotograma 2 a 24 fps = 0,083 s (anticipación 0,08 s); disparo: fotograma 0.
PLAYER_FPS = {"idle": 10, "walk": 16, "run": 20, "jump": 16, "fall": 12, "land": 20, "crouch": 10, "damage": 16, "death": 14,
              "interact_start": 16, "interact_loop": 12, "interact_end": 16, "aim_pistol": 20, "shoot_pistol": 24, "shoot_recovery": 16,
              "shoot_walk": 16, "shoot_run": 20, "shoot_jump": 20, "shoot_crouch": 20, "horizontal_slash": 24, "air_slash": 24,
              "attack_recovery": 16}


def build_player(name, ref, is_alex):
    fig = Figure(load(ref), 64, 64, 56, 0.6)
    P = lambda **kw: pose(fig, **kw)
    A = {"idle": [P(body_dy=round(0.5 + 0.5 * math.sin(TAU * p)), lean=round(0.6 * math.sin(TAU * p)))[0] for p in cyc(12)]}
    A["walk"] = []
    for p in cyc(12):
        f, b = legs_cycle(p, 4, 3)
        A["walk"].append(P(body_dy=round(abs(math.cos(TAU * p))), lean=1, front=f, back=b)[0])
    A["run"] = []
    for p in cyc(12):
        f, b = legs_cycle(p, 7, 6)
        A["run"].append(P(body_dy=round(2 * abs(math.cos(TAU * p))), body_dx=1, lean=3, front=f, back=b)[0])
    A["jump"] = [P(squash=4, front=(1, 0), back=(-1, 0))[0], P(squash=2)[0], P(squash=-2, front=(2, 2), back=(-2, 4))[0],
                 P(squash=-1, front=(3, 6), back=(-1, 8))[0], P(front=(3, 8), back=(0, 10))[0], P(front=(2, 7), back=(0, 9))[0]]
    A["fall"] = [P(front=(2 + d, 3), back=(-2 - d, 1), lean=-1)[0] for d in (0, 1, 2, 2, 1, 0)]
    A["land"] = [P(squash=s_, front=(2, 0), back=(-2, 0))[0] for s_ in (6, 5, 3, 2, 1)] + [P()[0]]
    A["crouch"] = [P(leg_scale=0.42, body_dy=round(0.5 + 0.5 * math.sin(TAU * p)), front=(2, 0), back=(-2, 0))[0] for p in cyc(8)]
    A["damage"] = [P(body_dx=-3, lean=-3, tint_to=(255, 255, 255), tint_amount=0.75)[0], P(body_dx=-3, lean=-3)[0],
                   P(body_dx=-2, lean=-2, tint_to=(220, 60, 60), tint_amount=0.35)[0], P(body_dx=-2, lean=-1)[0], P(body_dx=-1, lean=-1)[0], P()[0]]
    death = [P(body_dx=-round(3 * k), lean=-round(5 * k), leg_scale=1 - 0.45 * k, squash=round(3 * k), tint_to=(200, 60, 60), tint_amount=0.3 * (1 - k))[0]
             for k in [i / 7 for i in range(8)]]
    lying = np.rot90(P()[0], 1).copy()
    ys, xs = np.where(lying[:, :, 3] > 0)
    lying = lying[ys.min():ys.max() + 1, xs.min():xs.max() + 1]
    for i in range(6):
        f = blank(fig.cw, fig.ch)
        paste(f, lying, max(0, (fig.cw - lying.shape[1]) // 2), fig.ch - lying.shape[0] - (1 if i == 0 else 0))
        death.append(tint(f, (30, 30, 35), 0.08 * i))
    A["death"] = death
    glow = (89, 187, 217, 255) if is_alex else (204, 185, 134, 255)
    A["interact_start"] = [P(lean=d, body_dx=d // 2)[0] for d in (0, 1, 2, 2)]
    loop = []
    for i, p in enumerate(cyc(8)):
        f, top = P(lean=2, body_dx=1, body_dy=round(0.5 + 0.5 * math.sin(TAU * p)))
        hx, hy = fig.hand(top, 1)
        if i % 2 == 0:
            draw_px(f, [(hx + 1, hy - 1), (hx + 2, hy - 2)], glow)
        loop.append(f)
    A["interact_loop"] = loop
    A["interact_end"] = [P(lean=d, body_dx=d // 2)[0] for d in (2, 1, 1, 0)]
    events = {}
    if is_alex:
        def shot(kw, flash):
            f, top = P(**kw)
            if flash:
                hx, hy = fig.hand(top, kw.get("body_dx", 0))
                muzzle_flash(f, hx, hy, flash)
            return f
        A["aim_pistol"] = [shot({"lean": d}, 0) for d in (0, 1, 1, 2)]
        A["shoot_pistol"] = [shot({"lean": 2, "body_dx": 1}, 5), shot({"lean": 1, "body_dx": -1}, 3), shot({"body_dx": -1}, 0),
                             shot({"body_dx": -1}, 0), shot({}, 0), shot({}, 0), shot({"lean": 1}, 0), shot({"lean": 1}, 0)]
        A["shoot_recovery"] = [shot({"lean": d}, 0) for d in (1, 1, 0, 0)]

        def moving(amp, lift, bob, lean):
            out = []
            for i, p in enumerate(cyc(8)):
                f, b = legs_cycle(p, amp, lift)
                out.append(shot({"body_dy": round(bob * abs(math.cos(TAU * p))), "lean": lean, "front": f, "back": b}, 5 if i == 0 else 3 if i == 1 else 0))
            return out
        A["shoot_walk"] = moving(4, 3, 1, 1)
        A["shoot_run"] = moving(7, 6, 2, 3)
        air = {"front": (3, 8), "back": (0, 10)}
        A["shoot_jump"] = [shot(air, 5), shot(dict(air, body_dx=-1), 3)] + [shot({"front": (2, 7), "back": (0, 9)}, 0) for _ in range(4)]
        A["shoot_crouch"] = [shot({"leg_scale": 0.42, "front": (2, 0), "back": (-2, 0), "body_dx": bx}, fl)
                             for bx, fl in ((0, 5), (-1, 3), (-1, 0), (0, 0), (0, 0), (0, 0))]
        for k in ("shoot_pistol", "shoot_walk", "shoot_run", "shoot_jump", "shoot_crouch"):
            events[k] = [{"frame": 0, "function": "OnShootFrame"}]
    else:
        def slash(kw, arc, thick=2):
            f, top = P(**kw)
            if arc:
                hx, hy = fig.hand(top, kw.get("body_dx", 0))
                slash_arc(f, hx - 6, hy, 16, arc[0], arc[1], thick)
            return f
        sweep = [(85, 60), (85, 30), (80, 0), (60, -25), (35, -45), (10, -55)]
        A["horizontal_slash"] = ([slash({"lean": -2, "body_dx": -1}, None), slash({"lean": 2, "body_dx": 2}, sweep[0], 3)] +
                                 [slash({"lean": 3, "body_dx": 3, "front": (2, 0), "back": (-2, 0)}, arc, 3 if i < 2 else 2) for i, arc in enumerate(sweep[1:])] +
                                 [slash({"lean": 2, "body_dx": 2}, None), slash({"lean": 1, "body_dx": 1}, None), slash({"body_dx": 1}, None),
                                  slash({}, None), slash({}, None)])
        air = {"front": (3, 8), "back": (0, 10)}
        A["air_slash"] = ([slash(dict(air, lean=-2), None), slash(dict(air, lean=2, body_dx=2), sweep[0], 3)] +
                          [slash(dict(air, lean=3, body_dx=3), arc, 2) for arc in sweep[1:]] + [slash(dict(air, lean=1), None), slash(air, None)])
        A["attack_recovery"] = [slash({"lean": d, "body_dx": d // 2}, None) for d in (2, 1, 1, 0)]
        events["horizontal_slash"] = [{"frame": 2, "function": "OnSlashFrame"}]
        events["air_slash"] = [{"frame": 2, "function": "OnSlashFrame"}]
    for k in ("walk", "run"):
        events[k] = [{"frame": 3, "function": "OnFootstep"}, {"frame": 9, "function": "OnFootstep"}]
    events["land"] = [{"frame": 0, "function": "OnLand"}]
    prefix = name.lower()
    for k, frames in A.items():
        save(sheet(frames), f"Characters/{name}/Sheets/{prefix}_{k}.png")
    head = fig.img[:16, max(0, fig.w // 2 - 10):fig.w // 2 + 6]
    icon = blank(16, 16)
    paste(icon, head, (16 - head.shape[1]) // 2, 0)
    save(icon, f"UI/{prefix}_icon.png")
    return ({f"{prefix}_{k}": len(v) for k, v in A.items()}, {f"{prefix}_{k}": v for k, v in events.items()},
            {f"{prefix}_{k}": PLAYER_FPS.get(k, 14) for k in A})


def wave_tail(frame, phase, width_ratio, amp):
    out = frame.copy()
    ys, xs = np.where(frame[:, :, 3] > 0)
    if not len(xs):
        return out
    x0, x1 = xs.min(), xs.min() + int((xs.max() - xs.min()) * width_ratio)
    out[:, x0:x1] = 0
    for x in range(x0, x1):
        k = 1 - (x - x0) / max(1, x1 - x0)
        dy = int(round(amp * k * math.sin(phase + (x - x0) * 0.35)))
        for y in range(frame.shape[0]):
            ny = y + dy
            if frame[y, x, 3] and 0 <= ny < frame.shape[0]:
                out[ny, x] = frame[y, x]
    return out


def wiggle_antennae(frame, phase, amp):
    out = frame.copy()
    h, w = frame.shape[:2]
    y1, xa = int(h * 0.3), int(w * 0.6)
    region = frame[:y1, xa:].copy()
    out[:y1, xa:] = 0
    paste(out, region, xa + int(round(amp * math.sin(phase))), int(round(amp * 0.5 * math.cos(phase))))
    return out


def build_enemy(name, prefix, ref, cw, ch, move_state, lunge, impact_frame, attack_fps):
    fig = Figure(load(ref), cw, ch, None, 0.55)
    is_rat = prefix == "rat"

    def C(p, **kw):
        f = pose(fig, **kw)[0]
        return wave_tail(f, TAU * p, 0.28, 2) if is_rat else wiggle_antennae(f, TAU * p * 2, 2)

    A = {"idle": [C(p, body_dy=round(0.5 + 0.5 * math.sin(TAU * p))) for p in cyc(10)]}
    mv = []
    for p in cyc(12):
        a = math.sin(TAU * p)
        amp = 4 if is_rat else 3
        mv.append(C(p, body_dy=round((2 if is_rat else 1) * abs(math.cos(TAU * p))), lean=(1 if is_rat else 0),
                    front=(round(amp * a), max(0.0, 2 * a)), back=(round(-amp * a), max(0.0, -2 * a))))
    A[move_state.lower()] = mv
    n = 10 if is_rat else 14
    atk = []
    for i in range(n):
        k = i / (n - 1)
        if i < impact_frame:
            atk.append(C(k, body_dx=-round(3 * i / max(1, impact_frame - 1)), body_dy=1, squash=1))
        elif i < impact_frame + 3:
            atk.append(C(k, body_dx=lunge, lean=2, squash=-1))
        else:
            atk.append(C(k, body_dx=round(lunge * (1 - (i - impact_frame - 3) / max(1, n - impact_frame - 4)))))
    A["attack"] = atk
    A["damage"] = [C(0, body_dx=-3, tint_to=(255, 255, 255), tint_amount=0.75), C(0.2, body_dx=-3),
                   C(0.4, body_dx=-2, tint_to=(255, 255, 255), tint_amount=0.4), C(0.6, body_dx=-1), C(0.8, body_dx=-1), C(0.9)]
    flipped = pose(fig)[0][::-1].copy()
    ys = np.where(flipped[:, :, 3].any(axis=1))[0]
    body = flipped[ys.min():ys.max() + 1]
    death = [C(0, tint_to=(255, 255, 255), tint_amount=0.7), C(0.2, body_dx=-2, squash=1), C(0.4, body_dx=-3, squash=2)]
    for i in range(7):
        d = blank(cw, ch)
        paste(d, body, 0, ch - body.shape[0] - (2 if i == 0 else 1 if i == 1 else 0))
        if is_rat and i >= 3:
            d = wave_tail(d, i, 0.25, 1)
        death.append(tint(d, (25, 25, 25), 0.1 * i))
    A["death"] = death
    for k, frames in A.items():
        save(sheet(frames), f"Enemies/{name}/Sheets/{prefix}_{k}.png")
    fps = {f"{prefix}_idle": 10, f"{prefix}_{move_state.lower()}": 18 if is_rat else 12, f"{prefix}_damage": 16, f"{prefix}_death": 14,
           f"{prefix}_attack": attack_fps}
    return {f"{prefix}_{k}": len(v) for k, v in A.items()}, {f"{prefix}_attack": [{"frame": impact_frame, "function": "OnAttackFrame"}]}, fps


def main():
    frames, events, fps = {}, {}, {}
    for args in (("Alex", "Characters/Alex/References/alex_reference.png", True), ("Eva", "Characters/Eva/References/eva_reference.png", False)):
        f, e, r = build_player(*args)
        frames.update(f); events.update(e); fps.update(r)
    # Mordisco de la rata: fotograma 3 a 15 fps = 0,2 s. Embestida de la cucaracha: fotograma 7 a 20 fps = 0,35 s.
    for args in (("MutatedRat", "rat", "Enemies/MutatedRat/References/rat_reference.png", 48, 32, "Run", 4, 3, 15),
                 ("GiantCockroach", "roach", "Enemies/GiantCockroach/References/roach_reference.png", 64, 40, "Walk", 6, 7, 20)):
        f, e, r = build_enemy(*args)
        frames.update(f); events.update(e); fps.update(r)
    tiles, props = G.build_tiles(), G.build_props()
    G.build_backgrounds()
    fx = G.build_vfx()
    G.build_ui()
    with open(os.path.join(G.ART, "art_manifest.json"), "w", encoding="utf-8") as fh:
        json.dump({"frames": frames, "fps": fps, "events": events, "tiles": tiles, "props": props, "vfx": fx}, fh, indent=2)
    print(f"{len(frames)} animaciones ({sum(frames.values())} fotogramas), {len(tiles)} tiles, {len(props)} props, {len(fx)} vfx")
