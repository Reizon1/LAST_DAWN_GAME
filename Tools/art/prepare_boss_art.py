"""Recorta la hoja del jefe del Nivel 3 (El Padre de los Gusanos) en fotogramas sueltos.

Entrada (no se modifica): Assets/Art/Nivel3_DeadForest/jefenivel3.png
Salida: Assets/Art/Nivel3_DeadForest/Jefe/
  Boss_Principal.png              ilustración grande (referencia visual)
  Idle/Boss_Idle_00..05.png       fila 1
  Attack/Boss_Attack_00..04.png   fila 2
  Hurt/Boss_Hurt_00..05.png       fila 3
  Retreat/Boss_Retreat_00..15.png fila 4 (completa, en su orden original)
  Crawl/Boss_Crawl_00..07.png     generados a partir de IDLE (ver crawl())

Todos los fotogramas comparten lienzo y punto de apoyo: el centro de la sombra de la base queda en el mismo píxel
(pivote común), así no hay saltos de posición ni de escala entre animaciones. El alfa se binariza (pixel art de bordes
duros) y los colores no se tocan.
"""
from pathlib import Path

import numpy as np
from PIL import Image
from scipy import ndimage

ROOT = Path(__file__).resolve().parents[2]
SRC = ROOT / "Assets/Art/Nivel3_DeadForest/jefenivel3.png"
OUT = ROOT / "Assets/Art/Nivel3_DeadForest/Jefe"
ALPHA = 128
MIN_AREA = 150
# Las filas de la hoja (por la base de cada fila, en píxeles).
ROWS = [("Idle", 150, 215), ("Attack", 215, 315), ("Hurt", 315, 440), ("Retreat", 440, 520)]
BASE_ROWS = 4          # filas inferiores que definen el punto de apoyo (la sombra del suelo)
MARGIN = 2


def components(alpha):
    lab, _ = ndimage.label(alpha >= ALPHA)
    found = []
    for i, sl in enumerate(ndimage.find_objects(lab)):
        mask = lab[sl] == i + 1
        if mask.sum() < MIN_AREA:
            continue
        found.append((sl, mask))
    return found


def anchor_x(mask):
    """Centro horizontal de las filas más bajas: la sombra de la base (estable aunque el cuerpo se incline)."""
    rows = np.where(mask.any(axis=1))[0]
    bottom = mask[rows[-BASE_ROWS]:rows[-1] + 1]
    cols = np.where(bottom.any(axis=0))[0]
    return (cols[0] + cols[-1]) / 2.0


def cut(img, sl, mask):
    piece = img[sl].copy()
    piece[..., 3] = np.where(mask, 255, 0)
    piece[~mask] = 0
    return piece


def crawl(frame, ax, count=8):
    """
    CRAWL: ola peristáltica que recorre el cuerpo de la cola a la cabeza. Cada columna del cuerpo se desplaza en
    vertical un número entero de píxeles (sin remuestrear ni mezclar colores); la sombra de la base no se mueve.
    El hueco que deja una columna al levantarse se rellena repitiendo su último píxel del cuerpo, como un segmento
    que se estira.
    """
    h, w, _ = frame.shape
    alpha = frame[..., 3] > 0
    rows = np.where(alpha.any(axis=1))[0]
    top, bottom = rows[0], rows[-1]
    keep = bottom - 6                       # por debajo de esta fila: sombra y apoyo, fijos
    cols = np.where(alpha.any(axis=0))[0]
    left, right = cols[0], cols[-1]
    length = right - left
    frames = []
    for f in range(count):
        out = np.zeros_like(frame)
        out[keep:] = frame[keep:]
        phase = f / count * 2 * np.pi
        for x in range(w):
            col = frame[:keep, x]
            if not col[..., 3].any():
                continue
            t = (x - left) / max(1, length)
            # Amplitud mayor en el centro del cuerpo; la ola avanza hacia la cabeza (derecha).
            lift = int(round(2.6 * np.sin(np.pi * t) * max(0.0, np.sin(2 * np.pi * t * 1.5 - phase))))
            # Cabeza: pequeño cabeceo adelante/atrás sincronizado con la ola.
            if t > 0.78:
                lift = int(round(1.2 * np.sin(phase)))
            if lift <= 0:
                out[:keep, x] = col
                continue
            shifted = np.zeros_like(col)
            shifted[:keep - lift] = col[lift:keep]
            # Estira el segmento solo si la columna apoya en la base (cuerpo continuo hasta el suelo): repite su
            # último píxel opaco. Las columnas que cuelgan (cabeza, púas) solo se levantan, sin rellenar.
            opaque = np.where(col[..., 3] > 0)[0]
            last = opaque[-1]
            if last >= keep - 2:
                shifted[last - lift:keep] = col[last]
            out[:keep, x] = shifted
        frames.append(out)
    return frames


def main():
    img = np.array(Image.open(SRC).convert("RGBA"))
    comps = components(img[..., 3])
    comps.sort(key=lambda c: (c[0][0].stop, c[0][1].start))
    main_art = max(comps, key=lambda c: c[1].sum())
    comps.remove(main_art)
    OUT.mkdir(parents=True, exist_ok=True)
    Image.fromarray(cut(img, *main_art)).save(OUT / "Boss_Principal.png")

    groups = {name: [] for name, _, _ in ROWS}
    for sl, mask in comps:
        bottom = sl[0].stop
        name = next(n for n, a, b in ROWS if a <= bottom < b)
        groups[name].append((sl, mask))
    for name in groups:
        groups[name].sort(key=lambda c: c[0][1].start)

    # Lienzo común: extensión máxima a izquierda/derecha del apoyo y altura máxima.
    left = right = height = 0
    for items in groups.values():
        for sl, mask in items:
            ax = anchor_x(mask)
            left = max(left, ax)
            right = max(right, mask.shape[1] - ax)
            height = max(height, mask.shape[0])
    cw = int(np.ceil(left + right)) + 2 * MARGIN
    ch = height + 2 * MARGIN
    pivot_x = int(np.ceil(left)) + MARGIN

    def place(piece, ax):
        canvas = np.zeros((ch, cw, 4), np.uint8)
        x0 = pivot_x - int(round(ax))
        y0 = ch - MARGIN - piece.shape[0]
        canvas[y0:y0 + piece.shape[0], x0:x0 + piece.shape[1]] = piece
        return canvas

    idle_canvases = []
    for name, items in groups.items():
        folder = OUT / name
        folder.mkdir(exist_ok=True)
        for old in folder.glob("*.png"):
            old.unlink()
        for i, (sl, mask) in enumerate(items):
            canvas = place(cut(img, sl, mask), anchor_x(mask))
            Image.fromarray(canvas).save(folder / f"Boss_{name}_{i:02d}.png")
            if name == "Idle":
                idle_canvases.append(canvas)
        print(f"{name}: {len(items)} fotogramas")

    folder = OUT / "Crawl"
    folder.mkdir(exist_ok=True)
    for old in folder.glob("*.png"):
        old.unlink()
    for i, frame in enumerate(crawl(idle_canvases[0], pivot_x)):
        Image.fromarray(frame).save(folder / f"Boss_Crawl_{i:02d}.png")
    print(f"Crawl: 8 fotogramas generados desde Idle_00")
    print(f"lienzo {cw}x{ch}, pivote x={pivot_x}/{cw} ({pivot_x / cw:.4f}), y={MARGIN}/{ch} ({MARGIN / ch:.4f})")


if __name__ == "__main__":
    main()
