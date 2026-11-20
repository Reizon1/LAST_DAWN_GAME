# Fase 1: reparación y estabilización

Fecha: 20 de noviembre de 2026. Rama: `codex/phase1-stabilization`.

## Protección y estado inicial

- El punto de partida tenía 30 commits en `master`, dos archivos de paquetes modificados y ningún archivo sin seguimiento. Los 15 archivos sin seguimiento citados en la auditoría anterior no estaban presentes al comenzar esta fase.
- Copia externa: `C:\Users\asus\Documents\LastDawnBackups\2026-11-19-phase1`. Incluye los 1.875 archivos de `Assets`, `Packages`, `ProjectSettings`, `Docs`, un bundle Git verificado y el build Windows anterior (186 archivos). Se guardó aparte la versión de `Nivel1_Bunker.unity` que estaba abierta y modificada en el Editor.
- No se ejecutó ningún constructor de niveles ni se regeneraron escenas.

## Correcciones

| Área | Diagnóstico | Cambio |
|---|---|---|
| Nivel 1, UI | `UI_Nivel` estaba inactivo y el test de integridad fallaba. | Activado el Canvas existente. Sus hijos, referencias, GUID y composición permanecen en la escena. |
| Nivel 1, paso entre secciones 2 y 3 | `HojaSuperior (1)` en x=76,7 tenía una colisión sólida hasta y≈1,2; ambos jugadores quedaban detenidos en x≈75,8. | Desactivado solamente su `BoxCollider2D`. Se conservan sprite, posición, escala y jerarquía. |
| Menú, audio | `MainMenu` tenía cero `AudioListener`. | Uno en `Main Camera` de la escena y en `MenuBuilder` para futuras generaciones del menú. |
| Input del build | Unity registró `InputSystem_Actions.inputactions` como asset precargado durante el build. | Conservada la actualización de `ProjectSettings.asset`. |

Los cambios manuales que ya estaban abiertos en el Editor se guardaron y respaldaron antes de aplicar las correcciones. Se restauró el rectángulo completo de la cámara del Nivel 1 desde ese estado guardado. `Nivel2_Ciudad.unity` no se modificó.

## Recursos y Git

- `git ls-files --others --exclude-standard` devolvió cero archivos. No había PNG pendientes de incorporar.
- La escena del Nivel 1 referencia 77 GUID de PNG; los 77 archivos existen y están versionados, junto con sus archivos `.meta`.
- `Packages/manifest.json` y `Packages/packages-lock.json` registran 2D Pixel Perfect 5.1.1, instalado antes de esta fase. No se cambiaron las versiones de los demás paquetes.
- `Builds/Windows` está ignorado por Git. El build anterior está en la copia externa; el nuevo queda en `Builds/Windows/LastDawn.exe`.

## Validación

| Prueba | Resultado |
|---|---|
| Integridad de escenas, orden del build, dos jugadores, UI, un listener y enlace de la cinemática | `GameFlowTests`: 6/6 |
| Suite EditMode completa | 87/87 |
| HUD, pausa, muerte, reintento, guardado y audio del menú | `UIFlowTests`: 7/7 |
| Música y efectos durante la jugabilidad | `AudioVfxTests`: 3/3 |
| Cinemáticas, fundidos y transición | `CinematicTests`: 2/2 |
| Recorrido MENÚ → NIVEL 1 → NIVEL 2 → ALFA → menú | `FullPlaythroughTest.Game_FromMainMenu_Level1ThenLevel2_WithoutManualSteps`: 1/1, 341 s |
| Build Windows 64 bits | `Succeeded`, 0 errores y 0 advertencias; tres escenas incluidas; 180.552.704 bytes |
| Arranque del ejecutable | Proceso vivo y respondiendo; carga de ensamblados e inicialización de Input System registradas en el log |

El recorrido falló inicialmente en x≈75,8 y pasó después del ajuste de colisión. Un segundo intento quedó detenido por una escena marcada como modificada y se canceló; se guardó la escena, se abrió el menú como escena limpia y la siguiente ejecución terminó correctamente. El test de guardado corrupto produce una advertencia esperada en su caso de prueba.

Las pruebas de juego y el build terminaron sin errores de compilación ni del juego. En la revisión posterior apareció una excepción de `UnityEditor.Connect.TokenExchange`: `UnityConnectWebRequestException: Token Exchange failed due a failure with the web request`. Corresponde a la conexión del Editor con los servicios de Unity, fuera de los scripts y escenas de Last Dawn. Sigue visible en la consola del Editor; no se borró ni se cambió la configuración de servicios para ocultarla.

La prueba del ejecutable confirma arranque técnico; no reproduce el recorrido dentro del Player. La percepción visual, la audibilidad real y la comodidad de controles requieren una pasada humana en pantalla y con altavoces.
