---
name: last-dawn-gameplay
description: "Implement and maintain Last Dawn's Unity 6 2D local co-op gameplay: Alex and Eva, movement, physics, combat, enemies, and puzzles."
---

# Last Dawn Gameplay

Use the project's existing gameplay architecture and Graphify graph before searching or reading source.

- Runtime code lives in `Assets/Scripts/`, grouped by feature; tunable values belong in the matching `Assets/Scripts/Config/` ScriptableObjects. Editor generation lives in `Assets/Editor/`; scenes and gameplay tests are under `Assets/Scenes/` and `Assets/Tests/`.
- Treat Alex and Eva as distinct local-coop players using the shared input abstractions and player identity types. Preserve per-player controls, shared-camera behavior, and puzzle role assumptions.
- Reuse existing `PlayerMotor`, `IPlayerInputSource`, combat/health, enemy, interaction, and puzzle systems before adding abstractions. Check Graphify callers, callees, and tests to understand dependencies.
- Keep physics in Unity 2D (`Rigidbody2D`, `Collider2D`); preserve trigger/collision roles and configured layers. Avoid moving physics-driven transforms directly unless the existing component uses that pattern.
- Prefer focused behavior changes; preserve serialized field names, scene/prefab references, and `.meta` GUIDs. Do not regenerate hand-edited scenes with builders.
- Route Unity-specific implementation through the official Unity skills when relevant; this skill adds Last Dawn architecture and co-op constraints rather than repeating Unity manuals.
