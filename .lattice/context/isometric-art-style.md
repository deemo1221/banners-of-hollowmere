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
- [Level 1] Capabilities approved by the user (2026-12-08): five capabilities covering view and input, buildings, ground and shadows, units and depth, and props.
- [Level 1] Chose a true isometric projection with the map rotated 45° into a diamond, because only that gives two-faced buildings and diamond ground like the reference (the user picked it on 2026-12-08). Rejected: an isometric look on the unrotated map, which is smaller but less faithful.

- [Level 2] Chose to hand-model all 21 building types in isometric (each gets its own shape), as the user picked on 2026-12-08. Rejected: a generic iso block plus existing ornaments, which is faster but less faithful.

## Constraints (from decisions)
- Every building type gets its own hand-modelled isometric shape. A shared block primitive may be used as a building part, but not as the whole model.
- The projection is true 2:1 isometric with the world rotated 45°. Mouse picking, camera clamping, fog and minimap must all convert between screen and world space.

## Design: Level 1 -- Capabilities
1. Players see the world in a 2:1 isometric view and can still click, drag, zoom and use the minimap normally.
2. Buildings appear as isometric blocks with two lit wall faces and sloped roofs, in textured wood and stone.
3. The ground is sandy, textured isometric terrain, and every object casts a soft shadow in the same direction.
4. Heroes, monsters, guards and peasants stand upright and are layered correctly in isometric depth.
5. Towns show isometric farm props: fences, crop plots, crates, barrels and hay.

## Open questions
- (Level 2) Component table awaiting the user's approval.
- (Level 2) Minimap: rotate it to the diamond view or keep it world-aligned?
