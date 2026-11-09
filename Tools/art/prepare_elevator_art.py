"""
Prepara el arte del ascensor y del puzle final (sección 6) del Nivel 1.

Los originales son JPG sin canal alfa: el damero de «transparencia» está pintado dentro de la imagen.
Este script:
  1. Estima la rejilla del damero (periodo y fase) en cada imagen.
  2. Marca como fondo las celdas uniformes que siguen el patrón, por inundación desde el borde
     (con referencia de color local, para tolerar degradados), y también los huecos interiores grandes.
  3. Refina los píxeles de las celdas mixtas (borde del sprite) y limpia islas y halos.
  4. Recorta cada pieza por su caja (PIECES) y la guarda como PNG con alfa.

Uso:  python -I Tools/art/prepare_elevator_art.py [carpeta_origen] [carpeta_destino]
Por defecto lee Tools/art/source/ascensor y escribe en Assets/Art/Nivel1_Bunker/Capas/Ascensor.
"""
import json
import os
import sys
from collections import deque

import numpy as np
from PIL import Image, ImageDraw
from scipy import ndimage as ndi

ROOT = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
SRC = os.path.join(ROOT, "Tools", "art", "source", "ascensor")
DST = os.path.join(ROOT, "Assets", "Art", "Nivel1_Bunker", "Capas", "Ascensor")

BASE_PERIOD = 1376 / 120.0  # el damero de los originales mide 11,47 px o el doble

# Piezas por archivo: nombre -> caja (x0, y0, x1, y1) en píxeles del original, o None para «todo lo opaco».
# Cada caja se recorta después a su contenido opaco.
PIECES = {
    "ascensor.jpg": {"PG_Ascensor_Plataforma": None},
    "contrapeso.jpg": {
        "PG_Placa_Arriba": (120, 330, 640, 580),
        "PG_Placa_Pulsada": (750, 400, 1260, 580),
    },
    "palanca.jpg": {
        "PG_Palanca_Reposo": (220, 50, 530, 680),
        "PG_Palanca_Activa": (700, 360, 1240, 680),
    },
    "peso.jpg": {
        "PG_Polea": (480, 20, 820, 340),
        "PG_Contrapeso": (690, 455, 900, 730),
    },
    "puerta.jpg": {
        "PG_Puerta_Cerrada": (40, 210, 450, 710),
        "PG_Puerta_Abriendo": (480, 90, 900, 710),
        "PG_Puerta_Abierta": (925, 15, 1345, 710),
    },
    "maquinariaintermedia.jpg": {"MG_Hueco_Estructura": None},
    "elementos.jpg": {
        "PG_Cadena_Horizontal": (40, 50, 345, 95),
        "PG_Bloque_Poleas": (700, 410, 840, 555),
        "PG_Gancho": (970, 50, 1060, 210),
        "PG_Cable_Tenso": (405, 225, 810, 275),
    },
    "primerplano.jpg": {
        "FG_Tuberias_Codo": (0, 0, 300, 215),
        "FG_Cables_Colgantes": (360, 0, 610, 270),
        "FG_Viga_Cruz": (780, 15, 1360, 235),
        "FG_Lampara_Jaula": (650, 290, 715, 385),
        "FG_Caja_Electrica": (1150, 630, 1290, 725),
        "PG_Cadena_Vertical": (1012, 395, 1032, 660),
    },
}


# Contornos a mano (píxeles del original) para piezas sobre fondo pizarra: ahí el color no separa fondo y
# sprite, así que el alfa de la pieza es exactamente este polígono.
MASKS = {
    "PG_Placa_Arriba": [(200, 361), (546, 361), (609, 414), (609, 451), (555, 451), (555, 482), (567, 482),
                        (610, 536), (610, 561), (139, 561), (139, 536), (185, 482), (195, 482), (195, 451),
                        (142, 451), (142, 414)],
    "PG_Placa_Pulsada": [(820, 434), (1181, 434), (1235, 487), (1235, 561), (766, 561), (771, 487)],
}

def edge_positions(lum, axis):
    """Posiciones de los saltos de color en filas (axis 0) o columnas (axis 1) de una banda de 40 px del borde."""
    h, w = lum.shape
    pos = []
    lines = list(range(1, 40, 3)) + list(range((h if axis == 0 else w) - 40, (h if axis == 0 else w) - 1, 3))
    for r in lines:
        line = lum[r, :] if axis == 0 else lum[:, r]
        d = np.abs(np.diff(line))
        pos.extend((np.where(d > 12)[0] + 1.0).tolist())
    return np.array(pos)


def phase_for(pos, per):
    """Fase circular de los saltos para un periodo dado."""
    ang = np.exp(2j * np.pi * pos / per)
    return (np.angle(ang.mean()) / (2 * np.pi) * per) % per


def checker_mask(rgb):
    """Máscara booleana de fondo (True = damero).

    Si todo el damero tiene celdas de 22,9 px (rejilla coherente en ambos ejes), se usa esa rejilla con la
    prueba estricta de contraste: hace falta en los fondos pizarra, casi del color del sprite. Si no (algunas
    imágenes mezclan celdas de 11,5 y 22,9 px), se usa la rejilla fina con la prueba permisiva: basta en los
    fondos grises, que no se parecen al sprite.
    """
    lum = rgb.mean(2)
    px, py = edge_positions(lum, 0), edge_positions(lum, 1)
    big = BASE_PERIOD * 2
    coherent = min(abs(np.exp(2j * np.pi * px / big).mean()), abs(np.exp(2j * np.pi * py / big).mean())) > 0.9
    per = big if coherent else BASE_PERIOD
    return checker_mask_for(rgb, per, phase_for(px, per), phase_for(py, per), strict=coherent)


def checker_mask_for(rgb, per, ph_x, ph_y, strict):
    h, w, _ = rgb.shape
    xs = np.arange(w)
    ys = np.arange(h)
    cx = np.floor((xs - ph_x) / per).astype(int) + 1
    cy = np.floor((ys - ph_y) / per).astype(int) + 1
    nx, ny = cx.max() + 1, cy.max() + 1
    par = (np.add.outer(np.arange(ny), np.arange(nx)) % 2)

    # Estadísticas por celda (interior reducido 2 px para evitar la mezcla JPG del borde).
    mean = np.zeros((ny, nx, 3))
    std = np.full((ny, nx), 999.0)
    for j in range(ny):
        y0 = max(int(np.ceil(ph_y + (j - 1) * per)) + 2, 0)
        y1 = min(int(np.floor(ph_y + j * per)) - 2, h - 1)
        if y1 <= y0:
            continue
        for i in range(nx):
            x0 = max(int(np.ceil(ph_x + (i - 1) * per)) + 2, 0)
            x1 = min(int(np.floor(ph_x + i * per)) - 2, w - 1)
            if x1 <= x0:
                continue
            cell = rgb[y0:y1 + 1, x0:x1 + 1].reshape(-1, 3)
            mean[j, i] = cell.mean(0)
            std[j, i] = cell.std(0).max()
    uniform = std < 7.0
    lumc = mean.mean(2)

    def contrast_ok(j, i):
        # El fondo alterna claro/oscuro: al menos una vecina uniforme debe contrastar. En modo estricto,
        # todas, o tres de las cuatro (una superficie plana del sprite tiene vecinas de su mismo color).
        contrast, similar = 0, 0
        for dj, di in ((0, 1), (1, 0), (0, -1), (-1, 0)):
            jj, ii = j + dj, i + di
            if 0 <= jj < ny and 0 <= ii < nx and uniform[jj, ii]:
                if abs(lumc[jj, ii] - lumc[j, i]) > 15:
                    contrast += 1
                else:
                    similar += 1
        if not strict:
            return contrast > 0
        # Estricto: una celda junto a una superficie plana del sprite aún vale si contrasta por tres lados.
        return contrast > 0 and (similar == 0 or contrast >= 3)

    # Inundación desde el borde con referencia local de la misma paridad.
    bg = np.zeros((ny, nx), bool)
    q = deque()
    for j in range(ny):
        for i in range(nx):
            if (j in (0, ny - 1) or i in (0, nx - 1)) and uniform[j, i]:
                bg[j, i] = True
                q.append((j, i))
    while q:
        j, i = q.popleft()
        for dj, di in ((0, 1), (1, 0), (0, -1), (-1, 0)):
            jj, ii = j + dj, i + di
            if not (0 <= jj < ny and 0 <= ii < nx) or bg[jj, ii] or not uniform[jj, ii]:
                continue
            ref = None
            for rj, ri in ((jj - 1, ii - 1), (jj - 1, ii + 1), (jj + 1, ii - 1), (jj + 1, ii + 1),
                           (jj - 2, ii), (jj + 2, ii), (jj, ii - 2), (jj, ii + 2)):
                if 0 <= rj < ny and 0 <= ri < nx and bg[rj, ri]:
                    ref = mean[rj, ri]
                    break
            if ref is None or np.abs(mean[jj, ii] - ref).max() > 10 or not contrast_ok(jj, ii):
                continue
            bg[jj, ii] = True
            q.append((jj, ii))

    # Huecos interiores: celdas uniformes con colores del damero y patrón alterno, en grupos grandes.
    palette = [mean[bg & (par == k)] for k in (0, 1)]
    palette = [p for p in palette if len(p)]
    cand = np.zeros_like(bg)
    for j in range(ny):
        for i in range(nx):
            if bg[j, i] or not uniform[j, i] or not contrast_ok(j, i):
                continue
            if any(np.min(np.abs(p - mean[j, i]).max(1)) < 6 for p in palette):
                cand[j, i] = True
    lab, n = ndi.label(cand)
    for k in range(1, n + 1):
        comp = lab == k
        if comp.sum() >= 3:
            bg |= comp

    # Celdas mixtas: colores esperados (misma paridad y opuesta) a partir de las celdas de fondo vecinas.
    expected = np.zeros((ny, nx, 3))
    other = np.zeros((ny, nx, 3))
    has = np.zeros((ny, nx), bool)
    for j in range(ny):
        for i in range(nx):
            if bg[j, i]:
                continue
            same, opp = [], []
            for dj in (-2, -1, 0, 1, 2):
                for di in (-2, -1, 0, 1, 2):
                    a, b = j + dj, i + di
                    if 0 <= a < ny and 0 <= b < nx and bg[a, b]:
                        (same if (dj + di) % 2 == 0 else opp).append(mean[a, b])
            if same and opp:
                expected[j, i] = np.mean(same, 0)
                other[j, i] = np.mean(opp, 0)
                has[j, i] = True

    gy = cy[:, None].clip(0, ny - 1)
    gx = cx[None, :].clip(0, nx - 1)
    mask = bg[gy, gx]
    ecell, ocell, hcell = expected[gy, gx], other[gy, gx], has[gy, gx]
    # La mezcla del borde de celda cae en el segmento entre los dos colores del damero.
    seg = ocell - ecell
    t = (((rgb - ecell) * seg).sum(2) / np.maximum((seg * seg).sum(2), 1)).clip(0, 1)
    dist = np.abs(rgb - (ecell + seg * t[..., None])).max(2)
    near_e = np.abs(rgb - ecell).max(2)
    fx = ((xs - ph_x) / per) % 1.0
    fy = ((ys - ph_y) / per) % 1.0
    edge = (np.minimum(fx, 1 - fx)[None, :] * per < 2.2) | (np.minimum(fy, 1 - fy)[:, None] * per < 2.2)
    tol = 13
    refine = hcell & ((near_e < tol) | (edge & (dist < 12)))
    if strict:
        # Con fondo pizarra el sprite tiene colores entre los dos del damero: cualquier prueba de color por
        # píxel lo agujerea. Solo cuentan las celdas enteras; el contorno fino se recorta con MASKS.
        refine[:] = False
    # Solo cuentan los píxeles refinados conectados al fondo (evita agujeros en superficies del mismo color).
    lab, _ = ndi.label(mask | refine)
    touching = np.unique(lab[mask])
    out = np.isin(lab, touching[touching > 0])
    # Líneas finas sueltas en la junta de las celdas (mezcla del JPG): apertura morfológica solo en esa franja.
    opaque = ~out
    opened = ndi.binary_opening(opaque, structure=np.ones((3, 3), bool))
    opaque = np.where(edge & hcell, opened, opaque)
    return ~opaque


def clean(opaque):
    """Quita islas opacas pequeñas, rellena agujeros pequeños y erosiona 1 px el halo del JPG."""
    lab, n = ndi.label(opaque)
    keep = opaque
    if n:
        sizes = ndi.sum(opaque, lab, range(1, n + 1))
        keep = np.isin(lab, np.where(sizes >= 60)[0] + 1)
    holes = ~keep
    lab, n = ndi.label(holes)
    if n:
        sizes = ndi.sum(holes, lab, range(1, n + 1))
        keep = keep | np.isin(lab, np.where(sizes < 30)[0] + 1)
    return ndi.binary_erosion(keep, iterations=1, border_value=0)


# Piezas con estados (se intercambian en juego): se rellenan a los lados para que el centro de su base
# quede en el centro del lienzo; con pivote abajo-centro, cambiar de estado no desplaza la base.
BASE_CENTERED = ("PG_Placa_", "PG_Palanca_", "PG_Puerta_")


def center_base(img):
    a = np.asarray(img.getchannel("A")) > 0
    rows = np.where(a.any(1))[0]
    bottom = a[rows[-1] - 7:rows[-1] + 1]
    xs = np.where(bottom.any(0))[0]
    anchor = (xs.min() + xs.max()) / 2.0  # centro de la base (la fila inferior es el zócalo)
    w, h = img.size
    half = int(np.ceil(max(anchor, w - anchor)))
    out = Image.new("RGBA", (half * 2, h), (0, 0, 0, 0))
    out.paste(img, (int(round(half - anchor)), 0))
    return out


def crop(img, box):
    if box is not None:
        img = img.crop(box)
    bbox = img.getchannel("A").getbbox()
    return img.crop(bbox) if bbox else img


def main():
    src = sys.argv[1] if len(sys.argv) > 1 else SRC
    dst = sys.argv[2] if len(sys.argv) > 2 else DST
    os.makedirs(dst, exist_ok=True)
    report = {}
    for name, pieces in PIECES.items():
        rgb = np.asarray(Image.open(os.path.join(src, name)).convert("RGB")).astype(float)
        keep = clean(~checker_mask(rgb))
        rgba = np.dstack([rgb.astype(np.uint8), (keep * 255).astype(np.uint8)])
        full = Image.fromarray(rgba, "RGBA")
        for piece, box in pieces.items():
            img = full
            if piece in MASKS:
                poly = Image.new("L", full.size, 0)
                ImageDraw.Draw(poly).polygon(MASKS[piece], fill=255)
                img = full.copy()
                img.putalpha(poly)
            out = crop(img, box)
            if piece.startswith(BASE_CENTERED):
                out = center_base(out)
            out.save(os.path.join(dst, piece + ".png"))
            report[piece] = {"source": name, "size": list(out.size)}
    with open(os.path.join(dst, "piezas.json"), "w", encoding="utf-8") as f:
        json.dump(report, f, indent=2, ensure_ascii=False)
    for k, v in report.items():
        print(k, v["size"], "<-", v["source"])


if __name__ == "__main__":
    main()
