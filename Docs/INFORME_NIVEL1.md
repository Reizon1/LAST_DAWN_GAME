# Last Dawn — Informe del Nivel 1: El búnker

**Fecha:** 8 de noviembre de 2026 · **Último commit:** `ac9e392` (rama `master`)

El Nivel 1 se puede jugar de principio a fin con dos jugadores en el mismo teclado. Las 6 secciones están construidas, con combate, puzles cooperativos, colapso, ascensor, cinemáticas, interfaz, guardado, audio y efectos. El arte por capas del búnker cubre las secciones 1 a 6, y Alex y Eva ya llevan su arte definitivo animado. Pasan los 66 tests EditMode y los 71 PlayMode. Uno de los PlayMode recorre el nivel entero con dos jugadores simulados.

Fuente de verdad, por orden: `Docs/Nivel1Bunker.md` > `Docs/DistribucionNivel1.md` > `Docs/Personajes_Animaciones.md`. Las decisiones tomadas durante el desarrollo están en `Docs/REGISTRO_DECISIONES.md` (90 entradas).

---

## 1. Ficha técnica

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

## 2. Estado de las fases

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

## 3. Estructura del nivel

Recorrido lateral de izquierda a derecha. Las salas miden 8 u de alto y el suelo está en y = 0.

| Sección | Nombre | Tramo x (u) | Contenido |
|---|---|---|---|
| 1 | El despertar (criostasis) | 0 – 18 | Cinemática inicial, tutorial y terminal de práctica. Sin enemigos |
| 2 | Instalaciones dañadas | 18 – 82 | Plataformas y obstáculos. Sin huecos ni abismos |
| 3 | Primer contacto | 82 – 154 | Tres encuentros de enemigos. Entrada sin enemigos |
| 4 | Sistemas de seguridad | 154 – 180 | Primer puzle cooperativo y cámara fija |
| 5 | Colapso del búnker | 180 – 252 | Huida con techo que cae, tuberías, vapor y abismos |
| 6 | Salida a la superficie | 252 – 292 | Ascensor, puzle final, puerta blindada y ciudad exterior |

### Sección 1 — El despertar
- Cinemática «Despertar» (Timeline + Cinemachine): pantalla negra, alarmas, cápsulas y terminal con el estado del proyecto. Despierta primero Alex y después Eva.
- Tutorial de controles básicos en la sala de criostasis.
- La terminal principal se puede usar («interactuar») y muestra un mensaje breve.
- Atrezo: cápsulas de Alex y Eva y de otros ocupantes (una con cuerpo, otra rota), máquina de criogenia, consola y escritorio.

### Sección 2 — Instalaciones dañadas
- 8 obstáculos de 1,5 u de alto como máximo (el salto llega a 2,5 u): escombros (2), tubería baja, tuberías caídas (2), plataforma elevada y plataformas dañadas (2).
- No tiene huecos ni abismos (DEFINIDO).

### Sección 3 — Primer contacto
Los encuentros se activan al cruzar un disparador y los enemigos salen de rejillas del suelo.

| Encuentro | Disparador (x relativa) | Enemigos |
|---|---|---|
| 1 — Ratas | 16 | 3 ratas (x 23, 26, 29) |
| 2 — Cucarachas | 38 | 2 cucarachas (x 45, 49) |
| 3 — Combinado | 56 | 2 ratas y 1 cucaracha (x 62, 64, 67) |

Ambientación: restos de animales y marcas de garras en las paredes.

### Sección 4 — Sistemas de seguridad
- Panel eléctrico (x 7), palanca (x 14) y compuerta (x 20). La cámara se queda fija mientras dura el puzle.
- Los dos jugadores mantienen «interactuar» a la vez y la barra compartida se llena en 3 s. Si uno suelta o se aleja, vuelve a cero. Nunca se resuelve con un solo jugador.
- Al completarse, la compuerta se abre en 3 s.

### Sección 5 — Colapso del búnker
- Alarma de colapso con temblor de cámara durante toda la sección.
- Suelo por tramos con 4 abismos letales (x 30-33, 37-43, 45-47 y 64-67).
- Una plataforma que se rompe (x 39): cede a los 0,6 s de pisarla y reaparece a los 3 s.
- 6 caídas desde el techo con aviso de 0,9 s: 4 fragmentos (20 de daño) y 2 tuberías (15 de daño).
- 2 conductos de vapor intermitente (x 52,5 y 58,5): 1,5 s encendidos, 2 s apagados, 0,4 s de aviso y 10 de daño.
- Al final, la puerta averiada de escape.

### Sección 6 — Salida a la superficie
- Ascensor de emergencia: solo arranca con los dos dentro (espera 0,75 s), sube a 2 u/s con sacudidas cada 1,6 s y tiene un golpe de llegada.
- Planta superior: puzle del contrapeso con papeles distintos (`CounterweightPuzzle`, valores en `CounterweightPuzzleConfig`):
  1. Eva se coloca sobre la placa de presión (x 17,5) y la mantiene; el contrapeso se alinea en 1,2 s.
  2. Alex mantiene E en la palanca (x 23,5) durante 1 s. Solo cede con la placa pulsada y alineada; si no, aviso en pantalla.
  3. La puerta blindada sube en 3 s (cerrada, abriéndose, abierta). Si Eva suelta la placa antes, el contrapeso cede y la puerta se cierra.
  4. Abierta del todo, queda bloqueada 10 s para escapar, con aviso en los 3 s finales. Si no la atraviesan los dos, se cierra (quien esté debajo o fuera vuelve al interior) y el mecanismo se reinicia.
- Cinemática «Salida»: empieza cuando los dos atraviesan la puerta. Siluetas de Alex y Eva en el hueco de la puerta y revelación de la ciudad exterior. Termina con el título «CAPÍTULO 2 — LA CIUDAD MUERTA».
- La cámara compartida no ve el exterior hasta la cinemática.
- Al terminar, se guarda el progreso y se desbloquea el nivel 2.

## 4. Personajes

| | Alex (J1) | Eva (J2) |
|---|---|---|
| Rol | Ingeniero principal | Militar de seguridad y contención |
| Arma | Pistola de plasma (distancia) | Katana (cuerpo a cuerpo) |
| Arte definitivo | Abrigo largo gris azulado, pistola de plasma cian | Armadura táctica marrón y naranja, casco con visor, katana |
| Vida | 100 | 100 |
| Ataque | Proyectil horizontal hacia donde mira, munición infinita y sin recarga | Tajo horizontal en el suelo y en el aire. En el suelo se detiene un instante |
| Agachado | Dispara a ras del suelo (0,45 u de altura) contra ratas y cucarachas | Solo baja la postura; su tajo ya alcanza a los enemigos bajos |

El tajo ascendente y el ataque fuerte de Eva están PENDIENTES y no se implementan.

### Controles (reasignables en Opciones)

| Acción | Alex | Eva |
|---|---|---|
| Mover | A / D | ← / → |
| Saltar | Espacio | Enter (principal o del teclado numérico) |
| Atacar | F | L |
| Interactuar (mantener en los puzles) | E | Mayús derecha |
| Agacharse (mantener) | S | ↓ |
| Pausa | Esc | Esc |

## 5. Mecánicas y valores

Todos los valores viven en ScriptableObjects (`Assets/ScriptableObjects/Config`). Los marcados como PROVISIONALES en el diseño se ajustan ahí.

### Movimiento (`PlayerMovementConfig`)
| Parámetro | Valor |
|---|---|
| Caminar / correr | 3 / 5,5 u/s. No hay botón de correr: se corre tras 0,35 s a velocidad máxima |
| Aceleración / frenado | 40 / 50 u/s² |
| Control en el aire | 0,8 |
| Altura de salto | 2,5 u (escala de gravedad 3, caída máxima 18 u/s) |
| Alto del cuerpo | 1,7 u de pie y 1,1 u agachado. Agachado no se camina ni se salta, pero sí se gira |

### Vida y daño (`PlayerHealthConfig`, `LevelFlowConfig`)
- 100 de vida. Al recibir daño: retroceso (4, 4), aturdimiento de 0,25 s e invulnerabilidad de 1 s con parpadeo.
- Si muere cualquiera de los dos o cae a un abismo, se reinicia el nivel completo tras 1,5 s. No hay checkpoints ni reaparición individual.
- Los jugadores no se hacen daño entre sí.

### Combate
| Arma | Valores |
|---|---|
| Pistola de plasma (`PlasmaPistolConfig`) | 3 disparos/s, proyectil a 14 u/s, 10 de daño, sale a (0,75, 1,05) del personaje y dura como máximo 3 s |
| Katana (`KatanaConfig`) | 25 de daño, alcance 1,5 u, preparación 0,08 s, recuperación 0,2 s y pausa en el suelo de 0,25 s |

### Enemigos (`RatConfig`, `RoachConfig`)
| | Rata mutada | Cucaracha gigante |
|---|---|---|
| Vida | 30 | 80 |
| Velocidad | 4,5 u/s | 2 u/s |
| Ataque | Mordisco: 10 de daño cada 1 s (preparación 0,2 s) | Embestida: 15 de daño cada 1,5 s (preparación 0,35 s, impulso a 5 u/s) |
| Detección | 9 u | 9 u |
| Tamaño | 1,3 × 0,7 u | 1,8 × 0,85 u |

### Cámara cooperativa (`CameraConfig`)
- Cámara compartida (Cinemachine) que encuadra a los dos. Ve 20 × 11,25 u.
- La separación máxima entre jugadores es el ancho visible (20 u), con un margen de 1 u.
- Encuadre fijo en el puzle de la sección 4 y en el ascensor.

### Cooperación (`CoopInteractionConfig`, `ElevatorConfig`)
- Una sola clase reutilizable (`CoopHoldInteraction`) para los dos puzles: 3 s manteniendo a la vez, con la barra de progreso compartida en pantalla.
- Ascensor: valores en `ElevatorConfig` (sección 6).

### Colapso (`CollapseConfig`)
Valores en la sección 5 de este informe. Los peligros son `FallingHazard`, `BreakingPlatform`, `SteamVent` y `CollapseAlarm`, más las zonas de muerte en los abismos.

## 6. Animaciones

### Alex y Eva (arte definitivo)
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

### Enemigos
Hojas procedurales (animación v2, `Tools/art/anim_v2.py`):
- Rata: Idle 10, Run 12, Attack 10, Damage 6, Death 10.
- Cucaracha: Idle 10, Walk 12, Attack 14, Damage 6, Death 10.

El mordisco y la embestida están sincronizados con la preparación de cada enemigo.

## 7. Arte del escenario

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

## 8. Interfaz, flujo y guardado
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

## 9. Audio y efectos
- **Audio:** efectos y música sintetizados por código (estilo sfxr).
  - AudioMixer con grupos Master, Music, SFX y Ambience y volúmenes expuestos.
  - Sonidos de disparo, tajo, pasos y aterrizaje.
- **Efectos:**
  - Chispas, polvo, vapor y escombros.
  - Proyectil de plasma, fogonazo, impacto y estela del tajo.
  - Chispas ambientales y goteo de partículas.

## 10. Pruebas

| Suite | Qué comprueba |
|---|---|
| EditMode (57) | Animator y estados, importación de hojas, valores por defecto, controles, datos de enemigos y nivel, geometría (sección 2 sin abismos, suelos), eventos sincronizados, guardado y cinemáticas |
| PlayMode (71) | Movimiento y cámara, combate, enemigos, agacharse, peligros del colapso, cooperación y ascensor, interfaz, opciones, audio y efectos, cinemáticas, integración del nivel y **FullPlaythroughTest** (el nivel completo con dos jugadores simulados) |

Último resultado: 66/66 en EditMode y 71/71 en PlayMode. En Play Mode la consola sale sin errores.

## 11. Pendiente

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

## 12. Archivos clave

| Qué | Dónde |
|---|---|
| Reglas del proyecto | `CLAUDE.md` |
| Diseño del nivel / distribución / personajes | `Docs/Nivel1Bunker.md`, `Docs/DistribucionNivel1.md`, `Docs/Personajes_Animaciones.md` |
| Plan y decisiones | `Docs/PLAN.md`, `Docs/REGISTRO_DECISIONES.md` |
| Capas del búnker | `Docs/CAPAS_NIVEL1.md`, `Assets/Editor/Builders/BunkerArtBuilder.cs` |
| Construcción del nivel | `Assets/Editor/Builders/LevelBuilder.cs` y constructores de sección |
| Animaciones | `Assets/Editor/Art/AnimatorBuilder.cs`, `ArtImporter.cs`, `SpriteSheetTools.cs`, `Tools/art/import_characters.py` |
| Valores de juego | `Assets/ScriptableObjects/Config/*.asset` |
