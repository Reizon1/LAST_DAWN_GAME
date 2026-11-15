"""
Prepara el arte del Nivel 2 (La Ciudad Muerta) a partir de Docs/NIVEL2. Los originales no se tocan.

Qué hace:
1. Hojas de piezas (Playground y Foreground de los sectores 1 a 3): cada imagen es una hoja con muchas piezas
   separadas por transparencia. El alfa llega casi opaco (250-253) con ruido de 1-2 alrededor: se binariza
   (>= 128 opaco) y cada pieza se recorta por componentes conexas en su propio PNG:
   Assets/Art/Nivel2_Ciudad/Piezas/<Hoja>/<Hoja>_NN.png (NN = orden de lectura: filas de arriba abajo).
2. Far Background: tira opaca de la ciudad al atardecer con los bordes fundidos para repetirse sin costura.
3. Midground: siluetas de edificios (sector 1) y calle de edificios (sector 2) con el alfa binarizado.
4. Enemigos (Slime, Bat y Mimic = Alfa): se copian tal cual, con sus nombres originales.
5. Opcional: hoja de contactos numerada de cada hoja de piezas para elegirlas (segundo argumento).

6. Grietas de los avisos de derrumbe (FX/FX_Grietas.png), dibujadas por código.

Uso: python -I Tools/art/prepare_city_art.py [carpeta_de_contactos]   (--fx: solo las grietas)
"""
import json
import os
import shutil
import sys

import numpy as np
from PIL import Image, ImageDraw
from scipy import ndimage

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
SRC = os.path.join(ROOT, "Docs", "NIVEL2")
OUT = os.path.join(ROOT, "Assets", "Art", "Nivel2_Ciudad")

# Hoja de origen -> nombre corto de la hoja en el proyecto.
SHEETS = {
    "nivel2sector1playground.png": "S1_PG",
    "nivel2sector1foreground.png": "S1_FG",
    "nivel2sector2playground.png": "S2_PG",
    "nivel2sector3distritodestruido.png": "S3_PG",
}
MIDGROUND = {
    "nivel2sector1midground.png": "MG_Siluetas_S1",
    "nivel2sector2callesabandonasdasmidground.png": "MG_Calles_S2",
}
FAR = ("nivel2sector1farBackground.png", "BG_Ciudad_Atardecer")
ENEMIES = ("Slime", "Bat", "Mimic")

ALPHA_CUT = 128
MIN_AREA = 250          # píxeles opacos mínimos de una pieza (descarta motas sueltas)
JOIN_GAP = 4            # píxeles: fragmentos más cerca que esto pertenecen a la misma pieza
BLEND = 160             # píxeles de fundido de los bordes del Far Background


def binary_alpha(img):
    a = np.array(img.convert("RGBA"))
    a[:, :, 3] = np.where(a[:, :, 3] >= ALPHA_CUT, 255, 0)
    return a


def slice_sheet(path, short):
    rgba = binary_alpha(Image.open(path))
    mask = rgba[:, :, 3] > 0
    joined = ndimage.binary_dilation(mask, iterations=JOIN_GAP)
    labels, count = ndimage.label(joined)
    boxes = ndimage.find_objects(labels)
    pieces = []
    for i, sl in enumerate(boxes, start=1):
        own = (labels[sl] == i) & mask[sl]
        if own.sum() < MIN_AREA:
            continue
        ys, xs = np.nonzero(own)
        y0, y1 = sl[0].start + ys.min(), sl[0].start + ys.max() + 1
        x0, x1 = sl[1].start + xs.min(), sl[1].start + xs.max() + 1
        crop = rgba[y0:y1, x0:x1].copy()
        keep = (labels[y0:y1, x0:x1] == i) & mask[y0:y1, x0:x1]
        crop[:, :, 3] = np.where(keep, 255, 0)
        pieces.append({"box": (int(x0), int(y0), int(x1), int(y1)), "img": crop})

    # Orden de lectura: filas (por el centro vertical, con tolerancia) y, dentro de cada fila, de izquierda a derecha.
    pieces.sort(key=lambda p: (p["box"][1] + p["box"][3]) / 2)
    rows, current, row_y = [], [], None
    for p in pieces:
        cy = (p["box"][1] + p["box"][3]) / 2
        h = p["box"][3] - p["box"][1]
        if row_y is not None and cy - row_y > max(40, h * 0.6):
            rows.append(current)
            current = []
        if not current:
            row_y = cy
        current.append(p)
    if current:
        rows.append(current)
    ordered = [p for r in rows for p in sorted(r, key=lambda q: q["box"][0])]

    out_dir = os.path.join(OUT, "Piezas", short)
    os.makedirs(out_dir, exist_ok=True)
    index = {}
    for n, p in enumerate(ordered, start=1):
        name = f"{short}_{n:02d}"
        Image.fromarray(p["img"], "RGBA").save(os.path.join(out_dir, name + ".png"))
        x0, y0, x1, y1 = p["box"]
        index[name] = {"w": x1 - x0, "h": y1 - y0, "x": x0, "y": y0}
    return index


def contact_sheet(short, index, folder):
    cell, cols = 150, 10
    names = list(index)
    rows = (len(names) + cols - 1) // cols
    sheet = Image.new("RGB", (cols * cell, rows * cell), (40, 160, 175))
    draw = ImageDraw.Draw(sheet)
    for i, name in enumerate(names):
        img = Image.open(os.path.join(OUT, "Piezas", short, name + ".png"))
        s = min((cell - 16) / img.width, (cell - 26) / img.height, 1.0)
        thumb = img.resize((max(1, int(img.width * s)), max(1, int(img.height * s))), Image.NEAREST)
        cx, cy = (i % cols) * cell, (i // cols) * cell
        sheet.paste(thumb, (cx + 8, cy + 20), thumb)
        draw.text((cx + 4, cy + 3), f"{name[-2:]} {index[name]['w']}x{index[name]['h']}", fill=(255, 255, 255))
        draw.rectangle((cx, cy, cx + cell - 1, cy + cell - 1), outline=(20, 90, 100))
    sheet.save(os.path.join(folder, f"contactos_{short}.png"))


def seamless_far(path, name):
    img = np.array(Image.open(path).convert("RGB")).astype(np.float32)
    w = img.shape[1]
    # Se funde el final con el principio: la tira resultante mide w - BLEND y se repite sin costura.
    t = np.linspace(0.0, 1.0, BLEND)[None, :, None]
    head = img[:, :BLEND]
    tail = img[:, w - BLEND:]
    blended = tail * (1 - t) + head * t
    out = np.concatenate([img[:, BLEND:w - BLEND], blended], axis=1)
    d = os.path.join(OUT, "Capas")
    os.makedirs(d, exist_ok=True)
    Image.fromarray(np.clip(out, 0, 255).astype(np.uint8), "RGB").convert("RGBA").save(os.path.join(d, name + ".png"))


def cracks():
    """Grietas para los avisos de derrumbe (FX/FX_Grietas.png, 128x128): líneas quebradas oscuras con borde claro."""
    rnd = np.random.default_rng(7)
    img = Image.new("RGBA", (128, 128), (0, 0, 0, 0))
    d = ImageDraw.Draw(img)
    for _ in range(7):
        x, y = rnd.uniform(20, 108), rnd.uniform(10, 40)
        angle = rnd.uniform(1.2, 1.9)
        for _ in range(9):
            nx = x + np.cos(angle) * rnd.uniform(6, 13)
            ny = y + np.sin(angle) * rnd.uniform(6, 13)
            d.line((x + 1, y, nx + 1, ny), fill=(150, 110, 90, 200), width=1)
            d.line((x, y, nx, ny), fill=(20, 10, 10, 255), width=2)
            if rnd.uniform() < 0.3:
                bx, by = nx + rnd.uniform(-10, 10), ny + rnd.uniform(4, 10)
                d.line((nx, ny, bx, by), fill=(25, 12, 12, 255), width=1)
            x, y = nx, ny
            angle += rnd.uniform(-0.6, 0.6)
    out = os.path.join(OUT, "FX")
    os.makedirs(out, exist_ok=True)
    img.save(os.path.join(out, "FX_Grietas.png"))


def main():
    if "--fx" in sys.argv:
        cracks()
        return
    contacts = sys.argv[1] if len(sys.argv) > 1 else None
    report = {}
    for src, short in SHEETS.items():
        index = slice_sheet(os.path.join(SRC, src), short)
        report[short] = index
        print(f"{short}: {len(index)} piezas")
        if contacts:
            os.makedirs(contacts, exist_ok=True)
            contact_sheet(short, index, contacts)

    capas = os.path.join(OUT, "Capas")
    os.makedirs(capas, exist_ok=True)
    for src, name in MIDGROUND.items():
        Image.fromarray(binary_alpha(Image.open(os.path.join(SRC, src))), "RGBA").save(os.path.join(capas, name + ".png"))
    seamless_far(os.path.join(SRC, FAR[0]), FAR[1])

    for folder in ENEMIES:
        dst = os.path.join(OUT, "Enemigos", folder)
        os.makedirs(dst, exist_ok=True)
        for f in sorted(os.listdir(os.path.join(SRC, folder))):
            if f.lower().endswith(".png"):
                shutil.copy2(os.path.join(SRC, folder, f), os.path.join(dst, f))

    cracks()
    with open(os.path.join(OUT, "Piezas", "piezas.json"), "w", encoding="utf-8") as fh:
        json.dump(report, fh, indent=1)
    print("Listo:", OUT)


if __name__ == "__main__":
    main()
