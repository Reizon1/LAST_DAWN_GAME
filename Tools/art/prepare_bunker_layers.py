"""
Prepara las 4 capas de arte del Nivel 1 (búnker) a partir del zip de piezas recortadas.

- Copia cada pieza con un nombre claro (MG_, PG_, FG_, BG_) en Assets/Art/Nivel1_Bunker/Capas/<Capa>/.
- Playground: normaliza los tiles a 170x170 px exactos (en el zip miden 169-172 x 179-184) para que encajen
  en una cuadrícula de 1 u con PPU 170. Las piezas decorativas (franjas finas, tuberías, columna, caja) no se tocan.
- Far Background: pasa el JPG a PNG y funde los bordes izquierdo y derecho para que la tira se repita sin costura.
- Genera la textura de niebla (FX_Niebla.png) para los planos Fog_Back y Fog_Front.

Uso: python -I Tools/art/prepare_bunker_layers.py <carpeta Piezas_recortadas>
"""
import os
import sys

import numpy as np
from PIL import Image

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
OUT = os.path.join(ROOT, "Assets", "Art", "Nivel1_Bunker", "Capas")

TILE = 170

PLAYGROUND = {
    1: "PG_Suelo_EsquinaSupIzq", 2: "PG_Suelo_Superficie_A", 3: "PG_Suelo_Superficie_Abollada", 4: "PG_Suelo_Superficie_Remaches",
    5: "PG_Suelo_EsquinaSupDer", 6: "PG_PlataformaFina_Izq", 7: "PG_PlataformaFina_Centro", 8: "PG_PlataformaFina_Der",
    9: "PG_Pared_Izq", 10: "PG_Relleno_Liso", 11: "PG_Relleno_Remaches", 12: "PG_Relleno_Agrietado", 13: "PG_Pared_Der",
    14: "PG_Hueco_BordeIzq", 15: "PG_Hueco_Arco", 16: "PG_Relleno_Oscuro", 17: "PG_Suelo_EsquinaInfIzq",
    18: "PG_Suelo_Inferior", 19: "PG_Suelo_EsquinaInfDer", 20: "PG_Panel_MarcoIzq", 21: "PG_Panel_MarcoDer",
    22: "PG_Deco_TuberiaHorizontal", 23: "PG_Deco_ColumnaFina", 24: "PG_Deco_ColumnaCapitel", 25: "PG_Peligro_FranjaSup",
    26: "PG_Peligro_FranjaMedia", 27: "PG_Rejilla", 28: "PG_Ventilacion", 29: "PG_Bloque_Roto", 30: "PG_Bloque_LuzRoja",
    31: "PG_Deco_Caja", 32: "PG_Deco_TuberiaCruz",
}
# Piezas que no son tiles cuadrados (no se normalizan).
PG_LOOSE = {6, 7, 8, 14, 22, 23, 24, 31, 32}

MIDGROUND = {
    1: "MG_Capsula_Ocupada", 2: "MG_Capsula_Rota", 3: "MG_Capsula_Cerrada", 4: "MG_MaquinaCriogenia",
    5: "MG_Consola_MonitorRoto", 6: "MG_Escritorio_PC", 7: "MG_Tuberias_Valvulas", 8: "MG_CablesColgantes",
    9: "MG_Rejilla_Pequena", 10: "MG_Rejilla_Doble", 11: "MG_Casillero_Oxidado", 12: "MG_Panel_Peligro",
    13: "MG_LuzEmergencia_Roja", 14: "MG_Rejilla_Larga", 15: "MG_Tuberia_Valvula_Codo", 16: "MG_Tuberia_Valvula_Recta",
}

FOREGROUND = {
    1: "FG_VigaLarga_Fina", 2: "FG_Viga_Remaches", 3: "FG_CablesColgantes", 4: "FG_Cable_Corto", 5: "FG_Cables_Enredados",
    6: "FG_Cadena_Gancho", 7: "FG_SoporteEsquina", 8: "FG_TuberiaLarga", 9: "FG_Columna_Tuberias", 10: "FG_Cable_Vertical",
    11: "FG_Cable_Curva", 12: "FG_Columna_Fina", 13: "FG_TuberiaRota_Goteo", 14: "FG_Viga_Ancha",
}


def save(img, layer, name):
    d = os.path.join(OUT, layer)
    os.makedirs(d, exist_ok=True)
    img.save(os.path.join(d, name + ".png"))


def binary_alpha(img):
    a = np.array(img.convert("RGBA"))
    a[:, :, 3] = np.where(a[:, :, 3] >= 128, 255, 0)
    return Image.fromarray(a, "RGBA")


def seamless_strip(img, blend=64):
    """Funde el borde derecho con el izquierdo: al repetir la tira, la unión no se nota."""
    a = np.array(img.convert("RGB")).astype(float)
    h, w, _ = a.shape
    left = a[:, :blend].copy()
    for i in range(blend):
        k = (i + 1) / (blend + 1)
        a[:, w - blend + i] = a[:, w - blend + i] * (1 - k) + left[:, i] * k
    # Recorta las columnas fundidas que ya equivalen al inicio de la tira.
    out = a[:, : w - blend // 2]
    return Image.fromarray(out.clip(0, 255).astype(np.uint8), "RGB").convert("RGBA")


def fog_texture(w=512, h=128, seed=7):
    """Banda de niebla suave y repetible en horizontal (alfa bajo, blanca; el color se da en el SpriteRenderer)."""
    rng = np.random.default_rng(seed)
    acc = np.zeros((h, w))
    for octave, amp in ((4, 1.0), (8, 0.45), (16, 0.15)):
        g = rng.random((octave // 2 + 1, octave + 1))
        g[:, -1] = g[:, 0]  # repetible en x
        small = Image.fromarray((g * 255).astype(np.uint8)).resize((w, h), Image.BICUBIC)
        acc += amp * np.array(small) / 255.0
    acc /= acc.max()
    y = np.linspace(-1, 1, h)[:, None]
    vertical = np.clip(1 - y ** 2, 0, 1) ** 1.5
    alpha = np.clip((acc - 0.2) * 1.1, 0, 1) * vertical
    rgba = np.zeros((h, w, 4), np.uint8)
    rgba[:, :, :3] = 255
    rgba[:, :, 3] = (alpha * 200).astype(np.uint8)
    return Image.fromarray(rgba, "RGBA")


def claw_marks(w=150, h=110, seed=11):
    """Marcas de garras en la pared (sección 3, Nivel1Bunker.md: «restos de animales y marcas en las paredes»).
    Tres o cuatro surcos paralelos: fondo oscuro, borde inferior claro (metal arañado) y algo de óxido."""
    rng = np.random.default_rng(seed)
    a = np.zeros((h, w, 4), np.uint8)
    n = int(rng.integers(3, 5))
    ang = rng.uniform(-1.25, -0.95)  # diagonal hacia abajo
    for i in range(n):
        x0 = 25 + i * 22 + rng.uniform(-4, 4)
        y0 = 12 + rng.uniform(-5, 5)
        length = rng.uniform(70, 95)
        for t in np.linspace(0, 1, 260):
            x = x0 + t * length * np.cos(ang) * -0.55
            y = y0 + t * length * -np.sin(ang)
            width = 3.2 * np.sin(np.pi * t) ** 0.6 + 0.4
            for dx in range(-4, 5):
                px, py = int(round(x + dx)), int(round(y))
                if not (0 <= px < w and 0 <= py < h):
                    continue
                d = abs(dx)
                if d <= width * 0.55:
                    a[py, px] = (24, 26, 30, 255)
                elif d <= width * 0.55 + 1.2 and dx > 0:
                    a[py, px] = (150, 160, 170, 255)
                elif d <= width * 0.55 + 1.2 and a[py, px, 3] == 0:
                    a[py, px] = (96, 62, 44, 255) if rng.random() < 0.4 else (70, 76, 84, 255)
    return Image.fromarray(a, "RGBA")


def steam_column(w=48, h=112, seed=5):
    """Columna de vapor del conducto (sección 5): blanca, densa abajo y deshilachada arriba."""
    rng = np.random.default_rng(seed)
    acc = np.zeros((h, w))
    for octave, amp in ((3, 1.0), (6, 0.5), (12, 0.25)):
        g = rng.random((octave * 3 + 1, octave + 1))
        acc += amp * np.array(Image.fromarray((g * 255).astype(np.uint8)).resize((w, h), Image.BICUBIC)) / 255.0
    acc /= acc.max()
    x = np.linspace(-1, 1, w)[None, :]
    y = np.linspace(0, 1, h)[:, None]  # 0 = arriba
    width = 0.35 + 0.65 * (1 - y)  # se abre hacia arriba
    shape = np.clip(1 - (np.abs(x) / (0.45 + 0.55 * (1 - y * 0.7))) ** 2, 0, 1)
    alpha = np.clip(shape * (0.45 + 0.75 * acc) * (0.35 + 0.65 * y) * 1.5, 0, 1)
    alpha[alpha < 0.12] = 0
    rgba = np.zeros((h, w, 4), np.uint8)
    rgba[:, :, :3] = 235
    rgba[:, :, 3] = (alpha * 230).astype(np.uint8)
    return Image.fromarray(rgba, "RGBA")


def main():
    src = sys.argv[1]
    far = Image.open(os.path.join(src, "Far Background (búnker cerrado).jpg"))
    save(seamless_strip(far), "FarBackground", "BG_Far_ParedBunker")
    for i, name in PLAYGROUND.items():
        img = Image.open(os.path.join(src, "playground_piezas", f"playground_{i:02d}.png")).convert("RGBA")
        if i not in PG_LOOSE:
            img = img.resize((TILE, TILE), Image.LANCZOS)
        save(binary_alpha(img), "Playground", name)
    for i, name in MIDGROUND.items():
        save(Image.open(os.path.join(src, "midground_piezas", f"midground_{i:02d}.png")).convert("RGBA"), "Midground", name)
    for i, name in FOREGROUND.items():
        save(Image.open(os.path.join(src, "foreground_piezas", f"foreground_{i:02d}.png")).convert("RGBA"), "Foreground", name)
    save(fog_texture(), "FX", "FX_Niebla")
    save(steam_column(), "FX", "FX_VaporColumna")
    for k in range(2):
        save(claw_marks(seed=11 + k), "Midground", f"MG_MarcasGarras_{'AB'[k]}")
    print("Capas preparadas en", OUT)


if __name__ == "__main__":
    main()
