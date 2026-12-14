# Pulido de animaciones de Alex y Eva

Fecha: 29 de noviembre de 2026. Alcance: clips de animación de personajes; no se modificaron spritesheets, prefabs, controladores, código de movimiento, combate, daño, hitboxes ni escenas.

## Diagnóstico y cambios

| Acción | Antes | Después | Decisión |
|---|---:|---:|---|
| Alex Walk y Aim Walk | 14 fps; 1,214 s | 12 fps; 1,417 s | Ciclo 17 % más pausado. Ambos clips mantienen el mismo ritmo para que apuntar no cambie la cadencia. |
| Eva Walk | 20 fps; 1,550 s | 17 fps; 1,824 s | Ciclo 18 % más largo. |
| Disparo de Alex, de pie | 0,250 s | 0,305 s | Separación progresiva de las poses existentes para que retroceso y recuperación se lean mejor. |
| Disparo de Alex, caminando | 0,313 s | 0,333 s | Ajuste leve que conserva la continuidad del movimiento. |
| Disparo de Alex, corriendo | 0,227 s | 0,275 s | Mayor tiempo de lectura de las poses. |
| Disparo de Alex, agachado | 0,250 s | 0,263 s | Ajuste leve de la recuperación. |
| Disparo aéreo de Alex | 0,313 s | 0,328 s | Mayor separación entre retroceso y recuperación. |
| Katana horizontal de Eva | 0,293 s | 0,332 s | Anticipación y seguimiento ligeramente más legibles con las poses originales. |
| Katana aérea de Eva | 0,240 s | 0,292 s | Seguimiento más pausado. |

Los tiempos de las claves de sprite se editaron mediante `AnimationUtility` en Unity. Los eventos `OnFootstep` se desplazaron proporcionalmente a los nuevos ciclos; `OnShootFrame` permanece al comienzo del disparo y `OnSlashFrame` permanece en 0,08 s, en concordancia con `KatanaConfig.windup`. Los controladores conservan las transiciones Idle/Walk/Run, Jump/Fall/Land y sus variantes de combate. La velocidad real de desplazamiento no cambió.

Se revisaron los spritesheets existentes de caminata, disparo, salto, caída y katana. Contienen las poses necesarias para este ajuste inicial; no se generaron ni sobrescribieron imágenes. Los clips generales de salto, caída y aterrizaje permanecen con sus tiempos originales: las transiciones existentes ya enlazan esos estados y alterar su duración sin observar el salto completo podría desincronizarlos del movimiento real. La katana aérea y el disparo aéreo sí recibieron ajustes de ritmo.

## Comparación antes/después

La tabla anterior es la comparación exacta de tiempos exportados por Unity. No se capturó una secuencia visual antes del cambio ni una comparación de Game View cuadro por cuadro; no se presentan imágenes simuladas como capturas. La mejora visual esperada proviene del tiempo de exposición de las mismas poses, no de nuevos dibujos ni de una trayectoria de espada distinta.

## Validación realizada

- Unity auditó los 10 clips editados: referencias de sprites presentes, claves ordenadas, duración esperada y eventos de disparo/impacto conservados.
- El Editor compiló sin fallos y mostró cero errores actuales de consola.
- Se entró y salió de Play Mode en `Nivel2_Ciudad`; había tres componentes `Animator` activos. La escena continuó con `isDirty=True` tras la prueba, sin guardar ni descartar los cambios pendientes.
- El diff de Git muestra únicamente diez clips de Alex y Eva añadidos a los cambios preexistentes; la escena y otros recursos locales se conservaron.

## Comprobaciones pendientes

No se completó una prueba manual de caminar a distintas velocidades, invertir dirección, disparar en cada postura, saltar y aterrizar ni enlazar katana con movimiento. Por ello todavía no se puede afirmar que el deslizamiento de pies o los saltos visuales hayan desaparecido. Además, los sprites de disparo y katana conservan su dibujo original: si se quiere mayor retroceso corporal o un arco de espada diferente, harán falta nuevos frames, previa revisión visual de las animaciones en Game View. La cadencia de Walk se redujo sin tocar el desplazamiento, por lo que el deslizamiento debe revisarse especialmente al caminar rápido.

## Archivos modificados

- `Assets/Art/Characters/Alex/Animations/`: `alex_walk`, `alex_aim_walk` y cinco variantes `alex_shoot_*`.
- `Assets/Art/Characters/Eva/Animations/`: `eva_walk`, `eva_horizontal_slash` y `eva_air_slash`.

No se realizó commit.
