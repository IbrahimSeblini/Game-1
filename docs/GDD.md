# Game Design Document (short)

**Audience:** one player (the owner's father), Windows PC, keyboard/mouse/gamepad. English. Title chosen at the end.
**Genre:** top-down vertical-scrolling shooter, **portrait 9:16** (720x1280 reference). On PC the play area sits in the
middle of the screen with side panels. Later port: Android, Xiaomi 15T Pro.

## Core rules
- Ship auto-fires constantly. The player only moves (and later triggers a special system).
- **Health bar** (not one-hit). Short invulnerability blink after a hit. Death restarts the level within ~1 second.
- Because of the health bar, enemies are more aggressive than in a one-hit game.
- Small, clearly marked hitbox. Every attack is telegraphed, readable and dodgeable.

## Direction (owner, 2026-12-04)
- Built on PC first; must **later be playable on a phone**.
- Gameplay feel in the genre of mobile vertical shooters (owner's reference: "1945 Air Force"): same kind of mechanics,
  our own art, levels and content.
- **Every level MUST be harder than the one before.**
- Backgrounds are **space** (planets, stations, nebulae, asteroids); never sky, ground or clouds.
- Ships must always read clearly against the background (outlines, darker scenery).

## Screens (owner, 2026-12-05)
- Title screen "Happy Birthday Dad !" (owner, 2026-12-11): Play carries on at the latest level opened; Campaign opens
  the 40 levels, each opened by winning the one before (greyed out until then; developer mode opens all: Data/Levels
  allLevelsOpen, on until release); Hangar; Quit.
  The dedication to the owner's father goes here later. Pause and level-complete screens lead back to it.
- Menus share one painted sky (owner, 2026-12-11): full on the title, darker in the Hangar and Fleet. Sectors 1-3
  each scroll their own painted sky behind the level (Editor/PaintedSkies).

## Arsenal (owner choices, 2026-12-04)
- **Power** 1-5 (more bullets, then a wider spread). Power items drop from waves destroyed (almost) completely:
  waves of 4+ may lose a quarter of their enemies off screen. Below power 3 any wave that is cleared from the
  screen drops its item (catch-up). Each destroyed boss head also drops one.
  Every hit costs 1 power level; power resets each level.
- **Star Lance**: kills of any enemy fill its meter: half the level's wave enemies, at least 150 (owner: 1-2 Lances
  in mid and late levels); spare items and Pre-charge also fill it; when full, Space / right mouse / gamepad A or RT / on-screen button fires a
  lightning column (hurts enemies in it, clears enemy bullets, ship can't be hurt for 1.6 s).
- **Hero extras (owner, 2026-12-10), always on:** Crescent Cutters (a crescent from each side disc, 0.8 s), tail
  seeker missiles (one from each tail wing tip, 1.2 s, home on the nearest enemy ahead), and the **Disc Laser** special:
  E / Shift / middle mouse / gamepad X or LT / on-screen button; twin beams from the discs for 3 s, then a 120 s
  cooldown (owner, 2026-12-11; ready at the start of each level). Numbers in Data/HeroCrescent, HeroTailGuns, HeroDiscLaser; they scale with the main gun's
  damage and fire-rate upgrades (the laser with damage only); jammed guns also stop crescents and missiles.
- **Wingmen**: rare item; two small craft fly beside the ship and fire; they leave when the ship is hit.
  Squads (owner 2026-12-11): bought with gold in the hangar's Wingmen tab (a panel with < > in place of the tab's
  title), one chosen; the item calls in the chosen squad, each with its own callout; each squad has its own
  upgrades (see Upgrades). Escort pair (free: 5 shots/s each, damage 1). Gunships (8000 gold; pick 21: a shell every 1.7 s, 6 to
  the enemy struck + 4 to all within 1.5, about the escort's damage on one enemy, more in a crowd). Shield drones
  (10000; pick 5: no guns, close beside the ship; each arc catches 6 enemy shots, fading as it weakens, then breaks
  for 8 s). Bombers (12000; pick 11: dive at the enemy with the most health within 12, 24 to all within 1.8; a new
  one flies in 6 s later, ready 1 s after; the pair 1.5 s apart). Numbers in Data/Wingmen.
- An item that can't be used (top power, wingmen already there) gives Star Lance charge instead.
- **Balance rule (owner):** chaos is the fun. Power-ups may be overpowered; never weaken them. If the player is too
  strong, buff the enemies instead: more of them, more HP.

## Structure
- 8 sectors x 5 levels = 40 levels, ~5 minutes each. Boss on every 5th level (8 bosses).
- All bosses must be defeated to finish the game.
- Each sector: own background, enemy variations, music, boss (lore in WORLD_BIBLE.md).
- Bosses: 2+ phases with distinct patterns; final boss 3 phases. Art style: 1970s super-robot anime spirit (see WORLD_BIBLE.md). One new idea introduced per level.
- Levels open one at a time: winning a level opens the next (saved); any opened level can be replayed.
- Each level raises enemy health, bullet speed and fire rate, and sends more enemies per minute.
- Sector 1 (built): L1 scouts/divers/gunships, L2 Raider (stops, strafes, bursts), L3 Orb mine (turning rings),
  L4 everything at once, L5 run over the Moon + Captain Grax (3 phases: fans, rings/spirals, summoned escorts).
- Bosses are giants (most of the screen width) with one small glowing weak point: the only part that can be hit.
- Beatability test: a bot with human limits (reaction 0.25 s, keyboard, margin) plays every level from power 1;
  it must win with 2+ health, reach power 2+ on average, and each level must keep more bullets on screen.

## Difficulty and upgrades (owner choice 2026-12-05: hybrid)
- Each level states the ship strength it is built for (expectedOffence/Defence in Data/Level*). A stronger ship meets
  tougher enemies: health gets half of the extra firepower, fire rate a quarter of the extra toughness, both capped
  (Data/Balance). Never easier than designed, and firepower always grows faster than enemy health.
- Fine balancing happens at the end (owner).

## Sector 2: Pallas, the asteroid belt (levels 6-10; owner 2026-12-05: at least 6 new enemies)
- Breakable asteroids: drift across, soak up shots, hurt on contact, split into smaller rocks.
- Warden (shield carrier): shields the enemies near it until destroyed.
- Sower (mine layer): crosses the screen dropping mines that burst into bullets.
- Driller: stops, marks its path, then charges straight down.
- Pincer: enters from the sides, crosses firing downward.
- Tumbler: armoured rock shell; breaks into two small fast drones.
- Lancer: hovers, marks a line, fires a beam down it.
- Cutter (owner 2026-12-05, new): slides in at a screen edge, marks a line across, fires a cutting beam part-way
  across (dodge above, below, or on the far side).
- Beams start as a point that flares open ("<====") and shoot out from the emitter.
- Asteroids also come in from the sides; a steady belt of rocks and drones keeps every level busy.
- One new idea per level: L6 asteroids + Driller, L7 Sower + Pincer, L8 Warden, L9 Tumbler + Lancer,
  L10 everything + Skarvo the Twin-Horn (boss designed on Opus). Cutter from L8 on.
- Colours: rust-orange armour, toxic green light. Enemy bullets stay magenta. Built: levels 6-10.
- Rocks: big splits into 2 medium, each into 2 small. The Star Lance goes through the Warden's shield.
- Boss Skarvo the Twin-Horn (L10, 135 s): two-headed rock beast. Each head is its own target (green weak point);
  the furnace core in its chest is sealed until both heads are gone. A head down = burnt wreck + new phase.
  Its beams keep cutting while its next attacks come (owner: more laser pressure).
  Phase 1 (2 heads): one horn beams while the other head fans, thrown big rocks, mines, both horns at once.
  Phase 2 (1 head): faster; longer beams, rocks fall from the sky, fans. Phase 3 (core open): a wide furnace beam
  that sweeps as it sways, core rings, twin claw spirals, rock mites, aimed fans.

## Sector 3: Ruby, the crimson crystal world (levels 11-15; owner 2026-12-05: 10 new enemies and snakes, art cap 250)
- Shatter crystals (owner idea): floating crystals that soak up shots and burst into a ring of shards when broken;
  big ones break into small ones. Break them far away, or fly past.
- Mirrorback (owner idea, mirror shields): a gunship behind a crystal mirror (shining while closed) that blocks shots
  from below and sends one back as a shard every 0.25 s, straight down; it opens around each volley it fires: hit it
  then, or with angled shots from the side. The Star Lance goes through.
- Glint: small crystal-winged moths in curving swarms (fodder).
- Needler: hovers, a thin glint line warns, then one fast aimed needle.
- Bladewing: mantis drone that dashes sideways across the screen, slashing.
- Spinner: a turning crystal that sprays a spiral of shards.
- Mirror pylons: two pylons with a mirror wall between them; destroy one to drop the wall. The wall only blocks.
- Geode: armoured shell that grows crystals while alive and fires more the longer it lives.
- Phantom (added): fades away and reappears elsewhere; it can only be hit while it is there.
- Mortar (added): marks the spot under the ship and drops a crystal bomb on it; destroy it to stop the bomb.
- Crystal snakes (owner): a head and 14 wagons one behind the other on a winding path (S curves, back and forth,
  or a loop). The head fires; destroying (almost) all wagons drops the item.
- New ideas by level: L11 shatter crystals + Glint + snakes, L12 Mirrorback + Needler, L13 Bladewing + Spinner +
  Phantom, L14 Mirror pylons + Geode + Mortar, L15 everything + Commander Ruvane (Crimson Mantis, crystal-blade beast; boss on Opus).
- Colours: owner pick B (deep crimson armour, gold trim, pink crystal). Shots are magenta crystal shards.
- Boss Commander Ruvane, the Crimson Mantis (L15, 150 s): crystal-blade beast. Each scythe arm is its own target;
  the crescent core in its chest is sealed while an arm stands. An arm down = wreck + power item + new phase.
  Phase 1 (2 arms): pink scythe beams that sweep outward (stand inside), both at once (the scissor: stand between
  them), fans from the other fist, mouth rings, Glints from the wing tips. Phase 2 (1 arm, enraged): sweeps inward
  too (get behind the blade), faster fans, more Glints, a mouth spiral. Phase 3 (arms gone): a mirror closes over the
  core (silver: shots come back as shards) and opens (pink: hit it) in turn; core rings and fans, falling crystals,
  diving Glints. Owner: attacks 20 % faster than first built (rests and volley gaps; warnings unchanged).

- New ideas by level: L11 shatter crystals + Glint + snakes, L12 Mirrorback + Needler, L13 Bladewing + Spinner +
  Phantom, L14 Mirror pylons + Geode + Mortar, L15 everything + Commander Ruvane (Crimson Mantis, crystal-blade beast; boss on Opus).
- Colours: owner pick B (deep crimson armour, gold trim, pink crystal). Shots are magenta crystal shards.
- Boss Commander Ruvane, the Crimson Mantis (L15, 150 s): crystal-blade beast. Each scythe arm is its own target;
  the crescent core in its chest is sealed while an arm stands. An arm down = wreck + power item + new phase.
  Phase 1 (2 arms): pink scythe beams that sweep outward (stand inside), both at once (the scissor: stand between
  them), fans from the other fist, mouth rings, Glints from the wing tips. Phase 2 (1 arm, enraged): sweeps inward
  too (get behind the blade), faster fans, more Glints, a mouth spiral. Phase 3 (arms gone): a mirror closes over the
  core (silver: shots come back as shards) and opens (pink: hit it) in turn; core rings and fans, falling crystals,
  diving Glints. Owner: attacks 20 % faster than first built (rests and volley gaps; warnings unchanged).

## Sector 4: Red Ghost, the dead planet in the mist (levels 16-20; owner 2026-12-06: 10 new enemies + snakes, art cap 250)
- Colours (owner): bone-white armour, black joints, ghost-green lights and eyes, on dark red fog. Shots stay magenta.
- Ideas (owner): decoys and illusions, webs that slow the ship, revenants (destroyed once, they rise again).
- Backgrounds (owner): more planets and more variety than before: the red ghost planet, a bone moon, a ringed gas
  giant, small glowing moons, derelict warships, a ruined station, drifting ghost mist; a different mix per level.
- Wisp: ghost-lights in curving swarms (fodder). Bone Hound: a revenant; destroyed, it rises once as a faster ghost.
- Weaver: spider drone that strings a web strand across its path; flying through a strand slows the ship briefly.
- Mirage: a gunship flanked by two ghost copies that fire too; only the real one (it casts a shadow) can be hurt,
  and the copies vanish with it.
- Gravecaller: while it lives, enemies destroyed near it rise once as ghosts. Banshee: wails rings with a gap.
- Derelict: a drifting wreck that wakes when the ship comes near and fires a burst.
- Widowling: drops on a thread above the ship, fires, climbs back. Hexer: a cursed orb follows the ship, then bursts
  into a ring (it can be shot down). Ossuary: big bone carrier that launches Wisps; its pieces rise as revenants.
- 8b details: Banshee rings keep a gap that twists ring to ring; a Derelict wakes within 5.5 units and fires 3 rings;
  the Widowling hangs 3.6 s then climbs; the Hexer's orb homes slowly and can be shot down.
- Bone snakes: a head and 14 wagons, as in Sector 3; five paths, two of them through the ship's own space (a low
  sweep, a zigzag down the whole screen), 12+ per level, sometimes two at once (owner, after the L16-17 playtest).
- Disk throwers (owner, after the L16-17 playtest: harder, keep the player moving): Slinger hovers and throws a
  small spinning disk at the ship; Harrower crosses high and drops disks down to the ship's height. Each disk bursts
  into 4 small pieces that fly off their own ways (X or +), like ordinary shots (owner: smaller disk, no big blast).
- New ideas by level: L16 Wisp + Bone Hound + Slinger + snakes, L17 Weaver + Mirage + Harrower, L18 Gravecaller + Banshee + Derelict,
  L19 Widowling + Hexer + Ossuary, L20 everything + Queen Mireth (Ghost Widow, misty spider-beast: decoy copies of
  herself, webs, spiderlings; boss on Opus).
- Boss Queen Mireth, the Ghost Widow (L20, 150 s; owner: unlike the bosses before, a bit harder than Ruvane).
  She does not stay on the top line. The Queen: web fans that slow the ship, fans, spiderlings (Widowlings), and
  the drop: she crosses over the ship, marks its column, drops into mid-screen on her thread and rings from there,
  then climbs back (leave the column, then hit her while she is low). The Mist (2/3 health): she vanishes in mist
  and hangs among two ghost copies that fire and web with her; the copies are see-through and pale, the real one
  solid with a shadow, and only she can be hurt; copies fade before she drops. The Ghost Widow (1/3): enraged,
  spirals from all three, deeper drops, Wraiths. Health 420 x level (Ruvane: 500 x lower level), attacks 1.15 x.
  No parts to break, so each new phase drops a power item (a way back for a weak ship).
- Milestones: 8a art + L16-17, 8b L18-19, 8c L20 + Mireth, 8d final boss art.

## Sector 5: Planet Vega's frontier (levels 21-25; owner 2026-12-07: 10 new enemies, no art budget limit)
- Boss Admiral Blaki (owner's drawing, pink as drawn, full villain): a flying-saucer flagship. Pink disk, purple
  lines in 4 directions, small black ports all round the rim and a few big black hangar holes that launch his
  fleet; a white antenna on top; below, a gun hub with a red centre, 3 long cannons (projectiles) and 2 short
  ones (lasers). Every Sector 5 enemy comes out of his hangar holes during the fight. Boss on Opus.
- Fleet (owner): 10 small saucer-themed enemies, pink hulls, purple lines, red cores; shots orange.
- Backgrounds (owner): the violet-gold throne world far away, a little bigger each level and sector from here on;
  lots of fleet structures, moons, floating cities and orbital clutter (owner: more to see), nebula.
- Fleet (names provisional): Disklet (swarm fodder), Raptor (owner: dogfighter on attack runs, firing as it passes),
  Beamer (marks a line, then a laser), Tractor (a cone drags the ship toward it), Blinker (jumps to a marked spot and
  fires a ring, 3 times), Hatcher (breaks into 3 Disklets), Probe (locks on, then dashes), Bulwark (dome over nearby
  saucers until shot down), Orbiter (4 drones circle it and take the shots), Gate (two saucers sinking together with a
  laser fence; destroy either). Saucer convoys follow snake paths.
- New ideas by level: L21 Disklet + Raptor + convoys, L22 Beamer + Tractor, L23 Blinker + Hatcher + Probe,
  L24 Bulwark + Orbiter + Gate, L25 everything + Admiral Blaki.
- Blaki fight (9c): core = red centre of the gun hub, open all fight. 3 long guns fire fans; 2 short laser cannons
  sweep beams and can be shot off (power drop); rim ports fire broadsides that close on the ship; his tractor beam
  drags the ship up. Phases: Flagship (Disklets, Raptors), "All hangars open" at 68% (tractor; Probes, Blinkers,
  Beamers, Hatchers, Tractors), enraged at 35% (Bulwarks, Gates, Orbiters). Launched saucers hover below his hull.
- Milestones: 9a art sample, then art + L21-22, 9b L23-24, 9c L25 + Blaki, 9d final boss art.

## Sector 6: The Dark Moon (levels 26-30; owner 2026-12-07: 10 new enemies, UFO disks, no art budget limit)
- Boss **Al-Sahn Goda Goda** (owner's drawing; replaces General Ozrak): round steel-blue body, deep blue band with
  red lights, two stacked heads (green visors, white horns, gold fangs), green wings, four arms: three black fists
  and a silver drill. A dynamic fight with lots of animation; **no other enemies during it** (owner). Boss on Opus.
  - Grab (owner): a fist flies out on its arm; if it catches the ship: no control, squeeze (1 health), throw
    towards the bottom (~1 s), then the usual safe blink. Fists and drill can be shot to stun them back to the body
    for a few seconds (they regrow); his body is what takes him down.
  - Piercer (owner): the drill, a free projectile on no arm, rushes at the ship at high speed, then curves back.
  - Rocket heads (owner): he launches his heads on rockets; they explode near the ship (can be shot down); the body
    grows 2 new heads and the cycle goes on.
  - Ours (10d): the clap (two hands meet at the ship's height, then a ring of shots), band-light fans, dome rings.
  - 10d owner notes: name alone on the bar (no "moon's hand"), bigger body (scale 3.7), arms of armoured segments
    that slide out of his shoulders (shoulder ball, wrist cuff), not a stretched picture.
- Backgrounds (owner): the throne world closer than in Sector 5 and growing each level; more planets and clutter.
  The black Dark Moon fortress below (domes, launch tubes).
- Under his body (owner's drawing 2): a light-blue base with black slits and a big red dome. His hands are open.
- Shots red with a light core (owner). Moon: clean dark rock with blue fissures (owner: no skulls, no red lights).
- Fleet (owner): 10 new UFO-disk enemies in Goda Goda's colours (names provisional, many foreshadow his tools):
  Bolt (swarm fodder, corkscrew path), Grabber (tethered claw that catches and holds the ship briefly), Driller
  (marks a line, rams, flies back to its post), Rocketeer (rocket that explodes in a marked ring near the ship),
  Sawblade (spinning saw that ricochets off the screen edges), Mender (welding beam that repairs a damaged ally),
  Lander (lands in mid-screen, becomes a turret, lifts off), Flail (spiked ball on a chain swinging round it; only
  the disk can be hit), Jammer (inside its field your guns go quiet), Pounder (fist slam, a shockwave ring spreads).
- Built (10b): L26 "The Dark Moon" (Bolt spirals, Grabber; Driller late), L27 "The launch fields" (Driller,
  Rocketeer, all mixed). A caught ship: 1 health, no control while reeled in (0.7 s), then a full safe blink.
  Rockets: 2 HP, stop 1.7 units from the ship, mark a 2-unit ring, blast after 0.75 s (2 health); one pair in
  the air at a time. The Driller also throws rings of 5 shots.
- Built (10c): L28 "The repair docks" (Sawblade, Mender, Lander), L29 "The silent ring" (Flail, Jammer, Pounder).
  The Mender repairs 10 % of an ally's health a second; the Jammer drifts all the way down, its circle (3.6 units)
  stops guns and wingmen (not the Star Lance); the Pounder's ring has one 55-degree way through near the ship.
- Moon launches (owner): some waves in L26-29 leave the big hatch on the Dark Moon below as tiny sparks, grow on the
  way up (2.6 s; can't hit or be hit) and become enemies near the top.
- Owner: a new sector is never easier than the one before (checked by SectorDataTests and the bot's pressure).
- Milestones: 10a art samples (owner picks), 10b art + L26-27, 10c L28-29, 10d L30 + Goda Goda, 10e final boss art.

## Sector 7: Planet Vega's Outer Rings (levels 31-35; owner 2026-12-09: boss from the owner's drawing, 10 new enemies)
- Boss **Admiral Minos** (owner's drawing, top-down version R1; replaces the Morgaths): see WORLD_BIBLE. Built in
  11d (Editor/SectorSevenBoss.cs, runtime MinosTentacles, MinosHorns). His whole shell is the target (2400 HP x
  level health), no parts; each phase change drops a power item. Moves:
  - Lash: a tentacle blinks red and an orange line travels its path for 1.25 s, then it shoots out 23 units level
    with his side and sweeps down to just past straight down in 1.1-1.2 s, then pulls back. It sweeps the ship's
    side: the way out is under him or to his other side. Both sides at once leave the gap under him.
  - Spot fans (his six dark spots), tusk fans, mouth rings and spirals.
  - Inhale: his mouth's tractor cone pulls the ship up while he spirals.
  - Eye beam: pink lightning crackles between his horns and his eye glows while the beam is marked, then a wide pink
    beam fires straight down.
  - Hatch: Hornlets launch from the dome.
  - Thunder (owner asked for 3 more moves, 11e): his antennae glow while 3 lanes are marked round the ship (middle on
    it, 2.8 apart), then pink lightning strikes down the whole screen in each for 0.35 s. Enraged: 3 waves, each
    aimed anew, chasing the ship. Between two lanes is safe.
  - Spore pods: pieces of his shell drop from his low spots (3 HP, fall 1.8 u/s), swell and glow, then burst into a
    ring of 8 shots after 3.2 s, or at once if the ship comes within 2.4 units. Shot first, they never burst.
  - Whirlpool: his mouth pulls while orange rings mark the circles (9 units) round his two lowest tentacles' roots;
    then both tentacles spin a full circle in 3 s. Fight the pull and stay low, out of the rings.
  - Phases: 1 spot fans, lash, spores (2 x 2), rings, tusk fans, two lashes on one side. 2/3 "THE HATCH OPENS!":
    pull + spiral, both sides lash, Hornlets, thunder, eye beam, whirlpool, all-spot fans. 1/3 "ADMIRAL MINOS IS
    ENRAGED!": two tentacles a side, whirlpool, chasing thunder, spiral, beam, spores from all 4 low spots, Hornlets,
    fans. Attack rate 1.4.
- Backgrounds (owner): the violet-gold throne world literally as big as possible by L35, because Sector 8 is fought
  inside its atmosphere. L31 throne_world x1.6, L32 x2.0; L33-35 the close-up sky S3 (owner pick) fills the screen
  (x2.06, x2.35, x2.65, dimmed), with docks, rails and yards passing over it.
- Shots: hot pink with a white core (rosier than Sector 1's magenta; checked by a test).
- Fleet (built 11b-c; maroon as sampled, owner: "keep the enemies like they are"):
  Hornlet (popcorn columns, 2 HP, weaves, aimed pairs every 3 s), Lasher (hovers low; flanks flicker red, then whips lash 4.5 units
  sideways), Watcher (searchlight sweeps; 0.5 s on the ship = "ALARM!", then the Watcher and up to 9 machines above
  the ship fire one aimed shot each), Reaper (blades glow, then loop out to where the ship was, one each side, and
  back), Welder (slides in at the ship's height and follows it slowly; torch sputters 0.9 s, then a 6.5-unit flame
  cone), Crane (holds at a side; its girder unfolds and sweeps 100 degrees; the girder hurts and stops the ship's
  shots; shoot the cab), Tug (flies down towing a steel barge above it; the barge stops both sides' shots), Mimic
  (looks like a cargo crate; wakes when shot or when the ship comes within 4.5 units, then fires 10-shot rings;
  real crates pay 60 gold and never shoot; the Mimic breathes, crates do not), Lodestone (field bends the ship's
  shots away; aim at its middle), Bellower (swells, roars: the ring shoves the ship 1.8 units, no damage).
- The labyrinth docks: girder walls drift down (3.6 u/s) with a 3.6-unit gap at the wave's x; they hurt (1) and
  stop everyone's shots; they cannot be destroyed. First in L33, a corridor of them in L34.
- Levels: L31 The outer rings (Hornlet, Lasher, Watcher), L32 The shipyards (Reaper, Welder, Crane), L33 The cargo
  lanes (Tug, crates and Mimic, Lodestone, first walls), L34 The labyrinth docks (Bellower, walls, everything),
  L35 Admiral Minos (his whole fleet, an extra Bellower a round from the third, until ~140 s; the Admiral at 152 s; BOSS TEST 7 starts at 148 s).
- Milestones: 11a art samples (done), 11b-c levels 31-34 (done), 11d L35 + Minos (done; art is final R1),
  11e three more Minos moves: thunder, spores, whirlpool (done).

## Sector 8: Planet Vega, the throne world (levels 36-40; owner 2026-12-09: 20 new enemies + 10 from Sectors 5-6)
- Fought inside the throne world's atmosphere (owner overrides "never sky" here). Sky: cand/sky_b2 (owner pick,
  castles removed). Shots: electric lime #B6FF3A with a white core (reads on violet and gold; cyan is the ship's own shot colour).
- The planet's surface scrolls past below (owner): one long strip of districts that loops (throne_surface).
- Half the Guard comes up from the planet (owner): a golden circle on the ground flares open and the ship rises out
  of it, tiny and growing, joining the fight at the top. L36 Glaive, Stasis, Herald; L37 Aegis, Comet; L38-39 the
  same share. Ports: SurfacePortsConfig ThronePorts (pixel positions on the strip; one is always in sight).
- Boss **Vega** (owner 2026-12-12; was King Vega, first "Emperor Zharuun Al-Kabeer") in the *Throne of Vega* (owner's drawing, art boss_b; boss on Opus). Whole hull
  is the target. **Shield (owner): every 20 s a 5 s shield makes him invulnerable** (bubble, shots fizzle).
  15 attacks (1-3 from the owner):
  1. Electro lance (nose spike): crackles 2 s while a wide column is marked, then a huge electric laser fires down
     for 2.5 s, tracking the ship slowly. It destroys everything in its way: his own ships and all shots.
  2. Side hangars: the pods along his sides open and launch Sector 8 fighters sideways.
  3. Saucer mast: the tiny saucer on the mast spins and launches Sector 5 saucers.
  4. Fin glaives: both fins fly off as huge boomerangs on wide arcs and come back.
  5. Band broadsides: the rivets of his purple bands fire rows out sideways that bend down.
  6. Band spiral: the bands turn and spray a double spiral.
  7. Ram: his column is marked, he plunges nose-first down the screen and climbs back.
  8. Pendulum lance: he swings about his tail while a thin bolt from the nose sweeps an arc.
  9. Porthole mines: the hatch opens and drops mines linked by arcs; shoot a mine to open a gap.
  10. Spike needles: aimed fans of long needles.
  11. Storm halo: a ring of orbs surrounds the ship and closes in; shoot one to escape.
  12. Exhaust embers: his tail blasts and embers rain from the top in curtains with gaps.
  13. Pod rockets: homing rockets from the side pods (can be shot down).
  14. Stasis net: shots fill the screen, freeze, then all turn on the ship at once.
  15. Electro grid: lightning bars sweep down the screen, each with one gap.
  Phases: 1 (lance, hangars, saucers, needles, broadsides, spiral, mines); 2/3 "THE EMPEROR RISES!" (+ glaives,
  ram, pendulum, stasis, rockets, grid); 1/3 enraged (+ halo, embers; the lance sweeps; everything faster).
  Built (12d): 1400 hp (x5.3), hull capsule + porthole glow; hangars launch Swarmers, the mast Disklets, the pods
  Sector 6 rockets; the pendulum is a short bolt sweeping a band below him (safe low on the screen); a shot mine
  leaves its gap open.
  The horned-king last phase (World Bible v2) is not built: optional, owner to decide.
- L40 The throne: the swarm from 3 s to 140 s with every Guard type in it, a quiet moment, the Emperor at 152 s.
- 20 new enemies, the Imperial Guard (boss colours: pale blue hulls, purple bands, khaki fins, cyan lights):
  Spark (fodder, zigzag chains), Glaive (throws a boomerang blade), Herald (horn: nearby enemies fire faster while
  it lives), Gale (fan: a marked gust lane pushes the ship sideways), Stasis (fan of shots that stop, then re-aim),
  Aegis (shield on 2 s every 6 s), Relay (lightning links nearby enemies; the links hurt), Comet (dives, leaves a
  burning trail), Ricochet (shots bounce off the sides), Beacon (lighthouse beam turning a full circle), Echo
  (follows the ship's path 1.5 s late), Lancelet (small electro lance that also kills its own side), Crossfire
  (two beams in a turning X), Halo (orb ring closes round the ship), Hurler (slow shells that speed up),
  Dreadnought (cruiser with 3 turret pods to shoot off), Carrier (launches fighters from its sides), Serpent
  (wavy shot streams), Zealot (locks on and rams; bursts if shot near), Spire (palace turret rising from below).
- 10 back (owner): Disklet, Raptor, Beamer, Blinker, Orbiter (Sector 5); Bolt, Grabber, Rocketeer, Sawblade,
  Flail (Sector 6). Planet Vega's last fleets gather.
- Levels: L36 The storm gate (Spark, Glaive, Herald, Gale, Stasis), L37 The palace skies (Aegis, Relay, Comet,
  Ricochet, Beacon), L38 The golden avenues (Echo, Lancelet, Crossfire, Halo, Hurler), L39 The throne approach
  (Dreadnought, Carrier, Serpent, Zealot, Spire), L40 everything + the Emperor. Returning enemies split 5 + 5:
  L36 Disklet, Raptor, Bolt, Rocketeer; L37 Beamer, Blinker, Grabber, Sawblade; L38-39 Orbiter, Flail.
- The swarm (owner, L39-40): "like 25 enemies on screen perma but they're all melee so it's easy to kill". Swarmer
  drones (1 hit, ram for 1, break on contact) pour in from alternating sides, from the Carrier's decks too, about
  25-30 on screen from 30 s, with a few ranged ships among them.
- Milestones: 12a design + art samples, 12b L36-37, 12c L38-39, 12d L40 + Emperor, 12e ending.

## Boss deaths and the ending (12e, owner)
- Every boss breaks into many pieces when felled (BossShatter): they hold together, cracking, glowing and shaking
  while the blasts go off (1.4 s), then burst apart, spinning, burning darker and fading, some blowing up again.
  Numbers: Data/BossShatter. A boss part with a picture of its own breaks at once when shot off mid-fight.
- When Vega falls, 14 Guard ships lift off the ground ports and flee off the top (FleetLiftOff, Data/FleetLiftOff);
  Level 40 and BOSS TEST 8 wait 7.5 s before the film.
- Winning Level 40 (or BOSS TEST 8) plays the ending film (Ending scene, ~46 s, captions in Data/Ending, any key
  skips): Planet Vega seen from space (the throne world, named by the owner) with its fleets leaving in 7 clean convoys
  (Data/EndingFleet); glowing cracks spread across it and it explodes; the hero warps home past the earlier sectors'
  worlds to Earth, then sets out to Planet Fleed (his homeworld, named by the owner; was Najmara), which turns green
  again. THE END, then the title. Dedication and credits: later (owner). Its own music (see Audio), which fades
  into the last fade to black and stops as THE END comes up (owner 2026-12-12).

## Story films between sectors (owner, 2026-12-11; built)
- The first time a new sector starts (from Next, the Hangar, the title or level select), a ~26 s story film plays
  first (Interlude scene; chapters, words and timing in Data/Interlude; once only, saved as story_seen; any key
  skips). 7 chapters, Sectors 2 to 8: the boss just beaten burns over its world and blows up; the hero rises and
  warps away; the next sector's world comes up and he flies down into it, then its first level starts.
- Six captions each: "<BOSS> HAS FALLEN", two story lines (lore: WORLD_BIBLE), a journey line, "SECTOR N: NAME" and
  a line about the next boss. Its own orchestral music (fanfare, travel, rising drums).

## Audio (owner, 2026-12-11; built)
- Music (PixelLab, Data/Music, volumes in Editor/AudioKits): 3 tracks per sector (deep void, synthwave, orchestral,
  each in the sector's mood), played in turn with 4 s crossfades; a level starts on track (level in sector) mod 3.
  Each boss has its own track: intro once, then a seamless loop while it fights; the sector music returns once it falls.
  Menus (title, Hangar, Fleet): one calm, stirring looping track that carries on unbroken between them and fades in a
  level. The ending film has its own track, lined up so its swell lands on the planet's blast.
- Effects (owner picks): enemy hit, boss explosion, boss warning, player hit, power-up, Lance, gold chime (win bonus;
  Hangar and Fleet purchases), a click on every menu and pause button. **No sound for any shot**, the player's or
  the enemies' (owner). **Machines, ships and saucers die with a classic arcade blast** by drawn size (5 sizes,
  random takes); creatures, rocks, crystals, ghosts and bones keep an explosion of their own (owner).
  Frequent sounds vary in pitch and are rate-limited; boss warning, boss explosion and Lance dip the music. Player
  explosion, level complete, power down and shield block are still the early placeholders.
- Boss attacks (owner): each attack charges (timed to end as it fires), fires, and ends cleanly; beams hold a
  seamless loop and fade out. One sound family per boss (Data/BossSounds, played by BossVoice).
- Level 40 has its own orchestral build-up march toward Vega; Vega has a new, more epic track.

## Fleet: five more planes (owner 2026-12-11) - built
- Title button **FLEET** opens the Fleet screen: one plane at a time (animated), arrows and a row of small ships,
  pilot, how it fights, speed / armour / firepower bars, its special; **buy it with gold**, then **Fly this**. The
  chosen plane flies in every level and shows on the title and hangar. larva2000 is free and owned from the start.
- Shared by every plane: the Star Lance, wingmen and items. Hangar upgrades are bought per ship (see Upgrades).
  larva2000 keeps its crescents, tail missiles and Disc Laser.
- Each special: E / Shift / middle mouse / gamepad X or LT, or the button above the Lance; its icon and word change.
| Plane (pilot) | Price | Moves | Main gun | Special (cooldown) |
|---|---|---|---|---|
| Red Comet (Ibrahim) | 15,000 | speed x1.35, hitbox x0.75, 1 less health | rapid needles, each goes through 1 enemy | Afterburner Dash (4 s): 5 units the way it flies, untouchable, burns what it crosses |
| Thunder Hog (Abou Hmed) | 20,000 | speed x0.8, +2 health, hitbox x1.15 | wide pellets that fade after 10 units | Shockwave Slam (12 s): ring of radius 5, 12 damage, wipes enemy shots |
| Ruby Prism (Bariaa) | 30,000 | normal | fan of crystal shards | 3 crystals circle the ship and catch enemy shots; Prism Burst (8 s, needs 8): they fly back as homing shards |
| Iron Anvil (Abou el Wiss) | 40,000 | speed x0.85, +1 health | small pilot gun + a cannon that charges itself (1.4 s, twice as fast held still) and fires a slug through a whole line | Overcharge (20 s): slug after slug for 4 s |
| Hive (Aryss) | 50,000 | normal | weak twin gun; 2-4 drones (more with power) dart at enemies and come back | Swarm (18 s): 12 mini-drones, each hunting a different enemy |
- Data: Data/Planes (catalog, planes, guns, specials). Prices and numbers are tuned at the end (owner).

## Economy (built in M5; numbers in Data/Economy, Data/Level0x, Data/Enemy*)
- Gold is counted automatically (no coins to collect): each kill pays the enemy's gold x the level's goldScale
  (L1 x1 .. L5 x1.6), kept even when the ship is lost.
- Win bonus (L1 400 .. L5 1500): in full on the first win, 25% on replays (anti-farming).
- Profile saved in persistentDataPath/profile.json (+ .bak); the Editor uses profile-editor.json.
- Balancing (gold pace, prices) is tuned at the end, once the design is finished (owner).

## Tech tree (Milestone 3)
- Saqrion is a round-bodied machine; its two side drums are planned missile launchers (later upgrade).
- Starting hero machine (Saqrion) + 3 branches x tiers I–III of ally ships: Interceptor (speed), Gunship (firepower), Support (drones/utility).
- Ship unlock requires predecessor ship + required module upgrades. Modules: weapon, fire rate, engine, special.
- Hangar screen: view, buy, equip, compare.

## Upgrades (built in M5; per ship since 2026-12-11; 55 upgrades; data in Data/Upgrades)
- Owner (2026-12-11): every ship buys its own levels. The hangar shows the flown ship with < > to switch between
  owned ships (switching also chooses the ship to fly). Five shared tabs (below), then the ship's own tab of 5.
  Upgrades bought before the Fleet belong to larva2000.
- Bought specials (owner 2026-12-12): the Star Lance (1,500) and larva2000's Disc Laser (2,500) are the first
  cards of their tabs and must be bought before they work. 3% of kills drop a Lance charge once the Lance is owned.
  Every kill pays +1 gold on top of its share.
- Refund (owner 2026-12-12): a small REFUND button under each bought upgrade takes back its last level for 50%
  of that level's price (a punishment for changing your mind; Data/Economy refundShare). The first press asks
  ("SURE? +gold"), a second within 3 s confirms.
- Weapon: Beam power, Rapid fire, Critical shots (white shots, x2 damage), Overdrive (power past level 5, up to 7),
  Power guard (1-3 hits per level don't lower power).
- Hull: Armour (+health), Shock absorbers (longer safe time after a hit), Self-repair, Last stand (survive one
  deadly hit per level), Energy shield (owner: buy shields; 1-3 per level, each blocks a whole hit, rings round
  the ship).
- Systems: Thrusters (speed), Item magnet (pulls items in; gold needs none), Hot start (begin at power 2-3),
  Salvage (+gold), Field repairs (spare items mend 1 health, 2-6 per level).
- Star Lance: Capacitor (5% fewer kills per level, 3 levels), Duration, Voltage (damage), Pre-charge (start with the meter part full),
  Wide strike (wider column).
- Wingmen (owner, 2026-12-11: each squad's upgrades fit what it does): every squad shares Armour (survive hits),
  Flying start (start each level with the squad), Recall beacon (they come back). Each squad has two of its own,
  shown with it in the hangar and bought once the squad is: Escort pair: Wingman guns +30/60/100%, Rapid wingmen
  +25/50/80%. Gunships (stay slow): Heavy shells +30/60/100% damage, Wide burst +20/40/60% size. Shield drones:
  Thick arcs +2/4/6 shots, Quick recharge back in 7/6/5 s. Bombers: Big warheads +30/60/100%, Quick turnaround
  back in 5/4/3 s.
- Shared upgrades fit each ship's design (owner, 2026-12-11; Data/Upgrades "variants"). larva2000 keeps the
  standard values below. Red Comet: armour, shield and last stand 1 level only, slower self-repair; beam power up to
  +130%, criticals up to 32%, thrusters up to +30%. Thunder Hog: armour +5, 4 shields, 3 last stands, self-repair
  every 20 s; thrusters only +12%. Iron Anvil: armour +4, shock absorbers +1.2 s; thrusters +12%,
  beam power +80%. Hive: wingman guns +130%, wingman armour 3, rapid wingmen +100%, recall in 18 s, and more from
  every squad's own (shells +130%, burst +75%, arcs +8, recharge 4 s, warheads +130%, turnaround 2.5 s); armour +2.
  Ruby Prism: 4 shields, shock absorbers +1.2 s; armour +2. Levels still adapt to the ship's strength
  (AdaptiveDifficulty, now with the plane's own health).
- Each ship's own tab (values per level):

| Ship | Own upgrades |
|---|---|
| larva2000 (Disc Laser) | Quick cooling -10/20/30 s, Long burn +0.5/1/1.5 s, Hot beams +30/60/100%, Sharp crescents +25/50/100%, Missile rack (tail rate) +25/50/80% |
| Red Comet (Afterburner) | Quick burner -0.5/1/1.5 s, Hot trail +50/100/200%, Long dash +1/2/3, Needle pierce +1/2, Slipstream (fire rate after a dash) +30/60/100% |
| Thunder Hog (Slam) | Wide slam +0.75/1.5/2.5, Heavy slam +50/100/150%, Quick slam -2/4/6 s, Long barrels +1/2/3, Iron hide (untouchable after a slam) 0.5/1/1.5 s |
| Iron Anvil (Overcharge) | Fast capacitors -10/20/30% charge, Heavy slugs +20/40/60%, Long overcharge +0.5/1/1.5 s, Quick overcharge -2/4/6 s, Twin barrel (two slugs) |
| Hive (Swarm) | Bigger hive +1/2 drones, Stingers +30/60/100%, Quick wings +20/40/60%, Bigger swarm +4/8/12, Quick swarm -3/6/9 s |
| Ruby Prism (Burst) | More crystals +1/2, Wide facets +25/50/80% reach, Sharp shards +50/100/150%, Quick focus -2/4 crystals needed, Quick burst -2/4 s |
- Later (owner): ally ships, more weapons (crescents, laser and tail missiles are in, see Arsenal), damage types,
  upgraded ship looks.

## Required screens
Main menu, level select, pause, settings (audio, resolution, rebinding, screen shake, flash reduction),
save system (versioned + backup), tutorial, credits, victory screen.

## Release (changed from the original brief)
Private gift played locally: no Steam. the last milestone is "final Windows build + desktop shortcut + polish";
achievements/cloud saves only if the owner still wants local versions of them.
