# LAST DAWN
# DOCUMENTO MAESTRO
## NIVEL 2 — LA CIUDAD MUERTA

**Motor:** Unity 6 — `6000.3.26f1 LTS`  
**Renderizado:** Universal Render Pipeline (URP)  
**Género:** Acción, plataformas y supervivencia  
**Modo:** Cooperativo local para dos jugadores  
**Plataforma:** PC con teclado compartido  
**Perspectiva:** 2D Side-Scroller, vista lateral  
**Estilo visual:** Hi-Bit Pixel Art con iluminación 2D dinámica  
**Personajes:** Alex y Eva  
**Estructura:** Una escena continua dividida en seis sectores.

---

# 1. VISIÓN GENERAL DEL NIVEL

El Nivel 2 — La Ciudad Muerta representa el primer gran recorrido de Alex y Eva por el mundo exterior después de abandonar el búnker.

La ciudad ha quedado prácticamente destruida después de la guerra nuclear. Sus calles están abandonadas, los edificios presentan daños estructurales y diferentes criaturas mutantes han comenzado a ocupar las zonas urbanas.

Alex y Eva deberán atravesar distintos sectores de la ciudad, enfrentándose a enemigos, superando estructuras destruidas y utilizando la cooperación para continuar avanzando.

El nivel combinará:

- Exploración.
- Combate.
- Plataformas.
- Saltos y desniveles.
- Peligros ambientales.
- Interacciones cooperativas.
- Secuencias cinematográficas.
- Enfrentamiento contra un jefe final.

La progresión deberá aumentar gradualmente la dificultad hasta llegar al enfrentamiento contra Alfa.

El recorrido tendrá una estructura lateral controlada, aunque visualmente la ciudad deberá transmitir amplitud y profundidad.

## 1.1 Objetivo principal

Atravesar la ciudad destruida, superar los diferentes obstáculos y enfrentamientos contra mutantes y llegar a la zona donde se encuentra Alfa.

Los protagonistas deberán derrotar al jefe para completar el Nivel 2 y continuar su viaje.

## 1.2 Filosofía de diseño

El nivel deberá mantener un equilibrio entre combate y plataformas.

No todos los tramos deben tener enemigos. También existirán secciones tranquilas donde los jugadores puedan explorar y observar el entorno.

La cooperación será ocasional y estará integrada en determinadas situaciones del recorrido.

Se evitará introducir mecánicas innecesariamente complejas o repetir constantemente el mismo tipo de obstáculo.

---

# 2. CONTEXTO NARRATIVO Y AMBIENTACIÓN

Después de abandonar el búnker, Alex y Eva descubren que la superficie ha cambiado completamente.

La ciudad que conocían ha quedado reducida a calles destruidas, edificios parcialmente derrumbados, vehículos abandonados y estructuras urbanas deterioradas.

La guerra nuclear ha provocado la desaparición de gran parte de la humanidad y ha dejado diferentes zonas contaminadas.

Durante el recorrido, los protagonistas encontrarán criaturas mutantes que representan una amenaza constante.

La ciudad será el primer entorno exterior importante que deberán atravesar para continuar hacia su siguiente objetivo.

## 2.1 Dirección artística

- Pixel Art detallado Hi-Bit.
- Vista lateral 2D.
- Ciudad urbana postapocalíptica.
- Atardecer rojizo.
- Iluminación cálida y sombras pronunciadas.
- Edificios destruidos.
- Vehículos abandonados.
- Infraestructura urbana deteriorada.
- Escombros y estructuras metálicas.
- Polvo y humo ambiental.

Se mantendrá una identidad visual coherente durante los seis sectores.

No se deberán generar escenarios con estilos artísticos diferentes entre sí.

## 2.2 Capas de profundidad

El escenario utilizará cuatro capas principales:

| Capa | Función |
|---|---|
| Far Background | Edificios lejanos, horizonte y siluetas de la ciudad. |
| Midground | Edificios, vehículos y elementos decorativos intermedios. |
| Playground | Suelo, plataformas, obstáculos y elementos interactivos. |
| Foreground | Elementos cercanos, cables, restos de estructuras y decoración frontal. |

Las capas deberán mantener una composición coherente y permitir el desplazamiento lateral de la cámara.

Se utilizará parallax para proporcionar profundidad visual sin afectar la jugabilidad.

---

# 3. ESTRUCTURA GENERAL DEL NIVEL

El Nivel 2 estará organizado en seis sectores consecutivos dentro de una misma escena.

| Sector | Nombre | Función principal |
|---|---|---|
| 1 | La superficie | Introducir el mundo exterior y sus primeros obstáculos. |
| 2 | Calles abandonadas | Introducir los primeros encuentros con Slim y Bat. |
| 3 | Distrito destruido | Combinar combate, plataformas y estructuras colapsadas. |
| 4 | Acceso a la autopista | Aumentar la dificultad e introducir una cooperación con rampa metálica. |
| 5 | Autopista destruida | Presentar los últimos desafíos antes de Alfa. |
| 6 | Alfa — Jefe final | Enfrentamiento contra el jefe final del nivel. |

## 3.1 Continuidad del recorrido

Los seis sectores deberán sentirse como partes de una misma ciudad.

No se deben presentar como seis escenarios completamente independientes.

Las transiciones deberán conservar la continuidad visual y espacial.

La cámara avanzará lateralmente siguiendo a los protagonistas.

Las secuencias cinematográficas se utilizarán únicamente en momentos importantes para revelar nuevas zonas o acontecimientos.

## 3.2 Progresión de dificultad

La dificultad aumentará progresivamente:

- Sector 1: exploración y obstáculos sencillos, sin enemigos.
- Sector 2: introducción de enemigos y cooperación opcional.
- Sector 3: mayor destrucción ambiental, combate y plataformas.
- Sector 4: encuentros más exigentes y peligros ambientales.
- Sector 5: máxima dificultad durante el recorrido y preparación del jefe.
- Sector 6: enfrentamiento final contra Alfa.

---

# 4. PERSONAJES Y MECÁNICAS GENERALES

## 4.1 Personajes principales

### Alex

- Personaje controlado por el jugador 1.
- Utiliza una pistola de plasma.
- Combate principalmente a distancia.

### Eva

- Personaje controlado por el jugador 2.
- Utiliza una katana.
- Combate principalmente cuerpo a cuerpo.

Ambos personajes deberán poder desplazarse, saltar, combatir e interactuar con el escenario de manera independiente.

## 4.2 Cooperación local

El nivel está diseñado exclusivamente para dos jugadores en la misma PC.

Características:

- Teclado compartido.
- Cada jugador dispone de sus propios controles.
- Ambos personajes permanecen activos simultáneamente.
- Las interacciones cooperativas se activan cuando una situación lo requiere.
- No existe modo individual en esta versión.

## 4.3 Reglas generales

- La cámara mantiene la perspectiva lateral 2D.
- Los personajes pueden recibir daño de los enemigos y peligros ambientales.
- Si cualquiera de los personajes muere, el nivel se reinicia completamente.
- No existe sistema de reanimación.
- Los checkpoints no permiten evitar el reinicio completo.
- El daño entre compañeros está desactivado.

## 4.4 Exclusiones de la versión actual

No implementar:

- Medidores de oxígeno.
- Consumo de oxígeno.
- Máscaras de respiración como mecánica.
- Sistemas adicionales de recursos.
- Habilidades especiales nuevas.
- Mejoras de personajes.
- Árboles de habilidades.
- Sistemas de progresión de equipamiento.

Estas características quedan fuera del alcance actual.

---

# 5. SECTOR 1 — LA SUPERFICIE

## 5.1 Descripción general

El Sector 1 representa el primer contacto de Alex y Eva con la superficie después de abandonar el búnker.

Los protagonistas llegan a una ciudad completamente destruida.

Esta sección estará centrada en la exploración y la introducción progresiva de los obstáculos ambientales.

No habrá enemigos.

Su función será permitir que los jugadores se familiaricen con el entorno exterior y con las primeras dificultades del recorrido.

## 5.2 Ambientación

- Avenida urbana amplia.
- Edificios parcialmente destruidos.
- Vehículos abandonados.
- Escombros.
- Restos de concreto.
- Infraestructura deteriorada.
- Atardecer rojizo.

## 5.3 Estructura del recorrido

**Tramo 1 — Salida a la superficie**

Alex y Eva salen del ascensor y comienzan a recorrer la primera avenida de la ciudad.

Se presenta el entorno urbano y la magnitud de la destrucción.

**Tramo 2 — Primeros obstáculos**

Los jugadores encuentran:

- Vehículos abandonados.
- Escombros.
- Pequeños desniveles.
- Obstáculos que requieren saltar.

**Tramo 3 — Zona de derrumbes**

El recorrido presenta estructuras parcialmente destruidas.

Elementos:

- Fragmentos de concreto.
- Huecos en el suelo.
- Plataformas improvisadas.
- Restos de edificios.
- Diferentes alturas.

**Tramo 4 — Cooperación opcional**

Cerca del final del sector, los protagonistas encuentran una plataforma elevada.

Uno de los personajes puede ayudar al compañero a subir.

La interacción será opcional y servirá como primera situación de cooperación en el exterior.

**Tramo 5 — Transición**

La avenida comienza a estrecharse y el recorrido conduce hacia una zona de calles más deterioradas.

Aquí comienza el Sector 2 — Calles abandonadas.

## 5.4 Enemigos

No aparecen enemigos en este sector.

## 5.5 Recursos gráficos

Se aprovecharán los elementos visuales existentes siempre que mantengan coherencia con el nuevo entorno.

- Reutilizar Far Background y Foreground cuando corresponda.
- Mantener la identidad visual del atardecer.
- Utilizar vehículos y escombros.
- Construir los obstáculos con elementos modulares.
- Evitar generar un fondo completo innecesario.

## 5.6 Estado del sector

**Definido:**
- Exploración inicial.
- Sin enemigos.
- Duración intermedia.
- Obstáculos variados.
- Cooperación opcional para subir a una plataforma.
- Transición hacia calles abandonadas.

**Pendiente:**
- Dimensiones exactas.
- Distribución de plataformas.
- Posición de los vehículos.
- Distancias entre obstáculos.
- Integración final en Unity.

---

# 6. SECTOR 2 — CALLES ABANDONADAS

## 6.1 Descripción general

El Sector 2 representa una zona urbana donde las calles están completamente abandonadas.

Después de atravesar la primera avenida, Alex y Eva se adentran en calles más estrechas, rodeadas de edificios deteriorados y vehículos abandonados.

En este sector aparecerán los primeros encuentros organizados con enemigos Slim y Bat.

También se introducirá una mecánica cooperativa opcional que permitirá desplazar un automóvil que bloquea el camino.

## 6.2 Ambientación

- Calles urbanas destruidas.
- Edificios parcialmente derrumbados.
- Vehículos abandonados.
- Escombros.
- Aceras deterioradas.
- Fachadas dañadas.
- Restos de infraestructura.

## 6.3 Estructura del recorrido

**Tramo 1 — Entrada a las calles abandonadas**

Los protagonistas ingresan a una zona urbana más estrecha.

La primera parte permite explorar el escenario antes de iniciar los encuentros con enemigos.

**Tramo 2 — Encuentros con Slim**

Aparecerán exactamente tres Slim distribuidos de manera individual.

Secuencia:

1. Aparece el primer Slim.
2. Después de avanzar, aparece el segundo Slim.
3. Más adelante aparece el tercer Slim.

Los encuentros estarán separados para evitar que los tres enemigos aparezcan simultáneamente.

**Tramo 3 — Introducción de Bat**

Después de superar los encuentros con Slim aparecerá un Bat individual.

Características:

- Un solo Bat.
- Ubicación en zonas elevadas.
- Aprovecha las estructuras de los edificios.
- Introduce una amenaza aérea.

**Tramo 4 — Plataformas**

Después de Bat, los jugadores encontrarán una sección de plataformas.

Se utilizarán diferentes alturas y estructuras urbanas para continuar el recorrido.

**Tramo 5 — Automóvil que bloquea el camino**

En medio de la calle encontrarán un automóvil abandonado que bloquea el paso.

Se introducirá una interacción cooperativa opcional.

**Opción cooperativa:**

1. Ambos personajes se colocan junto al automóvil.
2. Los dos mantienen presionada su tecla de interacción.
3. El automóvil comienza a desplazarse.
4. Ambos continúan empujando hasta liberar el camino.
5. El vehículo queda desplazado y permite continuar.

**Ruta alternativa:**

Los jugadores pueden rodear el automóvil utilizando el espacio existente entre el vehículo y un edificio parcialmente derrumbado.

La cooperación no será obligatoria.

**Tramo 6 — Exploración final**

Después del automóvil habrá una pequeña sección de exploración ambiental.

Elementos:

- Escombros.
- Pequeños desniveles.
- Saltos ligeros.
- Restos de edificios.
- Vehículos abandonados.

**Tramo 7 — Salida hacia una avenida amplia**

Los protagonistas llegan a una avenida de mayor tamaño.

Se realizará una panorámica del entorno y una pequeña secuencia de cámara para presentar la siguiente zona.

La transición conducirá hacia el Sector 3 — Distrito destruido.

## 6.4 Enemigos

| Enemigo | Cantidad | Distribución |
|---|---:|---|
| Slim | 3 | Individuales y separados durante el recorrido. |
| Bat | 1 | Individual, ubicado en las alturas. |

## 6.5 Recursos gráficos

Las capas Midground y Playground ya están generadas para este sector.

Se deberán revisar los recursos restantes y reutilizar los elementos que puedan compartirse con el Sector 1.

Elementos necesarios:

- Edificios urbanos.
- Vehículos abandonados.
- Automóvil interactivo.
- Escombros.
- Plataformas.
- Decoración de calles.
- Elementos de profundidad.

No generar fondos completos si los recursos existentes permiten construir el escenario modularmente.

## 6.6 Estado del sector

**Definido:**
- Tres Slim separados.
- Un Bat individual en las alturas.
- Zona de plataformas.
- Automóvil bloqueando la calle.
- Empuje cooperativo opcional.
- Ruta alternativa entre automóvil y edificio.
- Exploración final.
- Avenida amplia y transición cinematográfica.

**Pendiente:**
- Posiciones exactas de enemigos.
- Distancias entre encuentros.
- Dimensiones del automóvil.
- Tiempo y velocidad de empuje.
- Distribución de plataformas.
- Duración de la panorámica.
- Implementación de la interacción.

---

# 7. SECTOR 3 — DISTRITO DESTRUIDO

## 7.1 Descripción general

El Sector 3 representa una zona urbana que sufrió una destrucción considerable.

Alex y Eva llegan a un distrito donde numerosos edificios han colapsado parcialmente y las estructuras están debilitadas.

Esta sección combinará combate, plataformas, exploración y peligros ambientales.

El principal desafío estará en atravesar un edificio parcialmente destruido para alcanzar la zona desde donde podrán observar la autopista.

## 7.2 Ambientación

- Edificios parcialmente colapsados.
- Fachadas destruidas.
- Columnas de concreto.
- Vigas expuestas.
- Grandes acumulaciones de escombros.
- Estructuras metálicas.
- Escaleras destruidas.
- Atardecer rojizo.

## 7.3 Estructura del recorrido

**Tramo 1 — Entrada al distrito**

Los protagonistas llegan a una zona urbana muy deteriorada.

Se presentan edificios destruidos, acumulaciones de concreto y estructuras expuestas.

**Tramo 2 — Primer encuentro con Slim**

Aparece un Slim individual caminando por la calle.

Se encuentra entre vehículos abandonados y escombros.

**Tramo 3 — Segundo encuentro con Slim**

Aparecen dos Slim simultáneamente:

- Uno desde el frente.
- Otro desde una zona lateral entre los escombros.

**Tramo 4 — Primer encuentro con Bat**

Aparece un Bat individual ubicado sobre un edificio parcialmente derrumbado.

Su posición aprovechará las estructuras elevadas.

**Tramo 5 — Zona de plataformas y derrumbes**

Después de Bat, los jugadores encontrarán una sección centrada en plataformas y estructuras inestables.

### A. Colapso por proximidad

Determinadas estructuras comenzarán a derrumbarse cuando los personajes se acerquen.

Secuencia:

1. Los jugadores se aproximan.
2. Aparecen grietas.
3. Comienzan a desprenderse pequeñas piedras.
4. La estructura presenta vibraciones.
5. Se escuchan crujidos.
6. Finalmente, la estructura colapsa.

Este tipo de derrumbe modificará el escenario, pero no causará daño directo a los personajes.

### B. Colapso por peso

Algunas plataformas estarán debilitadas y podrán derrumbarse cuando los personajes permanezcan sobre ellas.

Secuencia:

1. Los jugadores suben a la plataforma.
2. Aparecen grietas.
3. Se producen vibraciones.
4. Se escuchan crujidos.
5. La plataforma comienza a ceder.
6. Finalmente, colapsa.

Este tipo de derrumbe podrá causar daño si alcanza a alguno de los personajes.

### C. Advertencias

Ambos tipos tendrán señales visuales y sonoras:

- Grietas.
- Piedras desprendiéndose.
- Vibraciones.
- Crujidos.
- Sonidos de concreto debilitándose.

El tiempo de reacción será moderado.

## 7.4 Cooperación opcional — Sujetar una viga

En el interior del edificio derrumbado habrá una viga horizontal que bloquea un pasillo.

**Funcionamiento cooperativo:**

1. Un personaje se coloca en el punto de interacción.
2. Mantiene presionada su tecla de interacción.
3. La viga permanece levantada mientras mantiene la interacción.
4. El compañero atraviesa el pasillo.
5. Los jugadores pueden intercambiar posiciones si es necesario.

**Alternativas individuales:**

- Paso rápido mediante una interacción temporal.
- Ruta alternativa entre los escombros.

**Peligro:**

- La viga presenta señales de inestabilidad.
- Se escuchan crujidos.
- Aparecen grietas.
- Si cae sobre un personaje, causa daño.
- Si cae sin alcanzar a nadie, bloquea el pasillo.

La mecánica estará ubicada en la parte central del edificio.

## 7.5 Interior del edificio

El edificio tendrá dos secciones principales.

**Primera sección — Recorrido horizontal**

- Pasillos deteriorados.
- Restos de paredes.
- Columnas.
- Escombros.
- Pequeños desniveles.
- La viga cooperativa.

**Segunda sección — Recorrido vertical**

- Bloques de concreto.
- Escaleras destruidas.
- Fragmentos de pisos.
- Estructuras inclinadas.
- Plataformas estables.
- Plataformas inestables.

Durante el ascenso no aparecerán enemigos.

El desafío estará centrado en los saltos y las plataformas.

## 7.6 Salida cinematográfica

Los protagonistas llegan al techo del edificio.

Secuencia:

1. Alex y Eva salen por el techo.
2. Se detienen y observan el horizonte.
3. La cámara muestra inicialmente a ambos.
4. La cámara se aleja progresivamente.
5. Se revela la autopista destruida.
6. Se muestran los daños de la infraestructura.

## 7.7 Descenso del edificio

Después de la panorámica, los jugadores deberán descender mediante una rampa parcialmente destruida.

Características:

- Estructura inclinada.
- Huecos.
- Escombros.
- Pequeños saltos.
- Conexión entre el techo y la zona inferior.

No habrá enemigos durante este descenso.

## 7.8 Acceso final a la autopista

Los protagonistas encuentran una pequeña estructura derrumbada que bloquea el acceso.

Deberán:

1. Atravesar un pasaje horizontal entre paredes y bloques de concreto.
2. Superar acumulaciones de escombros.
3. Realizar pequeños saltos.
4. Llegar al acceso de la autopista.

Esta última sección no tendrá enemigos.

## 7.9 Enemigos

| Enemigo | Cantidad | Distribución |
|---|---:|---|
| Slim | 3 | Uno individual y posteriormente dos juntos. |
| Bat | 1 | Sobre un edificio parcialmente derrumbado. |

## 7.10 Recursos gráficos

Recursos principales:

- Escaleras destruidas.
- Edificios colapsados.
- Columnas y vigas.
- Paredes destruidas.
- Fragmentos de pisos.
- Bloques de concreto.
- Plataformas modulares.
- Escombros.
- Estructuras inclinadas.

Se priorizarán los sprites individuales y modulares.

No es necesario generar otro fondo completo si se pueden reutilizar las capas ambientales existentes.

## 7.11 Estado del sector

**Definido:**
- Encuentros con Slim y Bat.
- Peligros por proximidad y peso.
- Advertencias visuales y sonoras.
- Cooperación con viga.
- Ruta alternativa.
- Interior horizontal y vertical.
- Ascenso sin enemigos.
- Salida cinematográfica.
- Descenso por rampa.
- Acceso final mediante pasaje y pequeños saltos.

**Pendiente:**
- Dimensiones exactas.
- Ubicación precisa de los peligros.
- Tiempos de derrumbe.
- Tiempo del paso rápido.
- Dimensiones de la ruta alternativa.
- Integración de recursos modulares.
- Duración de la cinemática.

---

# 8. SECTOR 4 — ACCESO A LA AUTOPISTA

## 8.1 Descripción general

El Sector 4 representa la transición entre el distrito urbano destruido y la autopista elevada.

Después de atravesar la estructura derrumbada del Sector 3, Alex y Eva llegan a una zona de acceso a la autopista.

El recorrido combinará exploración, combate, plataformas y peligros ambientales.

La dificultad aumentará progresivamente.

## 8.2 Ambientación

- Acceso urbano a la autopista.
- Vehículos abandonados.
- Rampas.
- Restos de concreto.
- Barreras de seguridad.
- Infraestructura vial deteriorada.
- Estructuras metálicas.
- Atardecer rojizo.

## 8.3 Estructura del recorrido

**Tramo 1 — Exploración inicial**

Los protagonistas ingresan a una zona relativamente tranquila.

Se presentan vehículos abandonados, restos de concreto y pequeñas irregularidades del terreno.

**Tramo 2 — Encuentro con Slim**

Aparecen tres Slim simultáneamente.

Características:

- Los tres aparecen juntos.
- Se encuentran alrededor de vehículos abandonados.
- El combate se desarrolla en una misma zona.

**Tramo 3 — Encuentro con Bat**

Después de derrotar a los Slim aparecen dos Bat simultáneamente.

Distribución:

- Primer Bat: estructura elevada superior.
- Segundo Bat: estructura elevada inferior.

**Tramo 4 — Plataformas y obstáculos**

Después de Bat, los jugadores encontrarán:

- Rampas destruidas.
- Vehículos abandonados.
- Huecos en la carretera.
- Restos de concreto.
- Plataformas improvisadas.
- Desniveles.
- Estructuras metálicas.

### A. Huecos en la carretera

Los jugadores deberán saltar sobre las secciones donde el pavimento ha desaparecido.

### B. Derrumbes

Aparecerán fragmentos de concreto y estructuras que podrán desprenderse.

Existirán dos consecuencias:

- Algunos derrumbes causarán daño.
- Otros modificarán el recorrido y bloquearán zonas.

### C. Advertencias

Antes de cada derrumbe:

- Aparecen grietas.
- Se desprenden pequeños fragmentos.
- Se escuchan crujidos.
- Las estructuras presentan vibraciones.

El tiempo de reacción será moderado.

## 8.4 Cooperación opcional — Desplegar una rampa metálica

En la parte central del sector, después de superar los primeros encuentros y obstáculos, los protagonistas encontrarán una rampa metálica parcialmente levantada.

**Funcionamiento:**

1. Ambos personajes se colocan junto a la estructura.
2. Los dos mantienen presionadas sus teclas de interacción.
3. La rampa comienza a desplegarse.
4. Desciende hasta apoyarse sobre el desnivel.
5. Permanece desplegada permanentemente.
6. Ambos jugadores pueden cruzar.

**Ruta alternativa:**

Los jugadores podrán rodear la estructura mediante un camino entre los escombros.

La cooperación no será obligatoria.

## 8.5 Exploración posterior

Después de superar la rampa, los protagonistas llegan a una zona más despejada.

La presencia de obstáculos disminuye temporalmente.

Se presentan:

- Vehículos abandonados.
- Restos de concreto.
- Infraestructura destruida.
- Señales deterioradas.
- Espacios abiertos.

## 8.6 Revelación cinematográfica

Se realizará una secuencia de cámara para mostrar la autopista destruida.

Secuencia:

1. Alex y Eva se acercan a una zona despejada.
2. Comienza una breve secuencia cinematográfica.
3. La cámara muestra inicialmente a los protagonistas.
4. Se desplaza progresivamente.
5. Revela la enorme autopista destruida.
6. Se muestran vehículos abandonados y secciones colapsadas.
7. Finaliza la secuencia.
8. Los jugadores recuperan el control.

## 8.7 Exploración final

Después de la cinemática habrá un pequeño tramo de exploración.

Características:

- Vehículos abandonados.
- Escombros.
- Restos de concreto.
- Postes y señales deteriorados.
- Infraestructura urbana destruida.

No habrá enemigos ni peligros ambientales adicionales.

## 8.8 Entrada al Sector 5

Los protagonistas encuentran una rampa de concreto parcialmente destruida que conduce hacia la autopista elevada.

Deberán ascender por ella hasta llegar a la superficie de la carretera.

Esta rampa es diferente de la rampa metálica cooperativa.

## 8.9 Enemigos

| Enemigo | Cantidad | Distribución |
|---|---:|---|
| Slim | 3 | Simultáneos alrededor de vehículos. |
| Bat | 2 | Simultáneos en diferentes alturas. |

## 8.10 Recursos gráficos

- Vehículos abandonados.
- Rampas de concreto.
- Rampa metálica interactiva.
- Huecos de carretera.
- Barreras de seguridad.
- Escombros.
- Señales deterioradas.
- Plataformas y fragmentos de concreto.

## 8.11 Estado del sector

**Definido:**
- Tres Slim juntos.
- Dos Bat en diferentes alturas.
- Plataformas y obstáculos.
- Huecos y derrumbes.
- Advertencias visuales y sonoras.
- Tiempo moderado de reacción.
- Rampa metálica cooperativa.
- Ruta alternativa.
- Revelación cinematográfica.
- Exploración final sin enemigos.
- Acceso a la autopista elevada.

**Pendiente:**
- Dimensiones de la rampa metálica.
- Tiempo de despliegue.
- Configuración de interacción.
- Ubicación de obstáculos.
- Posiciones exactas de enemigos.
- Duración de la cinemática.
- Integración y pruebas.

---

# 9. SECTOR 5 — AUTOPISTA DESTRUIDA

## 9.1 Descripción general

El Sector 5 representa el tramo más peligroso del recorrido por la ciudad.

Alex y Eva finalmente llegan a una autopista elevada que presenta daños estructurales severos.

La carretera tiene grandes secciones destruidas, vehículos abandonados, fragmentos de concreto y zonas donde el pavimento ha desaparecido.

Esta sección combinará combates estratégicos, plataformas y peligros ambientales.

La dificultad será superior a la de los sectores anteriores.

El objetivo será atravesar la autopista y sobrevivir al gran derrumbe final que preparará el enfrentamiento contra Alfa.

## 9.2 Ambientación

- Autopista elevada.
- Carretera destruida.
- Vehículos accidentados.
- Camiones abandonados.
- Barreras de seguridad.
- Pilares de concreto.
- Puentes dañados.
- Grandes huecos.
- Estructuras parcialmente colapsadas.
- Atardecer rojizo.

## 9.3 Estructura del recorrido

**Tramo 1 — Entrada a la autopista**

Los protagonistas comienzan a explorar la carretera elevada.

Elementos:

- Vehículos abandonados.
- Camiones accidentados.
- Barreras deterioradas.
- Pequeños huecos.
- Restos de concreto.

**Tramo 2 — Primeros encuentros con Slim**

Se presentarán tres Slim de manera escalonada.

**Primer encuentro:**
- Un Slim individual.
- Aparece entre los vehículos abandonados, parcialmente oculto detrás de un automóvil accidentado.

**Segundo encuentro:**
- Aparecen dos Slim simultáneamente.
- Uno aparece desde el frente.
- El otro aparece desde una zona lateral.

Ambos encuentros estarán separados por un pequeño tramo de recorrido.

**Tramo 3 — Plataformas y obstáculos**

Después de los encuentros con Slim aparecerán:

- Grandes huecos en el pavimento.
- Fragmentos de carretera separados.
- Vehículos volcados.
- Barreras metálicas.
- Restos de concreto.
- Plataformas improvisadas.
- Secciones inclinadas.

Los jugadores deberán realizar saltos y aprovechar las superficies transitables.

Algunos vehículos y estructuras podrán utilizarse como plataformas.

**Tramo 4 — Introducción de Bat**

La aparición de Bat será progresiva.

**Primer encuentro:**
- Un Bat individual.
- Ubicado en una estructura elevada.

**Segundo encuentro:**
- Dos Bat simultáneamente.
- Ubicados en diferentes alturas.
- Aprovechan las estructuras superiores de la autopista.

**Tramo 5 — Combate estratégico**

Los jugadores encontrarán secciones donde deberán combatir mientras aprovechan los elementos del entorno.

Elementos:

- Vehículos accidentados.
- Barreras.
- Fragmentos de concreto.
- Diferentes alturas.
- Secciones estrechas.
- Huecos.

Los obstáculos deberán influir en el desplazamiento y la posición de combate.

## 9.4 Peligros ambientales

### A. Huecos en la carretera

- Grandes secciones donde el pavimento ha desaparecido.
- Fragmentos de carretera separados.
- Saltos entre superficies transitables.
- Vehículos y restos de concreto utilizables como plataformas.

### B. Derrumbes

- Fragmentos de concreto que caen.
- Barreras que se desprenden.
- Restos de estructuras que bloquean el camino.
- Secciones de carretera que pueden ceder.

Algunos derrumbes podrán causar daño y otros modificarán el recorrido.

### C. Advertencias

- Grietas.
- Pequeños fragmentos que se desprenden.
- Vibraciones.
- Sonidos de estructuras debilitándose.
- Tiempo moderado de reacción cuando el peligro sea previsible.

## 9.5 Progresión de dificultad

**Primera etapa — Dificultad moderada**

- Exploración.
- Un Slim individual.
- Dos Slim juntos.
- Primeros huecos y obstáculos.

**Segunda etapa — Dificultad elevada**

- Introducción de Bat.
- Un Bat individual y posteriormente dos.
- Encuentros a diferentes alturas.
- Plataformas más complicadas.
- Mayor presencia de estructuras debilitadas.

**Tercera etapa — Dificultad máxima**

- Últimos encuentros.
- Mayor cantidad de obstáculos.
- Secciones muy deterioradas.
- Mayor presión durante el desplazamiento.
- Preparación del derrumbe final.

## 9.6 Cooperación

No se introducirá una nueva mecánica cooperativa exclusiva.

La cooperación estará centrada en:

- Coordinar los combates.
- Vigilar diferentes posiciones.
- Ayudarse durante los desplazamientos.
- Superar los huecos.
- Evitar los derrumbes.

## 9.7 Gran derrumbe final

El sector finalizará con un gran colapso de la autopista.

Secuencia:

1. Los protagonistas avanzan por el último tramo.
2. Se escuchan fuertes crujidos.
3. Aparecen grietas en el pavimento.
4. Comienzan a desprenderse fragmentos de concreto.
5. La cámara muestra partes de la autopista debilitándose.
6. Una sección importante comienza a colapsar.
7. Los jugadores deben escapar de la zona.
8. Se produce el derrumbe de una gran parte de la autopista.

Este será el momento de mayor tensión del sector.

## 9.8 Primera presentación de Alfa

Durante la secuencia final comenzarán a aparecer indicios de una criatura mucho más peligrosa.

Elementos:

- Sonidos de una criatura de gran tamaño.
- Impactos que hacen vibrar las estructuras.
- Fragmentos de concreto que caen.
- Presentación parcial de la silueta de Alfa.

No se realizará todavía el combate completo.

La presentación servirá para anticipar el enfrentamiento final.

## 9.9 Enemigos

| Enemigo | Cantidad | Distribución |
|---|---:|---|
| Slim | 3 | Uno individual y posteriormente dos juntos. |
| Bat | 3 | Uno individual y posteriormente dos juntos. |

## 9.10 Recursos gráficos

- Carretera elevada.
- Secciones rotas.
- Vehículos accidentados.
- Camiones.
- Barreras metálicas.
- Pilares de concreto.
- Fragmentos de puentes.
- Plataformas.
- Escombros.
- Señales viales.
- Elementos para el gran derrumbe.

Se reutilizarán elementos compatibles de los sectores anteriores siempre que mantengan la coherencia visual.

## 9.11 Estado del sector

**Definido:**
- Autopista elevada.
- Tres Slim escalonados.
- Un Bat y posteriormente dos Bat.
- Plataformas y grandes huecos.
- Derrumbes.
- Dificultad progresiva.
- Cooperación mediante coordinación.
- Gran derrumbe final.
- Primera presentación de Alfa.

**Pendiente:**
- Distribución exacta.
- Dimensiones de plataformas.
- Ubicación de enemigos.
- Tiempos de derrumbe.
- Secuencia cinematográfica.
- Efectos de destrucción.
- Integración de recursos gráficos.
- Pruebas de dificultad.

---

# 10. SECTOR 6 — ALFA: JEFE FINAL

## 10.1 Descripción general

Alfa es el jefe final del Nivel 2 — La Ciudad Muerta.

Se trata de una criatura mutante de apariencia insectoide y anatomía monstruosa.

Su aparición representa el último gran obstáculo que Alex y Eva deberán superar durante su recorrido por la ciudad.

Alfa aparecerá desde una caja o contenedor similar a un cofre, ubicado entre los restos de la autopista destruida.

El enfrentamiento tendrá una introducción especial y contará con una transformación durante el combate.

## 10.2 Diseño visual

Características:

- Múltiples ojos.
- Anatomía con rasgos similares a un sapo.
- Boca enorme y deformada.
- Dientes largos y afilados.
- Lengua larga.
- Apariencia insectoide.
- Cuerpo monstruoso.
- Presencia intimidante.

Su diseño deberá comunicar que se trata de una mutación avanzada y mucho más peligrosa que los Slim y Bat.

## 10.3 Ubicación

El encuentro tendrá lugar entre los restos de la autopista destruida.

Elementos del escenario:

- Fragmentos de concreto.
- Vehículos abandonados.
- Escombros.
- Estructuras parcialmente destruidas.
- Espacio destinado al enfrentamiento.

La caja o cofre será el elemento principal de la presentación.

## 10.4 Introducción desde el cofre

La aparición de Alfa seguirá esta secuencia:

1. **IDLE CLOSED:** el contenedor permanece cerrado.
2. **OPENINIG:** comienza la animación de apertura.
3. **IDLE OPEN:** el contenedor permanece abierto y Alfa se muestra desde su interior.
4. Comienza el enfrentamiento.

Durante la introducción podrá pausarse brevemente el control de los jugadores para destacar la aparición.

## 10.5 Animaciones disponibles

Alfa dispone de diez animaciones:

| Nombre original | Función |
|---|---|
| ATACK1 | Primer ataque. |
| ATTACK2 | Segundo ataque. |
| DEATH | Muerte. |
| HURT | Recibir daño. |
| IDLE CLOSED | Contenedor cerrado. |
| IDLE OPEN | Contenedor abierto. |
| IDLE TRANSFORMED | Reposo después de transformarse. |
| OPENINIG | Apertura del contenedor. |
| TRANSFORM | Transformación. |
| WALK | Desplazamiento. |

Se deben conservar los nombres originales de las animaciones para facilitar su identificación e integración.

## 10.6 Primera etapa — Estado inicial

Después de salir del contenedor, Alfa comenzará el combate.

Animaciones:

- IDLE OPEN.
- WALK.
- ATACK1.
- ATTACK2.
- HURT.

El jefe podrá desplazarse, atacar y reaccionar al recibir daño.

## 10.7 Segunda etapa — Transformación

En un momento determinado del enfrentamiento, Alfa realizará una transformación.

Secuencia:

1. Se activa TRANSFORM.
2. Alfa completa la transformación.
3. Se activa IDLE TRANSFORMED.
4. Continúa el combate en su estado transformado.

La transformación deberá representar un cambio importante en la presentación del jefe.

Las condiciones exactas que activarán la transformación y los cambios de comportamiento todavía deberán definirse.

## 10.8 Derrota de Alfa

Cuando la vida del jefe llegue a cero:

1. Se detendrán sus acciones de combate.
2. Se reproducirá DEATH.
3. Se finalizará el enfrentamiento.
4. Se activará la secuencia de cierre del nivel.

Alfa no podrá continuar atacando después de su derrota.

## 10.9 Sistema de combate

El sistema deberá contemplar:

- Detección de los jugadores.
- Distancia de ataque.
- Alcance de cada ataque.
- Tiempo entre ataques.
- Reacción al recibir daño.
- Transiciones entre estados.
- Condiciones de transformación.
- Condición de derrota.

No establecer valores numéricos definitivos hasta realizar pruebas de equilibrio.

## 10.10 Recursos gráficos

- Sprite de Alfa.
- Las diez animaciones.
- Caja o cofre.
- Elementos de apertura del contenedor.
- Efectos visuales de transformación.
- Efectos de ataque.
- Efectos de impacto.
- Efectos de muerte.
- Decoración de la arena.

## 10.11 Estado del jefe

**Definido:**
- Diseño visual.
- Aparición desde un cofre.
- Secuencia de apertura.
- Diez animaciones disponibles.
- Transformación.
- Dos animaciones de ataque.
- Reacción al daño.
- Animación de muerte.
- Ubicación en la zona de la autopista.

**Pendiente:**
- Vida total.
- Daño de los ataques.
- Alcance.
- Velocidad.
- Tiempos entre ataques.
- Patrones de combate.
- Condición de transformación.
- Comportamiento transformado.
- Tamaño de la arena.
- Efectos visuales y sonoros.
- Equilibrio del enfrentamiento.

---

# 11. RESUMEN GENERAL DE ENEMIGOS

Los enemigos del Nivel 2 serán los Slim, los Bat y Alfa.

No se introducirán nuevos tipos de enemigos en esta versión.

## 11.1 Distribución por sector

| Sector | Slim | Bat | Alfa |
|---|---:|---:|---:|
| 1 — La superficie | 0 | 0 | 0 |
| 2 — Calles abandonadas | 3 | 1 | 0 |
| 3 — Distrito destruido | 3 | 1 | 0 |
| 4 — Acceso a la autopista | 3 | 2 | 0 |
| 5 — Autopista destruida | 3 | 3 | 0 |
| 6 — Alfa | — | — | 1 jefe |

La tabla representa los encuentros previstos, no una cantidad de enemigos simultáneos.

## 11.2 Reglas generales

- Los enemigos deberán tener comportamientos coherentes con sus animaciones.
- Los encuentros estarán distribuidos para evitar acumulaciones innecesarias.
- Los enemigos deberán reaccionar correctamente al recibir daño.
- Las colisiones y zonas de ataque deberán funcionar correctamente.
- No se introducirán enemigos adicionales sin actualizar la documentación.

---

# 12. RESUMEN DE MECÁNICAS COOPERATIVAS

La cooperación será una característica importante del nivel, pero no estará presente en todos los tramos.

| Sector | Mecánica | Tipo |
|---|---|---|
| 1 | Ayudar al compañero a subir a una plataforma. | Opcional |
| 2 | Empujar un automóvil entre ambos. | Opcional |
| 3 | Sujetar una viga para permitir el paso. | Opcional |
| 4 | Desplegar una rampa metálica. | Opcional |
| 5 | Coordinación durante combate y desplazamiento. | Cooperación general |
| 6 | Combate conjunto contra Alfa. | Cooperación general |

## 12.1 Reglas

- Las interacciones opcionales deben tener alternativas individuales.
- No se debe bloquear permanentemente el progreso por falta de cooperación.
- Las interacciones deben tener señales visuales claras.
- Los dos jugadores deben poder identificar cuándo es necesario interactuar.
- Las animaciones deben sincronizarse con el comportamiento de las estructuras.

---

# 13. PELIGROS AMBIENTALES

Los principales peligros ambientales serán:

### 13.1 Huecos y abismos

- Secciones donde el pavimento ha desaparecido.
- Saltos entre plataformas.
- Diferentes alturas.
- Superficies transitables separadas.

### 13.2 Derrumbes

- Caída de concreto.
- Plataformas que ceden.
- Estructuras que colapsan.
- Restos que bloquean caminos.

### 13.3 Estructuras inestables

- Plataformas que reaccionan al peso.
- Vigas debilitadas.
- Paredes que colapsan por proximidad.

### 13.4 Advertencias

Cuando corresponda, los peligros tendrán:

- Grietas.
- Vibraciones.
- Fragmentos desprendiéndose.
- Sonidos de crujidos.
- Tiempo moderado de reacción.

Los peligros deberán comunicar claramente su funcionamiento.

No deberán producir daño de manera arbitraria cuando exista la posibilidad de anticiparlos.

---

# 14. RECURSOS GRÁFICOS Y REUTILIZACIÓN

La producción visual del Nivel 2 deberá priorizar los recursos modulares y reutilizables.

No es necesario generar un fondo completo diferente para cada sector.

## 14.1 Elementos compartidos

Se podrán reutilizar, cuando corresponda:

- Cielo y atardecer rojizo.
- Edificios lejanos.
- Siluetas urbanas.
- Vehículos abandonados.
- Escombros.
- Elementos de concreto.
- Decoración urbana.
- Iluminación ambiental.

## 14.2 Recursos específicos por sector

| Sector | Recursos principales |
|---|---|
| 1 | Avenida, vehículos, escombros, huecos y plataformas. |
| 2 | Edificios urbanos, automóvil interactivo, calles y plataformas. |
| 3 | Escaleras destruidas, edificios colapsados y piezas modulares. |
| 4 | Rampas, vehículos, estructuras metálicas y acceso a autopista. |
| 5 | Carretera elevada, barreras, pilares, vehículos accidentados y grandes huecos. |
| 6 | Alfa, cofre y efectos de transformación y combate. |

## 14.3 Requisitos técnicos de los sprites

- PNG.
- Transparencia real.
- Sprites individuales cuando corresponda.
- Spritesheets organizadas por categorías.
- Escala visual consistente.
- Sin elementos cortados.
- Pixel art limpio.
- Perspectiva lateral 2D.
- Preparados para Unity 6.

Los elementos que formen parte de la jugabilidad deberán permitir configurar colliders independientes.

---

# 15. IMPLEMENTACIÓN EN UNITY

La implementación deberá respetar el diseño documentado.

## 15.1 Organización del escenario

El Nivel 2 se construirá como una escena continua dividida en seis sectores.

La organización interna deberá facilitar:

- Identificación de cada sector.
- Control de enemigos.
- Activación de obstáculos.
- Interacciones cooperativas.
- Transiciones cinematográficas.
- Control de cámara.
- Reinicio completo del nivel.

## 15.2 Organización de objetos

Se recomienda mantener una estructura organizada por sectores y categorías.

Ejemplo conceptual:

- Nivel 2
  - Sector 1 — La superficie
    - Environment
    - Platforms
    - Obstacles
    - Interactions
  - Sector 2 — Calles abandonadas
    - Environment
    - Enemies
    - Platforms
    - Interactions
  - Sector 3 — Distrito destruido
    - Environment
    - Enemies
    - Collapse Systems
    - Platforms
    - Interactions
  - Sector 4 — Acceso a la autopista
    - Environment
    - Enemies
    - Hazards
    - Ramp Interaction
  - Sector 5 — Autopista destruida
    - Environment
    - Enemies
    - Platforms
    - Collapse Systems
    - Cinematics
  - Sector 6 — Alfa
    - Boss Arena
    - Alfa
    - Container
    - Boss Effects
    - Cinematics

Esta organización es una propuesta de estructura de jerarquía y no obliga a utilizar nombres concretos de scripts o prefabs.

## 15.3 Animaciones

Cada personaje y enemigo deberá tener sus animaciones correctamente integradas.

Se deberá revisar:

- Velocidad de reproducción.
- Transiciones.
- Orientación.
- Pivotes.
- Colisiones.
- Eventos de animación.
- Sincronización con ataques.
- Reacciones al daño.

No modificar los sprites originales innecesariamente.

## 15.4 Cinemáticas

Las secuencias importantes deberán integrarse de forma que no interrumpan incorrectamente el estado de los jugadores.

Momentos principales:

- Panorámica del Sector 2.
- Salida cinematográfica del Sector 3.
- Revelación de la autopista en el Sector 4.
- Gran derrumbe del Sector 5.
- Presentación de Alfa.
- Derrota de Alfa.

## 15.5 Reinicio del nivel

Si cualquiera de los personajes muere, se reiniciará completamente el Nivel 2.

El reinicio deberá restablecer:

- Posiciones de los jugadores.
- Enemigos.
- Vida de los enemigos.
- Estado de Alfa.
- Plataformas.
- Derrumbes.
- Vehículos desplazables.
- Rampas desplegadas.
- Vigas.
- Interacciones.
- Progreso de las cinemáticas.

No deberá conservarse un estado parcial de los mecanismos o enemigos después del reinicio.

---

# 16. DETALLES PENDIENTES DE PRODUCCIÓN

Aunque el diseño general del nivel está definido, todavía existen detalles que deberán resolverse durante la producción.

## 16.1 Diseño espacial

- Longitud exacta de cada sector.
- Dimensiones de los escenarios.
- Distancias entre enemigos.
- Alturas de las plataformas.
- Ubicación de los obstáculos.
- Tamaño de los huecos.
- Distribución de las rutas alternativas.

## 16.2 Combate

- Vida de cada enemigo.
- Daño de los ataques.
- Velocidad de los enemigos.
- Tiempos de ataque.
- Alcance de las colisiones.
- Equilibrio entre los dos personajes.

## 16.3 Interacciones

- Duración de las interacciones.
- Configuración de teclas.
- Distancias de activación.
- Velocidad de desplazamiento de objetos.
- Condiciones de cancelación.

## 16.4 Alfa

- Vida.
- Daño.
- Ataques.
- Patrones.
- Transformación.
- Vulnerabilidad.
- Equilibrio de las fases.

## 16.5 Arte y sonido

- Integración definitiva de todos los sprites.
- Efectos de iluminación.
- Sonidos ambientales.
- Sonidos de derrumbes.
- Sonidos de enemigos.
- Música de combate.
- Efectos del jefe.

## 16.6 Pruebas

- Recorrido completo con dos jugadores.
- Pruebas de plataformas.
- Pruebas de cooperación.
- Pruebas de combate.
- Pruebas de reinicio.
- Pruebas de colisiones.
- Pruebas de rendimiento.
- Pruebas de las cinemáticas.

---

# 17. CRITERIOS PARA CONSIDERAR COMPLETADO EL NIVEL

El Nivel 2 estará listo cuando:

1. Los seis sectores puedan recorrerse de principio a fin.
2. Los dos personajes funcionen correctamente.
3. Todos los enemigos aparezcan en las zonas previstas.
4. Las plataformas y los obstáculos funcionen correctamente.
5. Las interacciones cooperativas puedan completarse.
6. Las rutas alternativas sean transitables.
7. Los peligros ambientales tengan advertencias correctas.
8. Las cinemáticas funcionen sin bloquear el control indebidamente.
9. Alfa pueda realizar todas sus acciones.
10. La transformación de Alfa funcione correctamente.
11. La animación de muerte finalice el combate.
12. El reinicio completo funcione cuando cualquiera de los jugadores muera.
13. No existan errores graves de colisiones, animaciones o progresión.
14. El nivel pueda completarse en cooperativo local.

---

# 18. RESULTADO ESPERADO

Al completar el Nivel 2, Alex y Eva habrán atravesado seis sectores de una ciudad devastada.

Durante el recorrido habrán experimentado:

- El primer contacto con la superficie.
- La exploración de calles abandonadas.
- Los primeros encuentros contra Slim y Bat.
- La superación de edificios destruidos.
- Peligros ambientales y derrumbes.
- Mecánicas cooperativas opcionales.
- El acceso a una autopista elevada.
- La destrucción de grandes estructuras.
- La aparición de una criatura mutante avanzada.
- El enfrentamiento final contra Alfa.

La derrota de Alfa marcará el cierre de su recorrido por la ciudad destruida y permitirá continuar hacia la siguiente etapa de la historia.

---

# FIN DEL DOCUMENTO MAESTRO
## LAST DAWN — NIVEL 2: LA CIUDAD MUERTA

**Estado:** Diseño general de los seis sectores consolidado.

**Pendiente:** Producción de recursos faltantes, implementación en Unity, equilibrio y pruebas de jugabilidad.