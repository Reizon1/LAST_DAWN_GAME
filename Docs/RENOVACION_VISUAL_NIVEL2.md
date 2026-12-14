# Renovación visual de Nivel 2 — La Ciudad Muerta

**Escena:** `Assets/Scenes/Nivel2_Ciudad.unity` · **Fecha:** 29/11/2026 · **Estado:** seis sectores intervenidos y recorrido automatizado completo aprobado.

## Criterio y protección

La inspección en Game View mostró que los edificios, el cielo y la profundidad existentes ya tienen buena calidad. La renovación se concentró en relaciones entre piezas: soportes bajo plataformas elevadas, unión de escombros con estructuras, variación de módulos repetidos y limpieza del espacio de combate. Se evitó llenar los encuadres con decoración adicional.

Se revisó Git antes de editar. Solo se trabajó en `Nivel2_Ciudad`; no se ejecutaron Builders, no se tocó Nivel 1, no se modificaron scripts de gameplay y no se hizo commit. Los recursos `S3_PG_New` y todos los sprites anteriores permanecen sin sobrescribir. Las capturas se tomaron desde `Main Camera` a 640 × 360, proporción 16:9, con copias visuales temporales de Alex y Eva; las copias se eliminaron al salir de Play Mode. El archivo de escena se guardó después de cada sector con la configuración serializada de cámara y Pixel Perfect restaurada.

## Diagnóstico e intervención por sector

| Sector | Lectura previa | Cambios en la escena | Resultado visual |
|---|---|---|---|
| 1. La superficie | El paso elevado de salida tenía losas de lectura clara, pero escasa unión con la calle. | Dos apoyos `S3_PG_43` decorativos, a distintas escalas y valores, bajo la pasarela (x ≈ 66,3 y 73,4). Se ajustó su sorting a `Props:-1` para que se vean detrás de las losas. | La pasarela parece sostenida por restos estructurales sin cerrar la ruta ni cubrir el autobús. |
| 2. Calles abandonadas | El edificio caído sobre el paso estaba bien formado; su extremo derecho podía ganar un apoyo visual. | Un apoyo `S3_PG_43` (x ≈ 168,5) y un escombro `Escombros_01` (x ≈ 169,4) integran cubierta y suelo. | El edificio mantiene su vacío transitable y el soporte se lee como parte de la ruina. |
| 3. Distrito destruido | La azotea larga repetía losas idénticas; el sector ya tenía una mejora inicial documentada. | Dos variantes adicionales en SpriteRenderers decorativos de azotea: `Borde_Concreto_03` (x ≈ 281,5) y `Azotea_Detalle_02` (x ≈ 308,5). Se conservan los cuatro reemplazos y dos escombros de la fase anterior. | La línea superior varía sin cambiar la silueta general ni las plataformas funcionales. |
| 4. Acceso a la autopista | La pasarela industrial se leía como un tablero suspendido sobre un espacio muy abierto. | Dos apoyos decorativos `S3_PG_43` (x ≈ 440,5 y 449,5), escalados y oscurecidos, detrás del tablero. | Las partes superiores y el suelo comparten una estructura visual. La rampa cooperativa conserva su protagonismo. |
| 5. Autopista destruida | Diez fachadas `S3_PG_21` bajo la calzada tenían un ritmo idéntico. | Cinco fachadas alternas se espejaron y atenuaron (x ≈ 492, 516, 540, 564 y 588); un `Escombros_02` bajo el plano de personajes ancla el tramo central (x ≈ 542,5). | La repetición se reduce sin tapar el horizonte ni convertir los huecos en falsas superficies. |
| 6. Alfa | El centro de la arena necesita aire para el jefe; parte del escombro de primer plano quedaba aislado a la derecha. | `S1_FG_05` se acercó al montón derecho (x 622 → 624,5); la fachada de fondo en x ≈ 620 se espejó y atenuó; `Escombros_03` completa el grupo en x ≈ 626,6. | El borde derecho tiene una masa ambiental más coherente y el centro sigue despejado. Alfa y sus componentes no se tocaron. |

Los módulos añadidos están agrupados como `Arte_Visual_Revision_N2` dentro de `Environment` o `Boss Arena`. Todos son visuales: `Transform` y `SpriteRenderer`, sin `Collider2D`, `MonoBehaviour` o capa de juego. Los únicos objetos existentes movidos o retocados fueron SpriteRenderers puramente decorativos, comprobados antes de cada cambio. No se alteraron colisiones, puzles, enemigos, derrumbes ni rutas.

## Recursos

**Nuevos recursos generados en esta pasada:** ninguno. Las seis composiciones podían mejorarse con la biblioteca de sprites existente y el paquete previo de 12 sprites transparentes en `Assets/Art/Nivel2_Ciudad/Piezas/S3_PG_New/`. Se reutilizaron `S3_PG_43`, `Borde_Concreto_03`, `Azotea_Detalle_02` y `Escombros_01/02/03`. Las vigas nuevas permanecen sin colocar porque competirían con fachadas y pilares ya presentes. Los ajustes de importación del paquete previo (PPU 64, Point, alfa, sin mipmaps) se conservaron.

## Comparación de Game View

Cada par usa el mismo encuadre de cámara. Las referencias de Alex y Eva mantienen la escala de sus prefabs. Humo, animaciones y luz dinámica pueden variar entre capturas; las diferencias intencionales se describen arriba.

| Sector | Antes | Después |
|---|---|---|
| 1, salida | ![Sector 1 antes](Visual_Reference/Nivel2_Renovacion/Antes/S1_salida.png) | ![Sector 1 después](Visual_Reference/Nivel2_Renovacion/Despues/S1_salida.png) |
| 2, edificio | ![Sector 2 antes](Visual_Reference/Nivel2_Renovacion/Antes/S2_edificio.png) | ![Sector 2 después](Visual_Reference/Nivel2_Renovacion/Despues/S2_edificio.png) |
| 3, azotea | ![Sector 3 antes](Visual_Reference/Nivel2_Renovacion/Antes/S3_azotea.png) | ![Sector 3 después](Visual_Reference/Nivel2_Renovacion/Despues/S3_azotea.png) |
| 4, pasarela | ![Sector 4 antes](Visual_Reference/Nivel2_Renovacion/Antes/S4_rampa.png) | ![Sector 4 después](Visual_Reference/Nivel2_Renovacion/Despues/S4_rampa.png) |
| 5, autopista | ![Sector 5 antes](Visual_Reference/Nivel2_Renovacion/Antes/S5_final.png) | ![Sector 5 después](Visual_Reference/Nivel2_Renovacion/Despues/S5_final.png) |
| 6, arena | ![Sector 6 antes](Visual_Reference/Nivel2_Renovacion/Antes/S6_arena.png) | ![Sector 6 después](Visual_Reference/Nivel2_Renovacion/Despues/S6_arena.png) |

Hay además dos encuadres por sector en `Docs/Visual_Reference/Nivel2_Renovacion/Antes/` y `Despues/`, y una vista central adicional de la autopista después de la intervención.

## Continuidad y límites

La transición visual mantiene el cielo rojo como hilo común: salida del búnker con primeros apoyos de ruina, calles con arquitectura más densa, edificio interior del Sector 3, pasarela industrial del Sector 4, carretera elevada más abierta y arena despejada para Alfa. Los módulos reciclados cambian de tamaño, valor y contexto; no se repite una misma composición completa.

## Validación final

- Edit Mode `CityLevelSceneTests.Art_HasNoMissingSprites_AndUsesTheLevel2Pieces`: **1/1 aprobado**. Todos los SpriteRenderers del nivel conservan una referencia de sprite.
- Play Mode `FullPlaythroughTest.Level2_CanBeCompletedFromStartToFinish_ByTwoPlayers`: **1/1 aprobado en 199,35 s**. Alex y Eva recorrieron el Nivel 2 completo desde la llegada a la superficie hasta el cierre, incluidos los seis sectores, saltos, viga, rampa, derrumbes y Alfa. El bot usa salud elevada y entrada simulada; no mide dificultad normal.
- Consola del Editor al terminar: **0 errores actuales**, sin fallo de compilación. Las seis entradas históricas de errores de `SurfaceArrival` permanecen en el historial, pero no reaparecieron.
- Auditoría de jerarquía: **6 sectores**, **5 grupos** `Arte_Visual_Revision_N2`, **8 objetos decorativos** nuevos y **0 componentes funcionales** en esos grupos. Sector 3 solo necesitó variar sprites existentes. Las copias temporales de Alex y Eva no permanecen en la escena.
- La escena quedó guardada y no está sucia. La cámara Pixel Perfect sigue en **640 × 360**; la posición serializada de `Main Camera` permanece en `(10.078522, 3.9843776, −10)`. Cinemachine puede mover su transformada en memoria durante la actualización del Editor sin alterar el archivo.

**Límites:** las capturas fijas verifican composición y escala, pero no juzgan la dificultad con daño normal ni la estética de cada estado animado de los derrumbes. El Sector 5 tiene además una captura central posterior sin un par previo exacto. Una revisión manual con control real sigue siendo recomendable para ajustes finos de atmósfera y dificultad; el recorrido automatizado confirma continuidad y funcionamiento de la ruta.
