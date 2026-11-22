# Guía de playtesting — teclado compartido

Objetivo: comprobar con dos personas reales lo que los tests automáticos no pueden: ghosting del teclado, sensación de control, dificultad y legibilidad.

Ejecutable actualizado: `Builds/Windows_Fase1/LastDawn.exe` (o Play en `Assets/Scenes/MainMenu.unity`).

## 1. Prueba de ghosting (5 min, antes de jugar)

Algunos teclados no registran ciertas combinaciones (Nivel1Bunker.md §11). En la sala de criostasis, comprobad:

| # | Alex mantiene | Eva mantiene | Debe pasar |
|---|---|---|---|
| 1 | D (correr) | → (correr) | Los dos corren |
| 2 | D + Espacio | → + Enter | Los dos saltan corriendo |
| 3 | D + F | → + L | Los dos atacan corriendo |
| 4 | S + F | ↓ + L | Alex dispara agachado y Eva corta agachada |
| 5 | E | Mayús derecha | Interactuar a la vez (puzle de la sección 4) |
| 6 | A + Espacio + F | ← + Enter + L | Tres teclas cada uno a la vez |

Si alguna combinación falla, anotadla y reasignad teclas en **Opciones → Controles** (se guardan solas).

## 2. Recorrido completo (10–15 min)

Anotad en cada sección: ¿se entiende qué hacer?, ¿muertes?, ¿algo frustrante o demasiado fácil?

- [ ] Cinemática inicial: se lee la terminal, despiertan Alex y luego Eva.
- [ ] Terminal de práctica (E o Mayús derecha).
- [ ] Sección 2: obstáculos saltables; no se puede caer.
- [ ] Paso bajo de la sección 2: mantener agacharse, soltarlo dentro del bloque y comprobar que ambos permanecen agachados hasta salir.
- [ ] Sección 3: ratas (disparar agachado), cucarachas, encuentro mixto.
- [ ] Sección 4: panel (Alex) y palanca (Eva) mantenidos 3 s; la barra se reinicia al soltar.
- [ ] Sección 5: avisos de derrumbe legibles, plataformas, vapor, huecos.
- [ ] Bloques de derrumbe: caen en momentos distintos, hacen daño al alcanzar a un personaje y quedan sólidos sin atravesarlo.
- [ ] Saltos: tocar lateralmente un bloque en el aire no permite un segundo salto con Alex ni con Eva.
- [ ] Ascensor: arranca solo con los dos dentro.
- [ ] Puerta blindada, revelación, título del capítulo 2 y vuelta al menú.
- [ ] Pausa (Esc), Opciones (volúmenes y teclas) y reintento tras morir.

## 3. Ajustes

Todos los valores están en `Assets/ScriptableObjects/Config/` (ver INFORME_FINAL.md §3). Cambiad uno cada vez y repetid la sección afectada.

## 4. Registro

| Fecha | Teclado | Sección | Problema | Gravedad (1–3) | Propuesta |
|---|---|---|---|---|---|
| | | | | | |
