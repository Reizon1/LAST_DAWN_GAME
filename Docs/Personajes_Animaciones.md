# LAST DAWN
## Complemento del documento de diseño — Personajes, armas y animaciones

**Motor:** Unity 6 — URP  
**Estilo visual:** Pixel art detallado Hi-Bit  
**Tipo de juego:** Acción y plataformas 2D cooperativo local  
**Personajes principales:** Alex y Eva  
**Estado:** Arte definitivo de Alex y Eva integrado (noviembre de 2026). Ver «Integración del arte definitivo» más abajo.

---

## Decisiones cerradas en la revisión (noviembre de 2026)

| Tema | Decisión |
|---|---|
| Pistola de Alex | Munición infinita, sin recarga, solo dispara en horizontal hacia donde mira. |
| Ataques de Eva en el prototipo | Solo Horizontal Slash y Air Slash. Upward Slash y Heavy Attack quedan pendientes y no se implementan hasta nueva decisión. |
| Interacción cooperativa | Se mantiene pulsado el botón de interactuar mientras dura la operación, así que la animación Interact necesita inicio, bucle y salida. |
| Controles | Teclado compartido para dos jugadores, sin mandos (ver «Nivel1Bunker.md», sección 11). |
| Escala y resolución | 640×360 px de referencia y 32 PPU (ver sección 8.5). |

---

## Integración del arte definitivo (noviembre de 2026)

El arte entregado por el usuario (zip «Personajes e Animaciones») se integra con `Tools/art/import_characters.py`. Los originales, sin modificar, están en `Tools/art/source/personajes`.

- **Asignación:** la tiradora con abrigo y pistola de plasma es Alex; el combatiente con katana es Eva (§3: el arma define el personaje).
- **Píxeles:** el arte nativo mide 32×40 px por fotograma. Varias hojas llegaron ampliadas a escalas no enteras; el script recupera los píxeles originales y solo usa la mitad de cada hoja que mira a la derecha (el juego voltea con flipX).
- **Escala:** el personaje mide 40 px y se muestra a 1,75 u (56 px de pantalla) con 22,86 PPU, para no cambiar el colisionador ni la jugabilidad (decisión del usuario). Lienzo de 96×64 px con los pies en el borde inferior.
- **Agacharse:** cuatro estados: `Crouch_Start` (bajar), `Crouch` (bucle quieto), `Crouch_Walk` (caminar agachado) y `Crouch_End` (levantarse). Si se levanta caminando, pasa a `Walk` sin esperar al final del clip.
- **Aterrizar moviéndose:** `Land` se corta y pasa a `Walk` o `Run` (antes esperaba al final del clip y el personaje avanzaba con la postura de aterrizaje).
- **Disparo de Alex:** levanta el arma (`AimPistol`, 0,1 s) y entonces sale el disparo. Mientras sigue disparando (pulsando seguido o manteniendo F) se queda con el arma en alto (`AimHold`, `AimWalk`, `AimRun`) y cada disparo es un fogonazo (`ShootPistol`, `ShootWalk`, `ShootRun`). Al dejar de disparar, a los 0,45 s baja el arma (`ShootRecovery`). Valores en `PlasmaPistolConfig` (`raiseTime`, `aimHoldTime`, `autoFireWhileHeld`).
- **Tajo de Eva:** katana en alto, atrás, hacia delante y extendida, sin los fotogramas con chispas de la hoja (tapaban media hoja y parecía que chocaba con algo). La animación empieza al empezar el ataque (`KatanaAttack.SlashStarted`), no en el impacto.
- **Para ajustar una animación:** se cambia la tabla `CLIPS` del script (fotogramas, fps y eventos), se ejecuta y se reconstruye el nivel.

| Clip | Origen en el zip |
|---|---|
| Idle, Walk | Hojas de idle y caminata de cada personaje |
| Run | La caminata a más fps (no hay hoja de carrera) |
| Jump, Fall, Land | Hoja de salto: impulso, tramo en el aire y aterrizaje |
| Crouch (y Shoot Crouch de Alex) | Hoja de agacharse: bajar, bucle y levantarse |
| Crouch Walk | Generada desde la postura agachada: los pies se alternan en un ciclo de 8 fotogramas y el cuerpo baja 1 px al cruzarse (no hay hoja de caminar agachado) |
| Aim Pistol, Aim Hold, Shoot Pistol, Recovery | Hoja de disparo de Alex: subir (2-3), en alto (3), fogonazo (4-7), bajar (13-15) |
| Aim Walk / Aim Run, Shoot Walk / Shoot Run | Torso de apuntado o de disparo sobre las piernas de la caminata |
| Shoot Jump | Fotogramas del salto con la pistola al frente |
| Horizontal Slash, Air Slash, Attack Recovery | Hoja de ataque de Eva (22, 23, 24 y 30-36); impacto a 0,08 s (37,5 fps) |
| Take Damage, Death | Alex: hoja «Muerte y daño». Eva: hoja de muerte (los primeros fotogramas de tambaleo sirven como daño) |
| Interact (inicio, bucle, salida) | Hoja de agacharse: no hay hoja de interacción |

**Faltan en el arte entregado (provisional hasta que exista):** carrera, interacción, daño de Eva, tajo aéreo propio, caminar agachado y disparo en carrera o agachado.

---

# 1. Objetivo del documento

Este apartado complementa el documento de diseño del Nivel 1 de *Last Dawn*. No reemplaza ni modifica los acontecimientos, escenarios o mecánicas que ya se definieron para ese nivel.

Su propósito es establecer una guía visual y técnica para diseñar a los protagonistas, sus armas y sus animaciones.

No se busca únicamente crear dos personajes visualmente atractivos. Se necesita que ambos tengan movimientos naturales, animaciones fluidas y un comportamiento coherente al desplazarse, utilizar sus armas, atacar, recibir daño e interactuar con el entorno.

La documentación servirá como referencia para generar los sprites mediante herramientas de IA y posteriormente integrarlos en Unity 6.

Los diseños deben mantener coherencia entre todas sus animaciones, evitando que los personajes cambien de apariencia, proporciones, vestimenta o equipamiento de un fotograma a otro.

# 2. Dirección artística general

Los personajes deben seguir una dirección artística común para que parezcan pertenecer al mismo videojuego.

### 2.1. Estilo visual

- Pixel art detallado de estilo Hi-Bit.
- Inspiración visual en juegos como *Metal Slug*, adaptada a la identidad de *Last Dawn*.
- Perspectiva lateral 2D.
- Proporciones relativamente realistas dentro del estilo pixel art.
- Apariencia adulta y militar.
- Ropa táctica funcional y desgastada.
- Tecnología futurista moderada, sin exageraciones.
- Armas reconocibles y con detalles visuales.
- Animaciones con movimiento natural y buena lectura visual.

Los personajes no deben parecer caricaturas, robots ni soldados con armaduras excesivamente grandes.

### 2.2. Coherencia visual

Todos los sprites deberán conservar:

- Las mismas proporciones corporales.
- La misma altura y dimensiones generales.
- La misma vestimenta y equipamiento.
- Los mismos colores principales.
- El mismo diseño de rostro y cabello.
- La misma apariencia de las armas.
- La misma perspectiva y orientación lateral.
- El mismo nivel de detalle y estilo de pixel art.

No se deben generar animaciones como imágenes independientes sin utilizar una referencia visual aprobada del personaje.

La referencia principal será el diseño definitivo de cada protagonista.

# 3. Diseño de personajes

## 3.1. Alex — Ingeniero principal

**Rol narrativo:** Ingeniero responsable de aspectos técnicos del proyecto de preservación humana.

**Identidad visual:** Técnico, calculador y preparado para sobrevivir en un entorno hostil.

### Apariencia propuesta

- Hombre adulto, de unos 30 a 35 años.
- Pelo corto oscuro.
- Barba corta.
- Visor o gafas tecnológicas sobre la frente, que lo hacen reconocible de lejos.
- Complexión física funcional y atlética.
- Chaqueta militar reforzada.
- Pantalones tácticos.
- Botas militares.
- Guantes tecnológicos.
- Cinturón con herramientas y dispositivos.
- Equipamiento técnico integrado en su vestimenta.

### Paleta de colores propuesta

- Gris oscuro.
- Negro.
- Azul tecnológico.
- Pequeños detalles metálicos.

Los colores deberán permitir distinguirlo claramente de Eva.

### Arma principal: pistola de plasma

Alex utiliza una pistola de plasma como arma principal.

Su estilo de combate está basado en los ataques a distancia.

El arma debe tener una apariencia futurista, compacta y funcional. No debe parecer un arma excesivamente grande que dificulte las animaciones del personaje.

### Manejo del arma

Alex lleva la pistola de plasma en la mano durante todo el juego. No existe animación de desenfundar ni de guardar el arma.

La pistola forma parte de todas sus animaciones y debe mantener el mismo diseño, tamaño y posición de la mano en cada fotograma.

La secuencia de disparo propuesta es:

1. **Apuntar:** orienta el arma hacia el objetivo.
2. **Disparar:** realiza el movimiento de disparo.
3. **Recuperar:** vuelve a una posición estable después del disparo.

La transición entre estos movimientos debe ser natural y debe poder ejecutarse sin interrumpir el movimiento del personaje.

Reglas de disparo (definidas): la munición es infinita y no hay recarga. Alex dispara solo en horizontal, en la dirección en la que mira, sin apuntado diagonal ni vertical por ahora.

## 3.2. Eva — Militar especializada en seguridad y contención

**Rol narrativo:** Militar especializada en seguridad y contención.

**Identidad visual:** Firme, disciplinada y preparada para enfrentamientos cercanos.

### Apariencia propuesta

- Mujer adulta, de unos 30 años.
- Complexión atlética.
- Cabello oscuro recogido en una cola alta para facilitar el movimiento.
- Pequeña cicatriz en la mejilla.
- Uniforme táctico militar.
- Armadura ligera y protecciones.
- Pantalones tácticos.
- Botas militares.
- Guantes y equipamiento de seguridad.

### Paleta de colores propuesta

- Verde militar.
- Negro.
- Gris oscuro.
- Pequeños detalles en arena o gris claro.

Se evita el rojo para que no se confunda con las luces de emergencia del búnker.

Su silueta debe diferenciarse claramente de Alex, incluso cuando ambos se encuentren en movimiento.

### Arma principal: katana

Eva utiliza una katana como arma principal.

Su estilo de combate se basa en ataques cuerpo a cuerpo, movimientos rápidos y cortes precisos.

El arma debe conservar una apariencia metálica tradicional con detalles tecnológicos discretos.

La hoja es de metal claro, con marcas grabadas discretas y sin brillo de color, para que no se confunda con el plasma azul de Alex.

**Postura en reposo:** Eva sostiene la katana en una mano, a la altura de la cadera, con la hoja apuntando en diagonal hacia abajo y hacia adelante. No se muestra vaina, para no complicar las animaciones.

### Manejo del arma

Eva lleva la katana en la mano durante todo el juego. No existe animación de desenfundar ni de envainar el arma.

La katana forma parte de todas sus animaciones y debe mantener el mismo diseño, tamaño y posición de la mano en cada fotograma.

La secuencia de ataque propuesta es:

1. **Anticipar:** prepara el movimiento de corte.
2. **Atacar e impactar:** realiza el movimiento correspondiente al tipo de corte; el arma atraviesa el área de ataque y puede producir un efecto visual de filo.
3. **Recuperar:** vuelve a una posición estable después del ataque.

El movimiento debe respetar la posición de las manos, la empuñadura y la orientación de la hoja.

No debe parecer que Eva simplemente mueve un objeto separado de su cuerpo.

# 4. Sistema de animaciones de los protagonistas

Cada personaje tendrá animaciones propias, pero ambos deberán compartir una estructura de estados coherente.

Las animaciones se dividirán en movimientos generales, combate, interacción y estados especiales.

## 4.1. Animaciones generales de Alex y Eva

| Animación | Descripción |
|---|---|
| Idle | Personaje en reposo con el arma en la mano, con pequeños movimientos naturales. |
| Walk | Caminata normal. |
| Run | Carrera.|
| Jump | Impulso y salto. |
| Fall | Caída después de perder contacto con una plataforma. |
| Land | Aterrizaje después de un salto o caída. |
| Take Damage | Reacción al recibir daño. |
| Death | Animación de muerte. |
| Interact | Interacción con paneles, palancas y elementos del escenario. En los mecanismos cooperativos se mantiene pulsado el botón: necesita animación de inicio, bucle mientras se mantiene y salida al soltar. |

En todas las animaciones los personajes llevan el arma en la mano. No existen animaciones de desenfundar ni de guardar el arma.

No hay botón de correr. Walk se reproduce al acelerar o a velocidad reducida y Run a velocidad máxima de desplazamiento (PROVISIONAL).

Las animaciones deberán adaptarse a la personalidad y al equipamiento de cada protagonista.

Por ejemplo, Alex puede tener una postura más técnica al desplazarse, mientras que Eva puede presentar una postura más militar y disciplinada.

## 4.2. Animaciones de Alex con pistola

Alex necesita un conjunto específico de animaciones para representar correctamente el uso de su arma.

| Animación | Descripción |
|---|---|
| Aim Pistol | Adopta la postura de apuntado. |
| Shoot Pistol | Ejecuta el movimiento de disparo. |
| Shoot Recovery | Recupera la postura después del disparo. |
| Shoot Walk | Dispara mientras camina. |
| Shoot Run | Dispara mientras corre. |
| Shoot Jump | Dispara en el aire. |

Alex puede disparar caminando, corriendo y en el aire, sin detener su movimiento.

### Efectos visuales del disparo

El disparo debe incorporar efectos visuales independientes del sprite principal:

- Destello en la boca del arma.
- Proyectil de plasma azul o cian.
- Pequeña estela luminosa.
- Efecto de impacto al alcanzar un enemigo.
- Partículas o destellos en el punto de impacto.

Los efectos deberán sincronizarse con el momento exacto del disparo.

## 4.3. Animaciones de Eva con katana

Eva tendrá animaciones específicas para el manejo y los ataques con su katana.

| Animación | Descripción |
|---|---|
| Horizontal Slash | Ejecuta un corte horizontal. **Incluida en el prototipo.** |
| Attack Recovery | Recupera la postura después del ataque. **Incluida en el prototipo.** |
| Air Slash | Tajo horizontal en el aire. **Incluida en el prototipo.** |
| Upward Slash | Ejecuta un corte ascendente. **PENDIENTE: fuera del prototipo.** |
| Heavy Attack | Realiza un ataque fuerte con mayor preparación. **PENDIENTE: fuera del prototipo.** |

Eva puede realizar el tajo horizontal en el aire. En el suelo se detiene un instante al cortar, lo que refuerza su papel de combatiente cuerpo a cuerpo.

### Efectos visuales de los ataques

Los ataques podrán incluir:

- Estela del movimiento de la hoja.
- Efecto de corte.
- Pequeñas partículas al impactar.
- Reacción visual del enemigo.
- Retroceso del objetivo cuando corresponda.

Los efectos no deben ocultar completamente al personaje ni dificultar la lectura de los ataques.

El prototipo incluye solo el tajo horizontal (en el suelo y en el aire). El tajo ascendente y el ataque fuerte son una propuesta pendiente de decisión y no se implementan por ahora. Los valores de daño todavía están pendientes.

# 5. Fluidez y transiciones entre animaciones

Este apartado es especialmente importante.

No basta con que cada animación se vea bien por separado. Todas deben funcionar correctamente cuando se conectan durante el gameplay.

Por ejemplo, si Alex está corriendo y el jugador presiona el botón de disparo, la transición debe mostrar un cambio coherente de postura.

No debe producirse un salto visual entre dos posiciones completamente diferentes.

### 5.1. Transiciones necesarias

Se deberán contemplar las siguientes transiciones:

- Idle → Walk.
- Walk → Run.
- Run → Walk.
- Walk → Jump.
- Run → Jump.
- Jump → Fall.
- Fall → Land.
- Land → Idle.
- Idle → Attack.
- Walk → Attack.
- Run → Attack.
- Jump → Attack.
- Attack → Recovery.
- Recovery → Idle.
- Cualquier estado compatible → Take Damage.
- Take Damage → Estado anterior o estado permitido.
- Estado de vida → Death.

Las transiciones deberán respetar las condiciones de movimiento y combate.

### 5.2. Reglas de fluidez

- Evitar movimientos bruscos.
- Mantener la continuidad de la posición corporal.
- Utilizar anticipación antes de los ataques.
- Mostrar claramente el momento del impacto.
- Incorporar recuperación después de los ataques.
- Evitar que los brazos o las piernas cambien de posición sin transición.
- Mantener la orientación lateral del personaje.
- Evitar cambios repentinos en el tamaño o la silueta.
- Evitar que las armas atraviesen el cuerpo de forma visualmente incorrecta.
- Mantener una velocidad de animación coherente con el movimiento representado.

Cada animación deberá tener una duración adecuada a su función. No todas necesitan la misma cantidad de fotogramas.

# 6. Sistema de combate y daño

Los protagonistas tendrán estilos de combate diferentes.

| Característica | Alex | Eva |
|---|---|---|
| Arma principal | Pistola de plasma | Katana |
| Tipo de combate | Distancia | Cuerpo a cuerpo |
| Ataque | Proyectil | Corte |
| Efecto visual | Plasma luminoso | Estela de corte |
| Identidad de combate | Precisión y distancia | Ataques cercanos |

### 6.1. Recepción de daño

Cuando un enemigo ataque a un protagonista:

1. Se detecta la colisión o el impacto.
2. Se aplica el daño correspondiente.
3. Se reproduce la animación de recibir daño.
4. Se muestra una reacción visual.
5. El personaje recupera el control cuando termina la reacción, según las reglas del combate.

Cada personaje comienza con **100 puntos de vida**, según las reglas generales definidas para el juego.

### 6.2. Muerte

Cuando la vida de un personaje llega a cero:

- Se reproduce su animación de muerte.
- Se detiene su participación en el combate.
- Se aplica la regla cooperativa ya definida: si cualquiera de los jugadores muere, se reinicia el nivel completo.

No habrá un sistema de reanimación o reaparición individual.

### 6.3. Reglas cooperativas

- Los protagonistas no pueden hacerse daño entre sí.
- Ambos personajes deben poder combatir y desplazarse simultáneamente.
- Las animaciones no deben impedir que el otro jugador continúe jugando.
- Las interacciones cooperativas deberán conservar las reglas establecidas en el diseño del nivel.

# 7. Animaciones de enemigos del Nivel 1

Los enemigos también deben contar con animaciones coherentes con el estilo visual de los protagonistas.

## 7.1. Rata mutada

Enemigo rápido que representa una amenaza inicial para los protagonistas.

Animaciones necesarias:

- Idle.
- Run.
- Attack.
- Take Damage.
- Death.

Su movimiento debe ser rápido y agresivo, con una silueta que permita identificarlo fácilmente.

Diseño visual:

- Tamaño de un perro mediano y postura encorvada.
- Zonas sin pelo, con piel rosada grisácea.
- Ojos amarillo verdoso brillantes.
- Dientes largos.
- Cola larga con llagas.

## 7.2. Cucaracha gigante

Enemigo más lento y resistente que la rata mutada.

Animaciones necesarias:

- Idle.
- Walk.
- Attack.
- Take Damage.
- Death.

Su desplazamiento debe transmitir peso y resistencia.

Los movimientos no deben parecer idénticos a los de la rata.

Diseño visual:

- Exoesqueleto marrón muy oscuro con placas agrietadas.
- Antenas largas.
- Mandíbulas grandes.
- Los bordes de las grietas llevan un leve brillo verde que sugiere radiación y ayuda a que se lea sobre el hormigón gris.

# 8. Reglas de producción de sprites mediante IA

Esta sección establece cómo deberán generarse los recursos visuales.

La IA deberá trabajar utilizando referencias aprobadas y respetando las especificaciones del documento.

### 8.1. Diseño antes de animación

El orden de producción será:

1. Crear el diseño visual definitivo de Alex.
2. Revisar y aprobar su apariencia.
3. Crear el diseño visual definitivo de Eva.
4. Revisar y aprobar su apariencia.
5. Crear las referencias de las armas.
6. Definir las poses principales de combate.
7. Generar las animaciones.
8. Revisar la continuidad de los fotogramas.
9. Corregir errores visuales.
10. Preparar los sprites para Unity.

No se deberá comenzar a generar todas las animaciones antes de aprobar los diseños de referencia.

### 8.2. Reglas para cada spritesheet

Cada spritesheet deberá cumplir estas condiciones:

- Fondo transparente.
- Fotogramas organizados correctamente.
- Dimensiones coherentes.
- Misma escala del personaje.
- Misma posición de referencia cuando corresponda.
- Sin cambios inesperados en la vestimenta.
- Sin cambios en el diseño del arma.
- Sin elementos visuales duplicados.
- Sin partes del cuerpo deformadas.
- Sin pérdida de detalles entre fotogramas.

Cada animación deberá poder revisarse individualmente.

### 8.3. Revisión de calidad

Antes de utilizar una animación en Unity, se deberá comprobar:

- Que los fotogramas estén en el orden correcto.
- Que el movimiento sea fluido.
- Que no existan saltos de posición.
- Que las proporciones se mantengan.
- Que las armas estén correctamente sujetas.
- Que el arma sea idéntica en todos los fotogramas, sin cambios de tamaño, forma ni posición de la mano.
- Que las manos mantengan una posición coherente.
- Que las animaciones de ataque tengan anticipación, impacto y recuperación.
- Que los efectos visuales estén correctamente sincronizados.

Si una animación presenta errores, deberá corregirse antes de integrarse.

### 8.4. Especificaciones técnicas iniciales

Valores de partida para generar los sprites. Se ajustarán después de probarlos en Unity sobre el escenario del búnker.

| Elemento | Tamaño de lienzo por fotograma | Referencia de tamaño |
|---|---|---|
| Alex y Eva | 64×64 px | Personaje de unos 56 px de alto. |
| Rata mutada | 48×32 px | Más baja que los protagonistas, pero alargada. |
| Cucaracha gigante | 64×40 px | Más grande y pesada que la rata. |

**Paleta limitada:** cada personaje y cada enemigo usará una paleta de entre 24 y 32 colores, definida en su diseño de referencia y respetada en todas las animaciones.

Todos los fotogramas de un mismo personaje o enemigo deberán usar el mismo tamaño de lienzo y la misma posición de referencia para los pies.

### 8.5. Escala y resolución de referencia (definido)

| Elemento | Valor |
|---|---|
| Resolución de referencia | 640×360 px (16:9), escalada solo con múltiplos enteros |
| Pixels Per Unit | 32 en todos los sprites (1 unidad = 32 px = 1 metro del juego) |
| Alex y Eva | Lienzo de 64×64 px = 2×2 unidades. Personaje de 56 px = 1,75 unidades |
| Rata mutada | Lienzo de 48×32 px = 1,5×1 unidades |
| Cucaracha gigante | Lienzo de 64×40 px = 2×1,25 unidades |
| Pivote | Parte inferior central (pies) |
| Filtro | Point (no filter), sin compresión |

Los sprites no se rotan ni se escalan con valores no enteros dentro del juego.

# 9. Organización de los recursos

Se propone la siguiente estructura para mantener los archivos organizados:

```text
Assets/
└── Art/
    ├── Characters/
    │   ├── Alex/
    │   │   ├── References/
    │   │   ├── Idle/
    │   │   ├── Movement/
    │   │   ├── Combat/
    │   │   ├── Damage/
    │   │   └── Death/
    │   │
    │   └── Eva/
    │       ├── References/
    │       ├── Idle/
    │       ├── Movement/
    │       ├── Combat/
    │       ├── Damage/
    │       └── Death/
    │
    ├── Weapons/
    │   ├── PlasmaPistol/
    │   └── Katana/
    │
    └── Enemies/
        ├── MutatedRat/
        └── GiantCockroach/
```

### Ejemplos de nombres de archivos

```text
alex_idle.png
alex_walk.png
alex_run.png
alex_jump.png
alex_fall.png
alex_aim_pistol.png
alex_shoot_pistol.png
alex_damage.png
alex_death.png

eva_idle.png
eva_walk.png
eva_run.png
eva_jump.png
eva_fall.png
eva_horizontal_slash.png
eva_upward_slash.png
eva_heavy_attack.png
eva_damage.png
eva_death.png
```

Los nombres definitivos podrán ajustarse según el formato de exportación y la organización de Unity.

# 10. Consideraciones para la integración en Unity 6

Una vez aprobados los sprites, se realizará su integración en Unity.

Se deberá contemplar:

- Importación de imágenes PNG.
- Configuración de Sprite Mode.
- Pixels Per Unit = 32 para todos los sprites (ver 8.5).
- Configuración de Filter Mode apropiado para pixel art.
- Preparación de clips de animación.
- Configuración del Animator Controller.
- Definición de parámetros para movimiento y combate.
- Configuración de transiciones.
- Sincronización de efectos visuales.
- Integración con el sistema de vida y daño.
- Pruebas de animación durante el gameplay.

Las animaciones deberán conectarse con los controles y sistemas de combate sin provocar conflictos con el movimiento de los personajes.

Los eventos de animación podrán utilizarse para sincronizar acciones concretas, como el disparo de Alex o el momento de impacto del ataque de Eva.

# 11. Propuestas pendientes de evaluación

Las siguientes ideas no deben considerarse mecánicas definitivas ni implementadas.

| Propuesta | Estado |
|---|---|
| Valores de daño de cada ataque | Pendiente de definición (hay valores provisionales en «Nivel1Bunker.md», sección 14) |
| Upward Slash y Heavy Attack de Eva | Pendiente de decisión; fuera del prototipo |
| Apuntado diagonal o vertical de Alex | Pendiente de decisión; por ahora solo dispara en horizontal |
| Cantidad exacta de fotogramas por animación | Pendiente de producción |
| Dimensiones definitivas de los sprites | Valores iniciales definidos (sección 8.4 y 8.5); se confirman tras probarlos en Unity |
| Velocidad de cada animación | Pendiente de pruebas |

No se deberán implementar estas propuestas sin una decisión posterior.

# 12. Resultado esperado

El objetivo es conseguir dos protagonistas visualmente diferenciados, pero pertenecientes al mismo universo artístico.

Alex deberá transmitir una identidad técnica y utilizar su pistola de plasma de forma natural.

Eva deberá transmitir una identidad militar y utilizar su katana con movimientos fluidos y creíbles.

Ambos personajes deberán contar con animaciones coherentes, transiciones naturales y una correcta representación de sus armas.

El resultado final deberá permitir que los protagonistas se vean bien tanto individualmente como durante el gameplay cooperativo.

La calidad visual no dependerá únicamente de que cada sprite sea detallado, sino también de que todas las animaciones mantengan continuidad, consistencia y buena lectura durante el movimiento.

---

## Estado general de este complemento

| Elemento | Estado |
|---|---|
| Dirección artística general | Propuesta definida |
| Diseño visual de Alex | Pendiente de creación y aprobación |
| Diseño visual de Eva | Pendiente de creación y aprobación |
| Diseño de pistola de plasma | Pendiente de creación |
| Diseño de katana | Pendiente de creación |
| Lista de animaciones | Definida como planificación |
| Manejo de armas | Definido conceptualmente |
| Transiciones | Definidas como requisitos |
| Enemigos del Nivel 1 | Definidos conceptualmente |
| Sprites y spritesheets | Pendientes |
| Integración en Unity | Pendiente |

**Importante:** este complemento documenta cómo deberán diseñarse y producirse los personajes y sus animaciones. No significa que los sprites, las animaciones, el sistema de combate o los efectos ya estén creados o funcionando en Unity.

**La recomendación es conservar este apartado junto al documento del Nivel 1**, como parte de la documentación general de *Last Dawn*. Así tendrás definido tanto el primer nivel como la dirección de producción de sus protagonistas antes de comenzar a generar los recursos gráficos.