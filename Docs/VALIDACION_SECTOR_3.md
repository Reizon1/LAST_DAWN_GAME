# Validación del Sector 3 — Distrito Destruido

**Escena:** `Nivel2_Ciudad` · **Fecha:** 29/11/2026 · **Estado:** recorrido automatizado completo; validación visual en encuadres fijos.

## Protección del proyecto

Se revisó `git status` antes de intervenir. La escena, los 12 sprites de `S3_PG_New` y los demás cambios locales se conservaron; no se ejecutaron Builders ni se hizo commit. La corrección funcional en la escena se limitó a activar la raíz `UI_Nivel2` y guardar esa modificación. La jerarquía manual del sector y sus colliders no se editaron.

## Errores de llegada a la superficie

La consola registraba tres errores, repetidos en entradas anteriores a esta validación:

1. `Coroutine couldn't be started because the the game object 'UI_Nivel2' is inactive!` en `ScreenFader.Fade` (`ScreenFader.cs:27`), llamado por `SurfaceArrival.Start` (`SurfaceArrival.cs:66`).
2. El mismo error en `ChapterTitle.Show` (`ChapterTitle.cs:32`), llamado por `SurfaceArrival.Start` (`SurfaceArrival.cs:101`).
3. El mismo error en `ChapterTitle.Hide` (`ChapterTitle.cs:40`), llamado por `SurfaceArrival.Start` (`SurfaceArrival.cs:104`).

**Causa raíz:** la escena tenía `UI_Nivel2` con `activeSelf = false`. `SurfaceArrival` sí conservaba las referencias a `ScreenFader` y `ChapterTitle`, pero ambos componentes viven en esa raíz desactivada y no podían iniciar corrutinas. `CameraSequence` oculta solo el hijo `HUD`; no necesita desactivar el Canvas completo. La prueba `CityLevelSceneTests.CityBackground_UsesCleanPlateAndAnchoredSmoke` ya especifica que la raíz debe estar activa.

Las tres entradas compartían el inicio de stack `UnityEngine.MonoBehaviour:StartCoroutine(System.Collections.IEnumerator)` y terminaban en `UnityEngine.SetupCoroutine:InvokeMoveNext(System.Collections.IEnumerator,intptr)`. Los tramos específicos fueron:

```text
LastDawn.UI.ScreenFader:Fade (single,single,single) (Assets/Scripts/UI/ScreenFader.cs:27)
LastDawn.Cinematics.SurfaceArrival/<Start>d__14:MoveNext () (Assets/Scripts/Cinematics/SurfaceArrival.cs:66)

LastDawn.UI.ChapterTitle:Show (string,single) (Assets/Scripts/UI/ChapterTitle.cs:32)
LastDawn.Cinematics.SurfaceArrival/<Start>d__14:MoveNext () (Assets/Scripts/Cinematics/SurfaceArrival.cs:101)

LastDawn.UI.ChapterTitle:Hide (single) (Assets/Scripts/UI/ChapterTitle.cs:40)
LastDawn.Cinematics.SurfaceArrival/<Start>d__14:MoveNext () (Assets/Scripts/Cinematics/SurfaceArrival.cs:104)
```

No faltaban referencias ni dependencias de componentes. La inicialización de la cinemática avanzaba; el estado inactivo del padre impedía que sus componentes ejecutaran las corrutinas. No se encontró un fallo de eventos.

**Corrección:** `UI_Nivel2` quedó activo en `Nivel2_Ciudad.unity`. No se modificaron `SurfaceArrival`, las clases UI ni sus eventos; el fundido y el título mantienen su comportamiento.

## Pruebas y alcance

| Comprobación | Resultado | Alcance |
|---|---|---|
| `dotnet build LastDawn.Runtime.csproj --ignore-failed-sources` | Pasó, 0 errores, 0 advertencias | Compilación C#; no prueba la escena. |
| Edit Mode `CityLevelSceneTests.CityBackground_UsesCleanPlateAndAnchoredSmoke` | Pasó | Confirma el Canvas activo y el fondo configurado. |
| Play Mode `CityRouteTests.Sector3_*` | 3/3 pasaron | Recorre calle y socavón, opera la viga, aterriza en cada plataforma de ascenso y cruza la rampa y salida con entradas simuladas. Los tests parten de posiciones específicas y desactivan enemigos para aislar la ruta. |
| Recorrido continuo `FullPlaythroughTest.Level2_CanBeCompletedFromStartToFinish_ByTwoPlayers` | Pasó 1/1 en 198,48 s | Bot con entrada simulada desde el comienzo del Nivel 2 hasta el final. No teletransporta a los protagonistas en la sección de Sector 3; mueve y salta con entrada simulada. Configura salud elevada, por lo que no mide dificultad. |
| Consola de Unity tras el recorrido | 0 errores actuales; compilación correcta | Las seis entradas históricas de los tres errores permanecen en el historial de consola, pero no se reprodujeron después de activar el Canvas. |

## Estado por tramo

| Tramo | Evidencia disponible | Estado |
|---|---|---|
| Calle de aproximación | Captura previa; prueba aislada y recorrido continuo | Alex y Eva avanzaron desde el inicio del nivel por el distrito. |
| Socavón tóxico y columna | Captura previa; prueba aislada y recorrido continuo | Cruce superado; no se midió equilibrio de daño. |
| Entrada y pasillo | Captura previa; prueba aislada y recorrido continuo | Paso y viga cooperativa superados en ambos modos de prueba. |
| Interior y ascenso | Capturas antes/después; ocho saltos aislados y recorrido continuo | Todos los aterrizajes pasaron; ambos personajes alcanzaron la cubierta en el recorrido continuo. |
| Azotea | Capturas antes/después; recorrido continuo | Alex y Eva cruzaron la cubierta. |
| Rampa rota y salida | Capturas antes/después; prueba aislada y recorrido continuo | Ambos completaron el tramo y llegaron al siguiente sector. |

## Comparación artística

| Zona | Antes | Después | Lectura |
|---|---|---|---|
| Ascenso | ![Antes: ascenso](Visual_Reference/Sector_3/04_interior_ascenso.png) | ![Después: ascenso](Visual_Reference/Sector_3/07_integracion_ascenso.png) | La plataforma nueva destaca ligeramente sin tapar a Eva; el borde sigue indicando dónde aterrizar. |
| Azotea | ![Antes: azotea](Visual_Reference/Sector_3/05_azotea.png) | ![Después: azotea](Visual_Reference/Sector_3/08_integracion_azotea.png) | La variación rompe el patrón de losas sin competir con Alex y Eva sobre el cielo. |
| Salida | ![Antes: salida](Visual_Reference/Sector_3/06_rampa_salida.png) | ![Después: salida](Visual_Reference/Sector_3/09_integracion_salida.png) | El escombro nuevo es discreto y queda por detrás de la ruta. |

La escala de los sprites importados (PPU 64) y el filtro Point coinciden con las piezas actuales. Las vigas nuevas permanecen sin colocar: en estos encuadres añadirlas recargaría fachadas que ya tienen soportes y buena silueta. La revisión visual sigue siendo de encuadres fijos; no sustituye observar una partida en movimiento.

## Intervención adicional

- Revisar en una partida manual, con daño normal, la dificultad de los enemigos y el socavón. El recorrido continuo usa salud elevada y las pruebas aisladas eliminan enemigos para medir transitabilidad.
- Comprobar visualmente en movimiento la animación y temporización de los derrumbes, la señal de las plataformas débiles y los posibles cambios de contraste bajo efectos dinámicos. Las capturas antes/después son fijas.
- La primera ejecución síncrona de un test Edit Mode quedó temporalmente en `running`; el Editor se recuperó y el mismo test pasó en ejecución asíncrona. No hubo fallo de aserción de ese test.
