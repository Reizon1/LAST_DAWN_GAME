# LAST DAWN
# NIVEL 2 — LA CIUDAD MUERTA
## SECTOR 6 — ALFA: JEFE FINAL

### 1. Descripción general

Alfa es el jefe final del Nivel 2 — La Ciudad Muerta.

Se trata de una mutación insectoide avanzada, una criatura mucho más peligrosa y desarrollada que los enemigos encontrados durante el recorrido por la ciudad.

Su aparición representa el último gran obstáculo que Alex y Eva deberán superar antes de continuar hacia la zona contaminada.

Alfa aparecerá dentro de una caja o contenedor similar a un cofre, ubicado entre los restos de la autopista destruida.

Los protagonistas encontrarán el contenedor aparentemente cerrado y, al acercarse, presenciarán cómo la criatura comienza a salir de su interior.

El encuentro tendrá una introducción especial mediante las animaciones disponibles del personaje.

El objetivo será derrotar a Alfa y sobrevivir al enfrentamiento final del Nivel 2.

### 2. Diseño visual y características de Alfa

Alfa es una criatura mutante de apariencia insectoide y anatomía monstruosa.

Sus características principales son:

- Múltiples ojos distribuidos por su cabeza.
- Anatomía corporal con rasgos similares a los de un sapo.
- Boca enorme y deformada.
- Dientes largos y afilados.
- Lengua larga y amenazante.
- Apariencia de criatura mutada y extremadamente peligrosa.
- Cuerpo de gran tamaño y presencia intimidante.

Su diseño debe transmitir que se trata de una mutación avanzada, considerablemente más peligrosa que los Slim y Bat encontrados anteriormente.

**Dirección artística:**

- Pixel Art detallado Hi-Bit.
- Vista lateral 2D.
- Diseño de criatura monstruosa.
- Colores oscuros y detalles de mutación.
- Animaciones fluidas.
- Coherencia visual con los enemigos y escenarios del Nivel 2.

El diseño visual y el conjunto de animaciones de Alfa ya están disponibles.

### 3. Ubicación y ambientación del encuentro

El enfrentamiento tendrá lugar en la zona de la autopista destruida.

Características del escenario:

- Fragmentos de concreto.
- Vehículos abandonados.
- Restos de infraestructura vial.
- Escombros.
- Estructuras parcialmente destruidas.
- Espacio destinado al enfrentamiento contra el jefe.

El contenedor de Alfa estará ubicado entre los restos del escenario.

La caja o cofre será el elemento principal de la introducción del jefe.

La arena deberá permitir que los dos jugadores puedan desplazarse lateralmente y enfrentarse a la criatura.

### 4. Introducción de Alfa — Aparición desde el cofre

La aparición de Alfa será una pequeña secuencia especial antes de comenzar el combate.

**Secuencia de animaciones:**

1. **IDLE CLOSED:** el contenedor permanece cerrado. Los jugadores encuentran la caja o cofre entre los escombros.
2. **OPENINIG:** comienza la animación de apertura del contenedor.
3. **IDLE OPEN:** el contenedor permanece abierto y Alfa termina de salir o mostrarse desde su interior.
4. Comienza el encuentro contra el jefe.

La secuencia deberá permitir que el jugador identifique visualmente la aparición de una criatura mucho más peligrosa que los enemigos anteriores.

Durante esta introducción se puede pausar brevemente el control de los protagonistas para destacar la aparición.

### 5. Animaciones disponibles

El personaje Alfa cuenta con diez animaciones disponibles.

| Animación | Función |
|---|---|
| ATACK1 | Primer ataque del jefe. |
| ATTACK2 | Segundo ataque del jefe. |
| DEATH | Animación de derrota y muerte. |
| HURT | Reacción al recibir daño. |
| IDLE CLOSED | Estado inicial con el contenedor cerrado. |
| IDLE OPEN | Estado con el contenedor abierto. |
| IDLE TRANSFORMED | Estado de reposo después de la transformación. |
| OPENINIG | Apertura del contenedor. |
| TRANSFORM | Animación de transformación. |
| WALK | Desplazamiento del jefe. |

**Importante:** se deben conservar los nombres originales de los archivos de animación para facilitar su identificación e integración en Unity.

Las animaciones ATACK1 y ATTACK2 corresponden a los recursos de ataque disponibles. Su comportamiento exacto, alcance y daño deberán configurarse durante la implementación.

### 6. Estructura del enfrentamiento

El combate tendrá una progresión visual que incluirá la forma inicial de Alfa y una transformación posterior.

#### Primera etapa — Alfa en su estado inicial

Después de salir del contenedor, Alfa comenzará el enfrentamiento contra Alex y Eva.

Animaciones disponibles para esta etapa:

- IDLE OPEN.
- WALK.
- ATACK1.
- ATTACK2.
- HURT.

Durante esta etapa se establecerán los primeros intercambios de ataques entre los protagonistas y el jefe.

La criatura podrá desplazarse y utilizar sus animaciones de ataque.

Los detalles de sus patrones, distancias, tiempos y condiciones de vulnerabilidad deberán definirse durante la implementación.

#### Segunda etapa — Transformación de Alfa

En un momento determinado del combate, Alfa realizará una transformación.

**Secuencia:**

1. Se activa la animación TRANSFORM.
2. Alfa completa su transformación.
3. Se establece el nuevo estado visual mediante IDLE TRANSFORMED.
4. Continúa el enfrentamiento en su estado transformado.

La transformación deberá representar un cambio importante en la presentación visual del jefe y aumentar la tensión del combate.

Las condiciones exactas que activarán la transformación y los cambios en sus ataques todavía deberán definirse.

#### Etapa final — Derrota de Alfa

Cuando los jugadores consigan derrotarlo, se reproducirá la animación DEATH.

La secuencia finalizará el enfrentamiento y permitirá continuar con la progresión narrativa del juego.

### 7. Sistema de combate

El combate utilizará las animaciones disponibles de Alfa.

**Acciones del jefe:**

- Desplazamiento mediante WALK.
- Primer ataque mediante ATACK1.
- Segundo ataque mediante ATTACK2.
- Reacción al recibir daño mediante HURT.
- Transformación mediante TRANSFORM.
- Estado transformado mediante IDLE TRANSFORMED.
- Derrota mediante DEATH.

El comportamiento definitivo deberá contemplar:

- Detección de los jugadores.
- Distancia de ataque.
- Alcance de cada ataque.
- Tiempo entre ataques.
- Reacción al recibir daño.
- Transiciones entre estados.
- Condiciones de transformación.
- Condición de derrota.

No se establecerán valores numéricos de vida, daño o velocidad hasta realizar las pruebas de equilibrio.

### 8. Transición después de derrotar a Alfa

Una vez derrotado el jefe, Alex y Eva habrán superado el último gran obstáculo de la ciudad destruida.

La derrota de Alfa marcará el cierre del Nivel 2.

La progresión narrativa continuará hacia la zona contaminada, donde los protagonistas deberán avanzar hacia su siguiente objetivo.

Esta transición servirá para conectar el final de la autopista destruida con el siguiente tramo de la historia.

### 9. Integración de recursos en Unity

El personaje Alfa deberá integrarse utilizando sus animaciones disponibles.

Se deberá preparar:

- GameObject principal del jefe.
- SpriteRenderer.
- Animator.
- Animator Controller.
- Estados correspondientes a las diez animaciones.
- Transiciones entre estados.
- Sistema de vida del jefe.
- Sistema de recepción de daño.
- Sistema de ataques.
- Detección de colisiones.
- Lógica de transformación.
- Condición de muerte.
- Integración con la arena del combate.

La apertura del contenedor deberá estar sincronizada con la aparición de Alfa.

El sistema deberá garantizar que la animación de muerte finalice correctamente y que el jefe no pueda continuar atacando después de ser derrotado.

### 10. Estado del diseño

**DECISIONES DEFINIDAS**

- Alfa es el jefe final del Nivel 2.
- Aparece en la autopista destruida.
- Es una mutación insectoide avanzada.
- Tiene múltiples ojos.
- Posee anatomía similar a un sapo.
- Tiene una boca enorme, dientes afilados y lengua larga.
- Aparece desde una caja o contenedor similar a un cofre.
- La introducción comienza con IDLE CLOSED.
- El contenedor se abre mediante OPENINIG.
- Se utiliza IDLE OPEN después de la apertura.
- El combate comienza después de su aparición.
- Alfa tiene una transformación mediante TRANSFORM.
- Después utiliza IDLE TRANSFORMED.
- La derrota utiliza DEATH.
- Cuenta con las animaciones ATACK1, ATTACK2, HURT y WALK.
- El diseño visual y las animaciones están disponibles.
- Después de derrotarlo, Alex y Eva continúan hacia la zona contaminada.

**PENDIENTE DE DEFINICIÓN E IMPLEMENTACIÓN**

- Dimensiones definitivas de la arena.
- Cantidad de vida de Alfa.
- Daño de cada ataque.
- Velocidad de desplazamiento.
- Alcance de ATACK1.
- Alcance de ATTACK2.
- Tiempo entre ataques.
- Comportamiento de cada ataque.
- Condiciones para recibir daño.
- Condiciones que activan la transformación.
- Cambios de comportamiento después de transformarse.
- Distribución de los puntos de aparición de los jugadores.
- Efectos visuales y sonoros.
- Duración de la introducción cinematográfica.
- Duración de la transformación.
- Integración definitiva del Animator Controller.
- Pruebas de combate con los dos jugadores.

### 11. Objetivo del enfrentamiento

Alex y Eva deberán enfrentarse a Alfa, una mutación avanzada que representa el mayor peligro encontrado durante su recorrido por la ciudad destruida.

La criatura aparecerá desde un contenedor entre los restos de la autopista y comenzará un enfrentamiento que incluirá sus ataques, reacciones al daño y una transformación.

Los protagonistas deberán derrotarlo para finalizar el Nivel 2 y continuar hacia la zona contaminada.

Alfa representará el cierre del recorrido por la ciudad destruida y la transición hacia la siguiente etapa de la aventura.