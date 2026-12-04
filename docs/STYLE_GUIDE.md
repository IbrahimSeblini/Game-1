# Style Guide

Look: 1970s super-robot anime spirit in crisp pixel art (see WORLD_BIBLE.md). Heroes warm and bright, enemies cold
and dark, bullets always the most readable thing on screen.

**Owner requirement:** final art is richly detailed (panel lines, shading, faces, emblems), never flat shapes.

## Pixels and sizes
- Game renders at **960x540** (Pixel Perfect Camera, stretch-fill; x2 at 1920x1080). Sprites: **48 pixels per unit**,
  Point filter, no compression.
- Sizes (canvas, pixels): player ships 128 | small enemies 64 | large enemies 144 | bosses 256-400 |
  bullets 20-28 | pickups 24 | UI icons 32.
- Player ships nose **up**, enemies face **down**, all top-down. Black single-colour outline, medium shading, light from top-left.

## Palette
| Use | Colours |
|---|---|
| Heroes (Saqrion + allies) | white #F2F2F0, royal blue #2846B4, red #D22A2A, gold #F0C030, engine cyan #5FE6FF |
| Zharuun Empire | gunmetal #3A3F55, black #14141E, blue-violet #5A3CA0, magenta eyes/energy #FF3CC8 |
| Player bullets | cyan/white (never used by enemies) |
| Enemy bullets | magenta, orange or red with a light core (never used by the player) |

Sector accents: Earth sky-blue/sunset orange · Pallas grey-brown · Ruby crimson/pink · Red Ghost dark red fog ·
Najmara green-gold/ash · Dark Moon black/bone · Outer Rings steel-blue/violet · Zharuun violet-gold.

## Shapes
- Heroes: horns, falcon-wing shoulders, chest/nose emblem, gold trim. Ally ships share hero colours, differ by silhouette.
- Enemies: beast faces, horns, claws, glowing magenta eyes, horned-skull-under-crescent emblem.
- Backgrounds: low contrast and darker than gameplay objects; no bright spots where bullets fly.

## Generation prompts (PixelLab)
Template: `<subject>, top-down vertical shooter sprite, nose pointing up, <colours from palette>, retro 1970s giant robot anime style, bold heroic shapes`.
Never put a franchise, show, character, studio or artist name in a prompt. Log every asset in ASSET_LOG.md.

## Audio
Free packs with clear licences (CC0 preferred). Punchy retro arcade SFX; heroic orchestral-rock / synth music.
