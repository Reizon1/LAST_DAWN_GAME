# Last Dawn — Contexto y documentación del Nivel 1 (El búnker)

> **Copia compilada** el 15 de noviembre de 2026 sobre el commit `f5fe1c2` (rama `master`).
> Reúne en un solo archivo todo el contexto que se usó para desarrollar el Nivel 1: reglas del proyecto, flujo de
> trabajo, estructura de carpetas y el texto completo de los documentos de diseño, construcción y decisiones.
> **No se edita este archivo:** los originales (`CLAUDE.md` y `Docs/*.md`) mandan. Si cambian, se vuelve a compilar.
> En la parte C los títulos de cada documento bajan dos niveles para que quepan en el índice; el texto es el original.

## Índice

- **Parte A. Contexto de trabajo** (escrito para este documento)
  - A.1 Qué es el proyecto
  - A.2 Reglas fijas del usuario
  - A.3 Jerarquía de fuentes de verdad y estados
  - A.4 Entorno, paquetes y herramientas
  - A.5 Cómo se construye el nivel (todo por código)
  - A.6 Pipelines de arte y audio
  - A.7 Cómo se prueba
  - A.8 Lecciones técnicas aprendidas
  - A.9 Historial de fases (commits)
  - A.10 Estado actual y pendientes
- **Parte B. Estructura de carpetas** (anotada)
- **Parte C. Documentos completos**
  - C.1 `CLAUDE.md` — reglas fijas del proyecto
  - C.2 `Docs/Nivel1Bunker.md` — diseño del nivel (fuente de verdad principal)
  - C.3 `Docs/DistribucionNivel1.md` — propuestas de blockout
  - C.4 `Docs/Personajes_Animaciones.md` — personajes, armas y animaciones
  - C.5 `Docs/CAPAS_NIVEL1.md` — capas de arte del búnker
  - C.6 `Docs/REGISTRO_DECISIONES.md` — registro de decisiones (107 entradas)
  - C.7 `Docs/PLAN.md` — plan por fases
  - C.8 `Docs/INFORME_NIVEL1.md` — informe del nivel
  - C.9 `Docs/INFORME_FINAL.md` — informe de cierre de fases (histórico)
  - C.10 `Docs/PLAYTEST.md` — guía de playtesting
  - C.11 `Assets/Art/REFERENCIAS_PIXEL_ENGINE.md` — referencias de arte generadas

---

# Parte A. Contexto de trabajo

## A.1 Qué es el proyecto

- **Last Dawn**: juego 2D de acción y plataformas, cooperativo local para 2 jugadores en el mismo teclado (sin mandos).
- **Objetivo actual:** Nivel 1 — *El búnker*, completo y jugable de principio a fin.
- **Protagonistas:** Alex (J1, ingeniero, pistola de plasma) y Eva (J2, militar, katana).
- **Enemigos del nivel:** rata mutada y cucaracha gigante.
- **Recorrido:** lateral, de izquierda a derecha, en una sola escena dividida en 6 secciones:

| Sección | Nombre | Tramo x (u) | Contenido |
|---|---|---|---|
| 1 | El despertar (criostasis) | 0 – 18 | Cinemática inicial, tutorial y terminal de práctica. Sin enemigos |
| 2 | Instalaciones dañadas | 18 – 82 | Plataformas y obstáculos. Sin huecos ni abismos |
| 3 | Primer contacto | 82 – 154 | Tres encuentros de enemigos. Entrada sin enemigos |
| 4 | Sistemas de seguridad | 154 – 180 | Primer puzle cooperativo (mantener interactuar los dos) y cámara fija |
| 5 | Colapso del búnker | 180 – 252 | Huida: techo que cae, tuberías, vapor, plataformas que se rompen y abismos |
| 6 | Salida a la superficie | 252 – 292 | Ascensor, puzle del contrapeso, puerta blindada y revelación de la ciudad |

## A.2 Reglas fijas del usuario

Además de las de `CLAUDE.md` (parte C.1), el usuario fijó estas reglas durante el desarrollo:

1. **No borrar assets ni objetos:** desactivarlos o moverlos a `_OLD` y avisar. Solo se borra algo con permiso explícito.
2. **Confirmar antes de cambios grandes** (quitar objetos, reemplazar el suelo, etc.).
3. **Revisar las imágenes antes de integrarlas:** avisar si tienen bordes rosados, tiles que no encajan o escala incorrecta frente a los personajes.
4. **Código limpio, comentado en español**, con nombres claros y parámetros expuestos en el Inspector.
5. **Ninguna cifra de juego en el código:** todo en ScriptableObjects (`Assets/ScriptableObjects/Config`).
6. **Solo herramientas gratuitas.** Si algo es de pago, no se usa y se avisa.
7. **Un commit al terminar cada fase** o cada petición cerrada, con mensaje claro.
8. **No inventar mecánicas, enemigos, habilidades ni sistemas.** Si falta algo, se anota en `Docs/REGISTRO_DECISIONES.md`.
9. **La escena y los prefabs generados no se editan a mano:** se regeneran con `LevelBuilder.Build`.

## A.3 Jerarquía de fuentes de verdad y estados

1. `Docs/Nivel1Bunker.md` — manda en caso de contradicción.
2. `Docs/DistribucionNivel1.md` — propuestas de blockout (medidas y distribución de cada sección).
3. `Docs/Personajes_Animaciones.md` — personajes, armas, animaciones y producción de sprites.

Estados de cada elemento en los documentos:

- **DEFINIDO:** se implementa tal cual.
- **PROVISIONAL:** valor de partida en un ScriptableObject, ajustable con pruebas.
- **PENDIENTE:** no se implementa.

Lo que los documentos no resuelven se decide con la opción más simple y reversible y se anota en el registro de decisiones (parte C.6).

## A.4 Entorno, paquetes y herramientas

| Tema | Valor |
|---|---|
| Motor | Unity **6000.3.26f1**, URP 2D (plantilla `2d-cross-platform`) |
| Editor | `C:\Program Files\Unity\Hub\Editor\6000.3.26f1\Editor\Unity.exe` |
| Resolución | 640×360 de referencia, Pixel Perfect Camera, 32 PPU, filtro Point, sin compresión, pivote en los pies |
| Excepciones de PPU | Capas del búnker en alta resolución con PPU por familia (`Docs/CAPAS_NIVEL1.md`). Alex y Eva a 22,857 PPU (40 px = 1,75 u) en lienzo de 96×64 |
| Paquetes clave | Cinemachine 3.1.4, Input System 1.20.0, URP 17.3.0, Timeline 1.8.13, 2D Animation 13.0.6, 2D Tilemap + Extras 6.0.3, Test Framework 1.6.0, uGUI 2.0.0 |
| Entrada | Input System, un Action Map por jugador (`Alex`, `Eva`) más `Global`, en `Assets/Input/LastDawnControls.inputactions`. Reasignable desde Opciones |
| Código | Namespaces `LastDawn.*`, Assembly Definitions (`LastDawn.Runtime`, `LastDawn.Editor`, `LastDawn.EditorTools.Bridge`, `LastDawn.Tests.EditMode`, `LastDawn.Tests.PlayMode`) |
| Herramientas externas | Python 3.10 (Pillow y NumPy) para los scripts de arte y audio de `Tools/`. Git |

**Controles:**

| Acción | Alex (J1) | Eva (J2) |
|---|---|---|
| Mover | A / D | ← / → |
| Saltar | Espacio | Enter |
| Disparar / atacar | F (mantener = fuego continuo) | L |
| Interactuar (mantener en los puzles) | E | Mayús derecha |
| Agacharse (mantener; se puede caminar agachado) | S | ↓ |
| Pausa | Esc | Esc |

## A.5 Cómo se construye el nivel (todo por código)

La escena `Assets/Scenes/Nivel1_Bunker.unity`, el menú, los prefabs, las timelines y los Animator Controllers se generan desde
el menú **`Last Dawn > Construir nivel 1`**, que llama a `LevelBuilder.Build`. Los valores de equilibrio (ScriptableObjects) no se tocan al reconstruir.

Orden aproximado de la construcción:

1. `ProjectSetup` — capas, sorting layers, matriz de colisiones y assets de configuración.
2. `PrefabFactory` y `EnemyFactory` — prefabs de Alex, Eva, proyectil, rata y cucaracha. La lógica vive en componentes; el arte, en el hijo «Visual».
3. `LevelLayout` — tramos horizontales de los 6 sectores.
4. `SectionBuilders`, `Section3Builder`, `Section5Builder` — blockout de cada sección según `DistribucionNivel1.md`.
5. `CoopBuilder` — puzle cooperativo de la sección 4, zonas de cámara fija y ascensor.
6. `Section6PuzzleBuilder` — puzle del contrapeso y puerta blindada de la sección 6, con el arte del ascensor.
7. `BunkerArtBuilder` (+ `BunkerLayers`) — las 4 capas de arte del búnker: fondo lejano, midground, Tilemap del suelo, foreground, luces 2D y niebla.
8. `CinematicBuilder` — cinemáticas con Timeline + Cinemachine (despertar, apertura de la puerta, revelación, título del capítulo 2).
9. `UIBuilder` y `MenuBuilder` — HUD, pausa, reintento y escena del menú principal.
10. `AnimatorBuilder`, `AudioBuilder`, `VfxBuilder` — Animator Controllers, AudioMixer y biblioteca de sonidos, prefabs de partículas.

**Puzle del contrapeso (sección 6):** Eva mantiene la placa de presión y Alex tira de la palanca con E. La puerta blindada sube y deja una
ventana de escape limitada. Si no pasan a tiempo, se cierra y el puzle se reinicia. Máquina de estados de `CounterweightPuzzle`:
`Idle → PlatePressed → LeverPulled → DoorOpening → DoorOpen → DoorClosing` (vuelve a empezar) o `Completed`. Valores en `CounterweightPuzzleConfig`.

## A.6 Pipelines de arte y audio

| Qué | Cómo |
|---|---|
| Alex y Eva (arte definitivo) | `Tools/art/import_characters.py` lee las hojas de `Tools/art/source/personajes`, recupera los píxeles nativos (32×40 px por fotograma), compone los clips y escribe las hojas y `art_manifest.json` en `Assets/Art/Characters/<Personaje>`. Algunos clips se componen (torso de apuntado sobre piernas de la caminata) o se generan (caminar agachado). Después, `ArtImporter.cs` corta las hojas y crea los clips (fps decimal) y `AnimatorBuilder.cs` monta los Animator Controllers |
| Capas del búnker | `Tools/art/prepare_bunker_layers.py` copia y normaliza las piezas en `Assets/Art/Nivel1_Bunker/Capas/<Capa>` (tiles de 170×170 px a PPU 170). `BunkerArtBuilder` las coloca en la escena |
| Ascensor y puzle final | `Tools/art/prepare_elevator_art.py` quita el damero pintado de los JPG originales (`Tools/art/source/ascensor`) y recorta cada pieza en `Capas/Ascensor`. PPU y pivote por pieza en `BunkerLayers.ElevatorPieces` |
| Enemigos, VFX, tiles e iconos | `Tools/art/generate_art.py` y `Tools/art/anim_v2.py` (pixel art procedural a partir de las referencias de Pixel Engine) |
| Audio | `Tools/audio/generate_audio.py`: sintetizador propio estilo sfxr. Efectos y música en WAV 22 050 Hz, sin licencias de terceros |
| Importación | `SpriteImportPostprocessor` fija Point, sin compresión y pivote en los pies para todo lo que entra en `Assets/Art` |

Parámetros del Animator de los jugadores: `Speed`, `VerticalSpeed`, `Grounded`, `IsRunning`, `Attack`, `Hurt`, `Dead`,
`Interacting`, `Crouched` y, solo Alex, `Aiming`.

## A.7 Cómo se prueba

**Con el editor abierto** (lo normal), mediante el puente de archivos `ClaudeBridge` y `Tools/bridge.sh`:

```bash
Tools/bridge.sh compile                 # refresca assets, compila y devuelve los errores
Tools/bridge.sh tests EditMode          # o PlayMode; admite un grupo concreto
Tools/bridge.sh play 10                 # Play Mode 10 s y devuelve la consola de ese tramo
Tools/bridge.sh exec LastDawn.EditorTools.Builders.LevelBuilder.Build
Tools/bridge.sh exec LastDawn.EditorTools.Probe.State
Tools/bridge.sh exec LastDawn.EditorTools.Probe.Drive "Alex,1"
```

- **`Probe`** (`Assets/Editor/Probe.cs`): `State`, `Drive` (mover, `jump`, `attack`, `interact`, `hold`/`release`, `crouch`/`stand`, `firehold`/`firerelease`), `Teleport`, `TeleportBoth`, `SkipCinematics`, `Puzzle`, `Enemies`, `TrackStart`/`TrackReport`.
- **`Snapshot.Render`**: renderiza la cámara principal a un PNG de 640×360 para revisar el aspecto. Necesita la escena del nivel abierta (`LevelBuilder.OpenLevel`).
- Consola completa del editor: `ClaudeBridge/console.log`. Si el puente no responde, hay que dar foco a Unity una vez.
- Mientras el usuario juega en Play Mode, el puente bloquea `exec` (`USER_PLAYING`). Para salir: `exec UnityEditor.EditorApplication.ExitPlaymode`.

**Con el editor cerrado** (batch):

```bash
"C:\Program Files\Unity\Hub\Editor\6000.3.26f1\Editor\Unity.exe" -batchmode -projectPath . -runTests -testPlatform EditMode -testResults Logs/editmode.xml -logFile Logs/test-editmode.log
```

**Suites:** 9 archivos EditMode y 14 PlayMode (más `LevelTestBase` y `TestWorld`). Último resultado: **66/66 EditMode y 77/77 PlayMode**.
`FullPlaythroughTest` juega el nivel entero con dos jugadores simulados, sin teletransportes.

**Criterio para cerrar una fase:** tests en verde, consola sin errores y Play Mode comprobado (capturas con `Snapshot`).

## A.8 Lecciones técnicas aprendidas

- **Tests PlayMode con esperas por tiempo** (`WaitForSeconds`), no por fotogramas: en el editor los fotogramas duran muy poco.
- **El Animator se actualiza después de las corrutinas:** un estado no cambia en el mismo fotograma en que se cambia el parámetro.
- **El orden de las transiciones del Animator importa:** gana la primera cuya condición se cumple.
- **`Land` se corta** al aterrizar moviéndose (pasa a `Walk`/`Run`); si no, el personaje avanza con la postura de aterrizaje.
- **Pistola de Alex:** primero levanta el arma (`raiseTime` 0,1 s) y entonces sale el disparo. Mientras sigue disparando, el arma queda en alto; la baja 0,45 s después del último disparo (`aimHoldTime`).
- **Tajo de Eva:** la animación arranca con `KatanaAttack.SlashStarted` (inicio del ataque), no con `Slashed` (impacto).
- **`Snapshot` devuelve «sin Main Camera»** si tras los tests quedó abierta otra escena: abrir antes el nivel con `LevelBuilder.OpenLevel`.
- **Las imágenes JPG del ascensor traían el damero de transparencia pintado:** hay que quitarlo antes de importar.

## A.9 Historial de fases (commits)

| Commit | Contenido |
|---|---|
| `9910cd3` | Fase 0: proyecto Unity 6000.3.26f1 URP 2D, docs, CLAUDE.md, plan y registro |
| `3ef9d83` | Fase 1: base y movimiento |
| `3809728` | Fase 2: vida y combate |
| `0d2f81e` | Fase 3: enemigos |
| `b6785fe` | Fase 4: escenario |
| `8e4f24b` | Fase 5: cooperación y ascensor |
| `22d8bff` | Fase 6: colapso del búnker |
| `9ee1f19` | Fase 7: interfaz y flujo |
| `dbe45bb` | Fase 8: cinemáticas y cierre |
| `019c0ad` | Fase 9: preparación de la integración de arte y cierre |
| `b88402d` | Nuevas teclas y agacharse |
| `2b74f1a` | Arte pixel art, audio y opciones |
| `351c639` | VFX, iluminación dinámica, build de Windows y playtesting |
| `d28dba3` | Animación v2: más fotogramas y movimiento en personajes y enemigos |
| `e799f08` | Respaldo antes de integrar las capas del búnker |
| `9a379f2` | Capas de arte del búnker: parallax, Tilemap del suelo, decoración, luces y niebla |
| `5433ff2` | Midground del búnker con parallax 0,4 |
| `ac9e392` | Arte definitivo de Alex y Eva: hojas, clips y Animator |
| `3001e95` | Sección 6: arte del ascensor y puzle cooperativo del contrapeso |
| `4165b3f` | Docs: originales del ascensor solo en `Tools/art/source/ascensor` |
| `f5fe1c2` | Animaciones: caminar agachado, aterrizaje, disparo mantenido y tajo de Eva |

## A.10 Estado actual y pendientes

- Nivel 1 jugable de principio a fin con dos jugadores; las 6 secciones construidas con arte por capas.
- Alex y Eva con arte definitivo animado: caminar agachado, aterrizaje fluido, disparo con el arma en alto y tajo revisado.
- Sección 6 con el puzle del contrapeso (sustituye al de mantener dos botones).
- `Docs/INFORME_NIVEL1.md` se escribió sobre `ac9e392` (71 tests PlayMode, 90 decisiones). Lo posterior está en el registro de decisiones (hasta la 107).
- `Docs/INFORME_FINAL.md` es el cierre de fases del 7 de noviembre (antes del arte definitivo). Si algún valor no coincide, mandan `INFORME_NIVEL1.md`, el registro de decisiones y los ScriptableObjects.

**Pendiente** (según `INFORME_NIVEL1.md` §11, actualizado):

| Tema | Estado |
|---|---|
| Arte de la ciudad exterior (sección 6) | Sigue con el blockout de la fase 8 |
| Hojas de carrera, interacción, daño de Eva, tajo aéreo, caminar agachado y disparo en movimiento o agachado | Provisionales, compuestas o generadas desde fotogramas del propio personaje |
| Tajo ascendente y ataque fuerte de Eva | PENDIENTE de diseño |
| Saltar las cinemáticas | PENDIENTE de decisión |
| Pantallas que no sean 16:9 | PENDIENTE |
| Valores provisionales (velocidades, daños, tiempos) | Se ajustan con pruebas en los ScriptableObjects |
| Partida de prueba del usuario con el arte y las animaciones nuevas | Falta |
| Archivos sin seguimiento | `Tools/art/hibit_characters.py` (experimento de personajes Hi-Bit) y `Tools/art/__pycache__/` |

---

# Parte B. Estructura de carpetas

Solo lo que está en git (sin `.meta`). `Library/`, `Temp/`, `Logs/`, `UserSettings/`, `Builds/` y `ClaudeBridge/` son locales.

```text
LAST_DAWN_GAME/
├── CLAUDE.md                         Reglas fijas del proyecto (parte C.1)
├── Docs/                             Documentos de diseño, plan, decisiones e informes (parte C)
├── Packages/manifest.json            Paquetes de Unity
├── ProjectSettings/                  Configuración del proyecto (capas, física 2D, Input System, URP…)
├── Tools/
│   ├── bridge.sh                     Envía comandos al editor abierto (ClaudeBridge)
│   ├── playwait.sh                   Espera a que el Play Mode haya arrancado y avance
│   ├── art/
│   │   ├── import_characters.py      Arte definitivo de Alex y Eva → hojas, clips y art_manifest.json
│   │   ├── prepare_bunker_layers.py  Capas del búnker (MG_, PG_, FG_, BG_), tiles normalizados a 170 px
│   │   ├── prepare_elevator_art.py   Arte del ascensor y del puzle final (quita el damero de los JPG)
│   │   ├── generate_art.py           Pixel art procedural: enemigos, tiles, decoración, fondos, VFX, HUD
│   │   ├── anim_v2.py                Animación v2 (más fotogramas, squash & stretch, enemigos)
│   │   └── source/
│   │       ├── personajes/           Hojas originales de Alex y Eva
│   │       └── ascensor/             Originales del ascensor y del contrapeso
│   └── audio/generate_audio.py       Sintetizador de efectos y música (WAV)
└── Assets/
    ├── Art/
    │   ├── Characters/{Alex,Eva}/    Hojas definitivas, clips, Animator Controllers, referencias
    │   ├── Enemies/{MutatedRat,GiantCockroach}/
    │   ├── Environment/{Backgrounds,Props,Tiles}/
    │   ├── Nivel1_Bunker/
    │   │   ├── Capas/{FarBackground,Midground,Playground,Foreground,FX,Ascensor}/   Arte en alta resolución
    │   │   ├── Tiles/                Tiles del Tilemap del suelo
    │   │   └── Paleta_Bunker.prefab  Paleta de tiles
    │   ├── Placeholders/  UI/  VFX/  Weapons/{Katana,PlasmaPistol}/
    │   └── REFERENCIAS_PIXEL_ENGINE.md
    ├── Audio/{Music,SFX,Ambience}/   + LastDawnMixer.mixer y AudioCueLibrary.asset
    ├── Input/LastDawnControls.inputactions      Mapas Alex, Eva y Global
    ├── Prefabs/
    │   ├── Players/{Alex,Eva}.prefab
    │   ├── Enemies/{MutatedRat,GiantCockroach}.prefab
    │   ├── Combat/PlasmaProjectile.prefab
    │   ├── Decor/{Foreground,Midground,Playground}/
    │   └── VFX/
    ├── Scenes/
    │   ├── Nivel1_Bunker.unity       Escena única del nivel (generada)
    │   ├── MainMenu.unity            Menú principal (generada)
    │   ├── Nivel1_Bunker_BACKUP.unity  Respaldo previo a las capas del búnker
    │   └── SampleScene.unity         De la plantilla
    ├── ScriptableObjects/
    │   ├── Config/                   CameraConfig, CollapseConfig, CoopInteractionConfig, CounterweightPuzzleConfig,
    │   │                             ElevatorConfig, KatanaConfig, LevelFlowConfig, PlasmaPistolConfig,
    │   │                             PlayerHealthConfig, PlayerMovementConfig, RatConfig, RoachConfig
    │   └── Physics/Frictionless.physicsMaterial2D
    ├── Settings/                     Assets de URP y renderer 2D
    ├── Timelines/                    Cinematica_Despertar, Cinematica_Salida
    ├── Scripts/                      (LastDawn.Runtime, 80 scripts)
    │   ├── Animation/                AnimParams, PlayerAnimatorDriver, EnemyAnimatorDriver, AnimationEventRelay
    │   ├── Audio/                    AudioManager, AudioCueLibrary, GameAudioHooks
    │   ├── CameraSystem/             CoopCameraTarget, CoopSeparationLimiter, CameraZone
    │   ├── Cinematics/               CinematicEvents, CinematicEventMarker, PlayDirectorOnCoopComplete
    │   ├── Combat/                   Health, PlasmaPistol, PlasmaProjectile, KatanaAttack, KillZone
    │   ├── Config/                   Clases de los ScriptableObjects (todas las cifras del juego)
    │   ├── Core/                     LevelFlow, LevelCompletion, SaveSystem, GameSettings, SceneNames, Layer, PlayerId…
    │   ├── Enemies/                  EnemyBrain, EnemyVisual, Encounter
    │   ├── Environment/              ElevatorCabin, BlastDoor, CounterweightVisual, SlidingDoor, ParallaxLayer,
    │   │                             FogLayer, LightFlicker
    │   ├── Hazards/                  FallingHazard, BreakingPlatform, SteamVent, CollapseAlarm
    │   ├── Input/                    IPlayerInputSource, KeyboardPlayerInput, ScriptedPlayerInput (tests)
    │   ├── Interaction/              CoopHoldInteraction, CounterweightPuzzle, PuzzleInterfaces, CoopProgressBar,
    │   │                             Interactable, PlayerInteractor, OpenDoorOnCoopComplete, TerminalMessage, TerminalTexts
    │   ├── Player/                   PlayerMotor, PlayerDamageReaction, PlayerDeath, PlayerFacingVisual
    │   ├── UI/                       HealthBarUI, GameMenus, MainMenu, MenuList, OptionsMenu, RebindMenu,
    │   │                             ScreenFader, ScreenMessage, ChapterTitle, CounterweightMessages
    │   └── VFX/                      VfxSpawner, GameVfxHooks, AmbientSparks
    ├── Editor/                       (LastDawn.Editor)
    │   ├── Builders/                 LevelBuilder, LevelLayout, Blockout, SectionBuilders, Section3Builder,
    │   │                             Section5Builder, Section6PuzzleBuilder, CoopBuilder, BunkerArtBuilder,
    │   │                             CinematicBuilder, UIBuilder, MenuBuilder, PrefabFactory, EnemyFactory
    │   ├── Art/                      AnimatorBuilder, ArtImporter, SpriteSheetTools
    │   ├── Audio/AudioBuilder.cs     VFX/VfxBuilder.cs
    │   ├── ClaudeBridge/             Puente de archivos con el editor (asmdef propio)
    │   ├── BunkerLayers.cs           Importación de las capas en alta resolución (PPU por familia)
    │   ├── ProjectSetup.cs           Capas, sorting layers, colisiones y assets de configuración
    │   ├── SpriteImportPostprocessor.cs   Point, sin compresión, pivote en los pies
    │   ├── PlaceholderArt.cs         Marcadores de color con el lienzo correcto
    │   ├── Probe.cs  Snapshot.cs     Inspección y capturas desde el puente
    │   └── BuildTools.cs             Build de Windows (Last Dawn/Build/Windows)
    └── Tests/
        ├── EditMode/                 ArtPipeline, CinematicData, ConfigDefaults, Controls, EnemyAndLevelData,
        │                             LevelGeometry, PolishAssets, SaveSystem, Section6PuzzleScene
        └── PlayMode/                 AnimationFlow, AudioVfx, Cinematic, Combat, CoopAndElevator, CounterweightPuzzle,
                                      Crouch, Enemy, FullPlaythrough, Hazard, LevelIntegration, MovementAndCamera,
                                      Options, UIFlow (+ LevelTestBase, TestWorld)
```

---

# Parte C. Documentos completos

## C.1 `CLAUDE.md`

> Reglas fijas del proyecto. Claude Code lo carga en cada sesión.

### Last Dawn — reglas fijas del proyecto

Juego 2D de acción/plataformas, cooperativo local (2 jugadores, mismo teclado). Objetivo actual: **Nivel 1 — El búnker** completo y jugable.

#### Fuente de verdad
- `Docs/Nivel1Bunker.md` (manda en caso de contradicción) > `Docs/DistribucionNivel1.md` (propuestas de blockout) > `Docs/Personajes_Animaciones.md`.
- Estados: **DEFINIDO** = tal cual. **PROVISIONAL** = valor de partida en ScriptableObject, ajustable. **PENDIENTE** = no implementar.
- No inventar mecánicas, enemigos, habilidades ni sistemas. Si algo falta, anotarlo en `Docs/REGISTRO_DECISIONES.md`.
- Plan y estado de fases: `Docs/PLAN.md`.

#### Entorno
- Unity **6000.3.26f1**, URP 2D (plantilla `2d-cross-platform`). Editor: `C:\Program Files\Unity\Hub\Editor\6000.3.26f1\Editor\Unity.exe`.
- Solo herramientas, paquetes y plugins **gratuitos**. Si algo es de pago: no usarlo y avisar.
- Git: commit al terminar cada fase con mensaje claro.

#### Reglas técnicas
- Una sola escena continua para el nivel, dividida en 6 sectores (= 6 secciones).
- 640×360 de referencia, **32 PPU**, Pixel Perfect Camera, filtro Point, sin compresión, pivote en los pies. Sin rotación/escala no entera de sprites.
- Excepción: las capas de arte del búnker (`Assets/Art/Nivel1_Bunker/Capas`) son de alta resolución con PPU por familia; ver `Docs/CAPAS_NIVEL1.md`. Se integran con `BunkerArtBuilder` (llamado desde `LevelBuilder.Build`).
- Excepción: Alex y Eva usan su arte definitivo (40 px de alto) a 22,86 PPU para medir 1,75 u, en lienzo de 96×64. Hojas generadas por `Tools/art/import_characters.py` desde `Tools/art/source/personajes`; ver «Integración del arte definitivo» en `Docs/Personajes_Animaciones.md`.
- Input System: un Action Map por jugador en el mismo teclado, reasignable. Alex = J1 (A/D mover, Espacio saltar, F disparar, E interactuar, S agacharse), Eva = J2 (←/→, Enter, L, Mayús der., ↓). Esc = pausa. Sin mandos.
- Cámara compartida Cinemachine; separación máx. = ancho visible (20 u); encuadre fijo en puzles y ascensor.
- **Ninguna cifra de juego en el código**: todo en ScriptableObjects (`Assets/ScriptableObjects`).
- Namespaces `LastDawn.*`, Assembly Definitions, componentes pequeños de una responsabilidad.
- Una sola clase reutilizable para la interacción cooperativa mantenida (sección 4). La sección 6 usa el puzle del contrapeso (`CounterweightPuzzle`, Eva placa / Alex palanca; arte con `Section6PuzzleBuilder`).
- Sin arte definitivo: marcadores de color (Alex azul, Eva verde) con lienzo correcto; lógica independiente del arte.

#### Carpetas
`Assets/Scripts`, `Assets/ScriptableObjects`, `Assets/Prefabs`, `Assets/Scenes`, `Assets/Tests` (EditMode/PlayMode), `Assets/Art` (estructura de `Personajes_Animaciones.md` §9).

#### Cómo probar
- **Con el editor abierto (lo normal):** puente `ClaudeBridge` (`Assets/Editor/ClaudeBridge`). Desde bash:
  - `Tools/bridge.sh compile` → refresca assets, compila y devuelve errores.
  - `Tools/bridge.sh tests EditMode` / `Tools/bridge.sh tests PlayMode`.
  - `Tools/bridge.sh play 10` → Play Mode 10 s y devuelve la consola de ese tramo.
  - `Tools/bridge.sh exec Tipo.Completo.Metodo [arg]` → método estático (p. ej. `LastDawn.EditorTools.Builders.LevelBuilder.Build`, `LastDawn.EditorTools.Probe.State`, `LastDawn.EditorTools.Probe.Drive "Alex,1"`).
  - Consola completa: `ClaudeBridge/console.log`. Si el puente no responde, el usuario debe dar foco a Unity una vez.
- La escena se regenera con `Last Dawn/Construir nivel 1` (`LevelBuilder.Build`): no editar a mano la escena ni los prefabs generados.
- Tests en batch (solo con el editor cerrado):
  `"C:\Program Files\Unity\Hub\Editor\6000.3.26f1\Editor\Unity.exe" -batchmode -projectPath . -runTests -testPlatform EditMode -testResults Logs/editmode.xml -logFile Logs/test-editmode.log`
  (igual con `-testPlatform PlayMode`).
- Compilación: `-batchmode -quit -projectPath . -logFile Logs/compile.log` y revisar `error CS` en el log.
- Antes de cerrar una fase: tests en verde, consola sin errores, Play Mode comprobado.

---

## C.2 `Docs/Nivel1Bunker.md`

> Diseño del nivel. Fuente de verdad principal: manda en caso de contradicción.

### LAST DAWN
#### Diseño de nivel 1: El búnker

**Documento de diseño del nivel**

| Característica | Definición |
|---|---|
| Nombre | Nivel 1 — El búnker |
| Género | Acción, plataformas y exploración 2D |
| Motor | Unity 6 — URP |
| Estilo | Pixel art detallado / Hi-Bit |
| Cámara | Desplazamiento lateral 2D |
| Jugadores | 2 jugadores en cooperativo local |
| Personajes | Alex y Eva |
| Ambientación | Búnker militar subterráneo abandonado y deteriorado |
| Enemigos | Ratas mutadas y cucarachas gigantes |
| Jefe | Ninguno |
| Duración estimada | 10–15 minutos, pendiente de ajustar durante las pruebas |
| Objetivo | Escapar del búnker y llegar a la superficie |

---

#### Estado del documento y decisiones cerradas (revisión de noviembre de 2026)

**Convención de estados.** DEFINIDO: decisión cerrada, se implementa tal cual. PROVISIONAL: valor de partida para el prototipo, se ajusta con pruebas (siempre en ScriptableObjects, nunca fijo en el código). PENDIENTE: no se implementa hasta que se decida.

| # | Tema | Decisión | Estado |
|---|---|---|---|
| 1 | Puzle cooperativo de la sección 4 | Ambos jugadores mantienen pulsado «interactuar» a la vez; una barra de progreso compartida se completa en 3 s. Si cualquiera suelta el botón o se aleja, el progreso vuelve a cero. | DEFINIDO (3 s provisional) |
| 1b | Puzle final de la sección 6 | Mecanismo de contrapeso con papeles distintos: Eva mantiene la placa de presión, Alex acciona la palanca, la puerta se abre y hay una ventana de escape (ver sección 6). | DEFINIDO (tiempos provisionales) |
| 2 | Controles | Dos jugadores en el mismo teclado, sin mandos. Ver sección 11. | DEFINIDO (teclas reasignables) |
| 3 | Ataques de Eva en el prototipo | Solo tajo horizontal (suelo y aire). Tajo ascendente y ataque fuerte quedan fuera del prototipo. | DEFINIDO |
| 4 | Pistola de Alex | Munición infinita, sin recarga, solo dispara en horizontal hacia donde mira. | DEFINIDO |
| 5 | Vida y reinicio | Se mantienen las reglas actuales: 100 de vida, reinicio completo del nivel y sin checkpoints. No se añade interruptor de checkpoints. | DEFINIDO |
| 6 | Huecos en la sección 2 | Eliminados. La sección 2 no tiene huecos ni abismos. | DEFINIDO |
| 7 | HUD y pantallas | Definición mínima. Ver sección 13. | DEFINIDO |
| 8 | Resolución y escala | 640×360 px de referencia, 32 píxeles por unidad. Ver sección 12. | DEFINIDO |
| 9 | Agacharse (revisión de noviembre de 2026) | Ambos pueden agacharse (mantener) y caminar agachados, más despacio y sin saltar. Alex dispara agachado (S + F) en horizontal a ras de los enemigos bajos, porque de pie las balas pasan por encima de ratas y cucarachas. | DEFINIDO (detalles provisionales) |

---

### 1. Concepto general del nivel

El primer nivel de *Last Dawn* funciona como introducción al mundo, los personajes y las mecánicas principales del juego.

Alex y Eva despiertan de su criostasis después de diez años. El búnker militar donde permanecían se encuentra gravemente deteriorado. Los sistemas eléctricos fallan, las instalaciones están parcialmente destruidas y las comunicaciones no funcionan.

Ambos deben explorar las instalaciones, descubrir qué está sucediendo y encontrar una salida hacia la superficie.

Durante el recorrido aprenderán a utilizar sus armas, superar obstáculos, combatir enemigos y resolver situaciones que requieren cooperación.

El nivel termina cuando consiguen abrir una salida de emergencia y descubren el estado del mundo exterior.

**La idea principal del nivel es enseñar al jugador que Alex y Eva necesitan trabajar juntos para sobrevivir.**

### 2. Estructura general del nivel

El nivel estará dividido en seis secciones jugables y narrativas.

| Sección | Nombre | Contenido principal |
|---|---|---|
| 1 | El despertar | Cinemática inicial y presentación de personajes. |
| 2 | Instalaciones dañadas | Exploración, movimiento y plataformas. |
| 3 | Primer contacto | Introducción de enemigos y combate. |
| 4 | Sistemas de seguridad | Primer puzle cooperativo. |
| 5 | Colapso del búnker | Secuencia de escape y obstáculos. |
| 6 | Salida a la superficie | Ascensor de emergencia y revelación del exterior. |

El recorrido mantiene la perspectiva lateral durante todo el nivel. La última sección incorpora una breve subida en ascensor de emergencia, pero sin convertir el escenario en un nivel de desplazamiento vertical.

---

### 3. Desarrollo detallado de las secciones

#### SECCIÓN 1 — El despertar

**Objetivo:** presentar a Alex, Eva y la situación inicial del búnker.

##### Escena inicial

El juego comienza con una pantalla completamente oscura.

Se escuchan:
- Alarmas de emergencia.
- Interferencias eléctricas.
- Sonidos de maquinaria averiada.
- Un sistema informático emitiendo advertencias.

Poco a poco aparecen imágenes de las instalaciones militares.

La cámara muestra dos cápsulas de criostasis.

Una terminal presenta información:

- Proyecto de preservación humana.
- Estado de criostasis: interrumpido.
- Tiempo transcurrido: 10 años.
- Sistemas críticos: dañados.
- Comunicaciones: sin conexión.

Primero despierta Alex. Su cápsula se abre y el personaje recupera la conciencia.

Posteriormente despierta Eva.

La cámara muestra brevemente cómo ambos intentan comprender lo que está ocurriendo.

##### Inicio del control

Después de la cinemática, el jugador toma el control.

Los personajes se encuentran en la sala de criostasis.

##### Elementos del escenario

- Cápsulas de criostasis.
- Camillas médicas.
- Terminales militares.
- Cables eléctricos.
- Luces de emergencia.
- Cristales rotos.
- Tuberías.
- Paneles de control averiados.

##### Tutorial

Aquí se enseñan los controles básicos:

- Caminar.
- Saltar.
- Atacar.
- Interactuar con elementos del escenario.

No se deben introducir enemigos todavía.

La intención es que el jugador se familiarice con ambos personajes.

---

#### SECCIÓN 2 — Instalaciones dañadas

**Objetivo:** enseñar el desplazamiento y la exploración del entorno.

Alex y Eva abandonan la sala de criostasis y avanzan por los pasillos del búnker.

Las instalaciones están deterioradas y algunas zonas se encuentran parcialmente destruidas.

##### Distribución del escenario

**Zona A: Pasillo médico**

Elementos:
- Camillas volcadas.
- Puertas automáticas averiadas.
- Luces parpadeantes.
- Equipamiento médico abandonado.
- Cables en el suelo.

Obstáculos:
- Escombros que obligan a saltar.
- Tuberías que dificultan el paso.
- Pequeñas plataformas elevadas.

**Zona B: Pasillo de mantenimiento**

Los personajes llegan a una zona más industrial.

Elementos:
- Generadores.
- Tuberías grandes.
- Conductos de ventilación.
- Paneles eléctricos.
- Estructuras metálicas.

Obstáculos:
- Tuberías caídas.
- Plataformas elevadas de aspecto dañado (estáticas y seguras, sobre un suelo continuo).
- Vapor procedente de conductos averiados.

Aquí se puede introducir un pequeño salto entre plataformas elevadas, siempre sobre suelo sólido, para enseñar mejor las mecánicas. En la sección 2 no hay huecos ni abismos: no se puede caer.

Todavía no necesitamos puzles complejos.

La sección 2 termina en la mampara de mantenimiento, una puerta industrial parcialmente abierta al final de esta zona. Hasta ese punto no se oyen ni aparecen criaturas.

---

#### SECCIÓN 3 — Primer contacto

**Objetivo:** introducir el combate y los primeros enemigos.

Alex y Eva llegan a un sector de mantenimiento donde comienzan a escuchar ruidos extraños.

Se observan restos de animales, marcas en las paredes y movimientos entre los escombros.

Poco después aparecen las primeras criaturas mutadas.

**Inicio de la sección:** la sección 3 empieza al cruzar la mampara de mantenimiento. En ese punto baja el sonido de la maquinaria y se oyen los primeros ruidos entre los escombros. En el primer tramo solo se ven restos de animales y marcas en las paredes. Las primeras ratas aparecen después de ese tramo, nunca en la entrada. La posición exacta se fijará al construir el mapa.

##### Enemigo 1: Ratas mutadas

Características:
- Tamaño superior al de una rata normal.
- Movimiento rápido.
- Apariencia deteriorada y agresiva.
- Ataques mediante mordidas.

Comportamiento:
- Se acercan al jugador.
- Intentan morderlo.
- Reciben daño de las armas.
- Mueren cuando su vida llega a cero.

Su función es introducir enemigos sencillos y enseñar al jugador a combatir.

##### Enemigo 2: Cucarachas gigantes

Características:
- Tamaño considerablemente mayor que una cucaracha normal.
- Exoesqueleto resistente.
- Movimiento más lento que las ratas.
- Apariencia desagradable y mutada.

Comportamiento:
- Se aproximan a los personajes.
- Atacan mediante mordidas o embestidas cortas.
- Pueden soportar más daño que las ratas.

Su función es enseñar que no todos los enemigos se comportan igual.

##### Armas de los protagonistas

**Alex — Pistola de plasma**

- Ataque a distancia.
- Dispara proyectiles de energía.
- Munición infinita y sin recarga.
- Dispara solo en horizontal, en la dirección en la que mira (sin apuntado diagonal ni vertical por ahora).

**Eva — Katana**

- Ataque cuerpo a cuerpo.
- Tajo horizontal (en el suelo y en el aire). Es el único ataque del prototipo.
- Alcance corto.
- Requiere acercarse al enemigo.

En esta sección el jugador aprende las diferencias entre ambos estilos de combate.

##### Distribución de enemigos

No recomiendo llenar el escenario de criaturas.

La aparición será progresiva:

1. Primer encuentro con unas pocas ratas.
2. Segundo encuentro con cucarachas gigantes.
3. Encuentro combinado con ambos tipos de enemigos.

Así enseñamos las mecánicas sin saturar al jugador durante el tutorial.

---

#### SECCIÓN 4 — Sistemas de seguridad

**Objetivo:** introducir una situación que solamente puede resolverse mediante cooperación.

Alex y Eva llegan a una enorme compuerta militar que bloquea el acceso al siguiente sector.

La puerta está bloqueada debido a un fallo eléctrico.

A un lado hay un panel de control y al otro una palanca de accionamiento manual.

##### Elementos del puzle

- Puerta blindada.
- Panel eléctrico.
- Palanca mecánica.
- Cables dañados.
- Luces indicadoras.
- Sistema de seguridad.

##### Resolución

1. Alex se aproxima al panel eléctrico y Eva a la palanca mecánica.
2. Ambos mantienen pulsado el botón de interactuar a la vez.
3. Mientras los dos lo mantienen, una barra de progreso compartida avanza durante 3 segundos (valor provisional). Alex restablece la alimentación y Eva acciona la palanca.
4. Si cualquiera suelta el botón o se aleja de su mecanismo, el progreso vuelve a cero, sin ninguna penalización.
5. Al completarse la barra, la compuerta comienza a abrirse.
6. Los dos pueden continuar hacia el siguiente sector.

La intención es que los jugadores tengan que coordinarse.

**Regla de diseño:** la compuerta no debe poder abrirse utilizando únicamente a uno de los personajes.

Este puzle representa por primera vez el pilar central del juego: ambos protagonistas se necesitan.

---

#### SECCIÓN 5 — Colapso del búnker

**Objetivo:** generar tensión y preparar la salida hacia la superficie.

Después de atravesar la compuerta, los sistemas del búnker comienzan a fallar de forma más grave.

Se activan las alarmas.

Una terminal emite una advertencia:

**INTEGRIDAD ESTRUCTURAL COMPROMETIDA.**

El búnker comienza a colapsar.

##### Desarrollo de la secuencia

Los personajes deben avanzar mientras las instalaciones se derrumban.

Obstáculos:

- Fragmentos del techo que caen.
- Tuberías que se desprenden.
- Plataformas que se rompen.
- Suelo destruido.
- Vapor de tuberías dañadas.
- Puertas que fallan.
- Escombros que bloquean parcialmente el recorrido.

##### Gameplay

Esta sección debe ser más dinámica que las anteriores.

Los jugadores tendrán que:
- Correr.
- Saltar.
- Esquivar derrumbes.
- Coordinar sus movimientos.
- Evitar caer en los huecos.

No introduciría enemigos nuevos durante esta secuencia. El peligro principal debe ser el propio búnker.

La intención es que el jugador sienta que permanecer allí es cada vez más peligroso.

##### Transición narrativa

Alex y Eva consiguen llegar al sector de evacuación militar.

Encuentran el acceso a un ascensor de emergencia que conduce a la superficie.

---

#### SECCIÓN 6 — Salida a la superficie

**Objetivo:** cerrar el nivel y revelar el mundo después de la guerra.

Esta será la última sección del primer nivel y uno de sus momentos visualmente más importantes.

##### A. Ascensor de emergencia

Los protagonistas entran en un ascensor de emergencia, un montacargas militar integrado en un hueco de evacuación.

La subida es breve y funciona como un momento de respiro y tensión antes de la revelación del exterior.

Funcionamiento:

- La cabina arranca automáticamente cuando **ambos** personajes están dentro.
- Los jugadores mantienen el control dentro de la cabina durante toda la subida.
- No hay enemigos, obstáculos ni daño durante el trayecto.
- Al llegar arriba, la cabina se detiene con una última sacudida y las puertas se abren frente a la puerta blindada.

Para mantener la identidad del juego:

- La cámara continúa siendo lateral 2D y sigue el movimiento de la cabina.
- La subida es el único momento de desplazamiento ascendente del nivel.
- No se convierte el escenario en un nivel de desplazamiento vertical.

##### Elementos del escenario

- Cabina metálica industrial con puertas dobles de seguridad.
- Hueco de evacuación con estructuras metálicas.
- Tuberías y cables colgantes.
- Paredes de hormigón reforzado.
- Luces de emergencia rojas y amarillas.
- Panel de control del ascensor con luces indicadoras.

##### Ambientación durante la subida

Aunque los protagonistas están cerca de escapar, el trayecto debe transmitir que el búnker sigue deteriorándose:

- Sacudidas leves de la cabina y de la cámara.
- Chispas eléctricas en cables y rieles.
- Luz parpadeante.
- Alarmas y sonidos del búnker alejándose a sus espaldas.
- Crujidos metálicos de la maquinaria del ascensor.

##### B. Llegada a la puerta blindada

Finalmente, Alex y Eva llegan a la última puerta.

Esta es una enorme compuerta militar motorizada que separa el búnker de la superficie.

La puerta está bloqueada.

A un lado hay un panel eléctrico y un mecanismo manual.

##### Interacción cooperativa final: mecanismo de contrapeso

Sustituye al puzle anterior, que repetía la mecánica de la sección 4 (decisión del usuario, noviembre de 2026). Cada protagonista tiene un papel distinto:

1. **Eva activa la placa de presión.** Al colocarse encima, la placa se hunde y el contrapeso empieza a alinearse (1,2 s, provisional). Eva debe permanecer sobre la placa para mantener el mecanismo estabilizado.
2. **Alex acciona la palanca** con su botón de interactuar (E), manteniéndolo 1 s (provisional). La palanca solo cede con la placa pulsada y el contrapeso alineado; si no, no se mueve y aparece un aviso. Si Alex suelta antes de tiempo, la palanca vuelve arriba.
3. **La puerta blindada se levanta** (cerrada → abriéndose → abierta, 3 s provisional) mientras las cadenas, la polea y el contrapeso se mueven. Si Eva abandona la placa antes de que la puerta se abra del todo, el contrapeso cede, la puerta se cierra y el mecanismo vuelve al inicio.
4. **Escape cooperativo.** Abierta del todo, la puerta queda bloqueada durante una ventana de 10 s (provisional), con aviso de cierre en los 3 s finales. Si los dos la atraviesan, empieza la cinemática de apertura. Si no, la puerta se cierra, quien esté bajo la puerta o al otro lado vuelve al interior y el mecanismo se reinicia; el puzle se puede repetir.

Los tiempos están en `CounterweightPuzzleConfig`. Estados: inactivo, placa activada, palanca accionada, puerta abriéndose, puerta abierta (escape), puerta cerrándose y completado.

##### C. Cinemática de apertura

Empieza cuando Alex y Eva atraviesan la puerta abierta. En este momento se interrumpe temporalmente el control del jugador.

La cámara muestra los mecanismos de la puerta.

Se escuchan sonidos metálicos y maquinaria pesada.

Comienza a entrar luz desde el exterior.

La cámara cambia de encuadre y muestra las siluetas de Alex y Eva frente a la salida.

##### D. Revelación del exterior

La puerta termina de abrirse.

La cámara muestra el exterior progresivamente.

Los protagonistas descubren una ciudad completamente destruida.

Elementos visuales:

- Edificios derrumbados.
- Vehículos abandonados.
- Calles cubiertas de escombros.
- Señales militares deterioradas.
- Vegetación creciendo entre las ruinas.
- Humo a lo lejos.
- Cielo gris y nublado.

La cámara se aleja para revelar una panorámica de la ciudad.

No debemos mostrar todo de golpe. Queremos que el jugador tenga unos segundos para asimilar lo que está viendo.

##### E. Final del nivel

Aparece el título:

**CAPÍTULO 2 — LA CIUDAD MUERTA**

Se guarda automáticamente el progreso y se desbloquea el segundo nivel.

El jugador podrá continuar su aventura en el siguiente escenario.

---

### 4. Diseño visual del búnker

El búnker debe transmitir que fue una instalación militar importante, pero que lleva diez años abandonada y deteriorándose.

##### Paleta y ambientación

| Elemento | Tratamiento visual |
|---|---|
| Paredes | Hormigón gris oscuro. |
| Suelos | Metal y hormigón deteriorado. |
| Iluminación | Luces de emergencia rojas y amarillas. |
| Maquinaria | Metal oscuro y desgastado. |
| Paneles | Pantallas con información dañada. |
| Tuberías | Metal oxidado. |
| Elementos eléctricos | Chispas y cables expuestos. |

##### Iluminación

Utilizaremos iluminación 2D para reforzar la atmósfera:

- Luces rojas de emergencia.
- Luces parpadeantes.
- Pequeñas fuentes de luz en paneles.
- Zonas oscuras.
- Iluminación ambiental tenue.

En la salida final, el contraste entre el interior oscuro y la luz exterior será especialmente importante.

##### Parallax

El escenario tendrá varias capas:

| Capa | Contenido |
|---|---|
| Primer plano | Tuberías, cables y elementos cercanos. |
| Plano principal | Personajes, enemigos, plataformas y objetos interactivos. |
| Fondo cercano | Paredes, maquinaria y estructuras. |
| Fondo lejano | Otros sectores del búnker y siluetas industriales. |

Cada capa se desplazará a una velocidad diferente para crear profundidad.

---

### 5. Personajes y características

##### Alex

**Rol:** especialista en ingeniería y tecnología.

**Arma:** pistola de plasma.

**Funciones en el nivel:**
- Activar paneles.
- Manipular sistemas eléctricos.
- Combatir a distancia.
- Participar en mecanismos cooperativos.

##### Eva

**Rol:** militar especializada en seguridad y contención.

**Arma:** katana.

**Funciones en el nivel:**
- Combatir cuerpo a cuerpo.
- Accionar mecanismos manuales.
- Participar en mecanismos cooperativos.
- Proteger a ambos personajes durante los encuentros.

##### Vida y muerte

Cada personaje comienza con:

- 100 puntos de vida.

Reglas:
- Si uno de los jugadores muere, se reinicia el nivel completo.
- Si uno cae a un abismo, se reinicia el nivel completo.
- No existe sistema de reanimación.
- No hay daño entre jugadores.
- No hay checkpoints de reaparición.

El progreso se guarda automáticamente al completar el nivel.

##### Cámara cooperativa

- Hay una sola cámara compartida que sigue a ambos jugadores (punto intermedio entre los dos, con prioridad al que va más adelante).
- Ningún jugador puede salir de la pantalla: la separación máxima entre ambos es la anchura visible (20 unidades con la resolución de referencia de 640×360 px y 32 PPU). El que va adelante se detiene en el borde derecho hasta que el otro se acerque, y el que se queda atrás no puede retroceder más allá del borde izquierdo.
- Quedarse atrás nunca provoca la muerte ni un teletransporte. Solo se reinicia el nivel si alguien muere o cae a un abismo, según las reglas de vida y muerte.
- En los puzles cooperativos (secciones 4 y 6) y en el ascensor, la cámara encuadra de forma fija a ambos jugadores y los mecanismos.
- Los valores concretos (separación, suavizado y encuadre) se ajustarán durante las pruebas.

---

### 6. Distribución conceptual del mapa

Esta es la organización general del escenario. Todavía no representa las dimensiones definitivas ni el mapa de tiles.

```text
                 NIVEL 1 — EL BÚNKER

┌──────────────────────────────┐
│                              │
│       1. SALA DE CRIOSTASIS  │
│                              │
└──────────────┬───────────────┘
               │
               ▼
┌──────────────────────────────┐
│                              │
│     2. PASILLO MÉDICO        │
│                              │
└──────────────┬───────────────┘
               │
               ▼
┌──────────────────────────────┐
│                              │
│     3. MANTENIMIENTO         │
│     Primeros enemigos        │
│                              │
└──────────────┬───────────────┘
               │
               ▼
┌──────────────────────────────┐
│                              │
│     4. SECTOR DE SEGURIDAD   │
│     Puzle cooperativo        │
│                              │
└──────────────┬───────────────┘
               │
               ▼
┌──────────────────────────────┐
│                              │
│     5. ZONA DE COLAPSO       │
│     Secuencia de escape      │
│                              │
└──────────────┬───────────────┘
               │
               ▼
┌──────────────────────────────┐
│                              │
│     6. ASCENSOR DE EMERGENCIA│
│    Subida hacia la superficie│
│                              │
└──────────────┬───────────────┘
               │
               ▼
┌──────────────────────────────┐
│                              │
│     PUERTA BLINDADA          │
│     Cinemática final         │
│                              │
└──────────────┬───────────────┘
               │
               ▼
          SUPERFICIE
       CIUDAD DESTRUIDA
```

---

### 7. Elementos que necesitaremos producir

Esta es la lista de recursos gráficos y elementos que se desprenden del diseño.

| Categoría | Recursos necesarios |
|---|---|
| Personajes | Sprite de Alex y Eva. |
| Animaciones | Caminar, correr, saltar, atacar, recibir daño, morir e interactuar. |
| Enemigos | Rata mutada y cucaracha gigante. |
| Animaciones de enemigos | Movimiento, ataque, daño y muerte. |
| Escenario | Tileset de búnker militar. |
| Decoración | Tuberías, cables, terminales, camillas y maquinaria. |
| Plataformas | Plataformas metálicas, suelos y estructuras destruidas. |
| Interactivos | Paneles, palancas, compuertas, puertas y ascensor de emergencia. |
| Efectos | Chispas, humo, polvo, vapor y escombros. |
| Iluminación | Luces de emergencia y fuentes de luz. |
| Cinemáticas | Despertar y salida a la superficie. |
| Fondo exterior | Ciudad destruida para la revelación final. |

---

### 8. Implementación prevista en Unity 6

No es necesario desarrollar todos estos sistemas ahora, pero conviene saber cómo se representará cada elemento.

| Elemento | Herramienta o sistema |
|---|---|
| Movimiento de personajes | Rigidbody2D y scripts de movimiento. |
| Animaciones | Animator. |
| Enemigos | Scripts de comportamiento e IA básica. |
| Combate | Sistemas de ataque y detección de impactos 2D. |
| Plataformas | Colliders 2D y Rigidbody2D cuando corresponda. |
| Puertas y palancas | Animator e interacciones programadas. |
| Iluminación | URP 2D Lights. |
| Parallax | Sistema de Parallax 2D. |
| Cinemáticas | Timeline y Cinemachine. |
| Ascensor de emergencia | Plataforma móvil con Collider 2D, movimiento por script o Animator y Cinemachine para seguirla. |
| Partículas | Particle System. |
| Guardado | Sistema de progreso de niveles. |
| Entrada para dos jugadores | Input System: un Action Map por jugador sobre el mismo teclado, con teclas reasignables. |
| Resolución píxel perfecto | Pixel Perfect Camera (URP 2D), 640×360 y 32 PPU, compatible con Cinemachine. |
| Interfaz | Canvas de UI: barras de vida, pausa y pantalla de reintento. |
| Valores de equilibrio | ScriptableObjects. Ninguna cifra de juego fija en el código. |

---

### 9. Reglas de diseño que debemos respetar

Para que el primer nivel no crezca innecesariamente, establecemos estas limitaciones:

1. No habrá jefe final en el búnker.
2. Solo aparecerán dos tipos de enemigos: ratas mutadas y cucarachas gigantes.
3. No habrá habilidades especiales para Alex ni Eva.
4. No habrá mejoras de armas ni progresión de estadísticas.
5. No habrá mecánicas de oxígeno, máscaras o consumo de aire.
6. No habrá sistema de reanimación.
7. Si muere cualquiera de los jugadores, se reinicia el nivel.
8. El juego mantendrá su perspectiva lateral 2D.
9. Los puzles importantes deberán aprovechar la cooperación.
10. La salida a la superficie será el cierre narrativo y visual del nivel.
11. La cámara compartida limita la separación entre los jugadores; quedarse atrás nunca provoca la muerte.
12. La sección 2 no contiene huecos ni abismos.
13. El prototipo solo incluye el tajo horizontal de Eva; el tajo ascendente y el ataque fuerte no se implementan hasta nueva decisión.

---

### 10. Resultado esperado del nivel 1

Cuando el jugador complete este nivel, deberá haber aprendido:

- Cómo controlar a Alex y Eva.
- Cómo moverse y saltar.
- Cómo utilizar sus armas.
- Cómo combatir enemigos.
- Cómo interactuar con el escenario.
- Cómo resolver obstáculos cooperativos.
- Que ambos personajes son necesarios para progresar.

Pero, sobre todo, deberá terminar con una pregunta en la cabeza:

**¿Qué ocurrió con el mundo durante los diez años que estuvieron dormidos?**

La revelación de la ciudad destruida prepara al jugador para el segundo nivel: **La ciudad muerta**.

---

#### 11. Controles (teclado compartido, sin mandos)

Los dos jugadores usan el mismo teclado. Alex es el jugador 1 y Eva la jugadora 2. Las teclas son una propuesta de partida y deben poder reasignarse.

| Acción | Alex (jugador 1) | Eva (jugador 2) |
|---|---|---|
| Mover izquierda / derecha | A / D | Flecha izquierda / flecha derecha |
| Saltar | Espacio | Enter (derecho) |
| Atacar / Disparar | F (de pie, o agachado con S + F) | L |
| Interactuar (mantener pulsado en los puzles) | E | Mayúsculas derecha |
| Agacharse (mantener) | S | Flecha abajo |
| Pausa | Esc (cualquiera de los dos) | Esc (cualquiera de los dos) |

Reglas:
- No hay botón de correr. Caminar y correr son la misma entrada de movimiento: la animación de caminar se usa al acelerar o a velocidad reducida y la de correr a velocidad máxima (PROVISIONAL).
- Los dos jugadores deben poder mover, saltar, atacar e interactuar a la vez sin interferirse.
- Algunos teclados no registran todas las combinaciones de teclas simultáneas (ghosting). Hay que probar con ambos jugadores corriendo y atacando a la vez antes de cerrar este esquema.
- Modo para un jugador: no se contempla en esta versión; el nivel exige dos jugadores en el mismo teclado.

#### 12. Resolución de referencia y escala

| Elemento | Valor |
|---|---|
| Resolución de referencia | 640×360 px (16:9). Se escala a la pantalla solo con múltiplos enteros (1080p = ×3). |
| Pixels Per Unit (PPU) | 32 en todos los sprites. Una unidad de Unity = 32 px = 1 metro del juego. |
| Área visible | 20 × 11,25 unidades. |
| Cámara | Pixel Perfect Camera (URP 2D) con Assets PPU = 32 y Reference Resolution = 640×360, junto con Cinemachine. |
| Filtro de texturas | Point (no filter), sin compresión. |
| Punto de pivote de sprites | Parte inferior central (pies). |
| Alex y Eva | Lienzo de 64×64 px = 2×2 unidades. Personaje de 56 px = 1,75 unidades de alto. |
| Rata mutada | Lienzo de 48×32 px = 1,5×1 unidades. |
| Cucaracha gigante | Lienzo de 64×40 px = 2×1,25 unidades. |
| Tile de escenario | 16×16 px = 0,5 unidades (PROPUESTA). |

Con esta escala la cámara de criostasis (18×8 unidades, 576×256 px) cabe entera en una sola pantalla.

Reglas de pixel art:
- No rotar ni escalar sprites con valores no enteros.
- La cámara se alinea a la rejilla de píxeles.
- Todos los sprites de un personaje comparten el mismo lienzo y el mismo punto de pivote.

PENDIENTE: comportamiento con pantallas que no sean 16:9.

#### 13. Interfaz mínima

| Elemento | Definición |
|---|---|
| HUD | Una barra de vida (100 puntos) por jugador: Alex arriba a la izquierda y Eva arriba a la derecha, con su nombre. Sin contador de munición, porque es infinita. |
| Pantalla de reintento | Aparece cuando muere un jugador o cae a un abismo. Opciones: Reintentar (reinicia el nivel completo) y Menú principal. Se navega con arriba/abajo y se confirma con Enter. |
| Pausa | Esc detiene el juego. Opciones: Continuar, Reiniciar nivel y Menú principal. |
| Menú principal | Jugar, Controles (muestra la tabla de la sección 11) y Salir. |
| Título de capítulo | «CAPÍTULO 2 — LA CIUDAD MUERTA» al final del nivel, como ya está definido. |

PENDIENTE: si las cinemáticas se pueden saltar.

#### 14. Valores provisionales para el prototipo

Estas cifras NO son decisiones de diseño. Son valores de partida para que el prototipo sea jugable y se ajustan con pruebas. Deben vivir en ScriptableObjects.

| Elemento | Valor provisional |
|---|---|
| Vida de cada jugador | 100 (DEFINIDO) |
| Velocidad al caminar / al correr | 3 / 5,5 unidades por segundo |
| Altura máxima de salto | 2,5 unidades. Los obstáculos de la sección 2 no pasan de 1,5 unidades. |
| Disparo de Alex | 3 disparos por segundo, proyectil a 14 u/s, 10 de daño, desaparece al salir de la pantalla |
| Tajo de Eva | 25 de daño, alcance de unas 1,5 unidades, breve pausa al cortar en el suelo |
| Rata mutada | 30 de vida, 4,5 u/s, mordida de 10 de daño cada 1 s |
| Cucaracha gigante | 80 de vida, 2 u/s, embestida de 15 de daño cada 1,5 s |
| Tras recibir daño | Retroceso corto e invulnerabilidad de 1 s |
| Interactuable de práctica en la sala de criostasis | La terminal principal, que muestra un mensaje breve. Sirve para enseñar «interactuar». |

#### 15. Estado del diseño

El concepto y la secuencia principal del nivel 1 quedan definidos. Hay algunos detalles de producción que todavía no debemos inventar ni fijar sin diseñarlos:

- Dimensiones exactas de cada sección.
- Número definitivo de habitaciones y pasillos.
- Alturas y distancias de plataformas.
- Cantidad exacta de enemigos.
- Valores de daño y vida de cada enemigo.
- Duración de las animaciones.
- Diseño definitivo del ascensor y la puerta blindada.
- Elementos interactuables definitivos de las secciones 1 y 2.
- Teclas definitivas tras probar el teclado compartido.
- Ataques extra de Eva (tajo ascendente y ataque fuerte).
- Comportamiento en pantallas que no sean 16:9.
- Si las cinemáticas se pueden saltar.

Estos detalles se establecerán al convertir el diseño conceptual en un mapa de juego.

**Conclusión:** el nivel 1 tiene un recorrido completo: despertar, exploración, aprendizaje, combate, cooperación, escape y descubrimiento del exterior. Ya tenemos una base suficientemente sólida para pasar posteriormente al diseño espacial del búnker y su construcción en Unity 6.

---

## C.3 `Docs/DistribucionNivel1.md`

> Propuestas de blockout de cada sección (segunda fuente de verdad).

LAST DAWN — DISTRIBUCIÓN DEL NIVEL 1 (documento revisado)

Nota de lectura: este documento detalla la distribución espacial de cada sección y complementa a «Nivel1Bunker.md», que es la referencia principal. Las expresiones como «propongo» o «recomiendo» son propuestas de blockout, no requisitos. Si hay una contradicción, manda «Nivel1Bunker.md», que incluye la lista de decisiones cerradas, los controles, la escala y la interfaz mínima.

SECCIÓN 1 — EL DESPERTAR
1. Cámara de criostasis
1.1. Función de la habitación
La cámara de criostasis es el punto inicial del nivel. Es el lugar donde Alex y Eva permanecieron durante diez años.

Su función es:
- Presentar visualmente a los dos protagonistas.
- Mostrar que la criostasis fue interrumpida.
- Introducir el estado deteriorado del búnker.
- Dar al jugador sus primeros minutos para familiarizarse con los personajes.
- Conectar directamente con el pasillo médico.
El documento original ya establece que ambos despiertan en esta sala y que el tutorial comienza después de la cinemática inicial.
1.2. Distribución general
Propongo construir una habitación rectangular y relativamente amplia, con desplazamiento horizontal de izquierda a derecha.

La habitación tendrá cuatro áreas visuales:

A. Zona de criostasis

Será el área principal.
- Dos cápsulas de criostasis.
- Una cápsula para Alex.
- Una cápsula para Eva.
- Separación suficiente entre ambas para distinguirlas visualmente.
- Pequeñas plataformas o bases metálicas debajo de las cápsulas.
- Cables y conexiones que salen de las cápsulas hacia los sistemas de la habitación.
Las cápsulas deben ser los elementos visuales más importantes de la habitación.

B. Zona de terminales

Estará cerca de las cápsulas.

Elementos:
- Terminal principal.
- Pantalla con información del proyecto de preservación.
- Paneles secundarios apagados.
- Luces indicadoras.
- Cables dañados.
Durante la cinemática, la terminal principal mostrará la información sobre los diez años transcurridos y el estado de los sistemas.

C. Zona de equipamiento médico

Estará distribuida por los laterales de la habitación.

Elementos:
- Camillas médicas.
- Equipamiento abandonado.
- Armarios metálicos.
- Cristales rotos.
- Material médico disperso.
No debe parecer una habitación médica limpia. Debe transmitir que lleva mucho tiempo abandonada.

D. Salida al pasillo médico

Estará en el extremo derecho.
- Puerta automática averiada.
- Luces de emergencia.
- Panel de acceso.
- Cableado expuesto.
- Parte de la estructura deteriorada.
Esta salida conecta directamente con la siguiente zona del recorrido: el pasillo médico.
1.3. Distribución visual propuesta
Este sería el esquema lateral de la habitación:
             CÁMARA DE CRIOSTASIS
        NIVEL 1 — LAST DAWN

┌──────────────────────────────────────────────────────┐
│                                                      │
│   TERMINAL             CÁPSULAS DE CRIOSTASIS        │
│   PRINCIPAL                                           │
│                       ┌─────────┐  ┌─────────┐       │
│                       │  ALEX   │  │   EVA   │       │
│                       │         │  │         │       │
│                       └─────────┘  └─────────┘       │
│                                                      │
│  CAMILLA       EQUIPAMIENTO MÉDICO       PANEL       │
│                                                      │
├───────────────────────────────────────────────┬──────┤
│                                               │      │
│              SUELO PRINCIPAL                  │ PUERTA
│                                               │      │
└───────────────────────────────────────────────┴──────┘
                                                │
                                                ▼
                                         PASILLO MÉDICO

Es una distribución conceptual, no un mapa definitivo de tiles.
1.4. Dimensiones iniciales
Para construir el primer bloque del escenario en Unity, recomiendo comenzar con estas dimensiones provisionales:
Elemento	Dimensión inicial
Ancho de habitación	18 unidades
Altura de habitación	8 unidades
Altura del suelo	1 unidad
Altura aproximada de cápsulas	3 unidades
Espacio entre cápsulas	2 unidades
Ancho de salida	2,5 unidades


Estas medidas son una propuesta de blockout, no valores establecidos en el documento original. Tendremos que ajustarlas cuando tengamos los sprites definitivos de Alex y Eva.

Escala de referencia (definida): 1 unidad de Unity = 32 píxeles (PPU 32) con resolución de referencia de 640×360 px, es decir, 20 × 11,25 unidades visibles. Con esa escala la habitación completa (18 × 8 unidades = 576 × 256 px) cabe en una sola pantalla y un personaje de 56 px mide unas 1,75 unidades.
1.5. Secuencia de inicio
El jugador no comienza controlando inmediatamente a los personajes.

La secuencia será:
1. Pantalla completamente oscura.
2. Se escuchan alarmas e interferencias.
3. Aparece lentamente la iluminación de emergencia.
4. La cámara muestra las dos cápsulas.
5. La terminal principal muestra la información del proyecto.
6. La cápsula de Alex se abre.
7. Alex despierta.
8. Posteriormente se abre la cápsula de Eva.
9. Eva despierta.
10. La cámara muestra a ambos personajes.
11. Termina la cinemática y comienza el control del jugador.
1.6. Iluminación y ambiente
La habitación debe tener una iluminación oscura, pero permitir distinguir claramente a los personajes y los elementos principales.

Propongo:
- Iluminación ambiental tenue.
- Luces rojas de emergencia.
- Una luz parpadeante cerca de las cápsulas.
- Luz tenue procedente de la terminal.
- Pequeñas chispas eléctricas en algunos cables.
- Polvo ambiental muy sutil.
El contraste debe transmitir abandono y peligro sin dificultar la visibilidad.
1.7. Gameplay dentro de la habitación
Después de la cinemática, los jugadores tendrán libertad para familiarizarse con los personajes.

Acciones que se enseñarán:
Acción	Aplicación
Caminar	Desplazarse por la habitación.
Saltar	Probar el movimiento básico.
Atacar	Probar el arma de cada protagonista.
Interactuar	Utilizar elementos interactivos del escenario.


No habrá enemigos, combates, saltos difíciles ni puzles en esta habitación.

El objetivo es que el jugador aprenda los controles antes de avanzar.
1.8. Conexión con la siguiente zona
La cámara de criostasis tendrá una única salida principal hacia la derecha.

Al atravesarla, Alex y Eva entrarán directamente en el pasillo médico, que pertenece a la sección 2: Instalaciones dañadas.

No habrá una escena de carga ni una transición a otro nivel. Será parte del mismo escenario continuo.
2. Resumen para documentar
La cámara de criostasis tendrá:
- Una habitación rectangular amplia.
- Dos cápsulas de criostasis separadas.
- Una terminal principal.
- Equipamiento médico abandonado.
- Cables y paneles deteriorados.
- Iluminación de emergencia.
- Una puerta automática averiada.
- Una conexión directa con el pasillo médico.
Decisión de diseño: esta habitación será el punto inicial del nivel, no una escena independiente. El recorrido continuará horizontalmente hacia el pasillo médico.

Una vez que documentes esta distribución, el siguiente paso será diseñar el pasillo médico, definiendo su longitud, distribución de obstáculos, decoración y conexión con el pasillo de mantenimiento.



LAST DAWN
NIVEL 1 — EL BÚNKER
SECCIÓN 2 — INSTALACIONES DAÑADAS
ZONA A: PASILLO MÉDICO
1. Objetivo de la zona
El pasillo médico es la primera área que Alex y Eva recorren después de abandonar la cámara de criostasis.

Su objetivo es continuar enseñando las mecánicas básicas de desplazamiento y exploración, mientras se muestra el estado de deterioro de las instalaciones militares.

En esta zona, los jugadores deberán:
- Familiarizarse con el desplazamiento horizontal.
- Practicar los saltos para superar obstáculos.
- Explorar un entorno médico abandonado.
- Reconocer elementos del escenario.
- Avanzar hasta encontrar el acceso al pasillo de mantenimiento.
Importante: en esta zona todavía no aparecerán enemigos. El combate se introducirá posteriormente, durante la sección 3: Primer contacto.
2. Distribución general
El pasillo médico tendrá una estructura alargada y horizontal, manteniendo la perspectiva lateral 2D del juego.

Alex y Eva avanzarán de izquierda a derecha desde la salida de la cámara de criostasis hasta llegar al acceso del pasillo de mantenimiento.

El escenario estará parcialmente destruido, pero deberá conservar suficiente espacio para que los jugadores puedan desplazarse y saltar sin dificultades innecesarias.

La distribución tendrá cuatro áreas principales.

A. Entrada desde la cámara de criostasis

Es el punto inicial del recorrido.

Elementos:
- Puerta automática averiada.
- Panel de acceso deteriorado.
- Luces de emergencia.
- Cables expuestos.
- Señalización médica militar.
La transición entre habitaciones será directa, sin cambiar la perspectiva ni interrumpir innecesariamente el recorrido.

B. Zona de equipamiento médico

Será la primera parte del pasillo.

Elementos:
- Camillas médicas volcadas.
- Armarios metálicos.
- Equipamiento médico abandonado.
- Monitores apagados.
- Cajas de suministros.
- Cristales rotos.
Estos elementos servirán para transmitir que el lugar fue abandonado de manera repentina.

C. Zona de obstáculos

Será la parte principal del aprendizaje de movimiento.

Obstáculos:
- Escombros acumulados en el suelo.
- Tuberías que dificultan el paso.
- Pequeñas plataformas elevadas.
- Cables eléctricos extendidos por el suelo.
- Conductos dañados que liberan vapor ocasionalmente.
Los obstáculos deberán estar distribuidos progresivamente para que el jugador aprenda a saltar y controlar sus movimientos.

D. Salida hacia mantenimiento

Al final del pasillo se encontrará una puerta que conecta con el sector de mantenimiento.

Elementos:
- Puerta industrial.
- Panel de acceso.
- Luces de advertencia.
- Tuberías de mayor tamaño.
- Señalización de mantenimiento.
Esta puerta marcará el final del pasillo médico y la transición hacia la siguiente zona.
3. Distribución visual propuesta
El siguiente esquema representa la distribución lateral conceptual:
                  PASILLO MÉDICO
             SECCIÓN 2 — INSTALACIONES DAÑADAS

┌─────────────────────────────────────────────────────────────┐
│                                                             │
│  CAMILLA       ARMARIO       MONITOR       TUBERÍAS         │
│  VOLCADA       MÉDICO        APAGADO       DAÑADAS          │
│                                                             │
│        EQUIPAMIENTO MÉDICO ABANDONADO                       │
│                                                             │
├───────────────┬───────────────┬───────────────┬─────────────┤
│               │               │               │             │
│   ESCOMBROS   │   TUBERÍAS    │  PLATAFORMA   │   VAPOR     │
│               │               │   ELEVADA     │             │
│_______________│_______________│_______________│_____________│
│                                                             │
│       RECORRIDO PRINCIPAL DE ALEX Y EVA  →                   │
│                                                             │
└─────────────────────────────────────────────────────────────┘
                                                    │
                                                    ▼
                                           PASILLO DE
                                           MANTENIMIENTO

Este esquema es conceptual. No representa todavía las dimensiones definitivas ni la distribución exacta de los tiles.
4. Obstáculos y gameplay
El pasillo médico introducirá obstáculos sencillos para practicar el movimiento.
Obstáculo	Comportamiento	Acción del jugador
Escombros	Bloquean parcialmente el suelo.	Saltar.
Tuberías bajas	Dificultan el paso.	Saltar o superar el desnivel.
Plataformas elevadas	Generan diferencias de altura.	Saltar sobre ellas.
Cables en el suelo	Elementos de deterioro ambiental.	Evitar o superar su posición.
Vapor ocasional	Sale de conductos averiados.	Observar y atravesar el espacio con cuidado.


Los obstáculos deben tener una dificultad baja.

En esta sección no hay huecos ni abismos: el suelo es continuo y no se puede caer.

No queremos que el pasillo médico se convierta en una sección complicada. Su función es preparar al jugador para los desafíos posteriores.
5. Diseño visual y ambientación
El pasillo debe transmitir que pertenecía a una instalación médica militar que lleva diez años abandonada.

Materiales principales:
Elemento	Apariencia
Paredes	Hormigón gris oscuro.
Suelo	Metal y hormigón deteriorado.
Puertas	Metal industrial.
Tuberías	Metal desgastado y oxidado.
Camillas	Metal deteriorado.
Equipamiento	Aparatos médicos abandonados.
Paneles	Pantallas apagadas o dañadas.


Iluminación:
- Luces rojas de emergencia.
- Lámparas parpadeantes.
- Zonas parcialmente oscuras.
- Pequeñas chispas eléctricas.
- Iluminación tenue procedente de algunos paneles.
Efectos ambientales:
- Vapor ocasional.
- Polvo ambiental.
- Pequeñas partículas en el aire.
- Chispas en cables dañados.
Los efectos deben ser moderados para no dificultar la visibilidad de los personajes y los obstáculos.
6. Enemigos e interacciones
Durante el recorrido por el pasillo médico:
- No aparecerán ratas mutadas.
- No aparecerán cucarachas gigantes.
- No habrá enfrentamientos.
- No habrá puzles cooperativos complejos.
- No habrá mecanismos que bloqueen obligatoriamente el avance.
La intención es mantener una introducción progresiva al gameplay.

Los primeros enemigos aparecerán más adelante, siguiendo la estructura original del nivel.
7. Conexión con la siguiente zona
Al finalizar el pasillo médico, Alex y Eva encontrarán una puerta industrial que conduce al pasillo de mantenimiento.

El entorno cambiará progresivamente:
- Desaparecerá parte del equipamiento médico.
- Aumentará la presencia de maquinaria industrial.
- Aparecerán generadores y conductos de ventilación.
- Las tuberías serán más grandes.
- La iluminación será más irregular.
El pasillo de mantenimiento será la siguiente zona física del recorrido, todavía dentro de la sección 2: Instalaciones dañadas.

El primer contacto con enemigos se reservará para la sección 3: Primer contacto.
8. Resumen de elementos necesarios
Categoría	Elementos
Estructura	Paredes, suelo y techo del pasillo.
Decoración médica	Camillas, armarios y equipamiento abandonado.
Elementos industriales	Tuberías, cables y conductos.
Obstáculos	Escombros y plataformas elevadas.
Interactivos	Puerta automática y panel de acceso.
Iluminación	Luces de emergencia y lámparas parpadeantes.
Efectos	Vapor, polvo y chispas eléctricas.
Enemigos	Ninguno en esta zona.


9. Estado del diseño
La distribución conceptual del pasillo médico queda definida.

Todavía están pendientes:
- Dimensiones exactas del pasillo.
- Longitud definitiva del recorrido.
- Posición exacta de cada obstáculo.
- Altura de las plataformas.
- Distribución definitiva de los elementos decorativos.
- Diseño gráfico de los objetos y del escenario.
Estos detalles se determinarán durante la construcción del mapa en Unity 6.

Resultado esperado: cuando los jugadores terminen el pasillo médico, habrán practicado el desplazamiento y los saltos básicos, habrán conocido una parte más del búnker y estarán preparados para entrar en el sector de mantenimiento.
Siguiente zona: Zona B — Pasillo de mantenimiento.

Mantendremos el orden del documento original: primero el pasillo médico, después el pasillo de mantenimiento y posteriormente la sección 3, donde comenzará el combate.


LAST DAWN
NIVEL 1 — EL BÚNKER
SECCIÓN 2 — INSTALACIONES DAÑADAS
ZONA B: PASILLO DE MANTENIMIENTO
1. Objetivo de la zona
Continuar la enseñanza del desplazamiento y los saltos en un entorno más industrial, preparando el paso a la sección 3. En esta zona todavía no aparecen enemigos.
2. Elementos del escenario
- Generadores.
- Tuberías grandes.
- Conductos de ventilación.
- Paneles eléctricos.
- Estructuras metálicas.
3. Obstáculos
- Tuberías caídas.
- Plataformas elevadas de aspecto dañado (estáticas y seguras, sobre un suelo continuo).
- Vapor procedente de conductos averiados.
Se puede introducir un pequeño salto entre plataformas elevadas, siempre sobre suelo sólido. No hay huecos ni abismos ni puzles complejos.
4. Final de la zona
La zona termina en la mampara de mantenimiento, una puerta industrial parcialmente abierta. Hasta ese punto no se oyen ni aparecen criaturas. Al cruzarla comienza la sección 3.
5. Estado del diseño
Pendientes: dimensiones exactas, longitud definitiva, posición y altura de los obstáculos y diseño gráfico de los objetos.



LAST DAWN
NIVEL 1 — EL BÚNKER
SECCIÓN 3 — PRIMER CONTACTO
1. Objetivo de la sección
Introducir el combate y presentar los primeros enemigos que Alex y Eva encontrarán durante su recorrido por el búnker.

Después de atravesar las instalaciones dañadas y avanzar por el pasillo médico y el pasillo de mantenimiento, los protagonistas llegan a un sector donde comienzan a escucharse ruidos extraños.

En esta sección, los jugadores deberán:
- Aprender a utilizar sus armas contra enemigos.
- Reconocer diferentes comportamientos de criaturas.
- Practicar ataques a distancia y cuerpo a cuerpo.
- Coordinarse para enfrentar amenazas.
- Comprender que no todos los enemigos tienen la misma resistencia ni velocidad.
La sección tendrá únicamente dos tipos de enemigos: ratas mutadas y cucarachas gigantes. No habrá jefe.
2. Introducción narrativa
Mientras Alex y Eva avanzan por el sector de mantenimiento, comienzan a escuchar ruidos entre las estructuras metálicas y los escombros.

Al principio parecen sonidos producidos por las instalaciones deterioradas.

Sin embargo, poco después empiezan a observar:
- Restos de animales.
- Marcas extrañas en las paredes.
- Movimientos entre los escombros.
- Ruidos de criaturas que se aproximan.
Los protagonistas descubren que algunas criaturas han sobrevivido y mutado dentro del búnker.

Poco después aparecen las primeras ratas mutadas.

Esta será la primera situación en la que los jugadores tendrán que utilizar sus armas para defenderse.

Inicio de la sección: la sección 3 empieza al cruzar la mampara de mantenimiento, una puerta industrial parcialmente abierta al final del pasillo de mantenimiento. Hasta ese punto, la sección 2 no tiene criaturas. Al cruzarla, baja el sonido de la maquinaria y se oyen los primeros ruidos entre los escombros. En el primer tramo solo se ven restos de animales y marcas en las paredes. Las primeras ratas aparecen después de ese tramo, nunca en la entrada. La posición exacta se fijará al construir el mapa.
3. Distribución general del escenario
La zona mantendrá la perspectiva lateral 2D y continuará el recorrido horizontal del búnker.

El escenario tendrá una apariencia más industrial que el pasillo médico, con maquinaria abandonada, tuberías grandes y estructuras metálicas.

Se propone dividir el recorrido en tres encuentros progresivos.

A. Primer encuentro: ratas mutadas

Los protagonistas avanzan por una zona de mantenimiento parcialmente destruida.

Elementos del escenario:
- Generadores abandonados.
- Tuberías grandes.
- Conductos de ventilación.
- Cajas metálicas.
- Escombros.
- Estructuras industriales.
- Iluminación de emergencia.
En esta primera parte aparecen unas pocas ratas mutadas.

La intención es permitir que los jugadores aprendan a atacar y defenderse sin enfrentarse a demasiados enemigos al mismo tiempo.

B. Segundo encuentro: cucarachas gigantes

Después de superar el primer encuentro, los protagonistas llegan a otra parte del sector de mantenimiento.

El ambiente se vuelve más deteriorado y aparecen señales de que otras criaturas habitan en las instalaciones.

Elementos del escenario:
- Conductos de ventilación dañados.
- Tuberías oxidadas.
- Restos de maquinaria.
- Escombros acumulados.
- Paneles eléctricos averiados.
Aquí aparecen las primeras cucarachas gigantes.

Estos enemigos serán más resistentes y tendrán un movimiento más lento que las ratas.

El objetivo es enseñar que los jugadores deben adaptar su forma de combatir dependiendo del enemigo.

C. Tercer encuentro: combate combinado

En la última parte de esta zona aparecen ambos tipos de enemigos.

Los jugadores tendrán que enfrentarse a ratas mutadas y cucarachas gigantes durante el mismo encuentro.

Este enfrentamiento permitirá poner en práctica lo aprendido anteriormente.

No se recomienda llenar el escenario de criaturas. La cantidad debe ser progresiva y ajustarse durante las pruebas.
4. Enemigo 1 — Ratas mutadas
Descripción general

Las ratas mutadas son criaturas que han sufrido alteraciones debido a las condiciones del mundo después de la guerra.

Su tamaño es superior al de una rata normal y presentan una apariencia deteriorada y agresiva.

Características:
- Tamaño superior al de una rata normal.
- Movimiento rápido.
- Apariencia mutada.
- Comportamiento agresivo.
- Ataques mediante mordidas.
Comportamiento:
1. Detectan la presencia de Alex o Eva.
2. Se aproximan rápidamente al personaje.
3. Intentan atacarlo mediante mordidas.
4. Reciben daño cuando son alcanzadas por las armas.
5. Mueren cuando su vida llega a cero.
Función dentro del juego

Las ratas mutadas serán los primeros enemigos que encontrarán los jugadores.

Su función es enseñar las mecánicas básicas de combate utilizando criaturas relativamente sencillas.
5. Enemigo 2 — Cucarachas gigantes
Descripción general

Las cucarachas gigantes son criaturas mutadas de tamaño considerablemente superior al de una cucaracha normal.

Su exoesqueleto les proporciona una mayor resistencia, por lo que representan una amenaza diferente a las ratas.

Características:
- Tamaño considerablemente mayor.
- Exoesqueleto resistente.
- Movimiento más lento que las ratas.
- Apariencia desagradable y mutada.
- Mayor resistencia al daño.
Comportamiento:
1. Detectan la presencia de los protagonistas.
2. Se aproximan hacia ellos.
3. Atacan mediante mordidas o embestidas cortas.
4. Pueden soportar más daño que las ratas.
5. Mueren cuando su vida llega a cero.
Función dentro del juego

Las cucarachas gigantes introducirán un enemigo más resistente.

Su función es enseñar que no todos los enemigos se comportan de la misma manera y que los jugadores deberán adaptar sus ataques.
6. Armas de los protagonistas
Durante esta sección, los jugadores utilizarán las armas principales de cada personaje.

Alex — Pistola de plasma

Características:
- Ataque a distancia.
- Dispara proyectiles de energía.
- Permite atacar a los enemigos sin acercarse demasiado.
- Munición infinita y sin recarga.
- Dispara solo en horizontal, hacia donde mira.
Eva — Katana

Características:
- Ataque cuerpo a cuerpo.
- Realiza tajos horizontales.
- Tiene un alcance corto.
- Requiere acercarse al enemigo para atacarlo.
- En el prototipo es su único ataque (también puede usarlo en el aire).
Diferencia entre ambos personajes

Alex puede atacar desde cierta distancia, mientras que Eva necesita acercarse a las criaturas para utilizar su katana.

Esta diferencia permite que los jugadores experimenten dos estilos de combate.
7. Progresión de los encuentros
La aparición de enemigos será progresiva.
Encuentro	Enemigos	Objetivo
1	Ratas mutadas	Aprender el combate básico.
2	Cucarachas gigantes	Enfrentarse a enemigos más resistentes.
3	Ratas y cucarachas gigantes	Aplicar lo aprendido en combates combinados.


No se establecerá todavía una cantidad definitiva de enemigos. Esta se determinará durante las pruebas de jugabilidad.
8. Diseño visual y ambientación
El sector debe transmitir que se trata de una zona industrial abandonada dentro del búnker militar.

Elementos principales:
Elemento	Apariencia
Paredes	Hormigón deteriorado.
Suelos	Metal y hormigón desgastado.
Tuberías	Grandes, oxidadas y dañadas.
Generadores	Maquinaria industrial abandonada.
Conductos	Estructuras metálicas de ventilación.
Paneles	Sistemas eléctricos averiados.
Escombros	Restos de estructuras y materiales.


Iluminación:
- Luces rojas de emergencia.
- Lámparas industriales parpadeantes.
- Sectores parcialmente oscuros.
- Pequeñas chispas eléctricas.
Efectos ambientales:
- Vapor procedente de conductos averiados.
- Polvo ambiental.
- Partículas en el aire.
- Sonidos de maquinaria deteriorada.
- Ruidos de criaturas entre los escombros.
La ambientación debe generar tensión y preparar al jugador para los encuentros con enemigos.
9. Reglas de diseño
Para mantener el alcance controlado de esta sección, se establecen las siguientes reglas:
1. Solo aparecerán dos tipos de enemigos: ratas mutadas y cucarachas gigantes.
2. No habrá jefe en esta sección.
3. Las ratas serán más rápidas y menos resistentes.
4. Las cucarachas serán más lentas y resistentes.
5. Los encuentros aparecerán progresivamente.
6. No se debe saturar el escenario con enemigos.
7. Alex utilizará su pistola de plasma.
8. Eva utilizará su katana.
9. La dificultad se ajustará durante las pruebas.
10. No se introducirán enemigos nuevos.
10. Conexión con la siguiente sección
Después de superar los encuentros con las criaturas mutadas, Alex y Eva continúan avanzando por las instalaciones militares.

El recorrido los conduce hacia una enorme compuerta que bloquea el acceso al siguiente sector.

La compuerta presenta un fallo eléctrico y no puede abrirse mediante un único mecanismo.

Los protagonistas deberán encontrar la manera de restablecer su funcionamiento.

Esta situación dará comienzo a la siguiente sección:

SECCIÓN 4 — SISTEMAS DE SEGURIDAD, donde se introducirá el primer puzle cooperativo.
11. Estado del diseño
La estructura conceptual de la sección queda definida.

Todavía están pendientes:
- Diseño definitivo de las ratas mutadas.
- Diseño definitivo de las cucarachas gigantes.
- Dimensiones de los enemigos.
- Animaciones de movimiento y ataque.
- Animaciones de daño y muerte.
- Valores de vida y daño.
- Cantidad definitiva de enemigos.
- Distribución exacta de los encuentros.
- Diseño definitivo del escenario.
Estos detalles se establecerán durante la producción de los recursos gráficos y la implementación en Unity 6.

Resultado esperado: al completar esta sección, los jugadores habrán aprendido a utilizar sus armas y habrán experimentado dos tipos diferentes de enemigos. Estarán preparados para afrontar una situación que requerirá cooperación.
Siguiente paso: SECCIÓN 4 — SISTEMAS DE SEGURIDAD.

Esta sección introducirá el primer puzle cooperativo importante de Last Dawn. La compuerta requerirá que Alex interactúe con un panel eléctrico mientras Eva acciona una palanca mecánica, tal como establece el diseño original.






LAST DAWN
NIVEL 1 — EL BÚNKER
SECCIÓN 4 — SISTEMAS DE SEGURIDAD
1. Objetivo de la sección
Introducir el primer puzle cooperativo importante de Last Dawn, demostrando que Alex y Eva necesitan trabajar juntos para superar determinados obstáculos.

Después de enfrentarse a las criaturas mutadas, los protagonistas continúan avanzando por las instalaciones militares hasta encontrar una enorme compuerta blindada que bloquea el camino.

La puerta se encuentra bloqueada debido a un fallo eléctrico. Para abrirla, será necesario utilizar dos mecanismos diferentes al mismo tiempo.

En esta sección, los jugadores deberán:
- Explorar una zona de seguridad militar.
- Identificar los mecanismos necesarios para abrir la compuerta.
- Comprender la función de cada personaje en el puzle.
- Coordinar sus movimientos.
- Resolver una situación que no puede completarse utilizando solamente a uno de los protagonistas.
La idea principal es introducir la cooperación como una mecánica obligatoria para avanzar.
2. Introducción narrativa
Alex y Eva llegan a un sector de seguridad del búnker.

Frente a ellos encuentran una enorme compuerta militar que bloquea el acceso al siguiente sector.

La puerta parece encontrarse en buen estado, pero el sistema eléctrico está dañado y los mecanismos de apertura no funcionan correctamente.

Cerca de la compuerta encuentran dos dispositivos:
- Un panel eléctrico de control.
- Una palanca mecánica de accionamiento manual.
Alex examina el panel y descubre que puede restablecer temporalmente la alimentación del sistema.

Eva identifica la palanca que permite accionar manualmente el mecanismo de apertura.

Ambos comprenden que necesitan trabajar juntos para desbloquear la puerta.
3. Distribución general del escenario
La sección tendrá una estructura lateral 2D y estará centrada alrededor de una gran compuerta militar.

El escenario debe permitir que los jugadores identifiquen claramente los dos mecanismos y comprendan que deben utilizarlos simultáneamente.

Elementos principales del entorno:
- Paredes de hormigón reforzado.
- Estructuras metálicas.
- Tuberías industriales.
- Cables eléctricos dañados.
- Paneles de seguridad.
- Luces de emergencia.
- Señalización militar.
- Compuerta blindada.
Distribución conceptual:
              SECCIÓN 4 — SISTEMAS DE SEGURIDAD

┌──────────────────────────────────────────────────────────┐
│                                                          │
│   PANEL ELÉCTRICO                    PALANCA MECÁNICA     │
│        ┌───────┐                         ┌─────┐          │
│        │ PANEL │                         │  /  │          │
│        └───────┘                         └─────┘          │
│                                                          │
│                                                          │
│              ┌────────────────────────┐                  │
│              │                        │                  │
│              │    COMPUERTA MILITAR   │                  │
│              │                        │                  │
│              └────────────────────────┘                  │
│                                                          │
└──────────────────────────────────────────────────────────┘

La distribución es conceptual. La posición definitiva de los mecanismos dependerá del diseño espacial del escenario.
4. Elementos del puzle
A. Compuerta blindada

Es una puerta militar de gran tamaño que bloquea el acceso al siguiente sector.

Características:
- Estructura metálica reforzada.
- Mecanismo de apertura motorizado.
- Sistema de bloqueo eléctrico.
- Luces indicadoras de estado.
- Apariencia pesada e industrial.
La compuerta no puede abrirse mientras el sistema de seguridad permanezca bloqueado.

B. Panel eléctrico

Es el dispositivo que permite restablecer temporalmente la alimentación del mecanismo de apertura.

Características:
- Pantalla o indicadores eléctricos.
- Botones de control.
- Cableado visible.
- Señales de advertencia.
- Estado inicial de fallo eléctrico.
Su interacción corresponde a Alex.

C. Palanca mecánica

Es un mecanismo manual conectado al sistema de apertura de la compuerta.

Características:
- Estructura metálica.
- Palanca de accionamiento.
- Base fijada al suelo o a la pared.
- Mecanismo conectado a la puerta.
Su interacción corresponde a Eva.
5. Resolución del puzle cooperativo
Para abrir la compuerta, ambos personajes deberán realizar sus respectivas acciones.

Secuencia de resolución:
1. Alex se aproxima al panel eléctrico y Eva a la palanca mecánica.
2. Ambos mantienen pulsado el botón de interactuar a la vez.
3. Mientras los dos lo mantienen, una barra de progreso compartida avanza durante 3 segundos (valor provisional). Alex restablece la alimentación y Eva acciona la palanca.
4. Si cualquiera suelta el botón o se aleja de su mecanismo, el progreso vuelve a cero, sin penalización.
5. Al completarse la barra, los seguros de la compuerta se desbloquean.
6. La puerta comienza a abrirse.
7. Los dos personajes pueden continuar hacia el siguiente sector.
Regla principal: la compuerta no debe poder abrirse utilizando únicamente a uno de los personajes.

Si uno de los jugadores suelta el botón o abandona su mecanismo antes de completar la operación, el progreso se reinicia desde cero.

La intención es que los jugadores tengan que coordinarse y comprender que las acciones de ambos son necesarias.
6. Participación de los protagonistas
Personaje	Acción	Función
Alex	Interactuar con el panel eléctrico.	Restablecer la alimentación.
Eva	Accionar la palanca mecánica.	Activar la apertura manual.


Esta sección refuerza las características de ambos protagonistas:

Alex
- Especialista en ingeniería y tecnología.
- Manipula sistemas eléctricos.
- Interactúa con paneles y dispositivos tecnológicos.
Eva
- Especialista militar en seguridad y contención.
- Utiliza mecanismos manuales.
- Acciona palancas y dispositivos mecánicos.
Ambos participan en la resolución del mismo obstáculo.
7. Desarrollo visual y efectos
La activación del mecanismo debe transmitir que la compuerta es una estructura pesada y que su apertura requiere un esfuerzo considerable.

Antes de resolver el puzle:
- Luces rojas de advertencia.
- Panel eléctrico con indicadores de fallo.
- Compuerta completamente cerrada.
- Sonidos de maquinaria inactiva.
- Señales de bloqueo de seguridad.
Durante la resolución:
- Una barra de progreso compartida indica cuánto falta para completar la operación.
- El panel comienza a iluminarse.
- Se activan indicadores eléctricos.
- La palanca produce un movimiento mecánico.
- Las luces de la compuerta cambian de estado.
- Se escuchan sonidos de mecanismos internos.
Durante la apertura:
- Se desbloquean los seguros.
- La compuerta comienza a desplazarse.
- Se producen sonidos metálicos y de maquinaria pesada.
- Las luces indicadoras muestran que el sistema está funcionando.
La apertura debe sentirse lenta y mecánica, reforzando el peso de la puerta.
8. Diseño visual y ambientación
Esta zona debe transmitir que se trata de una instalación militar de seguridad.
Elemento	Tratamiento visual
Paredes	Hormigón reforzado y deteriorado.
Suelo	Hormigón y placas metálicas.
Compuerta	Metal grueso y reforzado.
Panel eléctrico	Tecnología militar dañada.
Palanca	Mecanismo industrial metálico.
Cableado	Cables expuestos y deteriorados.
Iluminación	Luces rojas y amarillas de emergencia.
Señalización	Advertencias y símbolos militares.


Iluminación:
- Luces de emergencia rojas.
- Indicadores luminosos en el panel.
- Pequeñas luces en la compuerta.
- Iluminación ambiental tenue.
El escenario debe destacar visualmente los dos mecanismos interactivos para que los jugadores puedan identificarlos fácilmente.
9. Reglas de diseño
Para mantener el puzle sencillo y comprensible:
1. Habrá una única compuerta principal que abrir.
2. Se utilizarán dos mecanismos: panel eléctrico y palanca mecánica.
3. Alex será responsable del panel eléctrico.
4. Eva será responsable de la palanca.
5. Ambos mecanismos deberán funcionar simultáneamente.
6. Un solo personaje no podrá completar el puzle.
7. No se introducirán enemigos nuevos.
8. No se añadirán otros puzles complejos en esta sección.
9. La apertura de la compuerta permitirá continuar hacia la siguiente sección.
10. Conexión con la siguiente sección
Una vez que la compuerta se abre, Alex y Eva consiguen acceder a una nueva parte del búnker.

Sin embargo, las instalaciones comienzan a presentar fallos cada vez más graves.

Las alarmas se intensifican y una terminal emite una advertencia:

INTEGRIDAD ESTRUCTURAL COMPROMETIDA.

Los sistemas del búnker están fallando y comienzan a producirse derrumbes.

Los protagonistas tendrán que avanzar rápidamente para alcanzar el sector de evacuación militar.

Esta situación dará comienzo a:

SECCIÓN 5 — COLAPSO DEL BÚNKER, donde el principal peligro será el propio entorno y sus estructuras destruidas.
11. Estado del diseño
La mecánica principal y la secuencia del puzle quedan definidas conceptualmente.

Todavía están pendientes:
- Diseño definitivo de la compuerta.
- Diseño gráfico del panel eléctrico.
- Diseño gráfico de la palanca.
- Posición exacta de los mecanismos.
- Animación de interacción de Alex.
- Animación de interacción de Eva.
- Animación de apertura de la compuerta.
- Efectos visuales y sonoros.
- Duración de la secuencia de apertura.
- Implementación de la lógica cooperativa.
Estos detalles se establecerán durante la producción de los recursos gráficos y la implementación en Unity 6.

Resultado esperado: al completar esta sección, los jugadores habrán experimentado por primera vez un puzle que exige la participación simultánea de Alex y Eva. La cooperación dejará de ser solamente una característica narrativa y se convertirá en una condición necesaria para avanzar.






LAST DAWN
NIVEL 1 — EL BÚNKER
SECCIÓN 5 — COLAPSO DEL BÚNKER
1. Objetivo de la sección
Generar una secuencia de escape que aumente la tensión y prepare a Alex y Eva para abandonar el búnker.

Después de resolver el puzle de seguridad y atravesar la compuerta militar, los protagonistas llegan a un sector donde las instalaciones comienzan a fallar de manera más grave.

El búnker empieza a colapsar. Los jugadores deberán avanzar rápidamente, superar obstáculos y evitar los peligros provocados por la destrucción de las instalaciones.

La idea principal es cambiar el ritmo del juego: pasar de la exploración y los puzles a una secuencia de escape dinámica.
2. Introducción narrativa
Después de atravesar la compuerta de seguridad, Alex y Eva continúan avanzando por las instalaciones.

De repente, comienzan a escucharse fuertes vibraciones y sonidos metálicos procedentes de la estructura del búnker.

Las alarmas de emergencia se activan y las luces comienzan a parpadear.

Una terminal cercana emite una advertencia:

INTEGRIDAD ESTRUCTURAL COMPROMETIDA.

Los sistemas del búnker están fallando y algunas estructuras comienzan a desprenderse.

Alex y Eva comprenden que deben abandonar las instalaciones antes de que los derrumbes bloqueen completamente el camino.
3. Distribución general del escenario
La sección estará formada por un recorrido lateral 2D en el que los jugadores deberán avanzar mientras el entorno se deteriora.

El escenario debe transmitir una sensación de peligro constante, mostrando progresivamente los daños estructurales.

Elementos principales del entorno:
- Paredes agrietadas.
- Techos parcialmente destruidos.
- Tuberías industriales.
- Conductos de ventilación.
- Plataformas metálicas.
- Estructuras de soporte.
- Puertas de seguridad averiadas.
- Escombros acumulados.
El recorrido debe mantener una dirección principal de avance, sin convertir la sección en un escenario de exploración.
4. Obstáculos ambientales
Durante el recorrido aparecerán diferentes peligros relacionados con el colapso del búnker.

A. Fragmentos del techo

Partes del techo comienzan a desprenderse y caen sobre el recorrido.

Características:
- Fragmentos de hormigón.
- Trozos de metal.
- Caídas repentinas.
- Posibilidad de bloquear temporalmente el camino.
Los jugadores deberán observar el entorno y evitar las zonas donde caen los escombros.

B. Tuberías desprendidas

Algunas tuberías comienzan a soltarse debido a las vibraciones de la estructura.

Características:
- Tuberías metálicas.
- Caídas desde diferentes alturas.
- Obstáculos sobre el suelo.
- Posibilidad de bloquear el avance.
C. Plataformas que se rompen

Las estructuras metálicas del suelo comienzan a deteriorarse.

Características:
- Plataformas agrietadas.
- Superficies inestables.
- Partes que se desprenden.
- Huecos que obligan a saltar.
Los jugadores deberán evitar permanecer demasiado tiempo sobre las plataformas dañadas.

D. Vapor de tuberías averiadas

Algunos conductos comienzan a liberar vapor debido a los daños.

Características:
- Salidas de vapor.
- Efectos visuales de presión.
- Nubes de vapor que aparecen durante intervalos.
- Obstáculos que dificultan el avance.
E. Puertas y estructuras averiadas

Algunas puertas de seguridad dejan de funcionar correctamente.

Características:
- Puertas parcialmente abiertas.
- Mecanismos defectuosos.
- Estructuras bloqueando parcialmente el recorrido.
Estos elementos ayudarán a transmitir que el búnker está perdiendo su estabilidad.
5. Desarrollo del gameplay
Esta sección debe ser más dinámica que las anteriores.

Los jugadores tendrán que avanzar mientras el escenario presenta diferentes obstáculos.

Acciones principales:
- Correr para avanzar rápidamente.
- Saltar sobre escombros y tuberías.
- Esquivar fragmentos que caen del techo.
- Evitar plataformas que se rompen.
- Superar huecos en el suelo.
- Coordinar sus movimientos para no separarse durante la huida.
La dificultad debe surgir principalmente de los obstáculos ambientales y del ritmo de la secuencia.

Regla de cámara cooperativa:
- Hay una sola cámara compartida que sigue a ambos jugadores (punto intermedio entre los dos, con prioridad al que va más adelante).
- Ningún jugador puede salir de la pantalla: la separación máxima entre ambos es la anchura visible (20 unidades con la resolución de referencia de 640×360 px y 32 PPU). El que va adelante se detiene en el borde derecho hasta que el otro se acerque, y el que se queda atrás no puede retroceder más allá del borde izquierdo.
- Quedarse atrás nunca provoca la muerte ni un teletransporte. Solo se reinicia el nivel si alguien muere o cae a un abismo, según las reglas de vida y muerte.
- En los puzles cooperativos (secciones 4 y 6) y en el ascensor, la cámara encuadra de forma fija a ambos jugadores y los mecanismos.
- Los valores concretos (separación, suavizado y encuadre) se ajustarán durante las pruebas.

No se introducirán enemigos nuevos durante esta sección. El peligro principal será el propio búnker.
6. Progresión de la secuencia
El colapso debe desarrollarse progresivamente para que el jugador perciba cómo aumenta el peligro.
Etapa	Desarrollo	Objetivo del jugador
1. Inicio del colapso	Se activan alarmas y aparecen las primeras vibraciones.	Comenzar a avanzar.
2. Primeros derrumbes	Caen fragmentos del techo y aparecen tuberías desprendidas.	Esquivar obstáculos.
3. Estructuras dañadas	Algunas plataformas se rompen y aparecen huecos.	Saltar y evitar caídas.
4. Deterioro avanzado	Aumentan los derrumbes y las averías de los conductos.	Avanzar sin detenerse demasiado.
5. Escape	Los protagonistas llegan al sector de evacuación militar.	Alcanzar la salida hacia la superficie.


La progresión debe transmitir que permanecer dentro del búnker es cada vez más peligroso.
7. Diseño visual y ambientación
Esta sección debe mostrar un deterioro mayor que el de las zonas anteriores.

El escenario debe conservar la identidad visual del búnker militar, pero con más destrucción y elementos en movimiento.
Elemento	Tratamiento visual
Paredes	Hormigón agrietado y parcialmente destruido.
Techos	Fragmentos desprendidos y estructuras expuestas.
Suelos	Placas metálicas dañadas y escombros.
Tuberías	Conductos doblados o desprendidos.
Plataformas	Estructuras metálicas deterioradas.
Iluminación	Luces de emergencia parpadeantes.
Cableado	Cables expuestos y chispas eléctricas.
Ambiente	Polvo, humo y vapor.


Efectos visuales:
- Polvo después de los derrumbes.
- Chispas en instalaciones eléctricas.
- Partículas de hormigón.
- Humo en zonas dañadas.
- Vapor procedente de tuberías.
- Pequeñas vibraciones del escenario durante los momentos de colapso.
8. Sonido y ambientación
El sonido será importante para transmitir el peligro y anticipar algunos obstáculos.

Sonidos ambientales:
- Alarmas de emergencia.
- Vibraciones estructurales.
- Crujidos del hormigón.
- Ruido de maquinaria averiada.
- Tuberías metálicas golpeando.
- Vapor escapando de los conductos.
Sonidos de eventos:
- Caída de fragmentos del techo.
- Rotura de plataformas.
- Derrumbes.
- Puertas metálicas averiadas.
Los sonidos deben ayudar al jugador a identificar que algo está ocurriendo cerca, especialmente cuando un obstáculo está a punto de caer.
9. Reglas de diseño
Para mantener el alcance de esta sección controlado:
1. No se introducirán enemigos nuevos.
2. No habrá jefes.
3. El peligro principal será el colapso del búnker.
4. Se utilizarán obstáculos ambientales relacionados con la destrucción de las instalaciones.
5. La perspectiva continuará siendo lateral 2D.
6. Los jugadores deberán avanzar mediante saltos, movimientos y coordinación.
7. No se introducirán puzles complejos.
8. Si cualquiera de los jugadores muere o cae a un abismo, se reinicia el nivel completo, respetando las reglas generales del juego.
9. La cámara compartida limita la separación entre los jugadores; quedarse atrás nunca provoca la muerte.
10. Transición hacia la siguiente sección
Después de superar los últimos obstáculos, Alex y Eva consiguen llegar al sector de evacuación militar.

El ruido de los derrumbes comienza a quedar atrás.

Frente a ellos encuentran el acceso a un ascensor de emergencia que conduce hacia la superficie.

Los protagonistas se aproximan a la salida y se preparan para abandonar definitivamente el búnker.

Esta transición dará comienzo a:

SECCIÓN 6 — SALIDA A LA SUPERFICIE, donde Alex y Eva descubrirán por primera vez el estado del mundo exterior después de los diez años que permanecieron en criostasis.
11. Estado del diseño
La secuencia general del colapso queda definida conceptualmente.

Todavía están pendientes:
- Distribución exacta de los obstáculos.
- Cantidad de derrumbes.
- Posición de las tuberías desprendidas.
- Diseño de las plataformas destructibles.
- Frecuencia de aparición del vapor.
- Animaciones de los derrumbes.
- Efectos de partículas.
- Efectos de cámara durante los impactos.
- Duración total de la secuencia.
Estos detalles se establecerán durante el diseño espacial y la implementación en Unity 6.

Resultado esperado: el jugador deberá sentir que el búnker está a punto de destruirse y que Alex y Eva necesitan escapar. Esta sección aumentará la tensión del nivel y preparará narrativamente el momento más importante: descubrir qué ocurrió con el mundo exterior.
Siguiente paso: SECCIÓN 6 — SALIDA A LA SUPERFICIE.

Esta será la última sección del nivel 1 y contendrá la subida en el ascensor de emergencia, la apertura de la puerta blindada y la revelación de la ciudad destruida.


LAST DAWN
NIVEL 1 — EL BÚNKER
SECCIÓN 6 — SALIDA A LA SUPERFICIE
1. Objetivo de la sección
Cerrar el primer nivel de Last Dawn y revelar al jugador cómo quedó el mundo después de la guerra nuclear.

Alex y Eva han conseguido sobrevivir al colapso del búnker. Ahora deben encontrar una salida definitiva hacia la superficie.

Esta sección será uno de los momentos visualmente más importantes del nivel, porque mostrará por primera vez el mundo exterior después de los diez años que los protagonistas permanecieron en criostasis.

La intención es transmitir sorpresa, desolación y curiosidad por descubrir qué ocurrió con la humanidad.
2. Introducción narrativa
Después de atravesar la zona de colapso, Alex y Eva llegan al sector de evacuación militar.

Frente a ellos encuentran un ascensor de emergencia que conduce hacia la superficie.

El acceso forma parte de un conducto de evacuación construido para situaciones de emergencia.

Los protagonistas entran en la cabina y comienzan a subir. Durante la subida todavía pueden escucharse las alarmas y los sonidos del búnker deteriorándose a sus espaldas.

Finalmente, llegan hasta una enorme puerta blindada que separa las instalaciones subterráneas del exterior.

La puerta está bloqueada.

Para abrirla, tendrán que utilizar nuevamente sus habilidades y cooperar.
3. Zona A — Ascensor de emergencia
Objetivo: representar la subida de Alex y Eva hacia la superficie como un momento de respiro y tensión antes de la revelación del exterior.

Los personajes entran en un ascensor de emergencia (un montacargas militar) integrado en un hueco de evacuación.

Funcionamiento:
- La cabina arranca automáticamente cuando ambos personajes están dentro.
- Los jugadores mantienen el control dentro de la cabina durante toda la subida.
- No hay enemigos, obstáculos ni daño durante el trayecto.
- Al llegar arriba, la cabina se detiene con una última sacudida y las puertas se abren frente a la puerta blindada.
Reglas de cámara y movimiento:
- La cámara continúa siendo lateral 2D y sigue el movimiento de la cabina.
- La subida es breve y es el único momento de desplazamiento ascendente del nivel.
- No se convierte el escenario en un nivel de desplazamiento vertical.
4. Elementos del escenario
El ascensor y su hueco deben conservar la estética industrial y militar del búnker.
- Cabina metálica industrial con puertas dobles de seguridad.
- Hueco de evacuación con estructuras metálicas, tuberías y cables colgantes.
- Paredes de hormigón reforzado.
- Luces de emergencia rojas y amarillas.
- Panel de control del ascensor con luces indicadoras.
5. Ambientación durante la subida
Aunque los protagonistas están cerca de escapar, el trayecto debe transmitir que el búnker sigue deteriorándose.
- Sacudidas leves de la cabina y de la cámara.
- Chispas eléctricas en cables y rieles.
- Luz parpadeante.
- Alarmas y sonidos del búnker alejándose a sus espaldas.
- Crujidos metálicos de la maquinaria del ascensor.
Estos elementos mantienen la continuidad con la sección anterior sin introducir nuevas mecánicas.
6. Zona B — Llegada a la puerta blindada
Objetivo: introducir el último mecanismo cooperativo del nivel y permitir que los protagonistas abran el acceso hacia la superficie.

Cuando el ascensor se detiene, Alex y Eva llegan a una enorme compuerta militar motorizada.

Esta puerta separa el interior del búnker del mundo exterior.

La compuerta está bloqueada y no puede abrirse automáticamente.

A un lado se encuentra un panel eléctrico y, junto a él, un mecanismo manual de apertura.

Elementos principales:
- Puerta blindada motorizada.
- Panel eléctrico.
- Palanca mecánica.
- Sistema de bloqueo.
- Cables de alimentación.
- Luces indicadoras.
- Estructuras metálicas de seguridad.
7. Resolución del mecanismo cooperativo
Para abrir la puerta, los dos personajes deberán participar.

Secuencia de interacción (mecanismo de contrapeso; sustituye a mantener dos botones a la vez, ver Nivel1Bunker.md):
1. Eva se coloca sobre la placa de presión y la mantiene: el contrapeso se alinea.
2. Alex acciona la palanca con su botón de interactuar; solo cede si Eva mantiene la placa.
3. La puerta blindada se levanta mientras Eva siga en la placa; si la suelta antes, la puerta se cierra.
4. Con la puerta abierta del todo hay una ventana de tiempo para que los dos la atraviesen; si no lo consiguen, se cierra y el mecanismo se reinicia.
5. Al atravesarla, empieza la cinemática de apertura y Alex y Eva contemplan la salida hacia el exterior.
La intención es reforzar nuevamente el concepto principal del juego: los protagonistas necesitan trabajar juntos para avanzar.

Regla de diseño: la puerta no debe poder abrirse utilizando únicamente a uno de los personajes.
8. Cinemática — Apertura de la puerta
Cuando ambos personajes completan el mecanismo, comienza una pequeña cinemática.

Durante este momento se interrumpe temporalmente el control del jugador.

Desarrollo de la cinemática:
1. La cámara muestra los mecanismos internos de la puerta.
2. Se escuchan sonidos metálicos y maquinaria pesada.
3. Los seguros comienzan a desbloquearse.
4. La puerta empieza a abrirse lentamente.
5. Una pequeña cantidad de luz comienza a entrar desde el exterior.
6. La cámara cambia de encuadre y muestra las siluetas de Alex y Eva frente a la salida.
La apertura debe ser progresiva para generar expectativa.

El jugador todavía no debe conocer completamente lo que existe al otro lado.
9. Revelación del exterior — La ciudad destruida
Objetivo: mostrar por primera vez las consecuencias de la guerra y generar impacto narrativo.

Cuando la puerta termina de abrirse, la cámara comienza a mostrar el exterior progresivamente.

Alex y Eva descubren que la ciudad está completamente destruida.

Después de diez años de criostasis, el mundo que conocían ya no existe.

Elementos visuales del exterior:
Elemento	Representación
Edificios	Construcciones derrumbadas y estructuras destruidas.
Vehículos	Automóviles abandonados y deteriorados.
Calles	Cubiertas de escombros y restos de construcciones.
Señales militares	Señalización deteriorada y abandonada.
Vegetación	Plantas creciendo entre las ruinas.
Humo	Columnas de humo a lo lejos.
Cielo	Gris y nublado.


10. Presentación cinematográfica del exterior
La revelación no debe mostrar toda la ciudad inmediatamente.

Se propone la siguiente secuencia:
1. La puerta termina de abrirse.
2. La luz exterior ilumina parcialmente el interior del conducto.
3. La cámara muestra a Alex y Eva observando el exterior.
4. Se revela una parte de los edificios destruidos.
5. La cámara comienza a alejarse.
6. Aparece una panorámica de la ciudad completamente devastada.
Los protagonistas permanecen unos segundos contemplando lo que tienen delante.

Este momento debe permitir que el jugador asimile la situación.

La intención narrativa es que el jugador comprenda que el mundo cambió completamente durante los diez años que Alex y Eva estuvieron dormidos.
11. Final del nivel
Después de la panorámica de la ciudad destruida, aparece el título:
CAPÍTULO 2 — LA CIUDAD MUERTA
El juego guarda automáticamente el progreso.

Se desbloquea el segundo nivel y el jugador podrá continuar la aventura en el siguiente escenario.

La revelación de la ciudad destruida funciona como conexión narrativa entre el primer nivel, centrado en escapar del búnker, y el segundo, centrado en explorar el mundo exterior.
12. Diseño visual e iluminación
Esta sección tendrá un contraste visual importante entre el interior del búnker y el exterior.

Interior del conducto de evacuación:
- Hormigón gris oscuro.
- Estructuras metálicas.
- Tuberías industriales.
- Luces de emergencia rojas y amarillas.
- Cables colgantes.
- Escombros y daños estructurales.
Exterior:
- Edificios destruidos.
- Calles cubiertas de escombros.
- Vehículos abandonados.
- Vegetación entre las ruinas.
- Humo a lo lejos.
- Cielo gris y nublado.
Iluminación:

El interior debe mantenerse oscuro y tener una iluminación de emergencia tenue.

Al abrirse la puerta, la luz exterior debe contrastar con la oscuridad del búnker.

Este contraste ayudará a destacar visualmente el momento de la revelación.
13. Reglas de diseño
Para mantener la coherencia con el resto del nivel:
1. La cámara seguirá siendo lateral 2D.
2. La subida en ascensor será breve y no convertirá el nivel en uno de desplazamiento vertical.
3. El ascensor no introducirá obstáculos, enemigos ni mecánicas nuevas.
4. La puerta final necesitará la cooperación de Alex y Eva.
5. No se introducirán enemigos nuevos.
6. No habrá un jefe final.
7. La apertura de la puerta tendrá una pequeña cinemática.
8. El exterior se revelará progresivamente.
9. El nivel terminará con la presentación del capítulo 2.
10. El progreso se guardará automáticamente al completar el nivel.
14. Estado del diseño
La secuencia narrativa y jugable de la salida a la superficie queda definida conceptualmente.

Todavía están pendientes los siguientes detalles:
- Dimensiones exactas del conducto de evacuación.
- Diseño definitivo del ascensor y del hueco de evacuación.
- Duración de la subida.
- Diseño visual de la puerta blindada.
- Animaciones del panel y la palanca.
- Animación de apertura de la puerta.
- Duración de la cinemática.
- Diseño definitivo de la ciudad destruida.
- Efectos de iluminación y sonido.
Estos detalles se establecerán durante el diseño espacial y la producción de los recursos gráficos.
15. Resultado esperado del nivel 1
Al completar esta sección, el jugador habrá terminado el primer nivel de Last Dawn.

Durante el recorrido habrá experimentado:
- El despertar de Alex y Eva.
- La exploración del búnker.
- La introducción al movimiento y las plataformas.
- El primer combate contra criaturas mutadas.
- El primer puzle cooperativo.
- La secuencia de escape durante el colapso.
- La subida en el ascensor de emergencia.
- La apertura de la salida hacia la superficie.
- El descubrimiento de una ciudad destruida.
El nivel termina dejando una pregunta importante:

¿Qué ocurrió realmente con la humanidad durante los diez años que Alex y Eva estuvieron en criostasis?

La respuesta comenzará a descubrirse en el siguiente escenario:

NIVEL 2 — LA CIUDAD MUERTA.
NIVEL 1 — EL BÚNKER: DISEÑO COMPLETADO
Con esta sección quedan documentadas las seis partes del primer nivel:
Sección	Nombre	Función principal
1	El despertar	Presentación de Alex y Eva.
2	Instalaciones dañadas	Exploración y plataformas.
3	Primer contacto	Introducción al combate.
4	Sistemas de seguridad	Primer puzle cooperativo.
5	Colapso del búnker	Secuencia de escape.
6	Salida a la superficie	Revelación del mundo exterior.


La estructura completa sigue el recorrido establecido en el documento original.

---

## C.4 `Docs/Personajes_Animaciones.md`

> Personajes, armas, animaciones y producción de sprites (tercera fuente de verdad).

### LAST DAWN
#### Complemento del documento de diseño — Personajes, armas y animaciones

**Motor:** Unity 6 — URP  
**Estilo visual:** Pixel art detallado Hi-Bit  
**Tipo de juego:** Acción y plataformas 2D cooperativo local  
**Personajes principales:** Alex y Eva  
**Estado:** Arte definitivo de Alex y Eva integrado (noviembre de 2026). Ver «Integración del arte definitivo» más abajo.

---

#### Decisiones cerradas en la revisión (noviembre de 2026)

| Tema | Decisión |
|---|---|
| Pistola de Alex | Munición infinita, sin recarga, solo dispara en horizontal hacia donde mira. |
| Ataques de Eva en el prototipo | Solo Horizontal Slash y Air Slash. Upward Slash y Heavy Attack quedan pendientes y no se implementan hasta nueva decisión. |
| Interacción cooperativa | Se mantiene pulsado el botón de interactuar mientras dura la operación, así que la animación Interact necesita inicio, bucle y salida. |
| Controles | Teclado compartido para dos jugadores, sin mandos (ver «Nivel1Bunker.md», sección 11). |
| Escala y resolución | 640×360 px de referencia y 32 PPU (ver sección 8.5). |

---

#### Integración del arte definitivo (noviembre de 2026)

El arte entregado por el usuario (zip «Personajes e Animaciones») se integra con `Tools/art/import_characters.py`. Los originales, sin modificar, están en `Tools/art/source/personajes`.

- **Asignación:** la tiradora con abrigo y pistola de plasma es Alex; el combatiente con katana es Eva (§3: el arma define el personaje).
- **Píxeles:** el arte nativo mide 32×40 px por fotograma. Varias hojas llegaron ampliadas a escalas no enteras; el script recupera los píxeles originales y solo usa la mitad de cada hoja que mira a la derecha (el juego voltea con flipX).
- **Escala:** el personaje mide 40 px y se muestra a 1,75 u (56 px de pantalla) con 22,86 PPU, para no cambiar el colisionador ni la jugabilidad (decisión del usuario). Lienzo de 96×64 px con los pies en el borde inferior.
- **Agacharse:** cuatro estados: `Crouch_Start` (bajar), `Crouch` (bucle quieto), `Crouch_Walk` (caminar agachado) y `Crouch_End` (levantarse). Si se levanta caminando, pasa a `Walk` sin esperar al final del clip.
- **Aterrizar moviéndose:** `Land` se corta y pasa a `Walk` o `Run` (antes esperaba al final del clip y el personaje avanzaba con la postura de aterrizaje).
- **Disparo de Alex:** levanta el arma (`AimPistol`, 0,1 s) y entonces sale el disparo. Mientras sigue disparando (pulsando seguido o manteniendo F) se queda con el arma en alto (`AimHold`, `AimWalk`, `AimRun`) y cada disparo es un fogonazo (`ShootPistol`, `ShootWalk`, `ShootRun`). Al dejar de disparar, a los 0,45 s baja el arma (`ShootRecovery`). Valores en `PlasmaPistolConfig` (`raiseTime`, `aimHoldTime`, `autoFireWhileHeld`).
- **Tajo de Eva:** katana en alto, atrás, hacia delante y extendida, sin los fotogramas con chispas de la hoja (tapaban media hoja y parecía que chocaba con algo). La animación empieza al empezar el ataque (`KatanaAttack.SlashStarted`), no en el impacto.
- **Para ajustar una animación:** se cambia la tabla `CLIPS` del script (fotogramas, fps y eventos), se ejecuta y se reconstruye el nivel.

| Clip | Origen en el zip |
|---|---|
| Idle, Walk | Hojas de idle y caminata de cada personaje |
| Run | La caminata a más fps (no hay hoja de carrera) |
| Jump, Fall, Land | Hoja de salto: impulso, tramo en el aire y aterrizaje |
| Crouch (y Shoot Crouch de Alex) | Hoja de agacharse: bajar, bucle y levantarse |
| Crouch Walk | Generada desde la postura agachada: los pies se alternan en un ciclo de 8 fotogramas y el cuerpo baja 1 px al cruzarse (no hay hoja de caminar agachado) |
| Aim Pistol, Aim Hold, Shoot Pistol, Recovery | Hoja de disparo de Alex: subir (2-3), en alto (3), fogonazo (4-7), bajar (13-15) |
| Aim Walk / Aim Run, Shoot Walk / Shoot Run | Torso de apuntado o de disparo sobre las piernas de la caminata |
| Shoot Jump | Fotogramas del salto con la pistola al frente |
| Horizontal Slash, Air Slash, Attack Recovery | Hoja de ataque de Eva (22, 23, 24 y 30-36); impacto a 0,08 s (37,5 fps) |
| Take Damage, Death | Alex: hoja «Muerte y daño». Eva: hoja de muerte (los primeros fotogramas de tambaleo sirven como daño) |
| Interact (inicio, bucle, salida) | Hoja de agacharse: no hay hoja de interacción |

**Faltan en el arte entregado (provisional hasta que exista):** carrera, interacción, daño de Eva, tajo aéreo propio, caminar agachado y disparo en carrera o agachado.

---

### 1. Objetivo del documento

Este apartado complementa el documento de diseño del Nivel 1 de *Last Dawn*. No reemplaza ni modifica los acontecimientos, escenarios o mecánicas que ya se definieron para ese nivel.

Su propósito es establecer una guía visual y técnica para diseñar a los protagonistas, sus armas y sus animaciones.

No se busca únicamente crear dos personajes visualmente atractivos. Se necesita que ambos tengan movimientos naturales, animaciones fluidas y un comportamiento coherente al desplazarse, utilizar sus armas, atacar, recibir daño e interactuar con el entorno.

La documentación servirá como referencia para generar los sprites mediante herramientas de IA y posteriormente integrarlos en Unity 6.

Los diseños deben mantener coherencia entre todas sus animaciones, evitando que los personajes cambien de apariencia, proporciones, vestimenta o equipamiento de un fotograma a otro.

### 2. Dirección artística general

Los personajes deben seguir una dirección artística común para que parezcan pertenecer al mismo videojuego.

##### 2.1. Estilo visual

- Pixel art detallado de estilo Hi-Bit.
- Inspiración visual en juegos como *Metal Slug*, adaptada a la identidad de *Last Dawn*.
- Perspectiva lateral 2D.
- Proporciones relativamente realistas dentro del estilo pixel art.
- Apariencia adulta y militar.
- Ropa táctica funcional y desgastada.
- Tecnología futurista moderada, sin exageraciones.
- Armas reconocibles y con detalles visuales.
- Animaciones con movimiento natural y buena lectura visual.

Los personajes no deben parecer caricaturas, robots ni soldados con armaduras excesivamente grandes.

##### 2.2. Coherencia visual

Todos los sprites deberán conservar:

- Las mismas proporciones corporales.
- La misma altura y dimensiones generales.
- La misma vestimenta y equipamiento.
- Los mismos colores principales.
- El mismo diseño de rostro y cabello.
- La misma apariencia de las armas.
- La misma perspectiva y orientación lateral.
- El mismo nivel de detalle y estilo de pixel art.

No se deben generar animaciones como imágenes independientes sin utilizar una referencia visual aprobada del personaje.

La referencia principal será el diseño definitivo de cada protagonista.

### 3. Diseño de personajes

#### 3.1. Alex — Ingeniero principal

**Rol narrativo:** Ingeniero responsable de aspectos técnicos del proyecto de preservación humana.

**Identidad visual:** Técnico, calculador y preparado para sobrevivir en un entorno hostil.

##### Apariencia propuesta

- Hombre adulto, de unos 30 a 35 años.
- Pelo corto oscuro.
- Barba corta.
- Visor o gafas tecnológicas sobre la frente, que lo hacen reconocible de lejos.
- Complexión física funcional y atlética.
- Chaqueta militar reforzada.
- Pantalones tácticos.
- Botas militares.
- Guantes tecnológicos.
- Cinturón con herramientas y dispositivos.
- Equipamiento técnico integrado en su vestimenta.

##### Paleta de colores propuesta

- Gris oscuro.
- Negro.
- Azul tecnológico.
- Pequeños detalles metálicos.

Los colores deberán permitir distinguirlo claramente de Eva.

##### Arma principal: pistola de plasma

Alex utiliza una pistola de plasma como arma principal.

Su estilo de combate está basado en los ataques a distancia.

El arma debe tener una apariencia futurista, compacta y funcional. No debe parecer un arma excesivamente grande que dificulte las animaciones del personaje.

##### Manejo del arma

Alex lleva la pistola de plasma en la mano durante todo el juego. No existe animación de desenfundar ni de guardar el arma.

La pistola forma parte de todas sus animaciones y debe mantener el mismo diseño, tamaño y posición de la mano en cada fotograma.

La secuencia de disparo propuesta es:

1. **Apuntar:** orienta el arma hacia el objetivo.
2. **Disparar:** realiza el movimiento de disparo.
3. **Recuperar:** vuelve a una posición estable después del disparo.

La transición entre estos movimientos debe ser natural y debe poder ejecutarse sin interrumpir el movimiento del personaje.

Reglas de disparo (definidas): la munición es infinita y no hay recarga. Alex dispara solo en horizontal, en la dirección en la que mira, sin apuntado diagonal ni vertical por ahora.

#### 3.2. Eva — Militar especializada en seguridad y contención

**Rol narrativo:** Militar especializada en seguridad y contención.

**Identidad visual:** Firme, disciplinada y preparada para enfrentamientos cercanos.

##### Apariencia propuesta

- Mujer adulta, de unos 30 años.
- Complexión atlética.
- Cabello oscuro recogido en una cola alta para facilitar el movimiento.
- Pequeña cicatriz en la mejilla.
- Uniforme táctico militar.
- Armadura ligera y protecciones.
- Pantalones tácticos.
- Botas militares.
- Guantes y equipamiento de seguridad.

##### Paleta de colores propuesta

- Verde militar.
- Negro.
- Gris oscuro.
- Pequeños detalles en arena o gris claro.

Se evita el rojo para que no se confunda con las luces de emergencia del búnker.

Su silueta debe diferenciarse claramente de Alex, incluso cuando ambos se encuentren en movimiento.

##### Arma principal: katana

Eva utiliza una katana como arma principal.

Su estilo de combate se basa en ataques cuerpo a cuerpo, movimientos rápidos y cortes precisos.

El arma debe conservar una apariencia metálica tradicional con detalles tecnológicos discretos.

La hoja es de metal claro, con marcas grabadas discretas y sin brillo de color, para que no se confunda con el plasma azul de Alex.

**Postura en reposo:** Eva sostiene la katana en una mano, a la altura de la cadera, con la hoja apuntando en diagonal hacia abajo y hacia adelante. No se muestra vaina, para no complicar las animaciones.

##### Manejo del arma

Eva lleva la katana en la mano durante todo el juego. No existe animación de desenfundar ni de envainar el arma.

La katana forma parte de todas sus animaciones y debe mantener el mismo diseño, tamaño y posición de la mano en cada fotograma.

La secuencia de ataque propuesta es:

1. **Anticipar:** prepara el movimiento de corte.
2. **Atacar e impactar:** realiza el movimiento correspondiente al tipo de corte; el arma atraviesa el área de ataque y puede producir un efecto visual de filo.
3. **Recuperar:** vuelve a una posición estable después del ataque.

El movimiento debe respetar la posición de las manos, la empuñadura y la orientación de la hoja.

No debe parecer que Eva simplemente mueve un objeto separado de su cuerpo.

### 4. Sistema de animaciones de los protagonistas

Cada personaje tendrá animaciones propias, pero ambos deberán compartir una estructura de estados coherente.

Las animaciones se dividirán en movimientos generales, combate, interacción y estados especiales.

#### 4.1. Animaciones generales de Alex y Eva

| Animación | Descripción |
|---|---|
| Idle | Personaje en reposo con el arma en la mano, con pequeños movimientos naturales. |
| Walk | Caminata normal. |
| Run | Carrera.|
| Jump | Impulso y salto. |
| Fall | Caída después de perder contacto con una plataforma. |
| Land | Aterrizaje después de un salto o caída. |
| Take Damage | Reacción al recibir daño. |
| Death | Animación de muerte. |
| Interact | Interacción con paneles, palancas y elementos del escenario. En los mecanismos cooperativos se mantiene pulsado el botón: necesita animación de inicio, bucle mientras se mantiene y salida al soltar. |

En todas las animaciones los personajes llevan el arma en la mano. No existen animaciones de desenfundar ni de guardar el arma.

No hay botón de correr. Walk se reproduce al acelerar o a velocidad reducida y Run a velocidad máxima de desplazamiento (PROVISIONAL).

Las animaciones deberán adaptarse a la personalidad y al equipamiento de cada protagonista.

Por ejemplo, Alex puede tener una postura más técnica al desplazarse, mientras que Eva puede presentar una postura más militar y disciplinada.

#### 4.2. Animaciones de Alex con pistola

Alex necesita un conjunto específico de animaciones para representar correctamente el uso de su arma.

| Animación | Descripción |
|---|---|
| Aim Pistol | Adopta la postura de apuntado. |
| Shoot Pistol | Ejecuta el movimiento de disparo. |
| Shoot Recovery | Recupera la postura después del disparo. |
| Shoot Walk | Dispara mientras camina. |
| Shoot Run | Dispara mientras corre. |
| Shoot Jump | Dispara en el aire. |

Alex puede disparar caminando, corriendo y en el aire, sin detener su movimiento.

##### Efectos visuales del disparo

El disparo debe incorporar efectos visuales independientes del sprite principal:

- Destello en la boca del arma.
- Proyectil de plasma azul o cian.
- Pequeña estela luminosa.
- Efecto de impacto al alcanzar un enemigo.
- Partículas o destellos en el punto de impacto.

Los efectos deberán sincronizarse con el momento exacto del disparo.

#### 4.3. Animaciones de Eva con katana

Eva tendrá animaciones específicas para el manejo y los ataques con su katana.

| Animación | Descripción |
|---|---|
| Horizontal Slash | Ejecuta un corte horizontal. **Incluida en el prototipo.** |
| Attack Recovery | Recupera la postura después del ataque. **Incluida en el prototipo.** |
| Air Slash | Tajo horizontal en el aire. **Incluida en el prototipo.** |
| Upward Slash | Ejecuta un corte ascendente. **PENDIENTE: fuera del prototipo.** |
| Heavy Attack | Realiza un ataque fuerte con mayor preparación. **PENDIENTE: fuera del prototipo.** |

Eva puede realizar el tajo horizontal en el aire. En el suelo se detiene un instante al cortar, lo que refuerza su papel de combatiente cuerpo a cuerpo.

##### Efectos visuales de los ataques

Los ataques podrán incluir:

- Estela del movimiento de la hoja.
- Efecto de corte.
- Pequeñas partículas al impactar.
- Reacción visual del enemigo.
- Retroceso del objetivo cuando corresponda.

Los efectos no deben ocultar completamente al personaje ni dificultar la lectura de los ataques.

El prototipo incluye solo el tajo horizontal (en el suelo y en el aire). El tajo ascendente y el ataque fuerte son una propuesta pendiente de decisión y no se implementan por ahora. Los valores de daño todavía están pendientes.

### 5. Fluidez y transiciones entre animaciones

Este apartado es especialmente importante.

No basta con que cada animación se vea bien por separado. Todas deben funcionar correctamente cuando se conectan durante el gameplay.

Por ejemplo, si Alex está corriendo y el jugador presiona el botón de disparo, la transición debe mostrar un cambio coherente de postura.

No debe producirse un salto visual entre dos posiciones completamente diferentes.

##### 5.1. Transiciones necesarias

Se deberán contemplar las siguientes transiciones:

- Idle → Walk.
- Walk → Run.
- Run → Walk.
- Walk → Jump.
- Run → Jump.
- Jump → Fall.
- Fall → Land.
- Land → Idle.
- Idle → Attack.
- Walk → Attack.
- Run → Attack.
- Jump → Attack.
- Attack → Recovery.
- Recovery → Idle.
- Cualquier estado compatible → Take Damage.
- Take Damage → Estado anterior o estado permitido.
- Estado de vida → Death.

Las transiciones deberán respetar las condiciones de movimiento y combate.

##### 5.2. Reglas de fluidez

- Evitar movimientos bruscos.
- Mantener la continuidad de la posición corporal.
- Utilizar anticipación antes de los ataques.
- Mostrar claramente el momento del impacto.
- Incorporar recuperación después de los ataques.
- Evitar que los brazos o las piernas cambien de posición sin transición.
- Mantener la orientación lateral del personaje.
- Evitar cambios repentinos en el tamaño o la silueta.
- Evitar que las armas atraviesen el cuerpo de forma visualmente incorrecta.
- Mantener una velocidad de animación coherente con el movimiento representado.

Cada animación deberá tener una duración adecuada a su función. No todas necesitan la misma cantidad de fotogramas.

### 6. Sistema de combate y daño

Los protagonistas tendrán estilos de combate diferentes.

| Característica | Alex | Eva |
|---|---|---|
| Arma principal | Pistola de plasma | Katana |
| Tipo de combate | Distancia | Cuerpo a cuerpo |
| Ataque | Proyectil | Corte |
| Efecto visual | Plasma luminoso | Estela de corte |
| Identidad de combate | Precisión y distancia | Ataques cercanos |

##### 6.1. Recepción de daño

Cuando un enemigo ataque a un protagonista:

1. Se detecta la colisión o el impacto.
2. Se aplica el daño correspondiente.
3. Se reproduce la animación de recibir daño.
4. Se muestra una reacción visual.
5. El personaje recupera el control cuando termina la reacción, según las reglas del combate.

Cada personaje comienza con **100 puntos de vida**, según las reglas generales definidas para el juego.

##### 6.2. Muerte

Cuando la vida de un personaje llega a cero:

- Se reproduce su animación de muerte.
- Se detiene su participación en el combate.
- Se aplica la regla cooperativa ya definida: si cualquiera de los jugadores muere, se reinicia el nivel completo.

No habrá un sistema de reanimación o reaparición individual.

##### 6.3. Reglas cooperativas

- Los protagonistas no pueden hacerse daño entre sí.
- Ambos personajes deben poder combatir y desplazarse simultáneamente.
- Las animaciones no deben impedir que el otro jugador continúe jugando.
- Las interacciones cooperativas deberán conservar las reglas establecidas en el diseño del nivel.

### 7. Animaciones de enemigos del Nivel 1

Los enemigos también deben contar con animaciones coherentes con el estilo visual de los protagonistas.

#### 7.1. Rata mutada

Enemigo rápido que representa una amenaza inicial para los protagonistas.

Animaciones necesarias:

- Idle.
- Run.
- Attack.
- Take Damage.
- Death.

Su movimiento debe ser rápido y agresivo, con una silueta que permita identificarlo fácilmente.

Diseño visual:

- Tamaño de un perro mediano y postura encorvada.
- Zonas sin pelo, con piel rosada grisácea.
- Ojos amarillo verdoso brillantes.
- Dientes largos.
- Cola larga con llagas.

#### 7.2. Cucaracha gigante

Enemigo más lento y resistente que la rata mutada.

Animaciones necesarias:

- Idle.
- Walk.
- Attack.
- Take Damage.
- Death.

Su desplazamiento debe transmitir peso y resistencia.

Los movimientos no deben parecer idénticos a los de la rata.

Diseño visual:

- Exoesqueleto marrón muy oscuro con placas agrietadas.
- Antenas largas.
- Mandíbulas grandes.
- Los bordes de las grietas llevan un leve brillo verde que sugiere radiación y ayuda a que se lea sobre el hormigón gris.

### 8. Reglas de producción de sprites mediante IA

Esta sección establece cómo deberán generarse los recursos visuales.

La IA deberá trabajar utilizando referencias aprobadas y respetando las especificaciones del documento.

##### 8.1. Diseño antes de animación

El orden de producción será:

1. Crear el diseño visual definitivo de Alex.
2. Revisar y aprobar su apariencia.
3. Crear el diseño visual definitivo de Eva.
4. Revisar y aprobar su apariencia.
5. Crear las referencias de las armas.
6. Definir las poses principales de combate.
7. Generar las animaciones.
8. Revisar la continuidad de los fotogramas.
9. Corregir errores visuales.
10. Preparar los sprites para Unity.

No se deberá comenzar a generar todas las animaciones antes de aprobar los diseños de referencia.

##### 8.2. Reglas para cada spritesheet

Cada spritesheet deberá cumplir estas condiciones:

- Fondo transparente.
- Fotogramas organizados correctamente.
- Dimensiones coherentes.
- Misma escala del personaje.
- Misma posición de referencia cuando corresponda.
- Sin cambios inesperados en la vestimenta.
- Sin cambios en el diseño del arma.
- Sin elementos visuales duplicados.
- Sin partes del cuerpo deformadas.
- Sin pérdida de detalles entre fotogramas.

Cada animación deberá poder revisarse individualmente.

##### 8.3. Revisión de calidad

Antes de utilizar una animación en Unity, se deberá comprobar:

- Que los fotogramas estén en el orden correcto.
- Que el movimiento sea fluido.
- Que no existan saltos de posición.
- Que las proporciones se mantengan.
- Que las armas estén correctamente sujetas.
- Que el arma sea idéntica en todos los fotogramas, sin cambios de tamaño, forma ni posición de la mano.
- Que las manos mantengan una posición coherente.
- Que las animaciones de ataque tengan anticipación, impacto y recuperación.
- Que los efectos visuales estén correctamente sincronizados.

Si una animación presenta errores, deberá corregirse antes de integrarse.

##### 8.4. Especificaciones técnicas iniciales

Valores de partida para generar los sprites. Se ajustarán después de probarlos en Unity sobre el escenario del búnker.

| Elemento | Tamaño de lienzo por fotograma | Referencia de tamaño |
|---|---|---|
| Alex y Eva | 64×64 px | Personaje de unos 56 px de alto. |
| Rata mutada | 48×32 px | Más baja que los protagonistas, pero alargada. |
| Cucaracha gigante | 64×40 px | Más grande y pesada que la rata. |

**Paleta limitada:** cada personaje y cada enemigo usará una paleta de entre 24 y 32 colores, definida en su diseño de referencia y respetada en todas las animaciones.

Todos los fotogramas de un mismo personaje o enemigo deberán usar el mismo tamaño de lienzo y la misma posición de referencia para los pies.

##### 8.5. Escala y resolución de referencia (definido)

| Elemento | Valor |
|---|---|
| Resolución de referencia | 640×360 px (16:9), escalada solo con múltiplos enteros |
| Pixels Per Unit | 32 en todos los sprites (1 unidad = 32 px = 1 metro del juego) |
| Alex y Eva | Lienzo de 64×64 px = 2×2 unidades. Personaje de 56 px = 1,75 unidades |
| Rata mutada | Lienzo de 48×32 px = 1,5×1 unidades |
| Cucaracha gigante | Lienzo de 64×40 px = 2×1,25 unidades |
| Pivote | Parte inferior central (pies) |
| Filtro | Point (no filter), sin compresión |

Los sprites no se rotan ni se escalan con valores no enteros dentro del juego.

### 9. Organización de los recursos

Se propone la siguiente estructura para mantener los archivos organizados:

```text
Assets/
└── Art/
    ├── Characters/
    │   ├── Alex/
    │   │   ├── References/
    │   │   ├── Idle/
    │   │   ├── Movement/
    │   │   ├── Combat/
    │   │   ├── Damage/
    │   │   └── Death/
    │   │
    │   └── Eva/
    │       ├── References/
    │       ├── Idle/
    │       ├── Movement/
    │       ├── Combat/
    │       ├── Damage/
    │       └── Death/
    │
    ├── Weapons/
    │   ├── PlasmaPistol/
    │   └── Katana/
    │
    └── Enemies/
        ├── MutatedRat/
        └── GiantCockroach/
```

##### Ejemplos de nombres de archivos

```text
alex_idle.png
alex_walk.png
alex_run.png
alex_jump.png
alex_fall.png
alex_aim_pistol.png
alex_shoot_pistol.png
alex_damage.png
alex_death.png

eva_idle.png
eva_walk.png
eva_run.png
eva_jump.png
eva_fall.png
eva_horizontal_slash.png
eva_upward_slash.png
eva_heavy_attack.png
eva_damage.png
eva_death.png
```

Los nombres definitivos podrán ajustarse según el formato de exportación y la organización de Unity.

### 10. Consideraciones para la integración en Unity 6

Una vez aprobados los sprites, se realizará su integración en Unity.

Se deberá contemplar:

- Importación de imágenes PNG.
- Configuración de Sprite Mode.
- Pixels Per Unit = 32 para todos los sprites (ver 8.5).
- Configuración de Filter Mode apropiado para pixel art.
- Preparación de clips de animación.
- Configuración del Animator Controller.
- Definición de parámetros para movimiento y combate.
- Configuración de transiciones.
- Sincronización de efectos visuales.
- Integración con el sistema de vida y daño.
- Pruebas de animación durante el gameplay.

Las animaciones deberán conectarse con los controles y sistemas de combate sin provocar conflictos con el movimiento de los personajes.

Los eventos de animación podrán utilizarse para sincronizar acciones concretas, como el disparo de Alex o el momento de impacto del ataque de Eva.

### 11. Propuestas pendientes de evaluación

Las siguientes ideas no deben considerarse mecánicas definitivas ni implementadas.

| Propuesta | Estado |
|---|---|
| Valores de daño de cada ataque | Pendiente de definición (hay valores provisionales en «Nivel1Bunker.md», sección 14) |
| Upward Slash y Heavy Attack de Eva | Pendiente de decisión; fuera del prototipo |
| Apuntado diagonal o vertical de Alex | Pendiente de decisión; por ahora solo dispara en horizontal |
| Cantidad exacta de fotogramas por animación | Pendiente de producción |
| Dimensiones definitivas de los sprites | Valores iniciales definidos (sección 8.4 y 8.5); se confirman tras probarlos en Unity |
| Velocidad de cada animación | Pendiente de pruebas |

No se deberán implementar estas propuestas sin una decisión posterior.

### 12. Resultado esperado

El objetivo es conseguir dos protagonistas visualmente diferenciados, pero pertenecientes al mismo universo artístico.

Alex deberá transmitir una identidad técnica y utilizar su pistola de plasma de forma natural.

Eva deberá transmitir una identidad militar y utilizar su katana con movimientos fluidos y creíbles.

Ambos personajes deberán contar con animaciones coherentes, transiciones naturales y una correcta representación de sus armas.

El resultado final deberá permitir que los protagonistas se vean bien tanto individualmente como durante el gameplay cooperativo.

La calidad visual no dependerá únicamente de que cada sprite sea detallado, sino también de que todas las animaciones mantengan continuidad, consistencia y buena lectura durante el movimiento.

---

#### Estado general de este complemento

| Elemento | Estado |
|---|---|
| Dirección artística general | Propuesta definida |
| Diseño visual de Alex | Pendiente de creación y aprobación |
| Diseño visual de Eva | Pendiente de creación y aprobación |
| Diseño de pistola de plasma | Pendiente de creación |
| Diseño de katana | Pendiente de creación |
| Lista de animaciones | Definida como planificación |
| Manejo de armas | Definido conceptualmente |
| Transiciones | Definidas como requisitos |
| Enemigos del Nivel 1 | Definidos conceptualmente |
| Sprites y spritesheets | Pendientes |
| Integración en Unity | Pendiente |

**Importante:** este complemento documenta cómo deberán diseñarse y producirse los personajes y sus animaciones. No significa que los sprites, las animaciones, el sistema de combate o los efectos ya estén creados o funcionando en Unity.

**La recomendación es conservar este apartado junto al documento del Nivel 1**, como parte de la documentación general de *Last Dawn*. Así tendrás definido tanto el primer nivel como la dirección de producción de sus protagonistas antes de comenzar a generar los recursos gráficos.

---

## C.5 `Docs/CAPAS_NIVEL1.md`

> Integración de las capas de arte del búnker: PPU, sorting layers, parallax, Tilemap, luces, niebla y sección 6.

### Capas de arte del Nivel 1 (búnker): parallax, Tilemap, luces y niebla

Arte en alta resolución (decisión del usuario, nov. 2026), integrado en las secciones 1 a 6. En la sección 6 se reutilizan el fondo, el suelo y la decoración del búnker y se añade el arte del ascensor y del puzle del contrapeso (ver «Sección 6» al final). La ciudad exterior no se toca.

La escena se genera por código: `Last Dawn/Construir nivel 1` llama a `BunkerArtBuilder.Apply` (`Assets/Editor/Builders/BunkerArtBuilder.cs`). Los cambios hechos a mano en la escena se pierden al reconstruirla: se ajusta el constructor o los prefabs.

#### Archivos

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

#### Pixels Per Unit

Referencia: Alex y Eva y el resto del juego a 32 PPU (personaje ≈ 56 px ≈ 1,75 u), cámara Pixel Perfect 640×360.

| Familia | PPU | Motivo |
|---|---|---|
| Far Background | 96 | 768 px = 8 u, la altura interior de las salas |
| Midground | 110 | la cápsula de 328 px mide 3 u |
| Playground | 170 | un tile de 170 px = 1 celda del Tilemap (1 u). Los tiles del zip (169-172 × 179-184 px) se normalizaron a 170×170 |
| Foreground | 100 | algo mayor que el midground: está más cerca de la cámara |
| Niebla | 32 | banda de 128 px = 4 u |

Nota: al ser arte de alta resolución mostrado por una cámara Pixel Perfect de 640×360, cada píxel de pantalla muestrea varios píxeles del arte (filtro Point). Si se nota parpadeo al desplazarse, la solución es reducir las piezas a 32 PPU (opción descartada por ahora).

#### Sorting Layers (de atrás hacia delante)

`BackgroundFar` (Far Background) → `Fog_Back` → `Background_Mid` → `BackgroundNear` (estructuras de la sección 6) → `Default` (Playground: Tilemap del suelo) → `Props` → `Characters` (jugadores y enemigos) → `Effects` → `Fog_Front` → `Foreground`.

`Fog_Back` va entre el fondo lejano y el midground (paso 8), para no velar la decoración.

#### Parallax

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

#### Playground (Tilemap)

- `Level/Playground/Tilemap_Suelo`: suelo (fila y = −1 con superficie, fila y = −2 de relleno), techo (y = 8 y 9) y pared de inicio (x = −1), en las mismas celdas que los bloques anteriores.
- Tilemap Collider 2D (Merge) + Composite Collider 2D (polígonos, sin bordes fantasma) + Rigidbody2D estático, capa Ground.
- Bordes de los abismos de la sección 5: esquinas y franja de peligro. Rejillas y ventilación del suelo en los puntos donde aparecen ratas y cucarachas (sección 3).
- Los obstáculos de la sección 2, los peligros de la sección 5, la mampara y las compuertas conservan su BoxCollider2D: solo cambia su sprite (piezas de la hoja en modo Tiled).

#### Midground, decoración y foreground

Las posiciones están en las tablas `Mid`, `Deco` y `Fg` de `BunkerArtBuilder` (sección, x relativa, pieza, y).

- Midground: tinte `MidTint` (desaturado frío). Las piezas apoyadas bajan 0,2 u para que la base quede tras el borde del suelo.
- Foreground: solo en el techo o por debajo del suelo, tinte azul pizarra con alfa 0,88 (`ForegroundTint`). La tubería rota lleva partículas de goteo.

#### Luces

- Global Light 2D: azul frío (0,6, 0,68, 0,9), intensidad 0,5.
- Las luces existentes de las secciones 1 a 5 se reutilizan y se agrupan en `Level/Lighting/S1..S5`.
- Nuevas luces rojas con caída suave y parpadeo `LightFlicker` en cápsulas, consolas, escritorio y luces de emergencia del midground (`Level/Lighting/Midground` → cada luz va dentro de su pieza para seguir el parallax).
- Ajuste del parpadeo: `LightFlicker` → mínimo, máximo, velocidad y «erratic» (ruido: 0 = pulso suave, 1 = parpadeo brusco).

#### Niebla

`Level/FX_Fog/Fog_Back` (opacidad 0,18) y `Fog_Front` (0,06, muy tenue). `FogLayer`: color, opacidad, velocidad de deriva, variación y periodo.

#### Sección 6: ascensor y puzle del contrapeso

Originales: 8 JPG del usuario sin canal alfa (el damero de «transparencia» venía pintado). Se conservan en `Tools/art/source/ascensor`. `Tools/art/prepare_elevator_art.py` quita el damero, recorta las piezas y alinea la base de las piezas con estados. Salida: `Assets/Art/Nivel1_Bunker/Capas/Ascensor` (PPU y pivote por pieza en `BunkerLayers.ElevatorPieces`).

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

#### Objetos retirados a `Level/_OLD` (desactivados, no borrados)

Por sección:

- **S1:** BackWall, FondoLejano, PuertaAveriada_Salida (marco con franjas), EquipoMedico, PanelAveriado, Base_Alex, Base_Eva.
- **S2:** BackWall, FondoLejano, PuertaAutomatica_Entrada, PuertaIndustrial_Mantenimiento, MonitorApagado, CablesSuelo, ConductoVapor_A, ConductoVapor_B, TuberiasGrandes, PanelElectrico (decorativo).
- **S3:** BackWall, FondoLejano, ConductoVentilacion, PanelesAveriados, MarcasPared_1, MarcasPared_2.
- **S4:** BackWall, SenalizacionMilitar, CablesDanados.
- **S5:** BackWall, FondoLejano, TerminalAviso, Relleno_0..4.
- **S6:** BackWall (planta baja y superior), FondoHueco, RielIzq, RielDer, CablesColgantes, TuberiasHueco y los mecanismos del puzle anterior (PanelElectrico_S6, PalancaApertura_S6). Suelo, techo, paredes del hueco y TechoHueco: sustituidos por el Tilemap.
- **Suelo y techo** de S1-S5 y `LevelCaps/WallStart`: sustituidos por el Tilemap.

Para recuperar uno: quitarlo de la tabla `RetireList` (o del bloque del Tilemap) en `BunkerArtBuilder` y reconstruir.

---

## C.6 `Docs/REGISTRO_DECISIONES.md`

> Todas las decisiones tomadas durante el desarrollo, numeradas.

### Registro de decisiones

Formato: duda · elección · motivo. Siempre la opción más simple y reversible.

| # | Fecha | Duda | Elección | Motivo |
|---|---|---|---|---|
| 1 | 2026-11-07 | Qué plantilla usar para URP 2D en Unity 6000.3.26f1 | Plantilla incluida `com.unity.template.2d-cross-platform-2d-6.1.6` (Universal 2D) | Es la plantilla URP 2D oficial instalada con el editor; gratuita. |
| 2 | 2026-11-07 | Raíz del proyecto | La carpeta `LAST_DAWN_GAME` es la raíz del proyecto Unity; los 3 documentos están en `Docs/` | Lo pide el prompt. |
| 3 | 2026-11-07 | Cómo controlar el editor abierto (no hay Unity CLI instalado; el modo batch no funciona con el proyecto abierto) | Puente propio por archivos: `Assets/Editor/ClaudeBridge` + `Tools/bridge.sh` (compilar, tests, Play Mode, ejecutar métodos estáticos) | Gratuito, sin instalar nada, sin red y reversible (borrar la carpeta). |
| 4 | 2026-11-07 | Cinemachine no viene en la plantilla | Añadido `com.unity.cinemachine` 3.1.4 | Lo exige el prompt; gratuito. |
| 5 | 2026-11-07 | «Caminar 3 / correr 5,5» sin botón de correr | Al mantener la dirección se camina a 3 u/s y tras `timeToRun` = 0,35 s se acelera a 5,5 u/s | Una sola entrada de movimiento, como pide §11; valor en ScriptableObject. |
| 6 | 2026-11-07 | ¿Salto de altura variable? | Salto de altura fija (2,5 u) | Los documentos no definen salto variable; no se inventa mecánica. |
| 7 | 2026-11-07 | Separación máxima exacta | Ancho visible 20 u menos 1 u de margen a cada lado = 18 u (configurable en `CameraConfig`) | Con 20 u exactas, medio cuerpo quedaría fuera de pantalla. |
| 8 | 2026-11-07 | «Prioridad al que va más adelante» | El punto seguido es el punto medio desplazado hasta 2 u hacia la derecha (el nivel avanza a la derecha), sin sacar a nadie de la zona utilizable | Cumple la regla y nunca deja a un jugador fuera de cuadro. |
| 9 | 2026-11-07 | ¿Colisionan los jugadores entre sí o con los enemigos? | No se empujan entre ellos; el contacto con enemigos es por triggers (sin bloqueo físico) | No hay daño entre jugadores y así nadie se queda atascado; lo más simple. |
| 10 | 2026-11-07 | Escalado de pantallas que no son múltiplo de 640×360 | Pixel Perfect Camera con Crop Frame = Windowbox (bordes negros) | §12 pide escalar solo por enteros; pantallas no 16:9 siguen PENDIENTE. |
| 11 | 2026-11-07 | Longitud de las secciones 2–6 (solo la 1 tiene medidas) | Blockout provisional: S1 18 u, S2 64, S3 72, S4 26, S5 72, S6 32 (en `LevelLayout.cs`) | Valores de partida para probar; se ajustan con pruebas. |
| 12 | 2026-11-07 | Cómo se construye la escena | `Last Dawn/Construir nivel 1` regenera escena y prefabs desde código; el balance vive en ScriptableObjects, que no se sobrescriben | Blockout reproducible y fácil de cambiar. |
| 13 | 2026-11-07 | Bloques de blockout | SpriteRenderer en modo Tiled (sin escalar sprites) | Respeta la regla de no escalar con valores no enteros. |
| 14 | 2026-11-07 | Valores de retroceso y pérdida de control al recibir daño (solo «retroceso corto») | Retroceso 4 u/s horizontal y 4 u/s vertical; 0,25 s sin control; parpadeo durante 1 s de invulnerabilidad | Valores de partida en `PlayerHealthConfig`. |
| 15 | 2026-11-07 | Tiempos del tajo de Eva (no definidos) | Anticipación 0,08 s, recuperación 0,2 s, pausa en el suelo 0,25 s; área 1,5 × 1,2 u delante | Valores de partida en `KatanaConfig`. |
| 16 | 2026-11-07 | Cómo evitar daño entre jugadores | Cada `Health` tiene equipo; ningún golpe afecta a su propio equipo | Regla de §5; lo más simple. |
| 17 | 2026-11-07 | Qué pasa tras morir antes de existir la pantalla de reintento | `LevelFlow` espera 1,5 s y recarga la escena; en la fase 7 la pantalla de reintento toma el control | Reinicio completo sin checkpoints (§5). |
| 18 | 2026-11-07 | Caer fuera del mapa | Zona letal de seguridad bajo todo el nivel (y = −8), igual que un abismo | Evita estados imposibles. |
| 19 | 2026-11-07 | Origen del disparo | 0,75 u delante y 1,05 u sobre los pies | Altura de la mano en el lienzo de 64 px. |
| 20 | 2026-11-07 | Detección, alcance y tiempos de ataque de los enemigos (no definidos) | Detección 9 u; rata: alcance 1 u, anticipación 0,2 s, mordida sin desplazamiento; cucaracha: alcance 1,3 u, anticipación 0,35 s, embestida corta de 5 u/s durante 0,15 s | Valores de partida en `RatConfig` y `RoachConfig`. |
| 21 | 2026-11-07 | Cadencia «cada 1 s / 1,5 s» | Tiempo entre el inicio de dos ataques consecutivos al mismo objetivo | Lectura más directa del valor. |
| 22 | 2026-11-07 | ¿Daño por contacto? | No: los enemigos solo hacen daño con su ataque (mordida o embestida) | Los documentos solo describen mordidas y embestidas. |
| 23 | 2026-11-07 | Cómo «aparecen» los enemigos | Cada encuentro tiene un disparador; sus enemigos están desactivados hasta que un protagonista lo cruza | Progresivo y garantiza que no haya nada en la entrada. |
| 24 | 2026-11-07 | Longitud del tramo de entrada sin criaturas en la sección 3 | 14 u desde la mampara; encuentros con disparador en +16, +38 y +56 u | «Las primeras ratas aparecen después de ese tramo». |
| 25 | 2026-11-07 | Cantidad de enemigos por encuentro | 3 ratas; 2 cucarachas; 2 ratas + 1 cucaracha | «Unas pocas», sin saturar; se ajusta con pruebas. |
| 26 | 2026-11-07 | ¿Los enemigos chocan entre sí? | No (pueden solaparse) | Evita atascos; lo más simple. |
| 27 | 2026-11-07 | ¿Los encuentros bloquean el avance? | No | Los documentos no lo piden; no se inventa mecánica. |
| 28 | 2026-11-07 | Blockout espacial de cada sección (los documentos son conceptuales) | S1: cápsulas en x 6–8 y 10–12, terminal en x 3, salida a la derecha. S2: zona A 32 u y zona B 32 u, obstáculos ≤ 1,5 u, mampara al final con paso de 3,25 u de alto. S4: panel en +7, palanca en +14, compuerta en +20. S6: hueco de ascensor de 6 u y 14 u de subida, puerta blindada en +30 de la planta superior y exterior hasta +80 | Medidas de partida en `SectionBuilders.cs`; se ajustan con pruebas. |
| 29 | 2026-11-07 | ¿El vapor de la sección 2 hace daño? | No: en la sección 2 el vapor es solo visual | «Dificultad baja» y «no se puede caer»; el vapor peligroso es de la sección 5. |
| 30 | 2026-11-07 | Interactuables de las secciones 1 y 2 | Solo la terminal principal (práctica de «interactuar») | El resto de interactuables definitivos está PENDIENTE (§15). |
| 31 | 2026-11-07 | ¿Quién usa cada mecanismo cooperativo? | Panel eléctrico: solo Alex. Palanca: solo Eva | «Su interacción corresponde a Alex / Eva» (DistribucionNivel1, sección 4). |
| 32 | 2026-11-07 | Textos de tutorial en pantalla | No se añaden carteles de controles en el nivel; los controles están en el menú (fase 7) y la terminal enseña «interactuar» | La interfaz mínima de §13 no incluye ayudas en pantalla. |
| 33 | 2026-11-07 | Texto en pantalla | UGUI con la fuente heredada integrada (LegacyRuntime) | No requiere importar recursos de TextMeshPro; se cambia fácilmente. |
| 34 | 2026-11-07 | Capa de fondo lejano | Siluetas con parallax (factor 0,5) dibujadas sobre la pared de fondo | La pared opaca ocultaría una capa situada detrás. |
| 35 | 2026-11-07 | ¿Dónde se muestra la barra compartida? | Barra en el mundo, sobre el punto medio entre panel y palanca; visible cuando un jugador válido está cerca o hay progreso | Ambos la ven mientras miran su mecanismo. |
| 36 | 2026-11-07 | Duración de la apertura de las compuertas | 3 s, deslizándose hacia arriba (`CoopInteractionConfig.doorOpenDuration`) | «Lenta y mecánica»; valor de partida. |
| 37 | 2026-11-07 | Cuándo se activa el encuadre fijo | Cuando los dos protagonistas están dentro de la zona del puzle o de la cabina; si uno sale, vuelve la cámara que sigue a ambos | Así nunca queda nadie fuera de cuadro. |
| 38 | 2026-11-07 | Ascensor: espera, velocidad y puertas | Arranca 0,75 s después de que estén los dos dentro, cierra la puerta de entrada, sube 14 u a 2 u/s (7 s), sacudida final y abre la salida tras 0,6 s | «Subida breve»; valores en `ElevatorConfig`. |
| 39 | 2026-11-07 | Puzle de la sección 6 hasta la fase 8 | Al completarse abre la puerta blindada; en la fase 8 se sustituye por la cinemática | Permite probar el recorrido completo antes de las cinemáticas. |
| 40 | 2026-11-07 | Protección del puente | El puente rechaza compilar, construir o lanzar tests si el usuario está en Play Mode | Evita interrumpir las pruebas del usuario. |
| 41 | 2026-11-07 | Daños de los peligros del colapso (no definidos) | Fragmento de techo 20, tubería 15, vapor 10 (la invulnerabilidad de 1 s limita la frecuencia) | Valores de partida en `CollapseConfig`; ninguno mata de un golpe. |
| 42 | 2026-11-07 | Aviso del techo que cae | Marca roja parpadeante en el suelo durante 0,9 s antes de la caída; se activa cuando un jugador está a 4 u | «Caídas repentinas» pero legibles y esquivables. |
| 43 | 2026-11-07 | ¿Qué queda tras un derrumbe? | El fragmento o la tubería queda en el suelo como obstáculo bajo (≤ 1 u) que se puede saltar | «Posibilidad de bloquear temporalmente el camino» sin dejar bloqueos sin salida. |
| 44 | 2026-11-07 | Plataformas que se rompen | Se rompen tras 0,6 s con alguien encima (tiemblan antes) y reaparecen a los 3 s | Si no reapareciera, el segundo jugador no podría cruzar. |
| 45 | 2026-11-07 | Vapor intermitente | 1,5 s activo y 2 s apagado, con 0,4 s de aviso; daña solo mientras está activo | Valores de partida en `CollapseConfig`. |
| 46 | 2026-11-07 | Distribución del colapso | Huecos de 2–3 u y uno de 6 u con plataforma frágil en medio; al menos 4 u libres de peligros antes de cada borde | Un peligro justo antes de un hueco provocaba caídas injustas en las pruebas. |
| 47 | 2026-11-07 | Aviso «INTEGRIDAD ESTRUCTURAL COMPROMETIDA.» | Mensaje en pantalla al entrar en la sección 5 y vibraciones periódicas de cámara mientras se recorre | Sección 5 del diseño. |
| 48 | 2026-11-07 | Pantalla de reintento | Aparece 1,5 s después de la muerte, con el juego en pausa; sustituye al reinicio automático | §13. |
| 49 | 2026-11-07 | Navegación de menús | Arriba/abajo con flechas o W/S y Enter para confirmar; Esc vuelve desde «Controles» | §13 pide arriba/abajo y Enter; con un teclado compartido, ambos jugadores pueden navegar. |
| 50 | 2026-11-07 | Dónde se guarda | `Application.persistentDataPath/save.json` con niveles completados y desbloqueados | Guardado JSON pedido en la fase 7. |
| 51 | 2026-11-07 | Qué pasa tras «CAPÍTULO 2 — LA CIUDAD MUERTA» | Se guarda el progreso (nivel 2 desbloqueado) y, a los 6 s, se vuelve al menú principal | El nivel 2 todavía no existe. |
| 52 | 2026-11-07 | Cinemáticas | Timeline con pista de Cinemachine y marcadores propios (`CinematicEventMarker`) para los eventos; bloquean el control y la pausa mientras duran | Pedido: Timeline + Cinemachine; los eventos quedan fuera de los marcadores y son fáciles de cambiar. |
| 53 | 2026-11-07 | «La cámara se aleja» en la revelación | Paso lento (fundido de 4 s) entre un plano del exterior y una panorámica más a la derecha y arriba, con parallax | La Pixel Perfect Camera no permite cambiar el zoom; un zoom no entero rompería el pixel art. |
| 54 | 2026-11-07 | ¿Se pueden saltar las cinemáticas? | No | PENDIENTE en §13 y §15; no se implementa. |
| 55 | 2026-11-07 | Audio | Marcadores «Sound» en las cinemáticas que solo registran el evento; sin clips | El prompt pide estructura sin audio definitivo. |
| 56 | 2026-11-07 | Exterior oculto hasta el final | El límite de la cámara compartida termina en la puerta blindada; las cámaras de la cinemática sí ven el exterior | Para que la revelación no se vea antes de tiempo. |
| 57 | 2026-11-07 | Siluetas frente a la salida | Al cambiar de plano, los dos protagonistas se colocan ante la puerta y se oscurecen | «Muestra las siluetas de Alex y Eva frente a la salida». |
| 58 | 2026-11-07 | Parámetros del Animator | Speed, VerticalSpeed, Grounded, IsRunning, Attack (trigger), Hurt (trigger), Dead, Interacting | Cubren todos los estados y transiciones de §4 y §5.1. |
| 59 | 2026-11-07 | Clips de animación sin arte | Clips vacíos con los nombres de archivo de §9; se rellenan con «Last Dawn/Arte/Rellenar clip con spritesheet» | No se inventan sprites; el sistema queda listo. |
| 60 | 2026-11-07 | Ataques de Eva en el Animator | Solo HorizontalSlash, AirSlash y AttackRecovery | Ascendente y fuerte están PENDIENTES. |
| 61 | 2026-11-07 | Corte de spritesheets | Rejilla del lienzo del personaje (64×64, 48×32 o 64×40) con pivote en los pies; los PNG de carpetas «Sheets» se importan en modo Multiple | §8.4 y §8.5. |
| 62 | 2026-11-07 | Nuevo esquema de teclas (pedido por el usuario) | Alex: A/D, Espacio, F, E, S. Eva: ←/→, Enter, L, Mayús der., ↓. Esc pausa | Decisión del usuario; actualizado en Nivel1Bunker.md §11. |
| 63 | 2026-11-07 | «Enter Derecho» para el salto de Eva | Enter principal y también Enter del teclado numérico | Funciona en portátiles sin teclado numérico. |
| 64 | 2026-11-07 | Agacharse: movimiento | Agachado no se camina ni se salta; sí se puede girar para apuntar | Lo más simple; el usuario pidió agacharse para disparar. |
| 65 | 2026-11-07 | Agacharse: tamaño y disparo | Cuerpo de 1,1 u (de pie 1,7 u); Alex dispara a 0,45 u de altura | Alcanza a ratas (0,7 u) y cucarachas (0,85 u). Valores en `PlayerMovementConfig` y `PlasmaPistolConfig`. |
| 66 | 2026-11-07 | ¿Qué hace Eva agachada? | Solo baja la postura; su tajo es el mismo | Su área de corte ya alcanza a los enemigos bajos; no se inventa un ataque nuevo. |
| 67 | 2026-11-07 | Créditos de Pixel Engine (28) | 4 referencias con pe_image_v1 (24 créditos): Alex, Eva, rata y cucaracha. No alcanzan para animaciones (20–26 cada una) | Las referencias son el primer paso que pide §8.1. |
| 68 | 2026-11-07 | Animaciones sin créditos | Hojas procedurales a partir de las referencias (Tools/art/generate_art.py): respiración, balanceo de piernas, agachado, fogonazo, arco del tajo, daño y muerte | Funcionales y coherentes; sustituibles por arte hecho a mano con el mismo nombre de archivo. |
| 69 | 2026-11-07 | Altura de la figura | Referencias reducidas a 56 px de alto (vecino más cercano) en lienzo de 64×64 | §12: personaje de 56 px. |
| 70 | 2026-11-07 | Tileset, decoración, fondos, interfaz y VFX | Generados por código en pixel art (16×16 px por tile); no se instala LibreSprite ni se descargan paquetes | Gratuito, reproducible y sin licencias de terceros. |
| 71 | 2026-11-07 | Audio | Efectos y música sintetizados por código (estilo sfxr) en vez de Bfxr o Kenney | Mismo resultado retro, sin descargas ni licencias. |
| 72 | 2026-11-07 | AudioMixer | Grupos Master, Music, SFX y Ambience; volúmenes expuestos; creado con la API interna del editor | No hay API pública para crear grupos. |
| 73 | 2026-11-07 | Eventos de animación | Disparo en el fotograma 0, tajo en 1/12 s (= anticipación 0,08 s), mordisco de rata a 0,2 s, embestida a 0,33 s; pasos y aterrizajes | El sonido y los efectos coinciden con la lógica. |
| 74 | 2026-11-07 | Opciones | Volumen general, música y efectos (pasos del 10 %), reasignación de las 12 teclas de juego y restablecer; guardado en settings.json | Pedido por el usuario; Esc reservada para la pausa y sin teclas repetidas. |
| 75 | 2026-11-07 | Ejecutable | Windows x64, pantalla completa en ventana a 1920×1080 por defecto (Builds/Windows/LastDawn.exe) | Build pedido; la carpeta Builds está en .gitignore. |
| 76 | 2026-11-07 | Animaciones demasiado estáticas (petición del usuario) | Animación v2 (Tools/art/anim_v2.py): 365 fotogramas en total; ciclos de 12 fotogramas al caminar o correr con cada pierna independiente; 6 en salto, caída y aterrizaje; 8 en el disparo; 12 en el tajo; 10–14 en enemigos; 10–24 fps según la animación | Más fluidez; los eventos siguen sincronizados (tajo en el fotograma 2 a 24 fps, mordisco en el 3 a 15 fps, embestida en el 7 a 20 fps). |
| 77 | 2026-11-08 | Arte por capas del búnker (zip del usuario) en alta resolución | PPU por familia: Far 96, Mid 110, Playground 170 (1 tile = 1 u), Foreground 100; personajes siguen a 32 PPU | Decisión del usuario frente a reducir todo a 32 PPU. Detalle en Docs/CAPAS_NIVEL1.md. |
| 78 | 2026-11-08 | Suelo y techo de las secciones 1–5 | Tilemap con Tilemap Collider 2D + Composite Collider 2D en las mismas celdas; obstáculos, peligros y compuertas conservan su BoxCollider2D | Aprobado por el usuario; la geometría jugable no cambia (tests de geometría y recorrido completo). |
| 79 | 2026-11-08 | Orden de Sorting Layers | BackgroundFar, Fog_Back, Background_Mid, BackgroundNear, Default, Props, Characters, Effects, Fog_Front, Foreground | El paso 8 pide Fog_Back entre el fondo lejano y el midground; se mantienen los nombres existentes (Characters = jugadores). |
| 80 | 2026-11-08 | Factores de parallax | Far 0,92 · Fog_Back 0,8 · Mid 0,4 (antes 0,6: asomaban piezas de la sala vecina) · Fog_Front −0,1 · Foreground −0,2; eje Y bloqueado | Rangos sugeridos por el usuario (0 = mundo, 1 = cámara). Cada pieza se ancla a su x. |
| 81 | 2026-11-08 | Limpieza por coherencia | Fondos planos, marcos de puerta con franjas y rectángulos de color de S1–S5 desactivados en Level/_OLD (no borrados) | Aprobado por el usuario. |
| 82 | 2026-11-08 | Cápsulas de otros ocupantes | En la sala de criostasis: una con cuerpo, una rota y la máquina de criogenia, como fondo | Aprobado por el usuario («ocupantes de fondo»). |
| 83 | 2026-11-08 | Marcas en las paredes (sección 3) | Se sustituyen los rectángulos por dos sprites de marcas de garras generados por código | Nivel1Bunker.md exige «marcas en las paredes» en el primer tramo. |
| 84 | 2026-11-08 | Sección 6 | Sin cambios (hueco, ascensor, planta superior y ciudad); marcada en Level/Vertical_Pendiente | Petición del usuario: arte distinto más adelante. |
| 85 | 2026-11-08 | Arte definitivo de los personajes (zip del usuario) | La tiradora con pistola de plasma es Alex y el combatiente con katana es Eva | Personajes_Animaciones.md §3: el arma define a cada personaje. |
| 86 | 2026-11-08 | Escala del arte nuevo (40 px de alto) | Se muestra a 1,75 u con 22,86 PPU; colisionador y jugabilidad sin cambios | Decisión del usuario frente a 40 px nativos (habría que cambiar el colisionador) o ×2 (2,5 u). |
| 87 | 2026-11-08 | Hojas ampliadas a escala no entera | `Tools/art/import_characters.py` recupera los píxeles de 32×40 (rejilla estimada por hoja y fase por celda) y usa solo la mitad que mira a la derecha | Pixel art limpio con un tamaño de píxel uniforme; el juego voltea con flipX. |
| 88 | 2026-11-08 | Animaciones que faltan en el zip | Run = caminata más rápida; Interact = agacharse; daño de Eva = tambaleo de la hoja de muerte; tajo aéreo = el tajo del suelo; disparo caminando = torso del disparo sobre las piernas de la caminata; disparo agachado = postura agachada | No se inventa arte nuevo; se reutilizan fotogramas del propio personaje hasta tener las hojas. |
| 89 | 2026-11-08 | Agacharse | Crouch_Start, Crouch (bucle) y Crouch_End en el Animator | El arte trae la bajada y la subida; un solo bucle repetiría la bajada. |
| 90 | 2026-11-08 | Tajo de Eva | 8 fotogramas a 25 fps, impacto en el 2 (0,08 s = KatanaConfig.windup) | La hoja original dura 2 s; se toma el tramo del golpe para que la animación coincida con la lógica. |
| 91 | 2026-11-08 | Puzle final de la sección 6 (petición del usuario) | Mecanismo de contrapeso: Eva mantiene la placa de presión, Alex mantiene E en la palanca (1 s), la puerta sube (3 s) y queda abierta 10 s para escapar; si no escapan, se cierra y se reinicia | Sustituye a mantener dos botones (repetía la sección 4). Tiempos en `CounterweightPuzzleConfig` (PROVISIONALES). |
| 92 | 2026-11-08 | ¿Eva debe seguir en la placa durante el escape? | No: con la puerta abierta del todo, el mecanismo se bloquea durante la ventana de escape | Si no, Eva nunca podría salir. |
| 93 | 2026-11-08 | Puerta que se cierra con alguien debajo o fuera | Antes de cerrarse, quien esté en el hueco o al otro lado vuelve al interior, junto a la puerta | La puerta nunca se cierra sobre un personaje ni deja a uno fuera de la cámara. |
| 94 | 2026-11-08 | Límite tras la puerta | Colisionador invisible 0,5 u más allá del borde exterior de la puerta; «atravesar» = pasar 0,9 u antes de ese borde | El exterior sigue oculto hasta la cinemática (decisión 56). |
| 95 | 2026-11-08 | Cinemática de salida | Empieza al atravesar la puerta los dos (antes, al completar el puzle); las siluetas se colocan en el hueco de la puerta | La puerta ya se abre en juego. |
| 96 | 2026-11-08 | Sprites del ascensor y del puzle (JPG del usuario) | Damero pintado eliminado por script; contornos a mano para la placa (fondo pizarra del mismo color que el sprite); originales conservados | Los JPG no tienen canal alfa. |
| 97 | 2026-11-08 | Escala del arte de la sección 6 | PPU por pieza: plataforma = 6 u (ancho del hueco), puerta 3 × 3,6 u, palanca 1,5 u, placa 1,7 u | Cada imagen original tenía su propia escala. |
| 98 | 2026-11-08 | Puerta blindada | 3 u de ancho y 3 u de colisión; encima, dintel de celdas del Tilemap hasta el techo; la puerta pasa de x 30 a x 29 (relativa) | El sprite mide 3 × 3,6 u; así cabe entera en el encuadre fijo del pasillo. |
| 99 | 2026-11-08 | Animación de la puerta | Tres sprites (cerrada, abriéndose desde el 25 %, abierta al 100 %) con temblor de 1 px, polvo y sonidos existentes | Sin rotación ni escala (regla de pixel art); es el arte disponible. |
| 100 | 2026-11-08 | Panel eléctrico de la puerta (§6B) | Se mantiene como decoración junto a la palanca | El nuevo puzle no lo usa, pero el documento lo pide en el escenario. |
| 101 | 2026-11-08 | Entrada del ascensor | Cadena de seguridad vertical que aparece al cerrarse la entrada; la compuerta de salida es la dibujada en la plataforma | No hay sprite de puerta de cabina. |
| 102 | 2026-11-09 | Caminar agachado (petición del usuario) | Los dos caminan agachados a 1,2 u/s (`PlayerMovementConfig.crouchWalkSpeed`, PROVISIONAL), sin correr ni saltar | Sustituye a la decisión 64 (agachado no se movía). |
| 103 | 2026-11-09 | Animación de caminar agachado | Generada desde el fotograma agachado de cada personaje: ciclo de 8 pasos con los pies alternos y 1 px de balanceo; la katana de Eva no se mueve | No hay hoja de caminar agachado en el arte entregado. |
| 104 | 2026-11-09 | Aterrizar moviéndose | `Land` pasa enseguida a `Walk`/`Run` (o a agacharse); solo termina el clip si se aterriza quieto | Antes avanzaba con la postura de aterrizaje («parece que avanza parado»). |
| 105 | 2026-11-09 | Disparo de Alex (petición del usuario) | Levanta el arma en 0,1 s y entonces sale el disparo; disparando seguido o con la tecla mantenida el arma sigue en alto; 0,45 s después del último disparo la baja | Valores en `PlasmaPistolConfig`. La cadencia (3/s) no cambia. |
| 106 | 2026-11-09 | Mantener F | Sigue disparando a la cadencia normal (`autoFireWhileHeld`, desactivable) | «Si dispara constantemente se queda ahí el arma disparando». |
| 107 | 2026-11-09 | Tajo de Eva (petición del usuario) | Fotogramas 22, 23, 24 y 30-36 a 37,5 fps (impacto a 0,08 s); sin los fotogramas con chispas de la hoja; la animación empieza con el ataque | Las chispas tapaban media hoja y parecía que chocaba; antes la animación arrancaba en el impacto, 0,08 s tarde. |

---

## C.7 `Docs/PLAN.md`

> Plan por fases con criterios de aceptación.

### Plan — Nivel 1 El búnker

Estados: ⬜ pendiente · 🔄 en curso · ✅ hecha

| # | Fase | Estado | Criterios de aceptación |
|---|---|---|---|
| 0 | Organización | ✅ | Proyecto Unity 6000.3.26f1 URP 2D creado, Git, CLAUDE.md, PLAN, REGISTRO. |
| 1 | Base y movimiento | ✅ | Escena única con 6 sectores; Alex y Eva se mueven, saltan, colisionan; cámara compartida con límite de separación 20 u; píxel perfecto 640×360/32 PPU. |
| 2 | Vida y combate | ✅ | 100 de vida; disparo horizontal infinito de Alex; tajo de Eva suelo/aire; daño, retroceso, invulnerabilidad 1 s; muerte/abismo reinicia el nivel. |
| 3 | Enemigos | ✅ | Rata y cucaracha con valores de §14; encuentros progresivos (ratas, cucarachas, mixto); nada en la entrada de la sección 3. |
| 4 | Escenario | ✅ | Blockout jugable de las 6 secciones con transiciones; sección 2 sin huecos; terminal de práctica en criostasis. |
| 5 | Cooperación y ascensor | ✅ | Puzles 4 y 6: ambos mantienen interactuar, barra 3 s, se reinicia al soltar/alejarse, nunca con uno solo. Ascensor arranca solo con los dos dentro. |
| 6 | Colapso | ✅ | Techo con aviso, tuberías, plataformas que se rompen, vapor intermitente, abismos letales. |
| 7 | Interfaz y flujo | ✅ | HUD de vida, reintento, pausa, menú principal, guardado JSON y desbloqueo nivel 2. |
| 8 | Cinemáticas y cierre | ✅ | Despertar, apertura de puerta, revelación con marcador, título «CAPÍTULO 2 — LA CIUDAD MUERTA» (Timeline + Cinemachine). |
| 9 | Preparar arte | ✅ | Animator Controllers con parámetros/transiciones del doc; importación de sprites lista. |

Pruebas obligatorias: daño/muerte, reinicio, límites de cámara y separación, interacción cooperativa, ascensor, valores de enemigos, sección 2 sin abismos. Pasada final completa con dos jugadores.

Pasada final: `FullPlaythroughTest` completa el nivel entero con dos jugadores simulados (sin teletransportes).
Acción	Alex	Eva
Mover	A / D	← / →
Saltar	Espacio	EnterDerecho
Atacar	F    L
Interactuar (mantener en los puzles)	E	SHiftDerecho
Pausa	Esc	Esc
Agacharse   S       flecha abajo

---

## C.8 `Docs/INFORME_NIVEL1.md`

> Informe del nivel escrito sobre el commit ac9e392. Lo posterior está en el registro de decisiones.

### Last Dawn — Informe del Nivel 1: El búnker

**Fecha:** 8 de noviembre de 2026 · **Último commit:** `ac9e392` (rama `master`)

El Nivel 1 se puede jugar de principio a fin con dos jugadores en el mismo teclado. Las 6 secciones están construidas, con combate, puzles cooperativos, colapso, ascensor, cinemáticas, interfaz, guardado, audio y efectos. El arte por capas del búnker cubre las secciones 1 a 6, y Alex y Eva ya llevan su arte definitivo animado. Pasan los 66 tests EditMode y los 71 PlayMode. Uno de los PlayMode recorre el nivel entero con dos jugadores simulados.

Fuente de verdad, por orden: `Docs/Nivel1Bunker.md` > `Docs/DistribucionNivel1.md` > `Docs/Personajes_Animaciones.md`. Las decisiones tomadas durante el desarrollo están en `Docs/REGISTRO_DECISIONES.md` (90 entradas).

---

#### 1. Ficha técnica

| Tema | Valor |
|---|---|
| Motor | Unity 6000.3.26f1, URP 2D |
| Jugadores | 2, cooperativo local, mismo teclado, sin mandos |
| Resolución de referencia | 640×360, Pixel Perfect Camera, 32 PPU |
| Escena | `Assets/Scenes/Nivel1_Bunker.unity`, una sola escena con 6 sectores. También `MainMenu.unity` |
| Construcción | Generada por código: `Last Dawn/Construir nivel 1` (`LevelBuilder.Build`). No se edita a mano |
| Datos de juego | Ninguna cifra en el código: 11 ScriptableObjects en `Assets/ScriptableObjects/Config` |
| Código | 74 scripts de juego en `Assets/Scripts` (namespaces `LastDawn.*`, Assembly Definitions) y constructores en `Assets/Editor` |
| Pruebas | 8 suites EditMode y 13 PlayMode (57 + 57 tests), más el puente `ClaudeBridge` para probar con el editor abierto |
| Ejecutable | Windows x64 en `Builds/Windows/LastDawn.exe` (carpeta fuera de git) |

#### 2. Estado de las fases

| # | Fase | Estado |
|---|---|---|
| 0 | Organización (proyecto, git, CLAUDE.md, plan, registro) | Hecha |
| 1 | Base y movimiento (6 sectores, movimiento, cámara compartida) | Hecha |
| 2 | Vida y combate | Hecha |
| 3 | Enemigos y encuentros | Hecha |
| 4 | Escenario (las 6 secciones con transiciones) | Hecha |
| 5 | Cooperación y ascensor | Hecha |
| 6 | Colapso | Hecha |
| 7 | Interfaz y flujo (HUD, reintento, pausa, menú, guardado) | Hecha |
| 8 | Cinemáticas y cierre | Hecha |
| 9 | Preparar arte (Animator, importación) | Hecha |
| Extra | Audio y efectos, opciones y reasignación de teclas, agacharse, build de Windows | Hecho |
| Extra | Arte por capas del búnker (parallax, Tilemap, luces, niebla) | Hecho en S1-S5 |
| Extra | Arte definitivo de Alex y Eva | Hecho |

#### 3. Estructura del nivel

Recorrido lateral de izquierda a derecha. Las salas miden 8 u de alto y el suelo está en y = 0.

| Sección | Nombre | Tramo x (u) | Contenido |
|---|---|---|---|
| 1 | El despertar (criostasis) | 0 – 18 | Cinemática inicial, tutorial y terminal de práctica. Sin enemigos |
| 2 | Instalaciones dañadas | 18 – 82 | Plataformas y obstáculos. Sin huecos ni abismos |
| 3 | Primer contacto | 82 – 154 | Tres encuentros de enemigos. Entrada sin enemigos |
| 4 | Sistemas de seguridad | 154 – 180 | Primer puzle cooperativo y cámara fija |
| 5 | Colapso del búnker | 180 – 252 | Huida con techo que cae, tuberías, vapor y abismos |
| 6 | Salida a la superficie | 252 – 292 | Ascensor, puzle final, puerta blindada y ciudad exterior |

##### Sección 1 — El despertar
- Cinemática «Despertar» (Timeline + Cinemachine): pantalla negra, alarmas, cápsulas y terminal con el estado del proyecto. Despierta primero Alex y después Eva.
- Tutorial de controles básicos en la sala de criostasis.
- La terminal principal se puede usar («interactuar») y muestra un mensaje breve.
- Atrezo: cápsulas de Alex y Eva y de otros ocupantes (una con cuerpo, otra rota), máquina de criogenia, consola y escritorio.

##### Sección 2 — Instalaciones dañadas
- 8 obstáculos de 1,5 u de alto como máximo (el salto llega a 2,5 u): escombros (2), tubería baja, tuberías caídas (2), plataforma elevada y plataformas dañadas (2).
- No tiene huecos ni abismos (DEFINIDO).

##### Sección 3 — Primer contacto
Los encuentros se activan al cruzar un disparador y los enemigos salen de rejillas del suelo.

| Encuentro | Disparador (x relativa) | Enemigos |
|---|---|---|
| 1 — Ratas | 16 | 3 ratas (x 23, 26, 29) |
| 2 — Cucarachas | 38 | 2 cucarachas (x 45, 49) |
| 3 — Combinado | 56 | 2 ratas y 1 cucaracha (x 62, 64, 67) |

Ambientación: restos de animales y marcas de garras en las paredes.

##### Sección 4 — Sistemas de seguridad
- Panel eléctrico (x 7), palanca (x 14) y compuerta (x 20). La cámara se queda fija mientras dura el puzle.
- Los dos jugadores mantienen «interactuar» a la vez y la barra compartida se llena en 3 s. Si uno suelta o se aleja, vuelve a cero. Nunca se resuelve con un solo jugador.
- Al completarse, la compuerta se abre en 3 s.

##### Sección 5 — Colapso del búnker
- Alarma de colapso con temblor de cámara durante toda la sección.
- Suelo por tramos con 4 abismos letales (x 30-33, 37-43, 45-47 y 64-67).
- Una plataforma que se rompe (x 39): cede a los 0,6 s de pisarla y reaparece a los 3 s.
- 6 caídas desde el techo con aviso de 0,9 s: 4 fragmentos (20 de daño) y 2 tuberías (15 de daño).
- 2 conductos de vapor intermitente (x 52,5 y 58,5): 1,5 s encendidos, 2 s apagados, 0,4 s de aviso y 10 de daño.
- Al final, la puerta averiada de escape.

##### Sección 6 — Salida a la superficie
- Ascensor de emergencia: solo arranca con los dos dentro (espera 0,75 s), sube a 2 u/s con sacudidas cada 1,6 s y tiene un golpe de llegada.
- Planta superior: puzle del contrapeso con papeles distintos (`CounterweightPuzzle`, valores en `CounterweightPuzzleConfig`):
  1. Eva se coloca sobre la placa de presión (x 17,5) y la mantiene; el contrapeso se alinea en 1,2 s.
  2. Alex mantiene E en la palanca (x 23,5) durante 1 s. Solo cede con la placa pulsada y alineada; si no, aviso en pantalla.
  3. La puerta blindada sube en 3 s (cerrada, abriéndose, abierta). Si Eva suelta la placa antes, el contrapeso cede y la puerta se cierra.
  4. Abierta del todo, queda bloqueada 10 s para escapar, con aviso en los 3 s finales. Si no la atraviesan los dos, se cierra (quien esté debajo o fuera vuelve al interior) y el mecanismo se reinicia.
- Cinemática «Salida»: empieza cuando los dos atraviesan la puerta. Siluetas de Alex y Eva en el hueco de la puerta y revelación de la ciudad exterior. Termina con el título «CAPÍTULO 2 — LA CIUDAD MUERTA».
- La cámara compartida no ve el exterior hasta la cinemática.
- Al terminar, se guarda el progreso y se desbloquea el nivel 2.

#### 4. Personajes

| | Alex (J1) | Eva (J2) |
|---|---|---|
| Rol | Ingeniero principal | Militar de seguridad y contención |
| Arma | Pistola de plasma (distancia) | Katana (cuerpo a cuerpo) |
| Arte definitivo | Abrigo largo gris azulado, pistola de plasma cian | Armadura táctica marrón y naranja, casco con visor, katana |
| Vida | 100 | 100 |
| Ataque | Proyectil horizontal hacia donde mira, munición infinita y sin recarga | Tajo horizontal en el suelo y en el aire. En el suelo se detiene un instante |
| Agachado | Dispara a ras del suelo (0,45 u de altura) contra ratas y cucarachas | Solo baja la postura; su tajo ya alcanza a los enemigos bajos |

El tajo ascendente y el ataque fuerte de Eva están PENDIENTES y no se implementan.

##### Controles (reasignables en Opciones)

| Acción | Alex | Eva |
|---|---|---|
| Mover | A / D | ← / → |
| Saltar | Espacio | Enter (principal o del teclado numérico) |
| Atacar | F | L |
| Interactuar (mantener en los puzles) | E | Mayús derecha |
| Agacharse (mantener) | S | ↓ |
| Pausa | Esc | Esc |

#### 5. Mecánicas y valores

Todos los valores viven en ScriptableObjects (`Assets/ScriptableObjects/Config`). Los marcados como PROVISIONALES en el diseño se ajustan ahí.

##### Movimiento (`PlayerMovementConfig`)
| Parámetro | Valor |
|---|---|
| Caminar / correr | 3 / 5,5 u/s. No hay botón de correr: se corre tras 0,35 s a velocidad máxima |
| Aceleración / frenado | 40 / 50 u/s² |
| Control en el aire | 0,8 |
| Altura de salto | 2,5 u (escala de gravedad 3, caída máxima 18 u/s) |
| Alto del cuerpo | 1,7 u de pie y 1,1 u agachado. Agachado no se camina ni se salta, pero sí se gira |

##### Vida y daño (`PlayerHealthConfig`, `LevelFlowConfig`)
- 100 de vida. Al recibir daño: retroceso (4, 4), aturdimiento de 0,25 s e invulnerabilidad de 1 s con parpadeo.
- Si muere cualquiera de los dos o cae a un abismo, se reinicia el nivel completo tras 1,5 s. No hay checkpoints ni reaparición individual.
- Los jugadores no se hacen daño entre sí.

##### Combate
| Arma | Valores |
|---|---|
| Pistola de plasma (`PlasmaPistolConfig`) | 3 disparos/s, proyectil a 14 u/s, 10 de daño, sale a (0,75, 1,05) del personaje y dura como máximo 3 s |
| Katana (`KatanaConfig`) | 25 de daño, alcance 1,5 u, preparación 0,08 s, recuperación 0,2 s y pausa en el suelo de 0,25 s |

##### Enemigos (`RatConfig`, `RoachConfig`)
| | Rata mutada | Cucaracha gigante |
|---|---|---|
| Vida | 30 | 80 |
| Velocidad | 4,5 u/s | 2 u/s |
| Ataque | Mordisco: 10 de daño cada 1 s (preparación 0,2 s) | Embestida: 15 de daño cada 1,5 s (preparación 0,35 s, impulso a 5 u/s) |
| Detección | 9 u | 9 u |
| Tamaño | 1,3 × 0,7 u | 1,8 × 0,85 u |

##### Cámara cooperativa (`CameraConfig`)
- Cámara compartida (Cinemachine) que encuadra a los dos. Ve 20 × 11,25 u.
- La separación máxima entre jugadores es el ancho visible (20 u), con un margen de 1 u.
- Encuadre fijo en el puzle de la sección 4 y en el ascensor.

##### Cooperación (`CoopInteractionConfig`, `ElevatorConfig`)
- Una sola clase reutilizable (`CoopHoldInteraction`) para los dos puzles: 3 s manteniendo a la vez, con la barra de progreso compartida en pantalla.
- Ascensor: valores en `ElevatorConfig` (sección 6).

##### Colapso (`CollapseConfig`)
Valores en la sección 5 de este informe. Los peligros son `FallingHazard`, `BreakingPlatform`, `SteamVent` y `CollapseAlarm`, más las zonas de muerte en los abismos.

#### 6. Animaciones

##### Alex y Eva (arte definitivo)
- Origen: zip del usuario, con los originales en `Tools/art/source/personajes`. Pixel art nativo de 32×40 px por fotograma.
- Integración: `Tools/art/import_characters.py`.
  - Recupera los píxeles originales de las hojas que venían ampliadas.
  - Usa solo la orientación que mira a la derecha; el juego voltea con flipX.
  - Escribe una hoja por clip en `Assets/Art/Characters/<Nombre>/Sheets` y actualiza `Assets/Art/art_manifest.json` con fotogramas, fps y eventos.
- Escala: 22,86 PPU, de modo que 40 px miden 1,75 u. El colisionador no cambia. Lienzo de 96×64 con pivote en los pies.
- Animator Controllers generados por `AnimatorBuilder`.
  - Parámetros: Speed, VerticalSpeed, Grounded, IsRunning, Attack, Hurt, Dead, Interacting y Crouched.
  - Los actualiza `PlayerAnimatorDriver` desde el movimiento, el combate y la vida.

| Estado | Alex | Eva |
|---|---|---|
| Idle | 8 fot. a 8 fps | 35 fot. a 12 fps |
| Walk / Run | 16 fot. a 14 / 22 fps | 30 fot. a 20 / 28 fps |
| Jump · Fall · Land | 5 · 4 · 5 | 4 · 4 · 4 |
| Crouch_Start · Crouch · Crouch_End | 7 · 24 · 5 | 8 · 25 · 6 |
| Interact (inicio · bucle · salida) | 7 · 12 · 5 | 8 · 12 · 6 |
| TakeDamage · Death | 4 · 14 | 4 · 12 |
| Ataque | Aim 2, Shoot 6, Recovery 3, ShootWalk 8, ShootRun 8, ShootJump 4, ShootCrouch 3 | HorizontalSlash 8 (25 fps), AirSlash 6, AttackRecovery 5 |

Transiciones (Personajes_Animaciones.md §5.1):
- Idle ↔ Walk ↔ Run.
- Jump → Fall → Land → Idle.
- Ataques desde los estados de movimiento, con su recuperación.
- Daño y muerte desde cualquier estado.
- Interacción y agachado en tres tramos: inicio, bucle y salida.

Eventos de animación:
- Disparo en el fotograma 0.
- Tajo a 0,08 s, sincronizado con la lógica.
- Pasos detectados por la separación de los pies.
- Aterrizaje.

Los eventos disparan sonidos y efectos (`AnimationEventRelay`).

**Provisional, porque el zip no trae estas hojas:**
- Run es la caminata más rápida.
- Interact usa la animación de agacharse.
- El daño de Eva usa el tambaleo de su hoja de muerte.
- AirSlash es el tajo del suelo.
- ShootWalk y ShootRun combinan el torso del disparo con las piernas de la caminata.
- ShootCrouch usa la postura agachada.

##### Enemigos
Hojas procedurales (animación v2, `Tools/art/anim_v2.py`):
- Rata: Idle 10, Run 12, Attack 10, Damage 6, Death 10.
- Cucaracha: Idle 10, Walk 12, Attack 14, Damage 6, Death 10.

El mordisco y la embestida están sincronizados con la preparación de cada enemigo.

#### 7. Arte del escenario

| Capa | Contenido | Ajustes |
|---|---|---|
| Far Background | Pared del búnker repetible | PPU 96, parallax 0,92 |
| Fog_Back | Niebla trasera (opacidad 0,18) | Parallax 0,8 y deriva |
| Midground | 50 piezas: cápsulas, consolas, tuberías, rejillas, casilleros, marcas de garras… | PPU 110, parallax 0,4 y tinte frío |
| Playground | Tilemap de suelo, techo y pared (Composite Collider), 9 decoraciones y rejillas donde salen los enemigos | PPU 170 (1 tile = 1 u), parallax 0 |
| Fog_Front | Niebla delantera (0,06) | Parallax −0,1 |
| Foreground | 19 piezas: vigas, cables, cadenas, tubería rota con goteo | PPU 100, parallax −0,2 y alfa 0,88 |

- Luces: luz global azul fría (intensidad 0,5), luces de sector y luces rojas de emergencia con parpadeo (`LightFlicker`).
- Post-procesado: viñeta 0,24 y saturación −8 (`PP_Bunker`).
- Objetos antiguos desactivados y movidos a `Level/_OLD` (no borrados).
- Sección 6: fondo, suelo y decoración del búnker reutilizados en la planta baja, el hueco y la planta superior. Arte propio para el ascensor (plataforma), el hueco (estructura metálica), la placa, la palanca, la polea con contrapeso y la puerta blindada (`Capas/Ascensor`).

Guía completa en `Docs/CAPAS_NIVEL1.md`.

#### 8. Interfaz, flujo y guardado
- **Menú principal:** Jugar, Controles, Opciones y Salir.
- **HUD:** barra de vida de Alex arriba a la izquierda y de Eva arriba a la derecha, con sus nombres.
- **Pausa (Esc):** Continuar, Reiniciar nivel y Menú principal.
- **Reintento:** aparece al morir o caer. Opciones: Reintentar y Menú principal.
- **Opciones:**
  - Volumen general, de música y de efectos, en pasos del 10 %.
  - Reasignación de las 12 teclas, sin repeticiones.
  - Restablecer valores.
- **Guardado:** JSON en `settings.json` y en el archivo de progreso. Al terminar el nivel se desbloquea el nivel 2.
- **Transiciones:** fundidos (`ScreenFader`), mensajes en pantalla y título de capítulo.

#### 9. Audio y efectos
- **Audio:** efectos y música sintetizados por código (estilo sfxr).
  - AudioMixer con grupos Master, Music, SFX y Ambience y volúmenes expuestos.
  - Sonidos de disparo, tajo, pasos y aterrizaje.
- **Efectos:**
  - Chispas, polvo, vapor y escombros.
  - Proyectil de plasma, fogonazo, impacto y estela del tajo.
  - Chispas ambientales y goteo de partículas.

#### 10. Pruebas

| Suite | Qué comprueba |
|---|---|
| EditMode (57) | Animator y estados, importación de hojas, valores por defecto, controles, datos de enemigos y nivel, geometría (sección 2 sin abismos, suelos), eventos sincronizados, guardado y cinemáticas |
| PlayMode (71) | Movimiento y cámara, combate, enemigos, agacharse, peligros del colapso, cooperación y ascensor, interfaz, opciones, audio y efectos, cinemáticas, integración del nivel y **FullPlaythroughTest** (el nivel completo con dos jugadores simulados) |

Último resultado: 66/66 en EditMode y 71/71 en PlayMode. En Play Mode la consola sale sin errores.

#### 11. Pendiente

| Tema | Estado |
|---|---|
| Arte de la ciudad exterior (sección 6) | Sigue con el blockout de la fase 8 |
| Puerta de la cabina del ascensor | Sin sprite: la entrada se cierra con una cadena de seguridad |
| Hojas de carrera, interacción, daño de Eva, tajo aéreo y disparo en movimiento o agachado | Provisionales con fotogramas del propio personaje |
| Tajo ascendente y ataque fuerte de Eva | PENDIENTE de diseño |
| Saltar las cinemáticas | PENDIENTE de decisión |
| Pantallas que no sean 16:9 | PENDIENTE |
| Valores provisionales (velocidades, daños, tiempos) | Se ajustan con pruebas en los ScriptableObjects |
| Revisión jugada de los tajos y saltos con el arte nuevo | Falta una partida de prueba del usuario |

#### 12. Archivos clave

| Qué | Dónde |
|---|---|
| Reglas del proyecto | `CLAUDE.md` |
| Diseño del nivel / distribución / personajes | `Docs/Nivel1Bunker.md`, `Docs/DistribucionNivel1.md`, `Docs/Personajes_Animaciones.md` |
| Plan y decisiones | `Docs/PLAN.md`, `Docs/REGISTRO_DECISIONES.md` |
| Capas del búnker | `Docs/CAPAS_NIVEL1.md`, `Assets/Editor/Builders/BunkerArtBuilder.cs` |
| Construcción del nivel | `Assets/Editor/Builders/LevelBuilder.cs` y constructores de sección |
| Animaciones | `Assets/Editor/Art/AnimatorBuilder.cs`, `ArtImporter.cs`, `SpriteSheetTools.cs`, `Tools/art/import_characters.py` |
| Valores de juego | `Assets/ScriptableObjects/Config/*.asset` |

---

## C.9 `Docs/INFORME_FINAL.md`

> Informe de cierre de fases del 7 de noviembre (histórico).

### Last Dawn — Informe final del Nivel 1 (El búnker)

Fecha: 2026-11-07 · Unity 6000.3.26f1 · URP 2D

#### 1. Estado por fase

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

#### 2. Cómo abrir, jugar y probar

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

#### 3. Dónde ajustar el equilibrio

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

#### 4. Decisiones principales

El detalle completo está en `Docs/REGISTRO_DECISIONES.md`. Las más relevantes:

- Separación máxima de 18 u (20 visibles − 1 u de margen a cada lado) para que nadie quede cortado.
- Correr sin botón: caminar al empezar y correr tras 0,35 s manteniendo la dirección.
- Longitudes de las secciones 2–6 propuestas por mí (solo la sección 1 tenía medidas).
- Las plataformas que se rompen reaparecen a los 3 s para que el segundo jugador pueda cruzar.
- Daños de los peligros del colapso provisionales (20/15/10).
- La revelación usa un paso lento de cámara en lugar de zoom (la Pixel Perfect Camera no admite zoom no entero).
- Tras el título se guarda y se vuelve al menú (el nivel 2 no existe todavía).
- Para controlar el editor sin herramientas de pago se creó un puente propio (`ClaudeBridge`).

#### 5. Riesgos conocidos y pendientes

- **Arte, audio y partículas:** todo son marcadores. Los clips de animación están vacíos y el audio son marcadores sin sonido.
- **Ghosting del teclado:** no se ha probado con teclado físico. Algunos teclados no registran ciertas combinaciones (§11); conviene probar con los dos jugadores corriendo y atacando a la vez.
- **Balance:** sin probar con personas; todas las cifras son provisionales.
- **PENDIENTE de diseño (no implementado):** saltar cinemáticas, pantallas que no sean 16:9, ataques extra de Eva, modo de un jugador e interactuables definitivos de las secciones 1 y 2.
- **El puente `ClaudeBridge`** es una herramienta de desarrollo solo para el editor. Se puede borrar (`Assets/Editor/ClaudeBridge`, `Tools/`) sin afectar al juego.
- **Regeneración:** la escena y los prefabs se regeneran desde código; si se editan a mano, `Construir nivel 1` sobrescribe esos cambios.

#### 6. Pulido (noviembre de 2026)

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

---

## C.10 `Docs/PLAYTEST.md`

> Guía de playtesting con teclado compartido.

### Guía de playtesting — teclado compartido

Objetivo: comprobar con dos personas reales lo que los tests automáticos no pueden: ghosting del teclado, sensación de control, dificultad y legibilidad.

Ejecutable: `Builds/Windows/LastDawn.exe` (o Play en `Assets/Scenes/MainMenu.unity`).

#### 1. Prueba de ghosting (5 min, antes de jugar)

Algunos teclados no registran ciertas combinaciones (Nivel1Bunker.md §11). En la sala de criostasis, comprobad:

| # | Alex mantiene | Eva mantiene | Debe pasar |
|---|---|---|---|
| 1 | D (correr) | → (correr) | Los dos corren |
| 2 | D + Espacio | → + Enter | Los dos saltan corriendo |
| 3 | D + F | → + L | Los dos atacan corriendo |
| 4 | S + F | ↓ + L | Alex dispara agachado y Eva corta agachada |
| 5 | E | Mayús derecha | Interactuar a la vez (puzle de la sección 4) |
| 6 | A + Espacio + F | ← + Enter + L | Tres teclas cada uno a la vez |

Si alguna combinación falla, anotadla y reasignad teclas en **Opciones → Controles** (se guardan solas).

#### 2. Recorrido completo (10–15 min)

Anotad en cada sección: ¿se entiende qué hacer?, ¿muertes?, ¿algo frustrante o demasiado fácil?

- [ ] Cinemática inicial: se lee la terminal, despiertan Alex y luego Eva.
- [ ] Terminal de práctica (E o Mayús derecha).
- [ ] Sección 2: obstáculos saltables; no se puede caer.
- [ ] Sección 3: ratas (disparar agachado), cucarachas, encuentro mixto.
- [ ] Sección 4: panel (Alex) y palanca (Eva) mantenidos 3 s; la barra se reinicia al soltar.
- [ ] Sección 5: avisos de derrumbe legibles, plataformas, vapor, huecos.
- [ ] Ascensor: arranca solo con los dos dentro.
- [ ] Puerta blindada, revelación, título del capítulo 2 y vuelta al menú.
- [ ] Pausa (Esc), Opciones (volúmenes y teclas) y reintento tras morir.

#### 3. Ajustes

Todos los valores están en `Assets/ScriptableObjects/Config/` (ver INFORME_FINAL.md §3). Cambiad uno cada vez y repetid la sección afectada.

#### 4. Registro

| Fecha | Teclado | Sección | Problema | Gravedad (1–3) | Propuesta |
|---|---|---|---|---|---|
| | | | | | |

---

## C.11 `Assets/Art/REFERENCIAS_PIXEL_ENGINE.md`

> Referencias de arte generadas con Pixel Engine.

### Referencias generadas con Pixel Engine (pe_image_v1)

Pendientes de aprobación (Personajes_Animaciones.md §8.1). Reutilizables con `source_job_id`.

| Archivo | Tamaño | job_id | seed |
|---|---|---|---|
| Characters/Alex/References/alex_reference.png | 64×64 | 521a9a9c-200a-4484-a88a-4cbe83322c24 | 5252856 |
| Characters/Eva/References/eva_reference.png | 64×64 | a6333c33-b46d-48e4-9998-032a2f6d8c71 | 8066352 |
| Enemies/MutatedRat/References/rat_reference.png | 48×32 | 3ea4e7b4-453c-4bbf-a886-8c617fdbc63a | 6437692 |
| Enemies/GiantCockroach/References/roach_reference.png | 64×40 | a5675201-ec64-4b75-b7e9-fb63ce914fb9 | 5252856 |

Créditos usados: 24 de 28 (quedan 4; una animación cuesta 20–26).

---
