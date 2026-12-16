# Pending idea: 20 new monsters

Design ideas only. **Nothing here is in the game yet.** These came from an AI council run (ChatGPT and Gemini drafted, Claude made the final call), with the request:

> make 20 new ideas for monsters
> - each should have their own unique behaviors
> - you can make new lairs for them if needed

**Note:** the proposal was cut off after the Hearth Smotherer, so only 18 of the 20 ideas came through, and the Hearth Smotherer has no description. The last 2 ideas still need to be asked for.

## How they would fit

- The 8 wilderness lairs stay the win condition. The new monsters would spawn from those lairs as extra variants, as new wandering bands that belong to no lair, or from the town spawners (Sewer Grates and the Heroes' Graveyard).
- Each would be a new `MT` entry using the existing fields (`hp`, `atk`, `rng`, `cd`, `spd`, `ar`, `mr`, `xp`, `loot`, `thr`, `col`, `fam`, `ai`).
- **The proposal claimed they plug into existing hooks (`monThink`, `scavThink`, `houndThink`, `riderThink`, swarm and ambush loops). That is wrong:** every behaviour below needs new code.

## The ideas

Status is Claude's call on each one: **Approved** (build it, one at a time, each with its own NEW mechanic), **Later** (kept, but waits for a shared hazard and status-effect system), or **Rejected**.

| # | Monster | Code name | Behaviour | NEW mechanic it needs | Status |
|---|---|---|---|---|---|
| 1 | Coffer Skulker | `skulker` | Sewer vermin that bypasses heroes to raid building coffers and tax collectors, fleeing with stolen gold. | NEW: monster coffer-looting and gold theft | **Approved** (build first) |
| 2 | Bog Leech | `leech` | Swarm rat that attaches to heroes and drains max HP over time. | NEW: max HP drain | Later |
| 3 | Ash Ghast | `ghast` | Wraith variant that emits an ashen veil reducing nearby hero vision. | NEW: vision-reducing aura / ash cloud | Later |
| 4 | Rime Stalker | `rimestalker` | Frost stalker that freezes the ground on hit, slowing movement. | NEW: sliding ice ground hazard, slow | Later |
| 5 | Magma Spitter | `spitter` | Imp that lobs burning ground-hazard globs at heroes. | NEW: burning glob ground hazard | Later |
| 6 | Web-Weaver Assassin | `weaver` | Spider that ambushes from stealth with opening critical strikes. | NEW: stealth ambush | **Approved** |
| 7 | Grave Warden | `warden` | Undead guardian that buffs nearby bone units with armor and magic resistance. | NEW: monster aura buff | **Approved** |
| 8 | Gnarling Sapper | `sapper` | Gnarling that ignores heroes to detonate against town buildings. | NEW: suicide building attack | **Approved** |
| 9 | Mire Lurker | `lurker` | Bog hulk that pulls distant heroes into melee range. | NEW: pull / target displacement | **Approved** (merged with the Bog Strangler) |
| 10 | Frostflare Wisp | `flarewisp` | Wisp that explodes on death, chilling attackers. | NEW: death explosion, chill | Later |
| 11 | Pyre Hound | `pyrehound` | Wanderer that tracks scent trails leaving scorching embers. | NEW: ember ground hazard | Later |
| 12 | Bog Strangler | `strangler` | Hulk that drags backline ranged heroes with muddy tendrils. | NEW: hooking / dragging heroes | Merged into the Mire Lurker (same thing) |
| 13 | Knell-Bearer | `knell` | True wanderer that tolls a funeral bell, suppressing nerve and god power casts. | NEW: nerve-lowering aura; NEW: god power suppression | Bell lowering nerve kept; **god power suppression rejected** |
| 14 | Rust Borer | `borer` | Vermin that corrodes hero armor stacks on bite. | NEW: armor-shred debuff | **Approved** |
| 15 | Ash Mortar | `mortar` | Ranged artillery wraith that launches smoke and ash hazard clouds. | NEW: ash cloud ground hazard | Later |
| 16 | Dusk Prowler | `prowler` | Night-active beast that gains speed and invisibility in darkness. | Builds on the day and night cycle and `NIGHT_FAM`; NEW: harder to see at night | **Approved** |
| 17 | Grave-Stitcher | `stitcher` | Necromancer that seams corpses into fresh skeletal units. | NEW: corpse raising into allied units | **Approved** |
| 18 | Hearth Smotherer | `smotherer` | (Description was cut off.) | Unknown | Needs its description |
| 19 | (missing) | | Cut off in the proposal. | | Needs asking for |
| 20 | (missing) | | Cut off in the proposal. | | Needs asking for |

Every new monster also needs art: a painted sprite sheet, or a clear choice of existing art to reuse (for example the rat art for the Coffer Skulker).

## Claude's decision

**Approve, as a design backlog, not a code change.**

> As design ideas, these fit Hollowmere well. The Coffer Skulker and Gnarling Sapper play directly into "gold has to travel" and the town being under threat. There is no code patch, and each idea needs a NEW mechanic, so I'm approving them as a design backlog to build one at a time, not as a pull request. The proposal's claim that they plug into existing hooks is wrong, and the list was cut off after 18.

### Rejected

- **Knell-Bearer god power suppression.** Blocking god powers punishes the player's main tool, gold. Keep the nerve-lowering bell and drop the suppression.
- **Claim of seamless integration with existing hooks.** Every behaviour needs new code. None of it exists yet.

### Risks the helpers raised

- Adding 20 AI behaviours in one patch would bloat `monThink` and break combat balance.
- The status effects (HP drain, armor shred, slows, hazards) have no game-state fields to live in yet.

### Next steps

1. Build the **Coffer Skulker** first as a code change: `MT` entry, Sewer Grate spawn, theft AI in `monThink`, reused rat art, README, CHANGELOG and GAME_CONTEXT.
2. Then build a **shared status-effect system** (slow, armor shred) before the hazard monsters, so it is built once and shared.
3. Ask for the **2 ideas that were cut off** after the Hearth Smotherer, and the Hearth Smotherer's own description.

To get one into the game, run the council with something like "add the Coffer Skulker", set to code change.
