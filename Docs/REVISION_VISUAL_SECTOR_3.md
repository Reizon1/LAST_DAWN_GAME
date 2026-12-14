# Revisión visual — Sector 3, Distrito Destruido

**Escena:** `Nivel2_Ciudad` · **Fecha:** 29/11/2026 · **Estado:** diagnóstico, sin intervención en la escena.

## Alcance y evidencia

La escena se inspeccionó en Unity 6000.3.26f1. La primera captura, a continuación, corresponde al inicio de la ciudad y sirve solo como referencia de estilo. Para esta revisión se añadieron seis capturas del Sector 3 en Play Mode usando `Main Camera`, la relación 16:9 y la resolución de referencia Pixel Perfect de **640 × 360**. Alex y Eva son copias visuales temporales de sus prefabs, sin controles, físicas, combate ni colisiones; sus originales permanecieron en su posición. Las capturas representan encuadres de referencia, no una partida continua.

![Game View real de Nivel2_Ciudad; encuadre fuera del Sector 3](SECTOR_3_GAME_VIEW.png)

La captura inicial muestra cielo rojo dominante, siluetas urbanas en varios planos y calzada oscura. Su aviso de resolución impar interna no aparece en las seis capturas nuevas, renderizadas a 640 × 360 desde la cámara del juego.

## Seis capturas de referencia y evaluación directa

### 1. Calle de aproximación

![Calle de aproximación](Visual_Reference/Sector_3/01_calle_aproximacion.png)

La calle tiene excelente lectura de tres planos: calzada oscura, fachadas recortadas y horizonte incendiado. Las roturas de los edificios varían lo suficiente para que la repetición modular no domine este encuadre. Alex y Eva se leen bien ante los volúmenes próximos. **Acción:** conservar composición, paleta y densidad; revisar únicamente que el vehículo y el Slime no se pierdan durante el movimiento real.

### 2. Socavón tóxico

![Socavón tóxico](Visual_Reference/Sector_3/02_socavon_toxico.png)

El corte del suelo y el vacío central se reconocen con claridad. El verde tóxico está concentrado en el fondo; las plataformas sobre el hueco se distinguen, aunque sus bordes cálidos se acercan al valor de los edificios. **Acción:** priorizar una mejora discreta de lectura de plataformas débiles y borde de caída en movimiento. El efecto tóxico ya tiene identidad cromática propia; no requiere reemplazo integral.

### 3. Entrada al edificio

![Entrada al edificio](Visual_Reference/Sector_3/03_entrada_edificio.png)

La fachada derruida, el gran vano y los forjados expuestos forman una arquitectura coherente, muy superior a la hipótesis inicial de un bloque sin detalle. El umbral es claro por contraste, aunque la zona inmediatamente bajo la fachada es oscura. **Acción:** conservar la fachada y el fondo; estudiar solo un acento suave de luz o polvo en el umbral si las pruebas de juego muestran que la entrada se pierde.

### 4. Interior y ascenso vertical

![Interior y ascenso vertical](Visual_Reference/Sector_3/04_interior_ascenso.png)

La sección interior combina muros rotos, ventanas, escaleras y plataformas con buena profundidad. Los personajes mantienen escala coherente en distintos niveles. No se observa un vacío decorativo grave: el supuesto déficit del ascenso del diagnóstico inicial queda descartado. **Acción:** preservar el detalle existente; verificar en Play Mode que los bordes de plataformas estables y débiles se diferencien durante el salto.

### 5. Azotea

![Azotea](Visual_Reference/Sector_3/05_azotea.png)

La línea superior es larga y bastante regular, pero sus fracturas y el interior visible bajo el techo compensan la repetición. Alex y Eva se leen contra el cielo. **Acción:** introducir pocas variantes de borde o rotura solo si la cámara en desplazamiento revela un patrón; no reconstruir la cubierta.

### 6. Rampa rota y salida

![Rampa rota y salida](Visual_Reference/Sector_3/06_rampa_salida.png)

La diagonal descendente de la ruina dirige la mirada hacia la derecha y enlaza bien con la calle. La grúa, las siluetas profundas y la fachada cercana aportan una salida reconocible. Los personajes se ven a escala correcta en el suelo. **Acción:** conservar silueta y profundidad; comprobar en partida si los siete tramos jugables coinciden visualmente con los bordes que el jugador interpreta como apoyos.

## Lectura del escenario actual

**Recorrido confirmado por jerarquía y datos de escena:** calle destruida (x ≈ 182–246), socavón tóxico (246–256), entrada al edificio (256), pasillo y sótano alternativo, ascenso vertical (≈ 282–300), azotea (y ≈ 14), rampa rota de siete tramos y acceso final (≈ 340–352). Estas coordenadas describen la estructura existente; no constituyen una validación visual de saltos o lectura en Game View.

El sector tiene una buena secuencia dramática: encuentros en calle, colapso, cambio de cota y salida por arriba. El edificio principal tiene una planta jugable clara, con pasillo, viga cooperativa, sótano, hueco vertical y azotea. La ciudad del encuadre capturado ya establece una paleta fuerte de rojo, naranja, carbón y hormigón. Conviene conservar esa identidad y hacer que el edificio principal destaque por silueta, fractura y luz interior, sin depender solo de piezas repetidas.

### Jerarquía técnica observada en el Editor

| Grupo | Composición observada |
|---|---|
| `Environment` | 29 hijos directos: suelo y socavón con colisión y relleno, calle bajo la rampa, construcción final con `BoxCollider2D`, módulos `S3_PG`, dos barriles con `Light2D` y `LightFlicker`. El suelo reutiliza numerosas piezas `S2_PG`. |
| `Platforms` | 20 hijos: seis plataformas de ascenso, siete `Rampa_Tramo_*` con `BoxCollider2D` y siete visuales alternados `S3_PG_14`/`16`. Las plataformas regulares contienen `Superficie`. |
| `Obstacles` | 11 hijos: vehículos/restos `S1_FG_01`, `S2_PG_39`, escombros que ocultan un Slime y módulos `S3_PG`; varios tienen `BoxCollider2D`. |
| `Enemies` | Tres Slime y un Bat, con `Rigidbody2D`, `BoxCollider2D`, salud y controladores; tres disparadores `EnemyGroup` con `BoxCollider2D`. Prefabs base en `Assets/Prefabs/Enemies/Nivel2/`. |
| `Collapse Systems` | Columna con `ProximityCollapse`, `StructureWarning` y pieza con `DrivenMotion`; cuatro plataformas con `WeightCollapsePlatform`, `PlatformEffector2D` y aviso; socavón con `ToxicPool`, líquido, manchas, burbujas, vapor y luz. |
| `Interactions` | Grupo presente, sin hijos directos. La interacción de la viga está dentro del edificio. |
| `Edificio_Derrumbado` | 54 hijos directos: interior, fachada y techos con colisión, 11 `Losa_Pasillo_*`, suelos y sótano, bloque derecho, dos luces, 15 módulos `S3_PG_30` de azotea, `Fondo_Edificio_Derrumbado`, apoyos y escombros del umbral. `Viga_Cooperativa` contiene viga, dos puestos y barra; usa `BeamGate` y `StructureWarning`. |

**Recursos identificados:** módulos en `Assets/Art/Nivel2_Ciudad/Piezas/S3_PG/`, suelo compartido `S2_PG`, `BG_Edificio_Derrumbado.png`, FX de residuo, burbuja, vapor y humo en `Assets/Art/Nivel2_Ciudad/FX/`, además de sprites y animaciones de Slime y Bat. La escena contiene estos objetos; el código de `CitySectors.S3.cs` sirve para entender su intención, pero **no debe ejecutarse como fuente de verdad ni regenerar la escena editada a mano**.

## Problemas y riesgos visuales

1. **Prioridad real: lectura jugable.** En el socavón y ascenso, algunos apoyos se acercan en color y valor al fondo arquitectónico. Hace falta comprobarlos en movimiento antes de retocar contraste o avisos.
2. **Repetición localizada.** La azotea y el suelo muestran ritmo modular, pero en las capturas no perjudica gravemente la composición. Bastan variantes puntuales si el desplazamiento de cámara evidencia el patrón.
3. **Concordancia entre forma y colisión.** La rampa tiene una diagonal visual fuerte. Es necesario verificar que los tramos y huecos aparentes corresponden a las superficies reales de salto; la captura fija no demuestra esto.
4. **Entrada oscura.** Puede requerir una guía luminosa tenue, sujeta a una prueba real de navegación.

La necesidad de rehacer el edificio principal, añadir grandes fondos nuevos o llenar un supuesto vacío del ascenso **no quedó respaldada por las imágenes**.

## Conservar

- La paleta de atardecer y la profundidad de la ciudad, la silueta oscura del suelo y el contraste cálido/frío.
- El recorrido calle → socavón → edificio → azotea → rampa, la ruta alternativa del sótano y los hitos mecánicos.
- Los prefabs, colliders, avisos y recursos FX existentes; cualquier mejora visual debe ajustarse a sus límites actuales.
- `BG_Edificio_Derrumbado`, los apoyos del umbral, las luces interiores y la arquitectura rota: las capturas confirman que ya forman un conjunto coherente.

## Mejorar o crear — prioridad artística

| Prioridad | Recurso | Propósito |
|---|---|---|
| Alta, condicionada a Play Mode | Variación ligera de valores o señal visual en bordes de plataformas débiles | Aclarar apoyos sobre el socavón y en el ascenso si se confunden en movimiento. |
| Alta, condicionada a Play Mode | Ajuste visual de tramos `S3_PG_14`/`16` | Alinear la lectura de la rampa con sus superficies jugables si aparece ambigüedad. |
| Media | Dos o tres variantes de borde `S3_PG_30` y losa | Reducir el patrón de azotea sin rehacerla. |
| Baja | Luz o polvo sutil en el umbral | Guiar la entrada si se pierde al jugar. |

Los recursos nuevos deberían respetar la cuadrícula, tamaño de píxel, contorno, dirección de luz y rango de valores de los sprites actuales. Crear variantes en la misma familia antes de introducir un edificio de estilo ajeno.

## Propuesta de composición

1. **Calle y fondos:** preservar las siluetas, el contraluz y la densidad actuales. No se justifica producir otro edificio de fondo.
2. **Socavón y ascenso:** conservar la arquitectura y el verde tóxico. Ajustar únicamente el contraste funcional de apoyos si la prueba en movimiento lo exige.
3. **Edificio principal:** conservar fachada, interior y roturas; estudiar un acento tenue en el umbral y unas pocas variantes de borde en azotea.
4. **Rampa y salida:** conservar la diagonal y la profundidad. Corregir solo las piezas que aparenten una superficie distinta de su colisión real durante el juego.

## Plan recomendado antes de implementar

1. Recorrer en Play Mode el socavón, ascenso y rampa, observando saltos, avisos y correspondencia entre arte y colisiones.
2. Si hay confusión real, preparar una pequeña hoja de variantes de borde y contraste compatibles con los sprites actuales.
3. Revisar las variantes en movimiento antes de ampliar la producción de arte. Mantener la arquitectura, fondos y composición existentes.

**Límite del informe:** las seis capturas muestran encuadres fijos con copias visuales de los personajes; no prueban navegación, combate ni la cámara siguiendo una partida completa. Las imágenes se obtuvieron mediante `capture game_view` con fuente `camera:Main Camera` en Play Mode, a 640 × 360. Tras salir de Play Mode, se eliminaron las copias y se restituyó la posición serializada de edición de `Main Camera` (10.078522, 3.9843776, −10); Cinemachine puede volver a desplazar su transformada en memoria durante la actualización del Editor. El conteo de jerarquía (1364), la configuración Pixel Perfect, las posiciones originales de Alex y Eva y el SHA-256 del archivo de escena coinciden con los valores registrados. No se guardó ni descartó la escena y no se ejecutaron Builders.

## Paquete inicial implementado — 29/11/2026

Se generaron 12 PNG transparentes en `Assets/Art/Nivel2_Ciudad/Piezas/S3_PG_New/`: tres `Borde_Concreto`, dos `Plataforma_Destruida`, tres `Escombros`, dos `Viga_Rota` y dos `Azotea_Detalle`. Son variantes nuevas; los archivos `S3_PG` originales siguen intactos. Cada sprite se importó como Sprite único, PPU 64, filtro Point, alfa de transparencia, sin mipmaps y sin compresión. Los tamaños finales van de 70 × 220 para vigas a 186 × 70 para bordes; las plataformas son 161 × 74.

La integración es deliberadamente pequeña: tres SpriteRenderers de azotea del `Edificio_Derrumbado` (x ≈ 260,5; 272,5; 305,5) usan `Borde_Concreto_02`, `Borde_Concreto_01` y `Azotea_Detalle_01`. Una plataforma estable del ascenso (x ≈ 293,6) usa `Plataforma_Destruida_01`. `Environment/Arte_Nuevo_S3_Visual` contiene dos escombros decorativos en x ≈ 270,7 y 335,5. Las demás variantes están importadas y disponibles para ampliar el paquete tras nuevas pruebas. No se añadieron colliders, scripts ni cambios de ruta.

| Zona después de integrar | Game View 640 × 360 | Evaluación |
|---|---|---|
| Ascenso | ![Ascenso con plataforma nueva](Visual_Reference/Sector_3/07_integracion_ascenso.png) | La plataforma nueva destaca levemente sin ocultar a Eva ni cerrar el salto. |
| Azotea | ![Azotea con variantes](Visual_Reference/Sector_3/08_integracion_azotea.png) | La interrupción del patrón es discreta; la silueta general permanece. |
| Salida | ![Salida con escombros decorativos](Visual_Reference/Sector_3/09_integracion_salida.png) | El escombro queda subordinado a la ruta y no tapa a los personajes. |

**Validación:** `Main Camera` y Pixel Perfect quedaron serializados con sus valores anteriores (640 × 360 de referencia); Alex y Eva originales no se movieron. El grupo nuevo contiene cero colliders y cero `MonoBehaviour`. Se guardó la escena con los cambios visuales. La consola conserva tres errores previos de `SurfaceArrival`/`UI_Nivel2` al entrar en Play Mode; reaparecieron durante la comprobación y no provienen de los sprites nuevos. Queda pendiente una pasada completa de juego para juzgar la lectura durante el movimiento.
