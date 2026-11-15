"""
Sintetizador retro (estilo sfxr/Bfxr) de Last Dawn: efectos y música en WAV 22 050 Hz, 16 bits, mono.
Todo el audio es propio y generado por código: sin licencias de terceros.

Uso:  python -I Tools/audio/generate_audio.py   (desde la raíz del proyecto)
"""
import math
import os
import random
import struct
import sys
import wave

import numpy as np

SR = 22050
ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
OUT = os.path.join(ROOT, "Assets", "Audio")
rng = np.random.default_rng(1945)


def t_axis(dur):
    return np.arange(int(SR * dur)) / SR


def osc(kind, freq, dur, duty=0.5):
    """freq puede ser escalar o array (barrido)."""
    n = int(SR * dur)
    f = np.full(n, freq, dtype=float) if np.isscalar(freq) else np.asarray(freq, dtype=float)[:n]
    phase = np.cumsum(f) / SR
    frac = phase % 1.0
    if kind == "square":
        return np.where(frac < duty, 1.0, -1.0)
    if kind == "saw":
        return 2.0 * frac - 1.0
    if kind == "tri":
        return 4.0 * np.abs(frac - 0.5) - 1.0
    if kind == "sine":
        return np.sin(2 * math.pi * phase)
    if kind == "noise":
        # Ruido muestreado a la frecuencia dada (como sfxr): más grave cuanto menor es freq.
        steps = np.floor(phase * 2).astype(int)
        vals = rng.uniform(-1, 1, steps.max() + 2)
        return vals[steps]
    raise ValueError(kind)


def slide(f0, f1, dur, curve=1.0):
    t = t_axis(dur) / dur
    return f0 + (f1 - f0) * t ** curve


def env(dur, attack=0.005, decay=None, sustain=1.0, release=0.05):
    n = int(SR * dur)
    e = np.ones(n) * sustain
    a = max(1, int(SR * attack))
    e[:a] = np.linspace(0, 1, a)
    if decay:
        d = int(SR * decay)
        e[a:a + d] = np.linspace(1, sustain, min(d, n - a))
    r = max(1, int(SR * release))
    e[-r:] *= np.linspace(1, 0, r)
    return e


def lowpass(x, k):
    """Paso bajo de un polo (k en 0..1, menor = más grave)."""
    y = np.zeros_like(x)
    acc = 0.0
    for i, v in enumerate(x):
        acc += k * (v - acc)
        y[i] = acc
    return y


def highpass(x, k):
    return x - lowpass(x, k)


def mix(*parts):
    n = max(len(p) for p in parts)
    out = np.zeros(n)
    for p in parts:
        out[:len(p)] += p
    return out


def bitcrush(x, bits=6):
    q = 2 ** (bits - 1)
    return np.round(x * q) / q


def save(name, x, folder="SFX", gain=0.8):
    x = np.asarray(x, dtype=float)
    peak = np.max(np.abs(x)) or 1.0
    x = np.clip(x / peak * gain, -1, 1)
    path = os.path.join(OUT, folder, name + ".wav")
    os.makedirs(os.path.dirname(path), exist_ok=True)
    with wave.open(path, "wb") as w:
        w.setnchannels(1)
        w.setsampwidth(2)
        w.setframerate(SR)
        w.writeframes(b"".join(struct.pack("<h", int(v * 32767)) for v in x))
    return path


def sfx():
    d = 0.16
    save("plasma_shot", mix(osc("square", slide(1400, 320, d, 0.6), d, 0.3) * env(d, 0.002, release=0.08),
                            0.4 * osc("sine", slide(2200, 600, d), d) * env(d, 0.001, release=0.1)))
    d = 0.2
    save("katana_slash", mix(highpass(osc("noise", slide(9000, 3000, d), d), 0.3) * env(d, 0.01, release=0.15),
                             0.5 * osc("sine", slide(1600, 500, d), d) * env(d, 0.005, release=0.12)))
    d = 0.1
    save("hit_flesh", mix(lowpass(osc("noise", 3000, d), 0.25) * env(d, 0.001, release=0.08),
                          0.8 * osc("sine", slide(180, 60, d), d) * env(d, 0.001, release=0.08)))
    save("plasma_impact", mix(osc("square", slide(600, 120, d), d, 0.25) * env(d, 0.001, release=0.08),
                              0.6 * lowpass(osc("noise", 6000, d), 0.5) * env(d, 0.001, release=0.06)))
    d = 0.14
    save("rat_bite", mix(osc("noise", slide(5000, 1500, d), d) * env(d, 0.001, release=0.1),
                         0.5 * osc("square", slide(900, 500, d), d, 0.2) * env(d, 0.001, release=0.1)))
    d = 0.35
    save("roach_charge", mix(0.8 * osc("saw", slide(140, 70, d), d) * env(d, 0.02, release=0.15),
                             0.6 * lowpass(osc("noise", 1200, d), 0.2) * env(d, 0.01, release=0.2)))
    d = 0.12
    save("enemy_hurt", osc("square", slide(520, 230, d), d, 0.4) * env(d, 0.001, release=0.08))
    d = 0.4
    save("enemy_death", mix(osc("square", slide(360, 50, d, 0.7), d, 0.35) * env(d, 0.002, release=0.25),
                            0.5 * lowpass(osc("noise", 2000, d), 0.3) * env(d, 0.002, release=0.3)))
    d = 0.22
    save("player_hurt", mix(osc("square", slide(260, 110, d), d, 0.5) * env(d, 0.001, release=0.12),
                            0.3 * osc("noise", 4000, d) * env(d, 0.001, release=0.05)))
    d = 0.9
    save("player_death", mix(osc("saw", slide(320, 40, d, 0.6), d) * env(d, 0.005, release=0.5),
                             0.3 * osc("square", slide(160, 20, d), d) * env(d, 0.005, release=0.5)))
    d = 0.13
    save("jump", osc("square", slide(260, 620, d, 0.5), d, 0.5) * env(d, 0.002, release=0.06), gain=0.6)
    d = 0.07
    save("land", lowpass(osc("noise", 1500, d), 0.15) * env(d, 0.001, release=0.05), gain=0.6)
    d = 0.05
    save("footstep", lowpass(osc("noise", 2500, d), 0.25) * env(d, 0.001, release=0.04), gain=0.35)
    d = 0.06
    save("interact_beep", osc("square", 880, d, 0.5) * env(d, 0.001, release=0.02), gain=0.5)
    d = 0.05
    save("coop_tick", osc("sine", 660, d) * env(d, 0.001, release=0.03), gain=0.4)
    notes = [523, 659, 784, 1046]
    save("coop_complete", np.concatenate([osc("square", f, 0.1, 0.25) * env(0.1, 0.002, release=0.04) for f in notes]))
    d = 3.0
    save("door_heavy", mix(osc("saw", 55 + 3 * np.sin(t_axis(d) * 9), d) * env(d, 0.3, release=0.6),
                           0.6 * lowpass(osc("noise", 800, d), 0.08) * env(d, 0.2, release=0.6),
                           0.3 * osc("square", slide(70, 90, d), d) * env(d, 0.4, release=0.6)))
    d = 2.0
    hum = mix(osc("saw", 55, d), 0.5 * osc("saw", 110.5, d), 0.25 * lowpass(osc("noise", 600, d), 0.05))
    save("elevator_hum", lowpass(hum, 0.2), folder="Ambience", gain=0.5)
    d = 0.35
    save("elevator_clunk", mix(osc("sine", slide(120, 40, d), d) * env(d, 0.001, release=0.3),
                               lowpass(osc("noise", 2000, d), 0.2) * env(d, 0.001, release=0.2)))
    d = 1.6
    t = t_axis(d)
    f = np.where((t % 0.8) < 0.4, 700, 520)
    save("alarm", osc("square", f, d, 0.5) * 0.6, folder="Ambience", gain=0.45)
    d = 1.2
    save("steam_hiss", highpass(osc("noise", 11000, d), 0.5) * env(d, 0.08, release=0.4), gain=0.5)
    d = 0.7
    save("debris_crash", mix(lowpass(osc("noise", 3000, d), 0.18) * env(d, 0.001, decay=0.2, sustain=0.4, release=0.4),
                             osc("sine", slide(90, 30, d), d) * env(d, 0.001, release=0.5)))
    d = 0.35
    crack = osc("noise", 7000, d) * (rng.uniform(0, 1, int(SR * d)) > 0.6)
    save("platform_crack", crack * env(d, 0.001, release=0.2))
    save("ui_move", osc("square", 660, 0.04, 0.5) * env(0.04, 0.001, release=0.02), gain=0.4)
    save("ui_confirm", osc("square", slide(880, 1320, 0.1), 0.1, 0.5) * env(0.1, 0.001, release=0.05), gain=0.5)
    save("ui_back", osc("square", slide(660, 330, 0.1), 0.1, 0.5) * env(0.1, 0.001, release=0.05), gain=0.5)
    blips = np.concatenate([osc("square", random.Random(i).choice((990, 1180, 1320, 880)), 0.05, 0.25) * env(0.05, 0.001, release=0.02)
                            for i in range(8)])
    save("terminal_text", blips, gain=0.35)
    d = 1.0
    save("capsule_open", mix(highpass(osc("noise", 9000, d), 0.4) * env(d, 0.05, release=0.6),
                             0.5 * osc("sine", slide(200, 80, d), d) * env(d, 0.01, release=0.6)))
    d = 0.5
    save("rumble", lowpass(osc("noise", 400, d), 0.04) * env(d, 0.05, release=0.3), gain=0.7)
    d = 0.25
    save("spark", highpass(osc("noise", 10000, d), 0.6) * (rng.uniform(0, 1, int(SR * d)) > 0.7) * env(d, 0.001, release=0.2), gain=0.35)


def chord(freqs, dur, kind="tri"):
    return sum(osc(kind, f, dur) for f in freqs) / len(freqs)


def music():
    # Ambiente del búnker: dron grave con pulsos lentos y eco (16 s, en bucle).
    d = 16.0
    t = t_axis(d)
    drone = 0.6 * osc("saw", 55, d) + 0.4 * osc("saw", 55.4, d) + 0.3 * osc("tri", 82.4, d)
    drone = lowpass(drone, 0.03) * (0.7 + 0.3 * np.sin(2 * math.pi * t / 8))
    pulses = np.zeros_like(t)
    for start in np.arange(0, d, 2.0):
        n = int(SR * 0.6)
        i = int(start * SR)
        pulses[i:i + n] += osc("sine", 110 if int(start) % 4 == 0 else 98, 0.6)[:len(pulses[i:i + n])] * env(0.6, 0.01, release=0.5)[:len(pulses[i:i + n])]
    save("music_bunker", mix(drone, 0.35 * pulses), folder="Music", gain=0.6)
    # Tensión del colapso: bajo pulsante a 132 ppm y golpes (8 s).
    d = 8.0
    beat = 60 / 132
    bass = np.zeros(int(SR * d))
    notes = [55, 55, 65.4, 49]
    for k, start in enumerate(np.arange(0, d, beat / 2)):
        f = notes[(k // 4) % 4]
        seg = osc("square", f, beat / 2, 0.3) * env(beat / 2, 0.002, release=0.08)
        i = int(start * SR)
        bass[i:i + len(seg)] += seg[:len(bass[i:i + len(seg)])]
    kick = np.zeros_like(bass)
    for start in np.arange(0, d, beat):
        seg = osc("sine", slide(140, 40, 0.15), 0.15) * env(0.15, 0.001, release=0.1)
        i = int(start * SR)
        kick[i:i + len(seg)] += seg[:len(kick[i:i + len(seg)])]
    save("music_collapse", mix(lowpass(bass, 0.15), 0.9 * kick, 0.15 * lowpass(osc("noise", 200, d), 0.02)), folder="Music", gain=0.65)
    # Revelación: acordes lentos (12 s).
    seq = [(220, 261.6, 329.6), (196, 246.9, 293.7), (174.6, 220, 261.6), (164.8, 207.7, 246.9)]
    parts = [chord(c, 3.0) * env(3.0, 0.6, release=0.8) for c in seq]
    pad = lowpass(np.concatenate(parts), 0.08)
    save("music_reveal", mix(pad, 0.2 * lowpass(osc("noise", 300, 12.0), 0.01)), folder="Music", gain=0.55)
    # Menú: arpegio lento sobre dron (12 s).
    d = 12.0
    arp = np.concatenate([osc("tri", f, 0.5) * env(0.5, 0.01, release=0.3) for f in [220, 261.6, 329.6, 392, 329.6, 261.6] * 4])
    save("music_menu", mix(0.5 * lowpass(osc("saw", 55, d), 0.03), 0.5 * arp), folder="Music", gain=0.55)


def city():
    """Nivel 2 (La Ciudad Muerta): crujidos, criaturas, mecanismos, viento y música. No toca los sonidos del Nivel 1."""
    d = 0.6
    t = t_axis(d)
    groan = osc("saw", 95 + 25 * np.sin(2 * math.pi * 7 * t) + slide(0, -30, d), d) * env(d, 0.05, release=0.25)
    crackle = osc("noise", 5000, d) * (rng.uniform(0, 1, int(SR * d)) > 0.85) * env(d, 0.01, release=0.3)
    save("creak", mix(lowpass(groan, 0.12), 0.5 * crackle), gain=0.7)
    d = 1.5
    t = t_axis(d)
    growl = osc("saw", slide(78, 52, d) + 6 * np.sin(2 * math.pi * 11 * t), d) * env(d, 0.08, release=0.6)
    rasp = lowpass(osc("noise", 1800, d), 0.12) * env(d, 0.05, release=0.6)
    save("alpha_roar", mix(lowpass(growl, 0.2), 0.7 * rasp, 0.3 * osc("square", slide(160, 90, d), d, 0.3) * env(d, 0.1, release=0.5)), gain=0.9)
    d = 0.6
    save("alpha_impact", mix(osc("sine", slide(70, 28, d), d) * env(d, 0.001, release=0.5),
                             lowpass(osc("noise", 1500, d), 0.1) * env(d, 0.001, decay=0.15, sustain=0.3, release=0.4)), gain=0.95)
    d = 0.3
    save("alpha_attack", mix(osc("noise", slide(3000, 600, d), d) * env(d, 0.002, release=0.2),
                             0.7 * osc("saw", slide(220, 90, d), d) * env(d, 0.002, release=0.2)))
    d = 0.25
    save("slime_attack", mix(osc("sine", slide(300, 120, d), d) * env(d, 0.005, release=0.15),
                             0.6 * lowpass(osc("noise", 900, d), 0.15) * env(d, 0.005, release=0.15)), gain=0.6)
    d = 0.3
    t = t_axis(d)
    save("bat_screech", osc("square", 2100 + 400 * np.sin(2 * math.pi * 40 * t), d, 0.3) * env(d, 0.005, release=0.15), gain=0.35)
    d = 1.0
    t = t_axis(d)
    scrape = lowpass(highpass(osc("noise", 2500, d), 0.2), 0.3) * (0.7 + 0.3 * np.sin(2 * math.pi * 6 * t))
    save("car_push", scrape * env(d, 0.05, release=0.05), gain=0.5)
    d = 0.9
    save("metal_ramp", mix(osc("square", slide(180, 120, d), d, 0.2) * env(d, 0.01, release=0.4),
                           0.5 * highpass(osc("noise", 6000, 0.12), 0.4) * env(0.12, 0.001, release=0.1)), gain=0.6)
    d = 4.0
    t = t_axis(d)
    wind = lowpass(osc("noise", 900, d), 0.03) * (0.6 + 0.4 * np.sin(2 * math.pi * t / 4))
    save("city_wind", wind, folder="Ambience", gain=0.5)
    # Música de la ciudad: dron cálido y arpegio lento y triste (16 s, en bucle).
    d = 16.0
    drone = lowpass(0.6 * osc("saw", 73.4, d) + 0.4 * osc("saw", 73.9, d), 0.03)
    arp = np.concatenate([osc("tri", f, 0.5) * env(0.5, 0.02, release=0.35)
                          for f in [293.7, 349.2, 440, 349.2, 261.6, 329.6, 392, 329.6] * 4])
    save("music_city", mix(drone, 0.35 * arp[:len(drone)], 0.1 * lowpass(osc("noise", 300, d), 0.01)), folder="Music", gain=0.55)
    # Música del jefe: bajo agresivo a 144 ppm, golpes y disonancia (8 s).
    d = 8.0
    beat = 60 / 144
    bass = np.zeros(int(SR * d))
    notes = [46.2, 46.2, 49, 43.7]
    for k, start in enumerate(np.arange(0, d, beat / 2)):
        seg = osc("saw", notes[(k // 4) % 4], beat / 2) * env(beat / 2, 0.002, release=0.06)
        i = int(start * SR)
        bass[i:i + len(seg)] += seg[:len(bass[i:i + len(seg)])]
    kick = np.zeros_like(bass)
    for start in np.arange(0, d, beat):
        seg = osc("sine", slide(150, 35, 0.18), 0.18) * env(0.18, 0.001, release=0.12)
        i = int(start * SR)
        kick[i:i + len(seg)] += seg[:len(kick[i:i + len(seg)])]
    stab = np.zeros_like(bass)
    for start in np.arange(0, d, beat * 4):
        seg = chord((185, 196, 277), 0.3, "square") * env(0.3, 0.002, release=0.2)
        i = int(start * SR)
        stab[i:i + len(seg)] += seg[:len(stab[i:i + len(seg)])]
    save("music_boss", mix(lowpass(bass, 0.12), kick, 0.25 * stab), folder="Music", gain=0.65)


if __name__ == "__main__":
    if "--city" in sys.argv:
        city()
        raise SystemExit(0)
    sfx()
    music()
    city()
    count = sum(len(f) for _, _, f in os.walk(OUT))
    print(f"Audio generado en {OUT}: {count} archivos")
