# Game Design Document (short)

**Audience:** one player (the owner's father), Windows PC, keyboard/mouse/gamepad. English. Title chosen at the end.
**Genre:** top-down vertical-scrolling space shooter, 16:9 (1920x1080), parallax space background.

## Core rules
- Ship auto-fires constantly. The player only moves (and later triggers a special system).
- One hit (enemy body or bullet) destroys the ship. Restart the level within ~1 second.
- Small, clearly marked hitbox. Every attack is telegraphed, readable and dodgeable.

## Structure
- 8 sectors x 4 levels = 32 levels, ~5 minutes each. Boss on every 4th level (8 bosses; sector 7 is a two-boss fight).
- All bosses must be defeated to finish the game.
- Each sector: own background, enemy variations, music, boss (lore in WORLD_BIBLE.md).
- Bosses: 2+ phases with distinct patterns; final boss 3 phases. Art style: 1970s super-robot anime spirit (see WORLD_BIBLE.md). One new idea introduced per level.

## Economy (designed in Milestone 3)
- Money from kills (kept on death), level completion and first-time completion (lost on death).
- Replays allowed; anti-farming via diminishing replay rewards (exact rule decided in M3 and simulated in M6).

## Tech tree (Milestone 3)
- Starting hero machine (Saqrion) + 3 branches x tiers I–III of ally ships: Interceptor (speed), Gunship (firepower), Support (drones/utility).
- Ship unlock requires predecessor ship + required module upgrades. Modules: weapon, fire rate, engine, special.
- No HP upgrades ever (one-hit rule). Hangar screen: view, buy, equip, compare.

## Required screens
Main menu, level select, pause, settings (audio, resolution, rebinding, screen shake, flash reduction),
save system (versioned + backup), tutorial, credits, victory screen.

## Release (changed from the original brief)
Private gift played locally: no Steam. Milestone 7 becomes "final Windows build + desktop shortcut + polish";
achievements/cloud saves only if the owner still wants local versions of them.
