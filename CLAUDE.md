# Last Dawn — reglas fijas del proyecto

Juego 2D de acción/plataformas, cooperativo local (2 jugadores, mismo teclado). Hechos: **Nivel 1 — El búnker** y **Nivel 2 — La Ciudad Muerta** (`Docs/INFORME_NIVEL2.md`).

## Fuente de verdad
- `Docs/Nivel1Bunker.md` (manda en caso de contradicción) > `Docs/DistribucionNivel1.md` (propuestas de blockout) > `Docs/Personajes_Animaciones.md`.
- Nivel 2: `Docs/NIVEL2/NIVEL2DOCUMENTOMAESTRO.MD` > `Docs/NIVEL2/nivel2sectorN.md` (arte y enemigos originales en `Docs/NIVEL2`, no se tocan).
- Estados: **DEFINIDO** = tal cual. **PROVISIONAL** = valor de partida en ScriptableObject, ajustable. **PENDIENTE** = no implementar.
- No inventar mecánicas, enemigos, habilidades ni sistemas. Si algo falta, anotarlo en `Docs/REGISTRO_DECISIONES.md`.
- Plan y estado de fases: `Docs/PLAN.md`.

## Entorno
- Unity **6000.3.26f1**, URP 2D (plantilla `2d-cross-platform`). Editor: `C:\Program Files\Unity\Hub\Editor\6000.3.26f1\Editor\Unity.exe`.
- Solo herramientas, paquetes y plugins **gratuitos**. Si algo es de pago: no usarlo y avisar.
- Git: commit al terminar cada fase con mensaje claro.

## Reglas técnicas
- Una sola escena continua para el nivel, dividida en 6 sectores (= 6 secciones).
- Partida continua: `MainMenu` → `Nivel1_Bunker` → `Nivel2_Ciudad` → menú. Cada nivel es una escena autocontenida (sin `DontDestroyOnLoad`); el final del Nivel 1 carga el Nivel 2 con el marcador `LoadScene:Nivel2_Ciudad` (`Docs/INTEGRACION_NIVELES.md`, `GameFlowSetup`).
- 640×360 de referencia, **32 PPU**, Pixel Perfect Camera, filtro Point, sin compresión, pivote en los pies. Sin rotación/escala no entera de sprites.
- Excepción: las capas de arte del búnker (`Assets/Art/Nivel1_Bunker/Capas`) son de alta resolución con PPU por familia; ver `Docs/CAPAS_NIVEL1.md`. La composición del Nivel 1 ya está guardada manualmente en `Assets/Scenes/Nivel1_Bunker.unity`.
- Excepción: el arte del Nivel 2 (`Assets/Art/Nivel2_Ciudad`) es de alta resolución con PPU por hoja, Slime y Bat a 22,86 PPU y Alfa al doble; lo prepara `Tools/art/prepare_city_art.py` y lo importa `CityArt` (`Assets/Editor/Level2`). La escena se genera con `Last Dawn/Construir nivel 2` (`Level2Builder.Build`).
- Excepción: Alex y Eva usan su arte definitivo (40 px de alto) a 22,86 PPU para medir 1,75 u, en lienzo de 96×64. Hojas generadas por `Tools/art/import_characters.py` desde `Tools/art/source/personajes`; ver «Integración del arte definitivo» en `Docs/Personajes_Animaciones.md`.
- Input System: un Action Map por jugador en el mismo teclado, reasignable. Alex = J1 (A/D mover, Espacio saltar, F disparar, E interactuar, S agacharse), Eva = J2 (←/→, Enter, L, Mayús der., ↓). Esc = pausa. Sin mandos.
- Cámara compartida Cinemachine; separación máx. = ancho visible (20 u); encuadre fijo en puzles y ascensor.
- **Ninguna cifra de juego en el código**: todo en ScriptableObjects (`Assets/ScriptableObjects`).
- Namespaces `LastDawn.*`, Assembly Definitions, componentes pequeños de una responsabilidad.
- Una sola clase reutilizable para la interacción cooperativa mantenida (sección 4). La sección 6 usa el puzle del contrapeso (`CounterweightPuzzle`, Eva placa / Alex palanca; arte con `Section6PuzzleBuilder`).
- Sin arte definitivo: marcadores de color (Alex azul, Eva verde) con lienzo correcto; lógica independiente del arte.

## Carpetas
`Assets/Scripts`, `Assets/ScriptableObjects`, `Assets/Prefabs`, `Assets/Scenes`, `Assets/Tests` (EditMode/PlayMode), `Assets/Art` (estructura de `Personajes_Animaciones.md` §9).

## Cómo probar
- **Con el editor abierto (lo normal):** puente `ClaudeBridge` (`Assets/Editor/ClaudeBridge`). Desde bash:
  - `Tools/bridge.sh compile` → refresca assets, compila y devuelve errores.
  - `Tools/bridge.sh tests EditMode` / `Tools/bridge.sh tests PlayMode`.
  - `Tools/bridge.sh play 10` → Play Mode 10 s y devuelve la consola de ese tramo.
  - `Tools/bridge.sh exec Tipo.Completo.Metodo [arg]` → método estático (p. ej. `LastDawn.EditorTools.Builders.LevelBuilder.Build`, `LastDawn.EditorTools.Probe.State`, `LastDawn.EditorTools.Probe.Drive "Alex,1"`).
  - Consola completa: `ClaudeBridge/console.log`. Si el puente no responde, el usuario debe dar foco a Unity una vez.
- `Last Dawn/Construir nivel 1` (`LevelBuilder.Build`) abre la escena manual guardada. No regenera la escena ni los recursos. Conservar la disposición manual y sus GUID; no ejecutar el constructor antiguo.
- Tests en batch (solo con el editor cerrado):
  `"C:\Program Files\Unity\Hub\Editor\6000.3.26f1\Editor\Unity.exe" -batchmode -projectPath . -runTests -testPlatform EditMode -testResults Logs/editmode.xml -logFile Logs/test-editmode.log`
  (igual con `-testPlatform PlayMode`).
- Compilación: `-batchmode -quit -projectPath . -logFile Logs/compile.log` y revisar `error CS` en el log.
- Antes de cerrar una fase: tests en verde, consola sin errores, Play Mode comprobado.
