# Capas de arte del Nivel 1 (búnker): parallax, Tilemap, luces y niebla

Arte en alta resolución (decisión del usuario, nov. 2026), integrado en las secciones 1 a 6. En la sección 6 se reutilizan el fondo, el suelo y la decoración del búnker y se añade el arte del ascensor y del puzle del contrapeso (ver «Sección 6» al final). La ciudad exterior no se toca.

La escena se genera por código: `Last Dawn/Construir nivel 1` llama a `BunkerArtBuilder.Apply` (`Assets/Editor/Builders/BunkerArtBuilder.cs`). Los cambios hechos a mano en la escena se pierden al reconstruirla: se ajusta el constructor o los prefabs.

## Archivos

| Qué | Dónde |
|---|---|
| Piezas importadas (nombres MG_, PG_, FG_, BG_) | `Assets/Art/Nivel1_Bunker/Capas/{FarBackground,Midground,Playground,Foreground,FX}` |
| Preparación desde el zip (renombra, normaliza tiles, quita la costura del fondo, genera la niebla) | `Tools/art/prepare_bunker_layers.py` |
| Ajustes de importación (PPU, pivote, Point, sin compresión, sin mipmaps) | `Assets/Editor/BunkerLayers.cs` (menú `Last Dawn/Arte/Reimportar capas del búnker`) |
| Tiles y paleta | `Assets/Art/Nivel1_Bunker/Tiles/T_*.asset`, `Assets/Art/Nivel1_Bunker/Paleta_Bunker.prefab` (Window > 2D > Tile Palette) |
| Prefabs de decoración | `Assets/Prefabs/Decor/{Midground,Foreground,Playground}` |
| Parallax | `Assets/Scripts/Environment/ParallaxLayer.cs` |
| Niebla | `Assets/Scripts/Environment/FogLayer.cs` |
| Parpadeo de luces | `Assets/Scripts/Environment/LightFlicker.cs` (ya existía) |
| Post-procesado | `Assets/Settings/PP_Bunker.asset` (viñeta 0,24 y corrección fría) |

## Pixels Per Unit

Referencia: Alex y Eva y el resto del juego a 32 PPU (personaje ≈ 56 px ≈ 1,75 u), cámara Pixel Perfect 640×360.

| Familia | PPU | Motivo |
|---|---|---|
| Far Background | 96 | 768 px = 8 u, la altura interior de las salas |
| Midground | 110 | la cápsula de 328 px mide 3 u |
| Playground | 170 | un tile de 170 px = 1 celda del Tilemap (1 u). Los tiles del zip (169-172 × 179-184 px) se normalizaron a 170×170 |
| Foreground | 100 | algo mayor que el midground: está más cerca de la cámara |
| Niebla | 32 | banda de 128 px = 4 u |

Nota: al ser arte de alta resolución mostrado por una cámara Pixel Perfect de 640×360, cada píxel de pantalla muestrea varios píxeles del arte (filtro Point). Si se nota parpadeo al desplazarse, la solución es reducir las piezas a 32 PPU (opción descartada por ahora).

## Sorting Layers (de atrás hacia delante)

`BackgroundFar` (Far Background) → `Fog_Back` → `Background_Mid` → `BackgroundNear` (estructuras de la sección 6) → `Default` (Playground: Tilemap del suelo) → `Props` → `Characters` (jugadores y enemigos) → `Effects` → `Fog_Front` → `Foreground`.

`Fog_Back` va entre el fondo lejano y el midground (paso 8), para no velar la decoración.

## Parallax

Factor por eje: 0 = se mueve con el mundo, 1 = fijo a la cámara, negativo = primer plano. Velocidad en pantalla respecto al mundo = 1 − factor.

| Capa | Factor | Velocidad en pantalla |
|---|---|---|
| Far Background | 0,92 (repetición infinita) | 0,08 |
| Fog_Back | 0,8 (repetición + deriva) | 0,2 |
| Midground | 0,4 | 0,6 |
| Playground | 0 | 1 |
| Fog_Front | −0,1 | 1,1 |
| Foreground | −0,2 | 1,2 |

Cada pieza de midground y foreground tiene su propio `ParallaxLayer` anclado a su x (limitada al recorrido de la cámara): aparece donde se colocó cuando la cámara pasa por encima.

El eje Y está bloqueado en todas las capas. Para activarlo más adelante (tramos verticales y ascensor): en el `ParallaxLayer` desmarcar **Lock Y** y dar **Factor Y** (normalmente igual al de X), o llamar a `Configure(fx, fy, false, anclaje)`.

Ajuste: constantes `FarFactor`, `MidFactor`, `ForegroundFactor`, `FogBackFactor`, `FogFrontFactor` en `BunkerArtBuilder`, o el campo de cada `ParallaxLayer` (para probar en Play Mode).

## Playground (Tilemap)

- `Level/Playground/Tilemap_Suelo`: suelo (fila y = −1 con superficie, fila y = −2 de relleno), techo (y = 8 y 9) y pared de inicio (x = −1), en las mismas celdas que los bloques anteriores.
- Tilemap Collider 2D (Merge) + Composite Collider 2D (polígonos, sin bordes fantasma) + Rigidbody2D estático, capa Ground.
- Bordes de los abismos de la sección 5: esquinas y franja de peligro. Rejillas y ventilación del suelo en los puntos donde aparecen ratas y cucarachas (sección 3).
- Los obstáculos de la sección 2, los peligros de la sección 5, la mampara y las compuertas conservan su BoxCollider2D: solo cambia su sprite (piezas de la hoja en modo Tiled).

## Midground, decoración y foreground

Las posiciones están en las tablas `Mid`, `Deco` y `Fg` de `BunkerArtBuilder` (sección, x relativa, pieza, y).

- Midground: tinte `MidTint` (desaturado frío). Las piezas apoyadas bajan 0,2 u para que la base quede tras el borde del suelo.
- Foreground: solo en el techo o por debajo del suelo, tinte azul pizarra con alfa 0,88 (`ForegroundTint`). La tubería rota lleva partículas de goteo.

## Luces

- Global Light 2D: azul frío (0,6, 0,68, 0,9), intensidad 0,5.
- Las luces existentes de las secciones 1 a 5 se reutilizan y se agrupan en `Level/Lighting/S1..S5`.
- Nuevas luces rojas con caída suave y parpadeo `LightFlicker` en cápsulas, consolas, escritorio y luces de emergencia del midground (`Level/Lighting/Midground` → cada luz va dentro de su pieza para seguir el parallax).
- Ajuste del parpadeo: `LightFlicker` → mínimo, máximo, velocidad y «erratic» (ruido: 0 = pulso suave, 1 = parpadeo brusco).

## Niebla

`Level/FX_Fog/Fog_Back` (opacidad 0,18) y `Fog_Front` (0,06, muy tenue). `FogLayer`: color, opacidad, velocidad de deriva, variación y periodo.

## Sección 6: ascensor y puzle del contrapeso

Originales: 8 JPG del usuario sin canal alfa (el damero de «transparencia» venía pintado). Se conservan en `Tools/art/source/ascensor` (y siguen también en `Assets/Art/Nivel1_Bunker/*.jpg`, sin uso). `Tools/art/prepare_elevator_art.py` quita el damero, recorta las piezas y alinea la base de las piezas con estados. Salida: `Assets/Art/Nivel1_Bunker/Capas/Ascensor` (PPU y pivote por pieza en `BunkerLayers.ElevatorPieces`).

| Pieza | Capa | Uso |
|---|---|---|
| `PG_Ascensor_Plataforma` (6 u de ancho) | Props | Arte de la cabina; el suelo del blockout conserva la colisión |
| `MG_Hueco_Estructura` | Background_Mid (sin parallax) | Vigas y rieles del hueco, repetidos en vertical |
| `PG_Placa_Arriba` / `PG_Placa_Pulsada` | Default (tras el suelo) | Placa de presión de Eva |
| `PG_Palanca_Reposo` / `PG_Palanca_Activa` | Props | Palanca de Alex |
| `PG_Polea`, `PG_Cadena_Vertical`, `PG_Contrapeso` | Props | Contrapeso: baja al subir la puerta, la cadena se alarga |
| `PG_Puerta_Cerrada` / `_Abriendo` / `_Abierta` (3 × 3,6 u) | Props | Puerta blindada (`BlastDoor`) |
| `PG_Cable_Tenso`, `PG_Bloque_Poleas`, `PG_Cadena_Horizontal`, `PG_Gancho` | Props | Transmisión al dintel; reserva |
| `FG_Viga_Cruz`, `FG_Tuberias_Codo`, `FG_Cables_Colgantes` | Foreground (parallax −0,2) | Primer plano del pasillo |
| `FG_Caja_Electrica`, `FG_Lampara_Jaula` | Props | Panel eléctrico decorativo y lámpara junto a la puerta |

El fondo lejano se repite en tres tiras (y de 0 a 24) para cubrir el hueco y la planta superior; el suelo, el techo, las paredes del hueco y el dintel de la puerta son celdas del mismo Tilemap.

## Objetos retirados a `Level/_OLD` (desactivados, no borrados)

Por sección:

- **S1:** BackWall, FondoLejano, PuertaAveriada_Salida (marco con franjas), EquipoMedico, PanelAveriado, Base_Alex, Base_Eva.
- **S2:** BackWall, FondoLejano, PuertaAutomatica_Entrada, PuertaIndustrial_Mantenimiento, MonitorApagado, CablesSuelo, ConductoVapor_A, ConductoVapor_B, TuberiasGrandes, PanelElectrico (decorativo).
- **S3:** BackWall, FondoLejano, ConductoVentilacion, PanelesAveriados, MarcasPared_1, MarcasPared_2.
- **S4:** BackWall, SenalizacionMilitar, CablesDanados.
- **S5:** BackWall, FondoLejano, TerminalAviso, Relleno_0..4.
- **S6:** BackWall (planta baja y superior), FondoHueco, RielIzq, RielDer, CablesColgantes, TuberiasHueco y los mecanismos del puzle anterior (PanelElectrico_S6, PalancaApertura_S6). Suelo, techo, paredes del hueco y TechoHueco: sustituidos por el Tilemap.
- **Suelo y techo** de S1-S5 y `LevelCaps/WallStart`: sustituidos por el Tilemap.

Para recuperar uno: quitarlo de la tabla `RetireList` (o del bloque del Tilemap) en `BunkerArtBuilder` y reconstruir.
