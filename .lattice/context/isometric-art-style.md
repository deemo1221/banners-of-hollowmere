---
feature: isometric-art-style
status: complete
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

## Key Files
| Path | Role |
|---|---|
| index.html | Whole game. Iso view: `ISO_AFFINE`, `w2i`, `i2w`, `onGround`, `atIso`, `pickScreen`, `render`, `clampCam`, `centerOn`, `toWorld`, `zoomAt`, `MINI`, `miniToWorld`, `drawMini` |
| index.html (iso kit) | `IO`, `IP`, `at`, `M`, `face`, `isoBox`, `isoGable`, `isoHip`, `isoCyl`, `isoCone`, `isoDome`, `isoShadow`, `onFace`, `isoYard`, `ISO_BLD`, `drawBld0`, `drawTierDeco`, `keepWall`, `drawFaithDeco`, `fPaint`, `fCloth`, `fFin`, `fMoss`, `fIvyF` |

## Decisions Log
- [Entry] Start at Level 1 (Capabilities). Rationale: a new cross-cutting feature touching camera, input, ground, buildings, units and minimap.
- [Level 1] Capabilities approved by the user (2026-12-08): five capabilities covering view and input, buildings, ground and shadows, units and depth, and props.
- [Level 1] Chose a true isometric projection with the map rotated 45° into a diamond, because only that gives two-faced buildings and diamond ground like the reference (the user picked it on 2026-12-08). Rejected: an isometric look on the unrotated map, which is smaller but less faithful.

- [Level 2] Chose to hand-model all 21 building types in isometric (each gets its own shape), as the user picked on 2026-12-08. Rejected: a generic iso block plus existing ornaments, which is faster but less faithful.
- [Level 2] Components approved by the user (2026-12-08). Minimap rotates to the diamond to match the view. Rejected: a world-aligned minimap, which would disagree with the main view's orientation.
- [Level 2] The ground and fog images are reused through one affine transform instead of being regenerated in iso, because a flat plane under 2:1 isometric is an affine map. Rejected: re-rendering the ground in iso (slow and duplicative).
- [Level 3] Interactions approved by the user (2026-12-08). Clicks test building screen shapes before converting to world, because tall iso sprites cover ground behind them. Rejected: world-only picking, where clicking a roof would select the ground behind it.
- [Level 4] Contracts approved by the user (2026-12-08). Kept the existing camera and input function names with iso semantics, so other code that calls them keeps working. Rejected: new parallel camera APIs.
- [Scope] Unit restyling (heroes, monsters, guards, peasants) is out of scope for this design; units keep their current drawings, placed via atIso. It is a separate follow-up (user's choice, 2026-12-08).
- [Impl] Phase A built: w2i/i2w/ISO_AFFINE/isoBounds/depth, onGround, atIso, pickScreen (b._sb per frame), camera functions with iso semantics, diamond minimap with miniToWorld. Effects that span two points (lines, arrows) convert both ends; skill effects anchor on their target. Tests: projection round trip 0 error, zoom drift 0, roof pick correct, minimap round trip 0; regression sim, fuzz and layout pass; draw about 15 ms.
- [Impl] Phase B built: iso kit (`IO`/`IP`/`at`, `M` materials, `face` with face-aligned texture via pattern DOMMatrix, `isoBox`, `isoGable`, `isoHip`, `isoCyl`, `isoCone`, `isoDome`, `isoShadow` as a convex hull cast to the lower right, `onFace` for drawing doors and windows in wall coordinates) and `ISO_BLD` with 21 hand-made models plus a fallback. Added a `log` texture for the lodge. Iso textures use their own pattern objects so the old `txOver` patterns keep their transform.
- [Impl] Tier ornaments were redrawn in iso (`drawTierDeco`); the keep's curtain wall and donjon moved into the keep model (`keepWall(back)`) so the back wall draws before the keep. Faith ornaments keep their old screen offsets; they land on or near the new models and were left for a later pass. Yard props are `isoYard(id)`.
- [Impl] Faith ornaments redesigned for iso at the user's request (2026-12-08): painted wall emblems and swallow-tailed cloth banners drawn in wall coordinates (`fPaint`, `fCloth`), roof finials (`fFin`), moss on roof slopes (`fMoss`), ivy hanging on walls (`fIvyF`), iso rune rings and lantern strings (`fRunesI`, `fLantI`), and ground props placed only in front of buildings so draw order stays right. Rejected: keeping the old screen offsets, which floated off the new models.
- [Impl] Guild Hall (added in 0.78) got its own model: stone hall with hip roof, a crest tower and a columned porch. Tentacles became faceted flat-shaded teal tubes at the user's request. Shipped as 0.79 on 2026-12-08.
- [Impl] Tests after phase B: regression sim, fuzz (3 maps) and layout pass; iso tests unchanged (round trip 0, roof pick correct, minimap 0); draw about 18 ms (15 ms after phase A).
- Design approved at Level 4. Status set to approved; ready for implementation.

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

## Design: Level 4 -- Contracts
```js
// 1 Iso projection (owner: Iso projection)
w2i(x:number, y:number) -> {u:number, v:number}      // u = x - y, v = (x + y) / 2
i2w(u:number, v:number) -> {x:number, y:number}      // x = v + u/2, y = v - u/2
ISO_AFFINE = [1, 0.5, -1, 0.5, 0, 0]                 // ctx.transform for the ground plane
isoBounds() -> {u0, u1, v0, v1}                      // diamond extents of the world
depth(e:{x,y}) -> number                             // x + y, draw order

// 2 Camera and input (owner: Iso camera and input). Signatures kept; semantics now iso.
S.cam = {x, y, z}                                    // x,y = iso top-left of the view
toWorld(clientX, clientY) -> {x, y}
centerOn(worldX, worldY) -> void
zoomAt(f, clientX?, clientY?) -> void
clampCam() -> void
pickScreen(clientX, clientY) -> Building | null      // uses b._sb, front-to-back

// 3 Ground and fog (owner: Iso ground and fog)
onGround(fn:()=>void) -> void                        // runs fn with ISO_AFFINE applied

// 4 Sprites (owner: Upright sprites and depth)
atIso(e:{x,y}, fn:()=>void) -> void                  // translate existing upright drawing to w2i(e)

// 5 Buildings and props (owner: Iso buildings and props)
type Material = {col:string, tex:'wood'|'roof'|'stone'|'log'|'none'}
isoBox(w, d, h, mat:Material) ; isoGable(w, d, h, rise, mat, axis:'x'|'y') ; isoHip(w, d, h, rise, mat)
isoCone(r, h, rise, mat) ; isoDome(r, h, mat) ; isoCyl(r, h, mat)   // origin = ground centre, iso screen units
ISO_BLD: Record<BuildingType, (b, ctx:{t, tm, wall, roof, flash}) => void>   // 21 hand-made models
drawBld(b) -> void                                    // shadow, model, ornaments, props; sets b._sb = {u0,v0,u1,v1}

// 6 Minimap (owner: Iso minimap)
drawMini() -> void
miniToWorld(mx, my) -> {x, y}
```
Light: left faces lit, right faces x0.78, shadows fall to the lower right on the ground plane.

## Design Summary
- **Components and layers:** six presentation-layer components (projection, camera and input, ground and fog, sprites and depth, buildings and props, minimap). World state and game logic are untouched; input only calls the existing `click(x,y)` with world coordinates.
- **Key contracts:** `w2i`/`i2w` and `ISO_AFFINE` are the single source of the projection. Camera and input keep their existing function names with iso semantics. `onGround` handles everything flat; `atIso` handles everything upright. `ISO_BLD` holds 21 hand-modelled buildings built from shared iso primitives with face-aligned materials.
- **Architectural constraints:** single HTML file with no assets; frame cost about the same as today; regression, fuzz and layout tests must pass.
- **Domain model:** no domain changes. DDD tactical patterns are not applicable to this rendering-only feature.
- **Resolved during design:** true rotated isometric; hand-modelled buildings; rotated minimap; screen-shape picking for tall buildings; affine reuse of the ground and fog images.
- **Coverage check:** every Level 3 interaction maps to a Level 4 interface (frame: onGround, atIso, depth, drawBld; click: pickScreen, toWorld; pan/zoom/follow: zoomAt, clampCam, centerOn; minimap: drawMini, miniToWorld), and each interface has exactly one owning component.
- No requirement doc, so the drift check was skipped.

## Open questions
- None blocking. To decide during implementation: exact proportions per building model, and whether trees and rocks on the ground image should be replaced with upright iso props later.
