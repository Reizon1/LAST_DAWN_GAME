LAST DAWN — DISTRIBUCIÓN DEL NIVEL 1 (documento revisado)

Nota de lectura: este documento detalla la distribución espacial de cada sección y complementa a «Nivel1Bunker.md», que es la referencia principal. Las expresiones como «propongo» o «recomiendo» son propuestas de blockout, no requisitos. Si hay una contradicción, manda «Nivel1Bunker.md», que incluye la lista de decisiones cerradas, los controles, la escala y la interfaz mínima.

SECCIÓN 1 — EL DESPERTAR
1. Cámara de criostasis
1.1. Función de la habitación
La cámara de criostasis es el punto inicial del nivel. Es el lugar donde Alex y Eva permanecieron durante diez años.

Su función es:
- Presentar visualmente a los dos protagonistas.
- Mostrar que la criostasis fue interrumpida.
- Introducir el estado deteriorado del búnker.
- Dar al jugador sus primeros minutos para familiarizarse con los personajes.
- Conectar directamente con el pasillo médico.
El documento original ya establece que ambos despiertan en esta sala y que el tutorial comienza después de la cinemática inicial.
1.2. Distribución general
Propongo construir una habitación rectangular y relativamente amplia, con desplazamiento horizontal de izquierda a derecha.

La habitación tendrá cuatro áreas visuales:

A. Zona de criostasis

Será el área principal.
- Dos cápsulas de criostasis.
- Una cápsula para Alex.
- Una cápsula para Eva.
- Separación suficiente entre ambas para distinguirlas visualmente.
- Pequeñas plataformas o bases metálicas debajo de las cápsulas.
- Cables y conexiones que salen de las cápsulas hacia los sistemas de la habitación.
Las cápsulas deben ser los elementos visuales más importantes de la habitación.

B. Zona de terminales

Estará cerca de las cápsulas.

Elementos:
- Terminal principal.
- Pantalla con información del proyecto de preservación.
- Paneles secundarios apagados.
- Luces indicadoras.
- Cables dañados.
Durante la cinemática, la terminal principal mostrará la información sobre los diez años transcurridos y el estado de los sistemas.

C. Zona de equipamiento médico

Estará distribuida por los laterales de la habitación.

Elementos:
- Camillas médicas.
- Equipamiento abandonado.
- Armarios metálicos.
- Cristales rotos.
- Material médico disperso.
No debe parecer una habitación médica limpia. Debe transmitir que lleva mucho tiempo abandonada.

D. Salida al pasillo médico

Estará en el extremo derecho.
- Puerta automática averiada.
- Luces de emergencia.
- Panel de acceso.
- Cableado expuesto.
- Parte de la estructura deteriorada.
Esta salida conecta directamente con la siguiente zona del recorrido: el pasillo médico.
1.3. Distribución visual propuesta
Este sería el esquema lateral de la habitación:
             CÁMARA DE CRIOSTASIS
        NIVEL 1 — LAST DAWN

┌──────────────────────────────────────────────────────┐
│                                                      │
│   TERMINAL             CÁPSULAS DE CRIOSTASIS        │
│   PRINCIPAL                                           │
│                       ┌─────────┐  ┌─────────┐       │
│                       │  ALEX   │  │   EVA   │       │
│                       │         │  │         │       │
│                       └─────────┘  └─────────┘       │
│                                                      │
│  CAMILLA       EQUIPAMIENTO MÉDICO       PANEL       │
│                                                      │
├───────────────────────────────────────────────┬──────┤
│                                               │      │
│              SUELO PRINCIPAL                  │ PUERTA
│                                               │      │
└───────────────────────────────────────────────┴──────┘
                                                │
                                                ▼
                                         PASILLO MÉDICO

Es una distribución conceptual, no un mapa definitivo de tiles.
1.4. Dimensiones iniciales
Para construir el primer bloque del escenario en Unity, recomiendo comenzar con estas dimensiones provisionales:
Elemento	Dimensión inicial
Ancho de habitación	18 unidades
Altura de habitación	8 unidades
Altura del suelo	1 unidad
Altura aproximada de cápsulas	3 unidades
Espacio entre cápsulas	2 unidades
Ancho de salida	2,5 unidades


Estas medidas son una propuesta de blockout, no valores establecidos en el documento original. Tendremos que ajustarlas cuando tengamos los sprites definitivos de Alex y Eva.

Escala de referencia (definida): 1 unidad de Unity = 32 píxeles (PPU 32) con resolución de referencia de 640×360 px, es decir, 20 × 11,25 unidades visibles. Con esa escala la habitación completa (18 × 8 unidades = 576 × 256 px) cabe en una sola pantalla y un personaje de 56 px mide unas 1,75 unidades.
1.5. Secuencia de inicio
El jugador no comienza controlando inmediatamente a los personajes.

La secuencia será:
1. Pantalla completamente oscura.
2. Se escuchan alarmas e interferencias.
3. Aparece lentamente la iluminación de emergencia.
4. La cámara muestra las dos cápsulas.
5. La terminal principal muestra la información del proyecto.
6. La cápsula de Alex se abre.
7. Alex despierta.
8. Posteriormente se abre la cápsula de Eva.
9. Eva despierta.
10. La cámara muestra a ambos personajes.
11. Termina la cinemática y comienza el control del jugador.
1.6. Iluminación y ambiente
La habitación debe tener una iluminación oscura, pero permitir distinguir claramente a los personajes y los elementos principales.

Propongo:
- Iluminación ambiental tenue.
- Luces rojas de emergencia.
- Una luz parpadeante cerca de las cápsulas.
- Luz tenue procedente de la terminal.
- Pequeñas chispas eléctricas en algunos cables.
- Polvo ambiental muy sutil.
El contraste debe transmitir abandono y peligro sin dificultar la visibilidad.
1.7. Gameplay dentro de la habitación
Después de la cinemática, los jugadores tendrán libertad para familiarizarse con los personajes.

Acciones que se enseñarán:
Acción	Aplicación
Caminar	Desplazarse por la habitación.
Saltar	Probar el movimiento básico.
Atacar	Probar el arma de cada protagonista.
Interactuar	Utilizar elementos interactivos del escenario.


No habrá enemigos, combates, saltos difíciles ni puzles en esta habitación.

El objetivo es que el jugador aprenda los controles antes de avanzar.
1.8. Conexión con la siguiente zona
La cámara de criostasis tendrá una única salida principal hacia la derecha.

Al atravesarla, Alex y Eva entrarán directamente en el pasillo médico, que pertenece a la sección 2: Instalaciones dañadas.

No habrá una escena de carga ni una transición a otro nivel. Será parte del mismo escenario continuo.
2. Resumen para documentar
La cámara de criostasis tendrá:
- Una habitación rectangular amplia.
- Dos cápsulas de criostasis separadas.
- Una terminal principal.
- Equipamiento médico abandonado.
- Cables y paneles deteriorados.
- Iluminación de emergencia.
- Una puerta automática averiada.
- Una conexión directa con el pasillo médico.
Decisión de diseño: esta habitación será el punto inicial del nivel, no una escena independiente. El recorrido continuará horizontalmente hacia el pasillo médico.

Una vez que documentes esta distribución, el siguiente paso será diseñar el pasillo médico, definiendo su longitud, distribución de obstáculos, decoración y conexión con el pasillo de mantenimiento.



LAST DAWN
NIVEL 1 — EL BÚNKER
SECCIÓN 2 — INSTALACIONES DAÑADAS
ZONA A: PASILLO MÉDICO
1. Objetivo de la zona
El pasillo médico es la primera área que Alex y Eva recorren después de abandonar la cámara de criostasis.

Su objetivo es continuar enseñando las mecánicas básicas de desplazamiento y exploración, mientras se muestra el estado de deterioro de las instalaciones militares.

En esta zona, los jugadores deberán:
- Familiarizarse con el desplazamiento horizontal.
- Practicar los saltos para superar obstáculos.
- Explorar un entorno médico abandonado.
- Reconocer elementos del escenario.
- Avanzar hasta encontrar el acceso al pasillo de mantenimiento.
Importante: en esta zona todavía no aparecerán enemigos. El combate se introducirá posteriormente, durante la sección 3: Primer contacto.
2. Distribución general
El pasillo médico tendrá una estructura alargada y horizontal, manteniendo la perspectiva lateral 2D del juego.

Alex y Eva avanzarán de izquierda a derecha desde la salida de la cámara de criostasis hasta llegar al acceso del pasillo de mantenimiento.

El escenario estará parcialmente destruido, pero deberá conservar suficiente espacio para que los jugadores puedan desplazarse y saltar sin dificultades innecesarias.

La distribución tendrá cuatro áreas principales.

A. Entrada desde la cámara de criostasis

Es el punto inicial del recorrido.

Elementos:
- Puerta automática averiada.
- Panel de acceso deteriorado.
- Luces de emergencia.
- Cables expuestos.
- Señalización médica militar.
La transición entre habitaciones será directa, sin cambiar la perspectiva ni interrumpir innecesariamente el recorrido.

B. Zona de equipamiento médico

Será la primera parte del pasillo.

Elementos:
- Camillas médicas volcadas.
- Armarios metálicos.
- Equipamiento médico abandonado.
- Monitores apagados.
- Cajas de suministros.
- Cristales rotos.
Estos elementos servirán para transmitir que el lugar fue abandonado de manera repentina.

C. Zona de obstáculos

Será la parte principal del aprendizaje de movimiento.

Obstáculos:
- Escombros acumulados en el suelo.
- Tuberías que dificultan el paso.
- Pequeñas plataformas elevadas.
- Cables eléctricos extendidos por el suelo.
- Conductos dañados que liberan vapor ocasionalmente.
Los obstáculos deberán estar distribuidos progresivamente para que el jugador aprenda a saltar y controlar sus movimientos.

D. Salida hacia mantenimiento

Al final del pasillo se encontrará una puerta que conecta con el sector de mantenimiento.

Elementos:
- Puerta industrial.
- Panel de acceso.
- Luces de advertencia.
- Tuberías de mayor tamaño.
- Señalización de mantenimiento.
Esta puerta marcará el final del pasillo médico y la transición hacia la siguiente zona.
3. Distribución visual propuesta
El siguiente esquema representa la distribución lateral conceptual:
                  PASILLO MÉDICO
             SECCIÓN 2 — INSTALACIONES DAÑADAS

┌─────────────────────────────────────────────────────────────┐
│                                                             │
│  CAMILLA       ARMARIO       MONITOR       TUBERÍAS         │
│  VOLCADA       MÉDICO        APAGADO       DAÑADAS          │
│                                                             │
│        EQUIPAMIENTO MÉDICO ABANDONADO                       │
│                                                             │
├───────────────┬───────────────┬───────────────┬─────────────┤
│               │               │               │             │
│   ESCOMBROS   │   TUBERÍAS    │  PLATAFORMA   │   VAPOR     │
│               │               │   ELEVADA     │             │
│_______________│_______________│_______________│_____________│
│                                                             │
│       RECORRIDO PRINCIPAL DE ALEX Y EVA  →                   │
│                                                             │
└─────────────────────────────────────────────────────────────┘
                                                    │
                                                    ▼
                                           PASILLO DE
                                           MANTENIMIENTO

Este esquema es conceptual. No representa todavía las dimensiones definitivas ni la distribución exacta de los tiles.
4. Obstáculos y gameplay
El pasillo médico introducirá obstáculos sencillos para practicar el movimiento.
Obstáculo	Comportamiento	Acción del jugador
Escombros	Bloquean parcialmente el suelo.	Saltar.
Tuberías bajas	Dificultan el paso.	Saltar o superar el desnivel.
Plataformas elevadas	Generan diferencias de altura.	Saltar sobre ellas.
Cables en el suelo	Elementos de deterioro ambiental.	Evitar o superar su posición.
Vapor ocasional	Sale de conductos averiados.	Observar y atravesar el espacio con cuidado.


Los obstáculos deben tener una dificultad baja.

En esta sección no hay huecos ni abismos: el suelo es continuo y no se puede caer.

No queremos que el pasillo médico se convierta en una sección complicada. Su función es preparar al jugador para los desafíos posteriores.
5. Diseño visual y ambientación
El pasillo debe transmitir que pertenecía a una instalación médica militar que lleva diez años abandonada.

Materiales principales:
Elemento	Apariencia
Paredes	Hormigón gris oscuro.
Suelo	Metal y hormigón deteriorado.
Puertas	Metal industrial.
Tuberías	Metal desgastado y oxidado.
Camillas	Metal deteriorado.
Equipamiento	Aparatos médicos abandonados.
Paneles	Pantallas apagadas o dañadas.


Iluminación:
- Luces rojas de emergencia.
- Lámparas parpadeantes.
- Zonas parcialmente oscuras.
- Pequeñas chispas eléctricas.
- Iluminación tenue procedente de algunos paneles.
Efectos ambientales:
- Vapor ocasional.
- Polvo ambiental.
- Pequeñas partículas en el aire.
- Chispas en cables dañados.
Los efectos deben ser moderados para no dificultar la visibilidad de los personajes y los obstáculos.
6. Enemigos e interacciones
Durante el recorrido por el pasillo médico:
- No aparecerán ratas mutadas.
- No aparecerán cucarachas gigantes.
- No habrá enfrentamientos.
- No habrá puzles cooperativos complejos.
- No habrá mecanismos que bloqueen obligatoriamente el avance.
La intención es mantener una introducción progresiva al gameplay.

Los primeros enemigos aparecerán más adelante, siguiendo la estructura original del nivel.
7. Conexión con la siguiente zona
Al finalizar el pasillo médico, Alex y Eva encontrarán una puerta industrial que conduce al pasillo de mantenimiento.

El entorno cambiará progresivamente:
- Desaparecerá parte del equipamiento médico.
- Aumentará la presencia de maquinaria industrial.
- Aparecerán generadores y conductos de ventilación.
- Las tuberías serán más grandes.
- La iluminación será más irregular.
El pasillo de mantenimiento será la siguiente zona física del recorrido, todavía dentro de la sección 2: Instalaciones dañadas.

El primer contacto con enemigos se reservará para la sección 3: Primer contacto.
8. Resumen de elementos necesarios
Categoría	Elementos
Estructura	Paredes, suelo y techo del pasillo.
Decoración médica	Camillas, armarios y equipamiento abandonado.
Elementos industriales	Tuberías, cables y conductos.
Obstáculos	Escombros y plataformas elevadas.
Interactivos	Puerta automática y panel de acceso.
Iluminación	Luces de emergencia y lámparas parpadeantes.
Efectos	Vapor, polvo y chispas eléctricas.
Enemigos	Ninguno en esta zona.


9. Estado del diseño
La distribución conceptual del pasillo médico queda definida.

Todavía están pendientes:
- Dimensiones exactas del pasillo.
- Longitud definitiva del recorrido.
- Posición exacta de cada obstáculo.
- Altura de las plataformas.
- Distribución definitiva de los elementos decorativos.
- Diseño gráfico de los objetos y del escenario.
Estos detalles se determinarán durante la construcción del mapa en Unity 6.

Resultado esperado: cuando los jugadores terminen el pasillo médico, habrán practicado el desplazamiento y los saltos básicos, habrán conocido una parte más del búnker y estarán preparados para entrar en el sector de mantenimiento.
Siguiente zona: Zona B — Pasillo de mantenimiento.

Mantendremos el orden del documento original: primero el pasillo médico, después el pasillo de mantenimiento y posteriormente la sección 3, donde comenzará el combate.


LAST DAWN
NIVEL 1 — EL BÚNKER
SECCIÓN 2 — INSTALACIONES DAÑADAS
ZONA B: PASILLO DE MANTENIMIENTO
1. Objetivo de la zona
Continuar la enseñanza del desplazamiento y los saltos en un entorno más industrial, preparando el paso a la sección 3. En esta zona todavía no aparecen enemigos.
2. Elementos del escenario
- Generadores.
- Tuberías grandes.
- Conductos de ventilación.
- Paneles eléctricos.
- Estructuras metálicas.
3. Obstáculos
- Tuberías caídas.
- Plataformas elevadas de aspecto dañado (estáticas y seguras, sobre un suelo continuo).
- Vapor procedente de conductos averiados.
Se puede introducir un pequeño salto entre plataformas elevadas, siempre sobre suelo sólido. No hay huecos ni abismos ni puzles complejos.
4. Final de la zona
La zona termina en la mampara de mantenimiento, una puerta industrial parcialmente abierta. Hasta ese punto no se oyen ni aparecen criaturas. Al cruzarla comienza la sección 3.
5. Estado del diseño
Pendientes: dimensiones exactas, longitud definitiva, posición y altura de los obstáculos y diseño gráfico de los objetos.



LAST DAWN
NIVEL 1 — EL BÚNKER
SECCIÓN 3 — PRIMER CONTACTO
1. Objetivo de la sección
Introducir el combate y presentar los primeros enemigos que Alex y Eva encontrarán durante su recorrido por el búnker.

Después de atravesar las instalaciones dañadas y avanzar por el pasillo médico y el pasillo de mantenimiento, los protagonistas llegan a un sector donde comienzan a escucharse ruidos extraños.

En esta sección, los jugadores deberán:
- Aprender a utilizar sus armas contra enemigos.
- Reconocer diferentes comportamientos de criaturas.
- Practicar ataques a distancia y cuerpo a cuerpo.
- Coordinarse para enfrentar amenazas.
- Comprender que no todos los enemigos tienen la misma resistencia ni velocidad.
La sección tendrá únicamente dos tipos de enemigos: ratas mutadas y cucarachas gigantes. No habrá jefe.
2. Introducción narrativa
Mientras Alex y Eva avanzan por el sector de mantenimiento, comienzan a escuchar ruidos entre las estructuras metálicas y los escombros.

Al principio parecen sonidos producidos por las instalaciones deterioradas.

Sin embargo, poco después empiezan a observar:
- Restos de animales.
- Marcas extrañas en las paredes.
- Movimientos entre los escombros.
- Ruidos de criaturas que se aproximan.
Los protagonistas descubren que algunas criaturas han sobrevivido y mutado dentro del búnker.

Poco después aparecen las primeras ratas mutadas.

Esta será la primera situación en la que los jugadores tendrán que utilizar sus armas para defenderse.

Inicio de la sección: la sección 3 empieza al cruzar la mampara de mantenimiento, una puerta industrial parcialmente abierta al final del pasillo de mantenimiento. Hasta ese punto, la sección 2 no tiene criaturas. Al cruzarla, baja el sonido de la maquinaria y se oyen los primeros ruidos entre los escombros. En el primer tramo solo se ven restos de animales y marcas en las paredes. Las primeras ratas aparecen después de ese tramo, nunca en la entrada. La posición exacta se fijará al construir el mapa.
3. Distribución general del escenario
La zona mantendrá la perspectiva lateral 2D y continuará el recorrido horizontal del búnker.

El escenario tendrá una apariencia más industrial que el pasillo médico, con maquinaria abandonada, tuberías grandes y estructuras metálicas.

Se propone dividir el recorrido en tres encuentros progresivos.

A. Primer encuentro: ratas mutadas

Los protagonistas avanzan por una zona de mantenimiento parcialmente destruida.

Elementos del escenario:
- Generadores abandonados.
- Tuberías grandes.
- Conductos de ventilación.
- Cajas metálicas.
- Escombros.
- Estructuras industriales.
- Iluminación de emergencia.
En esta primera parte aparecen unas pocas ratas mutadas.

La intención es permitir que los jugadores aprendan a atacar y defenderse sin enfrentarse a demasiados enemigos al mismo tiempo.

B. Segundo encuentro: cucarachas gigantes

Después de superar el primer encuentro, los protagonistas llegan a otra parte del sector de mantenimiento.

El ambiente se vuelve más deteriorado y aparecen señales de que otras criaturas habitan en las instalaciones.

Elementos del escenario:
- Conductos de ventilación dañados.
- Tuberías oxidadas.
- Restos de maquinaria.
- Escombros acumulados.
- Paneles eléctricos averiados.
Aquí aparecen las primeras cucarachas gigantes.

Estos enemigos serán más resistentes y tendrán un movimiento más lento que las ratas.

El objetivo es enseñar que los jugadores deben adaptar su forma de combatir dependiendo del enemigo.

C. Tercer encuentro: combate combinado

En la última parte de esta zona aparecen ambos tipos de enemigos.

Los jugadores tendrán que enfrentarse a ratas mutadas y cucarachas gigantes durante el mismo encuentro.

Este enfrentamiento permitirá poner en práctica lo aprendido anteriormente.

No se recomienda llenar el escenario de criaturas. La cantidad debe ser progresiva y ajustarse durante las pruebas.
4. Enemigo 1 — Ratas mutadas
Descripción general

Las ratas mutadas son criaturas que han sufrido alteraciones debido a las condiciones del mundo después de la guerra.

Su tamaño es superior al de una rata normal y presentan una apariencia deteriorada y agresiva.

Características:
- Tamaño superior al de una rata normal.
- Movimiento rápido.
- Apariencia mutada.
- Comportamiento agresivo.
- Ataques mediante mordidas.
Comportamiento:
1. Detectan la presencia de Alex o Eva.
2. Se aproximan rápidamente al personaje.
3. Intentan atacarlo mediante mordidas.
4. Reciben daño cuando son alcanzadas por las armas.
5. Mueren cuando su vida llega a cero.
Función dentro del juego

Las ratas mutadas serán los primeros enemigos que encontrarán los jugadores.

Su función es enseñar las mecánicas básicas de combate utilizando criaturas relativamente sencillas.
5. Enemigo 2 — Cucarachas gigantes
Descripción general

Las cucarachas gigantes son criaturas mutadas de tamaño considerablemente superior al de una cucaracha normal.

Su exoesqueleto les proporciona una mayor resistencia, por lo que representan una amenaza diferente a las ratas.

Características:
- Tamaño considerablemente mayor.
- Exoesqueleto resistente.
- Movimiento más lento que las ratas.
- Apariencia desagradable y mutada.
- Mayor resistencia al daño.
Comportamiento:
1. Detectan la presencia de los protagonistas.
2. Se aproximan hacia ellos.
3. Atacan mediante mordidas o embestidas cortas.
4. Pueden soportar más daño que las ratas.
5. Mueren cuando su vida llega a cero.
Función dentro del juego

Las cucarachas gigantes introducirán un enemigo más resistente.

Su función es enseñar que no todos los enemigos se comportan de la misma manera y que los jugadores deberán adaptar sus ataques.
6. Armas de los protagonistas
Durante esta sección, los jugadores utilizarán las armas principales de cada personaje.

Alex — Pistola de plasma

Características:
- Ataque a distancia.
- Dispara proyectiles de energía.
- Permite atacar a los enemigos sin acercarse demasiado.
- Munición infinita y sin recarga.
- Dispara solo en horizontal, hacia donde mira.
Eva — Katana

Características:
- Ataque cuerpo a cuerpo.
- Realiza tajos horizontales.
- Tiene un alcance corto.
- Requiere acercarse al enemigo para atacarlo.
- En el prototipo es su único ataque (también puede usarlo en el aire).
Diferencia entre ambos personajes

Alex puede atacar desde cierta distancia, mientras que Eva necesita acercarse a las criaturas para utilizar su katana.

Esta diferencia permite que los jugadores experimenten dos estilos de combate.
7. Progresión de los encuentros
La aparición de enemigos será progresiva.
Encuentro	Enemigos	Objetivo
1	Ratas mutadas	Aprender el combate básico.
2	Cucarachas gigantes	Enfrentarse a enemigos más resistentes.
3	Ratas y cucarachas gigantes	Aplicar lo aprendido en combates combinados.


No se establecerá todavía una cantidad definitiva de enemigos. Esta se determinará durante las pruebas de jugabilidad.
8. Diseño visual y ambientación
El sector debe transmitir que se trata de una zona industrial abandonada dentro del búnker militar.

Elementos principales:
Elemento	Apariencia
Paredes	Hormigón deteriorado.
Suelos	Metal y hormigón desgastado.
Tuberías	Grandes, oxidadas y dañadas.
Generadores	Maquinaria industrial abandonada.
Conductos	Estructuras metálicas de ventilación.
Paneles	Sistemas eléctricos averiados.
Escombros	Restos de estructuras y materiales.


Iluminación:
- Luces rojas de emergencia.
- Lámparas industriales parpadeantes.
- Sectores parcialmente oscuros.
- Pequeñas chispas eléctricas.
Efectos ambientales:
- Vapor procedente de conductos averiados.
- Polvo ambiental.
- Partículas en el aire.
- Sonidos de maquinaria deteriorada.
- Ruidos de criaturas entre los escombros.
La ambientación debe generar tensión y preparar al jugador para los encuentros con enemigos.
9. Reglas de diseño
Para mantener el alcance controlado de esta sección, se establecen las siguientes reglas:
1. Solo aparecerán dos tipos de enemigos: ratas mutadas y cucarachas gigantes.
2. No habrá jefe en esta sección.
3. Las ratas serán más rápidas y menos resistentes.
4. Las cucarachas serán más lentas y resistentes.
5. Los encuentros aparecerán progresivamente.
6. No se debe saturar el escenario con enemigos.
7. Alex utilizará su pistola de plasma.
8. Eva utilizará su katana.
9. La dificultad se ajustará durante las pruebas.
10. No se introducirán enemigos nuevos.
10. Conexión con la siguiente sección
Después de superar los encuentros con las criaturas mutadas, Alex y Eva continúan avanzando por las instalaciones militares.

El recorrido los conduce hacia una enorme compuerta que bloquea el acceso al siguiente sector.

La compuerta presenta un fallo eléctrico y no puede abrirse mediante un único mecanismo.

Los protagonistas deberán encontrar la manera de restablecer su funcionamiento.

Esta situación dará comienzo a la siguiente sección:

SECCIÓN 4 — SISTEMAS DE SEGURIDAD, donde se introducirá el primer puzle cooperativo.
11. Estado del diseño
La estructura conceptual de la sección queda definida.

Todavía están pendientes:
- Diseño definitivo de las ratas mutadas.
- Diseño definitivo de las cucarachas gigantes.
- Dimensiones de los enemigos.
- Animaciones de movimiento y ataque.
- Animaciones de daño y muerte.
- Valores de vida y daño.
- Cantidad definitiva de enemigos.
- Distribución exacta de los encuentros.
- Diseño definitivo del escenario.
Estos detalles se establecerán durante la producción de los recursos gráficos y la implementación en Unity 6.

Resultado esperado: al completar esta sección, los jugadores habrán aprendido a utilizar sus armas y habrán experimentado dos tipos diferentes de enemigos. Estarán preparados para afrontar una situación que requerirá cooperación.
Siguiente paso: SECCIÓN 4 — SISTEMAS DE SEGURIDAD.

Esta sección introducirá el primer puzle cooperativo importante de Last Dawn. La compuerta requerirá que Alex interactúe con un panel eléctrico mientras Eva acciona una palanca mecánica, tal como establece el diseño original.






LAST DAWN
NIVEL 1 — EL BÚNKER
SECCIÓN 4 — SISTEMAS DE SEGURIDAD
1. Objetivo de la sección
Introducir el primer puzle cooperativo importante de Last Dawn, demostrando que Alex y Eva necesitan trabajar juntos para superar determinados obstáculos.

Después de enfrentarse a las criaturas mutadas, los protagonistas continúan avanzando por las instalaciones militares hasta encontrar una enorme compuerta blindada que bloquea el camino.

La puerta se encuentra bloqueada debido a un fallo eléctrico. Para abrirla, será necesario utilizar dos mecanismos diferentes al mismo tiempo.

En esta sección, los jugadores deberán:
- Explorar una zona de seguridad militar.
- Identificar los mecanismos necesarios para abrir la compuerta.
- Comprender la función de cada personaje en el puzle.
- Coordinar sus movimientos.
- Resolver una situación que no puede completarse utilizando solamente a uno de los protagonistas.
La idea principal es introducir la cooperación como una mecánica obligatoria para avanzar.
2. Introducción narrativa
Alex y Eva llegan a un sector de seguridad del búnker.

Frente a ellos encuentran una enorme compuerta militar que bloquea el acceso al siguiente sector.

La puerta parece encontrarse en buen estado, pero el sistema eléctrico está dañado y los mecanismos de apertura no funcionan correctamente.

Cerca de la compuerta encuentran dos dispositivos:
- Un panel eléctrico de control.
- Una palanca mecánica de accionamiento manual.
Alex examina el panel y descubre que puede restablecer temporalmente la alimentación del sistema.

Eva identifica la palanca que permite accionar manualmente el mecanismo de apertura.

Ambos comprenden que necesitan trabajar juntos para desbloquear la puerta.
3. Distribución general del escenario
La sección tendrá una estructura lateral 2D y estará centrada alrededor de una gran compuerta militar.

El escenario debe permitir que los jugadores identifiquen claramente los dos mecanismos y comprendan que deben utilizarlos simultáneamente.

Elementos principales del entorno:
- Paredes de hormigón reforzado.
- Estructuras metálicas.
- Tuberías industriales.
- Cables eléctricos dañados.
- Paneles de seguridad.
- Luces de emergencia.
- Señalización militar.
- Compuerta blindada.
Distribución conceptual:
              SECCIÓN 4 — SISTEMAS DE SEGURIDAD

┌──────────────────────────────────────────────────────────┐
│                                                          │
│   PANEL ELÉCTRICO                    PALANCA MECÁNICA     │
│        ┌───────┐                         ┌─────┐          │
│        │ PANEL │                         │  /  │          │
│        └───────┘                         └─────┘          │
│                                                          │
│                                                          │
│              ┌────────────────────────┐                  │
│              │                        │                  │
│              │    COMPUERTA MILITAR   │                  │
│              │                        │                  │
│              └────────────────────────┘                  │
│                                                          │
└──────────────────────────────────────────────────────────┘

La distribución es conceptual. La posición definitiva de los mecanismos dependerá del diseño espacial del escenario.
4. Elementos del puzle
A. Compuerta blindada

Es una puerta militar de gran tamaño que bloquea el acceso al siguiente sector.

Características:
- Estructura metálica reforzada.
- Mecanismo de apertura motorizado.
- Sistema de bloqueo eléctrico.
- Luces indicadoras de estado.
- Apariencia pesada e industrial.
La compuerta no puede abrirse mientras el sistema de seguridad permanezca bloqueado.

B. Panel eléctrico

Es el dispositivo que permite restablecer temporalmente la alimentación del mecanismo de apertura.

Características:
- Pantalla o indicadores eléctricos.
- Botones de control.
- Cableado visible.
- Señales de advertencia.
- Estado inicial de fallo eléctrico.
Su interacción corresponde a Alex.

C. Palanca mecánica

Es un mecanismo manual conectado al sistema de apertura de la compuerta.

Características:
- Estructura metálica.
- Palanca de accionamiento.
- Base fijada al suelo o a la pared.
- Mecanismo conectado a la puerta.
Su interacción corresponde a Eva.
5. Resolución del puzle cooperativo
Para abrir la compuerta, ambos personajes deberán realizar sus respectivas acciones.

Secuencia de resolución:
1. Alex se aproxima al panel eléctrico y Eva a la palanca mecánica.
2. Ambos mantienen pulsado el botón de interactuar a la vez.
3. Mientras los dos lo mantienen, una barra de progreso compartida avanza durante 3 segundos (valor provisional). Alex restablece la alimentación y Eva acciona la palanca.
4. Si cualquiera suelta el botón o se aleja de su mecanismo, el progreso vuelve a cero, sin penalización.
5. Al completarse la barra, los seguros de la compuerta se desbloquean.
6. La puerta comienza a abrirse.
7. Los dos personajes pueden continuar hacia el siguiente sector.
Regla principal: la compuerta no debe poder abrirse utilizando únicamente a uno de los personajes.

Si uno de los jugadores suelta el botón o abandona su mecanismo antes de completar la operación, el progreso se reinicia desde cero.

La intención es que los jugadores tengan que coordinarse y comprender que las acciones de ambos son necesarias.
6. Participación de los protagonistas
Personaje	Acción	Función
Alex	Interactuar con el panel eléctrico.	Restablecer la alimentación.
Eva	Accionar la palanca mecánica.	Activar la apertura manual.


Esta sección refuerza las características de ambos protagonistas:

Alex
- Especialista en ingeniería y tecnología.
- Manipula sistemas eléctricos.
- Interactúa con paneles y dispositivos tecnológicos.
Eva
- Especialista militar en seguridad y contención.
- Utiliza mecanismos manuales.
- Acciona palancas y dispositivos mecánicos.
Ambos participan en la resolución del mismo obstáculo.
7. Desarrollo visual y efectos
La activación del mecanismo debe transmitir que la compuerta es una estructura pesada y que su apertura requiere un esfuerzo considerable.

Antes de resolver el puzle:
- Luces rojas de advertencia.
- Panel eléctrico con indicadores de fallo.
- Compuerta completamente cerrada.
- Sonidos de maquinaria inactiva.
- Señales de bloqueo de seguridad.
Durante la resolución:
- Una barra de progreso compartida indica cuánto falta para completar la operación.
- El panel comienza a iluminarse.
- Se activan indicadores eléctricos.
- La palanca produce un movimiento mecánico.
- Las luces de la compuerta cambian de estado.
- Se escuchan sonidos de mecanismos internos.
Durante la apertura:
- Se desbloquean los seguros.
- La compuerta comienza a desplazarse.
- Se producen sonidos metálicos y de maquinaria pesada.
- Las luces indicadoras muestran que el sistema está funcionando.
La apertura debe sentirse lenta y mecánica, reforzando el peso de la puerta.
8. Diseño visual y ambientación
Esta zona debe transmitir que se trata de una instalación militar de seguridad.
Elemento	Tratamiento visual
Paredes	Hormigón reforzado y deteriorado.
Suelo	Hormigón y placas metálicas.
Compuerta	Metal grueso y reforzado.
Panel eléctrico	Tecnología militar dañada.
Palanca	Mecanismo industrial metálico.
Cableado	Cables expuestos y deteriorados.
Iluminación	Luces rojas y amarillas de emergencia.
Señalización	Advertencias y símbolos militares.


Iluminación:
- Luces de emergencia rojas.
- Indicadores luminosos en el panel.
- Pequeñas luces en la compuerta.
- Iluminación ambiental tenue.
El escenario debe destacar visualmente los dos mecanismos interactivos para que los jugadores puedan identificarlos fácilmente.
9. Reglas de diseño
Para mantener el puzle sencillo y comprensible:
1. Habrá una única compuerta principal que abrir.
2. Se utilizarán dos mecanismos: panel eléctrico y palanca mecánica.
3. Alex será responsable del panel eléctrico.
4. Eva será responsable de la palanca.
5. Ambos mecanismos deberán funcionar simultáneamente.
6. Un solo personaje no podrá completar el puzle.
7. No se introducirán enemigos nuevos.
8. No se añadirán otros puzles complejos en esta sección.
9. La apertura de la compuerta permitirá continuar hacia la siguiente sección.
10. Conexión con la siguiente sección
Una vez que la compuerta se abre, Alex y Eva consiguen acceder a una nueva parte del búnker.

Sin embargo, las instalaciones comienzan a presentar fallos cada vez más graves.

Las alarmas se intensifican y una terminal emite una advertencia:

INTEGRIDAD ESTRUCTURAL COMPROMETIDA.

Los sistemas del búnker están fallando y comienzan a producirse derrumbes.

Los protagonistas tendrán que avanzar rápidamente para alcanzar el sector de evacuación militar.

Esta situación dará comienzo a:

SECCIÓN 5 — COLAPSO DEL BÚNKER, donde el principal peligro será el propio entorno y sus estructuras destruidas.
11. Estado del diseño
La mecánica principal y la secuencia del puzle quedan definidas conceptualmente.

Todavía están pendientes:
- Diseño definitivo de la compuerta.
- Diseño gráfico del panel eléctrico.
- Diseño gráfico de la palanca.
- Posición exacta de los mecanismos.
- Animación de interacción de Alex.
- Animación de interacción de Eva.
- Animación de apertura de la compuerta.
- Efectos visuales y sonoros.
- Duración de la secuencia de apertura.
- Implementación de la lógica cooperativa.
Estos detalles se establecerán durante la producción de los recursos gráficos y la implementación en Unity 6.

Resultado esperado: al completar esta sección, los jugadores habrán experimentado por primera vez un puzle que exige la participación simultánea de Alex y Eva. La cooperación dejará de ser solamente una característica narrativa y se convertirá en una condición necesaria para avanzar.






LAST DAWN
NIVEL 1 — EL BÚNKER
SECCIÓN 5 — COLAPSO DEL BÚNKER
1. Objetivo de la sección
Generar una secuencia de escape que aumente la tensión y prepare a Alex y Eva para abandonar el búnker.

Después de resolver el puzle de seguridad y atravesar la compuerta militar, los protagonistas llegan a un sector donde las instalaciones comienzan a fallar de manera más grave.

El búnker empieza a colapsar. Los jugadores deberán avanzar rápidamente, superar obstáculos y evitar los peligros provocados por la destrucción de las instalaciones.

La idea principal es cambiar el ritmo del juego: pasar de la exploración y los puzles a una secuencia de escape dinámica.
2. Introducción narrativa
Después de atravesar la compuerta de seguridad, Alex y Eva continúan avanzando por las instalaciones.

De repente, comienzan a escucharse fuertes vibraciones y sonidos metálicos procedentes de la estructura del búnker.

Las alarmas de emergencia se activan y las luces comienzan a parpadear.

Una terminal cercana emite una advertencia:

INTEGRIDAD ESTRUCTURAL COMPROMETIDA.

Los sistemas del búnker están fallando y algunas estructuras comienzan a desprenderse.

Alex y Eva comprenden que deben abandonar las instalaciones antes de que los derrumbes bloqueen completamente el camino.
3. Distribución general del escenario
La sección estará formada por un recorrido lateral 2D en el que los jugadores deberán avanzar mientras el entorno se deteriora.

El escenario debe transmitir una sensación de peligro constante, mostrando progresivamente los daños estructurales.

Elementos principales del entorno:
- Paredes agrietadas.
- Techos parcialmente destruidos.
- Tuberías industriales.
- Conductos de ventilación.
- Plataformas metálicas.
- Estructuras de soporte.
- Puertas de seguridad averiadas.
- Escombros acumulados.
El recorrido debe mantener una dirección principal de avance, sin convertir la sección en un escenario de exploración.
4. Obstáculos ambientales
Durante el recorrido aparecerán diferentes peligros relacionados con el colapso del búnker.

A. Fragmentos del techo

Partes del techo comienzan a desprenderse y caen sobre el recorrido.

Características:
- Fragmentos de hormigón.
- Trozos de metal.
- Caídas repentinas.
- Posibilidad de bloquear temporalmente el camino.
Los jugadores deberán observar el entorno y evitar las zonas donde caen los escombros.

B. Tuberías desprendidas

Algunas tuberías comienzan a soltarse debido a las vibraciones de la estructura.

Características:
- Tuberías metálicas.
- Caídas desde diferentes alturas.
- Obstáculos sobre el suelo.
- Posibilidad de bloquear el avance.
C. Plataformas que se rompen

Las estructuras metálicas del suelo comienzan a deteriorarse.

Características:
- Plataformas agrietadas.
- Superficies inestables.
- Partes que se desprenden.
- Huecos que obligan a saltar.
Los jugadores deberán evitar permanecer demasiado tiempo sobre las plataformas dañadas.

D. Vapor de tuberías averiadas

Algunos conductos comienzan a liberar vapor debido a los daños.

Características:
- Salidas de vapor.
- Efectos visuales de presión.
- Nubes de vapor que aparecen durante intervalos.
- Obstáculos que dificultan el avance.
E. Puertas y estructuras averiadas

Algunas puertas de seguridad dejan de funcionar correctamente.

Características:
- Puertas parcialmente abiertas.
- Mecanismos defectuosos.
- Estructuras bloqueando parcialmente el recorrido.
Estos elementos ayudarán a transmitir que el búnker está perdiendo su estabilidad.
5. Desarrollo del gameplay
Esta sección debe ser más dinámica que las anteriores.

Los jugadores tendrán que avanzar mientras el escenario presenta diferentes obstáculos.

Acciones principales:
- Correr para avanzar rápidamente.
- Saltar sobre escombros y tuberías.
- Esquivar fragmentos que caen del techo.
- Evitar plataformas que se rompen.
- Superar huecos en el suelo.
- Coordinar sus movimientos para no separarse durante la huida.
La dificultad debe surgir principalmente de los obstáculos ambientales y del ritmo de la secuencia.

Regla de cámara cooperativa:
- Hay una sola cámara compartida que sigue a ambos jugadores (punto intermedio entre los dos, con prioridad al que va más adelante).
- Ningún jugador puede salir de la pantalla: la separación máxima entre ambos es la anchura visible (20 unidades con la resolución de referencia de 640×360 px y 32 PPU). El que va adelante se detiene en el borde derecho hasta que el otro se acerque, y el que se queda atrás no puede retroceder más allá del borde izquierdo.
- Quedarse atrás nunca provoca la muerte ni un teletransporte. Solo se reinicia el nivel si alguien muere o cae a un abismo, según las reglas de vida y muerte.
- En los puzles cooperativos (secciones 4 y 6) y en el ascensor, la cámara encuadra de forma fija a ambos jugadores y los mecanismos.
- Los valores concretos (separación, suavizado y encuadre) se ajustarán durante las pruebas.

No se introducirán enemigos nuevos durante esta sección. El peligro principal será el propio búnker.
6. Progresión de la secuencia
El colapso debe desarrollarse progresivamente para que el jugador perciba cómo aumenta el peligro.
Etapa	Desarrollo	Objetivo del jugador
1. Inicio del colapso	Se activan alarmas y aparecen las primeras vibraciones.	Comenzar a avanzar.
2. Primeros derrumbes	Caen fragmentos del techo y aparecen tuberías desprendidas.	Esquivar obstáculos.
3. Estructuras dañadas	Algunas plataformas se rompen y aparecen huecos.	Saltar y evitar caídas.
4. Deterioro avanzado	Aumentan los derrumbes y las averías de los conductos.	Avanzar sin detenerse demasiado.
5. Escape	Los protagonistas llegan al sector de evacuación militar.	Alcanzar la salida hacia la superficie.


La progresión debe transmitir que permanecer dentro del búnker es cada vez más peligroso.
7. Diseño visual y ambientación
Esta sección debe mostrar un deterioro mayor que el de las zonas anteriores.

El escenario debe conservar la identidad visual del búnker militar, pero con más destrucción y elementos en movimiento.
Elemento	Tratamiento visual
Paredes	Hormigón agrietado y parcialmente destruido.
Techos	Fragmentos desprendidos y estructuras expuestas.
Suelos	Placas metálicas dañadas y escombros.
Tuberías	Conductos doblados o desprendidos.
Plataformas	Estructuras metálicas deterioradas.
Iluminación	Luces de emergencia parpadeantes.
Cableado	Cables expuestos y chispas eléctricas.
Ambiente	Polvo, humo y vapor.


Efectos visuales:
- Polvo después de los derrumbes.
- Chispas en instalaciones eléctricas.
- Partículas de hormigón.
- Humo en zonas dañadas.
- Vapor procedente de tuberías.
- Pequeñas vibraciones del escenario durante los momentos de colapso.
8. Sonido y ambientación
El sonido será importante para transmitir el peligro y anticipar algunos obstáculos.

Sonidos ambientales:
- Alarmas de emergencia.
- Vibraciones estructurales.
- Crujidos del hormigón.
- Ruido de maquinaria averiada.
- Tuberías metálicas golpeando.
- Vapor escapando de los conductos.
Sonidos de eventos:
- Caída de fragmentos del techo.
- Rotura de plataformas.
- Derrumbes.
- Puertas metálicas averiadas.
Los sonidos deben ayudar al jugador a identificar que algo está ocurriendo cerca, especialmente cuando un obstáculo está a punto de caer.
9. Reglas de diseño
Para mantener el alcance de esta sección controlado:
1. No se introducirán enemigos nuevos.
2. No habrá jefes.
3. El peligro principal será el colapso del búnker.
4. Se utilizarán obstáculos ambientales relacionados con la destrucción de las instalaciones.
5. La perspectiva continuará siendo lateral 2D.
6. Los jugadores deberán avanzar mediante saltos, movimientos y coordinación.
7. No se introducirán puzles complejos.
8. Si cualquiera de los jugadores muere o cae a un abismo, se reinicia el nivel completo, respetando las reglas generales del juego.
9. La cámara compartida limita la separación entre los jugadores; quedarse atrás nunca provoca la muerte.
10. Transición hacia la siguiente sección
Después de superar los últimos obstáculos, Alex y Eva consiguen llegar al sector de evacuación militar.

El ruido de los derrumbes comienza a quedar atrás.

Frente a ellos encuentran el acceso a un ascensor de emergencia que conduce hacia la superficie.

Los protagonistas se aproximan a la salida y se preparan para abandonar definitivamente el búnker.

Esta transición dará comienzo a:

SECCIÓN 6 — SALIDA A LA SUPERFICIE, donde Alex y Eva descubrirán por primera vez el estado del mundo exterior después de los diez años que permanecieron en criostasis.
11. Estado del diseño
La secuencia general del colapso queda definida conceptualmente.

Todavía están pendientes:
- Distribución exacta de los obstáculos.
- Cantidad de derrumbes.
- Posición de las tuberías desprendidas.
- Diseño de las plataformas destructibles.
- Frecuencia de aparición del vapor.
- Animaciones de los derrumbes.
- Efectos de partículas.
- Efectos de cámara durante los impactos.
- Duración total de la secuencia.
Estos detalles se establecerán durante el diseño espacial y la implementación en Unity 6.

Resultado esperado: el jugador deberá sentir que el búnker está a punto de destruirse y que Alex y Eva necesitan escapar. Esta sección aumentará la tensión del nivel y preparará narrativamente el momento más importante: descubrir qué ocurrió con el mundo exterior.
Siguiente paso: SECCIÓN 6 — SALIDA A LA SUPERFICIE.

Esta será la última sección del nivel 1 y contendrá la subida en el ascensor de emergencia, la apertura de la puerta blindada y la revelación de la ciudad destruida.


LAST DAWN
NIVEL 1 — EL BÚNKER
SECCIÓN 6 — SALIDA A LA SUPERFICIE
1. Objetivo de la sección
Cerrar el primer nivel de Last Dawn y revelar al jugador cómo quedó el mundo después de la guerra nuclear.

Alex y Eva han conseguido sobrevivir al colapso del búnker. Ahora deben encontrar una salida definitiva hacia la superficie.

Esta sección será uno de los momentos visualmente más importantes del nivel, porque mostrará por primera vez el mundo exterior después de los diez años que los protagonistas permanecieron en criostasis.

La intención es transmitir sorpresa, desolación y curiosidad por descubrir qué ocurrió con la humanidad.
2. Introducción narrativa
Después de atravesar la zona de colapso, Alex y Eva llegan al sector de evacuación militar.

Frente a ellos encuentran un ascensor de emergencia que conduce hacia la superficie.

El acceso forma parte de un conducto de evacuación construido para situaciones de emergencia.

Los protagonistas entran en la cabina y comienzan a subir. Durante la subida todavía pueden escucharse las alarmas y los sonidos del búnker deteriorándose a sus espaldas.

Finalmente, llegan hasta una enorme puerta blindada que separa las instalaciones subterráneas del exterior.

La puerta está bloqueada.

Para abrirla, tendrán que utilizar nuevamente sus habilidades y cooperar.
3. Zona A — Ascensor de emergencia
Objetivo: representar la subida de Alex y Eva hacia la superficie como un momento de respiro y tensión antes de la revelación del exterior.

Los personajes entran en un ascensor de emergencia (un montacargas militar) integrado en un hueco de evacuación.

Funcionamiento:
- La cabina arranca automáticamente cuando ambos personajes están dentro.
- Los jugadores mantienen el control dentro de la cabina durante toda la subida.
- No hay enemigos, obstáculos ni daño durante el trayecto.
- Al llegar arriba, la cabina se detiene con una última sacudida y las puertas se abren frente a la puerta blindada.
Reglas de cámara y movimiento:
- La cámara continúa siendo lateral 2D y sigue el movimiento de la cabina.
- La subida es breve y es el único momento de desplazamiento ascendente del nivel.
- No se convierte el escenario en un nivel de desplazamiento vertical.
4. Elementos del escenario
El ascensor y su hueco deben conservar la estética industrial y militar del búnker.
- Cabina metálica industrial con puertas dobles de seguridad.
- Hueco de evacuación con estructuras metálicas, tuberías y cables colgantes.
- Paredes de hormigón reforzado.
- Luces de emergencia rojas y amarillas.
- Panel de control del ascensor con luces indicadoras.
5. Ambientación durante la subida
Aunque los protagonistas están cerca de escapar, el trayecto debe transmitir que el búnker sigue deteriorándose.
- Sacudidas leves de la cabina y de la cámara.
- Chispas eléctricas en cables y rieles.
- Luz parpadeante.
- Alarmas y sonidos del búnker alejándose a sus espaldas.
- Crujidos metálicos de la maquinaria del ascensor.
Estos elementos mantienen la continuidad con la sección anterior sin introducir nuevas mecánicas.
6. Zona B — Llegada a la puerta blindada
Objetivo: introducir el último mecanismo cooperativo del nivel y permitir que los protagonistas abran el acceso hacia la superficie.

Cuando el ascensor se detiene, Alex y Eva llegan a una enorme compuerta militar motorizada.

Esta puerta separa el interior del búnker del mundo exterior.

La compuerta está bloqueada y no puede abrirse automáticamente.

A un lado se encuentra un panel eléctrico y, junto a él, un mecanismo manual de apertura.

Elementos principales:
- Puerta blindada motorizada.
- Panel eléctrico.
- Palanca mecánica.
- Sistema de bloqueo.
- Cables de alimentación.
- Luces indicadoras.
- Estructuras metálicas de seguridad.
7. Resolución del mecanismo cooperativo
Para abrir la puerta, los dos personajes deberán participar.

Secuencia de interacción (mecanismo de contrapeso; sustituye a mantener dos botones a la vez, ver Nivel1Bunker.md):
1. Eva se coloca sobre la placa de presión y la mantiene: el contrapeso se alinea.
2. Alex acciona la palanca con su botón de interactuar; solo cede si Eva mantiene la placa.
3. La puerta blindada se levanta mientras Eva siga en la placa; si la suelta antes, la puerta se cierra.
4. Con la puerta abierta del todo hay una ventana de tiempo para que los dos la atraviesen; si no lo consiguen, se cierra y el mecanismo se reinicia.
5. Al atravesarla, empieza la cinemática de apertura y Alex y Eva contemplan la salida hacia el exterior.
La intención es reforzar nuevamente el concepto principal del juego: los protagonistas necesitan trabajar juntos para avanzar.

Regla de diseño: la puerta no debe poder abrirse utilizando únicamente a uno de los personajes.
8. Cinemática — Apertura de la puerta
Cuando ambos personajes completan el mecanismo, comienza una pequeña cinemática.

Durante este momento se interrumpe temporalmente el control del jugador.

Desarrollo de la cinemática:
1. La cámara muestra los mecanismos internos de la puerta.
2. Se escuchan sonidos metálicos y maquinaria pesada.
3. Los seguros comienzan a desbloquearse.
4. La puerta empieza a abrirse lentamente.
5. Una pequeña cantidad de luz comienza a entrar desde el exterior.
6. La cámara cambia de encuadre y muestra las siluetas de Alex y Eva frente a la salida.
La apertura debe ser progresiva para generar expectativa.

El jugador todavía no debe conocer completamente lo que existe al otro lado.
9. Revelación del exterior — La ciudad destruida
Objetivo: mostrar por primera vez las consecuencias de la guerra y generar impacto narrativo.

Cuando la puerta termina de abrirse, la cámara comienza a mostrar el exterior progresivamente.

Alex y Eva descubren que la ciudad está completamente destruida.

Después de diez años de criostasis, el mundo que conocían ya no existe.

Elementos visuales del exterior:
Elemento	Representación
Edificios	Construcciones derrumbadas y estructuras destruidas.
Vehículos	Automóviles abandonados y deteriorados.
Calles	Cubiertas de escombros y restos de construcciones.
Señales militares	Señalización deteriorada y abandonada.
Vegetación	Plantas creciendo entre las ruinas.
Humo	Columnas de humo a lo lejos.
Cielo	Gris y nublado.


10. Presentación cinematográfica del exterior
La revelación no debe mostrar toda la ciudad inmediatamente.

Se propone la siguiente secuencia:
1. La puerta termina de abrirse.
2. La luz exterior ilumina parcialmente el interior del conducto.
3. La cámara muestra a Alex y Eva observando el exterior.
4. Se revela una parte de los edificios destruidos.
5. La cámara comienza a alejarse.
6. Aparece una panorámica de la ciudad completamente devastada.
Los protagonistas permanecen unos segundos contemplando lo que tienen delante.

Este momento debe permitir que el jugador asimile la situación.

La intención narrativa es que el jugador comprenda que el mundo cambió completamente durante los diez años que Alex y Eva estuvieron dormidos.
11. Final del nivel
Después de la panorámica de la ciudad destruida, aparece el título:
CAPÍTULO 2 — LA CIUDAD MUERTA
El juego guarda automáticamente el progreso.

Se desbloquea el segundo nivel y el jugador podrá continuar la aventura en el siguiente escenario.

La revelación de la ciudad destruida funciona como conexión narrativa entre el primer nivel, centrado en escapar del búnker, y el segundo, centrado en explorar el mundo exterior.
12. Diseño visual e iluminación
Esta sección tendrá un contraste visual importante entre el interior del búnker y el exterior.

Interior del conducto de evacuación:
- Hormigón gris oscuro.
- Estructuras metálicas.
- Tuberías industriales.
- Luces de emergencia rojas y amarillas.
- Cables colgantes.
- Escombros y daños estructurales.
Exterior:
- Edificios destruidos.
- Calles cubiertas de escombros.
- Vehículos abandonados.
- Vegetación entre las ruinas.
- Humo a lo lejos.
- Cielo gris y nublado.
Iluminación:

El interior debe mantenerse oscuro y tener una iluminación de emergencia tenue.

Al abrirse la puerta, la luz exterior debe contrastar con la oscuridad del búnker.

Este contraste ayudará a destacar visualmente el momento de la revelación.
13. Reglas de diseño
Para mantener la coherencia con el resto del nivel:
1. La cámara seguirá siendo lateral 2D.
2. La subida en ascensor será breve y no convertirá el nivel en uno de desplazamiento vertical.
3. El ascensor no introducirá obstáculos, enemigos ni mecánicas nuevas.
4. La puerta final necesitará la cooperación de Alex y Eva.
5. No se introducirán enemigos nuevos.
6. No habrá un jefe final.
7. La apertura de la puerta tendrá una pequeña cinemática.
8. El exterior se revelará progresivamente.
9. El nivel terminará con la presentación del capítulo 2.
10. El progreso se guardará automáticamente al completar el nivel.
14. Estado del diseño
La secuencia narrativa y jugable de la salida a la superficie queda definida conceptualmente.

Todavía están pendientes los siguientes detalles:
- Dimensiones exactas del conducto de evacuación.
- Diseño definitivo del ascensor y del hueco de evacuación.
- Duración de la subida.
- Diseño visual de la puerta blindada.
- Animaciones del panel y la palanca.
- Animación de apertura de la puerta.
- Duración de la cinemática.
- Diseño definitivo de la ciudad destruida.
- Efectos de iluminación y sonido.
Estos detalles se establecerán durante el diseño espacial y la producción de los recursos gráficos.
15. Resultado esperado del nivel 1
Al completar esta sección, el jugador habrá terminado el primer nivel de Last Dawn.

Durante el recorrido habrá experimentado:
- El despertar de Alex y Eva.
- La exploración del búnker.
- La introducción al movimiento y las plataformas.
- El primer combate contra criaturas mutadas.
- El primer puzle cooperativo.
- La secuencia de escape durante el colapso.
- La subida en el ascensor de emergencia.
- La apertura de la salida hacia la superficie.
- El descubrimiento de una ciudad destruida.
El nivel termina dejando una pregunta importante:

¿Qué ocurrió realmente con la humanidad durante los diez años que Alex y Eva estuvieron en criostasis?

La respuesta comenzará a descubrirse en el siguiente escenario:

NIVEL 2 — LA CIUDAD MUERTA.
NIVEL 1 — EL BÚNKER: DISEÑO COMPLETADO
Con esta sección quedan documentadas las seis partes del primer nivel:
Sección	Nombre	Función principal
1	El despertar	Presentación de Alex y Eva.
2	Instalaciones dañadas	Exploración y plataformas.
3	Primer contacto	Introducción al combate.
4	Sistemas de seguridad	Primer puzle cooperativo.
5	Colapso del búnker	Secuencia de escape.
6	Salida a la superficie	Revelación del mundo exterior.


La estructura completa sigue el recorrido establecido en el documento original.