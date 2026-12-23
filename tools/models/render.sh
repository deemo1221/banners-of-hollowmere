#!/bin/bash
# Rebuilds every picture in MODELS.md from the current index.html (needs node with playwright, and python3 with Pillow).
# Usage: bash tools/models/render.sh [outdir]   (default: models/)
set -e
cd "$(dirname "$0")/../.."
OUT="$(realpath "${1:-models}")"; TMP=$(mktemp -d); G=$TMP/models.html; D=tools/models
python3 tools/sim/prep.py index.html $G
node $D/sheet.mjs $G $OUT/buildings.png $D/bld.js
node $D/sheet.mjs $G "$OUT/NAME.png" $D/units.js     # heroes, monsters, minions, mutations, gear, townsfolk
mkdir -p $OUT/heroes; node $D/sheet.mjs $G "$OUT/heroes/NAME.png" $D/heroguide.js     # every form of each class
node $D/sheet.mjs $G "$OUT/NAME.png" $D/world.js     # lairs, wilds, faith-buildings
T="$(cat $D/town.js)"
node $D/shot.mjs $G 1400 900 $OUT/town.png "$T" stage
node $D/shot.mjs $G 1300 860 $OUT/goblin-settlement.png "window.GOB=4;window.ZOOM=1.5;$T" stage
node $D/shot.mjs $G 1300 860 $TMP/f0.png "$T" stage
i=1; for f in star earth old; do node $D/shot.mjs $G 1300 860 $TMP/f$i.png "window.FAITH='$f';$T" stage; i=$((i+1)); done
i=0; for p in vale:cairn frost:spire ember:rift gloom:nest; do node $D/shot.mjs $G 1300 860 $TMP/r$i.png "window.LVK='${p%%:*}';window.LAIRT='${p##*:}';window.ZOOM=1.5;$T" stage; i=$((i+1)); done
python3 - "$TMP" "$OUT" <<'PY'
import sys;from PIL import Image
t,o=sys.argv[1:]
for name,p in [('faith-towns','f'),('regions','r')]:
  ims=[Image.open(f'{t}/{p}{i}.png') for i in range(4)];w,h=ims[0].size
  out=Image.new('RGB',(w*2+8,h*2+8),'#1a1410')
  for i,im in enumerate(ims):out.paste(im,((i%2)*(w+8),(i//2)*(h+8)))
  out.save(f'{o}/{name}.png')
PY
rm -rf $TMP
