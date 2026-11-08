# Registro de decisiones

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
