# Auditoría general de Last Dawn

**Fecha:** 29 de noviembre de 2026. **Proyecto:** Unity 6000.3.26f1, URP 2D. **Alcance:** inspección directa de escenas YAML, scripts, assets, prefabs, paquetes, pruebas y Git. No se reconstruyó ni guardó ninguna escena para esta auditoría.

## 1. Resumen y criterio de evidencia

Last Dawn es un juego 2D de avance lateral para Alex y Eva. La ruta configurada en `ProjectSettings/EditorBuildSettings.asset` es `Assets/Scenes/MainMenu.unity` → `Nivel1_Bunker.unity` → `Nivel2_Ciudad.unity`. El búnker tiene seis sectores y termina en la salida a superficie; la ciudad tiene seis sectores y termina con Alfa. Hay movimiento, combate, cooperación, cinemáticas, guardado de progreso, menús, audio y VFX. **Implementado** significa que el componente existe y está conectado; no implica que su equilibrio o recorrido esté aprobado. **Comprobado** indica inspección de escena o prueba ejecutada. **Inferido** indica comportamiento deducido de código sin probar aquí. **No verificado** identifica experiencias que requieren una partida.

El Editor conectado informa `ready`, Play Mode detenido, compilación limpia y cero errores de consola en reposo. Esto **no** prueba el recorrido completo ni la ausencia de errores durante todas las interacciones. Las capturas y pruebas de sesiones anteriores no se toman como prueba actual.

## 2. Contenido por nivel y sector

| Nivel y sector | Contenido localizado en el proyecto | Estado |
| --- | --- | --- |
| Búnker 1, Criostasis (x 0–18) | Cápsulas, despertar de Alex y Eva, terminal y ambientación médica; `Sector_1_Criostasis`. | Implementado; intro jugable no verificada hoy. |
| Búnker 2, Instalaciones dañadas (18–82) | Pasillos, vapor, chispas, obstáculos y plataformas. | Implementado. |
| Búnker 3, Primer contacto (82–154) | Encuentros con ratas mutadas y otros peligros; `Section3Builder.cs`, `EnemyFactory.cs`. | Implementado; disposición manual prevalece sobre el constructor. |
| Búnker 4, Sistemas de seguridad (154–180) | Paneles, puertas y cooperación. | Implementado. |
| Búnker 5, Colapso (180–252) | Bloques que caen, plataformas y avance bajo presión. | Implementado; la física requiere verificación jugable. |
| Búnker 6, Salida a superficie (252–292) | Ascensor de emergencia, contrapeso, puerta blindada y transición. | Implementado; mecánica y arte han recibido revisiones recientes. |
| Ciudad 1, La superficie (0–80) | Salida del búnker, panorámica, vehículos, socavones, ácido seleccionado y apoyo cooperativo. | Implementado. |
| Ciudad 2, Calles abandonadas (80–182) | Tres Slim, Bat, baches, socavón químico, techo bajo y plataformas. | Implementado; el tercer Slim se desplazó tras el ácido. |
| Ciudad 3, Distrito destruido (182–356) | Slim, Bat, derrumbe por proximidad, plataformas que ceden, edificio derrumbado, viga cooperativa, sótano, ascenso y rampa. | Implementado; claridad y ritmo requieren juego real. |
| Ciudad 4, Acceso a la autopista (356–478) | Encuentros, abismos, bloques peligrosos/ambientales, rampa metálica cooperativa y ruta alternativa. | Implementado. |
| Ciudad 5, Autopista destruida (478–598) | Calzada fragmentada, enemigos, plataforma que cede y persecución de derrumbe con indicios de Alfa. | Implementado; dificultad no verificada. |
| Ciudad 6, Alfa (598–626) | Arena, jefe, barra de vida y cierre hacia el menú. | Implementado; combate completo no ejecutado hoy. |

Las coordenadas son las constantes de `Assets/Editor/Builders/LevelLayout.cs` y `Assets/Editor/Level2/CityLayout.cs`, no una medición de cada colisionador. Las jerarquías de los doce sectores sí aparecen en los archivos de escena.

## 3. Construcción de entornos

### Búnker: escena manual sobre base generada

`Assets/Editor/Builders/LevelBuilder.cs` contiene un constructor histórico, pero **`Last Dawn/Construir nivel 1` actualmente solo abre la escena**. No debe usarse `BuildGeneratedBlockout()` para actualizar la escena: se perdería la composición manual. `Assets/Scenes/Nivel1_Bunker.unity` contiene `Grid` y `Tilemap`, además de 192 bloques `SpriteRenderer` en el YAML. `BunkerArtBuilder.cs` documenta y prepara `Background_Far`, `Background_Mid`, `Playground`, `Props_Decor`, `Foreground`, luces y niebla; `BunkerLayers.cs` resuelve sprites por capa. `Assets/Art/Nivel1_Bunker/Tiles/` y `Paleta_Bunker.prefab` sirven al Tilemap; los prefabs reutilizables están en `Assets/Prefabs/Decor/{Midground,Foreground,Playground}/`. La distribución final se debe inspeccionar y ajustar en el Editor, no deducir solo de las tablas del Builder.

`SectionBuilders.cs`, `Section3Builder.cs`, `Section5Builder.cs`, `Section6PuzzleBuilder.cs`, `CoopBuilder.cs`, `IntroArtBuilder.cs` y `CinematicBuilder.cs` describen el blockout y los mecanismos originales. Las colisiones incluyen `TilemapCollider2D` y cajas 2D separadas; los decorados sin colisión no deben confundirse con suelo transitable. `ParallaxLayer.cs` mueve fondos por profundidad. URP 2D usa `Light2D`, luz global, focos rojos/azules, `LightFlicker.cs`, niebla y `Assets/Settings/PP_Bunker.asset`. El ascensor usa `ElevatorCabin.cs`; el contrapeso, `CounterweightPuzzle.cs` y `CounterweightVisual.cs`.

### Ciudad: composición principalmente con sprites individuales

`Assets/Editor/Level2/Level2Builder.cs` **sí** crea y guarda la escena completa; por tanto, ejecutarlo sobrescribiría retoques hechos directamente en `Nivel2_Ciudad.unity`. `CitySectors.S1S2.cs`, `.S3.cs`, `.S4S6.cs` y `.Toxic.cs` distribuyen contenido. `CityKit.cs` crea suelo, sprites, grupos, `BoxCollider2D`, plataformas con `PlatformEffector2D`, abismos y capas. Se contaron 1.000 bloques `SpriteRenderer` y **ningún `Tilemap` ni `Grid`** en el YAML de la ciudad. Los enemigos y jugadores proceden de prefabs; gran parte de la arquitectura, calle y decoración son GameObjects con sprites individuales. Las plataformas débiles, derrumbes y mecanismos se construyen como objetos con componentes propios.

`CityBackdrop.cs` repite el panorama `BG_Ciudad_Atardecer_SinHumo.png`, añade siluetas, calle y autopista en parallax, dos bandas de polvo y emisores de humo ligados al fondo. `CitySectors.Toxic.cs` crea tres charcos seleccionados con superficie irregular, luz 2D, burbujas y vapor en el socavón profundo; `ToxicPool.cs` aplica daño por intervalo separado del dibujo. El edificio del sector 3 emplea `BG_Edificio_Derrumbado.png`, losas y soportes por piezas. `Assets/Settings/PP_Ciudad.asset`, focos `Light2D` y luz global dan el tratamiento cálido. `CityArt.cs` asigna PPU por familia y `Tools/art/prepare_city_art.py` prepara las piezas. El coche jugable no figura como mecanismo activo en los sectores inspeccionados.

## 4. Personajes, combate, enemigos y cooperación

`Assets/Prefabs/Players/Alex.prefab` y `Eva.prefab` reúnen `PlayerMotor.cs`, salud, animación, interacción y armas. `PlayerMotor` usa `Rigidbody2D`, cápsula, comprobación de suelo, salto, agacharse y bloqueo de control; `KeyboardPlayerInput.cs` utiliza Input System. Alex usa `PlasmaPistol.cs` y `PlasmaProjectile.cs`; Eva usa `KatanaAttack.cs`. `Health.cs`, `PlayerDamageReaction.cs` y `PlayerDeath.cs` conectan daño, reacción y reinicio mediante `LevelFlow.cs`.

En el búnker existen `Assets/Prefabs/Enemies/MutatedRat.prefab` y `GiantCockroach.prefab`; el último sigue en el repositorio, pero su presencia en escena no debe inferirse del prefab. La ciudad instancia `Assets/Prefabs/Enemies/Nivel2/Slime.prefab` y `Bat.prefab` mediante `CityFactory.cs`; `EnemyGroup.cs` los mantiene ocultos hasta alcanzar su disparador. `EnemyBrain.cs` y `BatBrain.cs` dirigen persecución/ataque y vuelo/picado. `Assets/Scripts/Enemies/AlphaBoss.cs` implementa apertura, combate, dos ataques, daño, transformación al umbral de vida y muerte. `BossEncounter.cs` coordina cámara, música, HUD, fundido, guardado y retorno; las diez animaciones del controlador de Alfa están comprobadas por `CityLevelSceneTests.cs`.

Cooperación: `PlayerInteractor.cs`, `Interactable.cs`, `CoopHoldInteraction.cs`, `CoopDriveMechanism.cs`, `BoostSupport.cs`, `BeamGate.cs` y `CounterweightPuzzle.cs` implementan puestos, apoyo para alcanzar plataformas, viga, rampa, ascensor y puerta. Se observan alternativas individuales en varios mecanismos de la ciudad; que resulten legibles y justas sigue pendiente de prueba humana. Los peligros incluyen `SteamVent`, `FallingHazard`, `BreakingPlatform`, `ProximityCollapse`, `WeightCollapsePlatform`, `FallingDebris`, `CollapseChase`, `KillZone` y `ToxicPool`.

## 5. Progresión, cámaras, UI, audio y VFX

`SaveSystem.cs` escribe `save.json` en `Application.persistentDataPath`; registra niveles completados/desbloqueados, **no** posición, salud ni checkpoint. `LevelCompletion.cs` guarda al completar; `SceneNames.cs` y menús conectan escenas. `LevelFlow.cs` reinicia la escena tras muerte. `SurfaceArrival.cs`, `CameraSequence.cs`, `CinematicEvents.cs` y `BossEncounter.cs` controlan entrada, fundidos y cierre. `Assets/Editor/Builders/LevelBuilder.cs` configura cámara cooperativa con Cinemachine, Pixel Perfect y confiner; `CoopCameraTarget.cs` y `CoopSeparationLimiter.cs` mantienen a ambos jugadores en cuadro. No se verificó aquí la comodidad de cámara en todas las alturas.

`MainMenu.cs`, `GameMenus.cs`, `OptionsMenu.cs`, `RebindMenu.cs`, `HealthBarUI.cs`, `BossHealthBar.cs`, `ScreenFader.cs` y `ChapterTitle.cs` cubren menú, pausa, opciones, remapeo, HUD, jefe y transiciones. `AudioManager.cs`, `AudioCueLibrary.cs`, `CityAudioHooks.cs`, `Assets/Audio/LastDawnMixer.mixer`, música, ambiente y SFX forman la ruta de audio. `VfxSpawner.cs` reutiliza prefabs en `Assets/Prefabs/VFX/`; hay partículas para polvo, impactos, chispas, humo y residuos. La existencia de archivos y componentes no garantiza mezcla final ni claridad en todas las pantallas.

## 6. Arte, animación y pipeline

Alex y Eva poseen hojas en `Assets/Art/Characters/{Alex,Eva}/Sheets/`, clips `.anim` y controladores; `PlayerAnimatorDriver.cs` enlaza velocidad, suelo, agacharse, interacción, ataque y daño. Enemigos y Alfa tienen hojas/controladores bajo `Assets/Art/Enemies/` y `Assets/Art/Nivel2_Ciudad/Enemigos/`; `EnemyAnimatorDriver.cs` y `CityArt.BuildAnimators()` conectan estados. `SpriteSheetTools.cs` define lienzo de 96×64 y **22,857 PPU** para protagonistas, con pivote en los pies. `CityArt.cs` usa 80 PPU para S1_PG, 96 para S1_FG, 64 para S2_PG/S3_PG; enemigos de ciudad a 22,857 y Alfa a la mitad. Importadores: Point, sin mipmaps ni compresión para estas familias. `SpriteImportPostprocessor.cs`, `ArtImporter.cs` y `AnimatorBuilder.cs` automatizan importación/recorte/controladores. También existen `Tools/art/{generate_art,anim_v2,import_characters,prepare_bunker_layers,prepare_city_art,prepare_elevator_art}.py` y `Tools/audio/generate_audio.py`.

**Madurez del recurso:** los sprites de personajes, ciudad y búnker están integrados, pero “definitivo” no puede certificarse sin aprobación artística. `PlaceholderArt.cs`, `Blockout.cs`, `SampleScene.unity`, `Nivel1_Bunker_BACKUP.unity` y el constructor histórico son legado/provisional. Los nuevos PNG de ciudad y sus `.meta` figuran sin seguimiento en Git: visualmente integrados localmente, **todavía no reproducibles desde un clon limpio del commit actual**. La rata nueva en `Assets/Art/Enemies/Rat/` también está sin seguimiento; el prefab `MutatedRat.prefab` existe y está modificado. No se cambió ningún asset durante esta auditoría.

## 7. Arquitectura, paquetes y pruebas

Runtime: `Assets/Scripts/` por responsabilidad (`Player`, `Combat`, `Enemies`, `Hazards`, `Interaction`, `CameraSystem`, `Cinematics`, `Core`, `UI`, `Audio`, `VFX`, `Config`). Editor: `Assets/Editor/Builders`, `Level2`, `Art`, `Audio`, `VFX`. Los valores ajustables viven en `ScriptableObject` de `Assets/Scripts/Config/`; verificar cada valor requiere abrir los `.asset` correspondientes. Las referencias se serializan en escenas y prefabs. Unity Test Framework/NUnit divide pruebas en `Assets/Tests/EditMode/` y `PlayMode/`, incluyendo geometría, combate, cooperativo, UI y recorridos automatizados. Los tests de ruta usan vida alta o destruyen enemigos, por lo que **no equivalen a una prueba de dificultad**.

`Packages/manifest.json` fija URP 17.3.0, Cinemachine 3.1.4, Input System 1.20.0, Unity Test Framework 1.6.0, Pixel Perfect 5.1.1, 2D Animation 13.0.6, SpriteShape 13.0.0, Tilemap Extras 6.0.3 y Pipeline 1.0.0. La presencia de paquetes de Tilemap/SpriteShape **no prueba que ambos niveles los utilicen**.

## 8. Estado, problemas y prioridades

| Clasificación | Hallazgo y evidencia | Próximo paso |
| --- | --- | --- |
| COMPLETADO como estructura | Ruta de tres escenas registrada; dos escenas jugables con seis sectores; personajes, enemigos, jefe, menús y sistemas conectados en escena/código. | Mantener pruebas de integridad. |
| IMPLEMENTADO, NECESITA MEJORAS | Lectura de ácido y cráter profundo, uniones del edificio, ritmo de encuentros, avisos de derrumbe; se observan componentes y arte, pero la claridad final depende de juego real. | Recorrido con ambos jugadores y capturas por sector. |
| PROVISIONAL | Blockout/PlaceholderArt y valores de equilibrio en `CityHazardConfig.cs` y otros configs. | Congelar métricas tras pruebas de jugabilidad. |
| INCOMPLETO como entrega | Nuevos PNG, materiales y scripts del Nivel 2 y rata nueva sin seguimiento; escenas modificadas localmente. | Inventariar GUID/referencias y confirmar todo en Git antes de compartir/build. |
| NO IMPLEMENTADO | Guardado de posición/checkpoint: el formato actual solo guarda niveles. No se identificó un Nivel 3 jugable en Build Settings. | Definir si forman parte del alcance futuro; no asumirlos. |
| CON ERRORES CONFIRMADOS | Ningún error nuevo de consola en Editor detenido durante esta auditoría. No se ejecutó partida completa, así que no se declara ausencia de bugs. | Ejecutar suites y recorrido visual en una sesión de QA. |

**Riesgo arquitectónico principal:** `Level2Builder.Build()` regenera toda la ciudad y también el menú; la escena actual contiene retoques directos. La fuente de verdad queda dividida entre código y escena. El Nivel 1 evitó ese riesgo al hacer que su comando solo abra la escena. Documentar qué partes de Nivel 2 son generadas y preservar cambios manuales antes de usar Builders. Otro riesgo es mantener numerosos PNG y `.meta` sin seguimiento, con GUID locales que la escena ya referencia.

**Orden recomendado:** (1) asegurar en Git los recursos nuevos y escena sin mezclar cachés; (2) prueba humana del recorrido menú → búnker → ciudad → Alfa, registrando cámara, daño, audio y cooperación; (3) corregir problemas observados con pruebas pequeñas; (4) decidir fuente de verdad por nivel y política de regeneración; (5) pasada de arte, ritmo, animación y mezcla. No se ejecutó build de jugador ni Play Mode completo en esta auditoría.

## 9. Git actual

Rama `codex/elevator-counterweight`; último commit `308a2bf Fix Bunker falling block sequencing and sprite collision`. También existen `codex/phase1-stabilization` y `master`. El árbol está ampliamente modificado: escenas de menú y ambos niveles, Builders, controladores de animación, tests y scripts de ciudad; hay recursos de ciudad, rata, `AGENTS.md` y un acceso directo sin seguimiento. **El commit actual no representa por sí solo el estado visual que abre el Editor.** No se hizo commit, reset, reconstrucción ni modificación de gameplay para esta auditoría.
