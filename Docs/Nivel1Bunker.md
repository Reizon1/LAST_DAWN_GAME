# LAST DAWN
## Diseño de nivel 1: El búnker

**Documento de diseño del nivel**

| Característica | Definición |
|---|---|
| Nombre | Nivel 1 — El búnker |
| Género | Acción, plataformas y exploración 2D |
| Motor | Unity 6 — URP |
| Estilo | Pixel art detallado / Hi-Bit |
| Cámara | Desplazamiento lateral 2D |
| Jugadores | 2 jugadores en cooperativo local |
| Personajes | Alex y Eva |
| Ambientación | Búnker militar subterráneo abandonado y deteriorado |
| Enemigos | Ratas mutadas y cucarachas gigantes |
| Jefe | Ninguno |
| Duración estimada | 10–15 minutos, pendiente de ajustar durante las pruebas |
| Objetivo | Escapar del búnker y llegar a la superficie |

---

## Estado del documento y decisiones cerradas (revisión de noviembre de 2026)

**Convención de estados.** DEFINIDO: decisión cerrada, se implementa tal cual. PROVISIONAL: valor de partida para el prototipo, se ajusta con pruebas (siempre en ScriptableObjects, nunca fijo en el código). PENDIENTE: no se implementa hasta que se decida.

| # | Tema | Decisión | Estado |
|---|---|---|---|
| 1 | Puzle cooperativo de la sección 4 | Ambos jugadores mantienen pulsado «interactuar» a la vez; una barra de progreso compartida se completa en 3 s. Si cualquiera suelta el botón o se aleja, el progreso vuelve a cero. | DEFINIDO (3 s provisional) |
| 1b | Puzle final de la sección 6 | Mecanismo de contrapeso con papeles distintos: Eva mantiene la placa de presión, Alex acciona la palanca, la puerta se abre y hay una ventana de escape (ver sección 6). | DEFINIDO (tiempos provisionales) |
| 2 | Controles | Dos jugadores en el mismo teclado, sin mandos. Ver sección 11. | DEFINIDO (teclas reasignables) |
| 3 | Ataques de Eva en el prototipo | Solo tajo horizontal (suelo y aire). Tajo ascendente y ataque fuerte quedan fuera del prototipo. | DEFINIDO |
| 4 | Pistola de Alex | Munición infinita, sin recarga, solo dispara en horizontal hacia donde mira. | DEFINIDO |
| 5 | Vida y reinicio | Se mantienen las reglas actuales: 100 de vida, reinicio completo del nivel y sin checkpoints. No se añade interruptor de checkpoints. | DEFINIDO |
| 6 | Huecos en la sección 2 | Eliminados. La sección 2 no tiene huecos ni abismos. | DEFINIDO |
| 7 | HUD y pantallas | Definición mínima. Ver sección 13. | DEFINIDO |
| 8 | Resolución y escala | 640×360 px de referencia, 32 píxeles por unidad. Ver sección 12. | DEFINIDO |
| 9 | Agacharse (revisión de noviembre de 2026) | Ambos pueden agacharse (mantener) y caminar agachados, más despacio y sin saltar. Alex dispara agachado (S + F) en horizontal a ras de los enemigos bajos, porque de pie las balas pasan por encima de ratas y cucarachas. | DEFINIDO (detalles provisionales) |

---

# 1. Concepto general del nivel

El primer nivel de *Last Dawn* funciona como introducción al mundo, los personajes y las mecánicas principales del juego.

Alex y Eva despiertan de su criostasis después de diez años. El búnker militar donde permanecían se encuentra gravemente deteriorado. Los sistemas eléctricos fallan, las instalaciones están parcialmente destruidas y las comunicaciones no funcionan.

Ambos deben explorar las instalaciones, descubrir qué está sucediendo y encontrar una salida hacia la superficie.

Durante el recorrido aprenderán a utilizar sus armas, superar obstáculos, combatir enemigos y resolver situaciones que requieren cooperación.

El nivel termina cuando consiguen abrir una salida de emergencia y descubren el estado del mundo exterior.

**La idea principal del nivel es enseñar al jugador que Alex y Eva necesitan trabajar juntos para sobrevivir.**

# 2. Estructura general del nivel

El nivel estará dividido en seis secciones jugables y narrativas.

| Sección | Nombre | Contenido principal |
|---|---|---|
| 1 | El despertar | Cinemática inicial y presentación de personajes. |
| 2 | Instalaciones dañadas | Exploración, movimiento y plataformas. |
| 3 | Primer contacto | Introducción de enemigos y combate. |
| 4 | Sistemas de seguridad | Primer puzle cooperativo. |
| 5 | Colapso del búnker | Secuencia de escape y obstáculos. |
| 6 | Salida a la superficie | Ascensor de emergencia y revelación del exterior. |

El recorrido mantiene la perspectiva lateral durante todo el nivel. La última sección incorpora una breve subida en ascensor de emergencia, pero sin convertir el escenario en un nivel de desplazamiento vertical.

---

# 3. Desarrollo detallado de las secciones

## SECCIÓN 1 — El despertar

**Objetivo:** presentar a Alex, Eva y la situación inicial del búnker.

### Escena inicial

El juego comienza con una pantalla completamente oscura.

Se escuchan:
- Alarmas de emergencia.
- Interferencias eléctricas.
- Sonidos de maquinaria averiada.
- Un sistema informático emitiendo advertencias.

Poco a poco aparecen imágenes de las instalaciones militares.

La cámara muestra dos cápsulas de criostasis.

Una terminal presenta información:

- Proyecto de preservación humana.
- Estado de criostasis: interrumpido.
- Tiempo transcurrido: 10 años.
- Sistemas críticos: dañados.
- Comunicaciones: sin conexión.

Primero despierta Alex. Su cápsula se abre y el personaje recupera la conciencia.

Posteriormente despierta Eva.

La cámara muestra brevemente cómo ambos intentan comprender lo que está ocurriendo.

### Inicio del control

Después de la cinemática, el jugador toma el control.

Los personajes se encuentran en la sala de criostasis.

### Elementos del escenario

- Cápsulas de criostasis.
- Camillas médicas.
- Terminales militares.
- Cables eléctricos.
- Luces de emergencia.
- Cristales rotos.
- Tuberías.
- Paneles de control averiados.

### Tutorial

Aquí se enseñan los controles básicos:

- Caminar.
- Saltar.
- Atacar.
- Interactuar con elementos del escenario.

No se deben introducir enemigos todavía.

La intención es que el jugador se familiarice con ambos personajes.

---

## SECCIÓN 2 — Instalaciones dañadas

**Objetivo:** enseñar el desplazamiento y la exploración del entorno.

Alex y Eva abandonan la sala de criostasis y avanzan por los pasillos del búnker.

Las instalaciones están deterioradas y algunas zonas se encuentran parcialmente destruidas.

### Distribución del escenario

**Zona A: Pasillo médico**

Elementos:
- Camillas volcadas.
- Puertas automáticas averiadas.
- Luces parpadeantes.
- Equipamiento médico abandonado.
- Cables en el suelo.

Obstáculos:
- Escombros que obligan a saltar.
- Tuberías que dificultan el paso.
- Pequeñas plataformas elevadas.

**Zona B: Pasillo de mantenimiento**

Los personajes llegan a una zona más industrial.

Elementos:
- Generadores.
- Tuberías grandes.
- Conductos de ventilación.
- Paneles eléctricos.
- Estructuras metálicas.

Obstáculos:
- Tuberías caídas.
- Plataformas elevadas de aspecto dañado (estáticas y seguras, sobre un suelo continuo).
- Vapor procedente de conductos averiados.

Aquí se puede introducir un pequeño salto entre plataformas elevadas, siempre sobre suelo sólido, para enseñar mejor las mecánicas. En la sección 2 no hay huecos ni abismos: no se puede caer.

Todavía no necesitamos puzles complejos.

La sección 2 termina en la mampara de mantenimiento, una puerta industrial parcialmente abierta al final de esta zona. Hasta ese punto no se oyen ni aparecen criaturas.

---

## SECCIÓN 3 — Primer contacto

**Objetivo:** introducir el combate y los primeros enemigos.

Alex y Eva llegan a un sector de mantenimiento donde comienzan a escuchar ruidos extraños.

Se observan restos de animales, marcas en las paredes y movimientos entre los escombros.

Poco después aparecen las primeras criaturas mutadas.

**Inicio de la sección:** la sección 3 empieza al cruzar la mampara de mantenimiento. En ese punto baja el sonido de la maquinaria y se oyen los primeros ruidos entre los escombros. En el primer tramo solo se ven restos de animales y marcas en las paredes. Las primeras ratas aparecen después de ese tramo, nunca en la entrada. La posición exacta se fijará al construir el mapa.

### Enemigo 1: Ratas mutadas

Características:
- Tamaño superior al de una rata normal.
- Movimiento rápido.
- Apariencia deteriorada y agresiva.
- Ataques mediante mordidas.

Comportamiento:
- Se acercan al jugador.
- Intentan morderlo.
- Reciben daño de las armas.
- Mueren cuando su vida llega a cero.

Su función es introducir enemigos sencillos y enseñar al jugador a combatir.

### Enemigo 2: Cucarachas gigantes

Características:
- Tamaño considerablemente mayor que una cucaracha normal.
- Exoesqueleto resistente.
- Movimiento más lento que las ratas.
- Apariencia desagradable y mutada.

Comportamiento:
- Se aproximan a los personajes.
- Atacan mediante mordidas o embestidas cortas.
- Pueden soportar más daño que las ratas.

Su función es enseñar que no todos los enemigos se comportan igual.

### Armas de los protagonistas

**Alex — Pistola de plasma**

- Ataque a distancia.
- Dispara proyectiles de energía.
- Munición infinita y sin recarga.
- Dispara solo en horizontal, en la dirección en la que mira (sin apuntado diagonal ni vertical por ahora).

**Eva — Katana**

- Ataque cuerpo a cuerpo.
- Tajo horizontal (en el suelo y en el aire). Es el único ataque del prototipo.
- Alcance corto.
- Requiere acercarse al enemigo.

En esta sección el jugador aprende las diferencias entre ambos estilos de combate.

### Distribución de enemigos

No recomiendo llenar el escenario de criaturas.

La aparición será progresiva:

1. Primer encuentro con unas pocas ratas.
2. Segundo encuentro con cucarachas gigantes.
3. Encuentro combinado con ambos tipos de enemigos.

Así enseñamos las mecánicas sin saturar al jugador durante el tutorial.

---

## SECCIÓN 4 — Sistemas de seguridad

**Objetivo:** introducir una situación que solamente puede resolverse mediante cooperación.

Alex y Eva llegan a una enorme compuerta militar que bloquea el acceso al siguiente sector.

La puerta está bloqueada debido a un fallo eléctrico.

A un lado hay un panel de control y al otro una palanca de accionamiento manual.

### Elementos del puzle

- Puerta blindada.
- Panel eléctrico.
- Palanca mecánica.
- Cables dañados.
- Luces indicadoras.
- Sistema de seguridad.

### Resolución

1. Alex se aproxima al panel eléctrico y Eva a la palanca mecánica.
2. Ambos mantienen pulsado el botón de interactuar a la vez.
3. Mientras los dos lo mantienen, una barra de progreso compartida avanza durante 3 segundos (valor provisional). Alex restablece la alimentación y Eva acciona la palanca.
4. Si cualquiera suelta el botón o se aleja de su mecanismo, el progreso vuelve a cero, sin ninguna penalización.
5. Al completarse la barra, la compuerta comienza a abrirse.
6. Los dos pueden continuar hacia el siguiente sector.

La intención es que los jugadores tengan que coordinarse.

**Regla de diseño:** la compuerta no debe poder abrirse utilizando únicamente a uno de los personajes.

Este puzle representa por primera vez el pilar central del juego: ambos protagonistas se necesitan.

---

## SECCIÓN 5 — Colapso del búnker

**Objetivo:** generar tensión y preparar la salida hacia la superficie.

Después de atravesar la compuerta, los sistemas del búnker comienzan a fallar de forma más grave.

Se activan las alarmas.

Una terminal emite una advertencia:

**INTEGRIDAD ESTRUCTURAL COMPROMETIDA.**

El búnker comienza a colapsar.

### Desarrollo de la secuencia

Los personajes deben avanzar mientras las instalaciones se derrumban.

Obstáculos:

- Fragmentos del techo que caen.
- Tuberías que se desprenden.
- Plataformas que se rompen.
- Suelo destruido.
- Vapor de tuberías dañadas.
- Puertas que fallan.
- Escombros que bloquean parcialmente el recorrido.

### Gameplay

Esta sección debe ser más dinámica que las anteriores.

Los jugadores tendrán que:
- Correr.
- Saltar.
- Esquivar derrumbes.
- Coordinar sus movimientos.
- Evitar caer en los huecos.

No introduciría enemigos nuevos durante esta secuencia. El peligro principal debe ser el propio búnker.

La intención es que el jugador sienta que permanecer allí es cada vez más peligroso.

### Transición narrativa

Alex y Eva consiguen llegar al sector de evacuación militar.

Encuentran el acceso a un ascensor de emergencia que conduce a la superficie.

---

## SECCIÓN 6 — Salida a la superficie

**Objetivo:** cerrar el nivel y revelar el mundo después de la guerra.

Esta será la última sección del primer nivel y uno de sus momentos visualmente más importantes.

### A. Ascensor de emergencia

Los protagonistas entran en un ascensor de emergencia, un montacargas militar integrado en un hueco de evacuación.

La subida es breve y funciona como un momento de respiro y tensión antes de la revelación del exterior.

Funcionamiento:

- La cabina arranca automáticamente cuando **ambos** personajes están dentro.
- Los jugadores mantienen el control dentro de la cabina durante toda la subida.
- No hay enemigos, obstáculos ni daño durante el trayecto.
- Al llegar arriba, la cabina se detiene con una última sacudida y las puertas se abren frente a la puerta blindada.

Para mantener la identidad del juego:

- La cámara continúa siendo lateral 2D y sigue el movimiento de la cabina.
- La subida es el único momento de desplazamiento ascendente del nivel.
- No se convierte el escenario en un nivel de desplazamiento vertical.

### Elementos del escenario

- Cabina metálica industrial con puertas dobles de seguridad.
- Hueco de evacuación con estructuras metálicas.
- Tuberías y cables colgantes.
- Paredes de hormigón reforzado.
- Luces de emergencia rojas y amarillas.
- Panel de control del ascensor con luces indicadoras.

### Ambientación durante la subida

Aunque los protagonistas están cerca de escapar, el trayecto debe transmitir que el búnker sigue deteriorándose:

- Sacudidas leves de la cabina y de la cámara.
- Chispas eléctricas en cables y rieles.
- Luz parpadeante.
- Alarmas y sonidos del búnker alejándose a sus espaldas.
- Crujidos metálicos de la maquinaria del ascensor.

### B. Llegada a la puerta blindada

Finalmente, Alex y Eva llegan a la última puerta.

Esta es una enorme compuerta militar motorizada que separa el búnker de la superficie.

La puerta está bloqueada.

A un lado hay un panel eléctrico y un mecanismo manual.

### Interacción cooperativa final: mecanismo de contrapeso

Sustituye al puzle anterior, que repetía la mecánica de la sección 4 (decisión del usuario, noviembre de 2026). Cada protagonista tiene un papel distinto:

1. **Eva activa la placa de presión.** Al colocarse encima, la placa se hunde y el contrapeso empieza a alinearse (1,2 s, provisional). Eva debe permanecer sobre la placa para mantener el mecanismo estabilizado.
2. **Alex acciona la palanca** con su botón de interactuar (E), manteniéndolo 1 s (provisional). La palanca solo cede con la placa pulsada y el contrapeso alineado; si no, no se mueve y aparece un aviso. Si Alex suelta antes de tiempo, la palanca vuelve arriba.
3. **La puerta blindada se levanta** (cerrada → abriéndose → abierta, 3 s provisional) mientras las cadenas, la polea y el contrapeso se mueven. Si Eva abandona la placa antes de que la puerta se abra del todo, el contrapeso cede, la puerta se cierra y el mecanismo vuelve al inicio.
4. **Escape cooperativo.** Abierta del todo, la puerta queda bloqueada durante una ventana de 10 s (provisional), con aviso de cierre en los 3 s finales. Si los dos la atraviesan, empieza la cinemática de apertura. Si no, la puerta se cierra, quien esté bajo la puerta o al otro lado vuelve al interior y el mecanismo se reinicia; el puzle se puede repetir.

Los tiempos están en `CounterweightPuzzleConfig`. Estados: inactivo, placa activada, palanca accionada, puerta abriéndose, puerta abierta (escape), puerta cerrándose y completado.

### C. Cinemática de apertura

Empieza cuando Alex y Eva atraviesan la puerta abierta. En este momento se interrumpe temporalmente el control del jugador.

La cámara muestra los mecanismos de la puerta.

Se escuchan sonidos metálicos y maquinaria pesada.

Comienza a entrar luz desde el exterior.

La cámara cambia de encuadre y muestra las siluetas de Alex y Eva frente a la salida.

### D. Revelación del exterior

La puerta termina de abrirse.

La cámara muestra el exterior progresivamente.

Los protagonistas descubren una ciudad completamente destruida.

Elementos visuales:

- Edificios derrumbados.
- Vehículos abandonados.
- Calles cubiertas de escombros.
- Señales militares deterioradas.
- Vegetación creciendo entre las ruinas.
- Humo a lo lejos.
- Cielo gris y nublado.

La cámara se aleja para revelar una panorámica de la ciudad.

No debemos mostrar todo de golpe. Queremos que el jugador tenga unos segundos para asimilar lo que está viendo.

### E. Final del nivel

Aparece el título:

**CAPÍTULO 2 — LA CIUDAD MUERTA**

Se guarda automáticamente el progreso y se desbloquea el segundo nivel.

El jugador podrá continuar su aventura en el siguiente escenario.

---

# 4. Diseño visual del búnker

El búnker debe transmitir que fue una instalación militar importante, pero que lleva diez años abandonada y deteriorándose.

### Paleta y ambientación

| Elemento | Tratamiento visual |
|---|---|
| Paredes | Hormigón gris oscuro. |
| Suelos | Metal y hormigón deteriorado. |
| Iluminación | Luces de emergencia rojas y amarillas. |
| Maquinaria | Metal oscuro y desgastado. |
| Paneles | Pantallas con información dañada. |
| Tuberías | Metal oxidado. |
| Elementos eléctricos | Chispas y cables expuestos. |

### Iluminación

Utilizaremos iluminación 2D para reforzar la atmósfera:

- Luces rojas de emergencia.
- Luces parpadeantes.
- Pequeñas fuentes de luz en paneles.
- Zonas oscuras.
- Iluminación ambiental tenue.

En la salida final, el contraste entre el interior oscuro y la luz exterior será especialmente importante.

### Parallax

El escenario tendrá varias capas:

| Capa | Contenido |
|---|---|
| Primer plano | Tuberías, cables y elementos cercanos. |
| Plano principal | Personajes, enemigos, plataformas y objetos interactivos. |
| Fondo cercano | Paredes, maquinaria y estructuras. |
| Fondo lejano | Otros sectores del búnker y siluetas industriales. |

Cada capa se desplazará a una velocidad diferente para crear profundidad.

---

# 5. Personajes y características

### Alex

**Rol:** especialista en ingeniería y tecnología.

**Arma:** pistola de plasma.

**Funciones en el nivel:**
- Activar paneles.
- Manipular sistemas eléctricos.
- Combatir a distancia.
- Participar en mecanismos cooperativos.

### Eva

**Rol:** militar especializada en seguridad y contención.

**Arma:** katana.

**Funciones en el nivel:**
- Combatir cuerpo a cuerpo.
- Accionar mecanismos manuales.
- Participar en mecanismos cooperativos.
- Proteger a ambos personajes durante los encuentros.

### Vida y muerte

Cada personaje comienza con:

- 100 puntos de vida.

Reglas:
- Si uno de los jugadores muere, se reinicia el nivel completo.
- Si uno cae a un abismo, se reinicia el nivel completo.
- No existe sistema de reanimación.
- No hay daño entre jugadores.
- No hay checkpoints de reaparición.

El progreso se guarda automáticamente al completar el nivel.

### Cámara cooperativa

- Hay una sola cámara compartida que sigue a ambos jugadores (punto intermedio entre los dos, con prioridad al que va más adelante).
- Ningún jugador puede salir de la pantalla: la separación máxima entre ambos es la anchura visible (20 unidades con la resolución de referencia de 640×360 px y 32 PPU). El que va adelante se detiene en el borde derecho hasta que el otro se acerque, y el que se queda atrás no puede retroceder más allá del borde izquierdo.
- Quedarse atrás nunca provoca la muerte ni un teletransporte. Solo se reinicia el nivel si alguien muere o cae a un abismo, según las reglas de vida y muerte.
- En los puzles cooperativos (secciones 4 y 6) y en el ascensor, la cámara encuadra de forma fija a ambos jugadores y los mecanismos.
- Los valores concretos (separación, suavizado y encuadre) se ajustarán durante las pruebas.

---

# 6. Distribución conceptual del mapa

Esta es la organización general del escenario. Todavía no representa las dimensiones definitivas ni el mapa de tiles.

```text
                 NIVEL 1 — EL BÚNKER

┌──────────────────────────────┐
│                              │
│       1. SALA DE CRIOSTASIS  │
│                              │
└──────────────┬───────────────┘
               │
               ▼
┌──────────────────────────────┐
│                              │
│     2. PASILLO MÉDICO        │
│                              │
└──────────────┬───────────────┘
               │
               ▼
┌──────────────────────────────┐
│                              │
│     3. MANTENIMIENTO         │
│     Primeros enemigos        │
│                              │
└──────────────┬───────────────┘
               │
               ▼
┌──────────────────────────────┐
│                              │
│     4. SECTOR DE SEGURIDAD   │
│     Puzle cooperativo        │
│                              │
└──────────────┬───────────────┘
               │
               ▼
┌──────────────────────────────┐
│                              │
│     5. ZONA DE COLAPSO       │
│     Secuencia de escape      │
│                              │
└──────────────┬───────────────┘
               │
               ▼
┌──────────────────────────────┐
│                              │
│     6. ASCENSOR DE EMERGENCIA│
│    Subida hacia la superficie│
│                              │
└──────────────┬───────────────┘
               │
               ▼
┌──────────────────────────────┐
│                              │
│     PUERTA BLINDADA          │
│     Cinemática final         │
│                              │
└──────────────┬───────────────┘
               │
               ▼
          SUPERFICIE
       CIUDAD DESTRUIDA
```

---

# 7. Elementos que necesitaremos producir

Esta es la lista de recursos gráficos y elementos que se desprenden del diseño.

| Categoría | Recursos necesarios |
|---|---|
| Personajes | Sprite de Alex y Eva. |
| Animaciones | Caminar, correr, saltar, atacar, recibir daño, morir e interactuar. |
| Enemigos | Rata mutada y cucaracha gigante. |
| Animaciones de enemigos | Movimiento, ataque, daño y muerte. |
| Escenario | Tileset de búnker militar. |
| Decoración | Tuberías, cables, terminales, camillas y maquinaria. |
| Plataformas | Plataformas metálicas, suelos y estructuras destruidas. |
| Interactivos | Paneles, palancas, compuertas, puertas y ascensor de emergencia. |
| Efectos | Chispas, humo, polvo, vapor y escombros. |
| Iluminación | Luces de emergencia y fuentes de luz. |
| Cinemáticas | Despertar y salida a la superficie. |
| Fondo exterior | Ciudad destruida para la revelación final. |

---

# 8. Implementación prevista en Unity 6

No es necesario desarrollar todos estos sistemas ahora, pero conviene saber cómo se representará cada elemento.

| Elemento | Herramienta o sistema |
|---|---|
| Movimiento de personajes | Rigidbody2D y scripts de movimiento. |
| Animaciones | Animator. |
| Enemigos | Scripts de comportamiento e IA básica. |
| Combate | Sistemas de ataque y detección de impactos 2D. |
| Plataformas | Colliders 2D y Rigidbody2D cuando corresponda. |
| Puertas y palancas | Animator e interacciones programadas. |
| Iluminación | URP 2D Lights. |
| Parallax | Sistema de Parallax 2D. |
| Cinemáticas | Timeline y Cinemachine. |
| Ascensor de emergencia | Plataforma móvil con Collider 2D, movimiento por script o Animator y Cinemachine para seguirla. |
| Partículas | Particle System. |
| Guardado | Sistema de progreso de niveles. |
| Entrada para dos jugadores | Input System: un Action Map por jugador sobre el mismo teclado, con teclas reasignables. |
| Resolución píxel perfecto | Pixel Perfect Camera (URP 2D), 640×360 y 32 PPU, compatible con Cinemachine. |
| Interfaz | Canvas de UI: barras de vida, pausa y pantalla de reintento. |
| Valores de equilibrio | ScriptableObjects. Ninguna cifra de juego fija en el código. |

---

# 9. Reglas de diseño que debemos respetar

Para que el primer nivel no crezca innecesariamente, establecemos estas limitaciones:

1. No habrá jefe final en el búnker.
2. Solo aparecerán dos tipos de enemigos: ratas mutadas y cucarachas gigantes.
3. No habrá habilidades especiales para Alex ni Eva.
4. No habrá mejoras de armas ni progresión de estadísticas.
5. No habrá mecánicas de oxígeno, máscaras o consumo de aire.
6. No habrá sistema de reanimación.
7. Si muere cualquiera de los jugadores, se reinicia el nivel.
8. El juego mantendrá su perspectiva lateral 2D.
9. Los puzles importantes deberán aprovechar la cooperación.
10. La salida a la superficie será el cierre narrativo y visual del nivel.
11. La cámara compartida limita la separación entre los jugadores; quedarse atrás nunca provoca la muerte.
12. La sección 2 no contiene huecos ni abismos.
13. El prototipo solo incluye el tajo horizontal de Eva; el tajo ascendente y el ataque fuerte no se implementan hasta nueva decisión.

---

# 10. Resultado esperado del nivel 1

Cuando el jugador complete este nivel, deberá haber aprendido:

- Cómo controlar a Alex y Eva.
- Cómo moverse y saltar.
- Cómo utilizar sus armas.
- Cómo combatir enemigos.
- Cómo interactuar con el escenario.
- Cómo resolver obstáculos cooperativos.
- Que ambos personajes son necesarios para progresar.

Pero, sobre todo, deberá terminar con una pregunta en la cabeza:

**¿Qué ocurrió con el mundo durante los diez años que estuvieron dormidos?**

La revelación de la ciudad destruida prepara al jugador para el segundo nivel: **La ciudad muerta**.

---

## 11. Controles (teclado compartido, sin mandos)

Los dos jugadores usan el mismo teclado. Alex es el jugador 1 y Eva la jugadora 2. Las teclas son una propuesta de partida y deben poder reasignarse.

| Acción | Alex (jugador 1) | Eva (jugador 2) |
|---|---|---|
| Mover izquierda / derecha | A / D | Flecha izquierda / flecha derecha |
| Saltar | Espacio | Enter (derecho) |
| Atacar / Disparar | F (de pie, o agachado con S + F) | L |
| Interactuar (mantener pulsado en los puzles) | E | Mayúsculas derecha |
| Agacharse (mantener) | S | Flecha abajo |
| Pausa | Esc (cualquiera de los dos) | Esc (cualquiera de los dos) |

Reglas:
- No hay botón de correr. Caminar y correr son la misma entrada de movimiento: la animación de caminar se usa al acelerar o a velocidad reducida y la de correr a velocidad máxima (PROVISIONAL).
- Los dos jugadores deben poder mover, saltar, atacar e interactuar a la vez sin interferirse.
- Algunos teclados no registran todas las combinaciones de teclas simultáneas (ghosting). Hay que probar con ambos jugadores corriendo y atacando a la vez antes de cerrar este esquema.
- Modo para un jugador: no se contempla en esta versión; el nivel exige dos jugadores en el mismo teclado.

## 12. Resolución de referencia y escala

| Elemento | Valor |
|---|---|
| Resolución de referencia | 640×360 px (16:9). Se escala a la pantalla solo con múltiplos enteros (1080p = ×3). |
| Pixels Per Unit (PPU) | 32 en todos los sprites. Una unidad de Unity = 32 px = 1 metro del juego. |
| Área visible | 20 × 11,25 unidades. |
| Cámara | Pixel Perfect Camera (URP 2D) con Assets PPU = 32 y Reference Resolution = 640×360, junto con Cinemachine. |
| Filtro de texturas | Point (no filter), sin compresión. |
| Punto de pivote de sprites | Parte inferior central (pies). |
| Alex y Eva | Lienzo de 64×64 px = 2×2 unidades. Personaje de 56 px = 1,75 unidades de alto. |
| Rata mutada | Lienzo de 48×32 px = 1,5×1 unidades. |
| Cucaracha gigante | Lienzo de 64×40 px = 2×1,25 unidades. |
| Tile de escenario | 16×16 px = 0,5 unidades (PROPUESTA). |

Con esta escala la cámara de criostasis (18×8 unidades, 576×256 px) cabe entera en una sola pantalla.

Reglas de pixel art:
- No rotar ni escalar sprites con valores no enteros.
- La cámara se alinea a la rejilla de píxeles.
- Todos los sprites de un personaje comparten el mismo lienzo y el mismo punto de pivote.

PENDIENTE: comportamiento con pantallas que no sean 16:9.

## 13. Interfaz mínima

| Elemento | Definición |
|---|---|
| HUD | Una barra de vida (100 puntos) por jugador: Alex arriba a la izquierda y Eva arriba a la derecha, con su nombre. Sin contador de munición, porque es infinita. |
| Pantalla de reintento | Aparece cuando muere un jugador o cae a un abismo. Opciones: Reintentar (reinicia el nivel completo) y Menú principal. Se navega con arriba/abajo y se confirma con Enter. |
| Pausa | Esc detiene el juego. Opciones: Continuar, Reiniciar nivel y Menú principal. |
| Menú principal | Jugar, Controles (muestra la tabla de la sección 11) y Salir. |
| Título de capítulo | «CAPÍTULO 2 — LA CIUDAD MUERTA» al final del nivel, como ya está definido. |

PENDIENTE: si las cinemáticas se pueden saltar.

## 14. Valores provisionales para el prototipo

Estas cifras NO son decisiones de diseño. Son valores de partida para que el prototipo sea jugable y se ajustan con pruebas. Deben vivir en ScriptableObjects.

| Elemento | Valor provisional |
|---|---|
| Vida de cada jugador | 100 (DEFINIDO) |
| Velocidad al caminar / al correr | 3 / 5,5 unidades por segundo |
| Altura máxima de salto | 2,5 unidades. Los obstáculos de la sección 2 no pasan de 1,5 unidades. |
| Disparo de Alex | 3 disparos por segundo, proyectil a 14 u/s, 10 de daño, desaparece al salir de la pantalla |
| Tajo de Eva | 25 de daño, alcance de unas 1,5 unidades, breve pausa al cortar en el suelo |
| Rata mutada | 30 de vida, 4,5 u/s, mordida de 10 de daño cada 1 s |
| Cucaracha gigante | 80 de vida, 2 u/s, embestida de 15 de daño cada 1,5 s |
| Tras recibir daño | Retroceso corto e invulnerabilidad de 1 s |
| Interactuable de práctica en la sala de criostasis | La terminal principal, que muestra un mensaje breve. Sirve para enseñar «interactuar». |

## 15. Estado del diseño

El concepto y la secuencia principal del nivel 1 quedan definidos. Hay algunos detalles de producción que todavía no debemos inventar ni fijar sin diseñarlos:

- Dimensiones exactas de cada sección.
- Número definitivo de habitaciones y pasillos.
- Alturas y distancias de plataformas.
- Cantidad exacta de enemigos.
- Valores de daño y vida de cada enemigo.
- Duración de las animaciones.
- Diseño definitivo del ascensor y la puerta blindada.
- Elementos interactuables definitivos de las secciones 1 y 2.
- Teclas definitivas tras probar el teclado compartido.
- Ataques extra de Eva (tajo ascendente y ataque fuerte).
- Comportamiento en pantallas que no sean 16:9.
- Si las cinemáticas se pueden saltar.

Estos detalles se establecerán al convertir el diseño conceptual en un mapa de juego.

**Conclusión:** el nivel 1 tiene un recorrido completo: despertar, exploración, aprendizaje, combate, cooperación, escape y descubrimiento del exterior. Ya tenemos una base suficientemente sólida para pasar posteriormente al diseño espacial del búnker y su construcción en Unity 6.