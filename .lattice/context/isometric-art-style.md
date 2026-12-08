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
- [Level 2] Components approved by the user (2026-12-08). Minimap rotates to the diamond to match the view. Rejected: a world-aligned minimap, which would disagree with the main view's orientation.
- [Level 2] The ground and fog images are reused through one affine transform instead of being regenerated in iso, because a flat plane under 2:1 isometric is an affine map. Rejected: re-rendering the ground in iso (slow and duplicative).
- [Level 3] Interactions approved by the user (2026-12-08). Clicks test building screen shapes before converting to world, because tall iso sprites cover ground behind them. Rejected: world-only picking, where clicking a roof would select the ground behind it.

## Constraints (from decisions)
- Every building type gets its own hand-modelled isometric shape. A shared block primitive may be used as a building part, but not as the whole model.
- The projection is true 2:1 isometric with the world rotated 45°. Mouse picking, camera clamping, fog and minimap must all convert between screen and world space.

## Design: Level 1 -- Capabilities
1. Players see the world in a 2:1 isometric view and can still click, drag, zoom and use the minimap normally.
2. Buildings appear as isometric blocks with two lit wall faces and sloped roofs, in textured wood and stone.
3. The ground is sandy, textured isometric terrain, and every object casts a soft shadow in the same direction.
4. Heroes, monsters, guards and peasants stand upright and are layered correctly in isometric depth.
5. Towns show isometric farm props: fences, crop plots, crates, barrels and hay.

## Design: Level 2 -- Components
| # | Component | Responsibility | Existing code it extends |
|---|---|---|---|
| 1 | Iso projection | World to iso (u=x-y, v=(x+y)/2) and back; pure functions | new |
| 2 | Iso camera and input | Camera lives in iso space: pan, zoom, clamp to the diamond's bounds; screen to world for clicks and hover | `render`, `clampCam`, `centerOn`, `toWorld`, `zoomAt`, pointer handlers |
| 3 | Iso ground and fog | Draw `groundC` and `fogC` through the iso affine (no regeneration); ground-plane overlays (selection, range rings, placement ghost) drawn in the same plane | `render` ground/fog section, selection rings |
| 4 | Upright sprites and depth | Entities drawn upright at their iso position, sorted by x+y; floaters and bubbles anchored to iso positions | `render` entity loop, `floaters`, bubbles |
| 5 | Iso buildings and props | Hand-modelled iso shape for each of the 21 building types, built from shared primitives (iso box, gable/hip/cone/dome roofs, face-aligned wood/stone textures), plus props and soft shadows | `drawBld`, `drawBld0`, `house`, `yardProp`, `texPats`, `txOver` |
| 6 | Iso minimap | Minimap as the same diamond; view footprint and clicks convert through the projection | `drawMini`, minimap click |

```mermaid
graph TD
  P[1 Iso projection]
  C[2 Iso camera and input] --> P
  G[3 Iso ground and fog] --> P
  SP[4 Upright sprites and depth] --> P
  B[5 Iso buildings and props] --> SP
  M[6 Iso minimap] --> P
  W[(World state S: unchanged)]
  C --> W
  G --> W
  SP --> W
  M --> W
```
Layering: everything is presentation. All components read world state and nothing writes to it, except input, which only calls the existing `click(x,y)` with world coordinates.

## Design: Level 3 -- Interactions
```mermaid
sequenceDiagram
  participant F as frame()
  participant R as render(cam)
  participant G as Iso ground/fog
  participant SP as Sprites (depth sorted)
  participant B as Iso building models
  F->>R: render(S.cam, VW, VH)
  R->>G: draw groundC + fogC through iso affine; ground overlays (rings, ghost) in the same plane
  R->>SP: collect visible entities, sort by x+y
  loop front-to-back order
    SP->>B: building: shadow, model by type, ornaments, record screen bbox
    SP->>SP: unit/lair/fx: translate to iso position, existing upright drawing
  end
  R->>R: floaters and bubbles at iso positions
```
- Click: pointer goes to `pickScreen` (building screen boxes, front to back). On a hit, select that building; on a miss, `toWorld` (screen to iso to world) then the existing `click(x,y)`.
- Pan, zoom and follow: drag and zoom in iso space with the point under the cursor fixed; `clampCam` keeps the view on the diamond; `centerOn(worldX,worldY)` and follow convert through w2i; pinned windows reuse `render`.
- Minimap: draw the ground and fog diamond plus a view outline (screen corners to world to minimap); a click goes from minimap to world to `centerOn`.

## Open questions
- (Level 4) Contracts awaiting the user's approval.
