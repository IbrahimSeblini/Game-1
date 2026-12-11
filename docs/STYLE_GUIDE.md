# Style Guide

Look: 1970s super-robot anime spirit in crisp pixel art (see WORLD_BIBLE.md). Heroes warm and bright, enemies cold
and dark, bullets always the most readable thing on screen.

**Owner requirement:** final art is richly detailed (panel lines, shading, faces, emblems), never flat shapes.

## Pixels and sizes
- Portrait play area **720x1280** (9:16), drawn into a render texture at a whole multiple and fitted to the screen;
  the HUD uses the same 720x1280 units. Sprites: **48 pixels per unit**, Point filter, no compression.
- Sizes (canvas, pixels): player ships 128 | small enemies 64 | large enemies 144 | bosses 256-400 |
  bullets 20-28 | pickups 24 | UI icons 32.
- Player ships nose **up**, enemies face **down**, all top-down. Black single-colour outline, medium shading, light from top-left.

## Palette
| Use | Colours |
|---|---|
| Heroes (Saqrion + allies) | white #F2F2F0, royal blue #2846B4, red #D22A2A, gold #F0C030, engine cyan #5FE6FF |
| Planet Vega's empire | gunmetal #3A3F55, black #14141E, blue-violet #5A3CA0, magenta eyes/energy #FF3CC8 |
| Sector 2 machines (owner pick C1) | rust-orange armour, toxic green light (replaces the Empire colours in Sector 2) |
| Sector 3 machines (owner pick B) | deep crimson armour, gold trim, pink crystal; shots are magenta diamond shards |
| Sector 4 machines (owner pick) | bone-white armour, black joints, ghost-green lights and eyes; shots stay magenta |
| Sector 5 machines (owner pick: "pink as drawn") | pink saucer hulls, purple lines, black ports/holes, white guns, red cores; shots orange with a light core (magenta would vanish on pink) |
| Player bullets | cyan/white (never used by enemies) |
| Enemy bullets | magenta, orange or red with a light core (never used by the player) |

Sector accents: Earth orbit deep blue/Earth glow/Moon grey · Pallas grey-brown · Ruby crimson/pink · Red Ghost dark red fog ·
Frontier pink fleet, violet nebula, the violet-gold throne world far away · Dark Moon black/bone · Outer Rings steel-blue/violet · Planet Vega violet-gold.

## Shapes
- Heroes: horns, falcon-wing shoulders, chest/nose emblem, gold trim. Ally ships share hero colours, differ by silhouette.
- Enemies: beast faces, horns, claws, glowing magenta eyes, horned-skull-under-crescent emblem.
- Backgrounds: **space only** (owner, 2026-12-04: "spaceish, not atmospheric"): stars, nebulae, planets, stations,
  asteroids. No sky, ground or clouds. Scenery is tinted darker than ships; no bright spots where bullets fly.
- Readability (owner): every ship has a 2-pixel outline, cyan for the hero, orange-red for enemies.

## Interface (owner choice 2026-12-05: "robot cockpit")
- Navy metal plates with cut corners, gold bevel, rivets; red heading banner. Buttons: blue, red when selected,
  gold for the level being played. Slanted armour segments for health (red) and power (gold).
- Fonts: Rajdhani Bold (headings, shouts), Rajdhani SemiBold (everything else), SIL OFL. Clean, not arcade (owner).
  Drawn as sharp text (TextMeshPro SDF, Art/Fonts/*SDF.asset) with a soft dark shadow, no pixel outline.
  Text sits on solid plates where the background would show through it (hangar cards).
- Code-drawn in `Scripts/Editor/UiArt.cs` at 1 pixel = 1 unit of the 720x1280 screen; emblem and icons from PixelLab.

## Generation prompts (PixelLab)
Template: `<subject>, top-down vertical shooter sprite, nose pointing up, <colours from palette>, retro 1970s giant robot anime style, bold heroic shapes`.
Never put a franchise, show, character, studio or artist name in a prompt. Log every asset in ASSET_LOG.md.

## Audio
Free packs with clear licences (CC0 preferred). Punchy retro arcade SFX; heroic orchestral-rock / synth music.
