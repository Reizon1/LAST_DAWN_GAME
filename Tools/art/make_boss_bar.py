"""Barra de vida del jefe del Nivel 3 (El Padre de los Gusanos).

Genera en Assets/Art/Nivel3_DeadForest/Jefe/UI:
  BossBar_Frame.png  marco de 20x17 px para 9-slice en mosaico, con los grises del propio jefe: negro, línea de
                     hueso y una púa encima que se repite a lo largo de la barra (como el lomo del gusano).
  BossBar_Back.png   fondo del hueco (rojo muy oscuro, a juego con el cielo del bosque).
  BossBar_Fill.png   relleno ácido de 4x6 px (alto exacto del hueco) con brillo arriba y sombra abajo (verde del escupitajo).
Uso: python Tools/art/make_boss_bar.py
"""
from pathlib import Path

from PIL import Image

ROOT = Path(__file__).resolve().parents[2]
JEFE = ROOT / "Assets/Art/Nivel3_DeadForest/Jefe"
OUT = JEFE / "UI"

INK = (20, 16, 18, 255)        # contorno
BONE = (168, 165, 150, 255)    # línea clara (gris hueso del jefe)
BONE_DARK = (98, 100, 90, 255)
INNER = (42, 36, 38, 255)
BACK = (43, 20, 24, 255)
FILL = [(214, 226, 140, 255), (168, 196, 76, 255), (140, 170, 60, 255), (122, 150, 52, 255), (96, 120, 40, 255), (66, 84, 28, 255)]


SPIKE_ROWS = 5


def frame() -> Image.Image:
    """20x17: 5 filas de púa encima y 12 de marco. 9-slice en mosaico: izq/der/abajo 4 px, arriba 9 px, así que la
    púa del tramo central se repite cada 12 px a lo largo de toda la barra."""
    w, h = 20, 12
    top = SPIKE_ROWS
    im = Image.new("RGBA", (w, h + top), (0, 0, 0, 0))
    px = im.load()
    for x in range(w):
        for y in range(h):
            edge = min(x, y, w - 1 - x, h - 1 - y)
            colour = {0: INK, 1: BONE if y <= h // 2 else BONE_DARK, 2: INK, 3: INNER}.get(edge)
            if colour:
                px[x, y + top] = colour
    for x, y in [(0, 0), (w - 1, 0), (0, h - 1), (w - 1, h - 1)]:
        px[x, y + top] = (0, 0, 0, 0)
    for x, y in [(1, 1), (w - 2, 1), (1, h - 2), (w - 2, h - 2)]:
        px[x, y + top] = INK
    # Púa de hueso (como las del lomo del jefe), centrada en el tramo que se repite.
    # Púa curva de hueso (5 px de alto), centrada en el tramo que se repite.
    spike = ["....o.",
             "...ob.",
             "..obbo",
             ".obbdo",
             "obbddo"]
    colours = {"o": INK, "b": BONE, "d": BONE_DARK}
    for y, row in enumerate(spike):
        for x, ch in enumerate(row):
            if ch in colours:
                px[7 + x, y] = colours[ch]
    return im


def main() -> None:
    OUT.mkdir(parents=True, exist_ok=True)
    frame().save(OUT / "BossBar_Frame.png")
    Image.new("RGBA", (4, 4), BACK).save(OUT / "BossBar_Back.png")
    fill = Image.new("RGBA", (4, len(FILL)))
    for y, colour in enumerate(FILL):
        for x in range(4):
            fill.putpixel((x, y), colour)
    fill.save(OUT / "BossBar_Fill.png")
    print("ok", OUT)


if __name__ == "__main__":
    main()
