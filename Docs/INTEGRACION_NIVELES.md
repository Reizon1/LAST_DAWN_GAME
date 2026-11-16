# Last Dawn — Integración del Nivel 1 y el Nivel 2

**Fecha:** 15 de noviembre de 2026

## Flujo de la partida

```text
MainMenu ──«Jugar»──▶ Nivel1_Bunker ──(cruzan la puerta blindada)──▶ Nivel2_Ciudad ──(derrota de Alfa)──▶ MainMenu
              (despertar … puzle del contrapeso,              (salen del búnker a la ciudad destruida,
               la puerta se abre, guardado)                     sectores 1 a 6, Alfa, guardado)
```

**Escenas del build, en orden:**

| Índice | Escena | Papel |
|---|---|---|
| 0 | `MainMenu` | Arranque |
| 1 | `Nivel1_Bunker` | Nivel 1 |
| 2 | `Nivel2_Ciudad` | Nivel 2 |

## Cómo se conectan

1. **Final del Nivel 1** (cinemática `Cinematica_Salida`).
   - Se abre la puerta blindada, entra la luz exterior y los dos salen (siluetas en la puerta).
   - A los 4,8 s se guarda el progreso: Nivel 1 completado y Nivel 2 desbloqueado.
   - A los 5 s empieza un **fundido a negro** de 1 s.
   - A los 6,1 s el marcador **`LoadScene:Nivel2_Ciudad`** carga el Nivel 2.
   - El Nivel 1 ya no muestra su propia ciudad provisional ni el título: eso se ve en el Nivel 2, con su arte definitivo.
2. **Inicio del Nivel 2** (`SurfaceArrival`): continúa en esa misma puerta.
   - La misma puerta blindada, abierta, en la fachada del búnker.
   - Alex y Eva de pie en la calle, recién salidos (x 2,5 y 4,5).
   - Tras 0,3 s de negro, fundido de 1,2 s.
   - Panorámica de la ciudad destruida con el título **«CAPÍTULO 2 — LA CIUDAD MUERTA»**.
   - La cámara vuelve a los dos, el título se retira y empieza el juego del sector 1.
3. **Final del Nivel 2.**
   - DEATH de Alfa, fundido y título «LA CIUDAD MUERTA — HACIA LA ZONA CONTAMINADA».
   - Se guarda el progreso (Nivel 2 completado) y se vuelve al menú.

La conexión se aplicó **sin reconstruir el Nivel 1**:
- `Last Dawn > Partida > Conectar Nivel 1 con Nivel 2` (`GameFlowSetup.ConnectLevels`) cambia el marcador de la cinemática existente y comprueba el orden del build. Se puede repetir sin efectos.
- `CinematicBuilder` genera ya la misma cinemática si algún día se reconstruye el Nivel 1.

## Sistemas: qué se comparte y qué es propio

Cada nivel es una escena **autocontenida**: no hay objetos `DontDestroyOnLoad`. Al cambiar de escena se destruye un juego completo de sistemas y se crea el del nivel siguiente, así que nunca hay dos cámaras, dos entradas ni dos gestores a la vez (lo comprueba `GameFlowTests`).

| Sistema | Cómo lo usan los dos niveles |
|---|---|
| Jugadores | Los mismos prefabs `Assets/Prefabs/Players/Alex.prefab` y `Eva.prefab` (movimiento, salto, combate, vida, animaciones) |
| Entrada | El mismo `LastDawnControls.inputactions` (mapas Alex, Eva y Global). Las teclas reasignadas se guardan en `GameSettings` (JSON) y se aplican al cargar cada nivel. No se ha cambiado el sistema de entrada |
| Movimiento y salto | El mismo `PlayerMovementConfig` (incluido el búfer de salto de 0,1 s) |
| Cámara | El mismo montaje (Cinemachine + Pixel Perfect + límite de separación). El Nivel 2 usa `CityCameraConfig` (encuadre más alto en exteriores) |
| Vida, daño, muerte y reinicio | `Health`, `PlayerDeath` y `LevelFlow` (recarga completa de la escena del nivel en curso) |
| Interfaz | La misma (vidas, pausa, reintento, opciones, mensajes, fundido y título). El Nivel 2 añade la barra de Alfa |
| Audio y efectos | `AudioManager`, biblioteca de sonidos, mixer y `VfxSpawner` comunes. Cada nivel pone su música y sus ganchos propios (`CityAudioHooks` en el Nivel 2) |
| Progreso | `SaveSystem` (JSON): el Nivel 1 desbloquea el 2 al terminar y el Nivel 2 se marca completado al derrotar a Alfa |

**Estado de los jugadores entre niveles.** Cada nivel empieza con la vida completa y en su punto de salida. Lo que pasa de un nivel a otro son los controles, los ajustes y el progreso guardado. El diseño no pide arrastrar la vida y así el reinicio por muerte es coherente: vuelve al inicio del nivel en curso.

**Reinicio y muerte.** Si muere cualquiera de los dos, se reinicia el nivel en curso, sin reanimación:
- Nivel 1: el reintento recarga el búnker.
- Nivel 2: recarga la ciudad (enemigos, Alfa, automóvil, rampa, viga, derrumbes y cinemáticas vuelven a su estado inicial).

Los eventos estáticos se desuscriben al destruirse la escena: no quedan suscripciones duplicadas ni referencias a objetos destruidos.

## Cambios realizados

| Archivo | Cambio |
|---|---|
| `CinematicEvents` | Marcador `LoadScene:<escena>` |
| `CinematicBuilder` | El final del Nivel 1 termina al cruzar la puerta: guardado, fundido y carga del Nivel 2 (`NextLevelEvent`) |
| `SurfaceArrival` / `ChapterTitle` | El Nivel 2 empieza en la puerta del búnker (sin ascensor), con la panorámica y el título del capítulo, que ahora se puede ocultar |
| `CitySectors.S1S2` | Puerta blindada abierta en la fachada del búnker, donde aparecen los protagonistas (sustituye al hueco del ascensor) |
| `GameFlowSetup` (nuevo, editor) | Conecta los niveles sin reconstruirlos. Comprueba el flujo. `Last Dawn > Partida > Jugar desde el menú principal` entra en Play desde el menú, como el ejecutable |
| `BatBrain`, `AlphaBoss`, `EnemyBrain` | La vida está disponible aunque el enemigo siga desactivado esperando a su encuentro |
| `CitySectors.S4S6` | El puesto de la rampa metálica, delante del pie de la rampa |
| Tests | `PlaythroughBase` (bot común), `FullPlaythroughTest` (3 pasadas completas), `GameFlowTests` (EditMode), `CinematicTests` y `CityLevelTests` actualizados |

## Errores encontrados y corregidos

| Error | Corrección |
|---|---|
| **NullReferenceException al empezar el Nivel 2** (`CityAudioHooks.Start`, en tu partida de las 14:01). Los Bat esperan desactivados a su encuentro y su vida aún no estaba inicializada; la excepción dejaba sin conectar los sonidos de Alfa y de los mecanismos. Dependía del orden de `Awake`, por eso los tests no lo vieron | Vida perezosa y test de regresión |
| **Escenas guardadas en mal estado** (16:00 y 16:05): el Nivel 1 con `UI_Nivel` desactivado (fallaban los fundidos: «Coroutine couldn't be started… UI_Nivel is inactive») y el Nivel 2 con dos luces globales («More than one global light») y su interfaz desactivada. Las escenas se generan por código | Copia en `Backups/2026-11-15_escenas_modificadas_16h/`; restauradas las versiones del último commit (escena, cinemáticas y controllers juntos) y reconectadas. Nuevo test que lo vigila |
| **Rampa metálica:** desplegada, los que la habían bajado quedaban atrapados bajo la pendiente | Puesto movido delante del pie de la rampa |
| El final del Nivel 1 volvía al menú | Ahora continúa en el Nivel 2 con fundido |
| Al cruzar la puerta se veía primero la ciudad provisional del Nivel 1 y el Nivel 2 empezaba en un ascensor | Tras la puerta se pasa a la ciudad del Nivel 2, que empieza en esa misma puerta |

## Pruebas

| Prueba | Qué comprueba |
|---|---|
| `FullPlaythroughTest.Game_FromMainMenu_Level1ThenLevel2_WithoutManualSteps` | Menú → «Jugar» → Nivel 1 completo con dos jugadores simulados, sin teletransportes → fundido y Nivel 2 → seis sectores (automóvil empujado por los dos, viga intercambiándose, ascenso, rampa metálica, gran derrumbe) → combate real contra Alfa (apertura, transformación, DEATH) → guardado → menú |
| `FullPlaythroughTest.Level1_…_AndContinuesIntoLevel2` | Nivel 1 completo. En el Nivel 2: un solo Alex, una sola Eva, una cámara, un flujo de nivel y un AudioListener; los dos de pie en la salida del ascensor con control y vida completa; sin pantalla negra |
| `FullPlaythroughTest.Level2_…` | El Nivel 2 completo por separado |
| `CinematicTests.Ending_…_AndContinuesIntoLevel2` | Fundido a negro y carga del Nivel 2 tras guardar |
| `GameFlowTests` (EditMode) | Orden del build; el final del Nivel 1 carga el Nivel 2 tras el fundido; cada escena con un solo juego de sistemas, interfaz activa y una luz global; los mismos prefabs de jugador |
| Reinicio | `UIFlowTests` (Nivel 1: reintento) y `CityLevelTests.Death_RestartsTheWholeLevel…` (Nivel 2: automóvil, encuentros, Alfa y vida restablecidos) |

## Pruebas manuales recomendadas

1. **Arranque.** Abre Unity, menú `Last Dawn > Partida > Jugar desde el menú principal` (o compila el ejecutable).
   Debes ver el menú; con «Jugar» empieza el despertar del Nivel 1 con los dos personajes.
2. **Final del Nivel 1.** Al cruzar la puerta blindada verás:
   - la puerta abriéndose y a los dos saliendo a la luz;
   - un fundido corto;
   - la ciudad destruida con el título «CAPÍTULO 2 — LA CIUDAD MUERTA», con Alex y Eva junto a la puerta del búnker.
   Comprueba que los dos se mueven y saltan con sus teclas (y con las que hayas reasignado en Opciones).
3. **Reinicio en cada nivel.** Deja que muera uno de los dos (o cae a un abismo de la autopista):
   - debe aparecer «HABÉIS CAÍDO»;
   - con «Reintentar», el nivel en curso vuelve a empezar con todo restablecido: enemigos, mecanismos y Alfa.
4. **Alfa.** Acércate al cofre:
   - debe abrirse y salir Alfa;
   - a mitad de vida se transforma;
   - al morir: fundido, título final y vuelta al menú.
5. **Sensación de juego.** Lo que no puede comprobar un test: dificultad, ritmo y legibilidad del combate. Los valores son PROVISIONALES en los ScriptableObjects.
