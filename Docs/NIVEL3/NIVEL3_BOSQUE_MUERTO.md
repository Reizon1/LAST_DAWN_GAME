# LAST DAWN — NIVEL 3: BOSQUE MUERTO

**Estado:** documento de planificación. No define todavía los diseños ni las habilidades de los enemigos.

## Concepto

Alex y Eva atraviesan un bosque devastado por la radiación. El bosque cambia la escala y el ritmo del juego: hay menos construcciones, más terreno irregular, árboles secos y espacios donde la visibilidad se reduce. Debe sentirse como un lugar abierto, silencioso y peligroso, sin perder la lectura clara de plataformas, enemigos e interacciones. Su identidad visual se mantiene de principio a fin, sin representar una transición desde la ciudad ni hacia la base militar.

## Estructura y objetivo

- **Una sola escena y un recorrido continuo**, sin sectores separados, pantallas de carga internas ni cortes artificiales.
- Avance lateral principal con desvíos cortos que regresan al camino. Los desvíos pueden contener recursos, detalles ambientales o una ruta alternativa; no deben ocultar la dirección hacia la base.
- El objetivo es atravesar el Bosque Muerto y alcanzar el final del recorrido.
- Al completarlo, aparece una animación de **nivel superado**. Después se continúa al nivel 4; no se muestra una salida física del bosque hacia la base militar.
- El ritmo alterna exploración, obstáculos, cooperación y combates. Los momentos tranquilos permiten apreciar el entorno y prepararse para el siguiente desafío.
- La dificultad aumenta de forma gradual. Los puntos de control se colocarán antes de los desafíos largos y cerca del acceso final; su posición exacta se decidirá al probar el recorrido.

## Entorno y dirección visual

Conservar el pixel art Hi-Bit y la legibilidad de Alex y Eva del nivel 2. Usar una paleta de tierras apagadas, madera grisácea, vegetación seca y señales contenidas de contaminación. Los detalles de radiación deben aparecer en lugares concretos para que conserven impacto. Todo el recorrido pertenece al mismo bosque: suelo erosionado, raíces, troncos caídos, árboles secos y claros. El inicio y el final conservan esa estética, sin restos urbanos ni elementos de la base militar como transición.

El ambiente puede incluir hojas secas, polvo, ramas que crujen, viento y luz filtrada por copas muertas. Estos efectos deben reforzar la profundidad sin tapar siluetas, indicadores ni superficies jugables.

## Capas visuales y parallax

| Capa | Contenido | Comportamiento |
|---|---|---|
| **Far Background / Background** | Cielo, niebla distante, colinas y siluetas de árboles muy lejanos. | Parallax lento; piezas repetibles para cubrir el recorrido. |
| **Midground** | Grupos de árboles secos, troncos, laderas y restos de estructuras detrás de los personajes. | Parallax intermedio; mantiene profundidad sin parecer suelo jugable. |
| **Playground** | Terreno transitable, plataformas, raíces, troncos interactivos, huecos, peligros, enemigos y personajes. | Sigue el espacio de juego; colisiones y distancias reales, sin parallax independiente. |
| **Foreground** | Ramas cercanas, arbustos secos y troncos frontales. | Parallax sutil; nunca oculta durante mucho tiempo a Alex, Eva, enemigos o peligros. |

Los sprites serán modulares para poder mover, repetir y sustituir árboles y objetos en el Editor. La cámara recorrerá la escena de manera continua. La composición debe permitir reconocer siempre qué está delante, qué se puede pisar y qué se puede usar.

## Recorrido propuesto

Estos son **cambios de ritmo dentro de la misma escena**, no sectores técnicos:

1. **Inicio del bosque:** Alex y Eva aparecen ya dentro del entorno forestal. Un tramo sencillo presenta los árboles secos, el suelo y la lectura de los obstáculos, sin elementos visuales de la ciudad ni enemigos.
2. **Sendero erosionado:** desniveles, raíces y troncos caídos introducen saltos y pasos bajos. Dos caminos breves se separan y vuelven a unirse en el mismo punto; el desvío recompensa la exploración sin alterar el destino.
3. **Zona densa:** árboles próximos y ramas frontales reducen parcialmente la visibilidad. Aparecen Enemigo 1 y, más adelante, Enemigo 2, con espacio suficiente para aprender sus comportamientos.
4. **Puente derruido:** puzle cooperativo principal. Alex y Eva toman rutas cercanas a distintas alturas dentro de la misma vista lateral. Uno mantiene abierto el paso mientras el otro cruza y activa un segundo mecanismo que asegura el puente; después el primero cruza y ambos se reúnen. Se animan las piezas del entorno, sin exigir nuevas animaciones a los personajes.
5. **Claro contaminado:** bolsas de radiación delimitadas visualmente y una ruta segura reconocible. Los peligros dan señales claras antes de causar daño.
6. **Terreno quebradizo:** varios bloques se agrietan al pisarlos y caen después de un breve aviso. Alex y Eva coordinan cuándo entrar y qué apoyos utilizar para que ambos puedan cruzar; los bloques no se recuperan durante el cruce. Un tramo estable permite detenerse antes del siguiente encuentro.
7. **Tramo final y cierre:** aparece Enemigo 3 y se reutilizan obstáculos ya aprendidos sin combinar el combate con los bloques que caen. Tras un espacio tranquilo, ambos llegan al punto final del bosque. Se muestra la animación de **nivel superado** y, al continuar, se carga el nivel 4.

## Obstáculos, peligros y cooperación

- **Terreno irregular:** pendientes suaves, escalones de tierra y huecos de longitud legible para los saltos actuales.
- **Troncos y raíces:** elementos que se saltan, rodean o atraviesan agachados; sus colisiones deben coincidir con el arte visible.
- **Árbol inestable:** caída o movimiento anticipado por sonido y animación; deja tiempo razonable para reaccionar.
- **Terreno quebradizo:** bloques con estados intacto, agrietado y roto. Cada bloque avisa antes de caer y permanece caído mientras Alex y Eva completan el cruce.
- **Bolsas localizadas de radiación:** delimitadas visualmente; ofrecen una ruta segura o una forma comprensible de atravesarlas. Su daño y duración se ajustarán durante las pruebas.
- **Puzle del puente derruido:** un personaje mantiene un mecanismo con su control de interacción; el otro cruza y activa el seguro del lado opuesto. El primero lo alcanza después. La posición de ambos, la apertura y el seguro deben ser evidentes. Las rutas permanecen dentro de una sola escena 2D y vuelven a unirse.
- **Desvío opcional:** dos caminos cortos se separan y convergen en el mismo punto; ninguno bloquea el progreso principal.

La combinación exacta de obstáculos se validará con las capacidades reales de movimiento e interacción de ambos personajes. No se introducirán controles nuevos únicamente para este nivel.

## Enemigos (provisionales)

Las identidades, sprites, ataques, vida y cantidades quedan pendientes de decisión. Por ahora se reservan estos lugares en el ritmo del nivel:

| Marcador | Ubicación prevista | Propósito |
|---|---|---|
| **Enemigo 1** | Primera parte de la zona densa. | Presentar una amenaza del bosque en un encuentro simple. |
| **Enemigo 2** | Segunda parte de la zona densa, antes del puente. | Variar el combate después de que el jugador conozca el entorno. |
| **Enemigo 3** | Tramo final del bosque. | Reforzar la tensión antes de completar el nivel. |

Estos nombres son **marcadores de diseño**, no una decisión sobre especies ni un límite de tres criaturas en pantalla. La cantidad de apariciones se determinará cuando se diseñen los enemigos y se pruebe el nivel.

## Sonido, iluminación y lectura

- **Ambiente en bucle:** `Assets/Audio/Ambience/forest_wind_loop.wav` (30 s). Viento entre árboles secos, hojas y crujidos lejanos.
- **Música ambiental:** `Assets/Audio/Music/music_dead_forest_loop.wav` (60 s). Pista instrumental oscura y discreta que deja espacio para los sonidos del entorno.
- **Pasos secos:** `Assets/Audio/SFX/forest_footstep_dry.wav` (2 s). Un paso sobre tierra y hojas; se integrará con el movimiento.
- **Crujido de peligro:** `Assets/Audio/SFX/forest_wood_ground_crack.wav` (2 s). Madera, raíces y suelo frágil; se asignará a los avisos ambientales.
- **Obstáculo cooperativo (efecto opcional):** `Assets/Audio/SFX/forest_coop_obstacle_move.wav` (3 s). Arrastre y golpe final; se usará solo si encaja con el obstáculo definitivo.
- Los sonidos de enemigos se definirán cuando se diseñen esas criaturas. La colocación y mezcla de los cinco clips creados se validarán en Play Mode cuando exista la escena del nivel.

**Licencia de los tres SFX:** fueron generados en el plan gratuito de ElevenLabs. Antes de publicar comercialmente el juego, se necesitará una licencia que permita ese uso o sustituirlos por efectos con licencia compatible. Consultar las [condiciones actuales de ElevenLabs](https://elevenlabs.io/pricing).
- La iluminación 2D marca claros, caminos y obstáculos sin cambiar el estilo del juego.
- Los efectos, la niebla y el Foreground no deben ocultar señales de peligro ni personajes durante el combate.

## Criterios para dar por bueno el diseño

- Alex y Eva pueden recorrer el nivel completo sin cambios de escena internos ni bloqueos.
- Background, Midground y Foreground dan profundidad; Playground mantiene claras las colisiones.
- El objetivo y los desvíos son fáciles de distinguir; cada desvío vuelve al recorrido principal.
- El puente se resuelve con movimiento e interacción existentes, sin nuevas animaciones de Alex y Eva.
- El terreno quebradizo avisa antes de caer y permite que ambos personajes completen el cruce mediante coordinación.
- Todo peligro tiene aviso visible o audible y una respuesta posible con los controles existentes.
- La interacción cooperativa comunica qué hace cada personaje y cuándo se abre el paso.
- Los encuentros tienen espacio para combatir y los puntos de control evitan repetir tramos excesivos.
- El final activa la animación de **nivel superado** y permite continuar al nivel 4.
- El inicio y el final mantienen la identidad visual del bosque, sin transiciones ambientales hacia otros niveles.

## Decisiones pendientes

Diseño definitivo de Enemigo 1, Enemigo 2 y Enemigo 3; duración y longitud del recorrido; colocación exacta de puntos de control; recompensas de los desvíos; diseño de la animación de **nivel superado**. Estas decisiones se tomarán al construir y probar un primer recorrido con recursos provisionales.
