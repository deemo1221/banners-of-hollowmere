# Art direction: the classic isometric RPG feel

The reference games are Baldur's Gate 1 and 2 (Infinity Engine) and Fallout 1 and 2. This note sums up what makes them look the way they do and how Hollowmere borrows the *techniques* only. No assets, shapes or specific looks are copied.

## What the references do
- **Pre-rendered, painterly backdrops.** Baldur's Gate areas were modelled in 3D, rendered into large still images (about 5120 × 3480 per area), touched up, then cut into 64 × 64 tiles. Each tile had its own 256-colour palette. That pipeline is where the dense, photographic grit comes from: nothing is a flat colour fill.
- **Grading by tint.** Time of day and weather were shown by tinting the whole tileset, not by repainting it.
- **Fallout** uses a trimetric hex grid with unique art for each facing. Its palette is muted and earthy, and its ground is textured tiles with no outlines.
- **Paths are worn ground, not drawn shapes.** Dirt shows through where grass is trampled. Edges are ragged and soft, and grass islands survive in lightly used spots.
- **Consistent light.** Soft shadows fall the same way everywhere, which grounds every object.

## What Hollowmere now does (0.65)
- **Roads:** a soft brush mask along each street, eroded by world-space value noise and filled with a gritty dirt texture (with pebbles) made from the map's path colours. Each road has a faint trampled halo and blurred wheel ruts on main streets. Grass leans in over the edges.
- **Ground:** a finishing pass adds broad light and shade patches, a medium mottle and fine grit over the base art.
- **Grade:** the world canvas is muted and warmed (saturation 0.74, sepia 0.18, contrast 1.08). It also gets a soft vignette, a warm light from the upper left, and a faint film grain.
- **Shadows:** buildings cast soft, long shadows to the lower right, with a tight contact shadow underneath.

## Possible next steps
- Re-shade the sprites (buildings, heroes, monsters) with texture and directional light instead of flat fills.
- Add day and night tinting.
- Add ambient life such as birds, butterflies and smoke from chimneys.

## Sources
- [lilura1: Baldur's Gate graphics retrospective](https://lilura1.blogspot.com/2019/10/Baldurs-Gate-Retrospective-Review-Graphics-Backgrounds-Sprites-and-Animation.html)
- [PC Gamer: How the Infinity Engine brought Baldur's Gate to life](https://pcgamer.com/how-the-innovation-of-the-infinity-engine-brought-baldurs-gate-to-life)
- [Tim Cain on tiles, walking and projection](https://turbo-wiki.pages.dev/tim-cain/art/tiles-walking-and-projection)
- [Game Developer: How Obsidian replicated the look of an Infinity Engine game](https://gamedeveloper.com/art/how-obsidian-replicated-the-look-of-an-infinity-engine-game----in-2015)
- [Tricks for tile-based terrain](https://zahni.itch.io/overworld/devlog/809069/tricks-for-tile-based-terrain)
