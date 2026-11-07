# Registro de decisiones

Formato: duda · elección · motivo. Siempre la opción más simple y reversible.

| # | Fecha | Duda | Elección | Motivo |
|---|---|---|---|---|
| 1 | 2026-11-07 | Qué plantilla usar para URP 2D en Unity 6000.3.26f1 | Plantilla incluida `com.unity.template.2d-cross-platform-2d-6.1.6` (Universal 2D) | Es la plantilla URP 2D oficial instalada con el editor; gratuita. |
| 2 | 2026-11-07 | Raíz del proyecto | La carpeta `LAST_DAWN_GAME` es la raíz del proyecto Unity; los 3 documentos están en `Docs/` | Lo pide el prompt. |
| 3 | 2026-11-07 | Cómo controlar el editor abierto (no hay Unity CLI instalado; el modo batch no funciona con el proyecto abierto) | Puente propio por archivos: `Assets/Editor/ClaudeBridge` + `Tools/bridge.sh` (compilar, tests, Play Mode, ejecutar métodos estáticos) | Gratuito, sin instalar nada, sin red y reversible (borrar la carpeta). |
| 4 | 2026-11-07 | Cinemachine no viene en la plantilla | Añadido `com.unity.cinemachine` 3.1.4 | Lo exige el prompt; gratuito. |
| 5 | 2026-11-07 | «Caminar 3 / correr 5,5» sin botón de correr | Al mantener la dirección se camina a 3 u/s y tras `timeToRun` = 0,35 s se acelera a 5,5 u/s | Una sola entrada de movimiento, como pide §11; valor en ScriptableObject. |
| 6 | 2026-11-07 | ¿Salto de altura variable? | Salto de altura fija (2,5 u) | Los documentos no definen salto variable; no se inventa mecánica. |
| 7 | 2026-11-07 | Separación máxima exacta | Ancho visible 20 u menos 1 u de margen a cada lado = 18 u (configurable en `CameraConfig`) | Con 20 u exactas, medio cuerpo quedaría fuera de pantalla. |
| 8 | 2026-11-07 | «Prioridad al que va más adelante» | El punto seguido es el punto medio desplazado hasta 2 u hacia la derecha (el nivel avanza a la derecha), sin sacar a nadie de la zona utilizable | Cumple la regla y nunca deja a un jugador fuera de cuadro. |
| 9 | 2026-11-07 | ¿Colisionan los jugadores entre sí o con los enemigos? | No se empujan entre ellos; el contacto con enemigos es por triggers (sin bloqueo físico) | No hay daño entre jugadores y así nadie se queda atascado; lo más simple. |
| 10 | 2026-11-07 | Escalado de pantallas que no son múltiplo de 640×360 | Pixel Perfect Camera con Crop Frame = Windowbox (bordes negros) | §12 pide escalar solo por enteros; pantallas no 16:9 siguen PENDIENTE. |
| 11 | 2026-11-07 | Longitud de las secciones 2–6 (solo la 1 tiene medidas) | Blockout provisional: S1 18 u, S2 64, S3 72, S4 26, S5 72, S6 32 (en `LevelLayout.cs`) | Valores de partida para probar; se ajustan con pruebas. |
| 12 | 2026-11-07 | Cómo se construye la escena | `Last Dawn/Construir nivel 1` regenera escena y prefabs desde código; el balance vive en ScriptableObjects, que no se sobrescriben | Blockout reproducible y fácil de cambiar. |
| 13 | 2026-11-07 | Bloques de blockout | SpriteRenderer en modo Tiled (sin escalar sprites) | Respeta la regla de no escalar con valores no enteros. |
