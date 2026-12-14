---
name: last-dawn-pixel-art
description: "Create and integrate Last Dawn pixel-art sprites and animations with LibreSprite MCP and Unity 6."
---

# Last Dawn Pixel Art

For project pixel art, use the connected LibreSprite MCP tools when available and inspect existing art before drawing.

- Match the established Last Dawn palette, pixel scale, outlines, shading, canvas proportions, pivots, and character silhouettes. Reuse existing source `.ase` files; preserve originals and add assets in the matching `Assets/Art/` feature folder.
- For animated assets, plan frame dimensions and state names to fit the project's existing spritesheet, Animator, and clip workflow. Keep transparent margins and consistent pivots so motion does not jitter.
- Integrate through Unity's sprite import workflow: preserve `.meta` GUIDs, point filtering/pixel-perfect settings, slicing, PPU, pivots, and existing Animator conventions. Do not regenerate scenes or unrelated assets.
- Use concise LibreSprite MCP operations (`create_sprite`, pixel reads/writes, PNG export) for deterministic edits; inspect the result visually before integrating. Prefer bulk pixel writes over repeated per-pixel calls for larger drawings.
- Apply the official Unity sprite/animation skills for generic import and Animator procedures; this skill supplies only Last Dawn art and integration conventions.
