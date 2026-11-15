# Last Dawn — Informe del Nivel 2: La Ciudad Muerta

**Fecha:** 15 de noviembre de 2026 · Unity 6000.3.26f1 · URP 2D

El Nivel 2 se juega de principio a fin con dos jugadores en el mismo teclado:
- seis sectores en una escena continua;
- Slime y Bat en las cantidades del documento;
- las cuatro cooperaciones opcionales, con su ruta individual;
- derrumbes con avisos;
- cuatro secuencias de cámara;
- el gran derrumbe de la autopista;
- el combate contra Alfa (aparición desde el cofre, transformación y muerte).

Si muere cualquiera de los dos, el nivel se reinicia completo. Al derrotar a Alfa se guarda el progreso.

Fuente de verdad, por orden:
1. `Docs/NIVEL2/NIVEL2DOCUMENTOMAESTRO.MD`
2. `Docs/NIVEL2/nivel2sectorN.md` (`nivel2jefe.md` es idéntico a `nivel2sector6.md`)

Las decisiones están en `Docs/REGISTRO_DECISIONES.md` (entradas 108 a 130).

---

## 1. Cómo jugar y reconstruir

| Qué | Cómo |
|---|---|
| Jugar | Menú principal → **Nivel 2** (se desbloquea al completar el Nivel 1). O abrir `Assets/Scenes/Nivel2_Ciudad.unity` y pulsar Play |
| Reconstruir | Menú **Last Dawn > Construir nivel 2** (`Level2Builder.Build`). La escena no se edita a mano |
| Rehacer el arte | `python -I Tools/art/prepare_city_art.py` y después **Last Dawn > Nivel 2 > Reimportar arte** |
| Rehacer el audio | `python -I Tools/audio/generate_audio.py --city` y después **Last Dawn > Audio > Construir audio** |
| Ajustar el equilibrio | `Assets/ScriptableObjects/Config/`: `SlimeConfig`, `BatConfig`, `AlphaConfig`, `CityMechanismConfig`, `CityHazardConfig`, `CityCameraConfig` |

Los controles son los del Nivel 1: interactuar es E para Alex y Mayús derecha para Eva.

## 2. Investigación

- **Documentos leídos:** el maestro, los seis de sector y el del jefe.
- **Arte del escenario:** siete imágenes.
  - Un fondo lejano opaco.
  - Dos midgrounds.
  - Cuatro **hojas de piezas** (Playground y Foreground de los sectores 1 a 3).
  - El alfa de las hojas llegaba casi opaco (250-253) con ruido de 1-2 alrededor: se binariza.
  - Cada pieza se recorta por componentes conexas: 241 piezas.
- **Enemigos:** tiras de animación con fotogramas cuadrados, en tres carpetas.
  - **Slime:** 5 animaciones.
  - **Bat:** 6 animaciones. «fall» es el murciélago colgado; «fly-to-fall» es la transición.
  - **Mimic = Alfa:** 10 animaciones.
- **Escala:** Alfa mide unos 44 px, casi lo mismo que un protagonista (40 px). Se integra al doble (decisión 112).
- **Conflicto principal:** el documento pone la fase inicial de Alfa con IDLE OPEN, pero WALK, ATACK1, ATTACK2 y HURT dibujan la criatura fuera del cofre. Se sigue el documento (decisión 109).
- **Recursos que faltan:**
  - arte propio para los sectores 4 a 6 (el documento pide reutilizar);
  - la rampa metálica y la viga (se usan una celosía y una tubería de las hojas);
  - el cofre aparte (el cofre es el propio Alfa).

## 3. Arquitectura

```text
Nivel2_Ciudad.unity
├── --- Systems ---   luz global cálida, AudioManager, GameAudioHooks (música de la ciudad), CityAudioHooks,
│                     VFX, cámara Cinemachine + Pixel Perfect, límite de separación, LevelFlow, LevelCompletion (2),
│                     temblor (Impulse), cámaras de las secuencias, post-procesado cálido
├── Level
│   ├── Backdrop      Far Background (atardecer), siluetas, calle de edificios, autopista al fondo, polvo
│   ├── Sector_1_La_superficie … Sector_6_Alfa
│   │      Environment · Platforms · Obstacles · Enemies · Interactions · Hazards / Collapse Systems ·
│   │      Ramp Interaction · Cinematics · Boss Arena · Alfa · Boss Effects
│   └── CameraBounds, KillZone_FueraDelMundo
├── Players           Alex y Eva (los prefabs del Nivel 1, sin cambios)
└── UI_Nivel2         HUD (vidas + barra de Alfa), pausa, reintento, mensajes, fundido y título
```

### Constructores (editor, `Assets/Editor/Level2`)

| Archivo | Qué hace |
|---|---|
| `Level2Builder` | Construye la escena, la cámara, la interfaz, la llegada a la superficie y el post-procesado |
| `CityLayout` | Tramos de los seis sectores y medidas clave |
| `CityKit` | Piezas, suelo con calzada y subsuelo, plataformas de un solo sentido, obstáculos, rellenos, abismos y capas |
| `CityBackdrop` | Capas de fondo con parallax |
| `CitySectors.*` | Un archivo por sector (y los helpers comunes) |
| `CityFactory` | Configuraciones y prefabs de Slime y Bat, y el cuerpo de Alfa |
| `CityArt` | Importación con PPU por hoja, corte de las tiras de los enemigos, clips y Animators |

### Sistemas nuevos (runtime)

| Sistema | Qué hace |
|---|---|
| `BatBrain` | Colgado, despertar, vuelo, picado, daño y caída al morir |
| `AlphaBoss` | Máquina de estados con las 10 animaciones: Dormant, Opening, Revealed, Idle, Walk, Attack1, Attack2, Hurt, Transforming, Dead |
| `EnemyGroup` | Encuentros por disparador o por posición |
| `CoopDriveMechanism` + `DrivenMotion` | Automóvil y rampa: avanzan solo mientras empujan los dos |
| `BeamGate` | Viga: sujetar, paso rápido, aviso, caída con daño |
| `BoostSupport` | Ayudar a subir: apoyo e impulso |
| `StructureWarning` | Grietas, piedras, temblor y crujidos |
| `ProximityCollapse`, `WeightCollapsePlatform`, `FallingDebris`, `CollapseChase` | Los derrumbes |
| `CameraSequence` | Panorámicas y revelaciones |
| `SurfaceArrival` | Llegada a la superficie |
| `BossEncounter` | Presentación, combate y cierre del nivel |
| `BossHealthBar` | Barra de vida de Alfa |
| `CityAudioHooks` | Sonidos y efectos de los elementos del Nivel 2 |

### Reutilizado del Nivel 1

- Protagonistas, cámara cooperativa y límite de separación.
- `LevelFlow` (reinicio completo), interfaz y menús.
- `EnemyBrain` (Slime), `Interactable` y `CoopProgressBar`.
- `ParallaxLayer`, `FogLayer` y `LightFlicker`.
- AudioManager y VfxSpawner.

### Cambios en código compartido

Todos son compatibles con el Nivel 1 (sus 77 pruebas siguen en verde):
- `PlayerMotor` + `PlayerMovementConfig.jumpBuffer`: búfer de salto de 0,1 s.
- `EnemyConfig`: sonidos propios opcionales.
- `ChapterTitle`: admite otro título.
- `MainMenu` / `MenuBuilder`: opción «Nivel 2».
- `LevelBuilder.BuildCamera` pasa a ser accesible.
- `SpriteImportPostprocessor`: reglas del arte del Nivel 2.
- `CollapseChase` puede esperar a una secuencia.
- `LevelTestBase`: escena configurable.

## 4. Sectores

Las medidas están en unidades (Alex mide 1,75 u). La calle está en y = 0 y la autopista en y = 7.

| Sector | Tramo x | Contenido |
|---|---|---|
| 1 La superficie | 0 – 80 | Llegada en ascensor (negro, golpe del ascensor, panorámica «LA CIUDAD MUERTA»). Avenida con coches, camioneta y barreras. Zona de derrumbes con dos huecos poco profundos y plataformas improvisadas. **Ayudar a subir** a la plataforma elevada (3,4 u); ruta individual por debajo con un muro de escombros. Sin enemigos |
| 2 Calles abandonadas | 80 – 182 | 3 Slim separados (97, 113, 128). 1 Bat colgado bajo un balcón. Plataformas sobre un socavón. **Automóvil** bajo un edificio derrumbado (techo a 2,2 u): empujado por los dos cae al socavón; ruta individual por encima del edificio. Exploración y **panorámica de la avenida** |
| 3 Distrito destruido | 182 – 356 | 1 Slim entre coches; 2 Slim (uno de frente y otro oculto tras escombros en primer plano). 1 Bat sobre un edificio derrumbado. **Columna que cae al acercarse** (sin daño). **Plataformas que ceden con el peso** sobre un socavón. **Edificio:** pasillo con la **viga** (un puesto a cada lado; paso rápido; ruta por el sótano) y ascenso vertical de 8 saltos sin enemigos (2 plataformas débiles). **Salida por el techo** con la cámara alejándose hacia la autopista. **Descenso por la rampa rota** (7 tramos con huecos) y pasaje final bajo una construcción derrumbada |
| 4 Acceso a la autopista | 356 – 478 | Exploración tranquila. 3 Slim juntos entre coches. 2 Bat (bajo una estructura alta y bajo el pórtico de señales). Huecos letales en la carretera. **Derrumbe peligroso** y **derrumbe ambiental** que bloquea el paso (se sigue por plataformas). **Rampa metálica** cooperativa sobre el desnivel (el puesto está delante del pie de la rampa); ruta por el túnel y los escalones. **Revelación de la autopista**, exploración y rampa de concreto |
| 5 Autopista destruida | 478 – 598 | Calzada elevada sobre el abismo. 1 Slim oculto tras un coche accidentado y 2 Slim (de frente y tras un camión). Grandes huecos y fragmentos, con un vehículo volcado como plataforma. 1 Bat y después 2 a distintas alturas. Barreras, tramo que cede y barrera que se desprende. **Gran derrumbe:** la cámara muestra la estructura, los tramos caen detrás de los protagonistas y aparece la silueta de Alfa entre rugidos e impactos |
| 6 Alfa | 598 – 626 | Arena entre los restos (sin vuelta atrás). El cofre se abre al acercarse (OPENINIG → IDLE OPEN, control pausado, «ALFA»). Combate con barra de vida, transformación al 50 % (TRANSFORM → IDLE TRANSFORMED), DEATH y cierre: «LA CIUDAD MUERTA — HACIA LA ZONA CONTAMINADA», guardado y menú |

**Enemigos por sector** (§11.1, comprobado por test):

| Sector | 1 | 2 | 3 | 4 | 5 | 6 |
|---|---|---|---|---|---|---|
| Slim | 0 | 3 | 3 | 3 | 3 | — |
| Bat | 0 | 1 | 1 | 2 | 3 | — |

En el sector 6 está Alfa (1 jefe).

## 5. Alfa

| Fase | Comportamiento |
|---|---|
| Cofre | IDLE CLOSED; invulnerable (sin colisionador) |
| Aparición | Un protagonista a menos de 6 u: OPENINIG → IDLE OPEN; control pausado, rugido y música de jefe |
| Forma inicial | Reposo IDLE OPEN. WALK hacia el más cercano. ATACK1 (lengüetazo, 3 u). ATTACK2 (embestida). HURT como mucho cada 2,5 s y nunca a mitad de un ataque |
| Transformación | Al bajar del 50 %: TRANSFORM (invulnerable) → IDLE TRANSFORMED. Más rápido, menos espera entre ataques y más embestidas |
| Derrota | DEATH. No vuelve a atacar; se cierra el nivel |

Los valores son PROVISIONALES y están en `AlphaConfig`.

## 6. Pruebas

| Suite | Contenido | Resultado |
|---|---|---|
| EditMode `CityLevelSceneTests` (15) | 6 sectores en orden; Slim y Bat por sector; enemigos ocultos en sus encuentros; Alfa con sus 10 estados; mecanismos configurados; avisos de los derrumbes; cinemáticas; sin sprites perdidos; importación del arte; escena en Build Settings | En verde |
| PlayMode `CityLevelTests` (16) | Alfa completo (apertura, transformación, muerte sin más ataques, cierre); Alfa ataca; Bat; Slime; automóvil (uno solo no lo mueve) y su ruta; rampa (se sube por ella) y su ruta; viga (sujetar, paso rápido con daño, sótano); apoyo para subir; columna; plataforma débil; gran derrumbe hasta la arena; **reinicio completo al morir** | En verde |
| PlayMode `CityRouteTests` (7) | Recorrido a pie de cada sector con los dos protagonistas; los 8 saltos del ascenso uno a uno; el paso de la viga intercambiándose; el automóvil; el derrumbe que bloquea y las plataformas; del sector 5 a la arena | En verde |
| Nivel 1 | 66 EditMode y 77 PlayMode | En verde |

Además se revisó en Play Mode con capturas, sector a sector.

## 7. Errores encontrados y corregidos

| Error | Corrección |
|---|---|
| Encuentros que no se activaban si se llegaba cayendo o teletransportado | También se activan por posición |
| Cámara demasiado baja en exteriores | `CityCameraConfig` |
| Coche volcado dibujado bajo la calzada | `flipY` desplazado |
| Interiores y techos planos | Paredes, forjados y losas con piezas del arte |
| Saltos perdidos al apoyarse sobre el compañero | Búfer de salto; impulso aplicado tras el paso de física; apoyo que no vibra |
| Escalón bajo la sombra de la plataforma elevada (S1) | Movido |
| Plataforma débil sobre los escalones del socavón (S3) | Separada |
| Salida del sótano bajo la losa | Hueco más ancho |
| Fragmentos sin carrerilla (S5) | Rediseñados con el coche volcado como plataforma |
| Plataformas débiles sólidas que cortaban el salto | De un solo sentido |
| Techo sobre el último salto del ascenso | Hueco más ancho |
| Nombres de encuentro repetidos | Prefijo por sector |

## 8. Pendiente o mejorable

| Tema | Estado |
|---|---|
| Equilibrio (vidas, daños, tiempos de Alfa, Slime, Bat, mecanismos y derrumbes) | PROVISIONAL en los ScriptableObjects; falta una partida de prueba con dos jugadores |
| Animación propia de «aupar» al compañero | No existe en el arte: se usa la de interactuar |
| Arte propio de los sectores 4 a 6 | Se reutilizan las piezas de los sectores 1 a 3, como pide el documento |
| Rotación de sprites | Rampa, columna que cae y silueta de Alfa (excepciones anotadas) |
| Paso directo del final del Nivel 1 al Nivel 2 | Hecho: ver `Docs/INTEGRACION_NIVELES.md` |
| Saltar cinemáticas | PENDIENTE (como en el Nivel 1) |
| Rendimiento | Escena de ~630 u con varios cientos de piezas; no se ha medido en el ejecutable |
