# Anexo visual y técnico de los 12 sectores

**Inspección:** 29 de noviembre de 2026. **Fuente principal:** `Assets/Scenes/Nivel1_Bunker.unity` y `Assets/Scenes/Nivel2_Ciudad.unity` actuales, más sus scripts y assets. El Editor Unity 6000.3.26f1 estaba abierto en `Nivel2_Ciudad`, compilado y fuera de Play Mode. No se guardó ni reconstruyó ninguna escena. Las tablas de jerarquía describen objetos serializados; las observaciones artísticas son juicios de diseño y no defectos de física demostrados. Las posiciones X de sector proceden de `LevelLayout.cs` y `CityLayout.cs`; posiciones exactas de cada objeto deben leerse en el Inspector o YAML antes de moverlo.

## Cómo leer este inventario

**D:** comprobado en jerarquía/YAML, assets o código actual. **O:** observación visual fundamentada en la composición y las capturas revisadas del proyecto, sin captura nueva en esta auditoría. **R:** recomendación artística, aún no implementada. En el búnker aparecen sectores homónimos bajo `Level/_OLD/`: son restos históricos, no deben contarse como duplicación jugable. El árbol completo de GameObjects serializados de cada sector activo se incluye al final; los contenidos internos de instancias prefab se consultan en su prefab fuente. Las rutas de PNG de las tablas son recursos representativos confirmados en la carpeta o Builder; no constituyen una lista exhaustiva de cada sprite usado por una escena de más de mil renderizadores.

## Nivel 1 — El Búnker

**Construcción común.** `Assets/Editor/Builders/LevelBuilder.cs` conserva un constructor antiguo privado, pero el menú `Last Dawn/Construir nivel 1` actualmente **abre** la escena: la composición vigente es manual. `BunkerArtBuilder.cs` integró capas de arte y movió blockout previo a `Level/_OLD`. Existe un `Grid` y un `Tilemap` en escena, además de sprites individuales, prefabs decorativos y colliders 2D. `Assets/Art/Nivel1_Bunker/Capas/` agrupa `FarBackground`, `Midground`, `Playground`, `Foreground`, `Ascensor` y `FX`; `Assets/Prefabs/Decor/` reutiliza piezas por profundidad. Fondo lejano `BG_Far_ParedBunker.png`, parallax (`ParallaxLayer.cs`), luz global/luces rojas y azules (`Light2D`), niebla `FX_Niebla.png` y `PP_Bunker.asset` forman el lenguaje común. `BunkerArtBuilder` define factores históricos 0,92 / 0,4 / −0,2 para fondo, medio y primer plano; inspeccionar los valores serializados si se modifica una instancia.

| Sector activo (ruta bajo `Level/`) | Jerarquía inmediata D y contenido | Arte y construcción | Evaluación O/R |
| --- | --- | --- | --- |
| `Sector_1_Criostasis` (x 0–18) | `Props`, `Structure`; 12 GameObjects serializados descendientes, 7 SpriteRenderers y 1 BoxCollider2D en este subárbol. Las cápsulas/cinemática pueden residir en otros grupos de escena. | Cápsulas `Assets/Prefabs/Decor/Midground/MG_Capsula_Ocupada.prefab`, `MG_Capsula_Rota.prefab`; sprites `Assets/Art/Nivel1_Bunker/Capas/Midground/`, fondo común. `IntroArtBuilder.cs`, `CinematicBuilder.cs`, `CinematicEvents.cs`. | La salida de cápsulas debe leerse antes del desplazamiento. R: reforzar foco de luz sobre cada cápsula y separar siluetas sin mover las posiciones manuales. |
| `Sector_2_InstalacionesDanadas` (18–82) | `Structure`, `Obstacles`, `Props`; 25 objetos, 19 SpriteRenderers, 11 BoxCollider2D. | `SectionBuilders.cs`, `BunkerArtBuilder.cs`; tuberías, rejillas, monitores y cables de `Capas/Midground/`, `Foreground/`, prefabs `MG_Tuberias_Valvulas`, `FG_Cables_Enredados`. Vapor `SteamVent.cs`. | La repetición de corredor puede reducirse con estados de daño y derrame por módulo. R: variar señalización y punto focal en las dos mitades, sin alterar colisionadores. |
| `Sector_3_PrimerContacto` (82–154) | `Decor`, `Encounters`, `Structure`, `Props`; 18 objetos, 7 SpriteRenderers, 3 BoxCollider2D dentro del grupo; enemigos/prefabs pueden ampliar el árbol efectivo en Editor. | `Section3Builder.cs`, `EnemyFactory.cs`, `Assets/Prefabs/Enemies/MutatedRat.prefab`; marcas de garras `MG_MarcasGarras_A/B`, ventilación y piezas de `Playground/`. | R: siluetas de escondite y rastros previos al encuentro; comprobar que las ratas no se camuflen contra el suelo. |
| `Sector_4_SistemasSeguridad` (154–180) | `Structure`, `PuzleCooperativo_S4`, `ZonaCamara_S4`, `Props`; 14 objetos, 8 SpriteRenderers, 4 BoxCollider2D. | `CoopBuilder.cs`, `CameraZone.cs`, `CoopHoldInteraction.cs`, señalización `MG_Panel_Peligro`, consolas y luces. | R: distinguir visualmente entrada, dos puestos y salida del puzle mediante tres niveles de contraste. No recolocar terminales o cámara sin prueba de ambos jugadores. |
| `Sector_5_Colapso` (180–252) | `Structure`, `Props`, `Abismos`, `Peligros`; 41 objetos, 18 SpriteRenderers, 12 BoxCollider2D. | `Section5Builder.cs`, `FallingHazard.cs`, `BreakingPlatform.cs`, `CollapseAlarm.cs`; `PG_Bloque_Roto.png`, franjas de peligro y escombros de `Capas/Playground/`. | R: acentuar visualmente plataformas que ceden frente a suelo estable y diferenciar origen de cada bloque que cae. No cambiar el contorno de plataforma sin su collider. |
| `Sector_6_SalidaSuperficie` (252–292) | `Props`, `CabinStart`, `LuzExterior`, `AscensorEmergencia`, `PuzleContrapeso_S6`, `Structure`, `ZonaCamara_S6`, `CiudadDestruida`; 64 objetos, 39 SpriteRenderers, 11 BoxCollider2D, 3 ParticleSystem. | `CoopBuilder.cs`, `Section6PuzzleBuilder.cs`, `ElevatorCabin.cs`, `CounterweightPuzzle.cs`, `CounterweightVisual.cs`; `Capas/Ascensor/FG_Cables_Colgantes.png` y piezas de cabina/cadena. | Este sector concentra más sistemas que los otros cinco. R: jerarquía visual clara entre cabina, cable, contrapeso y puerta; no sustituir arte por Builder sin preservar GUID y composición. |

**Dependencias del búnker.** Las piezas `BG_Far_ParedBunker`, `FX_Niebla`, decorados `MG_*`/`FG_*`, el Tilemap y `PP_Bunker.asset` se comparten entre sectores. Cambiar PPU, pivote, material, Sorting Layer o prefab compartido repercute en varios lugares. La escena activa contiene objetos manuales y arte histórico: las posiciones de `Level/_OLD` no son referencia para reemplazar lo visible. `Nivel1_Bunker_BACKUP.unity` existe como archivo aparte; no se asumió que represente el estado vigente.

## Nivel 2 — La Ciudad Muerta

**Construcción común.** `Assets/Editor/Level2/Level2Builder.cs` crea escena, cámara, luz global, UI y seis sectores mediante `CitySectors.cs` y sus parciales. `CityKit.cs` coloca suelo, sprites y colliders; no hay `Grid` ni `Tilemap` serializados en `Nivel2_Ciudad.unity`. La escena contiene **1.000 SpriteRenderers**: el terreno se compone de piezas individuales, rellenos y plataformas con `BoxCollider2D`/`PlatformEffector2D`. Jugadores y enemigos proceden de prefabs; los edificios y la mayor parte del decorado son objetos de escena construidos por código, con retoques directos posteriores. `CityBackdrop.cs` crea panorama repetido, siluetas, calle/autopista media, parallax y polvo. Valores de origen: fondo 0,92, siluetas 0,78, calle 0,45, autopista 0,3; las instancias serializadas son la autoridad final. `CityArt.cs` importa S1_PG a 80 PPU, S1_FG a 96, S2_PG/S3_PG a 64; la luz y color se apoyan en `PP_Ciudad.asset`.

| Sector activo (ruta bajo `Level/`) | Jerarquía inmediata D y magnitud serializada | Sprites, estructuras y componentes verificables | Evaluación O/R |
| --- | --- | --- | --- |
| `Sector_1_La_superficie` (0–80) | `Cinematica_Superficie`, `Platforms`, `Hazards`, `Environment`, `Obstacles`, `Interactions`; 159 objetos, 132 SpriteRenderers, 17 BoxCollider2D. | Salida bunker `PG_Puerta_Abierta` desde `Capas/Ascensor/`, suelo de `S2_PG`, coches `S1_FG`, ácido `Assets/Art/Nivel2_Ciudad/FX/FX_Residuo_88_Verde.png`, `ToxicPool.cs`, `BoostSupport.cs`. Fondo `Capas/BG_Ciudad_Atardecer_SinHumo.png`. | La puesta en escena inicial combina personajes pequeños con arquitectura muy detallada. R: transición cromática desde el búnker y una silueta de puerta inequívoca; validar en movimiento el tiempo de la intro. |
| `Sector_2_Calles_abandonadas` (80–182) | `Hazards`, `Platforms`, `Environment`, `Obstacles`, `Enemies`, `Interactions`; 199 objetos, 163 SpriteRenderers, 21 BoxCollider2D. | `Assets/Prefabs/Enemies/Nivel2/{Slime,Bat}.prefab`, `EnemyGroup.cs`, `MG_Calles_S2.png`, piezas `Piezas/S2_PG/`, socavón químico `FX_Residuo_184_Verde.png`, techo bajo y plataformas de `CityKit.cs`. | Tres Slim, Bat, ácido y techo conforman secuencia densa. R: mantener descanso visual después del ácido y distinguir el techo transitable de la silueta de fondo. |
| `Sector_3_Distrito_destruido` (182–356) | `Collapse Systems`, `Platforms`, `Enemies`, `Edificio_Derrumbado`, `Environment`, `Interactions`, `Obstacles`; **340 objetos**, 279 SpriteRenderers, 47 BoxCollider2D, 1 ParticleSystem. | `BG_Edificio_Derrumbado.png`, `S3_PG_*`, `FX_Residuo_312_Ambar.png`, `WeightCollapsePlatform.cs`, `ProximityCollapse.cs`, `BeamGate.cs`; fachada, sótano, viga, ascenso, techo y rampa. | Mayor densidad visual. O: losas repetidas, tramos de void profundo y unión calle/interior son puntos sensibles. R: diseñar módulos de borde, soporte y sombra específicos; respetar ruta y colisiones existentes. |
| `Sector_4_Acceso_a_la_autopista` (356–478) | `Obstacles`, `Hazards`, `Ramp Interaction`, `Environment`, `Platforms`, `Enemies`; 194 objetos, 163 SpriteRenderers, 21 BoxCollider2D. | `S1_FG_*`, `S1_PG_*`, `FallingDebris.cs`, `CoopDriveMechanism.cs`, rampa metálica, `FX_Marca_Derrumbe.png` y `FX_Grietas.png`. | R: separar visualmente combate, abismos y puesto de rampa mediante color/contraste; conservar la marca roja/ámbar de caída y su correspondencia con daño. |
| `Sector_5_Autopista_destruida` (478–598) | `Enemies`, `Obstacles`, `Platforms`, `Collapse Systems`, `Environment`; 151 objetos, 109 SpriteRenderers, 21 BoxCollider2D. | Calzadas de `CityKit.Ground`, vehículos `S1_FG/S2_PG`, `WeightCollapsePlatform`, `FallingDebris`, `CollapseChase`, silueta de Alfa. | R: ritmo de calzadas íntegras/rotas y separación clara entre hueco, plataforma y fondo. La persecución debe comprobarse a velocidad real con ambos jugadores. |
| `Sector_6_Alfa` (598–626) | `Boss Effects`, `Boss Arena`, `Cinematics`, `Alfa`; 58 objetos, 44 SpriteRenderers, 4 BoxCollider2D. | `Assets/Art/Nivel2_Ciudad/Enemigos/Mimic/`, `AlphaBoss.cs`, `BossEncounter.cs`, barra UI; arena, efectos y cierre. | R: reservar contraste para Alfa y limpiar ruido de fondo tras el inicio del combate; distinguir apertura, transformación y ataques mediante silueta/iluminación, sin tocar ventanas de impacto. |

**Fondos de ciudad compartidos:** `Assets/Art/Nivel2_Ciudad/Capas/BG_Ciudad_Atardecer_SinHumo.png`, `MG_Siluetas_S1.png`, `MG_Calles_S2.png`, más fondo exclusivo `BG_Edificio_Derrumbado.png`. `FX_Humo_Ciudad.png` y `Mat_Humo_Ciudad.mat` forman humo animado anclado al panorama; `FX_Niebla.png` del búnker se reutiliza como polvo tintado. Tres charcos usan `FX_Residuo_*`, burbujas `FX_Burbuja_Quimica.png`, luz 2D y daño independiente. La ciudad no usa el paquete SpriteShape como sistema de terreno, aunque esté instalado.

## Jerarquía visual compartida fuera de los sectores

`ProjectSettings/TagManager.asset` define este orden de Sorting Layers (de atrás hacia delante): `BackgroundFar` → `Fog_Back` → `Background_Mid` → `BackgroundNear` → `Default` → `Props` → `Characters` → `Effects` → `Fog_Front` → `Foreground`. El apéndice anota el `sortingOrder` de cada SpriteRenderer; la capa específica puede consultarse mediante `m_SortingLayerID` en la escena y esta tabla. Un orden alto dentro de `BackgroundNear` no supera a `Props`: la capa tiene prioridad.

En el **búnker**, gran parte del arte visible no cuelga de `Sector_*`, sino directamente de `Level/`. Sus grupos activos son `Background_Far` (`BG_Far_ParedBunker`, versión superior, máscara interior y hueco), `Background_Mid` (subgrupos `S1`–`S6` más dos marcas de garras), `Foreground` (`S1`–`S6`), `Props_Decor` (`S2`–`S6`), `Playground/Tilemap_Suelo`, `Lighting` (`S1`–`S6` y `Midground`) y `FX_Fog` (`Fog_Back`, `Fog_Front_Superior`, `Fog_Front`). También están `LevelCaps`, `CameraBounds` y `KillZone_FueraDelMundo`. **Esto explica que los recuentos por sector del búnker sean bajos pese a una escena visualmente poblada.** Para modificar solo un sector, inspeccionar tanto `Level/Sector_N_*` como las ramas `S<N>` de estas capas compartidas.

En la **ciudad**, `Level/Backdrop` y los límites/cámara están igualmente fuera de los seis sectores. El fondo repetido y las siluetas afectan a toda la ruta, y sus emisores de humo siguen al panorama. Los subárboles de sector sí contienen la mayoría de piezas locales. El YAML no registra si un objeto fue arrastrado manualmente o creado por código; la clasificación de procedencia es una inferencia a partir del Builder y de la estructura, nunca una prueba de autoría individual.

## Precauciones para una futura mejora artística

1. **Fuente de verdad:** ejecutar `Level2Builder.Build()` reconstruye `Nivel2_Ciudad.unity` y puede borrar retoques de escena. El comando de Nivel 1 solo abre el búnker. Trabajar sobre copia de rama/escena y comparar jerarquía, GUID, posiciones y colliders antes de aceptar cualquier generación.
2. **Separar arte y física:** reemplazar PNG conservando `.meta`/GUID, pivote, PPU y límites visibles. `CityKit.Ground`, `Platform`, `Solid` y `OneWay` tienen colisiones independientes; no ajustar una silueta sin comprobar la superficie de contacto. Prefabs de jugador/enemigo y materiales compartidos repercuten en múltiples sectores.
3. **Capas:** verificar Sorting Layer y parallax después de cada sustitución. En búnker el fondo lejano/medio/primer plano y Tilemap están mezclados con organización manual; en ciudad la repetición de tiras puede amplificar un defecto de borde.
4. **Estado Git:** numerosos PNG de ciudad, materiales y `.meta` están sin seguimiento mientras la escena modificada ya los referencia. Antes de distribuir el proyecto, confirmar esos recursos junto con sus GUID. No se hizo commit ni se tocó ningún recurso en esta inspección.

## Límites de verificación

Los recuentos son de **GameObjects serializados como hijos de cada sector activo**; instancias prefab, objetos globales (`Backdrop`, `Players`, `UI`) y `Level/_OLD` se inventarían por separado. La presencia de un Builder indica procedencia histórica o capacidad de regeneración, no prueba que el objeto vigente conserve sus coordenadas originales. No se tomaron doce capturas nuevas: la restricción de no crear otros archivos y no entrar en Play Mode se mantuvo. Antes de una sustitución de sprites, se recomienda una captura comparativa por sector desde Game View con ambos jugadores en una posición controlada y anotación de cámara/escala; esta fase requiere autorización para escribir las imágenes resultantes.

## Apéndice: jerarquía completa de objetos serializados por sector

El árbol siguiente se deriva de `m_Father` de cada escena. Omite `Level/_OLD`, objetos globales y los hijos internos que Unity resuelve desde prefabs enlazados. Esta precisión evita presentar como manual un hijo cuyo origen real es un prefab.

### Nivel1_Bunker.unity

#### Sector_6_SalidaSuperficie

```text
Sector_6_SalidaSuperficie p=(0,0,0)
  Props p=(0,0,0)
  CabinStart p=(258,0,0)
  LuzExterior p=(283,18,0) [MonoBehaviour]
  AscensorEmergencia p=(258,0,0) [MonoBehaviour,MonoBehaviour,Rigidbody2D]
    TechoCabina p=(3,3.625,0) [BoxCollider2D,SpriteRenderer] sprite=Assets/Art/Environment/Tiles/tile_ceiling.png order=2
    LuzCabina p=(3,3,0) [MonoBehaviour,MonoBehaviour]
    FondoCabina p=(3,1.75,0) [SpriteRenderer] sprite=Assets/Art/Placeholders/block_white.png order=3
    Arte_Plataforma p=(3,-0.55,0) s=(1.05,0.9,1) [SpriteRenderer] sprite=Assets/Art/Nivel1_Bunker/Capas/Ascensor/LD_Ascensor_Cabina_V2.png order=1
    PuertaSalida p=(5.875,1.75,0) [BoxCollider2D,SpriteRenderer] order=3
    SueloCabina p=(3,-0.25,0) [BoxCollider2D,SpriteRenderer] sprite=Assets/Art/Environment/Tiles/tile_metal.png order=2
    PuertaEntrada p=(0.125,1.75,0) [BoxCollider2D,SpriteRenderer] sprite=Assets/Art/Nivel1_Bunker/Capas/Ascensor/LD_Cable_Ascensor_V3.png order=4
    Interior p=(3,1.5,0) [MonoBehaviour,BoxCollider2D]
    PanelAscensor p=(5.05,1.875,0) [SpriteRenderer] sprite=Assets/Art/Placeholders/block_white.png order=4
    CamAnchor p=(3,0,0)
  PuzleContrapeso_S6 p=(0,0,0) [MonoBehaviour,MonoBehaviour,MonoBehaviour,MonoBehaviour]
    LucesIndicadoras p=(0,0,0)
      LuzLamparaJaula p=(280.6,17.4,0) [MonoBehaviour,MonoBehaviour]
      LuzPalanca p=(275.2,14.35,0) [MonoBehaviour]
      LuzPuerta p=(280.65,16.6,0) [MonoBehaviour]
      LuzPlaca p=(269.5,14.55,0) [MonoBehaviour]
    PanelElectrico_Decor p=(276.9,15.7,0) [SpriteRenderer] sprite=Assets/Art/Nivel1_Bunker/Capas/Ascensor/FG_Caja_Electrica.png order=0
    LimiteSalida_S6 p=(284.25,16,0) [BoxCollider2D]
    BarraProgresoCompartida p=(272.5,16.6,0) [MonoBehaviour]
      Fondo p=(0,0,0) [SpriteRenderer] sprite=Assets/Art/Placeholders/block_white.png order=0
      Relleno p=(0,0,0) [SpriteRenderer] sprite=Assets/Art/Placeholders/block_white.png order=1
    PlacaPresion_S6 p=(269.5,14,0)
      Arte p=(0.037,-0.131,0) [SpriteRenderer] sprite=Assets/Art/Nivel1_Bunker/Capas/Ascensor/LD_Placa_Presion_V2.png order=-1
    CableTenso p=(280.2225,21.32,0) s=(0.43369922,1,1) [SpriteRenderer] sprite=Assets/Art/Nivel1_Bunker/Capas/Ascensor/LD_Cable_Transmision_V3.png order=0
    Polea p=(278.5,21.9,0) [SpriteRenderer] sprite=Assets/Art/Nivel1_Bunker/Capas/Ascensor/LD_Soporte_Contrapeso_V3.png order=1
      Rueda p=(0,-0.55,0) [SpriteRenderer] sprite=Assets/Art/Nivel1_Bunker/Capas/Ascensor/LD_Rueda_Contrapeso_V3.png order=0
    LamparaJaula p=(280.05,17.3,0) [SpriteRenderer] sprite=Assets/Art/Nivel1_Bunker/Capas/Ascensor/FG_Lampara_Jaula.png order=1
    BloquePoleas p=(281.55,21.32,0) [SpriteRenderer] sprite=Assets/Art/Nivel1_Bunker/Capas/Ascensor/LD_Anclaje_Puerta_V3.png order=1
    Contrapeso p=(279.045,17.2,0) [SpriteRenderer] sprite=Assets/Art/Nivel1_Bunker/Capas/Ascensor/LD_Peso_Contrapeso_V3.png order=2
    PalancaContrapeso_S6 p=(275.5,14.75,0) [MonoBehaviour,BoxCollider2D,SpriteRenderer] sprite=Assets/Art/Placeholders/block_white.png order=3
      Aviso p=(0,1.35,0) [SpriteRenderer] sprite=Assets/Art/Placeholders/block_white.png order=0
      Arte p=(0,-0.81,0) [SpriteRenderer] sprite=Assets/Art/Nivel1_Bunker/Capas/Ascensor/LD_Palanca_V2.png order=2
    Cadena p=(279.045,19.235,0) [SpriteRenderer] sprite=Assets/Art/Nivel1_Bunker/Capas/Ascensor/LD_Cadena_Contrapeso_V3.png order=0
  Structure p=(0,0,0)
    PlantaSuperior p=(0,0,0)
      SueloExterior p=(308,13.5,0) [BoxCollider2D,SpriteRenderer] sprite=Assets/Art/Environment/Tiles/tile_rubble.png order=0
      CierreExterior p=(332.5,19,0) [BoxCollider2D,SpriteRenderer] sprite=Assets/Art/Environment/Tiles/tile_rubble.png order=0
      PuertaBlindada_Superficie p=(282.5,15.5,0) [MonoBehaviour,BoxCollider2D,SpriteRenderer] sprite=Assets/Art/Environment/Tiles/tile_door.png order=3
        Arte p=(-0.75,-1.7,0) [SpriteRenderer] sprite=Assets/Art/Nivel1_Bunker/Capas/Ascensor/LD_Puerta_Blindada_V2.png order=3
          PanelDerecho p=(1.5,0,0) [SpriteRenderer] sprite=Assets/Art/Nivel1_Bunker/Capas/Ascensor/LD_Puerta_Blindada_V2.png order=3
  ZonaCamara_S6 p=(274,17.5,0) [MonoBehaviour,BoxCollider2D]
  CiudadDestruida p=(0,0,0)
    Calle_Edificios p=(318,18.6,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Capas/MG_Calles_S2.png order=-5
    HumoLejano p=(327,18,0) [199,ParticleSystem]
    Siluetas_Ciudad p=(318,18.2,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Capas/MG_Siluetas_S1.png order=-7
    Cielo_Atardecer p=(318,19,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Capas/BG_Ciudad_Atardecer.png order=-10
    HumoLejano p=(313,18,0) [199,ParticleSystem]
    PrimerPlanoExterior p=(0,0,0)
      S1_FG_16 p=(285.5,14,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S1_FG/S1_FG_16.png order=0
      S1_FG_09 p=(296.5,14,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S1_FG/S1_FG_09.png order=0
      S1_FG_02 p=(301,14,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S1_FG/S1_FG_02.png order=0
      S1_FG_05 p=(293.5,14,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S1_FG/S1_FG_05.png order=0
      S1_FG_06 p=(314,14,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S1_FG/S1_FG_06.png order=0
      S1_FG_04 p=(306.5,14,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S1_FG/S1_FG_04.png order=0
      S1_FG_21 p=(310,14,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S1_FG/S1_FG_21.png order=0
      S1_FG_03 p=(325,14,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S1_FG/S1_FG_03.png order=0
      S1_FG_01 p=(289,14,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S1_FG/S1_FG_01.png order=0
      S1_FG_17 p=(318,14,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S1_FG/S1_FG_17.png order=0
    HumoLejano p=(299,18,0) [199,ParticleSystem]
```

#### Sector_5_Colapso

```text
Sector_5_Colapso p=(0,0,0) [MonoBehaviour,MonoBehaviour]
  Structure p=(0,0,0)
    SueloDanado p=(0,0,0)
  Props p=(0,0,0)
    ChispasCable p=(246,7.5,0) [MonoBehaviour]
    ChispasCable p=(230,7.5,0) [MonoBehaviour]
    PuertaAveriada_Escape p=(251.5,5.75,0) [BoxCollider2D,SpriteRenderer] sprite=Assets/Art/Nivel1_Bunker/Capas/Playground/PG_Relleno_Remaches.png order=2
    ChispasCable p=(207,7.5,0) [MonoBehaviour]
    ChispasCable p=(186,7.5,0) [MonoBehaviour]
  Abismos p=(0,0,0)
    Abismo_0 p=(211.5,-3,0) [MonoBehaviour,BoxCollider2D]
    Abismo_2 p=(226,-3,0) [MonoBehaviour,BoxCollider2D]
    Abismo_1 p=(220,-3,0) [MonoBehaviour,BoxCollider2D]
    Abismo_3 p=(245.5,-3,0) [MonoBehaviour,BoxCollider2D]
  Peligros p=(0,0,0)
    FragmentoTecho_5 p=(236,7,0) [MonoBehaviour,BoxCollider2D]
      Visual p=(-0.4566,0.48,0) [SpriteRenderer] sprite=Assets/Art/Nivel1_Bunker/Capas/Playground/PG_Relleno_Agrietado.png order=3
    VaporIntermitente_1 p=(238.5,0,0) [MonoBehaviour]
      Conducto p=(0.0066,0.2,0) [SpriteRenderer] sprite=Assets/Art/Environment/Tiles/tile_rust_pipe.png order=2
      Nube p=(0,1.9,0) s=(0.8,0.85714287,1) [SpriteRenderer] sprite=Assets/Art/Nivel1_Bunker/Capas/FX/FX_VaporColumna.png order=1
    VaporIntermitente_0 p=(232.5,0,0) [MonoBehaviour]
      Conducto p=(0.0265,0.2,0) [SpriteRenderer] sprite=Assets/Art/Environment/Tiles/tile_rust_pipe.png order=2
      Nube p=(0,1.9,0) s=(0.8,0.85714287,1) [SpriteRenderer] sprite=Assets/Art/Nivel1_Bunker/Capas/FX/FX_VaporColumna.png order=1
    Aviso_1 p=(194.9871,0.0625,0) [SpriteRenderer] sprite=Assets/Art/Placeholders/block_white.png order=0
    FragmentoTecho_1 p=(194.5,7,0) [MonoBehaviour,BoxCollider2D]
      Visual (1) p=(0.4853058,0.65999985,0) [SpriteRenderer] sprite=Assets/Art/Nivel1_Bunker/Capas/Playground/PG_Peligro_FranjaMedia.png order=3
    Aviso_2 p=(199.54,0.09,0) [SpriteRenderer] sprite=Assets/Art/Placeholders/block_white.png order=0
    Aviso_0 p=(190.46,0.093,0) [SpriteRenderer] sprite=Assets/Art/Placeholders/block_white.png order=0
    Aviso_3 p=(205.0095,0.0625,0) [SpriteRenderer] sprite=Assets/Art/Placeholders/block_white.png order=0
    TuberiaQueCae_2 p=(200.25,7.5,0) [MonoBehaviour,BoxCollider2D]
      Visual p=(-0.7124,0.23,0) [SpriteRenderer] sprite=Assets/Art/Nivel1_Bunker/Capas/Playground/PG_Peligro_FranjaMedia.png order=3
    PlataformaQueSeRompe p=(220,-0.25,0) [MonoBehaviour,BoxCollider2D]
      Visual p=(0,0,0) [SpriteRenderer] sprite=Assets/Art/Nivel1_Bunker/Capas/Playground/PG_Suelo_Superficie_Remaches.png order=2
    TuberiaQueCae_3 p=(205,7.5,0) [MonoBehaviour,BoxCollider2D]
      Visual p=(-0.0188,0.18,0) [SpriteRenderer] sprite=Assets/Art/Nivel1_Bunker/Capas/Playground/PG_Peligro_FranjaMedia.png order=3
    Aviso_4 p=(229.0102,0.02,0) [SpriteRenderer] sprite=Assets/Art/Placeholders/block_white.png order=0
    FragmentoTecho_0 p=(189.625,7.25,0) [MonoBehaviour,BoxCollider2D]
      Visual (2) p=(0.8224945,0.44000006,0) [SpriteRenderer] sprite=Assets/Art/Nivel1_Bunker/Capas/Playground/PG_Peligro_FranjaMedia.png order=3
    Aviso_5 p=(235.55,0.071,0) [SpriteRenderer] sprite=Assets/Art/Placeholders/block_white.png order=0
    FragmentoTecho_4 p=(230.625,7.25,0) [MonoBehaviour,BoxCollider2D]
      Visual p=(-1.6158,0.39,0) [SpriteRenderer] sprite=Assets/Art/Nivel1_Bunker/Capas/Playground/PG_Relleno_Agrietado.png order=3
```

#### Sector_4_SistemasSeguridad

```text
Sector_4_SistemasSeguridad p=(0,0,0)
  Structure p=(0,0,0)
    CompuertaBlindada_S4 p=(174.75,4,0) [MonoBehaviour,BoxCollider2D,SpriteRenderer] sprite=Assets/Art/Nivel1_Bunker/Capas/Playground/PG_Relleno_Remaches.png order=3
  PuzleCooperativo_S4 p=(0,0,0) [MonoBehaviour,MonoBehaviour]
    BarraProgresoCompartida p=(164.875,3.25,0) [MonoBehaviour]
      Fondo p=(0,0,0) [SpriteRenderer] sprite=Assets/Art/Placeholders/block_white.png order=0
      Relleno p=(0.13,-0.41,0) [SpriteRenderer] sprite=Assets/Art/Placeholders/block_white.png order=1
  ZonaCamara_S4 p=(165.25,3.5,0) [MonoBehaviour,BoxCollider2D]
  Props p=(0,0,0)
    PalancaMecanica_S4 p=(168.25,0.625,0) [MonoBehaviour,BoxCollider2D,SpriteRenderer] sprite=Assets/Art/Environment/Props/prop_lever.png order=3
      Aviso p=(0,0.83,0) [SpriteRenderer] sprite=Assets/Art/Placeholders/block_white.png order=0
    PanelElectrico_S4 p=(161.5,0.75,0) [MonoBehaviour,BoxCollider2D,SpriteRenderer] sprite=Assets/Art/Environment/Props/prop_panel.png order=3
      Arte p=(0.0483,0.4622,0) s=(2.8880448,2.8880448,2.8880448) [SpriteRenderer] sprite=Assets/Art/Nivel1_Bunker/Capas/Midground/Kit_de_Búnker_Industrial_Postapocalíptico-removebg-preview.png order=3
      Aviso p=(0.82,0.59,0) [SpriteRenderer] sprite=Assets/Art/Placeholders/block_white.png order=0
```

#### Sector_2_InstalacionesDanadas

```text
Sector_2_InstalacionesDanadas p=(0,0,0)
  Structure p=(0,0,0)
    MamparaMantenimiento p=(0,0,0)
      HojaSuperior p=(81.5,5.625,0) [BoxCollider2D,SpriteRenderer] sprite=Assets/Art/Nivel1_Bunker/Capas/Playground/PG_Relleno_Remaches.png order=2
      HojaSuperior (1) p=(76.7,4.6222,0) [BoxCollider2D,SpriteRenderer] sprite=Assets/Art/Nivel1_Bunker/Capas/Playground/PG_Relleno_Remaches.png order=2
  Obstacles p=(0,0,0)
    PlataformaElevada_A p=(40.44,0.71,0) [BoxCollider2D,SpriteRenderer] sprite=Assets/Art/Nivel1_Bunker/Capas/Playground/PG_Suelo_Superficie_Remaches.png order=1
    PlataformaDanada_2 (2) p=(64.84,2.07,0) [BoxCollider2D,SpriteRenderer] sprite=Assets/Art/Nivel1_Bunker/Capas/Playground/PG_Suelo_Superficie_Remaches.png order=1
    PlataformaDanada_2 (1) p=(64.84,5.44,0) [BoxCollider2D,SpriteRenderer] sprite=Assets/Art/Nivel1_Bunker/Capas/Playground/PG_Suelo_Superficie_Remaches.png order=1
    PlataformaDanada_1 p=(59.5,0.75,0) [BoxCollider2D,SpriteRenderer] sprite=Assets/Art/Nivel1_Bunker/Capas/Playground/PG_Suelo_Superficie_Remaches.png order=1
    Escombros_2 (5) p=(35.33,0.45,0) [BoxCollider2D,SpriteRenderer] sprite=Assets/Art/Nivel1_Bunker/Capas/Playground/PG_Relleno_Remaches.png order=1
    PlataformaElevada_A (1) p=(43.41,2.24,0) [BoxCollider2D,SpriteRenderer] sprite=Assets/Art/Nivel1_Bunker/Capas/Playground/PG_Suelo_Superficie_Remaches.png order=1
    Escombros_2 (3) p=(27.23,0.39,0) [BoxCollider2D,SpriteRenderer] sprite=Assets/Art/Nivel1_Bunker/Capas/Playground/PG_Relleno_Remaches.png order=1
    Escombros_2 (4) p=(31.25,0.44,0) [BoxCollider2D,SpriteRenderer] sprite=Assets/Art/Nivel1_Bunker/Capas/Playground/PG_Relleno_Remaches.png order=1
    PlataformaElevada_A (2) p=(46.38,0.77,0) [BoxCollider2D,SpriteRenderer] sprite=Assets/Art/Nivel1_Bunker/Capas/Playground/PG_Suelo_Superficie_Remaches.png order=1
  Props p=(0,0,0)
    CamillaVolcada (1) p=(22.97,0.35,0) s=(1,0.73846155,1) [SpriteRenderer] sprite=Assets/Art/Environment/Props/prop_stretcher.png order=0
    Generador_2 p=(75.75,1.5,0) [SpriteRenderer] sprite=Assets/Art/Environment/Props/prop_generator.png order=2
    Generador_1 p=(52.75,1.5,0) [SpriteRenderer] sprite=Assets/Art/Environment/Props/prop_generator.png order=2
    ArmarioMedico p=(24.625,1.25,0) [SpriteRenderer] sprite=Assets/Art/Environment/Props/prop_cabinet.png order=0
      Arte (1) p=(-6.16,-1.23,0) [SpriteRenderer] sprite=Assets/Art/Nivel1_Bunker/Capas/Midground/MG_Casillero_Oxidado.png order=0
    CamillaVolcada p=(15.53,0.28,0) s=(1,0.73846155,1) [SpriteRenderer] sprite=Assets/Art/Environment/Props/prop_stretcher.png order=0
    ChispasCable p=(68.5,3.3,0) [MonoBehaviour]
    CajasSuministros p=(28.5,0.375,0) [SpriteRenderer] sprite=Assets/Art/Environment/Props/prop_crate.png order=0
      Arte p=(14.83,-0.06,0) [SpriteRenderer] sprite=Assets/Art/Nivel1_Bunker/Capas/Playground/PG_Deco_Caja.png order=0
```

#### Sector_1_Criostasis

```text
Sector_1_Criostasis p=(0,0,0)
  Props p=(0,0,0)
    Capsula_Eva p=(10.5,0.03,0) [SpriteRenderer,MonoBehaviour] sprite=Assets/Art/Nivel1_Bunker/Capas/Midground/MG_Capsula_Cerrada.png order=0
      Puerta_Abierta p=(0,0,0) [SpriteRenderer] sprite=Assets/Art/Nivel1_Bunker/Capas/Midground/MG_Capsula_Abierta.png order=1
      Vapor_Suave p=(0.1,0.55,0) [SpriteRenderer] sprite=Assets/Art/Nivel1_Bunker/Capas/FX/FX_VaporDespertar.png order=2
      Luz_Despertar p=(0,0.8,0) [MonoBehaviour]
    TerminalPrincipal p=(3.67,0.66,0) [MonoBehaviour,MonoBehaviour,BoxCollider2D,SpriteRenderer] sprite=Assets/Art/Nivel1_Bunker/Capas/Midground/Kit_de_Búnker_Industrial_Postapocalíptico-removebg-preview.png order=3
    Capsula_Alex p=(6.66,-0.05,0) [SpriteRenderer,MonoBehaviour] sprite=Assets/Art/Nivel1_Bunker/Capas/Midground/MG_Capsula_Cerrada.png order=0
      Puerta_Abierta p=(0,0,0) [SpriteRenderer] sprite=Assets/Art/Nivel1_Bunker/Capas/Midground/MG_Capsula_Abierta.png order=1
      Luz_Despertar p=(0,0.8,0) [MonoBehaviour]
      Vapor_Suave p=(0.1,0.55,0) [SpriteRenderer] sprite=Assets/Art/Nivel1_Bunker/Capas/FX/FX_VaporDespertar.png order=2
  Structure p=(0,0,0)
```

#### Sector_3_PrimerContacto

```text
Sector_3_PrimerContacto p=(0,0,0)
  Decor p=(0,0,0)
  Encounters p=(0,0,0)
    Encuentro1_Ratas p=(98,4,0) [MonoBehaviour,BoxCollider2D]
    Encuentro3_Ratas p=(138,4,0) [MonoBehaviour,BoxCollider2D]
    Encuentro2_Ratas p=(120,4,0) [MonoBehaviour,BoxCollider2D]
  Structure p=(0,0,0)
  Props p=(0,0,0)
    Generador p=(103,1.5,0) s=(1.3333334,1,1) [SpriteRenderer] sprite=Assets/Art/Environment/Props/prop_generator.png order=2
      Arte (1) p=(4.59,-0.18,0) s=(3.0284579,3.3151672,2.3695) [SpriteRenderer] sprite=Assets/Art/Nivel1_Bunker/Capas/Midground/Kit_de_Búnker_Industrial_Postapocalíptico-removebg-preview.png order=2
    CajasMetalicas p=(134.75,0.5,0) s=(1.5,1.3333334,1) [SpriteRenderer] sprite=Assets/Art/Environment/Props/prop_crate.png order=2
      Arte (1) p=(0.89,0.02,0) [SpriteRenderer] sprite=Assets/Art/Nivel1_Bunker/Capas/Playground/PG_Deco_Caja.png order=2
      Arte (3) p=(12.8033,-0.04,0) s=(2.2466,2.2466,2.2466) [SpriteRenderer] sprite=Assets/Art/Nivel1_Bunker/Capas/Midground/Kit_de_Búnker_Industrial_Postapocalíptico-removebg-preview.png order=2
      Arte p=(-1.4221,0.0331,0) s=(2.3915448,2.393463,1.9183) [SpriteRenderer] sprite=Assets/Art/Nivel1_Bunker/Capas/Midground/Kit_de_Búnker_Industrial_Postapocalíptico-removebg-preview.png order=2
      Arte (2) p=(9.31,0.04,0) [SpriteRenderer] sprite=Assets/Art/Nivel1_Bunker/Capas/Playground/PG_Deco_Caja.png order=2
    ChispasCable (2) p=(145.56,3.81,0) [MonoBehaviour]
    ChispasCable p=(129.06,2.88,0) [MonoBehaviour]
    ChispasCable (1) p=(174.36,5.3,0) [MonoBehaviour]
```

### Nivel2_Ciudad.unity

#### Sector_6_Alfa

```text
Sector_6_Alfa p=(0,0,0)
  Boss Effects p=(0,0,0)
    Luz p=(600.4,1.2,0) [MonoBehaviour,MonoBehaviour]
    Luz p=(623.6,1.2,0) [MonoBehaviour,MonoBehaviour]
    Luz p=(612,4,0) [MonoBehaviour,MonoBehaviour]
    S2_PG_50 p=(600.40625,0,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_50.png order=3
    S2_PG_50 p=(623.59375,0,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_50.png order=3
  Boss Arena p=(0,0,0)
    Pilar_Izquierdo p=(597.5,3.5,0) [BoxCollider2D]
    Pilar_Izquierdo_Visual p=(597.5,3.2,0) [SpriteRenderer] sprite=Assets/Art/Placeholders/block_white.png order=-1
    Suelo_Arena p=(0,0,0)
      S2_PG_15 p=(599.53125,-1.8125,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_15.png order=-1
      S2_PG_06 p=(604.875,-1.875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_06.png order=-1
      S2_PG_07 p=(620.6875,-1.875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_07.png order=-1
      S2_PG_02 p=(615.4375,-0.96875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_02.png order=0
      S2_PG_14 p=(618.40625,-1.84375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_14.png order=-1
      S2_PG_07 p=(605.90625,-1.875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_07.png order=-1
      S2_PG_13 p=(602.21875,-1.84375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_13.png order=-1
      S2_PG_15 p=(606.9375,-1.8125,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_15.png order=-1
      S2_PG_04 p=(623.03125,-1.90625,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_04.png order=-1
      S2_PG_06 p=(619.65625,-1.875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_06.png order=-1
      S2_PG_15 p=(621.75,-1.8125,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_15.png order=-1
      S2_PG_04 p=(615.625,-1.90625,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_04.png order=-1
      S2_PG_14 p=(603.625,-1.84375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_14.png order=-1
      S2_PG_11 p=(627.65625,-0.78125,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_11.png order=0
      Colision p=(613,-4,0) [BoxCollider2D]
      S2_PG_13 p=(624.4375,-1.84375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_13.png order=-1
      S2_PG_06 p=(627.0625,-1.875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_06.png order=-1
      S2_PG_14 p=(611.03125,-1.84375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_14.png order=-1
      S2_PG_07 p=(598.5,-1.875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_07.png order=-1
      S2_PG_07 p=(613.3125,-1.875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_07.png order=-1
      S2_PG_13 p=(609.625,-1.84375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_13.png order=-1
      S2_PG_06 p=(612.25,-1.875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_06.png order=-1
      S2_PG_10 p=(624.875,-0.8125,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_10.png order=0
      S2_PG_11 p=(605.46875,-0.78125,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_11.png order=0
      S2_PG_15 p=(614.34375,-1.8125,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_15.png order=-1
      Relleno p=(613,-4.25,0) [SpriteRenderer] sprite=Assets/Art/Placeholders/block_white.png order=-5
      S2_PG_04 p=(608.21875,-1.90625,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_04.png order=-1
      S2_PG_14 p=(625.8125,-1.84375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_14.png order=-1
      S2_PG_01 p=(610.46875,-0.9375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_01.png order=0
      S2_PG_04 p=(600.8125,-1.90625,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_04.png order=-1
      S2_PG_10 p=(600.5,-0.8125,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_10.png order=0
      S2_PG_03 p=(620.15625,-0.9375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_03.png order=0
      S2_PG_13 p=(617.03125,-1.84375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_13.png order=-1
    S1_FG_06 p=(601.5,-0.40625,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S1_FG/S1_FG_06.png order=0
    S3_PG_42 p=(626,0,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S3_PG/S3_PG_42.png order=4
    S3_PG_21 p=(620,0,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S3_PG/S3_PG_21.png order=4
    S1_FG_05 p=(622,-0.40625,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S1_FG/S1_FG_05.png order=0
    Muro_Escombros_Derecho p=(627.75,8,0) [BoxCollider2D]
    S1_FG_02 p=(608,0,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S1_FG/S1_FG_02.png order=2
    S1_PG_37 p=(612,8,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S1_PG/S1_PG_37.png order=3
    S1_FG_04 p=(625.06,-0.31,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S1_FG/S1_FG_04.png order=5
    S3_PG_21 p=(604,0,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S3_PG/S3_PG_21.png order=4
  Cinematics p=(0,0,0)
    Encuentro_Alfa p=(0,0,0) [MonoBehaviour]
  Alfa p=(0,0,0)
    Alfa p=(618,0,0) [MonoBehaviour,MonoBehaviour,BoxCollider2D,Rigidbody2D]
      Visual p=(0,0,0) [SpriteRenderer,95] sprite=Assets/Art/Nivel2_Ciudad/Enemigos/Mimic/Idle_closed.png order=-2
```

#### Sector_3_Distrito_destruido

```text
Sector_3_Distrito_destruido p=(0,0,0)
  Collapse Systems p=(0,0,0)
    Plataforma_Debil_2 p=(253.3,0.5,0) [MonoBehaviour,MonoBehaviour,251,BoxCollider2D]
      Visual p=(0.012496948,-0.5625,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S3_PG/S3_PG_35.png order=2
        Grietas p=(-0.012496948,0.4125,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/FX/FX_Grietas.png order=20
    Residuo_Socavon_Distrito p=(251,-2.58,0) [MonoBehaviour]
      Vapor_Visible_Desde_Borde p=(0,0.3,0) [199,ParticleSystem]
      Liquido_Organico p=(0,-0.27,0) s=(1,0.72,1) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/FX/FX_Residuo_312_Ambar.png order=1
      Burbuja_2 p=(0,0,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/FX/FX_Burbuja_Quimica.png order=2
      Burbuja_3 p=(0,0,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/FX/FX_Burbuja_Quimica.png order=2
      Burbuja_4 p=(0,0,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/FX/FX_Burbuja_Quimica.png order=2
      Burbuja_7 p=(0,0,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/FX/FX_Burbuja_Quimica.png order=2
      Mancha_Borde_Derecho p=(5.450012,2.62,0) s=(1.3,0.24,1) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/FX/FX_Residuo_32_Ambar.png order=2
      Burbuja_1 p=(0,0,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/FX/FX_Burbuja_Quimica.png order=2
      Burbuja_6 p=(0,0,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/FX/FX_Burbuja_Quimica.png order=2
      Burbuja_5 p=(0,0,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/FX/FX_Burbuja_Quimica.png order=2
      Mancha_Borde_Izquierdo p=(-5.449997,2.62,0) s=(1.3,0.24,1) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/FX/FX_Residuo_32_Ambar.png order=2
      Resplandor_2D p=(0,0,0) [MonoBehaviour]
    Plataforma_Debil_Ascenso_1 p=(289.2,3.6,0) [MonoBehaviour,MonoBehaviour,251,BoxCollider2D]
      Visual p=(-0.012512207,-0.8187499,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S3_PG/S3_PG_31.png order=2
        Grietas p=(0.012512207,0.66875005,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/FX/FX_Grietas.png order=20
    Columna_Derrumbe_Proximidad p=(237.2,0,0) [MonoBehaviour,MonoBehaviour]
      Columna p=(-0.012496948,0,0) [MonoBehaviour,Rigidbody2D,BoxCollider2D,SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S3_PG/S3_PG_25.png order=3
        Grietas p=(0.012496948,2.6,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/FX/FX_Grietas.png order=20
    Plataforma_Debil_1 p=(247.8,0.3,0) [MonoBehaviour,MonoBehaviour,251,BoxCollider2D]
      Visual p=(0.012496948,-0.55,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S3_PG/S3_PG_35.png order=2
        Grietas p=(-0.012496948,0.4,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/FX/FX_Grietas.png order=20
    Plataforma_Debil_Ascenso_2 p=(293.4,8.6,0) [MonoBehaviour,MonoBehaviour,251,BoxCollider2D]
      Visual p=(0.0062561035,-0.8187504,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S3_PG/S3_PG_31.png order=2
        Grietas p=(-0.0062561035,0.6687498,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/FX/FX_Grietas.png order=20
  Platforms p=(0,0,0)
    Rampa_Tramo_1 p=(313.8,12.15,0) [BoxCollider2D]
    S3_PG_32 p=(285,1.03125,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S3_PG/S3_PG_32.png order=1
      Superficie p=(0,0.81875,0) [251,BoxCollider2D]
    S3_PG_14 p=(318.59,9.78,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S3_PG/S3_PG_14.png order=1
    Rampa_Tramo_5 p=(330,5.75,0) [BoxCollider2D]
    Rampa_Tramo_6 p=(334,4.15,0) [BoxCollider2D]
    S3_PG_14 p=(330,4.40625,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S3_PG/S3_PG_14.png order=1
    S3_PG_14 p=(338,1.1875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S3_PG/S3_PG_14.png order=1
    Rampa_Tramo_2 p=(318,10.55,0) [BoxCollider2D]
    S3_PG_38 p=(292.90625,11.78125,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S3_PG/S3_PG_38.png order=1
      Superficie p=(-0.0062561035,0.46875,0) [251,BoxCollider2D]
    S3_PG_37 p=(297.1875,6.1875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S3_PG/S3_PG_37.png order=1
      Superficie p=(0.012512207,0.6624999,0) [251,BoxCollider2D]
    S3_PG_14 p=(314.47,12.25,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S3_PG/S3_PG_14.png order=1
    S3_PG_16 p=(334,3.15625,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S3_PG/S3_PG_16.png order=1
    S3_PG_16 p=(316.68,11.16,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S3_PG/S3_PG_16.png order=1
    S3_PG_31 p=(293.59375,4.34375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S3_PG/S3_PG_31.png order=1
      Superficie p=(0.0062561035,0.90625,0) [251,BoxCollider2D]
    S3_PG_33 p=(250.59375,0.15625,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S3_PG/S3_PG_33.png order=1
      Superficie p=(0.0062561035,0.59375,0) [BoxCollider2D]
    S3_PG_32 p=(289.59375,9.625,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S3_PG/S3_PG_32.png order=1
      Superficie p=(0.0062561035,0.82500076,0) [251,BoxCollider2D]
    S3_PG_16 p=(320.95,8.56,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S3_PG/S3_PG_16.png order=1
    Rampa_Tramo_3 p=(322,8.95,0) [BoxCollider2D]
    Rampa_Tramo_4 p=(326,7.35,0) [BoxCollider2D]
    Rampa_Tramo_7 p=(338,2.55,0) [BoxCollider2D]
  Enemies p=(0,0,0)
    S3_Encuentro_Bat p=(219.5,8,0) [MonoBehaviour,BoxCollider2D]
    S3_Encuentro_Slim1 p=(189.5,8,0) [MonoBehaviour,BoxCollider2D]
    S3_Encuentro_Slim2y3 p=(207,8,0) [MonoBehaviour,BoxCollider2D]
  Edificio_Derrumbado p=(0,0,0)
    S3_PG_05 p=(296.5,9.59375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S3_PG/S3_PG_05.png order=-4
    S3_PG_43 p=(259.5,0,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S3_PG/S3_PG_43.png order=-3
    Losa_Pasillo_10 p=(277.90625,2.92375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S3_PG/S3_PG_31.png order=1
    S3_PG_13 p=(286,12.1875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S3_PG/S3_PG_13.png order=-4
    S3_PG_28 p=(309,14,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S3_PG/S3_PG_28.png order=-1
    Sotano p=(268,-1.55,0) [SpriteRenderer] sprite=Assets/Art/Placeholders/block_white.png order=-4
    S3_PG_30 p=(266.5,13.21875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S3_PG/S3_PG_30.png order=1
    Losa_Pasillo_2 p=(260.3125,2.92375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S3_PG/S3_PG_31.png order=1
    Escombros_Umbral p=(258.1875,-0.84375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S3_PG/S3_PG_40.png order=8
    Losa_Pasillo_11 p=(280.09375,3.36125,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S3_PG/S3_PG_38.png order=1
    Suelo_Sotano p=(268,-6.3,0) [BoxCollider2D]
    Losa_Pasillo_3 p=(262.5,3.36125,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S3_PG/S3_PG_38.png order=1
    Fondo_Edificio_Derrumbado p=(284,7,0) s=(1.3406998,1.0055249,1) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Capas/BG_Edificio_Derrumbado.png order=7
    S3_PG_30 p=(275.5,13.21875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S3_PG/S3_PG_30.png order=1
    S3_PG_30 p=(263.5,13.21875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S3_PG/S3_PG_30.png order=1
    Losa_Pasillo_6 p=(269.09375,2.92375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S3_PG/S3_PG_31.png order=1
    S3_PG_43 p=(278,0,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S3_PG/S3_PG_43.png order=-3
    S3_PG_31 p=(270.25,-1.03125,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S3_PG/S3_PG_31.png order=1
    Suelo_Pasillo_1 p=(267.75,-0.25,0) [BoxCollider2D]
    S3_PG_30 p=(281.5,13.21875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S3_PG/S3_PG_30.png order=1
    S3_PG_30 p=(311.5,13.21875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S3_PG/S3_PG_30.png order=1
    Interior p=(284,7,0) [SpriteRenderer] sprite=Assets/Art/Placeholders/block_white.png order=6
    S3_PG_30 p=(257.5,13.21875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S3_PG/S3_PG_30.png order=1
    Techo_Pasillo p=(269,3.6,0) [BoxCollider2D]
    Bloque_Derecho p=(306,6.7,0) [BoxCollider2D]
    S3_PG_03 p=(284.5,4.1875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S3_PG/S3_PG_03.png order=-4
    Luz p=(270,2.4,0) [MonoBehaviour]
    S3_PG_30 p=(308.5,13.21875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S3_PG/S3_PG_30.png order=1
    Losa_Pasillo_9 p=(275.6875,3.17375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S3_PG/S3_PG_37.png order=1
    S3_PG_23 p=(256.3125,3.1875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S3_PG/S3_PG_23.png order=4
    S3_PG_30 p=(302.5,13.21875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S3_PG/S3_PG_30.png order=1
    S3_PG_30 p=(269.5,13.21875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S3_PG/S3_PG_30.png order=1
    Losa_Pasillo_7 p=(271.3125,3.36125,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S3_PG/S3_PG_38.png order=1
    S3_PG_31 p=(265.25,-1.03125,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S3_PG/S3_PG_31.png order=1
    S3_PG_30 p=(305.5,13.21875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S3_PG/S3_PG_30.png order=1
    Muro_Izquierdo_Hueco p=(281.5,9,0) [BoxCollider2D]
    Suelo_Pasillo_2 p=(0,0,0)
      S2_PG_14 p=(294.40625,-1.84375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_14.png order=-1
      S2_PG_06 p=(280.875,-1.875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_06.png order=-1
      S2_PG_01 p=(286.46875,-0.9375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_01.png order=0
      S2_PG_02 p=(291.4375,-0.96875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_02.png order=0
      S2_PG_13 p=(285.625,-1.84375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_13.png order=-1
      S2_PG_03 p=(296.15625,-0.9375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_03.png order=0
      Colision p=(287,-4,0) [BoxCollider2D]
      S2_PG_04 p=(299.03125,-1.90625,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_04.png order=-1
      S2_PG_14 p=(287.03125,-1.84375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_14.png order=-1
      S2_PG_06 p=(288.25,-1.875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_06.png order=-1
      S2_PG_07 p=(289.3125,-1.875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_07.png order=-1
      S2_PG_14 p=(279.625,-1.84375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_14.png order=-1
      S2_PG_06 p=(295.65625,-1.875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_06.png order=-1
      S2_PG_13 p=(293.03125,-1.84375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_13.png order=-1
      S2_PG_15 p=(282.9375,-1.8125,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_15.png order=-1
      S2_PG_07 p=(281.90625,-1.875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_07.png order=-1
      S2_PG_04 p=(291.625,-1.90625,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_04.png order=-1
      S2_PG_15 p=(297.75,-1.8125,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_15.png order=-1
      S2_PG_11 p=(281.46875,-0.78125,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_11.png order=0
      S2_PG_04 p=(284.21875,-1.90625,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_04.png order=-1
      S2_PG_10 p=(276.5,-0.8125,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_10.png order=0
      S2_PG_15 p=(275.53125,-1.8125,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_15.png order=-1
      S2_PG_15 p=(290.34375,-1.8125,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_15.png order=-1
      S2_PG_10 p=(299.1875,-0.8125,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_10.png order=0
      S2_PG_07 p=(274.5,-1.875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_07.png order=-1
      S2_PG_13 p=(278.21875,-1.84375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_13.png order=-1
      S2_PG_04 p=(276.8125,-1.90625,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_04.png order=-1
      S2_PG_07 p=(296.6875,-1.875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_07.png order=-1
      Relleno p=(287,-4.25,0) [SpriteRenderer] sprite=Assets/Art/Placeholders/block_white.png order=-5
    S3_PG_30 p=(260.5,13.21875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S3_PG/S3_PG_30.png order=1
    Fachada_Sobre_Entrada p=(256.5,8.6,0) [BoxCollider2D]
    Losa_Pasillo_8 p=(273.5,3.1425,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S3_PG/S3_PG_33.png order=1
    S3_PG_30 p=(278.5,13.21875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S3_PG/S3_PG_30.png order=1
    Apoyo_Fachada p=(256.84375,0,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S3_PG/S3_PG_43.png order=8
    S3_PG_38 p=(282.3125,3.375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S3_PG/S3_PG_38.png order=1
    Azotea p=(304,13.7,0) [BoxCollider2D]
    Losa_Pasillo_4 p=(264.6875,3.1425,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S3_PG/S3_PG_33.png order=1
    S3_PG_30 p=(284.5,13.21875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S3_PG/S3_PG_30.png order=1
    Techo_Izquierdo p=(272.25,13.7,0) [BoxCollider2D]
    S3_PG_30 p=(272.5,13.21875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S3_PG/S3_PG_30.png order=1
    Losa_Pasillo_1 p=(258.09375,3.17375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S3_PG/S3_PG_37.png order=1
    Luz p=(293,13.5,0) [MonoBehaviour]
    S3_PG_31 p=(267.75,-1.03125,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S3_PG/S3_PG_31.png order=1
    S3_PG_30 p=(299.5,13.21875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S3_PG/S3_PG_30.png order=1
    Losa_Pasillo_5 p=(266.90625,3.17375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S3_PG/S3_PG_37.png order=1
    Viga_Cooperativa p=(268,0,0) [MonoBehaviour,MonoBehaviour]
      Viga_Puesto_Derecho p=(3.2000122,1,0) [MonoBehaviour,BoxCollider2D]
        Aviso p=(0,1.4,0) [SpriteRenderer] sprite=Assets/Art/Placeholders/block_white.png order=0
      Viga p=(0,0.6,0) [BoxCollider2D,Rigidbody2D]
        Visual p=(0,0.08,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S1_PG/S1_PG_14.png order=5
          Cadena p=(1.1,2.6,0) [SpriteRenderer] sprite=Assets/Art/Nivel1_Bunker/Capas/Ascensor/PG_Cadena_Vertical.png order=0
          Grietas p=(0,0.57,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/FX/FX_Grietas.png order=20
          Cadena p=(-1.1,2.6,0) [SpriteRenderer] sprite=Assets/Art/Nivel1_Bunker/Capas/Ascensor/PG_Cadena_Vertical.png order=0
      Viga_Puesto_Izquierdo p=(-3.2000122,1,0) [MonoBehaviour,BoxCollider2D]
        Aviso p=(0,1.4,0) [SpriteRenderer] sprite=Assets/Art/Placeholders/block_white.png order=0
      BarraProgresoCompartida p=(0,2.8500001,0) [MonoBehaviour]
        Relleno p=(0,0,0) [SpriteRenderer] sprite=Assets/Art/Placeholders/block_white.png order=1
        Fondo p=(0,0,0) [SpriteRenderer] sprite=Assets/Art/Placeholders/block_white.png order=0
  Environment p=(0,0,0)
    S1_FG_04 p=(232,-0.5,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S1_FG/S1_FG_04.png order=0
    S3_PG_19 p=(228.5,0,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S3_PG/S3_PG_19.png order=3
    S3_PG_52 p=(342.59375,0,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S3_PG/S3_PG_52.png order=3
    S3_PG_47 p=(208,0,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S3_PG/S3_PG_47.png order=-1
    Socavon_Fondo p=(0,0,0)
      S2_PG_06 p=(251.9375,-4.875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_06.png order=-1
      S2_PG_04 p=(255.28125,-4.90625,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_04.png order=-1
      Colision p=(251,-5.5,0) [BoxCollider2D]
      S2_PG_11 p=(248.5,-3.78125,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_11.png order=0
      S2_PG_01 p=(253.5,-3.9375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_01.png order=0
      S2_PG_14 p=(250.6875,-4.84375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_14.png order=-1
      S2_PG_04 p=(247.875,-4.90625,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_04.png order=-1
      S2_PG_15 p=(246.59375,-4.8125,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_15.png order=-1
      S2_PG_07 p=(252.96875,-4.875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_07.png order=-1
      S2_PG_15 p=(254,-4.8125,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_15.png order=-1
      Relleno p=(251,-5.75,0) [SpriteRenderer] sprite=Assets/Art/Placeholders/block_white.png order=-5
      S2_PG_13 p=(249.28125,-4.84375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_13.png order=-1
    S3_PG_21 p=(338,0,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S3_PG/S3_PG_21.png order=-3
    S3_PG_18 p=(242.3125,0,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S3_PG/S3_PG_18.png order=3
    S3_PG_19 p=(186,0,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S3_PG/S3_PG_19.png order=2
    Suelo_Entrada_Edificio p=(0,0,0)
      Colision p=(259,-4,0) [BoxCollider2D]
      S2_PG_02 p=(258.5,-0.96875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_02.png order=0
      S2_PG_06 p=(257.9375,-1.875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_06.png order=-1
      S2_PG_15 p=(260.03125,-1.8125,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_15.png order=-1
      S2_PG_14 p=(256.6875,-1.84375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_14.png order=-1
      S2_PG_07 p=(259,-1.875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_07.png order=-1
      S2_PG_04 p=(261.3125,-1.90625,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_04.png order=-1
      S2_PG_03 p=(261.46875,-0.9375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_03.png order=0
      Relleno p=(259,-4.25,0) [SpriteRenderer] sprite=Assets/Art/Placeholders/block_white.png order=-5
    S3_PG_62 p=(345.5,4.09375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S3_PG/S3_PG_62.png order=3
    Losas_Construccion p=(0,0,0)
      S3_PG_40 p=(344.5,3.46875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S3_PG/S3_PG_40.png order=0
      S3_PG_33 p=(349.15625,3.625,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S3_PG/S3_PG_33.png order=0
      S3_PG_40 p=(351.375,3.46875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S3_PG/S3_PG_40.png order=0
      S3_PG_31 p=(347.15625,3.40625,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S3_PG/S3_PG_31.png order=0
    Calle_Bajo_Rampa p=(0,0,0)
      S2_PG_11 p=(328.90625,-0.78125,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_11.png order=0
      S2_PG_01 p=(355.875,-0.9375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_01.png order=0
      S2_PG_15 p=(323.4375,-1.8125,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_15.png order=-1
      S2_PG_15 p=(330.84375,-1.8125,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_15.png order=-1
      S2_PG_14 p=(349.71875,-1.84375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_14.png order=-1
      S2_PG_14 p=(327.5,-1.84375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_14.png order=-1
      S2_PG_06 p=(343.5625,-1.875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_06.png order=-1
      S2_PG_07 p=(322.375,-1.875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_07.png order=-1
      S2_PG_06 p=(313.9375,-1.875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_06.png order=-1
      S2_PG_04 p=(354.3125,-1.90625,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_04.png order=-1
      S2_PG_14 p=(334.90625,-1.84375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_14.png order=-1
      S2_PG_04 p=(324.71875,-1.90625,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_04.png order=-1
      S2_PG_03 p=(343.5625,-0.9375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_03.png order=0
      S2_PG_04 p=(317.3125,-1.90625,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_04.png order=-1
      S2_PG_14 p=(320.09375,-1.84375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_14.png order=-1
      S2_PG_01 p=(333.90625,-0.9375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_01.png order=0
      S2_PG_07 p=(329.78125,-1.875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_07.png order=-1
      S2_PG_15 p=(338.21875,-1.8125,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_15.png order=-1
      S2_PG_07 p=(315,-1.875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_07.png order=-1
      S2_PG_13 p=(340.9375,-1.84375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_13.png order=-1
      S2_PG_10 p=(323.90625,-0.8125,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_10.png order=0
      S2_PG_14 p=(342.3125,-1.84375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_14.png order=-1
      S2_PG_15 p=(316.03125,-1.8125,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_15.png order=-1
      S2_PG_07 p=(352,-1.875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_07.png order=-1
      S2_PG_04 p=(339.5,-1.90625,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_04.png order=-1
      S2_PG_03 p=(319.21875,-0.9375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_03.png order=0
      S2_PG_13 p=(348.34375,-1.84375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_13.png order=-1
      S2_PG_04 p=(332.09375,-1.90625,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_04.png order=-1
      S2_PG_15 p=(353.03125,-1.8125,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_15.png order=-1
      S2_PG_13 p=(326.125,-1.84375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_13.png order=-1
      Relleno p=(334,-4.25,0) [SpriteRenderer] sprite=Assets/Art/Placeholders/block_white.png order=-5
      S2_PG_06 p=(350.96875,-1.875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_06.png order=-1
      S2_PG_02 p=(338.875,-0.96875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_02.png order=0
      S2_PG_11 p=(353.28125,-0.78125,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_11.png order=0
      S2_PG_10 p=(348.28125,-0.8125,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_10.png order=0
      S2_PG_06 p=(321.34375,-1.875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_06.png order=-1
      S2_PG_07 p=(344.59375,-1.875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_07.png order=-1
      S2_PG_15 p=(345.625,-1.8125,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_15.png order=-1
      Colision p=(334,-4,0) [BoxCollider2D]
      S2_PG_13 p=(333.53125,-1.84375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_13.png order=-1
      S2_PG_06 p=(336.15625,-1.875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_06.png order=-1
      S2_PG_06 p=(328.75,-1.875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_06.png order=-1
      S2_PG_02 p=(314.5,-0.96875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_02.png order=0
      S2_PG_04 p=(346.90625,-1.90625,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_04.png order=-1
      S2_PG_07 p=(337.1875,-1.875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_07.png order=-1
      S2_PG_14 p=(312.6875,-1.84375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_14.png order=-1
      S2_PG_13 p=(318.71875,-1.84375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_13.png order=-1
    S3_PG_21 p=(330,0,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S3_PG/S3_PG_21.png order=-3
    S3_PG_42 p=(221.5,0,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S3_PG/S3_PG_42.png order=-2
    S3_PG_41 p=(184.5,0,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S3_PG/S3_PG_41.png order=2
    S3_PG_44 p=(214,0,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S3_PG/S3_PG_44.png order=2
    S2_PG_50 p=(244.5,0,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_50.png order=3
    S3_PG_21 p=(322,0,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S3_PG/S3_PG_21.png order=-3
    Luz p=(205.6,1.2,0) [MonoBehaviour,MonoBehaviour]
    S2_PG_50 p=(205.59375,0,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_50.png order=3
    Suelo_Distrito p=(0,0,0)
      S2_PG_15 p=(192.0625,-1.8125,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_15.png order=-1
      S2_PG_01 p=(198.9375,-0.9375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_01.png order=0
      S2_PG_13 p=(239.1875,-1.84375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_13.png order=-1
      S2_PG_13 p=(224.375,-1.84375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_13.png order=-1
      S2_PG_14 p=(196.15625,-1.84375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_14.png order=-1
      Relleno p=(214,-4.25,0) [SpriteRenderer] sprite=Assets/Art/Placeholders/block_white.png order=-5
      S2_PG_14 p=(218.375,-1.84375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_14.png order=-1
      S2_PG_04 p=(208.15625,-1.90625,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_04.png order=-1
      S2_PG_07 p=(205.84375,-1.875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_07.png order=-1
      S2_PG_10 p=(188.96875,-0.8125,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_10.png order=0
      S2_PG_13 p=(209.5625,-1.84375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_13.png order=-1
      S2_PG_07 p=(198.4375,-1.875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_07.png order=-1
      S2_PG_06 p=(212.21875,-1.875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_06.png order=-1
      S2_PG_14 p=(210.96875,-1.84375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_14.png order=-1
      S2_PG_01 p=(223.3125,-0.9375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_01.png order=0
      S2_PG_06 p=(190,-1.875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_06.png order=-1
      S2_PG_03 p=(208.625,-0.9375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_03.png order=0
      S2_PG_02 p=(228.25,-0.96875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_02.png order=0
      S2_PG_15 p=(206.875,-1.8125,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_15.png order=-1
      S2_PG_14 p=(203.5625,-1.84375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_14.png order=-1
      S2_PG_14 p=(240.5625,-1.84375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_14.png order=-1
      S2_PG_13 p=(216.96875,-1.84375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_13.png order=-1
      S2_PG_03 p=(232.96875,-0.9375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_03.png order=0
      S2_PG_07 p=(220.65625,-1.875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_07.png order=-1
      S2_PG_01 p=(245.59375,-0.9375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_01.png order=0
      S2_PG_15 p=(221.6875,-1.8125,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_15.png order=-1
      S2_PG_04 p=(193.34375,-1.90625,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_04.png order=-1
      S2_PG_06 p=(204.8125,-1.875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_06.png order=-1
      S2_PG_11 p=(193.9375,-0.78125,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_11.png order=0
      S2_PG_02 p=(203.90625,-0.96875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_02.png order=0
      S2_PG_03 p=(184.25,-0.9375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_03.png order=0
      S2_PG_11 p=(242.6875,-0.78125,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_11.png order=0
      S2_PG_06 p=(219.59375,-1.875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_06.png order=-1
      S2_PG_15 p=(199.46875,-1.8125,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_15.png order=-1
      Colision p=(214,-4,0) [BoxCollider2D]
      S2_PG_10 p=(213.3125,-0.8125,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_10.png order=0
      S2_PG_07 p=(235.4375,-1.875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_07.png order=-1
      S2_PG_04 p=(185.9375,-1.90625,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_04.png order=-1
      S2_PG_04 p=(245.15625,-1.90625,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_04.png order=-1
      S2_PG_06 p=(241.8125,-1.875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_06.png order=-1
      S2_PG_07 p=(191.03125,-1.875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_07.png order=-1
      S2_PG_06 p=(234.40625,-1.875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_06.png order=-1
      S2_PG_13 p=(231.78125,-1.84375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_13.png order=-1
      S2_PG_15 p=(229.09375,-1.8125,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_15.png order=-1
      S2_PG_14 p=(225.75,-1.84375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_14.png order=-1
      S2_PG_07 p=(228.0625,-1.875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_07.png order=-1
      S2_PG_15 p=(243.875,-1.8125,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_15.png order=-1
      S2_PG_07 p=(183.625,-1.875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_07.png order=-1
      S2_PG_11 p=(218.3125,-0.78125,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_11.png order=0
      S2_PG_15 p=(184.65625,-1.8125,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_15.png order=-1
      S2_PG_04 p=(215.5625,-1.90625,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_04.png order=-1
      S2_PG_06 p=(227,-1.875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_06.png order=-1
      S2_PG_07 p=(213.25,-1.875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_07.png order=-1
      S2_PG_07 p=(242.84375,-1.875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_07.png order=-1
      S2_PG_14 p=(233.15625,-1.84375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_14.png order=-1
      S2_PG_13 p=(202.15625,-1.84375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_13.png order=-1
      S2_PG_04 p=(230.375,-1.90625,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_04.png order=-1
      S2_PG_13 p=(187.375,-1.84375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_13.png order=-1
      S2_PG_04 p=(200.75,-1.90625,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_04.png order=-1
      S2_PG_06 p=(182.59375,-1.875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_06.png order=-1
      S2_PG_04 p=(222.96875,-1.90625,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_04.png order=-1
      S2_PG_14 p=(188.75,-1.84375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_14.png order=-1
      S2_PG_06 p=(197.40625,-1.875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_06.png order=-1
      S2_PG_15 p=(236.5,-1.8125,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_15.png order=-1
      S2_PG_15 p=(214.28125,-1.8125,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_15.png order=-1
      S2_PG_04 p=(237.75,-1.90625,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_04.png order=-1
      S2_PG_10 p=(237.6875,-0.8125,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_10.png order=0
      S2_PG_13 p=(194.75,-1.84375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_13.png order=-1
    Luz p=(244.5,1.2,0) [MonoBehaviour,MonoBehaviour]
    S3_PG_23 p=(191,0,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S3_PG/S3_PG_23.png order=4
    S3_PG_21 p=(314,0,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S3_PG/S3_PG_21.png order=-3
    S3_PG_52 p=(353.40625,0,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S3_PG/S3_PG_52.png order=3
    S3_PG_42 p=(348,3.6875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S3_PG/S3_PG_42.png order=2
    Construccion_Derrumbada_Visual p=(348,3.7,0) [SpriteRenderer] sprite=Assets/Art/Placeholders/block_white.png order=-1
    S3_PG_30 p=(227,5.4375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S3_PG/S3_PG_30.png order=-1
    Construccion_Derrumbada p=(348,3.7,0) [BoxCollider2D]
  Interactions p=(0,0,0)
  Obstacles p=(0,0,0)
    S1_FG_01 p=(194.5,0,0) [BoxCollider2D,SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S1_FG/S1_FG_01.png order=2
    S3_PG_69 p=(352,0,0) [BoxCollider2D,SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S3_PG/S3_PG_69.png order=2
    S3_PG_57 p=(262.90625,-2.59375,0) [BoxCollider2D,SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S3_PG/S3_PG_57.png order=2
    S3_PG_57 p=(273.09375,-2.59375,0) [BoxCollider2D,SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S3_PG/S3_PG_57.png order=2
    S3_PG_60 p=(255.5625,-3,0) [BoxCollider2D,SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S3_PG/S3_PG_60.png order=2
    S3_PG_41 p=(268,-2.59375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S3_PG/S3_PG_41.png order=1
    S3_PG_41 p=(346.1875,0,0) [BoxCollider2D,SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S3_PG/S3_PG_41.png order=2
    S3_PG_57 p=(254.90625,-3,0) [BoxCollider2D,SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S3_PG/S3_PG_57.png order=2
    S2_PG_39 p=(203.5,0,0) [BoxCollider2D,SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_39.png order=2
    Escombros_Ocultan_Slim p=(211.5,-0.09375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S3_PG/S3_PG_46.png order=1
    S3_PG_57 p=(349.8125,0,0) [BoxCollider2D,SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S3_PG/S3_PG_57.png order=2
```

#### Sector_1_La_superficie

```text
Sector_1_La_superficie p=(0,0,0)
  Cinematica_Superficie p=(0,0,0) [MonoBehaviour,MonoBehaviour]
  Platforms p=(0,0,0)
    S3_PG_11 p=(66.3125,0,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S3_PG/S3_PG_11.png order=-2
    S1_PG_39 p=(70.87,1.94,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S1_PG/S1_PG_39.png order=1
    S1_PG_37 p=(66.48,2.04,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S1_PG/S1_PG_37.png order=1
    S3_PG_11 p=(73.40625,0,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S3_PG/S3_PG_11.png order=-2
    Plataforma_Elevada p=(69.5,3.0500002,0) [BoxCollider2D]
    S1_PG_38 p=(74.39,2.04,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S1_PG/S1_PG_38.png order=1
  Hazards p=(0,0,0)
    Residuo_Hueco2 p=(47.5,-1.58,0) [MonoBehaviour]
      Burbuja_6 p=(0,0,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/FX/FX_Burbuja_Quimica.png order=2
      Burbuja_2 p=(0,0,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/FX/FX_Burbuja_Quimica.png order=2
      Liquido_Organico p=(0,-0.27,0) s=(1,0.72,1) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/FX/FX_Residuo_88_Verde.png order=1
      Burbuja_3 p=(0,0,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/FX/FX_Burbuja_Quimica.png order=2
      Burbuja_5 p=(0,0,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/FX/FX_Burbuja_Quimica.png order=2
      Mancha_Borde_Izquierdo p=(-1.9500008,1.62,0) s=(1.3,0.24,1) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/FX/FX_Residuo_32_Verde.png order=2
      Resplandor_2D p=(0,0,0) [MonoBehaviour]
      Burbuja_7 p=(0,0,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/FX/FX_Burbuja_Quimica.png order=2
      Burbuja_1 p=(0,0,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/FX/FX_Burbuja_Quimica.png order=2
      Mancha_Borde_Derecho p=(1.9500008,1.62,0) s=(1.3,0.24,1) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/FX/FX_Residuo_32_Verde.png order=2
      Burbuja_4 p=(0,0,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/FX/FX_Burbuja_Quimica.png order=2
  Environment p=(0,0,0)
    S1_FG_09 p=(29.3125,0,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S1_FG/S1_FG_09.png order=-3
    S1_FG_07 p=(62,-0.59375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S1_FG/S1_FG_07.png order=0
    Luz p=(53.8,1.2,0) [MonoBehaviour,MonoBehaviour]
    Muro_Inicio p=(-2,4,0) [BoxCollider2D]
    Hueco1_Fondo p=(0,0,0)
      S2_PG_07 p=(35.625,-3.46875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_07.png order=-1
      Relleno p=(35.5,-5.05,0) [SpriteRenderer] sprite=Assets/Art/Placeholders/block_white.png order=-5
      Colision p=(35.5,-4.8,0) [BoxCollider2D]
      S2_PG_06 p=(34.59375,-3.46875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_06.png order=-1
      S2_PG_03 p=(35.5,-2.53125,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_03.png order=0
    S1_FG_17 p=(33,0,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S1_FG/S1_FG_17.png order=3
    S1_FG_31 p=(14.5,-0.5,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S1_FG/S1_FG_31.png order=0
    S3_PG_23 p=(-4.59375,4.40625,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S3_PG/S3_PG_23.png order=6
    Suelo_C p=(0,0,0)
      S2_PG_07 p=(78.15625,-1.875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_07.png order=-1
      S2_PG_13 p=(74.5,-1.84375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_13.png order=-1
      S2_PG_07 p=(70.78125,-1.875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_07.png order=-1
      S2_PG_03 p=(66.1875,-0.9375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_03.png order=0
      S2_PG_02 p=(61.46875,-0.96875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_02.png order=0
      S2_PG_10 p=(70.90625,-0.8125,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_10.png order=0
      S2_PG_07 p=(55.96875,-1.875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_07.png order=-1
      S2_PG_13 p=(67.09375,-1.84375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_13.png order=-1
      S2_PG_01 p=(56.5,-0.9375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_01.png order=0
      S2_PG_14 p=(53.6875,-1.84375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_14.png order=-1
      S2_PG_15 p=(64.40625,-1.8125,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_15.png order=-1
      Colision p=(64.5,-4,0) [BoxCollider2D]
      S2_PG_06 p=(62.34375,-1.875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_06.png order=-1
      S2_PG_11 p=(75.875,-0.78125,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_11.png order=0
      S2_PG_15 p=(57,-1.8125,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_15.png order=-1
      S2_PG_04 p=(73.09375,-1.90625,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_04.png order=-1
      S2_PG_04 p=(65.6875,-1.90625,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_04.png order=-1
      S2_PG_11 p=(51.5,-0.78125,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_11.png order=0
      S2_PG_14 p=(68.5,-1.84375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_14.png order=-1
      S2_PG_14 p=(75.875,-1.84375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_14.png order=-1
      S2_PG_01 p=(79.1875,-0.9375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_01.png order=0
      S2_PG_07 p=(63.375,-1.875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_07.png order=-1
      S2_PG_14 p=(61.09375,-1.84375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_14.png order=-1
      S2_PG_13 p=(59.6875,-1.84375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_13.png order=-1
      S2_PG_13 p=(52.28125,-1.84375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_13.png order=-1
      Relleno p=(64.5,-4.25,0) [SpriteRenderer] sprite=Assets/Art/Placeholders/block_white.png order=-5
      S2_PG_15 p=(71.8125,-1.8125,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_15.png order=-1
      S2_PG_15 p=(79.21875,-1.8125,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_15.png order=-1
      S2_PG_06 p=(77.125,-1.875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_06.png order=-1
      S2_PG_04 p=(50.875,-1.90625,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_04.png order=-1
      S2_PG_15 p=(49.59375,-1.8125,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_15.png order=-1
      S2_PG_06 p=(54.9375,-1.875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_06.png order=-1
      S2_PG_06 p=(69.71875,-1.875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_06.png order=-1
      S2_PG_04 p=(58.28125,-1.90625,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_04.png order=-1
    Suelo_B p=(0,0,0)
      S2_PG_14 p=(45.09375,-1.84375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_14.png order=-1
      S2_PG_15 p=(41.03125,-1.8125,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_15.png order=-1
      S2_PG_02 p=(39.5,-0.96875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_02.png order=0
      Relleno p=(41.5,-4.25,0) [SpriteRenderer] sprite=Assets/Art/Placeholders/block_white.png order=-5
      S2_PG_14 p=(37.6875,-1.84375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_14.png order=-1
      S2_PG_04 p=(42.3125,-1.90625,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_04.png order=-1
      S2_PG_13 p=(43.71875,-1.84375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_13.png order=-1
      S2_PG_03 p=(43.96875,-0.9375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_03.png order=0
      Colision p=(41.5,-4,0) [BoxCollider2D]
      S2_PG_07 p=(40,-1.875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_07.png order=-1
      S2_PG_06 p=(38.9375,-1.875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_06.png order=-1
    Suelo_A p=(0,0,0)
      S2_PG_07 p=(26.625,-1.875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_07.png order=-1
      S2_PG_04 p=(21.53125,-1.90625,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_04.png order=-1
      S2_PG_01 p=(2.5,-0.9375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_01.png order=0
      S2_PG_14 p=(16.9375,-1.84375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_14.png order=-1
      S2_PG_04 p=(28.9375,-1.90625,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_04.png order=-1
      S2_PG_13 p=(15.53125,-1.84375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_13.png order=-1
      S2_PG_04 p=(6.71875,-1.90625,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_04.png order=-1
      S2_PG_02 p=(7.46875,-0.96875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_02.png order=0
      S2_PG_06 p=(25.59375,-1.875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_06.png order=-1
      S2_PG_03 p=(12.15625,-0.9375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_03.png order=0
      S2_PG_13 p=(0.75,-1.84375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_13.png order=-1
      S2_PG_13 p=(8.125,-1.84375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_13.png order=-1
      S2_PG_06 p=(3.375,-1.875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_06.png order=-1
      S2_PG_06 p=(32.96875,-1.875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_06.png order=-1
      S2_PG_15 p=(5.4375,-1.8125,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_15.png order=-1
      S2_PG_14 p=(2.125,-1.84375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_14.png order=-1
      S2_PG_15 p=(27.65625,-1.8125,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_15.png order=-1
      S2_PG_04 p=(14.125,-1.90625,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_04.png order=-1
      S2_PG_07 p=(11.8125,-1.875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_07.png order=-1
      S2_PG_15 p=(20.25,-1.8125,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_15.png order=-1
      S2_PG_15 p=(12.84375,-1.8125,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_15.png order=-1
      Colision p=(17,-4,0) [BoxCollider2D]
      S2_PG_14 p=(9.53125,-1.84375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_14.png order=-1
      S2_PG_14 p=(24.34375,-1.84375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_14.png order=-1
      Relleno p=(17,-4.25,0) [SpriteRenderer] sprite=Assets/Art/Placeholders/block_white.png order=-5
      S2_PG_01 p=(26.875,-0.9375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_01.png order=0
      S2_PG_02 p=(31.65625,-0.96875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_02.png order=0
      S2_PG_07 p=(19.21875,-1.875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_07.png order=-1
      S2_PG_13 p=(22.9375,-1.84375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_13.png order=-1
      S2_PG_06 p=(18.1875,-1.875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_06.png order=-1
      S2_PG_10 p=(16.875,-0.8125,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_10.png order=0
      S2_PG_11 p=(21.875,-0.78125,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_11.png order=0
      S2_PG_14 p=(31.75,-1.84375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_14.png order=-1
      S2_PG_07 p=(4.40625,-1.875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_07.png order=-1
      S2_PG_13 p=(30.34375,-1.84375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_13.png order=-1
      S2_PG_06 p=(10.78125,-1.875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_06.png order=-1
    S1_FG_12 p=(24,0,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S1_FG/S1_FG_12.png order=1
    S1_FG_15 p=(38.5,0,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S1_FG/S1_FG_15.png order=1
    S1_FG_25 (1) p=(18.76,-0.1875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S1_FG/S1_FG_25.png order=0
    Hueco2_Fondo p=(0,0,0)
      Colision p=(47.5,-5,0) [BoxCollider2D]
      S2_PG_10 p=(47.5,-2.8125,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_10.png order=0
      S2_PG_07 p=(46.5,-3.875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_07.png order=-1
      Relleno p=(47.5,-5.25,0) [SpriteRenderer] sprite=Assets/Art/Placeholders/block_white.png order=-5
      S2_PG_15 p=(47.53125,-3.8125,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_15.png order=-1
    Muro_Inicio_Visual p=(-4.2,4,0) [SpriteRenderer] sprite=Assets/Art/Placeholders/block_white.png order=5
    S2_PG_66 p=(-0.90625,0,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_66.png order=4
    S1_FG_26 p=(39.5,-0.40625,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S1_FG/S1_FG_26.png order=0
    Puerta_Bunker p=(0.90625,0,0) [SpriteRenderer] sprite=Assets/Art/Nivel1_Bunker/Capas/Ascensor/PG_Puerta_Abierta.png order=7
    S1_FG_03 p=(59.71,0.06,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S1_FG/S1_FG_03.png order=0
    S1_FG_10 p=(52.59375,0,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S1_FG/S1_FG_10.png order=-3
    S1_FG_16 p=(8,0,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S1_FG/S1_FG_16.png order=3
    S3_PG_24 p=(-1.8125,0,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S3_PG/S3_PG_24.png order=6
    S1_FG_23 p=(44,0,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S1_FG/S1_FG_23.png order=2
    S2_PG_50 p=(53.8125,0,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_50.png order=3
    S1_FG_25 p=(6.5,-0.1875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S1_FG/S1_FG_25.png order=0
    Luz p=(9.6,1.2,0) [MonoBehaviour,MonoBehaviour]
    S2_PG_50 p=(9.59375,0,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_50.png order=3
    Luz p=(8.6,3.4,0) [MonoBehaviour,MonoBehaviour]
    S1_FG_21 p=(18,0,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S1_FG/S1_FG_21.png order=3
    Luz p=(0.6,1.6,0) [MonoBehaviour]
  Obstacles p=(0,0,0)
    S1_FG_32 p=(35.5,-1.59375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S1_FG/S1_FG_32.png order=1
    S1_PG_06 p=(41.59,-0.05,0) [BoxCollider2D,SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S1_PG/S1_PG_06.png order=2
    S1_FG_02 p=(26.5,0,0) [BoxCollider2D,SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S1_FG/S1_FG_02.png order=2
    S1_PG_29 p=(32.35,0.03,0) [BoxCollider2D,SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S1_PG/S1_PG_29.png order=2
    S1_PG_23 p=(51.5,0,0) [BoxCollider2D,SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S1_PG/S1_PG_23.png order=2
    S1_PG_24 p=(77.74,0,0) [BoxCollider2D,SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S1_PG/S1_PG_24.png order=2
    S1_PG_42 p=(79.3,-0.04,0) [BoxCollider2D,SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S1_PG/S1_PG_42.png order=2
    S1_FG_01 p=(13.14,0,0) [BoxCollider2D,SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S1_FG/S1_FG_01.png order=2
    S1_FG_06 p=(68.69,0,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S1_FG/S1_FG_06.png order=2
    S1_PG_19 p=(21,0,0) [BoxCollider2D,SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S1_PG/S1_PG_19.png order=2
  Interactions p=(0,0,0)
    Apoyo_Companero p=(63.15,1,0) [MonoBehaviour,MonoBehaviour,BoxCollider2D]
      Apoyo p=(0,0,0) [251,BoxCollider2D]
```

#### Sector_4_Acceso_a_la_autopista

```text
Sector_4_Acceso_a_la_autopista p=(0,0,0)
  Obstacles p=(0,0,0)
    S3_PG_57 p=(453.1875,0,0) [BoxCollider2D,SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S3_PG/S3_PG_57.png order=2
    S1_FG_01 p=(364,0,0) [BoxCollider2D,SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S1_FG/S1_FG_01.png order=2
    S3_PG_60 p=(455,0,0) [BoxCollider2D,SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S3_PG/S3_PG_60.png order=2
    S1_FG_02 p=(387,0,0) [BoxCollider2D,SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S1_FG/S1_FG_02.png order=2
    S2_PG_39 p=(373,0,0) [BoxCollider2D,SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_39.png order=2
  Hazards p=(0,0,0)
    Abismo_Huecos_Carretera p=(408.75,-4,0) [MonoBehaviour,BoxCollider2D]
    Derrumbe_Bloquea_Paso_Marca p=(423.5,0.14,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/FX/FX_Marca_Derrumbe.png order=0
    Derrumbe_Peligroso p=(417,7.4,0) [MonoBehaviour,MonoBehaviour,BoxCollider2D]
      Grietas p=(0,0.53999996,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/FX/FX_Grietas.png order=20
      S3_PG_33 p=(0,0.0062499046,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S3_PG/S3_PG_33.png order=6
    Derrumbe_Bloquea_Paso p=(423.5,7.6,0) [MonoBehaviour,MonoBehaviour,BoxCollider2D]
      Grietas p=(0,1.9200006,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/FX/FX_Grietas.png order=20
      S2_PG_66 p=(0,-0.0062499046,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_66.png order=6
    Derrumbe_Peligroso_Marca p=(417,0.14,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/FX/FX_Marca_Derrumbe.png order=0
  Ramp Interaction p=(0,0,0)
    Rampa_Metalica p=(0,0,0) [MonoBehaviour]
      Bisagra p=(438,3.6,0) [MonoBehaviour,Rigidbody2D,BoxCollider2D]
        Tramo_3 p=(6.2,0,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S1_PG/S1_PG_12.png order=4
        Tramo_2 p=(3.75,0,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S1_PG/S1_PG_12.png order=4
        Tramo_1 p=(1.3,0,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S1_PG/S1_PG_12.png order=4
      BarraProgresoCompartida p=(429.59375,2.6,0) [MonoBehaviour]
        Fondo p=(0,0,0) [SpriteRenderer] sprite=Assets/Art/Placeholders/block_white.png order=0
        Relleno p=(0,0,0) [SpriteRenderer] sprite=Assets/Art/Placeholders/block_white.png order=1
      Desplegar_Rampa p=(429.6,1,0) [MonoBehaviour,BoxCollider2D]
        Aviso p=(0,1.4,0) [SpriteRenderer] sprite=Assets/Art/Placeholders/block_white.png order=0
  Environment p=(0,0,0)
    S1_FG_02 p=(460,3.59375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S1_FG/S1_FG_02.png order=2
    S1_PG_15 p=(423.5,7.5625,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S1_PG/S1_PG_15.png order=-1
    S1_FG_22 p=(394,0,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S1_FG/S1_FG_22.png order=4
    S1_FG_11 p=(468.5,3.59375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S1_FG/S1_FG_11.png order=-3
    S1_FG_11 p=(359.5,0,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S1_FG/S1_FG_11.png order=-3
    Luz p=(370,1.2,0) [MonoBehaviour,MonoBehaviour]
    S1_PG_12 p=(397.5,6.25,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S1_PG/S1_PG_12.png order=-1
    S1_FG_19 p=(465,3.59375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S1_FG/S1_FG_19.png order=3
    Luz p=(431,1.2,0) [MonoBehaviour,MonoBehaviour]
    Suelo_A p=(0,0,0)
      S2_PG_11 p=(401.875,-0.78125,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_11.png order=0
      S2_PG_13 p=(386.34375,-1.84375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_13.png order=-1
      S2_PG_06 p=(396.375,-1.875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_06.png order=-1
      S2_PG_01 p=(382.875,-0.9375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_01.png order=0
      Colision p=(380,-4,0) [BoxCollider2D]
      S2_PG_15 p=(361.4375,-1.8125,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_15.png order=-1
      S2_PG_04 p=(399.75,-1.90625,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_04.png order=-1
      S2_PG_15 p=(368.84375,-1.8125,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_15.png order=-1
      S2_PG_07 p=(390.03125,-1.875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_07.png order=-1
      S2_PG_02 p=(363.46875,-0.96875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_02.png order=0
      S2_PG_13 p=(401.15625,-1.84375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_13.png order=-1
      S2_PG_15 p=(376.25,-1.8125,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_15.png order=-1
      S2_PG_13 p=(378.9375,-1.84375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_13.png order=-1
      S2_PG_07 p=(360.40625,-1.875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_07.png order=-1
      S2_PG_06 p=(359.375,-1.875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_06.png order=-1
      S2_PG_07 p=(382.625,-1.875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_07.png order=-1
      S2_PG_06 p=(374.1875,-1.875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_06.png order=-1
      S2_PG_14 p=(358.125,-1.84375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_14.png order=-1
      S2_PG_15 p=(398.46875,-1.8125,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_15.png order=-1
      S2_PG_13 p=(393.75,-1.84375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_13.png order=-1
      S2_PG_04 p=(377.53125,-1.90625,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_04.png order=-1
      S2_PG_13 p=(356.75,-1.84375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_13.png order=-1
      S2_PG_14 p=(380.34375,-1.84375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_14.png order=-1
      S2_PG_14 p=(402.53125,-1.84375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_14.png order=-1
      S2_PG_07 p=(367.8125,-1.875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_07.png order=-1
      S2_PG_14 p=(395.125,-1.84375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_14.png order=-1
      S2_PG_06 p=(381.59375,-1.875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_06.png order=-1
      S2_PG_04 p=(370.125,-1.90625,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_04.png order=-1
      S2_PG_01 p=(358.5,-0.9375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_01.png order=0
      S2_PG_07 p=(397.40625,-1.875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_07.png order=-1
      S2_PG_06 p=(388.96875,-1.875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_06.png order=-1
      S2_PG_15 p=(391.0625,-1.8125,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_15.png order=-1
      S2_PG_10 p=(397.25,-0.8125,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_10.png order=0
      S2_PG_13 p=(371.53125,-1.84375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_13.png order=-1
      S2_PG_03 p=(392.53125,-0.9375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_03.png order=0
      S2_PG_07 p=(375.21875,-1.875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_07.png order=-1
      S2_PG_06 p=(366.78125,-1.875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_06.png order=-1
      S2_PG_04 p=(362.71875,-1.90625,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_04.png order=-1
      Relleno p=(380,-4.25,0) [SpriteRenderer] sprite=Assets/Art/Placeholders/block_white.png order=-5
      S2_PG_13 p=(364.125,-1.84375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_13.png order=-1
      S2_PG_11 p=(377.875,-0.78125,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_11.png order=0
      S2_PG_02 p=(387.8125,-0.96875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_02.png order=0
      S2_PG_04 p=(392.34375,-1.90625,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_04.png order=-1
      S2_PG_14 p=(387.75,-1.84375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_14.png order=-1
      S2_PG_15 p=(383.65625,-1.8125,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_15.png order=-1
      S2_PG_04 p=(384.9375,-1.90625,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_04.png order=-1
      S2_PG_03 p=(368.15625,-0.9375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_03.png order=0
      S2_PG_14 p=(372.9375,-1.84375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_14.png order=-1
      S2_PG_10 p=(372.875,-0.8125,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_10.png order=0
      S2_PG_14 p=(365.53125,-1.84375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_14.png order=-1
    Suelo_B p=(0,0,0)
      S2_PG_07 p=(408.625,-1.875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_07.png order=-1
      Relleno p=(409,-4.25,0) [SpriteRenderer] sprite=Assets/Art/Placeholders/block_white.png order=-5
      S2_PG_03 p=(409,-0.9375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_03.png order=0
      S2_PG_06 p=(407.59375,-1.875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_06.png order=-1
      S2_PG_15 p=(409.65625,-1.8125,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_15.png order=-1
      Colision p=(409,-4,0) [BoxCollider2D]
    Nivel_Superior p=(0,0,0)
      S2_PG_14 p=(457.1875,1.75,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_14.png order=-1
      S2_PG_10 p=(468.40625,2.8125,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_10.png order=0
      Relleno p=(467.25,-2.6499999,0) [SpriteRenderer] sprite=Assets/Art/Placeholders/block_white.png order=-5
      S2_PG_15 p=(460.53125,1.78125,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_15.png order=-1
      S2_PG_03 p=(463.71875,2.65625,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_03.png order=0
      S2_PG_15 p=(475.34375,1.78125,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_15.png order=-1
      Colision p=(467.25,-2.3999999,0) [BoxCollider2D]
      S2_PG_06 p=(465.84375,1.71875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_06.png order=-1
      S2_PG_04 p=(476.59375,1.6875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_04.png order=-1
      S2_PG_07 p=(459.5,1.71875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_07.png order=-1
      S2_PG_11 p=(473.40625,2.84375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_11.png order=0
      S2_PG_06 p=(458.4375,1.71875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_06.png order=-1
      S2_PG_04 p=(461.8125,1.6875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_04.png order=-1
      S2_PG_15 p=(467.9375,1.78125,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_15.png order=-1
      S2_PG_13 p=(463.21875,1.75,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_13.png order=-1
      S2_PG_07 p=(466.875,1.71875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_07.png order=-1
      S2_PG_04 p=(469.21875,1.6875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_04.png order=-1
      S2_PG_01 p=(476.9375,2.65625,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_01.png order=0
      S2_PG_06 p=(473.25,1.71875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_06.png order=-1
      S2_PG_13 p=(470.625,1.75,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_13.png order=-1
      S2_PG_14 p=(472,1.75,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_14.png order=-1
      S2_PG_14 p=(464.59375,1.75,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_14.png order=-1
      S2_PG_07 p=(474.28125,1.71875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_07.png order=-1
      S2_PG_02 p=(459,2.65625,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_02.png order=0
    S2_PG_50 p=(370,0,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_50.png order=3
    S1_PG_28 p=(409,0,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S1_PG/S1_PG_28.png order=1
    Suelo_C p=(0,0,0)
      S2_PG_04 p=(437.59375,-1.90625,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_04.png order=-1
      S2_PG_01 p=(421,-0.9375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_01.png order=0
      S2_PG_15 p=(414.09375,-1.8125,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_15.png order=-1
      Relleno p=(435,-4.25,0) [SpriteRenderer] sprite=Assets/Art/Placeholders/block_white.png order=-5
      S2_PG_06 p=(426.84375,-1.875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_06.png order=-1
      S2_PG_11 p=(440.375,-0.78125,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_11.png order=0
      S2_PG_07 p=(420.46875,-1.875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_07.png order=-1
      S2_PG_14 p=(455.1875,-1.84375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_14.png order=-1
      S2_PG_11 p=(416,-0.78125,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_11.png order=0
      S2_PG_13 p=(453.8125,-1.84375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_13.png order=-1
      S2_PG_07 p=(450.0625,-1.875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_07.png order=-1
      S2_PG_14 p=(433,-1.84375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_14.png order=-1
      S2_PG_13 p=(416.78125,-1.84375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_13.png order=-1
      S2_PG_02 p=(425.96875,-0.96875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_02.png order=0
      S2_PG_06 p=(434.21875,-1.875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_06.png order=-1
      S2_PG_04 p=(430.1875,-1.90625,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_04.png order=-1
      S2_PG_06 p=(441.625,-1.875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_06.png order=-1
      S2_PG_14 p=(440.375,-1.84375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_14.png order=-1
      S2_PG_14 p=(425.59375,-1.84375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_14.png order=-1
      S2_PG_01 p=(445.375,-0.9375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_01.png order=0
      S2_PG_02 p=(450.34375,-0.96875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_02.png order=0
      S2_PG_15 p=(451.125,-1.8125,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_15.png order=-1
      S2_PG_15 p=(421.5,-1.8125,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_15.png order=-1
      S2_PG_13 p=(431.59375,-1.84375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_13.png order=-1
      S2_PG_06 p=(449.03125,-1.875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_06.png order=-1
      S2_PG_04 p=(445,-1.90625,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_04.png order=-1
      S2_PG_15 p=(428.90625,-1.8125,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_15.png order=-1
      S2_PG_15 p=(443.71875,-1.8125,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_15.png order=-1
      S2_PG_13 p=(439,-1.84375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_13.png order=-1
      S2_PG_13 p=(446.40625,-1.84375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_13.png order=-1
      S2_PG_10 p=(435.40625,-0.8125,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_10.png order=0
      S2_PG_14 p=(447.78125,-1.84375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_14.png order=-1
      S2_PG_15 p=(436.3125,-1.8125,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_15.png order=-1
      S2_PG_04 p=(422.78125,-1.90625,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_04.png order=-1
      S2_PG_06 p=(419.4375,-1.875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_06.png order=-1
      S2_PG_14 p=(418.1875,-1.84375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_14.png order=-1
      S2_PG_04 p=(452.375,-1.90625,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_04.png order=-1
      S2_PG_07 p=(442.65625,-1.875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_07.png order=-1
      S2_PG_03 p=(430.6875,-0.9375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_03.png order=0
      S2_PG_07 p=(435.28125,-1.875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_07.png order=-1
      Colision p=(435,-4,0) [BoxCollider2D]
      S2_PG_13 p=(424.1875,-1.84375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_13.png order=-1
      S2_PG_03 p=(454.65625,-0.9375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_03.png order=0
      S2_PG_04 p=(415.375,-1.90625,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_04.png order=-1
      S2_PG_07 p=(427.875,-1.875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_07.png order=-1
    S2_PG_50 p=(431,0,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_50.png order=3
    Hueco_Oscuro p=(408.75,-4.25,0) [SpriteRenderer] sprite=Assets/Art/Placeholders/block_white.png order=-6
    S1_PG_16 p=(417,7.21875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S1_PG/S1_PG_16.png order=-1
    S1_PG_30 p=(368.5,0,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S1_PG/S1_PG_30.png order=-2
  Platforms p=(0,0,0)
    Rampa_Concreto_1 p=(473.3,3.9,0) [BoxCollider2D]
    S1_PG_10 p=(442.5,2.46875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S1_PG/S1_PG_10.png order=1
    Rampa_Concreto_2 p=(475.8,4.5,0) [BoxCollider2D]
    S1_PG_18 p=(449,0,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S1_PG/S1_PG_18.png order=-2
    S1_PG_10 p=(439.5,2.46875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S1_PG/S1_PG_10.png order=1
    S1_PG_10 p=(451.5,2.46875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S1_PG/S1_PG_10.png order=1
    S1_PG_10 p=(445.5,2.46875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S1_PG/S1_PG_10.png order=1
    S1_PG_11 p=(421.1875,0.75,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S1_PG/S1_PG_11.png order=1
      Superficie p=(0.012512207,1.3,0) [251,BoxCollider2D]
    S1_PG_18 p=(439,0,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S1_PG/S1_PG_18.png order=-2
    S3_PG_16 p=(473.3125,3.53125,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S3_PG/S3_PG_16.png order=2
    Desnivel_Muro p=(437.8,1.5,0) [SpriteRenderer] sprite=Assets/Art/Placeholders/block_white.png order=-1
    S1_PG_10 p=(448.5,2.46875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S1_PG/S1_PG_10.png order=1
    Desnivel_Losa p=(445,3.3,0) [BoxCollider2D]
    S3_PG_14 p=(475.8125,4.40625,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S3_PG/S3_PG_14.png order=2
    S2_PG_19 p=(425.8125,3.09375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_19.png order=1
      Superficie p=(-0.012512207,0.7562499,0) [251,BoxCollider2D]
  Enemies p=(0,0,0)
    S4_Encuentro_Dos_Bat p=(389.5,8,0) [MonoBehaviour,BoxCollider2D]
    S4_Encuentro_Tres_Slim p=(368.5,8,0) [MonoBehaviour,BoxCollider2D]
```

#### Sector_5_Autopista_destruida

```text
Sector_5_Autopista_destruida p=(0,0,0)
  Enemies p=(0,0,0)
    S5_Encuentro_Slim2y3 p=(504,8,0) [MonoBehaviour,BoxCollider2D]
    S5_Encuentro_Slim1 p=(489.5,8,0) [MonoBehaviour,BoxCollider2D]
    S5_Encuentro_Bat2y3 p=(560,8,0) [MonoBehaviour,BoxCollider2D]
    S5_Encuentro_Bat1 p=(540.5,8,0) [MonoBehaviour,BoxCollider2D]
  Obstacles p=(0,0,0)
    S2_PG_37 p=(534.8125,8.1875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_37.png order=2
    Vehiculo_Volcado p=(526.90625,8.290625,0) [BoxCollider2D,SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_39.png order=2
    S1_PG_30 p=(482,7,0) [BoxCollider2D,SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S1_PG/S1_PG_30.png order=2
    S1_PG_28 p=(561.5,7,0) [BoxCollider2D,SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S1_PG/S1_PG_28.png order=2
    S1_PG_30 p=(574.5,7,0) [BoxCollider2D,SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S1_PG/S1_PG_30.png order=2
    Camion_Oculta_Slim p=(509.5,6.90625,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S1_FG/S1_FG_03.png order=1
    Automovil_Oculta_Slim p=(497.40625,6.90625,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S1_FG/S1_FG_01.png order=1
  Platforms p=(0,0,0)
  Collapse Systems p=(0,0,0)
    Tramo_Derrumbe_4 p=(0,0,0) [MonoBehaviour]
      Calzada p=(0,0,0)
        Grietas p=(596,6.7,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/FX/FX_Grietas.png order=20
        Losa p=(0,0,0)
          S2_PG_10 p=(596,6.1875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_10.png order=0
          Colision p=(596,6.2,0) [BoxCollider2D]
          Relleno p=(596,5.95,0) [SpriteRenderer] sprite=Assets/Art/Placeholders/block_white.png order=-5
          S1_PG_40 p=(595.875,4.125,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S1_PG/S1_PG_40.png order=-1
    Barrera_Se_Desprende_Marca p=(572,7.14,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/FX/FX_Marca_Derrumbe.png order=0
    Abismo_Autopista p=(537.5,1.5,0) [MonoBehaviour,BoxCollider2D]
    Gran_Derrumbe_Autopista p=(0,0,0) [MonoBehaviour]
    Barrera_Se_Desprende p=(572,12,0) [MonoBehaviour,MonoBehaviour,BoxCollider2D]
      S1_PG_29 p=(0,0,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S1_PG/S1_PG_29.png order=6
      Grietas p=(0,0.53999996,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/FX/FX_Grietas.png order=20
    Tramo_Derrumbe_1 p=(0,0,0) [MonoBehaviour]
      Calzada_7 p=(0,0,0)
        Calzada_7_Bajo p=(582.75,4.9,0) [SpriteRenderer] sprite=Assets/Art/Placeholders/block_white.png order=-6
        S2_PG_10 p=(584.96875,6.1875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_10.png order=0
        Relleno p=(582.75,5.95,0) [SpriteRenderer] sprite=Assets/Art/Placeholders/block_white.png order=-5
        Grietas p=(582.75,6.7,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/FX/FX_Grietas.png order=20
        S1_PG_10 p=(581,4.875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S1_PG/S1_PG_10.png order=-1
        S1_PG_40 p=(584.3125,4.125,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S1_PG/S1_PG_40.png order=-1
        Colision p=(582.75,6.2,0) [BoxCollider2D]
        S2_PG_03 p=(581.75,6.0625,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_03.png order=0
    Tramo_Derrumbe_2 p=(0,0,0) [MonoBehaviour]
      Calzada p=(0,0,0)
        Grietas p=(588,6.7,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/FX/FX_Grietas.png order=20
        Losa p=(0,0,0)
          Relleno p=(588,5.95,0) [SpriteRenderer] sprite=Assets/Art/Placeholders/block_white.png order=-5
          Colision p=(588,6.2,0) [BoxCollider2D]
          S2_PG_02 p=(588,6.03125,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_02.png order=0
          S1_PG_09 p=(587.46875,4.71875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S1_PG/S1_PG_09.png order=-1
    Calzada_Que_Cede p=(578.25,6.8,0) [MonoBehaviour,MonoBehaviour,251,BoxCollider2D]
      Visual p=(0,-0.8312502,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S3_PG/S3_PG_31.png order=2
        Grietas p=(0,0.6812501,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/FX/FX_Grietas.png order=20
    Tramo_Derrumbe_3 p=(0,0,0) [MonoBehaviour]
      Calzada p=(0,0,0)
        Losa p=(0,0,0)
          Colision p=(592,6.2,0) [BoxCollider2D]
          S1_PG_10 p=(591.5,4.875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S1_PG/S1_PG_10.png order=-1
          Relleno p=(592,5.95,0) [SpriteRenderer] sprite=Assets/Art/Placeholders/block_white.png order=-5
          S2_PG_03 p=(592,6.0625,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_03.png order=0
        Grietas p=(592,6.7,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/FX/FX_Grietas.png order=20
  Environment p=(0,0,0)
    Luz p=(553,8.2,0) [MonoBehaviour,MonoBehaviour]
    S3_PG_21 p=(588,-0.59375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S3_PG/S3_PG_21.png order=-8
    S3_PG_21 p=(480,-0.59375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S3_PG/S3_PG_21.png order=-8
    S2_PG_50 p=(553,7,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_50.png order=3
    Calzada_2_Bajo p=(506.8,4.9,0) [SpriteRenderer] sprite=Assets/Art/Placeholders/block_white.png order=-6
    S3_PG_21 p=(564,-0.59375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S3_PG/S3_PG_21.png order=-8
    S1_FG_19 p=(572.40625,7,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S1_FG/S1_FG_19.png order=4
    S1_PG_12 p=(572,12.03125,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S1_PG/S1_PG_12.png order=-1
    S3_PG_21 p=(552,-0.59375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S3_PG/S3_PG_21.png order=-8
    Fragmento_4 p=(0,0,0)
      S2_PG_02 p=(533.75,7.25,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_02.png order=0
      Colision p=(533.75,7.3999996,0) [BoxCollider2D]
      Relleno p=(533.75,7.1499996,0) [SpriteRenderer] sprite=Assets/Art/Placeholders/block_white.png order=-5
      S1_PG_09 p=(532.96875,5.9375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S1_PG/S1_PG_09.png order=-1
    Calzada_1 p=(0,0,0)
      Relleno p=(484.5,5.95,0) [SpriteRenderer] sprite=Assets/Art/Placeholders/block_white.png order=-5
      S2_PG_03 p=(489.15625,6.0625,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_03.png order=0
      S2_PG_01 p=(479.5,6.0625,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_01.png order=0
      S1_PG_09 p=(481.40625,4.71875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S1_PG/S1_PG_09.png order=-1
      S1_PG_40 p=(487.625,4.125,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S1_PG/S1_PG_40.png order=-1
      S1_PG_10 p=(478.5,4.875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S1_PG/S1_PG_10.png order=-1
      S1_PG_10 p=(484.3125,4.875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S1_PG/S1_PG_10.png order=-1
      S2_PG_10 p=(491.6875,6.1875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_10.png order=0
      S2_PG_02 p=(484.46875,6.03125,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_02.png order=0
      Colision p=(484.5,6.2,0) [BoxCollider2D]
    Calzada_1_Bajo p=(484.5,4.9,0) [SpriteRenderer] sprite=Assets/Art/Placeholders/block_white.png order=-6
    S3_PG_21 p=(516,-0.59375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S3_PG/S3_PG_21.png order=-8
    S1_FG_14 p=(486.5,7,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S1_FG/S1_FG_14.png order=-2
    Silueta_Alfa p=(612,1.2,0) s=(2.5,2.5,1) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Enemigos/Mimic/idle_transformed.png order=9
    S1_PG_13 p=(571.5,11.28125,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S1_PG/S1_PG_13.png order=-1
    Fragmento_3_Bajo p=(526,4.9,0) [SpriteRenderer] sprite=Assets/Art/Placeholders/block_white.png order=-6
    S3_PG_21 p=(492,-0.59375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S3_PG/S3_PG_21.png order=-8
    S2_PG_41 p=(546.59375,7,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_41.png order=4
    Calzada_6 p=(0,0,0)
      S1_PG_10 p=(572.4375,4.875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S1_PG/S1_PG_10.png order=-1
      S2_PG_10 p=(574.9375,6.1875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_10.png order=0
      S1_PG_40 p=(569.125,4.125,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S1_PG/S1_PG_40.png order=-1
      S2_PG_01 p=(561,6.0625,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_01.png order=0
      S1_PG_10 p=(565.8125,4.875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S1_PG/S1_PG_10.png order=-1
      Colision p=(567.75,6.2,0) [BoxCollider2D]
      S2_PG_02 p=(565.96875,6.03125,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_02.png order=0
      S1_PG_09 p=(562.90625,4.71875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S1_PG/S1_PG_09.png order=-1
      S1_PG_09 p=(575.34375,4.71875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S1_PG/S1_PG_09.png order=-1
      S2_PG_03 p=(570.65625,6.0625,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_03.png order=0
      Relleno p=(567.75,5.95,0) [SpriteRenderer] sprite=Assets/Art/Placeholders/block_white.png order=-5
      S1_PG_10 p=(560,4.875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S1_PG/S1_PG_10.png order=-1
    S1_FG_22 p=(566,7,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S1_FG/S1_FG_22.png order=4
    Fragmento_4_Bajo p=(533.75,6.1,0) [SpriteRenderer] sprite=Assets/Art/Placeholders/block_white.png order=-6
    Calzada_6_Bajo p=(567.75,4.9,0) [SpriteRenderer] sprite=Assets/Art/Placeholders/block_white.png order=-6
    S3_PG_21 p=(540,-0.59375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S3_PG/S3_PG_21.png order=-8
    Calzada_2 p=(0,0,0)
      S1_PG_10 p=(514.15625,4.875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S1_PG/S1_PG_10.png order=-1
      Relleno p=(506.8,5.95,0) [SpriteRenderer] sprite=Assets/Art/Placeholders/block_white.png order=-5
      S1_PG_40 p=(510.84375,4.125,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S1_PG/S1_PG_40.png order=-1
      S2_PG_02 p=(515.5,6.03125,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_02.png order=0
      S1_PG_10 p=(495.09375,4.875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S1_PG/S1_PG_10.png order=-1
      S1_PG_10 p=(501.71875,4.875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S1_PG/S1_PG_10.png order=-1
      S2_PG_11 p=(505.53125,6.21875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_11.png order=0
      S2_PG_01 p=(510.53125,6.0625,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_01.png order=0
      S2_PG_03 p=(495.84375,6.0625,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_03.png order=0
      S1_PG_10 p=(507.53125,4.875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S1_PG/S1_PG_10.png order=-1
      Colision p=(506.8,6.2,0) [BoxCollider2D]
      S1_PG_40 p=(498.40625,4.125,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S1_PG/S1_PG_40.png order=-1
      S1_PG_09 p=(517.0625,4.71875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S1_PG/S1_PG_09.png order=-1
      S2_PG_03 p=(519,6.0625,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_03.png order=0
      S1_PG_09 p=(504.625,4.71875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S1_PG/S1_PG_09.png order=-1
      S2_PG_10 p=(500.5625,6.1875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_10.png order=0
    Calzada_5 p=(0,0,0)
      Colision p=(547.25,6.2,0) [BoxCollider2D]
      S2_PG_11 p=(545.96875,6.21875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_11.png order=0
      Relleno p=(547.25,5.95,0) [SpriteRenderer] sprite=Assets/Art/Placeholders/block_white.png order=-5
      S1_PG_10 p=(543.6875,4.875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S1_PG/S1_PG_10.png order=-1
      S2_PG_10 p=(541,6.1875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_10.png order=0
      S2_PG_01 p=(550.96875,6.0625,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_01.png order=0
      S1_PG_40 p=(540.375,4.125,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S1_PG/S1_PG_40.png order=-1
      S1_PG_09 p=(546.59375,4.71875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S1_PG/S1_PG_09.png order=-1
      S2_PG_02 p=(554.71875,6.03125,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_02.png order=0
      S1_PG_10 p=(549.5,4.875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S1_PG/S1_PG_10.png order=-1
      S1_PG_40 p=(552.8125,4.125,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S1_PG/S1_PG_40.png order=-1
    Fragmento_3 p=(0,0,0)
      Colision p=(526,6.2,0) [BoxCollider2D]
      S2_PG_11 p=(525.5,6.21875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_11.png order=0
      S1_PG_09 p=(527.40625,4.71875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S1_PG/S1_PG_09.png order=-1
      S2_PG_01 p=(528.5,6.0625,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_01.png order=0
      S1_PG_10 p=(524.5,4.875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S1_PG/S1_PG_10.png order=-1
      Relleno p=(526,5.95,0) [SpriteRenderer] sprite=Assets/Art/Placeholders/block_white.png order=-5
    S3_PG_21 p=(504,-0.59375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S3_PG/S3_PG_21.png order=-8
    S3_PG_45 p=(597,6.1875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S3_PG/S3_PG_45.png order=3
    Calzada_5_Bajo p=(547.25,4.9,0) [SpriteRenderer] sprite=Assets/Art/Placeholders/block_white.png order=-6
    S3_PG_21 p=(576,-0.59375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S3_PG/S3_PG_21.png order=-8
    S3_PG_21 p=(528,-0.59375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S3_PG/S3_PG_21.png order=-8
```

#### Sector_2_Calles_abandonadas

```text
Sector_2_Calles_abandonadas p=(0,0,0)
  Hazards p=(0,0,0)
    Residuo_Socavon1 p=(148,-1.7800001,0) [MonoBehaviour]
      Burbuja_7 p=(0,0,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/FX/FX_Burbuja_Quimica.png order=2
      Burbuja_4 p=(0,0,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/FX/FX_Burbuja_Quimica.png order=2
      Burbuja_6 p=(0,0,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/FX/FX_Burbuja_Quimica.png order=2
      Burbuja_5 p=(0,0,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/FX/FX_Burbuja_Quimica.png order=2
      Burbuja_2 p=(0,0,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/FX/FX_Burbuja_Quimica.png order=2
      Burbuja_1 p=(0,0,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/FX/FX_Burbuja_Quimica.png order=2
      Mancha_Borde_Izquierdo p=(-3.449997,1.82,0) s=(1.3,0.24,1) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/FX/FX_Residuo_32_Verde.png order=2
      Resplandor_2D p=(0,0,0) [MonoBehaviour]
      Burbuja_3 p=(0,0,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/FX/FX_Burbuja_Quimica.png order=2
      Liquido_Organico p=(0,-0.27,0) s=(1,0.72,1) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/FX/FX_Residuo_184_Verde.png order=1
      Mancha_Borde_Derecho p=(3.449997,1.82,0) s=(1.3,0.24,1) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/FX/FX_Residuo_32_Verde.png order=2
  Platforms p=(0,0,0)
    Losas_Techo_Bajo p=(0,0,0)
      S2_PG_73 p=(161.625,2.25,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_73.png order=0
      S2_PG_83 p=(166.125,2.46875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_83.png order=0
      S2_PG_81 p=(169.71875,2.53125,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_81.png order=0
      S2_PG_83 p=(159.59375,2.46875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_83.png order=0
      S2_PG_81 p=(163.8125,2.53125,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_81.png order=0
      S2_PG_81 p=(157.28125,2.53125,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_81.png order=0
      S2_PG_73 p=(168.125,2.25,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_73.png order=0
    S2_PG_30 p=(167.3125,3.34375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_30.png order=2
    S2_PG_36 p=(157.40625,3.34375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_36.png order=2
    Edificio_Derrumbado p=(163.5,2.9,0) [BoxCollider2D]
    S2_PG_20 p=(153.1875,1.28125,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_20.png order=1
      Superficie p=(0.012496948,0.96875,0) [251,BoxCollider2D]
    S2_PG_35 p=(155.1875,0,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_35.png order=4
    S3_PG_45 p=(163.5,1.59375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S3_PG/S3_PG_45.png order=3
    S2_PG_38 p=(160.59375,3.34375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_38.png order=2
    S2_PG_36 p=(170,3.34375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_36.png order=2
    Edificio_Derrumbado_Interior p=(163.5,2.9,0) [SpriteRenderer] sprite=Assets/Art/Placeholders/block_white.png order=-1
    S2_PG_36 p=(163.8125,3.34375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_36.png order=2
    S2_PG_19 p=(148,0.6875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_19.png order=1
      Superficie p=(0,0.76250005,0) [251,BoxCollider2D]
  Environment p=(0,0,0)
    S2_PG_42 p=(119.5,0,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_42.png order=4
    Bache_Fondo p=(0,0,0)
      S2_PG_06 p=(116.59375,-3.375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_06.png order=-1
      S2_PG_03 p=(117.5,-2.4375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_03.png order=0
      S2_PG_07 p=(117.625,-3.375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_07.png order=-1
      Colision p=(117.5,-4.75,0) [BoxCollider2D]
      Relleno p=(117.5,-5,0) [SpriteRenderer] sprite=Assets/Art/Placeholders/block_white.png order=-5
    S2_PG_42 p=(85,0,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_42.png order=4
    Suelo_B p=(0,0,0)
      S2_PG_04 p=(129.21875,-1.90625,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_04.png order=-1
      S2_PG_15 p=(120.53125,-1.8125,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_15.png order=-1
      S2_PG_04 p=(136.625,-1.90625,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_04.png order=-1
      S2_PG_10 p=(121.5,-0.8125,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_10.png order=0
      S2_PG_15 p=(142.75,-1.8125,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_15.png order=-1
      S2_PG_04 p=(121.8125,-1.90625,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_04.png order=-1
      S2_PG_03 p=(141.15625,-0.9375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_03.png order=0
      S2_PG_14 p=(124.625,-1.84375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_14.png order=-1
      S2_PG_13 p=(138.03125,-1.84375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_13.png order=-1
      S2_PG_14 p=(132,-1.84375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_14.png order=-1
      S2_PG_13 p=(123.21875,-1.84375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_13.png order=-1
      S2_PG_14 p=(139.40625,-1.84375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_14.png order=-1
      S2_PG_15 p=(135.34375,-1.8125,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_15.png order=-1
      Colision p=(132,-4,0) [BoxCollider2D]
      S2_PG_06 p=(133.25,-1.875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_06.png order=-1
      S2_PG_06 p=(140.65625,-1.875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_06.png order=-1
      S2_PG_02 p=(136.4375,-0.96875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_02.png order=0
      S2_PG_07 p=(126.90625,-1.875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_07.png order=-1
      S2_PG_04 p=(144,-1.90625,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_04.png order=-1
      S2_PG_15 p=(127.9375,-1.8125,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_15.png order=-1
      S2_PG_01 p=(131.46875,-0.9375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_01.png order=0
      S2_PG_10 p=(144.1875,-0.8125,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_10.png order=0
      S2_PG_11 p=(126.46875,-0.78125,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_11.png order=0
      S2_PG_06 p=(125.84375,-1.875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_06.png order=-1
      S2_PG_07 p=(119.5,-1.875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_07.png order=-1
      S2_PG_13 p=(130.625,-1.84375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_13.png order=-1
      S2_PG_07 p=(141.6875,-1.875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_07.png order=-1
      Relleno p=(132,-4.25,0) [SpriteRenderer] sprite=Assets/Art/Placeholders/block_white.png order=-5
      S2_PG_07 p=(134.3125,-1.875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_07.png order=-1
    S2_PG_55 p=(99.5,0,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_55.png order=3
    S2_PG_42 p=(150.5,0,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_42.png order=4
    Luz p=(150.9,3.3,0) [MonoBehaviour,MonoBehaviour]
    Luz p=(177.2,1.2,0) [MonoBehaviour,MonoBehaviour]
    Suelo_C p=(0,0,0)
      S2_PG_03 p=(165.96875,-0.9375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_03.png order=0
      S2_PG_14 p=(155.6875,-1.84375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_14.png order=-1
      S2_PG_04 p=(160.28125,-1.90625,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_04.png order=-1
      S2_PG_01 p=(158.5,-0.9375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_01.png order=0
      S2_PG_07 p=(157.96875,-1.875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_07.png order=-1
      S2_PG_14 p=(163.09375,-1.84375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_14.png order=-1
      S2_PG_15 p=(159,-1.8125,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_15.png order=-1
      Relleno p=(158.5,-4.25,0) [SpriteRenderer] sprite=Assets/Art/Placeholders/block_white.png order=-5
      S2_PG_04 p=(152.875,-1.90625,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_04.png order=-1
      S2_PG_07 p=(165.375,-1.875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_07.png order=-1
      Colision p=(158.5,-4,0) [BoxCollider2D]
      S2_PG_15 p=(151.59375,-1.8125,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_15.png order=-1
      S2_PG_02 p=(163.46875,-0.96875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_02.png order=0
      S2_PG_06 p=(156.9375,-1.875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_06.png order=-1
      S2_PG_13 p=(161.6875,-1.84375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_13.png order=-1
      S2_PG_13 p=(154.28125,-1.84375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_13.png order=-1
      S2_PG_11 p=(153.5,-0.78125,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_11.png order=0
      S2_PG_06 p=(164.3125,-1.875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_06.png order=-1
    S1_FG_20 p=(104,0,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S1_FG/S1_FG_20.png order=4
    S2_PG_40 p=(88,0,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_40.png order=-2
    S2_PG_21 p=(139.5,4.78125,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_21.png order=-1
    Socavon1_Fondo p=(0,0,0)
      S2_PG_02 p=(150.46875,-3.15625,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_02.png order=0
      S2_PG_14 p=(147.125,-4.0625,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_14.png order=-1
      Relleno p=(148,-5.35,0) [SpriteRenderer] sprite=Assets/Art/Placeholders/block_white.png order=-5
      S2_PG_01 p=(147.5,-3.15625,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_01.png order=0
      S2_PG_07 p=(149.40625,-4.09375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_07.png order=-1
      S2_PG_13 p=(145.75,-4.0625,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_13.png order=-1
      S2_PG_15 p=(150.4375,-4,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_15.png order=-1
      Colision p=(148,-5.1,0) [BoxCollider2D]
      S2_PG_06 p=(148.375,-4.09375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_06.png order=-1
    Luz p=(119.9,3.3,0) [MonoBehaviour,MonoBehaviour]
    S2_PG_44 p=(133,0,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_44.png order=3
    Suelo_D p=(0,0,0)
      S2_PG_07 p=(179.03125,-1.875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_07.png order=-1
      S2_PG_15 p=(172.65625,-1.8125,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_15.png order=-1
      Colision p=(176,-4,0) [BoxCollider2D]
      S2_PG_14 p=(176.75,-1.84375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_14.png order=-1
      S2_PG_13 p=(175.375,-1.84375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_13.png order=-1
      S2_PG_06 p=(178,-1.875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_06.png order=-1
      S2_PG_15 p=(180.0625,-1.8125,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_15.png order=-1
      S2_PG_04 p=(173.9375,-1.90625,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_04.png order=-1
      S2_PG_04 p=(181.34375,-1.90625,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_04.png order=-1
      S2_PG_07 p=(171.625,-1.875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_07.png order=-1
      S2_PG_03 p=(172.25,-0.9375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_03.png order=0
      Relleno p=(176,-4.25,0) [SpriteRenderer] sprite=Assets/Art/Placeholders/block_white.png order=-5
      S2_PG_10 p=(176.96875,-0.8125,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_10.png order=0
      S2_PG_06 p=(170.59375,-1.875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_06.png order=-1
      S2_PG_11 p=(180.71875,-0.78125,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_11.png order=0
    Luz p=(85.4,3.3,0) [MonoBehaviour,MonoBehaviour]
    S2_PG_50 p=(126.5,0,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_50.png order=3
    S1_FG_29 p=(136,-0.40625,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S1_FG/S1_FG_29.png order=0
    S1_FG_28 p=(96,-0.5,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S1_FG/S1_FG_28.png order=0
    Socavon2_Fondo p=(0,0,0)
      S2_PG_02 p=(168,-2.34375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_02.png order=0
      S2_PG_06 p=(167.9375,-3.28125,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_06.png order=-1
      Colision p=(168,-4.7,0) [BoxCollider2D]
      Relleno p=(168,-4.95,0) [SpriteRenderer] sprite=Assets/Art/Placeholders/block_white.png order=-5
      S2_PG_07 p=(169,-3.28125,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_07.png order=-1
      S2_PG_14 p=(166.6875,-3.25,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_14.png order=-1
    S2_PG_50 p=(177.1875,0,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_50.png order=3
    Suelo_A p=(0,0,0)
      S2_PG_07 p=(97.78125,-1.875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_07.png order=-1
      S2_PG_04 p=(107.5,-1.90625,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_04.png order=-1
      S2_PG_06 p=(111.5625,-1.875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_06.png order=-1
      S2_PG_10 p=(91.90625,-0.8125,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_10.png order=0
      S2_PG_14 p=(102.90625,-1.84375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_14.png order=-1
      S2_PG_07 p=(90.375,-1.875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_07.png order=-1
      S2_PG_01 p=(101.90625,-0.9375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_01.png order=0
      S2_PG_03 p=(111.5625,-0.9375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_03.png order=0
      S2_PG_15 p=(84.03125,-1.8125,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_15.png order=-1
      S2_PG_14 p=(95.5,-1.84375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_14.png order=-1
      S2_PG_03 p=(87.21875,-0.9375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_03.png order=0
      S2_PG_10 p=(114.90625,-0.8125,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_10.png order=0
      S2_PG_02 p=(106.875,-0.96875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_02.png order=0
      S2_PG_14 p=(110.3125,-1.84375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_14.png order=-1
      Relleno p=(98,-4.25,0) [SpriteRenderer] sprite=Assets/Art/Placeholders/block_white.png order=-5
      S2_PG_13 p=(101.53125,-1.84375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_13.png order=-1
      S2_PG_07 p=(83,-1.875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_07.png order=-1
      S2_PG_11 p=(96.90625,-0.78125,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_11.png order=0
      Colision p=(98,-4,0) [BoxCollider2D]
      S2_PG_06 p=(104.15625,-1.875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_06.png order=-1
      S2_PG_15 p=(106.21875,-1.8125,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_15.png order=-1
      S2_PG_04 p=(85.3125,-1.90625,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_04.png order=-1
      S2_PG_13 p=(108.9375,-1.84375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_13.png order=-1
      S2_PG_07 p=(105.1875,-1.875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_07.png order=-1
      S2_PG_06 p=(81.9375,-1.875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_06.png order=-1
      S2_PG_04 p=(114.90625,-1.90625,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_04.png order=-1
      S2_PG_06 p=(96.75,-1.875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_06.png order=-1
      S2_PG_06 p=(89.34375,-1.875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_06.png order=-1
      S2_PG_14 p=(80.6875,-1.84375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_14.png order=-1
      S2_PG_04 p=(92.6875,-1.90625,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_04.png order=-1
      S2_PG_07 p=(112.59375,-1.875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_07.png order=-1
      S2_PG_04 p=(100.09375,-1.90625,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_04.png order=-1
      S2_PG_13 p=(86.71875,-1.84375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_13.png order=-1
      S2_PG_15 p=(113.625,-1.8125,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_15.png order=-1
      S2_PG_15 p=(91.4375,-1.8125,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_15.png order=-1
      S2_PG_14 p=(88.09375,-1.84375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_14.png order=-1
      S2_PG_15 p=(98.8125,-1.8125,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_15.png order=-1
      S2_PG_13 p=(94.125,-1.84375,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_13.png order=-1
      S2_PG_02 p=(82.5,-0.96875,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_02.png order=0
    Luz p=(126.5,1.2,0) [MonoBehaviour,MonoBehaviour]
  Obstacles p=(0,0,0)
    S2_PG_77 p=(149.8125,-2.1875,0) [BoxCollider2D,SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_77.png order=2
    S2_PG_46 p=(124,0,0) [BoxCollider2D,SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_46.png order=2
    S2_PG_73 p=(143.3125,0,0) [BoxCollider2D,SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_73.png order=2
    S2_PG_54 p=(180,0,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_54.png order=2
    S2_PG_39 p=(101.5,0,0) [BoxCollider2D,SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_39.png order=2
    S2_PG_37 p=(110,0,0) [BoxCollider2D,SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_37.png order=2
    S1_FG_32 p=(117.5,-1.5,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S1_FG/S1_FG_32.png order=1
    S2_PG_36 p=(174.5,0,0) [BoxCollider2D,SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_36.png order=2
    S2_PG_52 p=(141.1875,0,0) [BoxCollider2D,SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_52.png order=2
    S2_PG_49 p=(93,0,0) [SpriteRenderer] sprite=Assets/Art/Nivel2_Ciudad/Piezas/S2_PG/S2_PG_49.png order=2
  Enemies p=(0,0,0)
    S2_Encuentro_Slim2 p=(106.5,8,0) [MonoBehaviour,BoxCollider2D]
    S2_Encuentro_Bat p=(130.5,8,0) [MonoBehaviour,BoxCollider2D]
    S2_Encuentro_Slim3 p=(156.5,8,0) [MonoBehaviour,BoxCollider2D]
    S2_Encuentro_Slim1 p=(90.5,8,0) [MonoBehaviour,BoxCollider2D]
  Interactions p=(0,0,0)
```

