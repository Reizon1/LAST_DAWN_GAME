# Last Dawn — Informe final del Nivel 1 (El búnker)

Fecha: 2026-11-07 · Unity 6000.3.26f1 · URP 2D

## 1. Estado por fase

| Fase | Estado | Qué hay |
|---|---|---|
| 1. Base y movimiento | Hecha | Escena única con 6 sectores; caminar 3 u/s → correr 5,5 u/s; salto de 2,5 u; cámara compartida (Cinemachine) con límite de separación de 18 u; Pixel Perfect 640×360, 32 PPU, Windowbox. |
| 2. Vida y combate | Hecha | 100 de vida; pistola de Alex (3/s, 14 u/s, 10 de daño, solo horizontal, munición infinita); tajo de Eva (25, 1,5 u, suelo y aire, pausa al cortar en el suelo); retroceso; 1 s de invulnerabilidad; muerte y abismo reinician el nivel completo. |
| 3. Enemigos | Hecha | Rata (30, 4,5 u/s, 10 cada 1 s) y cucaracha (80, 2 u/s, embestida 15 cada 1,5 s); tres encuentros progresivos; nada en la entrada de la sección 3. |
| 4. Escenario | Hecha | Blockout jugable de las 6 secciones; sección 2 sin huecos; terminal de práctica; luces 2D de emergencia; parallax. |
| 5. Cooperación y ascensor | Hecha | Una sola clase (`CoopHoldInteraction`) para S4 y S6: ambos mantienen 3 s, se reinicia si uno suelta o se aleja, nunca con uno solo; encuadre fijo; ascensor que arranca solo con los dos dentro. |
| 6. Colapso | Hecha | Techo y tuberías que caen con aviso, plataformas que se rompen (y reaparecen), vapor intermitente, abismos letales, aviso «INTEGRIDAD ESTRUCTURAL COMPROMETIDA.». |
| 7. Interfaz y flujo | Hecha | HUD de vida, pausa, reintento, menú principal (Jugar, Controles, Salir), guardado JSON y desbloqueo del nivel 2. |
| 8. Cinemáticas y cierre | Hecha | Despertar y salida con Timeline + Cinemachine; ciudad destruida con marcadores; título «CAPÍTULO 2 — LA CIUDAD MUERTA». |
| 9. Preparar arte | Hecha | Animator Controllers (Alex, Eva, rata, cucaracha) con parámetros y transiciones del documento; importación y corte de spritesheets listos. **Sin sprites definitivos** (no se inventan). |

Pasada completa: el test `FullPlaythroughTest` juega el nivel entero con los dos jugadores simulados por teclado (sin teletransportes), desde la cinemática inicial hasta el título del capítulo 2, el guardado y la vuelta al menú.

## 2. Cómo abrir, jugar y probar

- Abrir: Unity Hub → Add project from disk → `LAST_DAWN_GAME` (Unity 6000.3.26f1).
- Jugar: abrir `Assets/Scenes/MainMenu.unity` y pulsar Play (o `Nivel1_Bunker.unity` para empezar directamente en el nivel).

| Acción | Alex (J1) | Eva (J2) |
|---|---|---|
| Mover | A / D | ← / → |
| Saltar | Espacio | Enter |
| Atacar / Disparar | F (agachado: S + F) | L |
| Interactuar (mantener en los puzles) | E | Mayús derecha |
| Agacharse (mantener) | S | ↓ |
| Pausa | Esc | Esc |

Menús: arriba/abajo (flechas o W/S) y Enter. Las teclas están en `Assets/Input/LastDawnControls.inputactions` (mapas `Alex`, `Eva` y `Global`) y se pueden reasignar.

- Tests: Window → General → Test Runner → EditMode / PlayMode → Run All. Con el editor abierto también se pueden lanzar desde fuera con `Tools/bridge.sh tests EditMode` y `Tools/bridge.sh tests PlayMode` (ver `CLAUDE.md`). Hay 42 tests EditMode y 50 PlayMode.
- Reconstruir el nivel y el menú: menú `Last Dawn > Construir nivel 1`. Regenera escenas, prefabs, timelines y controladores. Los valores de equilibrio no se tocan.

## 3. Dónde ajustar el equilibrio

Todo en `Assets/ScriptableObjects/Config/` (ninguna cifra de juego en el código):

| Asset | Contenido |
|---|---|
| `PlayerMovementConfig` | Velocidades, tiempo hasta correr, aceleraciones, salto, gravedad. |
| `PlayerHealthConfig` | Vida, invulnerabilidad, retroceso, pérdida de control. |
| `PlasmaPistolConfig` / `KatanaConfig` | Cadencia, velocidad, daño, alcance y tiempos de cada arma. |
| `RatConfig` / `RoachConfig` | Vida, velocidad, daño, cadencia, alcance, detección. |
| `CameraConfig` | Ancho visible, margen (separación máxima), sesgo hacia el que va delante, suavizado. |
| `CoopInteractionConfig` | Tiempo de pulsación compartida (3 s) y apertura de compuertas. |
| `ElevatorConfig` | Espera, velocidad y sacudidas del ascensor. |
| `CollapseConfig` | Daños y tiempos de derrumbes, plataformas y vapor. |
| `LevelFlowConfig` | Espera tras la muerte antes del reintento. |

La geometría del blockout (posiciones y medidas) está en `Assets/Editor/Builders/` (`LevelLayout`, `SectionBuilders`, `Section3Builder`, `Section5Builder`).

## 4. Decisiones principales

El detalle completo está en `Docs/REGISTRO_DECISIONES.md`. Las más relevantes:

- Separación máxima de 18 u (20 visibles − 1 u de margen a cada lado) para que nadie quede cortado.
- Correr sin botón: caminar al empezar y correr tras 0,35 s manteniendo la dirección.
- Longitudes de las secciones 2–6 propuestas por mí (solo la sección 1 tenía medidas).
- Las plataformas que se rompen reaparecen a los 3 s para que el segundo jugador pueda cruzar.
- Daños de los peligros del colapso provisionales (20/15/10).
- La revelación usa un paso lento de cámara en lugar de zoom (la Pixel Perfect Camera no admite zoom no entero).
- Tras el título se guarda y se vuelve al menú (el nivel 2 no existe todavía).
- Para controlar el editor sin herramientas de pago se creó un puente propio (`ClaudeBridge`).

## 5. Riesgos conocidos y pendientes

- **Arte, audio y partículas:** todo son marcadores. Los clips de animación están vacíos y el audio son marcadores sin sonido.
- **Ghosting del teclado:** no se ha probado con teclado físico. Algunos teclados no registran ciertas combinaciones (§11); conviene probar con los dos jugadores corriendo y atacando a la vez.
- **Balance:** sin probar con personas; todas las cifras son provisionales.
- **PENDIENTE de diseño (no implementado):** saltar cinemáticas, pantallas que no sean 16:9, ataques extra de Eva, modo de un jugador e interactuables definitivos de las secciones 1 y 2.
- **El puente `ClaudeBridge`** es una herramienta de desarrollo solo para el editor. Se puede borrar (`Assets/Editor/ClaudeBridge`, `Tools/`) sin afectar al juego.
- **Regeneración:** la escena y los prefabs se regeneran desde código; si se editan a mano, `Construir nivel 1` sobrescribe esos cambios.

## 6. Pulido (noviembre de 2026)

| Área | Estado |
|---|---|
| Arte de personajes y enemigos | Referencias de Pixel Engine + 44 animaciones procedurales con eventos sincronizados. Revisables y sustituibles por arte a mano. |
| Escenario | Tileset del búnker, decoración, fondos de parallax y ciudad destruida en pixel art (generados). |
| Iluminación | Luces 2D de emergencia, parpadeos, luz del proyectil, destellos de disparo, impactos y chispas, luz exterior final. |
| VFX | Fogonazo, impacto, chispas, polvo, filo de katana, escombros y vapor (partículas con hojas de sprites). |
| Audio | 34 sonidos y músicas propios, AudioMixer y música por zona. |
| Opciones | Volúmenes y reasignación de teclas con guardado persistente. |
| Build | `Builds/Windows/LastDawn.exe` (menú Last Dawn → Build → Windows). |
| Playtesting | Guía en `Docs/PLAYTEST.md` (lo tienen que hacer personas). |

Regenerar el arte: `python -I Tools/art/generate_art.py` y luego `Last Dawn → Construir nivel 1`.
Regenerar el audio: `python -I Tools/audio/generate_audio.py` y luego `Last Dawn → Audio → Construir audio`.
