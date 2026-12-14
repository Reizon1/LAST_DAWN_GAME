"""Recorta las hojas del Nivel 3 (Bosque Muerto) en piezas sueltas.

Las hojas originales (Assets/Art/Nivel3_DeadForest/Day/Gemini_*.png) no se modifican. Cada pieza se guarda
recortada al contenido opaco en Assets/Art/Nivel3_DeadForest/Piezas/<grupo>/<nombre>.png; el importador de Unity
(Assets/Editor/Level3/ForestArt.cs) les asigna el PPU de su grupo, el pivote y el filtro Point.

Uso: python Tools/art/prepare_forest_art.py
"""
from pathlib import Path

from PIL import Image

ROOT = Path(__file__).resolve().parents[2]
DAY = ROOT / "Assets/Art/Nivel3_DeadForest/Day"
OUT = ROOT / "Assets/Art/Nivel3_DeadForest/Piezas"

FOREGROUND = "Gemini_Generated_Image_9xjfse9xjfse9xjf.png"
PROPS = "Gemini_Generated_Image_i6ncj5i6ncj5i6nc.png"
BRIDGE = "Gemini_Generated_Image_ncoxiincoxiincox.png"
TERRAIN = "Gemini_Generated_Image_ne7fqxne7fqxne7f.png"

# (hoja, grupo, nombre, caja (x0, y0, x1, y1) en píxeles de la hoja, recortar al contenido)
PIECES = [
    # Foreground: dos ramas superiores (la B con lianas colgantes) y dos montículos inferiores.
    (FOREGROUND, "Foreground", "FG_Rama_A", (64, 64, 976, 776), True),
    (FOREGROUND, "Foreground", "FG_Rama_B_Lianas", (1336, 64, 2240, 804), True),
    (FOREGROUND, "Foreground", "FG_Monticulo_A", (64, 924, 1088, 1664), True),
    (FOREGROUND, "Foreground", "FG_Monticulo_B", (1212, 924, 2240, 1664), True),
    # Props: rocas, vegetación seca, hongos mutados y huesos.
    (PROPS, "Props", "Roca_S", (480, 212, 672, 356), True),
    (PROPS, "Props", "Roca_M", (924, 176, 1268, 356), True),
    (PROPS, "Props", "Roca_L", (1468, 76, 1900, 356), True),
    (PROPS, "Props", "Maleza_Hierba", (480, 492, 660, 644), True),
    (PROPS, "Props", "Maleza_Arbusto", (936, 432, 1280, 644), True),
    (PROPS, "Props", "Maleza_Espinas", (1488, 472, 1880, 644), True),
    (PROPS, "Props", "Hongos_S", (488, 812, 668, 984), True),
    (PROPS, "Props", "Hongos_M", (924, 788, 1296, 988), True),
    (PROPS, "Props", "Hongos_L", (1548, 756, 1828, 988), True),
    (PROPS, "Props", "Huesos_Craneo_Cuernos", (408, 1076, 736, 1288), True),
    (PROPS, "Props", "Huesos_Craneo", (960, 1104, 1252, 1288), True),
    (PROPS, "Props", "Huesos_Craneo_Lobo", (1564, 1100, 1812, 1288), True),
    (PROPS, "Props", "Huesos_Craneo_Grande", (400, 1364, 752, 1652), True),
    (PROPS, "Props", "Huesos_Costillar", (896, 1448, 1316, 1648), True),
    (PROPS, "Props", "Huesos_Craneo_Ave", (1568, 1472, 1800, 1652), True),
    # Kit del puente: tablero (extremo izquierdo, dos centros, extremo derecho con el pestillo), cremallera,
    # emisor con la boquilla, receptor, cabrestante del seguro (abierto / bloqueado) y la placa de presión.
    (BRIDGE, "Puente", "Tablero_Extremo_Izq", (136, 204, 584, 484), True),
    (BRIDGE, "Puente", "Tablero_Centro_A", (680, 204, 1104, 484), True),
    (BRIDGE, "Puente", "Tablero_Centro_B", (1200, 204, 1620, 484), True),
    (BRIDGE, "Puente", "Tablero_Extremo_Der", (1720, 204, 2232, 484), True),
    (BRIDGE, "Puente", "Cremallera", (76, 780, 500, 992), True),
    (BRIDGE, "Puente", "Emisor", (568, 732, 1060, 1044), True),
    (BRIDGE, "Puente", "Receptor", (1152, 732, 1628, 1040), True),
    (BRIDGE, "Puente", "Cabrestante_Abierto", (1720, 760, 1936, 1012), True),
    (BRIDGE, "Puente", "Cabrestante_Bloqueado", (2008, 780, 2240, 1012), True),
    (BRIDGE, "Puente", "Placa_Elevada", (140, 1380, 436, 1536), True),
    (BRIDGE, "Puente", "Placa_Media", (716, 1392, 1012, 1536), True),
    (BRIDGE, "Puente", "Placa_Presionada", (1292, 1412, 1588, 1536), True),
    # Terreno: esquinas (borde superior + borde vertical), borde vertical sin franja, columnas de escalón y rellenos.
    (TERRAIN, "Terreno", "Escalon_Columna_Izq", (0, 36, 457, 500), False),
    (TERRAIN, "Terreno", "Escalon_Columna_Der", (461, 36, 920, 500), False),
    (TERRAIN, "Terreno", "Esquina_Der", (923, 36, 1152, 500), False),
    (TERRAIN, "Terreno", "Esquina_Izq", (1612, 36, 1842, 500), False),
    (TERRAIN, "Terreno", "Borde_Vertical_Der", (1845, 36, 2225, 500), False),
    (TERRAIN, "Terreno", "Relleno_A_Raices", (4, 560, 453, 1012), False),
    (TERRAIN, "Terreno", "Relleno_B_Losas", (465, 560, 915, 1012), False),
    (TERRAIN, "Terreno", "Relleno_C_Raices_Superiores", (927, 560, 1377, 1012), False),
    (TERRAIN, "Terreno", "Relleno_D_Raices", (1389, 560, 1838, 1012), False),
    (TERRAIN, "Terreno", "Relleno_E_Profundo", (1850, 560, 2300, 1012), False),
    # Franja superior transitable (piedras de la cornisa) sacada de las dos esquinas, sin sus bordes irregulares.
    (TERRAIN, "Terreno", "Superficie_A", (923, 38, 1104, 94), False),
    (TERRAIN, "Terreno", "Superficie_B", (1662, 38, 1842, 94), False),
]


def trim(img: Image.Image) -> Image.Image:
    box = img.getchannel("A").point(lambda a: 255 if a > 12 else 0).getbbox()
    return img.crop(box) if box else img


EDGE_PX = 115  # 1 u con el PPU del terreno (115)
LEDGE_PX = 150  # alto de las plataformas flotantes (1,3 u)


def jagged_bottom(img: Image.Image, seed: int) -> Image.Image:
    """Recorta el borde inferior en escalones de 4 px para que la plataforma no termine en línea recta."""
    import random

    rnd = random.Random(seed)
    out = img.copy()
    alpha = out.getchannel("A")
    px = alpha.load()
    w, h = out.size
    depth = 0
    for x0 in range(0, w, 8):
        depth = max(0, min(34, depth + rnd.randint(-8, 8)))
        for x in range(x0, min(w, x0 + 8)):
            for y in range(h - depth, h):
                px[x, y] = 0
    out.putalpha(alpha)
    return out


def derived(group_dir: Path) -> None:
    """Bordes de 1 u (pared izquierda/derecha con su franja superior) y piezas de plataforma flotante."""
    left = Image.open(group_dir / "Esquina_Izq.png")
    right = Image.open(group_dir / "Esquina_Der.png")
    fill = Image.open(group_dir / "Relleno_A_Raices.png")
    cap = Image.open(group_dir / "Superficie_A.png")
    edge_l = left.crop((0, 0, EDGE_PX, left.height))
    edge_r = right.crop((right.width - EDGE_PX, 0, right.width, right.height))
    edge_l.save(group_dir / "Borde_Izq.png")
    edge_r.save(group_dir / "Borde_Der.png")
    jagged_bottom(edge_l.crop((0, 0, EDGE_PX, LEDGE_PX)), 3).save(group_dir / "Saliente_Izq.png")
    jagged_bottom(edge_r.crop((0, 0, EDGE_PX, LEDGE_PX)), 7).save(group_dir / "Saliente_Der.png")
    centre = fill.crop((0, 0, cap.width, LEDGE_PX)).copy()
    centre.alpha_composite(cap, (0, 0))
    jagged_bottom(centre, 11).save(group_dir / "Saliente_Centro.png")
    print("Terreno: Borde_Izq/Der, Saliente_Izq/Der/Centro")


def acid() -> None:
    """Ácido: franja de superficie repetible y fondo, sacados del residuo verde del Nivel 2 (sin arte nuevo)."""
    src = Image.open(ROOT / "Assets/Art/Nivel2_Ciudad/FX/FX_Residuo_184_Verde.png").convert("RGBA")
    strip = src.crop((20, 0, 164, src.height))
    alpha = strip.getchannel("A").point(lambda a: 255 if a > 96 else 0)
    strip.putalpha(alpha)
    target = OUT / "Acido"
    target.mkdir(parents=True, exist_ok=True)
    strip.save(target / "Acido_Superficie.png")
    # Color del cuerpo del líquido: el más frecuente de la mitad inferior de la franja.
    body = strip.crop((0, strip.height - 8, strip.width, strip.height)).getcolors(4096)
    colour = max(body, key=lambda c: c[0])[1]
    Image.new("RGBA", (32, 32), colour).save(target / "Acido_Fondo.png")
    print(f"Acido: superficie {strip.size}, fondo {colour}")


BAYER4 = [[0, 8, 2, 10], [12, 4, 14, 6], [3, 11, 1, 9], [15, 7, 13, 5]]

# Lados donde el dibujo del foreground llega al borde de la hoja (corte recto): se funden con un tramado.
FADES = {
    "FG_Rama_A": ("left", "top"),
    "FG_Rama_B_Lianas": ("right", "top"),
    "FG_Monticulo_A": ("left",),
    "FG_Monticulo_B": ("right",),
}
FADE_PX = 96


def dither_fade(path: Path, sides) -> None:
    img = Image.open(path).convert("RGBA")
    alpha = img.getchannel("A")
    px = alpha.load()
    w, h = img.size
    for y in range(h):
        for x in range(w):
            if px[x, y] == 0:
                continue
            d = FADE_PX
            if "left" in sides:
                d = min(d, x)
            if "right" in sides:
                d = min(d, w - 1 - x)
            if "top" in sides:
                d = min(d, y)
            if d >= FADE_PX:
                continue
            # Bloques de 4 px (un píxel del arte) para que el tramado siga la rejilla del pixel art.
            threshold = BAYER4[(y // 4) % 4][(x // 4) % 4] / 16.0
            if d / FADE_PX < threshold:
                px[x, y] = 0
    img.putalpha(alpha)
    img.save(path)


def main() -> None:
    acid()
    sheets = {}
    for sheet, group, name, box, crop_to_content in PIECES:
        if sheet not in sheets:
            sheets[sheet] = Image.open(DAY / sheet).convert("RGBA")
        piece = sheets[sheet].crop(box)
        if crop_to_content:
            piece = trim(piece)
        # Alfa binaria: el arte es pixel art con filtro Point; los bordes semitransparentes del generador se limpian.
        alpha = piece.getchannel("A").point(lambda a: 255 if a > 96 else 0)
        piece.putalpha(alpha)
        target = OUT / group / f"{name}.png"
        target.parent.mkdir(parents=True, exist_ok=True)
        piece.save(target)
        if name in FADES:
            dither_fade(target, FADES[name])
        print(f"{group}/{name}: {piece.size[0]}x{piece.size[1]}")
    derived(OUT / "Terreno")


if __name__ == "__main__":
    main()
