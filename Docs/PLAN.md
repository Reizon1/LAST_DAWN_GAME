# Plan — Nivel 1 El búnker

Estados: ⬜ pendiente · 🔄 en curso · ✅ hecha

| # | Fase | Estado | Criterios de aceptación |
|---|---|---|---|
| 0 | Organización | ✅ | Proyecto Unity 6000.3.26f1 URP 2D creado, Git, CLAUDE.md, PLAN, REGISTRO. |
| 1 | Base y movimiento | ✅ | Escena única con 6 sectores; Alex y Eva se mueven, saltan, colisionan; cámara compartida con límite de separación 20 u; píxel perfecto 640×360/32 PPU. |
| 2 | Vida y combate | ✅ | 100 de vida; disparo horizontal infinito de Alex; tajo de Eva suelo/aire; daño, retroceso, invulnerabilidad 1 s; muerte/abismo reinicia el nivel. |
| 3 | Enemigos | ✅ | Rata y cucaracha con valores de §14; encuentros progresivos (ratas, cucarachas, mixto); nada en la entrada de la sección 3. |
| 4 | Escenario | ✅ | Blockout jugable de las 6 secciones con transiciones; sección 2 sin huecos; terminal de práctica en criostasis. |
| 5 | Cooperación y ascensor | ✅ | Puzles 4 y 6: ambos mantienen interactuar, barra 3 s, se reinicia al soltar/alejarse, nunca con uno solo. Ascensor arranca solo con los dos dentro. |
| 6 | Colapso | ✅ | Techo con aviso, tuberías, plataformas que se rompen, vapor intermitente, abismos letales. |
| 7 | Interfaz y flujo | ✅ | HUD de vida, reintento, pausa, menú principal, guardado JSON y desbloqueo nivel 2. |
| 8 | Cinemáticas y cierre | ✅ | Despertar, apertura de puerta, revelación con marcador, título «CAPÍTULO 2 — LA CIUDAD MUERTA» (Timeline + Cinemachine). |
| 9 | Preparar arte | ✅ | Animator Controllers con parámetros/transiciones del doc; importación de sprites lista. |
| N2-1 | Nivel 2: investigación, arte y sistemas | ✅ | Docs de `Docs/NIVEL2` leídos; hojas recortadas; Slime, Bat y Alfa con sus animaciones; sistemas y audio propios. |
| N2-2 | Nivel 2: escena y sectores | ✅ | Seis sectores con enemigos, cooperaciones opcionales y rutas alternativas, derrumbes, cinemáticas y Alfa (`Docs/INFORME_NIVEL2.md`). |
| N2-3 | Nivel 2: validación | ✅ | Tests de escena, de mecánicas y de recorrido en verde; reinicio completo al morir. Falta la partida de prueba del usuario. |

Pruebas obligatorias: daño/muerte, reinicio, límites de cámara y separación, interacción cooperativa, ascensor, valores de enemigos, sección 2 sin abismos. Pasada final completa con dos jugadores.

Pasada final: `FullPlaythroughTest` completa el nivel entero con dos jugadores simulados (sin teletransportes).
Acción	Alex	Eva
Mover	A / D	← / →
Saltar	Espacio	EnterDerecho
Atacar	F    L
Interactuar (mantener en los puzles)	E	SHiftDerecho
Pausa	Esc	Esc
Agacharse   S       flecha abajo