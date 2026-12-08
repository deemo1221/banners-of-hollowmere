---
feature: isometric-art-style
status: draft
summary: Render Banners of Hollowmere in a true 2:1 isometric view with semi-realistic materials, in the spirit of the reference farm/western pack. Game logic stays in world coordinates; isometry is a rendering concern.
requirement_doc:
created: 2026-12-08
---

# Isometric art style

## Context
- Single-file canvas game (`index.html`), version 0.77. The camera is top-down/oblique. All art is procedural canvas drawing: `drawBld0` for buildings, `drawHeroBody` and `drawMon` for units, and `buildGround` plus `groundC` for terrain.
- 0.76–0.77 added wood and stone material textures (`TXW`, `texPats`, `txOver`), flat building shading, sandy Vale ground (`sandTile`, `GRASS` mask) and yard props (`yardProp`).
- The reference look is a CC0 isometric farm/western pack: 2:1 isometric, textured plank walls and roofs, sandy dirt, soft shadows, fences, crops, crates.

## Constraints
- Game logic (world x/y, collision, AI, pathing, ranges) must not change. Isometry is rendering only.
- Must stay a single HTML file with no external assets, and must run at the current frame cost (about 11–14 ms per draw in the test harness).
- Regression sim, fuzz and one-screen layout tests must keep passing.

## Decisions Log
- [Entry] Start at Level 1 (Capabilities). Rationale: a new cross-cutting feature touching camera, input, ground, buildings, units and minimap.
- [Level 1] Chose a true isometric projection with the map rotated 45° into a diamond, because only that gives two-faced buildings and diamond ground like the reference (the user picked it on 2026-12-08). Rejected: an isometric look on the unrotated map, which is smaller but less faithful.

## Constraints (from decisions)
- The projection is true 2:1 isometric with the world rotated 45°. Mouse picking, camera clamping, fog and minimap must all convert between screen and world space.

## Open questions
- Level 1 capability list is awaiting the user's confirmation.
