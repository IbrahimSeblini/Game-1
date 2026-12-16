# Progress

## Status: Milestone 0 (setup) Ã¢â‚¬â€ DONE
Done (2026-12-04):
- Standalone Claude CLI 2.1.336, Unity plugin for Claude (enabled), PixelLab MCP connected.
- Unity 6000.4.10f1 2D URP project, Input System / Test Framework / VS Editor packages, Pipeline package; VS Code set as script editor; VS Code Unity extension installed.
- Folder structure, asmdefs, smoke tests (EditMode + PlayMode pass).
- tools/: test.ps1, build.ps1, import_assets.ps1, gen_audio.py, make_placeholders.py Ã¢â‚¬â€ all ran OK; gen_audio.py unused (no ElevenLabs).
- Test build OK (Builds/Windows/Game.exe). Placeholder sprite + sound imported.
- Git repo with LFS; GitHub CLI installed.

Open items:
- [x] Pushed to github.com/IbrahimSeblini/Game-1 (merged GitHub's initial .gitignore commit, kept ours).
- [x] No ElevenLabs. Owner's PixelLab key is in `.env` as PIXELLAB_API_KEY. Audio: free licensed packs (CC0 preferred).
- [x] PixelLab: tools load; Tier 1 plan, 2000 generations/cycle (resets 2027-01-04), $0 credits. No music/SFX on Tier 1. Test sprite generated, imported, logged.
- [x] WORLD_BIBLE v2 approved (8 sectors x 5 levels = 40). STYLE_GUIDE.md written.
- Later: opening/ending dedication to the owner's father (owner writes it near the end).

## Milestone 1 Ã¢â‚¬â€ done (owner playtested: "great")
- Scene `Scenes/Level.unity`: move (WASD/arrows/stick/hold left mouse), auto-fire, one enemy type with a warned aimed shot, one-hit death, restart after 0.7 s.
- Placeholder art; no sound yet. Balance in `Data/`. Rebuild scene/prefabs: menu Game > Build Milestone 1 Level (keeps Data assets).
- 9/9 tests pass, Windows build OK. Not checked: gamepad, feel, frame rate, the built exe running.

## Milestone 2 (Complete Level 1) Ã¢â‚¬â€ done, playtested
- Earth level, ~5 min: scouts, divers, gunships; progress bar, title, pause (Esc/P/Start), level-complete screen.
- Art approved by owner: hero = round design "hero_3". Their reference photo of the show's saucer was NOT copied or uploaded.
- Enemies (PixelLab), backdrop/explosions/bullets (code-drawn). 56/2000 generations used (Milestone budget 200: 55 used).
- 60 FPS verified in the build at 2560x1440 (owner's screen), finale section: capped 60.0, 0 slow frames; uncapped ~2700.
  Re-measure: Game.exe -perftest 30 -perfout <file> -perffrom 262 [-perfuncapped].
- Rebuild: menu Game > Build Levels (keeps Data assets). Level timelines live in Data/Level0N.asset.
- Sounds/music are our own synthesized stand-ins. Owner to download Kenney "Sci-Fi Sounds" (CC0) into tools/staging/
  (the site refuses scripted downloads).
- Not checked: gamepad, menu clicks by hand, how it feels/difficulty, GC allocations.

## Owner feedback on Level 1
- Good: gameplay, difficulty for level 1, buttons work, enemy art, "good first prototype".
- Main problem: art is not harmonious. Hero looks like a sprite sliding over an unrelated background; no animation.
- Later: tweak hero size; missiles; nicer menu; sound/music/SFX at the end.

## Agreed order (2026-12-04)
1. M3 Look & feel: portrait, health bar, harmonious space art, shadows, animation (PixelLab budget 250).
2. M4 1945-style mechanics: power-ups, special attack, wingmen, levels 1-5 (5 min each), first boss.
3. M5 Money + ship upgrades. 4. Android port (Xiaomi 15T Pro). 5. Menus + sound polish.

## Milestone 3 (Look & feel) Ã¢â‚¬â€ done, waiting for playtest
- Portrait 9:16 play area (720x1280, fitted to any screen), HUD: health pips, progress bar, pause button.
- Health bar: 5 points, bullet 1, enemy body 2-3, 1.2 s blink. Drag with mouse/finger to fly. Enemies tougher.
- Level 1 is now **space** (owner rejected the ground/cloud version): orbital station + Earth at launch, two star
  depths, nebulae, asteroid belt (85-215 s), the Moon in the finale. Ships have cyan (hero) / orange-red (enemy)
  outlines and scenery is darkened, after owner feedback on readability.
- Animation: ship banking, enemy hover, engine flicker, muzzle flash, hit sparks, screen shake, drop shadows, bloom.
- PixelLab: 180 of 250 generations used this milestone (236/2000 this cycle).
- 22/22 tests pass. 60 FPS verified in the build at 1920x1080 fullscreen, Moon finale: 60.0 average, worst frame
  17.5 ms, 0 slow frames (6 s warmup); belt section 59.4 average with 3 s warmup. One stall during the first ~3 s
  after launch (before play), in fullscreen only. Re-measure: Game.exe -perftest 25 -perfout <file> -perffrom 262
  -perfwarmup 6 [-perfuncapped].
- Not checked: gamepad, phone touch, how it feels by hand.

Owner: "love the background, love everything" (M3 approved).

## Milestone 4a (Arsenal) Ã¢â‚¬â€ done, waiting for playtest
- Owner choices: M4 split in two (~250 generations total); lose 1 power per hit; Star Lance charged by kills;
  wingmen from an item, lost when hit.
- Power 1-5, wave rewards (8 power + 3 wingmen items in Level 1), Star Lance (meter, button, lightning column),
  wingmen, HUD (gold power pips, Star Lance button), shouted callouts, stand-in sounds.
- PixelLab: 30 generations (wingman, 2 items). 38/38 tests pass.
- 60 FPS in the build at 1920x1080, worst case (top power + wingmen, -perfarsenal): Moon finale 60.0 average,
  worst frame 17.0 ms, 0 slow frames; asteroid belt the same; uncapped ~1,875 FPS.
- Not checked: gamepad, phone touch, feel by hand. Star Lance button art is plain (menu polish later).

## 144 Hz (owner request): done
- Frame pacing follows the screen (vSync; on phones the target is the refresh rate). The game starts fullscreen at
  the screen's own resolution (it had stayed in a remembered 1920x1080 window).
- Build at 2560x1440 / 144 Hz, worst case (-perfarsenal, Moon finale): 144.0 average, worst frame 7.06 ms,
  0 missed refreshes; uncapped ~1,650 FPS. 38/38 tests pass.

## Milestone 4b (Sector 1: levels 2-5 and Captain Grax) Ã¢â‚¬â€ done, waiting for playtest
- One scene plays every level from `Data/Levels.asset`; content in `Scripts/Editor/SectorOne.cs`; rebuild with
  menu Game > Build Levels. Winning a level opens the next (saved); complete screen has "Next level"; the pause menu
  has a level picker (opened levels only). `Game.exe -level N` starts at level N (testing).
- Each level harder (EditMode test checks it). Enemies per minute / enemy health per minute after multipliers:
  L1 24.9 / 114, L2 29.2 / 173, L3 30.8 / 274, L4 39.3 / 413, L5 41.4 / 1265 (with the boss).
  Multipliers (health, bullet speed, fire rate) rise from 1/1/1 to 1.6/1.2/1.4 at L5.
- New: Raider (L2+, stops, strafes, 3-shot bursts, leaves), Orb mine (L3+, turning bullet rings).
  Scenery: satellite graveyard (L2), Zharuun cruiser wreck in a violet nebula (L3), the Moon and enemy outposts
  (L4), the Moon's far side with Grax's crater base (L5).
- Boss Captain Grax / Grax-Horn (L5, 158 s): 1400 HP x 1.6, flies in, 3 phases (66%, 33%) each faster and denser:
  arm-cannon fans, mouth rings and spirals, launches scouts / divers / raiders. Health bar with name, shouted
  warnings, boss music, chain explosion; its bullets and escorts vanish when it dies.
- PixelLab: 80 generations (8 calls, 10 each). 51/51 tests pass (17 EditMode, 34 PlayMode).
- 144 Hz in the build at 2560x1440 (-perfarsenal): boss fight 144.0 average, worst 7.04 ms, 0 missed (boss on
  screen, 63% health at the end); L4 finale 143.9 average, one 50 ms frame (no pool growth, no GC; not seen in the
  other L4 run); uncapped boss ~1,470 FPS. Later runs had vSync inactive ("vsync is broken" in Player.log,
  700+ FPS, even for Level 1), so they say nothing about the game: measure with the game window in front.
  PerfProbe now also reports level, level time, boss health, pool growth and each frame over 20 ms.
- Question for owner: dying in L5 restarts the whole level (2.6 min run, then the boss). Keep, or add a checkpoint
  before the boss?
- Not checked: gamepad, phone, feel and difficulty by hand, the whole boss fight played by hand.
- Owner shortcut: `Builds\Windows\Play Level 5.lnk` (Game.exe -level 5). Starting at level N also opens levels 1-N
  in the saved progress; all 5 are now open on the owner's PC. **Before the gift: reset saved progress.**
- Owner request: the pause menu offers every level (`allLevelsOpen` in Data/Levels.asset, set in SectorOne.cs).
  **Before the gift: ask the owner whether to turn it off** (GDD: levels open one at a time).

## Milestone 4c (owner playtest of L5: balance, beatability tests, giant boss) Ã¢â‚¬â€ done, waiting for playtest
- Owner: L5 "very very hard": no room to dodge, enemies with too much HP; asked for less HP or fewer enemies, tests
  that the game is humanly beatable, and a giant boss with a central hitbox.
- Cause found by the new bot test: at power 1 whole waves could not be destroyed, so no items dropped and power
  stayed at 1 (old L5: power avg 1.0, 252 enemies escaped, boss never killed in 12 min).
- Fixes: a wave of 4+ still drops its item if at most a quarter escaped (PickupConfig.waveEscapeShare); L3/L4/L5
  give their first item from an easy opening wave; L5 enemy health x1.5 (was x1.6), boss at 135 s (was 158);
  L4 thinned (orbs/raiders/gunships, 193 -> 171 enemies) so the curve stays smooth.
- Grax-Horn: new 512 px art (PixelLab, 25 generations), 1.2x scale (85% of screen width), only its glowing chest
  core is hit (radius 1.45), attacks come from the real cannon tips and mouth, bigger death blasts. 600 HP x1.5.
- BeatabilityTests (PlayMode): a bot with human limits plays all 5 levels, 2 seeds, deterministic. Must win with
  2+ health, average power 2+, and more bullets on screen than the level before. Now: pressure L1 2.0, L2 3.1,
  L3 7.9, L4 11.8, L5 12.7; every run won with 5/5; boss fight 57-59 s for the bot. Report: Logs/beatability.txt.
  The bot dodges better than a person (it takes no hits): it proves "beatable", not "easy".
- 144 Hz in the build at 2560x1440 (-perfarsenal -perffrom 134, boss alive to 22%): 144.0 average, worst 7.00 ms,
  0 missed; uncapped ~1,510 FPS. Note: -perffrom past a wave's time skips that wave (the boss too).
- 55/55 tests pass (17 EditMode, 38 PlayMode, ~5 min).
- Not checked: feel by hand, gamepad, phone.

## Milestone 4d (owner playtest: boss patterns, L5 run, boss test) Ã¢â‚¬â€ done; owner: "the boss fight is good"
- Boss: fewer bullets per attack, longer pauses. For the bot: boss fight about 30 bullets on screen (was 50), peak 86
  (was 120), tightest moment 65% free (was 55%).
- L5: 7 power items (was 8). Six, or health x1.6, left a bot run under-powered; health stays x1.5.
- Developer BOSS TEST: pause menu "BOSS" button, `Builds\Windows\Boss Test.lnk`, `-level boss` (Data/LevelBossTest).
- Unused files deleted. tools/test.ps1 no longer hangs when a test fails and output is redirected.
- Bot test passes (pressure L4 11.8, L5 13.3); EditMode 17/17. The other 38 PlayMode tests passed (last run, with 6
  items). Build OK. Boss frame cost: 1.42 ms average, 8.40 ms worst; vSync did not engage in that run, so
  144 Hz pacing was not re-verified. Do not press Play in the Editor while tests run (it breaks the run).
- Not checked: the Level 5 run by hand.

## Milestone 4e (polish: cockpit interface and title screen) Ã¢â‚¬â€ done, waiting for playtest
- Owner choices: "robot cockpit" look; code-drawn art plus a few PixelLab pieces; free retro font; title screen now.
- New: title scene (crest, hero ship, Play / levels / Quit), cockpit HUD, boss bar, Star Lance button, pause and
  level-complete screens with "Main menu". Both scenes are built by menu Game > Build Levels.
- PixelLab: 20 generations (crest, 8 icons; lock and wing icons not used yet). Fonts: Press Start 2P, Silkscreen.
- Test launches (`-level`, `-perftest`) skip the title.
- Reviewed from Editor captures at 1000x1440 (same scale as the owner's screen).
- 60/60 tests pass (17 EditMode, 43 PlayMode). Build OK; title starts with no errors in Player.log.
- Frame cost in the boss fight: 1.50 ms average, p99 3.8, one frame of 15.5 ms. 144 Hz pacing NOT verified: vSync
  does not engage in these automated runs (also before this milestone). Re-measure with the owner at the screen.
- Not checked: mouse and gamepad by hand, phone, button sounds (none yet: sound is a later milestone).

- Owner view of 4e: design and colours liked; font changed from the pixel fonts to Rajdhani (cleaner), dark plate
  behind the boss name.
- Crest 1 recoloured to the owner's colours; owner kept wings version A.
- Open: dedication text and final game name, later.

## Milestone 5 (gold, hangar, 20 upgrades) Ã¢â‚¬â€ done, waiting for playtest
- Owner choices: money + hangar + upgrades now (ally ships, new weapons later); gold counted automatically; about 20
  upgrades of my design for the owner to judge; ship look later. "Coin magnet" became an Item magnet (no coins).
- Gold: kills pay at once (kept on death), win bonus in full once, 25% on replays. Shown in the HUD, on the
  level-complete screen (+N GOLD, enemies / bonus), on the title and in the hangar.
- Hangar scene: 5 tabs (Weapon, Hull, Systems, Star Lance, Wingmen) x 4 upgrades, level pips, Now/Next, price
  button. Reached from the title and from the level-complete screen. List in GDD.
- Saved game: persistentDataPath/profile.json (+ .bak). Editor: profile-editor.json; tests: in memory;
  -perftest runs: nothing saved.
- Economy (test log): Sector 1 first clear with every enemy ~14,200 gold; all first levels 21,400; everything
  160,700 (about 11 replays of the sector, fewer once later sectors exist). Tune after the owner plays.
- 89/89 tests pass (27 EditMode, 62 PlayMode). Build OK, no errors in Player.log.
- Boss fight frame cost (top power, wingmen): 1.50 ms average, p99 3.7, worst 13.3. vSync still does not engage in
  automated runs, so 144 Hz pacing was not re-verified.
- Before the gift: delete profile.json (+ .bak) in %USERPROFILE%\AppData\LocalLow\Family\Untitled Space Shooter
  and reset PlayerPrefs, so the father starts with 0 gold.
- Not checked: buying and playing with upgrades by hand, the economy over real replays, gamepad in the hangar.

- Owner: hangar text looked "cheap in pixels". All game text now sharp (TextMeshPro, same Rajdhani font, soft
  shadow instead of the 1-pixel outline); hangar cards solid so stars no longer show through the words. No
  PixelLab: it only makes pixel fonts (owner agreed). Reviewed: hangar, title, HUD, pause, complete, intro, callout.
  Owner: "it's good" (2026-12-05).

- Owner (2026-12-05): upgrades good for now (may add or tweak later). Gold pace and all balancing: at the end,
  once the game design is finished. Saved gold from the speed test deleted.
- Developer button "+1,000" beside the hangar purse (owner request; amount in Data/Economy). Remove before the gift,
  with the BOSS TEST button.

## Milestone 6a (Sector 2, levels 6-9) Ã¢â‚¬â€ done, waiting for playtest
- Owner choices: hybrid difficulty; breakable asteroids, shield carrier, mine layer, at least 6 new enemies; art
  sample first (cap 250 generations); shield carrier A2; colours C1 (rust-orange + toxic green).
- New: breakable rocks, drone, Driller, Sower + mines, Pincer, Warden, Tumbler, Lancer. Levels 6-9 (about 5 min
  each) in `Scripts/Editor/SectorTwo.cs`. Level pickers: two rows of five.
- PixelLab: 100 of the 250 cap.
- Tests: Sector 2 is bot-played with a modest loadout (BeamDamage 2, FireRate 2, CriticalShots 1, Armour 1,
  ShockAbsorbers 1); "harder than the level before" is compared inside a sector; the enemies-per-minute rule is
  Sector 1 only (Sector 2 enemies make more in play).

- 103/103 tests pass (31 EditMode, 72 PlayMode, ~12 min). Build OK.
- Bot: won 6-9 on both seeds with 5-6 health. Bullets on screen: L6 1.2, L7 5.7, L8 6.8, L9 8.8 (Sector 1: L4 11.8,
  L5 13.3). Sector 2 threatens more with rocks, charges and beams, but may feel easy: ask the owner after playing.
- Frame cost in the build at 2560x1440 (-perfarsenal): about 1 ms average, p99 about 2.5 ms. vSync did not engage in
  these runs, so 144 Hz pacing was NOT verified. Random 100-190 ms stalls in some runs on levels 4, 8 and 9 (no pool
  growth, no GC): watch for hitches while playing.
- Not checked: levels 6-9 played by hand, gamepad.

## Milestone 6b (level 10 and Skarvo the Twin-Horn) Ã¢â‚¬â€ done, waiting for playtest and art pick
- Skarvo (GDD): each head is a separate target; the chest core is sealed until both heads are destroyed. A head
  destroyed = burnt wreck and a new phase; 3 phases. Fights with rocks (throws, rocks from the sky), horn beams,
  mines, mites, fans, rings and spirals. Boss parts, beams, phase shouts and the combined health bar are reusable for
  later bosses.
- Level 10: about 2 minutes of every Sector 2 enemy, then Skarvo at 135 s. Developer boss tests are now BOSS 1 (Grax)
  and BOSS 2 (Skarvo) in the pickers; `-level boss` = latest (the Boss Test shortcut now starts Skarvo), `-level bossN`.
- Art: Skarvo is a placeholder concept (A2 of tools/staging/skarvo/concepts.png); final 512 px art after the owner
  picks (about 25 generations). PixelLab: 130 of the 250 Sector 2 cap.
- Difficulty deferred (owner). Level 10 enemy health is x2.05 like level 9 (x2.2 left the test bot stuck at power 1),
  and its first two items come from Mite columns down the middle that can be destroyed at power 1.
- 104/104 tests pass (32 EditMode, 72 PlayMode). Bot wins level 10 on both seeds (health 5/6 and 6/6, Skarvo in 82 and
  94 s); pressure L9 8.8 -> L10 10.1. The bot runs vary a little from run to run (level 8 once failed to power up).
- Build at 2560x1440 / 144 Hz, Skarvo fight (-perfarsenal -perffrom 134): 143.8 average, worst 7.06 ms, 0 missed
  refreshes, no pool growth. PerfProbe's boss_health is now the combined health (heads included).
- Not checked: levels 6-10 by hand, gamepad.

## Milestone 6c (owner: harder Skarvo, beam look, fuller levels) Ã¢â‚¬â€ done, waiting for playtest
- Beams flare open from the emitter ("<====") and shoot out; the end fades. Warning lines taper the same way.
- Skarvo: beams keep firing while the next attack starts (horn beam + fan, both horns at once, furnace beam with
  fans). Health 820 -> 700 (bot fights were 3+ minutes); each destroyed head drops a power item.
- New enemy Cutter (L8-L10): slides in at a side edge, marks a line across, fires a beam part-way across.
  Art: enemy_cutter (PixelLab, 10 generations; 140 of the 250 Sector 2 cap).
- Rocks also come in from the sides; a belt of side rocks and drone trios runs through levels 6-10.
- Catch-up: below power 3 any wave you hit pays its item, even if some enemies got away.
- Level 10 opening is calmer (belt from 18 s, Cutters from 30 s, three Mite files down the middle with items).
- 108/108 tests pass (32 EditMode, 76 PlayMode incl. beatability). Bot wins 6-10 on both seeds; Skarvo in 159 and
  119 s, health 5/6. Pressure L6 2.0, L7 7.8, L8 8.2, L9 9.7, L10 11.1 (L7/L8 are close: earlier runs flipped once).
- Build, Skarvo fight at 2560x1440 (-perfarsenal): 0.77 ms average, p99 1.56, worst 3.94, no pool growth. vSync did
  not engage, so 144 Hz pacing is still not verified.
- Not checked: levels 6-10 by hand, gamepad.

Owner: "the boss is good like this" (6c approved).

## Milestone 6d (final Skarvo art) Ã¢â‚¬â€ done, waiting for playtest
- Owner picked A2. Final 512 px picture `Art/Sprites/boss_skarvo.png` (25 generations; Sector 2: 165 of 250).
  Heads, drill tips, claws, core and furnace mouth re-measured on it (SectorTwo.cs); beams leave the drill tips.
- The concept files boss_skarvo_concept(_outline).png are no longer used.
- 108/108 tests pass; bot wins level 10 on both seeds (Skarvo in 180 and 118 s, health 4/6 and 5/6). Build OK.
- Frame time, Skarvo fight at 2560x1440 (-perfarsenal), 4 runs: two clean (worst 3.8 ms, 0 missed), two with a few
  20-48 ms stalls (no pool growth, no GC; twice near level time 161 s, when the second head falls). Level 9 control
  clean. Cause not found; to profile with a development build if the owner sees hitches.
- Not checked: the fight by hand.

Owner agreed; the concept files were deleted (2026-12-05).

## Milestone 7a (Sector 3, levels 11-12) Ã¢â‚¬â€ done, waiting for playtest and art check
- Owner choices (2026-12-05): 8 new enemies; shatter crystals and mirror shields; cap 250 generations; colours B
  (deep crimson armour, gold trim, pink crystal); Mirrorback C12 (redrawn in B); crystal K5.
- Art for all 8 enemies, the crystal, the ruby planet and 4 crystal formations (PixelLab, 135 of the 250 cap).
  My picks from `tools/staging/sector3/sheet_*.png`, swappable by label: Mirrorback M12, Glint G13, Needler N7,
  Bladewing W3, Spinner S1, Pylon P2, Geode E9, planet R1, formations F1-F4.
- Built: shatter crystals (big ones split in two; every crystal bursts into shards), Glint (swaying darts, divers),
  Mirrorback (its mirror sends your shots back as shards; it can be hurt only while it opens to fire), Needler (its
  line follows you, locks, then a fast needle flies down it). Level 11 "the crystal fields", level 12 "the mirror
  lines" (`Scripts/Editor/SectorThree.cs`). Level pickers have 12 levels plus BOSS 1 and BOSS 2.
- Bladewing, Spinner, Pylon and Geode have art only (7b).
- 113/113 tests pass (33 EditMode, 80 PlayMode). Bot (loadout BeamDamage 3, FireRate 3, CriticalShots 2, Armour 2,
  ShockAbsorbers 1) wins 11 and 12 on both seeds with 7/7 health: may be easy. Pressure L10 11.0, L11 8.7, L12 12.8.
- Frame time at 2560x1440 (-perfarsenal): about 1 ms average. Some runs of levels 10 and 12 have 20-46 ms stalls (all
  main thread, no GPU wait, pool growth or GC); level 9 was clean. Every run where vSync engaged (level 12 finale,
  level 4) had 0 missed refreshes. Not proven: the stalls may come from running uncapped at ~1000 FPS with the
  Editor, Discord and Chrome open. PerfProbe now names the main-thread and GPU-wait time of each stall.
- Not checked: levels 11-12 by hand, gamepad.

## Milestone 7b (levels 13-14, crystal snakes, six more enemies) Ã¢â‚¬â€ done, waiting for playtest and art check
- Owner request: enemy snakes (trains of about 15) and two more unique enemies in this sector.
- Snakes: a head (fires fans) and 14 wagons on one winding path, three paths (S curves down the screen, back and
  forth across the top, a loop), mirrored when sent from the right. In levels 11-14 (6-8 trains per level).
- New enemies: Bladewing (marks a lane at your height, dashes across twice, drops shards), Spinner (turning crystal,
  spiral of shards), Mirror pylons (two pylons, a pale mirror wall between them; destroy one and it falls), Geode
  (grows crystals, bigger rings the longer it lives), and my two: Phantom (fades out, can be hit only while it is
  there; a glint shows where it will appear) and Mortar (marks a circle under your ship, drops a crystal bomb on it;
  killing it cancels the bomb). Level 13 "Blades and spinners", level 14 "The pylon lines".
- Art: snake head H13, wagon W6, Phantom F13, Mortar M11 (PixelLab, 40 generations; Sector 3 total 175 of 250).
  Sheets in tools/staging/sector3/sheet_{head,link,phantom,mortar}.png: swap by label.
- Level picker now has four rows (buttons a little shorter).
- Tests, Sector 3 only (owner: older sectors are not rerun; see CLAUDE.md): 33 EditMode, 10 Sector 3 PlayMode (6 new),
  bot on levels 11-14 wins both seeds (level 14 with 4/7 health). Pressure L11 8.8, L12 14.6, L13 16.1, L14 22.2.
  The bot test is now one test per sector (`-Filter BeatsSector3`). The earlier full run (levels 1-14) passed except
  one pressure check on level 13, which was tuned afterwards; levels 1-10 were not changed.
- Bullet pool prewarm 80 -> 160 (spirals: level 14 grew its pool mid-level; now 0 new objects).
- Build at 2560x1440 / 144 Hz (-perfarsenal), levels 13-14 busy parts: 144.0 average, worst 7.07 ms, 0 missed
  refreshes, no pool growth (vSync engaged in these runs).
- Not checked: levels 13-14 by hand, gamepad. Level 13 pressure is only about 1.5 above level 12 (bot runs vary).

## Milestone 7c (level 15 and Commander Ruvane) Ã¢â‚¬â€ done, waiting for playtest and art pick
- Ruvane, the Crimson Mantis (GDD): two scythe arms, each its own target; the crescent core is sealed while an arm
  stands. Arms sweep pink beams (outward, both at once = the scissor; inward once one arm is down). The warning
  line travels the path and comes back to where the beam starts. With both arms gone a mirror closes over the core
  (silver: shots come back as shards) and opens (pink: hit it) in turn. Each arm drops a power item.
- Level 15 "Ruvane's citadel": 2.5 minutes of every Sector 3 enemy (5 snakes), Ruvane at 150 s. BOSS TEST 3 in the
  pickers (15 levels + 3 boss tests); `-level boss3`.
- Shared code changed: BossBrain (beams by a part can sweep; a BossMirror can seal the core), ColumnWarning (knows
  the wedge a sweep covers), ProceduralArt.Beam (colour choice), SectorTwo.BeamObject made internal, the test bot
  avoids a sweep's whole wedge (same as before for beams that do not sweep). Grax and Skarvo do not sweep and have
  no mirror, so they should be unchanged, but their tests were not rerun (owner rule).
- Level 14: one Bladewing fewer at 208 s (the bot sometimes won with 1/7 health there).
- Art: placeholder concept B3 `Art/Sprites/boss_ruvane_concept.png` (30 generations; Sector 3: 205 of 250). Owner
  to pick from tools/staging/ruvane/concepts.png (A1-A4, B1-B4); final 512 px art = 25 generations.
- Tests, Sector 3 only: 34 EditMode (1 new), 13 Sector 3 PlayMode (3 new: sweep and wedge, arm drops power, mirror
  blocks/reflects then opens). Bot wins 11-15 on both seeds; Ruvane in 189 and 306 s (health 4/7, 5/7). Pressure
  L11 9.0, L12 14.2, L13 15.7, L14 17.6, L15 26.9. SectorTests picker counts updated (15 + 3) but not run.
- Tuning found by the bot: the beam used to snap back to its start after the warning swept away (most hits); a
  Bladewing summon could not be dodged while a beam cut off a side (removed); a weak ship took 12 minutes on
  Ruvane (health lowered: arms 140, body 240).
- Build at 2560x1440 / 144 Hz (-perfarsenal): level 15 busy part 143.8 average, worst 8.3 ms, 0 missed; Ruvane
  fight 143.8 average, p99 7.1 ms, worst 13.4 ms (one hitch as measuring began, 2 missed) and 10.7 ms (1 missed).
  One pool grew by one object in level 15.
- Not checked: level 15 by hand, gamepad, Sector 1-2 tests.

## Milestone 7d (owner: Ruvane 20 % faster, final art B3) Ã¢â‚¬â€ done, waiting for playtest
- BossConfig.attackRate: rests and volley gaps divided by it (warnings unchanged). Ruvane 1.2; Grax and Skarvo 1.
- Final art `Art/Sprites/boss_ruvane.png` (owner: pick from B1-B4; B3 chosen, 512 px, 25 generations; Sector 3:
  230 of 250); points re-measured. The concept files boss_ruvane_concept(_outline).png are no longer used.
- Tuning by the bot: the new fists are smaller, so arm hit zones are a bit larger than the fist (34 px); mirror
  open 2.6 s / closed 2.2 s; body 220. Level 14: two Geodes at 274 s instead of three. Level 15: the Spinner pair
  moved from 56 s to 82 s (a weak start there sent the bot to Ruvane with no power).
- Tests, Sector 3 only: 34 EditMode, 13 Sector 3 PlayMode, bot wins 11-15 on both seeds; Ruvane in 108 and 104 s
  (health 6/7, 7/7). Pressure L11 9.0, L12 14.4, L13 15.8, L14 17.0, L15 24.3.
- Build at 2560x1440 (-perfarsenal), after a PC restart: vSync did not engage (about 650 FPS uncapped, 1.5 ms
  average, p99 3.8 ms) and 26-29 stalls of 16-20 ms per 40 s, in the Ruvane fight and in level 15. Before the
  restart the same runs engaged vSync with 0-2 misses. Nothing in rendering changed; not proven why.
- Not checked: level 15 by hand, gamepad, Sector 1-2 tests (owner: not needed).

## Milestone 8a (Sector 4 art, levels 16-17) Ã¢â‚¬â€ done, waiting for playtest
- Owner picks: bone-white armour, black joints, ghost-green lights; decoys, webs that slow you, revenants; 10 new
  enemies + snakes, art cap 250; more planets and variety in the backgrounds. Plan in GDD (Sector 4).
- New: Wisp (fodder), Bone Hound (breaks into a ring of bone shards, then rises once as a ghost that fades in
  untouchable and lunges; the ghost bursts too), Weaver (crosses low from a side spinning a web strand: half speed
  while touching it, strand lingers 5 s), Mirage (two flickering copies that also fire; only the real one has a
  shadow and can be hit), bone snakes (3 paths). Level 16 Wisp + Hound + snakes, level 17 adds Weaver + Mirage.
- Backgrounds: Red Ghost planet, bone moon, ringed giant, fissured black moon, ice world, skull-ship wrecks, green
  and blood mist; each level its own mix.
- Shared code (Sector 1-3 tests not rerun, owner rule): PlayerMovement.SlowScale (webs only); DiverMovement keeps
  diving down if it has nowhere to aim; EnemySpawner prewarms web strands; snake builder reused (Sector 3 snake
  prefabs and data rebuilt byte-identical).
- Art: 95 of 250 generations (logged in ASSET_LOG); sheets in tools/staging/sector4.
- Tests, Sector 4 only: 35 EditMode (1 new), 4 Sector 4 PlayMode (new), bot wins 16-17 on both seeds (health 4/7
  and 7/7 on L16, 4/7 and 6/7 on L17). Pressure L16 8.8, L17 10.2 (first try 2.4 / 5.3: hound bursts added, Wisp
  fires sooner, Weaver fires a fan of 3). SectorTests picker counts updated (17 + 3) but not run.
- Build at 2560x1440 (-perfarsenal, from 200 s): vSync again not engaged (about 780 FPS, 1.3 ms average, p99 3.7
  ms); 5-7 missed refreshes per 40 s from 1-2 stalls of 44-49 ms with only 2-3 enemies alive. No pool grew.
- Not checked: levels 16-17 by hand, gamepad, Sector 1-3 tests.

## Milestone 8a2 (owner, after playtesting 16-17: harder, keep moving, 2 disk throwers, more snakes) Ã¢â‚¬â€ done
- Slinger (hovers, throws a small spinning disk at the ship) and Harrower (crosses high, drops disks down to the
  ship's height). The disk bursts into 4 small pieces (X / +) that fly off their own ways like ordinary shots; a
  disk that hits the ship does not burst. Data: DiskConfig SlingerDisk / HarrowerDisk. (First version: bomblets that
  skid out, mark a spot and explode in a big circle; owner asked for pieces that fly off instead, difficulty kept.)
  (The name Sower was taken by Sector 2's enemy.)
- Bone snakes: two new paths through the ship's space (BoneLow sweep, BoneZig down the whole screen), 15-16 per
  level, some two at once; the bone head fires sooner and more often (tuneHead hook; Sector 3 snakes unchanged).
- Harder: Wisps fire a double shot, hounds dive faster and burst into 8 shards, Mirage fires every 2.6 s, L16
  Hard(3, 1.5, 2.1), L17 Hard(3.1, 1.53, 2.15) and 2 more Wisps per L17 swarm.
- Shared code (Sector 1-3 tests not rerun, owner rule): EnemySpawner prewarms bomblets; the test bot also keeps out
  of bomblet marks (circle list refactored, same result without bomblets); SerpentPrefabs overload (Sector 3 snake
  data and prefabs rebuilt unchanged).
- Art: enemy_slinger, enemy_harrower, bullet_disk, bomblet (40 generations; Sector 4: 135 of 250).
- Tests, Sector 4 only: 35 EditMode, 7 Sector 4 PlayMode (3 new), bot wins 16-17 on both seeds (health 6/7, 5/7 on
  L16; 5/7, 6/7 on L17). Pressure L16 16.6, L17 17.1 (8a: 8.8 / 10.2; tuned in 4 bot runs).
- Build at 2560x1440 (-perfarsenal, from 200 s): L17 vSync engaged 145 FPS, p99 7.0 ms; L16 uncapped 362 FPS;
  each 2 missed refreshes from one 37-39 ms stall (cause still unknown). One pool grew by one object in L16.
- Not checked: levels 16-17 by hand, gamepad, Sector 1-3 tests.

## Milestone 8b (levels 18-19) Ã¢â‚¬â€ done
- Six new enemies, all from existing parts where possible: Gravecaller (enemies killed near it rise once as Wraith
  ghosts; Necromancy), Banshee (2 rings with a gap that twists; RingWail), Derelict (sleeps, wakes within 5.5 units and
  fires 3 rings; WreckWake), Widowling (drops on a thread over the ship, hangs 3.6 s, climbs; ThreadDrop), Hexer
  (slow homing curse orb that can be shot down, then bursts; HomingMovement + MineLayer), Ossuary (launches Wisps;
  breaks into 3 Wraiths; Launcher + SplitOnDeath). L18: Gravecaller, Banshee, Derelict. L19: Widowling, Hexer, Ossuary.
- Balance (bot, 5 min per run): the disk change (533416e) had made L16-17 harder for the bot (never measured after
  it): pieces slowed 5.2 -> 4.4, L16/L17 finales lose a few Slingers/Harrowers. L18 big spikes trimmed. L19 opening
  swarms as first built, more Wisps/Hounds after 160 s. Bot wins all of 16-19 on both seeds (lowest health 3/7);
  pressure L16 16.6, L17 20.9, L18 26.9, L19 28.6.
- Shared code (Sector 1-3 tests not rerun, owner rule): EnemySpawner prewarms ghosts and launched Wisps; SerpentPrefabs
  overload (Sector 3 data unchanged). Picker test counts updated for 19 levels, not run.
- Art: 7 sprites (70 generations; Sector 4: 205 of 250); about 45 left for the L20 boss.
- Tests, Sector 4 only: 35 EditMode, 14 Sector 4 PlayMode (7 new), bot BeatsSector4 passes.
- Build at 2560x1440 (-perfarsenal, from 200 s): L18 / L19 p99 2.8 / 2.9 ms, worst 5.4 / 4.9 ms, 0 missed refreshes
  (uncapped ~900 FPS; vSync not engaged), 0 pool growth.
- Not checked: levels 18-19 by hand, gamepad, Sector 1-3 tests, picker tests.

## Milestone 8c (level 20 + Queen Mireth) Ã¢â‚¬â€ done, bot not fully confirmed
- Mireth (GDD): new kinds of attack, not a top-line boss. Descend (BossDescent: crosses over the ship, marks its
  column, drops to mid-screen, rings, climbs back), Shuffle (BossDecoys: mist, two see-through copies at the other
  hanging spots that echo her attacks), Web (BossWebs, reusing WebStrand). 420 HP, attacks 1.15x (both above Ruvane).
  No parts, so BossConfig.phaseReward drops power at each new phase (without it the bot's fights ran 450-600 s).
- Level 20: everything from Sector 4 + 6 snakes, Mireth at 150 s. BOSS TEST 4 in the picker (5 rows now).
- Balance: bot results vary between rebuilds with unchanged data; L17 and L19 sit near the 2/7 line. Eased L17
  finale, L18/L19 ring waves and clusters, Harrower interval 1.1 -> 1.4 s. Last full run: one pass and one fail
  (L19 seed 2 died); final data: seed 1 only (all won, lowest 2/7 on L17 and L20), then stopped (owner).
  Pressure (last full run) L16 17.0, L17 17.5, L18 24.4, L19 25.8, L20 32.8.
- Shared code (Sector 1-3 tests not rerun, owner rule): BossBrain (Steered/AnchorX, echo volleys, phaseReward),
  BossMirror (ISealsCore), EnemySpawner prewarms boss webs; picker, pause and title layouts. Picker test updated for
  24 buttons, not run.
- Art: boss_mireth_concept (15 generations; Sector 4: 220 of 250); concepts in tools/staging/mireth/.
- Tests, Sector 4 only: 36 EditMode, 16 Sector 4 PlayMode (2 new) pass; PlayMode not rerun after the last wave edits.
- Build at 2560x1440 (-perfarsenal): L20 110-150 s and Mireth (phases 1-2, to 50%) both 144.0 FPS, worst 7.07 ms,
  0 missed refreshes; L20 one pool grew by one object. Phase 3 not measured.
- Title screen moved up so Quit fits at 16:9 (checked by capture); pause menu fits.
- Not checked: L20/Mireth by hand, gamepad, Sector 1-3 tests, picker test, a second bot run on the final data.

## Milestone 8d (final Mireth art, C3) Ã¢â‚¬â€ done
- Final art `Art/Sprites/boss_mireth.png` (owner: C3; 512 px, 25 generations; Sector 4: 245 of 250), drawn at 0.8x so
  she is as big as the concept (11.7 units wide). Points re-measured; the core (hit circle) sits where it was (3.5
  units above her centre, same radius), so the fight plays the same. boss_mireth_concept(_outline).png are no longer
  used (not deleted: owner to decide).
- Tests, Sector 4 only: 36 EditMode, 16 Sector 4 PlayMode pass. Bot not rerun (hit area unchanged).
- Captures: at rest, marked column with drop and webs, copies (pale green) beside the real one (bone-white). At rest
  her dome is partly under the boss name bar, as with the concept (same hover height).
- Build at 2560x1440 (-perfarsenal), Mireth to ~50%, 3 runs: 143.7-143.8 FPS; 0, 1 and 3 missed refreshes (one 14 ms
  frame as she arrives; two 39-56 ms main-thread stalls, no GC, no pool growth: like the unexplained 8a stall).
- Not checked: L20/Mireth by hand, gamepad, Sector 1-3 tests, picker test.

## Milestone 9a (Sector 5 art + levels 21-22) Ã¢â‚¬â€ done, one bot rule fails
- Owner playtested L20 and Mireth: "all is good". Sector 5 = Zharuun's frontier, boss Admiral Blaki (owner's drawing,
  GDD). Owner agreed to samples B1 (Blaki, for 9c/9d), D12, R14, P4 and orange enemy shots.
- Art for all 10 saucers, the throne world, dock and beacon is imported (200 generations; 769 left until 2027-01-04).
  Only Disklet, Raptor, Beamer, Tractor and the convoys are in the game; the rest come with 9b.
- New: TractorBeam (drags the ship up a warned cone; PlayerMovement.Drag). Throne world bigger in L22 than L21.
- Picker: 8 columns (room for 40 levels), boss tests now labelled "B 1".."B 4" (checked on the title capture).
- Bot (upgrades 5/4/3/3/2): wins all 4 runs with 6-7 of 8 health, but FAILS "each level harder": bullets on screen
  L21 20.5, L22 18.2. Stopped after two tuning rounds (L22 died at the harder setting, 28.5). L22 adds lasers and
  the pull, which that number does not count. Owner's playtest decides.
- Tests: 37 EditMode, 3 Sector 5 PlayMode pass.
- Perf at 2560x1440: NOT confirmed. Two runs each of L21 and L22 did not hold the 144 Hz lock (average 417-1484 FPS,
  likely window not in front). p99 up to 7.04 ms, but main-thread stalls of 20-47 ms (0-15 missed refreshes, no GC,
  no pool growth). Measure again in 9b with the owner at the PC.
- Shared code (older sector tests not run, owner rule): PlayerMovement, SectorTwo (constants), ProceduralArt,
  LevelBuilder, picker layout. Picker tests updated to 22 levels (one was stale since 8c), not run.
- Not checked: L21-22 by hand, gamepad, Sector 1-4 tests and bot.

## Milestone 9a2 (richer Sector 5 backdrop; owner: "I want to see more stuff") Ã¢â‚¬â€ done
- Owner playtest of L21-22: "the level is good". Added carrier, shipyards, jump gate, floating cities, emperor
  monument, wreck, moons and drifting clutter (80 generations); a structure passes about every 15 s
  (`SectorFiveScenery.cs`). Checked by captures at 6 moments. Deleted the unused boss_mireth_concept images (owner).
- Frame rate with the new scenery: not measured yet (do it with 9b).

## Milestone 9b (levels 23-24) Ã¢â‚¬â€ done, awaiting playtest
- L23 "The wreck fields": Probe, Blinker, Hatcher. L24 "The admiral's anchorage": Gate, Bulwark, Orbiter. All 10
  saucers are now in (names provisional). New: GateFence (warned laser fence; Autopilot avoids it), OrbitGuard +
  OrbitDrone. Reused: PhantomBlink, SplitOnDeath, DiverMovement, ShieldAura. Throne world 0.74 / 0.82.
- Shared code: EnemySpawner prewarms gate partners and orbit drones (older sector tests not run, owner: no need).
- Bot: wins all 8 runs of L21-24 (3-6 of 8 health). Bullets on screen L21 21.1, L22 17.3, L23 20.3, L24 24.8: only
  the known L21->L22 rule fails (L21-22 left as the owner approved them).
- Tests: 37 EditMode, 7 Sector 5 PlayMode pass. Picker tests updated to 24 levels, not run.
- Perf at 2560x1440: still NOT confirmed (L23 950, L24 1308 average FPS: the 144 Hz lock did not hold, probably the
  game window was not in front). Stalls of 22-42 ms, no GC, no pool growth. Measure with the PC left alone.
- Not checked: L23-24 by hand, gamepad.

## Milestone 9c (level 25 + Admiral Blaki) Ã¢â‚¬â€ built, bot does NOT beat Blaki yet
- Owner went straight on from 9b (no L23-24 playtest note). Blaki (GDD): concept B1 at 4.1x; core = red hub centre,
  always open (new BossConfig.partsArmourCore, default on for older bosses); 2 laser cannons (parts, sweeping beams,
  power drop); 3 long guns; rim-port broadsides; his tractor (new BossAttackKind.Tractor + BossTractor; TractorConfig
  .Catches shared with TractorBeam). All 10 saucers launched from 2 hangars; hover types use "...Escort" prefabs
  that stop below his hull; Raptors use a hangar run. BOSS TEST 5 in the picker. 480 HP + 2x36.
- Shared code (older sector tests not run, owner: no need): BossBrain, BossConfig, TractorBeam. Picker tests
  updated for 30 buttons, not run.
- Found: a boss's attack rate is multiplied by its level's fire rate (2.95 in L25 vs 2.3 in L20), so Blaki's own
  rate is 0.95 (effective 2.8 vs Mireth 2.65); the data test now compares effective rates.
- Bot (3 tuning rounds, then stopped): L21-24 won; L25 dies to Blaki after 89 s and 139 s (boss-fight bullets avg
  ~54, Mireth's ~36). Pressure L21 20.5, L22 21.6, L23 20.9, L24 21.9, L25 25.7 (the L22-L24 order varies by run).
- Tests: 38 EditMode, 9 Sector 5 PlayMode pass.
- Perf: NOT measured (lock not held; the run ended with no boss alive, so the fight was not captured).
- Not checked: Blaki by hand, picker with 30 buttons, gamepad.

## Milestone 9e (owner: Blaki is good; 5 new hangar upgrades, one buys shields) Ã¢â‚¬â€ done
- One per tab, so each tab has 5 cards (cards 104 px tall, 110 apart): Power guard (Weapon), Energy shield (Hull),
  Field repairs (Systems), Wide strike (Star Lance), Rapid wingmen (Wingmen). Enum values appended (saves safe).
- Energy shield: PlayerHealth.Shields; a blocked hit costs no health or power, raises Blocked (not Damaged) and
  gives the usual short safe time. ShieldBubble shows one honeycomb ring per shield, a burst per block; "SHIELD!"
  callout and a synthesized sound. Callouts also for "POWER HELD!" and field repairs.
- Hybrid difficulty: shields count 1 health point each, field repairs 0.5 (BalanceConfig), Wide strike joins the
  Lance weight.
- Shared code (ship parts; nothing changes until the upgrades are bought): older sector tests not run (owner).
- Tests: 38 EditMode, 15 Upgrade (5 new) and 5 Hangar PlayMode pass.
- Not checked: perf (one small sprite object added); gamepad in the hangar's 5th card; the new upgrades by hand.

## Sector 5 shot 20 % smaller (owner) Ã¢â‚¬â€ done
- SaucerShot only (all saucers and Blaki): hitbox radius 0.15 -> 0.12, sprite 20 -> 16 px. 38 EditMode, 9 Sector 5
  PlayMode pass. Not rerun: the bot.

## 9d (final Blaki art F2, owner pick; tractor 15 % stronger) Ã¢â‚¬â€ done, awaiting playtest
- Art/Sprites/boss_blaki.png at 1.2x (disk ~11 units); positions redone in SectorFiveBoss (core, 3 guns, 2 box
  cannons, hangars, 10 rim ports as before, antenna light on the mast). BlakiTractor pullSpeed 3 -> 3.45.
- Checked in captures (alignment, beam, lasers' start). 38 EditMode, 9 Sector 5 PlayMode pass.
- The top of the dome and antenna sit behind the HUD and boss bar (same hover height as before).
- Blaki's concept picture and its outline deleted (owner). Owner: "I love the rest".
- Not checked: bot, perf (owner at the PC; still unconfirmed since 9a), the new pull strength by hand.

## Milestone 10a (Sector 6 art samples) Ã¢â‚¬â€ waiting for the owner's picks
- Owner 2026-12-07: Sector 6 = The Dark Moon, boss Al-Sahn Goda Goda (owner's drawing, replaces Ozrak; no other
  enemies in his fight), 10 new UFO-disk enemies, throne world closer, more planets; grab = 1 health + short throw;
  fists/drill stun and regrow; no art budget limit. Design in GDD.
- Sheets in tools/staging/sector6: sheet_goda (G1-G4), sheet_grabber (G1-G16), sheet_driller (D1-D16),
  sheet_moon (M1-M4). 45 generations (Sector 6 so far: 45).
- Owner: Grabber G1, Driller D1, shots red, moon M2 but cleaner (no skulls, no red tubes); boss: add the bottom
  from drawing 2 (light-blue base with slits, red dome) and open hands. Redraws: sheet_goda_2 (G1-G4, from G1 +
  drawing 2), sheet_moon_2 (M1-M4, from M2). 25 generations (Sector 6: 70).

- Owner: "I agree with you go ahead" (Goda concept G3, moon M2 redraw).

## Milestone 10b (Sector 6 art, levels 26-27) Ã¢â‚¬â€ done, awaiting playtest
- Art: 10 enemy disks + claw, rocket, flail ball; Dark Moon, 2 gas giants, 4 ice moons, 2 forts, 2 rails, warship,
  radar, 6 clutter props (190 generations; Sector 6: 260). Red shot GodaShot (same size as SaucerShot).
- New code: CorkscrewMovement (Bolt), GrabClaw (Grabber; PlayerMovement.Held, PlayerHealth.Recover/CanBeHurt public),
  RamMovement (Driller), RocketFuse (Rocketeer's rockets via Launcher). Data in Data/ (BoltSpiral, GrabberClaw,
  DrillerRam, RocketFuse, ...). SectorSix + SectorSixScenery builders.
- Skies: throne world 0.98 (L26), 1.08 (L27) vs 0.9 in L25; the Dark Moon under the ship; 6 planets per level.
- Shared code touched: PlayerMovement (Held, off unless caught), PlayerHealth (Recover); older sectors' tests not
  rerun (owner). Level-count tests updated to 27 levels / 32 picker buttons.
- Tests: 39 EditMode, 6 SectorSix PlayMode, 2 LevelPicker pass. Bot (Sector 6 upgrades: beam 5, rapid 5, crit 4,
  armour 3, absorbers 3): all 4 runs won, health 5-8/8; pressure L26 7.9, L27 12.0 bullets.
- Balance after the first bot run (L26 seed 2 stuck at power 1; L27 too calm): Bolt 5 -> 4 HP, spiral 1.6 -> 1.3;
  the Rocketeer also fires a 5-shot spread (its bay glows before a launch); a Grabber in every L27 cycle.
- Not checked: perf (owner's PC), the hold feel by hand, gamepad/touch while held.

## 10b harder (owner: L26-27 felt too easy next to Sector 5) Ã¢â‚¬â€ done, awaiting playtest
- Before: health/min 1532, 1749 and bot bullets 7.9, 12.0 (Sector 5 L24 1988 and 21.9, L25 25.7). The "harder than
  the level before" checks only looked inside a sector, so the drop passed. Now SectorSix_IsNoEasierThanSectorFive.
- More Bolts, the heavier saucers earlier and in pairs, the Driller throws shot rings (contact 3 -> 2), more power
  items, tighter Bolt spiral (0.9), one rocket pair at a time. The claw's line now stays while the claw flies.
- Now: health/min 2016, 2032; bot bullets L26 22.1, L27 24.1.
- Bot (last run): L26 won both (health 4, 5 of 8); L27 won one (4), lost one at 103 s stuck at power 1, so the
  Sector 6 bot test FAILS on that run. Its results swing a lot from run to run (a ship that loses power early snowballs).
- Tests: 40 EditMode, 6 SectorSix PlayMode pass. Not rerun: older sectors, LevelPicker; not checked: perf.

## Milestone 10c (levels 28-29, clearer Dark Moon, moon launches) Ã¢â‚¬â€ done, awaiting playtest
- Owner: add the remaining levels, say when it's time for the boss; the moon looked cheap; some enemies should come
  out of it, tiny and growing.
- Dark Moon redrawn at 512 px (was 256 stretched), with a launch hatch (75 generations; Sector 6: 335).
- Moon launches: MoonLaunches + MoonLaunchConfig (Data/MoonLaunch), Wave.fromMoon, in L26-29. They leave early so
  they arrive at the wave's time, near the top edge (arriving lower made the bot lose every L26-27 run).
- Six saucers: RicochetMovement, RepairBeam (Enemy.Heal), Lander (EnemyConfig.onlyWhileHolding), FlailSwing,
  JamField (PlayerWeapon.Jam; wingmen too), ShockwaveSlam.
- Health/min L26-29: 2016, 2032, 2335, 2608 (Sector 5 L24: 1988).
- Shared code touched: LevelDirector, LevelDefinition, Enemy, EnemyShooter, PlayerWeapon, Wingman, Callouts. All are
  off unless a Sector 6 thing uses them; older sectors' tests not rerun (owner).
- Tests: 41 EditMode, 13 SectorSix PlayMode, 2 LevelPicker pass. Bot (last run): 6 of 8 won (lost L27 once at 280 s,
  L29 once at 268 s), so the Sector 6 bot test FAILS; bullets L26 23, L27 21, L28 25, L29 30. Runs swing a lot.
- Not checked: perf (owner's PC), play by hand, gamepad/touch, the new sounds mix (no new sounds).

## Milestone 10d (level 30 + Al-Sahn Goda Goda) Ã¢â‚¬â€ done, owner approved the boss (2026-12-08)
- Boss built from the owner's design (Editor/SectorSixBoss.cs, runtime Goda*.cs): hands fly out on armoured arms to
  grab (no control, 1 health squeeze, short throw down, then the blink), the drill flies free at the ship and curves
  back, the clap, rocket heads that regrow, band-light fans and dome rings. Hands and drill can be shot limp; they
  regrow. No other enemies in his fight; his fleet ends ~14 s before he comes. 3 phases; each drops a power item.
- Owner notes mid-build, done: name alone ("AL-SAHN GODA GODA"), body bigger (scale 3 -> 3.7, hover 4), arms of
  tiled armoured segments with shoulder ball and wrist cuff (eased launch, slows into home), drill on no arm.
- Found and fixed: a hand that missed flew off screen and was cleared for good; hands now stop at the edge.
- Shared code: Enemy (IKnockOut, Defeated), BossBrain (IBossAttack moves), BossConfig (4 kinds), EnemySpawner
  (IBringsEnemies), BossHealthBar/BossCallouts (no machine name: pilot name alone). Off for older bosses; their
  tests not rerun (owner).
- Boss health 700 -> 2200 after the bot killed him in 34 s; now 118 s and 140 s fights, both won (health 5, 2).
- Tests: 42 EditMode (before the health change), 20 SectorSix PlayMode (7 new Goda), 2 LevelPicker pass. Bot test
  FAILS: L27 died once (244 s), and L30's fleet part has fewer bullets than L29 (25.7 vs 29.4). Not tuned (owner
  asked to stop testing). Not checked: perf, by hand, gamepad. Art is placeholder (cut from concept G3) until 10e.
- Owner round 2: hands and drill now dock in sockets on his rim (wrist/collar on the socket, almost no sway);
  a hand's empty socket stays on his body while it is out. Faster: attack rate 0.95 -> 1.2, shorter warnings
  (grab 0.8, drill 0.7, clap 0.9 s) and pauses, faster reel-back (19), drill back (17), heads regrow after 3.5 s.
  Only the 7 Goda tests rerun (pass); bot not rerun (owner: no long tests), so his fight length is not measured.
- Owner round 3: arms like concept G3 (godb3_grid.png): the four steel-blue tubes cut from the concept sit on his
  body (tools/staging/sector6/cut_sleeves.ps1), hands rest on their ends where the concept has them, the arm that
  stretches out is a plain tube in the same colours (segment plates, shoulder balls and cuffs removed). Throw: the
  hand swings through and flings the ship 8 units down and to the side with more room, then goes home. Cooldowns
  30 % shorter again: attack rate 1.7, reel 25, drill back 22, heads regrow after 2.5 s. Warnings unchanged.
  7 Goda + 42 EditMode tests pass; bot not rerun (owner).
- Owner round 4 ("hands and drill feel disconnected"): found his body picture bobs and breathes (Hover) while the
  limbs followed only his centre, so they slid against the tube ends; limbs now rest on the picture itself (GodaArms
  body, GodaLimb anchor), no idle sway, and breathe with it. All red outlines sit under every picture, so his whole
  shape has one glow (it used to cross each wrist). Phase 1 pauses 0, and an attack now ends as its limbs head home
  (grab, clap, last drill rush), so the next one starts at once. 8 Goda tests pass; bot not rerun (owner).
- Owner: deleted the unused goda_arm, goda_shoulder, goda_cuff pictures; keep the red glow outline on the boss.

## Milestone 10e (final Goda Goda art) Ã¢â‚¬â€ done, owner approved (2026-12-08)
- Owner picked concept C2 (cand/godc_2.png, 512 px). tools/staging/sector6/cut_godc.ps1 cuts it into body (head
  sockets dark, sphere filled under the wings), 2 heads, 2 wings, 4 tubes, 3 hands, drill; drill_frames.ps1 makes
  4 spin frames (grooves slide down the cone). New fist (PixelLab, 10 generations), mirrored per hand; the hand's
  glow swaps to the fist's shape while it squeezes (GodaLimb outline/closedOutline).
- Drawn at scale 1.0 (same size as before: GodaSize 3.7 x G3), hover 4 -> 4.4; red glow 7 px (Outline width option,
  BossLook.OutlineWidth; other sprites keep 2 px). Wings beat about their roots (WingFlap, GodaWings config).
  Procedural drill removed. Shared code: LevelBuilder.Outline/BossPrefab and ProceduralArt.Outline (default unchanged).
- Owner: no tests this time; compiled with no errors and rebuilt only. Not checked: tests, bot, perf, gamepad.

## Milestone 11a (Sector 7 art samples) Ã¢â‚¬â€ done; owner picked R1, kept the enemies as they are, sky S3
- Owner 2026-12-09: Sector 7 boss = Admiral Minos from the owner's drawing (replaces the Morgaths); throne world as big as
  possible by L35 (Sector 8 is fought in its atmosphere); 10 new enemies of my design. GDD Sector 7, WORLD_BIBLE.
- Samples in tools/staging/sector7: sheet_minos (M1-M4, my pick M1), sheet_fleet (E1-E16: 10 enemies + 6
  alternates), planet_mockup (old 512 px planet at L31-35 sizes: blocky past ~2x), sheet_sky (close-up skies S1-S3).
- PixelLab: 53 generations (25 wasted on a close-up planet that came out as a floating city). 166 left until
  2027-01-04, and Sector 8 still needs art: keep using the cheap tools (64 px object packs, Pixen at 1 generation).
- Known: Crane sample has truck wheels (needs a space version); Hornlet b points up (flip).
- The owner then made Minos in PixelLab (top-down, head at the bottom, magenta/yellow spotted shell, green
  tentacles; owner_minos_topdown.png) and asked to use it with a bigger, round body: R1 (cand/minos_round_1.png,
  9 generations). Replaces M1-M4 if approved. Open: enemies stay maroon or take his colours; S1-S3; shots; maze.

## Milestone 11b-c (Sector 7 levels 31-34, up to the boss) Ã¢â‚¬â€ done, owner: "good" (2026-12-09)
- Owner: "build the whole level, until the boss fight, don't ask me anything". GDD Sector 7 is written as built.
- 10 enemies (art = owner-approved fleet sheet): Hornlet, Lasher, Watcher, Reaper, Welder, Crane, Tug (+ barge),
  Mimic (+ real crates), Lodestone, Bellower; dock walls. Hot-pink MinosShot. Dock pack (PixelLab, 10 generations):
  crate, girder; throne_close (sky S3) fills the screen in L33-34. Editor/SectorSeven*.cs, runtime *Config/*.cs.
- Tuning after the first bot runs (Sector 7 was unwinnable: the bot could not kill tougher Hornlets at power 1, so
  it never powered up): Hornlet 5 -> 2 HP and pairs every 3 s (was 2), Mimic rings 10 shots every 2.4 s (was 12 /
  1.6), Bellower shove 1.8 units (was 2.4), walls fall 3.6 u/s (was 2.4) and come one a round (two every other
  round) in L34, Hornlet columns follow a wall through its gap, smaller columns in L33-34.
- Found and fixed: "Game/Build Levels" keeps an existing Level asset, so wave edits never reached the game; the new
  L32-34 assets were deleted and rebuilt. (Data<T> now fills a new asset before writing it.)
- Tests (Sector 7 only, per CLAUDE.md): 47 EditMode, 11 Sector 7 PlayMode, 2 LevelPicker, bot BeatsSector7 passes:
  all 8 runs won with 4-7 health; pressure L31 9.8, L32 12.6, L33 17.9, L34 19.8 bullets on screen.
- My own Sector 7 data check was loosened twice (say if you disagree): enemy HP per minute is now about two thirds
  of L29's (floor 60 %) and shots per minute at least 60 % of L29's, since Hornlets are popcorn and the whips,
  blades, flames, girders and walls come on top. L31-32 have fewer bullets on screen than Sector 6 (L29: 29).
- Shared code changed (older sectors' tests not rerun): EdgeMovement/EdgeConfig (followTarget, off by default; the
  Sector 2 Cutter uses it), Callouts (ALARM!), Bullet.Steer, LevelBuilder.Data<T>, ProceduralArt (partial),
  Autopilot (marked danger spots, lines up with a wall's gap before any pickup), SectorDataTests/SectorTests counts.
- Perf (build, 2560x1440, -perfarsenal, L31-34 busy parts): 0.7-1.4 ms a frame on average, no pool growth; vSync
  did not engage in the Sector 7 runs, and uncapped runs (L29 too) have 20-35 ms main-thread stalls with Discord,
  Chrome and the Editor open. Two early L33 runs had 141-148 ms stalls that did not come back: not explained.
- Not checked: by hand, gamepad, a vSync-locked Sector 7 run. Boss (Admiral Minos) and level 35 come next.

## Milestone 11d (level 35 + Admiral Minos) Ã¢â‚¬â€ done (owner: "I like the boss")
- Owner: "continue with admiral Minos and level 35". Art = owner-approved R1, cut into body + 8 tentacles by
  tools/staging/sector7/cut_minos.ps1 (no new generations; 137 left). Editor/SectorSevenBoss.cs; runtime
  MinosTentacles (+ MinosTentacleConfig), MinosHorns; BossAttackKind.Lash. Fight as in GDD Sector 7.
- Size: picture x2.1 (shell ~7.5 units), hovers at 6.2 (7.5 put his horns under the boss bar). Whole shell is the
  target, 2400 HP x level health: 92-116 s fights in the bot runs.
- Tuned with the bot (level 35 alone, then the sector): every boss hit at first was a lash. The sweep now stops 3
  degrees past straight down (was 8: the gap under him was ~2 units with two tentacles a side), warnings 1.25 s, the
  hatch opens after the mouth's pull (its Hornlets fell on the dragged ship), attack rate 1.4 (was 1.5). The bot
  could not see the far part of a sweep (marks 15 degrees apart left holes several units wide): the swept ground
  is now marked evenly. Level 35's fleet gets a Bellower a round from round 3, so it has more bullets on screen
  than level 34 (a Lodestone and Bellower every round from the start made the bot fail to power up and die).
- Level 35 data assets were deleted and rebuilt after each change (Build Levels keeps existing Data assets; it
  needs a second run when an asset was deleted outside Unity).
- Shared code changed: BossConfig (Lash kind), SectorDataTests/SectorTests counts (35 levels, 7 boss tests).
  Older sectors' tests not rerun.
- Bot runs vary between runs with the same seed (levels 31-34 did not change, yet L33 seed 1 went from 20.6 to
  25.2 bullets and 6 to 4 health), so the "each level harder" rule can flip between L33 and L34.
- Tests: 50 EditMode (3 new Minos), 17 Sector 7 PlayMode (6 new Minos: lash warns then hurts, the far side and
  the gap under him are safe, lightning with the beam, mouth pull, hatch Hornlets), LevelPicker, BossTest pass.
- Bot BeatsSector7 FAILS on its last run, on unchanged levels: L33 seed 2 died, L34 seed 1 won with 1 health,
  pressure L33 22.9 > L34 21.7. Level 35 won in all its last 4 runs (4-6 health, 87-97 s fights; pressure 22.4,
  above L34). Earlier full runs today: all won but L35 seed 2 once (before the last fleet change). Worth making the
  bot runs repeatable before trusting one run.
- Perf (build, 2560x1440, -level boss7 -perfarsenal, 30 s of his phase 1): 0.57 ms average, worst 3.0 ms, 0 missed
  refreshes, no pool growth; vSync again did not engage (~1750 FPS "capped"). Phases 2-3 not measured.
- Not checked: by hand, gamepad, his phases 2-3 in a build, the throne_close sky in the boss test.

## Milestone 11e (three more Admiral Minos moves) Ã¢â‚¬â€ done (owner 2026-12-09: "its good")
- Owner: "I like the boss, if it's possible to add 3 more new attacks". Thunder (antennae), spore pods (shell spots),
  whirlpool (mouth + lowest tentacles); details in GDD Sector 7. No new generations (137 left): the spore pod is cut
  from his own picture, the rest drawn in code.
- Runtime: MinosThunder (+ MinosThunderConfig), SporeBurst (+ SporeBurstConfig), MinosTentacles whirl
  (MinosTentacleConfig whirlReach/Turns/Start); BossAttackKind Thunder and Whirl (appended, old assets unchanged).
  Editor: SectorSevenBoss (MinosThunderKit, MinosSporePrefab, new phases). BossMinosAttacks.asset regenerated.
- Bot: at first it died in both level 35 runs, nearly every boss hit thunder. A temporary hit log showed why: in a
  marked lane every way out also "hits" on its first step, so it stayed. DangerSpot.Area (new, used only by
  thunder lanes) makes the bot score time spent inside, like beams. Then L35 won 3 of 4 runs (5, 3, 5 health; no
  thunder, whirl or spore hits).
- Full BeatsSector7 FAILS: L33 seed 2 died (identical to 11d's run), L34 seed 1 died (unchanged level), L35 seed 2
  died after 183 s with a weak ship (power avg 2.5); pressure L33 22.9 = L34 22.9, L35 22.8. L31-32 and the other
  L34-35 runs won.
- Tests: 51 EditMode (1 new), 23 Sector 7 PlayMode (6 new: thunder marks then strikes the ship's lane, chases it
  and misses between lanes; whirl ring then a full spin that hits inside and misses outside; spore swells and bursts
  into 8, or is shot first; spore bursts early near the ship), LevelPicker, BossTest pass.
- Perf (build, 2560x1440, -level boss7 -perfarsenal, 240 s through all three phases): 144 FPS locked, worst 7.06
  ms, 0 missed refreshes, no pool growth (vSync engaged this time).
- Shared code changed: BossConfig enum, DangerSpot (Area), Autopilot (areas). Older sectors' tests not rerun (no
  older enemy marks areas, so their bot scoring is unchanged).
- Not checked: by hand, gamepad.

Also pending: owner playtest of BOSS TEST 5 and the new upgrades; perf run when the PC is free.

## Red Comet turns, harder level curve, new ending, 120 Hz phones (2026-12-16) - done, waiting for playtest
- Red Comet: its left/right turn pictures leaned the wrong way; FleetData swaps them for that ship.
- Drops: power, wingmen and Star Lance items are 3% of kills each. Boss parts still drop their reward every time.
- Enemies (AgentScripts/Difficulty.cs; difficulty = enemy hit points x level health, boss x3): Level 1 extra 3 (4x its
  base), the rest +100%..+10% more than before, raised where needed so each sector climbs 1<2<3<4<5 and a sector's
  Level 1 >= the previous sector's Level 2. Extras capped at 3: Levels 10, 15, 20 stay a little under their Level 4 on
  hit points (their bosses make up for it). Gold: killGoldShare 0.075 -> 0.04, perfect run 70% of larva2000's upgrades.
- Ending: PLANET VEGA COLLAPSES; The Siblini President returns to Earth; the ship glides over Earth at full size and
  flies on (no landing). After the music cut: 5 s silent black (EndingConfig.darkHold), calm music (ending_calm, new),
  then the closing words, held 40 s.
- Phones: FramePacing asks for the screen's highest refresh rate, at least 120 (was the reported current rate, 60);
  Android build uses Optimized Frame Pacing.
- Checked: compile, Build Levels, console 0 errors; ending run in play (Screenshots/m4). Not checked: the Red Comet by
  eye in play, 120 Hz on a real phone, the feel of the bigger waves. Tests updated, NOT run.

## Difficulty and phone settings (2026-12-12) - done, waiting for playtest
- Owner: a difficulty switch, Normal (the game as designed) or Easy (40% fewer enemies in every level); a Settings
  button with everything a phone needs.
- GameDifficulty (PlayerPrefs difficulty_easy); LevelDirector keeps SpawnConfig.easyEnemies 0.6 of each non-boss wave
  on Easy, thinned evenly. Level 6: 406 spawns Normal, 253 Easy. Gold follows the kills (Easy earns less).
- Settings window (title: Settings beside Quit; pause menu: Settings under Main menu / Quit): Music and Sounds
  100/75/50/25/Off, Vibration (buzz when hit, phones only), Screen shake, Frame rate Max/60/30 (battery), Difficulty.
  GameSettings (PlayerPrefs settings_*); volumes multiply every music and sound source.
- Checked: compile, Build Levels, console 0 errors; title and Settings captured (Screenshots/m3/title_buttons.png,
  settings_window.png); each row changes its value; shake off and 60 fps cap applied. Settings keys cleared after.
  Not checked: the pause-menu Settings by eye, vibration on a phone (no phone build), volume by ear.
- Tests written, NOT run: SettingsTests (3).

## Power drops, hidden locked specials, tougher Sector 1 (2026-12-12) - done, waiting for playtest
- Owner: power-ups drop at 3%; an ability you don't have isn't shown bottom right; Sector 1 enemies take 3 hits.
- ItemDrops (one per kind): PickupConfig.powerDropChance and wingmenDropChance, 0.03 of kills each, drop a power or
  wingmen item; WaveRewards skips every kind that is a kill drop, so it drops nothing now (kept for later).
- SpecialHud / AbilityHud hide their button until the Lance / Disc Laser is bought (ISpecialAbility.Owned, default
  true for the other ships). The laser button stays in its own place above the empty Lance slot.
- LevelDefinition.enemyToughness (non-boss hit points x this, via EnemySpawner.Spawn): Level01-05 tried at 3, then 2;
  owner reverted to the original 1 (field kept for later tuning).
- Checked: compile, Build Levels, console 0 errors. In play (Level 1, save restored): scout 10 hp (was 3), both
  buttons hidden (screenshot Screenshots/m3/hud_locked.png), power items drop (chance forced to 1 for the check).
  Not checked: the feel. Gold budget unchanged (no new kills).
- Tests written, NOT run: UnlockDataTests +2. Tests that expect power items as wave rewards may now fail.

## Bought specials, Lance items, +1 gold a kill, busier Sector 1 (2026-12-12) - done, waiting for playtest
- Owner: 3% of kills drop a Lance charge; Sector 1 gets 100% more enemies; the Star Lance and larva2000's Disc Laser
  must be bought in the shop; +1 gold for every kill.
- Shop: LanceUnlock (1,500, first card of the Star Lance tab) and DiscLaserUnlock (2,500, first card of larva2000's
  tab). Until bought, StarLance/DiscLaser.Owned is false and the Lance meter is locked. Tabs now fit 6 cards.
- Lance item: PickupKind.LanceCharge (PickupLance prefab, the Lance icon in a cyan glow), LanceDrops drops it from
  PickupConfig.lanceDropChance 0.03 of kills, only once the Lance is bought; it fills the meter.
- LevelDefinition.extraEnemies (negative = SpawnConfig's 0.5): Level01-05 set to 1. EconomyConfig.killGoldBonus 1;
  killGoldShare lowered 0.1 -> 0.075 so a perfect run stays under 80%: ~174,400 gold vs 246,800 = 71% (58% with squads).
- Checked: compile, Build Levels, console 0 errors. In play (Level 1, editor save restored after): Lance and Disc
  Laser locked without the unlock; with the chance forced to 1, Lance items dropped and the meter filled.
  Not checked: the hangar layout with 6 cards (not captured), the feel of the doubled Sector 1.
- Tests written but NOT run: UnlockDataTests (new), EconomyDataTests catalog count. Existing tests that fire the
  Lance or Disc Laser on a fresh save will now find them locked and need the unlock bought first.

## Pace and gold (2026-12-12) - done, waiting for playtest
- Owner: Level 21 with no upgrades was too easy; more enemies in every level, no downtime (not more bullets);
  a perfect one-ship campaign must afford at most 80% of the upgrades.
- SpawnConfig: extraEnemies 0.5 (every non-boss wave +50%, following on, mirrored), maxQuiet 2 s (an empty screen
  brings the next spawn forward). EconomyConfig: killGoldShare 0.1 (fractions carried), winGoldShare 0.25.
- Perfect campaign now ~173,800 gold vs 242,800 for larva2000's 28 upgrades = 72% (59% with squad upgrades);
  was 796,000 (328%). Boss minions' gold not counted (small). AgentScripts/GoldBudget.cs recomputes it.
- Checked: compile, console 0 errors; Level 21 first 40 s: 66 spawns, longest empty 0.4 s. Not checked: feel and
  difficulty of each level (owner); boss levels' waves before the boss also get +50%.
- Tests NOT run; gold tests (GoldTests, economy) likely expect the old payouts and need updating next session.

## Lore names, ending music cut, upgrade refunds (2026-12-12) - done, waiting for playtest
- Owner: replace Zharuun with Planet Vega in the lore; call the final boss Vega; the music fades and cuts when THE
  END comes up; upgrades can be refunded at 50% of their price, as a punishment.
- Names: in-game text (level subtitles 3, 8, 21, 40, boss test 8; the boss bar VEGA / THRONE OF VEGA; his shouts; the
  ending's VEGA HAS FALLEN; the story films; Sector 5 is PLANET VEGA'S FRONTIER) and WORLD_BIBLE, GDD, STYLE_GUIDE.
  Code comments keep the old names. Two name tests updated.
- Ending: FilmMusic fades over the last fade to black (1.6 s, or 0.6 s when skipped) and stops; nothing plays under
  THE END. Films now say MusicOut instead of AtEnd.
- Refund: UpgradeShop.Refund/RefundOf, EconomyConfig.refundShare 0.5 and refundConfirmTime 3 s, a REFUND +gold
  button under each card's buy button (press twice to confirm).
- Checked: compile, Build Levels, console 0 errors. In play: Beam Power 5 -> first press "SURE? +4,000" and
  nothing changes, second press -> level 4 and +4,000 (half of 8,000), buy shows 8,000 again; a single press lapses
  after 3 s; ending heading VEGA HAS FALLEN, music at 0.49 halfway through the skip fade, stopped when THE END shows.
  Hangar captured. Editor save restored after.
- Tests written but NOT run (owner): HangarTests +2 (refund), FilmMusicTests (ending music), name tests updated.

## Story films between sectors (2026-12-12) - done, waiting for playtest
- Fix (owner: "I finished level 5, no cinematic"): BOSS TEST 1 from level select (index 40, after the last level)
  counted as a sector start, and "seen up to 40" hid every film. Now only Sectors 2-8 count, each film is marked
  on its own (story_films_seen), and only once it really plays. Replayed in play: BOSS TEST 1 -> straight to the
  fight; Level 5 won -> Next -> Grax's film -> Level 6. Old key removed from the editor save.
- Owner: cinematics between the sectors, with storytelling, like the ending film.
- Interlude scene (InterludeBuilder, InterludeDirector, Data/Interlude): 7 chapters, ~26 s each, played once the
  first time a new sector starts (GameScenes.PlayLevel checks StoryProgress; any key skips into the level). The fallen
  boss burns and blows up over its world, the hero warps away, the next world arrives, he flies down into it.
  Captions written from WORLD_BIBLE (owner to read and change any line: InterludeBuilder.Config). Music: interlude_A
  (already made last milestone; no new generations).
- Shared film parts: Film base (EndingDirector, InterludeDirector), FilmSkip (was EndingSkip), FilmMusic (was
  EndingMusic); EndingBuilder's stage, stars, hero and caption screen reused; story lines now have a soft dark shade
  under them (the ending's too); long headings shrink to fit.
- Checked: compile, Build Levels, console 0 errors. In play: chapters 1, 4, 5, 7 captured at their beats, 2, 3, 6 mid-film (boss
  burning, blast, hero, warp, new world, captions readable, longest heading fits); PlayLevel(10) with Sector 3 new ->
  film (chapter 10, music on), skip -> Level 11 in 1.2 s, PlayLevel(10) again -> straight to Level 11; the ending
  still plays its music and skips to THE END. Test state (story_seen) removed and editor save restored after.
- Tests written but NOT run (owner): EditMode InterludeDataTests (4), PlayMode InterludeTests (2). Shared code
  changed (GameScenes.PlayLevel, EndingDirector/EndingBuilder, FilmMusic): older tests not rerun; menu tests only
  start levels 1-3, so they don't meet a film.
- Not checked: chapters 2, 3, 6 at the blast and arrival; how the music sits under the words (owner's ears); the built exe.
  Possible later: a prologue before Level 1; the owner's dedication.

## Boss attack sounds, arcade blasts, Level 40 and King Vega music (2026-12-11) - done, waiting for playtest; sector interludes next
- Owner: boss attack sounds (charge, fire, clean end); machines/UFOs/ships die with a plain classic arcade explosion,
  creatures keep theirs; an orchestral build-up for Level 40; a more epic King Vega track. Then story cinematics
  between sectors (next milestone).
- BossBrain.Cued (Charge/Fire/End/Halt) from every attack, incl. the custom moves; BossVoice plays BossSounds per
  boss (Data/BossSounds): charge timed to end at fire, beams loop until the end, end sound only if it fired.
- SoundBank.blasts: 5 sizes by ExplosionScale, random take. Deaths keep 27 creature types; 93 machine clips moved
  to tools/staging/deaths_replaced. MusicCatalog.levels: Level 40 plays level40_final_approach from its start
  (the boss arrives at 152 s of 199 s). boss_vega replaced (old in tools/staging/music_replaced).
- PixelLab: about 160 generations this milestone, 286 left. Interlude music takes already made (for next milestone).
- Checked: compile, Build Levels, console 0 errors; every BossSounds move has its clips (editor check). In play:
  Level 40 plays level40_final_approach; Sector 6 machines (Bolt) and Level 40 swarmers play blast_tiny; Sector 4
  wisps keep their own sound; King Vega boss test, 50 s: 24 fires, heard charge/fire/end incl. vega_lance_charge,
  vega_lance, vega_lance_end, broadside, fins, ring, summon; boss music boss_vega. Editor save restored after.
- Tests written but NOT run (owner): AudioDataTests (blasts vs creatures, Level 40 track, every boss attack has
  charge/fire/end). Shared code changed (BossBrain, all boss attack scripts, LevelAudio, LevelMusic): older
  sector tests not rerun.
- Not checked: how it sounds (the owner judges); other bosses' fights in play (data check only); 3 short clips are
  quieter on average (minos_summon, mireth_web, vega_halo; peaks are full).

## Sound fixes, menu and ending music (2026-12-11) - done, waiting for playtest; boss attack sounds next
- Owner: remove the enemy attack sound; a different explosion-only death sound for every enemy type; calm but
  stirring menu music; a menu click; ending music; remove the moon behind Grax. Then: boss attack sounds (charge,
  fire, clean end; milestone 2) and story cinematics between sectors (milestone 3).
- Enemy shots are silent. 120 explosions, one per enemy type (boss parts and spawned minions too), made from
  prompts by type and size (tools/deaths_prompts.tsv), evened by tools/prep_sfx.py; SoundBank.deaths, volume by
  the explosion's drawn size, spaced per type and 35 ms apart overall. Old small/big kill sounds are the fallback.
- MenuMusic (persists across Title/Hangar/Fleet, fades in a level), EndingMusic (starts 5.1 s into its track so
  its swell lands on the blast; fades during THE END), ClickSound on every button (not Lance/special), played
  from a source kept across scene changes. LoopingTrack now shared by the boss and menu loops. Grax's fight
  (Level 5 and boss test 1) drops the moon surface. PixelLab: 171 generations this milestone, 442 left.
- Checked: compile, Build Levels, console 0 errors; in play: the title's track starts and carries on into the
  Hangar (same player, no restart), the Hangar button clicks and the click outlives the scene change, Level 1
  has no menu music and kills play their type's own explosion (Scout: "EnemyScout" at 0.38), the ending's track
  starts at 5.1 s; capture of Grax's boss test: no moon. Editor save restored after.
- Tests written but NOT run (owner: no tests this time): AudioDataTests +2 and updated, PlayMode MenuMusicTests (2).
  Shared code changed (LevelMusic boss loop now via LoopingTrack, LevelAudio, SoundBank): older tests not rerun.
- Not checked: how anything sounds (Claude can't hear: the owner judges; spares for menu, ending and click are in
  tools/staging), a boss loop join after the LoopingTrack move, the built exe.

## Music and sound effects (2026-12-11) - done, waiting for playtest
- Owner: loved all three sample styles; wants 3 tracks per sector and 1 unique track per boss; no sound for the
  player's shots; picked the effects (GDD Audio). 21 new sector tracks (Sector 1 uses the three sample level takes),
  8 boss themes made into seamless loops (King Vega's took a second version: the first could not loop).
- New: MusicCatalog + LevelMusic (crossfaded sector playlist, boss intro + exact loop on scheduled voices, dips),
  SoundPlayer (24 pooled voices, pitch variation), PurchaseSound, Profile.Spent; LevelAudio rewired; AudioKits writes
  Data/Sounds and Data/Music with each track evened out by its measured loudness (music at -23 dB, bosses +2).
  Take-2 versions of every track stay in tools/staging/music_final as spares.
- Checked: compile, Build Levels, console 0 errors; in play: Level 7 opens on Sector 2's second track; Boss test 1
  brings Grax's track with the warning and a dip, its explosion on the kill, then Sector 1's music again; enemy hits
  vary in pitch; the Hangar and Fleet have the chime wired. Editor save restored after.
- Tests written but NOT run (owner: no tests this time): EditMode AudioDataTests (6), PlayMode MusicTests (4).
  Shared code changed (LevelAudio, SoundBank, Profile.Spend, LevelBuilder): older sectors' tests not rerun.
- Not checked: how it sounds (Claude can't hear: the owner judges), a boss loop's join by ear (first join comes
  after 3-4 min of fighting), frame rate with music streaming, the built exe.

## Menu and Sectors 1-3 look polish (2026-12-11) - done, waiting for playtest; sound design / SFX next
- Owner: the main menu should feel of a piece with its background; polish the first three sectors' backgrounds.
  Owner picks from 15 PixelLab paintings: title 5, Sector 1 sample 2 (its Moon painted out, the story has its own),
  Sector 2 sample 1, Sector 3 sample 1.
- Title: the painting fills the screen (galaxy at the top, sunrise over Earth under the menu) in place of the black,
  the cut-off nebula and the Earth picture; dimmer drifting stars; a warm halo behind the ship; soft dark beds
  behind the name and the menu. Hangar and Fleet use the same painting, darker.
- Sectors 1-3: PaintedSkies makes each painting a looping strip (ends blended over 128 rows) that scrolls slowly
  behind everything, replacing the far stars and the nebula clouds; planets, rocks and wrecks still pass in front
  (Sector 3 drops its planet picture: the painting has the ruby planet). Tints dim each one under the shots.
- Checked: compile, Build Levels, console 0 errors; captures of the title, Hangar, Fleet, Level 1, 7 and 12 in play.
  Editor save restored after the captures.
- Not checked: tests (owner: no tests this time; only builders and level layers changed, no runtime code), the
  strip's seam by eye in play (checked on the image), boss levels 5/10/15 by eye, frame rate.

## Each squad's own upgrades (2026-12-11) - done, waiting for playtest
- Owner: "customize the upgrades of each wingmen based on his abilities and what he does". The Wingmen tab shows
  the squad in the panel: its own two upgrades first, then Armour, Flying start (was "Escort") and Recall beacon,
  which every squad shares. A squad's own upgrades can be bought once the squad is. Escort: Wingman guns, Rapid
  wingmen (as before). Gunships: Heavy shells, Wide burst (no fire-rate upgrade: they stay slow). Shield drones:
  Thick arcs, Quick recharge. Bombers: Big warheads, Quick turnaround. The Hive gets more from each (GDD Upgrades).
- New: UpgradeCatalog.Upgrade.squad, 6 UpgradeStats (appended), Wingmen.Bonus/SquadStats, HangarScreen.Shown,
  UpgradeCard.Locked. Fixed on the way: the hangar could refresh its cards before showing the first tab (crash).
- Bot (larva2000, one seed, each squad's own two bought as far as the escort's would be; health, boss s for
  L5/L20/L30/L40), all won: gunships 5/5 5/7 6/8 7/8 (35/66/88/62); shields 5/5 7/7 7/8 8/8 (42/56/78/80);
  bombers 5/5 7/7 8/8 8/8 (41/63/77/61). Escort for comparison 5/5 7/7 8/8 6/8 (40/54/72/65).
- Tests: EditMode 76, Squad 9, Hangar 6, Upgrade 15, Arsenal 13, Fleet 17, squad bot runs 3 pass.
- Not checked: by hand, a second bot seed.

## Wingman squads (2026-12-11) - done, waiting for playtest
- Owner: 3 more wingman pairs with their own attacks (picks gunship 21, shield drone 5, bomber 11). Bought with gold
  and chosen in the hangar's Wingmen tab (SquadPanel, in place of the tab's title); the item, Escort and Recall
  beacon call in the chosen squad. Numbers in Data/Wingmen; GDD "Arsenal" Wingmen.
- New: WingmanCraft (base of every craft; Wingman is now the escort), GunshipWingman + HeavyShell + AreaBlast,
  ShieldWingman (arc split from the picture: SquadKits.ShieldArt), BomberWingman (EnemyPicks.Toughest),
  SquadDefinition/SquadCatalog, Profile squads (old saves fly the escort). Editor: SquadKits builds data and craft.
- Bot (larva2000, one seed, all won; health left, boss s for L5/L20/L30/L40): escort 5/5 7/7 8/8 6/8 (40/54/72/65);
  gunships 5/5 7/7 6/8 6/8 (35/51/80/75); shields 5/5 7/7 7/8 8/8 (49/63/84/77); bombers 5/5 7/7 7/8 5/8
  (45/55/87/68). No squad makes a level easy; shields trade boss speed for health.
- Tests: EditMode 76 (4 new squad data), Squad 6 new (item calls the chosen squad; gunship burst; shield catches,
  breaks, comes back; bomber dives at the toughest, explodes, returns; upgrades apply; hangar buys and chooses),
  Arsenal 13, Upgrade 15, Hangar 6, Fleet 17, FleetBeatability squad runs 3 new + larva2000 pass.
- Not checked: by hand, gamepad on the squad panel, perf with squads, older sectors' tests (shared code: Wingmen,
  LevelBuilder; the escort behaves as before).

## Shared upgrades tuned per ship (2026-12-11) - done, waiting for playtest; wingman squads next
- Owner: shared upgrades must fit each ship (the Comet little hull, more speed / damage...), levels stay challenging.
  UpgradeCatalog.Upgrade.variants: a ship's own values and prices for a shared upgrade (UpgradeData.ShipTuning;
  table in GDD "Upgrades"). Shop, hangar cards, the ship's parts and AdaptiveDifficulty (now with the plane's own
  health) all use the flown ship's values.
- Also from the bot: Iron Anvil slug damage 16 -> 12; its own tab weaker (Heavy slugs +20/40/60%, Long overcharge
  +0.5/1/1.5 s, Quick overcharge -2/4/6 s): it had killed the Emperor in 19 s. A Hog fire-rate cut was tried and
  taken back (its L20 boss took 450 s).
- Bot (one seed; health left, boss s for L5/L20/L30/L40), all won: larva2000 5/5 6/7 8/8 7/8 (40/54/70/77);
  Comet 4/4 4/5 4/5 4/5 (22/66/51/48); Hog 7/7 8/9 8/10 6/10 (86/173/44/59); Anvil 6/6 8/8 9/9 7/9
  (31/22/41/37); Hive 5/5 7/7 6/7 5/7 (62/60/110/121); Prism 5/5 7/7 7/7 5/7 (61/51/117/138).
  The same run can differ a lot (Anvil L20 boss 40 s, then 22 s): one seed is a rough guide only.
- Tests: EditMode 72 (ship variants checked level by level; each ship's design), Fleet 17 (tuning reaches the
  level), Hangar 6, Upgrade 15, Title 7, Hero 6, Arsenal 13, FleetBeatability 6 pass.
- Wingman squads: owner picks gunship 21, shield drone 5, bomber 11; design agreed (GDD "Arsenal" Wingmen).
- Not checked: by hand, second bot seed, older sectors' tests (AdaptiveDifficulty changed for every level, but
  larva2000's numbers are unchanged).

## Per-ship upgrades + fleet balance (2026-12-11) - done, waiting for playtest
- Owner: each ship's upgrades its own, shared ones plus unique ones, every playstyle playable. Every ship buys its
  own levels of the 25 shared upgrades, plus its own tab of 5 (GDD "Upgrades"; 55 in all). Old purchases belong to
  larva2000. Hangar: the flown ship's picture and name with < > to switch owned ships (also chooses the one to fly).
- New: PlaneUpgrades (applies a ship's own tab), upgrade hooks on every part, Profile levels per ship
  (UpgradeLevel.ship), UpgradeCatalog.TabsFor. Long "Now / Next" lines shrink to fit (UpgradeCard.effectFit).
- Bug fixed: a piercing shot struck a boss once per collider (the Emperor has 13, Minos 15): the Red Comet killed
  the Emperor in 8 s. Now once per enemy (Bullet.FirstTouch).
- Balance (FleetBeatabilityTests, bot per ship on levels 5, 20, 30, 40 with that sector's upgrades and its own tab
  bought up with the sectors; bot moves into a short gun's reach, dashes only when cornered). Changed: Thunder Hog
  gun (range 6.5 -> 10, damage 2 -> 3, 3.5 -> 4.5 shots/s, fans 24-48 deg instead of 36-72); Iron Anvil slug
  (damage 24 -> 16, +10% per power instead of 15%, Overcharge every 0.3 s instead of 0.22).
  Result, all won (health left; boss fight s for L5/L20/L30/L40):
  larva2000 5/5 7/7 8/8 7/8 (40/68/70/80); Comet 4/4 5/6 5/7 5/7 (22/81/67/56); Hog 7/7 8/9 8/10 6/10
  (86/173/44/45); Anvil 6/6 8/8 9/9 8/9 (16/25/29/39, the boss killer); Hive 5/5 7/7 6/8 6/8 (62/60/108/121);
  Prism 5/5 7/7 8/8 7/8 (61/51/117/148). One seed each.
- Tests: EditMode 70, Fleet 16 (pierce once per enemy is new, and fails without the fix), Hangar 6, Upgrade 15,
  Title 7, Hero 6, Arsenal 13, FleetBeatability 6 pass.
- Shared code changed: Bullet/Enemy (pierce once per enemy, every level), Autopilot (GunReach, Cornered; off by
  default), BeatabilityTests (upgrade tables moved into UpgradesBefore). Older sectors' tests not rerun.
- Not checked: by hand, gamepad in the hangar, frame rate, the bot with a second seed, prices (tuned at the end).

## Fleet: five planes to buy (2026-12-11) - done, waiting for playtest
- Owner picks: 1D Red Comet (Ibrahim), 2B Thunder Hog (Abou Hmed), 3B Iron Anvil (Abou el Wiss), 4B Hive (Aryss),
  5D Ruby Prism (Bariaa). Bought with gold on the new Fleet screen (title button FLEET), then flown in every level.
  Rules and numbers: GDD "Fleet".
- Each plane: its own pictures (engine loop + banks, outlines), gun, speed / health / hitbox, parts and special.
  New scripts: PlaneDefinition, PlaneCatalog, PlaneLoadout (switches parts per plane), PlaneSpecial (shared special
  base), AfterburnerDash, ThunderSlam, ChargeCannon + CannonSurge, DroneBay + DroneSwarm, CrystalOrbit + PrismBurst,
  ShipVelocity, EnemyPicks, AbilityHud (was LaserHud: shows any plane's special), FleetScreen, FlownPlanePicture.
  Bullets can pierce and fade after a range (WeaponConfig.pierce / range). Profile keeps planes bought and flown.
- PixelLab this feature: 164 generations (1094 left, resets 2027-01-04).
- Tests: FleetTests (14 play) + FleetDataTests (3 edit) pass; also all EditMode (68) and the play tests of the code
  touched: Title 7, Hangar 5, Hero 6, Upgrade 15, Arsenal 13 pass. Older sectors' tests not rerun (Bullet, Enemy
  hits, PlayerHealth and the HUD changed for every level).
- Not checked: how each plane feels by hand, balance and prices, gamepad on the Fleet screen, frame rate.

## Lance tuned per level + clean-up (2026-12-11) - done, waiting for playtest
- Owner: the Lance 1-2 times max in mid to late levels. Wave enemies per level: 104-171 (S1), 140-303 (S2),
  160-397 (S3), 213-516 (S4-S8), level 39 2791, level 40 1164. A flat 200 would give 13 Lances in level 39.
  Now: kills needed = half the level's wave enemies, at least 150 (SpecialConfig levelShare / minimumKills),
  then Capacitor's 5% steps. Killing every wave enemy in levels 11-40 gives 1.0-2.0 Lances (EditMode test);
  boss levels add the boss's own summons; spare items and Pre-charge still add charge (owner: keep).
- Deleted (owner's OK): looks A-D, the six unused fonts and their font sets, Assets/_Recovery.
- Tests: 65 EditMode; PlayMode 13 Arsenal, 15 Upgrade, 7 Title, 5 Hangar pass.

## Campaign, names, Lance and laser timing (2026-12-11) - done, waiting for playtest
- Owner picks: Current look + VT323 font (Data/UiSettings). The other looks and fonts are still in the project.
- Title: the game is "Happy Birthday Dad !" (GameInfo.Title, two lines on the title screen); the hero is "larva2000"
  (GameInfo.HeroName, the Weapon tab's line). The Windows program name (ProjectSettings productName "Untitled Space
  Shooter") is unchanged: changing it moves the saves (gold, upgrades, unlocked levels) - owner to decide.
- Campaign button on the title (CampaignPanel): the 40 levels, then the developer boss tests; Back / Esc closes it.
  Levels open one by one as they are won (already built: LevelProgress); greyed out until then. Developer mode keeps
  every level open (Data/Levels allLevelsOpen, owner: on for now). The level row left the title screen itself.
- Star Lance: 200 kills of any enemy charge it (SpecialConfig.killsToCharge; was each enemy's own share, about
  5-25 kills). Capacitor now takes 5% of the kills off per level (190 / 180 / 170).
- Disc Laser: 120 s cooldown (was 12). New hangar tab "Disc Laser" with Quick cooling: 10 / 20 / 30 s off
  (1,000 / 3,000 / 7,000 gold). Hangar tabs narrowed to fit six.
- Tests: 64 EditMode; PlayMode 7 Title (2 new: campaign window, greyed-out levels), 5 Hangar, 15 Upgrade, 13 Arsenal
  (200 kills fill the meter), 6 Hero, 2 LevelPicker pass. Checked by screenshot: title, campaign (open and with
  levels locked), hangar's six tabs, HUD.
- Not checked: by hand, gamepad, other sectors' tests and the beat-the-level bots (they use the Lance), balance
  (owner: at the end). Still giving charge without kills: spare items and the Pre-charge upgrade (owner to decide).

## UI polish: looks and fonts (2026-12-11) - done, owner picked Current + VT323
- Owner: "a cohesive UI detailed but simple, give me multiple versions ... also give me different fonts".
- The interface art is now drawn from a theme (Data/UiThemes, UiTheme.cs) and the text uses a font set
  (Data/UiFontSets, UiFontSet.cs); Data/UiSettings.asset picks one of each, then Game/Build Levels redraws everything.
  Looks: Current (today's, pixel-identical), A NavyGold, B CrimsonFalcon, C StarlightGlass, D ArcadePixel.
  Fonts: 1 Rajdhani (today's), 2 Chakra Petch, 3 Titillium Web, 4 Kanit, 5 Barlow Semi Condensed,
  6 Russo One + Titillium, 7 VT323 (all OFL). Any look works with any font; each set has its own size scale.
- Sheets for the owner: tools/staging/ui_versions (0_current, A-D on Rajdhani; F1-F7 fonts on look A).
- Layout fixes in every look: title screen (crest, name, ship, buttons no longer overlap), level picker box fits
  six rows. The game ships with Current + Rajdhani until the owner picks.
- Tests: 63 EditMode; PlayMode 7 Title, 8 Hangar, 2 LevelPicker, 7 Hero pass.
- Not checked: by hand, the ending film and boss callouts in each look, perf (owner: at the end). Unused fonts and
  looks get removed after the pick.

## Sector 8 samples (2026-12-09) - owner picks made, levels not started
- Final boss warship from the owner's drawing (tools/staging/sector8/owner_final_ship_drawing.png): pale blue hull,
  purple bands, khaki fins and nose spike, a small mast in the middle carrying a tiny copy of Blaki's saucer.
  Owner: "I love boss_b" (cand/boss_b.png). Sky: owner likes sky_b's view without castles = cand/sky_b2.png.
- PixelLab: 130 generations (owner: no budget; tell them when it reaches 0). Owner upgraded to Tier 2 (2026-12-09):
  2523 left until 2027-01-04, 512 px images, animation tools. Owner: "add animations and details as much as
  possible, this should be polished a lot".

## The hero's tail wing and new powers (2026-12-10) - done, waiting for playtest
- Owner: add the airplane-like tail wing with two propellers (their picture); a semi-circle attack and a laser
  special with a cooldown from the two side discs; the tail's two pods fire too. Old hero picture deleted (owner OK).
- Art: every hero frame redrawn with the tail at 160 px (was 128); pivot (0.5, 0.5625) keeps hitbox, guns and engine
  glows on the hull. PixelLab 82 generations, 1318 left until 2027-01-04.
- Crescent Cutters (CrescentCutters, Data/HeroCrescent): a crescent from each disc every 0.8 s, 3 damage, slight
  outward angle. Tail seekers (TailGuns + SeekerMissile, Data/HeroTailGuns): a missile from each wing tip every 1.2 s,
  2 damage, turns 240 deg/s toward the nearest enemy ahead. Both follow the main gun's damage / rate upgrades and stop
  while jammed. Disc Laser (DiscLaser, Data/HeroDiscLaser): E / Shift / middle mouse / gamepad X or LT / the LASER
  button above LANCE; twin beams for 3 s (1.5 damage every 0.1 s, hits everything in them), then 12 s cooldown shown
  on the button; "DISC LASER!" callout. Editor: HeroWeapons. Pause help now on two lines (it overlapped the levels).
- The main gun is the extras' switch: turned off (as tests do) or jammed, no crescents or missiles. Without this,
  4 Sector 8 tests failed (the extras killed or hurt their test enemies).
- Tests: 63 EditMode; PlayMode 6 Hero (4 new: crescents leave both discs; main gun off silences the extras; laser
  hurts what its beams touch, then cools down; tail missiles chase the nearest enemy), 34 Sector 8, 2 LevelPicker,
  7 Title, 8 Hangar pass.
- Perf (build, 2560x1440, vSync not engaged): Boss Test 8 with the arsenal + King Vega kill, 2 runs: 1.51 / 1.54 ms
  average, p99 3.7 ms, worst 12-14 ms at 1.6 s (3 missed each), no pool growth. The unchanged ending film measured
  1.49 ms the same evening (0.62 ms last time), so the PC itself was slower; the new weapons did not double the cost.
- Not checked: by hand, gamepad, 144 Hz pacing with vSync, balance (the extras add a lot of damage: the owner's rule says buff enemies if needed),
  older sectors' tests (the player is in every level; owner: no need).
- Follow-up (owner: "remove the two propellers ... I don't like them"): the silver pods at the tail wing's ends
  inpainted away in every frame (one inpaint for frame 0 and one for frames 1+ of each pose, the same patch pasted
  into the loop frames; 60 generations, 1258 left); the wing now ends in pointed tips. The missiles leave from the tips
  (TailGunConfig.tipOffset, was podOffset). 63 EditMode + 6 Hero tests pass; close-ups checked in all 5 poses.
  Not rerun: build, perf (art-only change).

## The owner's hero (2026-12-10) - done, waiting for playtest
- Owner: replace the hero with their own PixelLab generation (gallery 1796920536055), "add proper animation", same
  abilities; "we'll add some power" (open: what kind). Owner's decision: their design is used although it resembles a
  show's machine (private gift; exception noted in CLAUDE.md and WORLD_BIBLE).
- Their 4 views are side / three-quarter; the game needs top-down, so the same design was redrawn from above (PixelLab,
  62 generations; 1400 left). Animation: a 9-frame engine loop (flames pulse, eyes flash), and half / full banked
  loops when turning (left drawn, right mirrored in code). HeroFrames picks the loop from ShipBank's lean (thresholds
  in Data/HeroAnimation); OutlineFrames keeps the outline on the frame shown. Same in the ending film; the title and
  hangar pictures play the engine loop (UiFrameLoop). Saqrion's name, hitbox, guns and stats are unchanged.
- Tests: 63 EditMode, 34 Sector 8, 2 LevelPicker, 5 Title, 5 Hangar, 2 Hero (new) PlayMode pass.
- Perf (build, 2560x1440): vSync did not engage this time (also in the unchanged ending film, ~1590 FPS), so the 144 Hz
  lock was not checked. Boss Test 8 + King Vega kill, 3 runs: 0.63-0.68 ms average, p99 1.3-1.7 ms; worst 10.6 and
  10.9 ms (1 missed each) in two runs, one run with 3 main-thread stalls of 21-58 ms (no GC, no pool growth).
- Not checked: by hand, gamepad, the older sectors' tests (the player is in every level).

## Milestone 12e (boss break-up deaths + the ending film) - done, waiting for playtest
- Owner: every boss "breaks into a lot of components"; a film of his fleet fleeing, the planet exploding, the hero
  flying home to Earth and leaving to rebuild his homeworld; the final boss renamed **King Vega**. Dedication and
  credits after polishing.
- Break-up (all bosses): SpriteCuts cuts each boss picture (hull, outline, overlays, animation frames) into Voronoi
  pieces when the level loads (re-cut if a scene change unloaded them); Shatter holds them together, cracking and
  glowing for the 1.4 s of blasts, then flies them out spinning, burning and fading, some popping. King Vega: ~95
  pieces. Numbers: Data/BossShatter (soft heat glow, glow_heat). Parts with no picture of their own (Skarvo's heads
  are painted on his body) go down with the body.
- Ending film (Scenes/Ending, EndingDirector, timings and captions in Data/Ending, ~46 s, any key skips, then THE
  END and the title): wreck breaks up, 56 Guard ships flee, the throne world cracks (glowing cracks) and explodes
  (flash, huge blasts, shock ring, its chunks flung out), warp home past the earlier sectors' worlds, Earth, then Najmara
  burned -> reborn. Winning L40 or BOSS TEST 8 opens it (FinalVictory, LevelDirector.IsFinale; no level-complete
  screen then). Launch it directly: Game.exe -ending. Captions are my wording. No music yet.
- Runtime (new): ShatterConfig, SpriteCuts, ShatterPiece, Shatter, BossShatter, EndingConfig, EndingDirector,
  EndingSkip, FinalVictory, Tween, StarStream, FleetConfig, FleetExodus, CinematicCaptions, ScreenFade; shader
  Game/Sprite-Additive. Editor: ShatterKit, EndingBuilder, ProceduralArtEnding.
- Shared code changed: LevelBuilder (Shatter + BossShatter + FinalVictory in every level; builds the Ending scene),
  LevelDirector (IsFinale), LevelCompleteScreen (not after the finale), TitleScreen and GameScenes (-ending),
  PerfProbe (-perfkillboss, works in the ending), BeatabilityTests (FinalVictory off), SectorDataTests (KING VEGA).
  The break-up runs for every boss: older sectors' PlayMode tests not rerun (owner rule).
- Tests: 63 EditMode, 33 Sector 8 PlayMode (5 new: break-up holds then bursts; cut pieces tile the picture; re-cut
  after a scene change; winning the last fight plays the film to THE END; a key skips it, then the title), 2
  LevelPicker pass. Bot BeatsSector8 not rerun: the break-up only plays after a win and has no colliders.
- Checked by screenshots: King Vega's and Skarvo's break-up, the film at ~20 moments. Found and fixed on the way:
  blocky heat discs, the throne world's two edges during the crack, the hero over the palace, an empty pause after
  the blast, a rebirth glow off its spot that hid the green, a blocky shock ring, a 33 ms stall when a caption first
  showed (letters now added before the film), the world cut at the blast (now at the start).
- Perf (build, 2560x1440, vSync not engaged, -perfwarmup 6): ending film 0.62 ms average, worst 2.87 ms, 0 missed;
  King Vega felled (-level boss8 -perfarsenal -perfkillboss 12) 0.63 ms average, p99 1.35 ms, no pool growth.
- Not checked: by hand, gamepad, a Ruvane/Blaki part breaking mid-fight (screenshot), 144 Hz pacing with vSync.
- PixelLab: 143 generations in 12e; 1557 left until 2027-01-04.

### 12e follow-up (owner: Planet Vega, Planet Fleed, a cleaner fleet exodus) - done, waiting for playtest
- Names (owner): the throne world is **Planet Vega**, the hero's homeworld **Planet Fleed** (was Najmara). The empire
  keeps the name Zharuun (earlier level titles, the "THRONE OF ZHARUUN" warship). Captions and docs updated.
- Level 40 / BOSS TEST 8: when King Vega falls, 14 Guard ships rise out of the ground ports (they flare open), tiny
  and growing, then turn and speed off the top (FleetLiftOff, Data/FleetLiftOff). The film now starts 7.5 s after
  the kill (was 5).
- Ending opening redone: no wreck; Planet Vega from orbit (new PixelLab art) with an atmosphere glow; 7 convoys of 8
  (one ship type each, in pairs, single file) lift off sites on its face, specks with bright engines growing as they
  climb, with engine trails (Data/EndingFleet); then glowing cracks spread over it in 12 frames while it dims and
  reddens, and it is cut into chunks in the blast.
- Tests: 63 EditMode, 34 Sector 8 PlayMode (new: the fleets leave in convoys, climbing; the last-fight test also
  checks the lift-off), 2 LevelPicker pass. Older sectors' tests not rerun (LevelBuilder adds FleetLiftOff to every
  level; it only acts after the final boss).
- Perf (build, 2560x1440): ending 6.94 ms average (locked to 144 Hz), worst 7.5 ms, 0 missed in 2 runs (a first run
  had one 18.8 ms frame at film 29.7 s, not repeated); King Vega felled: worst 7.11 ms, 0 missed.
- Not checked: by hand, gamepad. Unused now (ask before deleting): throne_cracked.png, throne_cracks_glow.png,
  Data/WreckShatter.asset.
- PixelLab: 75 generations for Planet Vega; 1462 left (owner's own website generations count too).

## Milestone 12d (Level 40 + Emperor Zharuun) - done, waiting for playtest
- L40 The throne: the swarm with every Guard type, six heavy rounds (Dreadnought / Carrier / Spire + Serpent), a quiet
  moment, the Emperor at 152 s. BOSS TEST 8 starts 4 s before him (power 5, wingmen).
- The Emperor (owner's boss_b warship): 1400 hp (x5.3), the whole hull is the target (capsule), porthole core glow,
  15 attacks in 3 phases, a 5 s shield bubble every ~19 s (warned 1.2 s before). PixelLab overlays: saucer, porthole,
  nose arcs, mines (8-frame loops). Attacks: lance (sweeps in phase 3), hangar Swarmers, mast Disklets, broadside,
  spiral, porthole mines (shoot one to open a gap), needles, fin glaives, ram, pendulum (a short bolt sweeping a band
  below him: safe low on the screen), stasis net, pod rockets, electro grid, storm halo, exhaust embers.
- Horned-king last phase (World Bible v2): not built (dropped when boss_b became the boss); optional, owner to decide.
- L38: its last round (274 s) lost one Hurler and one Halo (the bot died there once in 12d's runs).
- Runtime (new): EmperorMotion, EmperorLance, EmperorPendulum, EmperorFins, EmperorEmbers, EmperorGrid, MineDrift,
  MineLinks, HullDanger (+ configs). Editor: SectorEightThrone.
- Shared code changed: BossConfig (new attack kinds, Attack.bullet), BossBrain (volleys use Attack.bullet),
  EnemySpawner (prewarm), ShotMotionConfig (bending shots); older boss prefabs/data re-saved with the new empty field.
  Older sectors' PlayMode tests not rerun (owner rule); all 63 EditMode tests pass.
- Tests: 63 EditMode, 28 Sector 8 PlayMode (8 new Emperor attack tests), 2 LevelPicker pass. Bot BeatsSector8: all 10
  runs won; L40 5/8 and 4/8 health, boss fights 124 s and 107 s; L38 seed 2 ended on 2/8 (tight at 286 s); pressure
  L36 9.4, L37 11.1, L38 15.8, L39 27.7, L40 29.7.
- Perf (build, 2560x1440, -level boss8 -perfarsenal, 240 s, boss to 61%, phases 1-2): 1.50 ms average, p99 3.83 ms,
  3 pool objects made; vSync not engaged (668 FPS); 20-35 ms main-thread stalls with 1-13 enemies alive, as in 12c
  (Unity Editor running): 144 Hz pacing to re-measure on a quiet PC. Phase 3 not measured.
- Not checked: by hand, gamepad, phase 3 perf.
- PixelLab: 26 generations in 12d; 1700 left until 2027-01-04.

## Milestone 12c (Sector 8 levels 38-39, the swarm) - done, waiting for playtest
- Owner: "give level 39 and 40 an insane amount of melee enemies ... like 25 enemies on screen perma but they're all
  melee so it's easy to kill with some ranged enemies". New fodder drone Swarmer (1 hit, rams for 1 and breaks;
  dives with a limited turn, never climbs back): a stream from alternating sides every 1.2 s from 16 s, 5 -> 12 a
  sweep over a minute, plus Carrier deck launches. Measured on screen from 30 s: ~30 average (27 Swarmers), peak 42.
  Owner: the old sky copy (throne_sky) deleted; returning enemies split 5 + 5 (L36-37 four each, L38-39 two).
- L38 The golden avenues: Echo, Lancelet, Crossfire, Halo, Hurler (alone first); Orbiters, Flails back. L39 The
  throne approach: the swarm, Zealot, Dreadnought, Serpent, Carrier, Spire. Risers: Lancelet, Crossfire (from L38),
  Spire, Carrier, Serpent (from L39); a riser type now rises in every later level too.
- Dreadnought and Carrier redrawn at 256 px (160 looked chunky), 40 px per unit; pods and sockets cut from the hull.
- Sector 8 pay raised (L36 x5.3 / 13800 .. L39 x5.6 / 14700): L36-37 paid less than L35 (12b's run missed it).
- Runtime (new): SwarmDive, RamBurst, EchoFollow, CrossfireBeams, HaloRing, AcceleratingShot, WavyShot,
  TurretMounts, FriendlyFire, AimTurret (+ configs). Editor: SectorEightAvenues, SectorEightApproach.
- Shared code changed: ShardBurst/Config (onlyWithin, 0 = as before), EnemySpawner (Swarmer prewarm),
  ProceduralArtSectorEight (optional names), SectorDataTests and SectorTests level count 39. Older sectors' PlayMode
  tests not rerun (owner rule); all 60 EditMode tests pass (they cover every sector's data).
- Tests: 60 EditMode, 20 Sector 8 PlayMode (10 new), 2 LevelPicker pass. Bot BeatsSector8: all 8 runs won, health
  3-8/8, power 5.8-6.4; pressure L36 9.8, L37 10.8, L38 16.4, L39 24.7 (L38 first ran too easy, 8.6 and 8/8 health:
  Hurler pairs and Halos added each round; then once too hard, a death: trimmed).
- Perf (build, 2560x1440, -perfarsenal, vSync not engaged): L39 from the start 150 s 0.77 ms average, p99 1.58 ms,
  peak 62 alive, 2 pool objects made; L38 from 200 s 0.87 ms. Random 20-70 ms main-thread stalls in later runs also
  hit the L37 control (4-7 enemies alive) with Unity, a game and Chrome running: machine load, not the levels. 144 Hz
  pacing to re-measure on a quiet PC.
- Not checked: by hand, gamepad, Sector 6 moon test (owner: not now).
- PixelLab: 50 generations in 12c; 1726 left until 2027-01-04.
- Open question: keep or drop the Emperor's horned-king final phase (12d).

## Milestone 12b (Sector 8 levels 36-37, the Guard at 128 px, animated) - done, waiting for playtest
- Owner picks: alternates "pick whatever" -> Herald 3b, Aegis 6b, Echo 11b, Dreadnought 16b, Carrier 17b.
- Art: all 20 Guard ships redrawn at 128 px (160 for Dreadnought, Carrier) and given 8-frame idle loops; the
  Glaive's blade cut off its back to be thrown. Shots electric lime #B6FF3A (cyan is the ship's own colour).
- Owner (watching the test runs): "I want to see the planet in the background moving ... generate the whole level
  planet surface". The sky is now one 384 x 3240 surface strip that loops (sky_b2 extended upwards: circuit web,
  sun plaza, terraces, disc city, reactors, citadel; each join and the loop point under a storm-cloud bank;
  tools/staging/sector8/surface). At 0.6 u/s it looked still (a screen every 44 s): now 1.3 (L36) / 1.5 (L37) u/s,
  a new screen of ground every ~18 s, one turn of the strip every ~100 s; the hazy warships pass faster than the
  ground and slower than the clouds. Two cloud sprites were cut off at their sides (a box showed in game): ends
  repainted.
- Owner: "half the enemies unique to this sector come from the planet ... those big golden circles". 19 ports
  (golden circles measured on the strip, plus a launch well painted into the terraces so one is always in sight).
  A port flares open (PortOpenings, drawn in code) and the ship rises from it like the Sector 6 moon launches,
  start point moving with the ground. L36: Glaive, Stasis, Herald; L37: Aegis, Comet (all their waves).
- Comet embers are prewarmed at level start (EnemySpawner, 220): the perf run had shown 101 objects made mid-level.
- L36 The storm gate: Spark chains, Glaive, Gale, Stasis, Herald; Disklets, Raptors, Bolts, Rocketeers back.
  L37 The palace skies: Aegis, Comet, Ricochet, Relay, Beacon; Beamers, Blinkers, Grabbers, Sawblades back.
- Runtime (new): HeraldHorn, GustLane, StasisVolley, PulseShield, RelayLinks, CometTrail + Ember, BounceOffSides,
  BeaconBeam, OutlineFrames (+ configs). Editor: SectorEight, SectorEightPalace, SectorEightLevels,
  SectorEightScenery, ProceduralArtSectorEight.
- Shared code changed: EnemyShooter (Hasten), Bullet (Serial), FrameLoop (randomStart, Frames), DiverMovement
  (Diving), ProceduralArt.Load/Save/Outline (pixels per unit), LevelBuilder (Set takes bools; keeps the Sector 5/6
  casts; PortOpenings in the scene), SectorTests level count 35 -> 37, BeatabilityTests (Sector 8), EnemySpawner
  (ember prewarm), ScrollingBackdrop (RepeatY, same result), MoonLaunches (optional drift/spread; moon unchanged),
  LevelDirector (ports), LevelDefinition (ports field). Older sectors' tests not rerun.
- Tests: 7 Sector 8 EditMode, 10 Sector 8 PlayMode, 2 LevelPicker pass (the Ricochet test's direction check was
  wrong for left-wall bounces; fixed). Bot BeatsSector8 (with the planet launches): all 4 runs won, health 5-8/8,
  power avg 5.8-6.4; pressure L36 8.9, L37 11.4 bullets on screen.
- Not checked: by hand, gamepad, perf with the planet launches (measured just before them), Sector 6 moon test.
- Perf (build, 2560x1440, -perfarsenal, before the planet launches): L37 from 60 s and L36 from 90 s, 30 s each:
  142.5 FPS (vSync), p99 7.0 ms, 0 pool growth; only a 0.2-0.3 s hitch as measuring starts (the jump ahead).
- PixelLab: 747 generations in 12b so far; 1776 left until 2027-01-04.

## Milestone 12a (Sector 8 design + samples) - done, waiting for the owner's enemy picks
- Owner's design: the Emperor's ship (boss_b), electro lance from the nose spike, side hangars launch ships, the
  mast saucer launches ships, 15 attacks, a 5 s shield every 20 s; 20 new enemies + 10 from Sectors 5-6.
  Written into GDD Sector 8 (my 12 extra attacks, 20 enemies, the 10 returning, levels) and WORLD_BIBLE.
- Fleet samples: tools/staging/sector8/sheet_fleet.png (20 + 12 alternates, 64 px). After the picks: redraw each
  at 128 px with more detail (create_image_pro, the pick as reference) and animate them (animate_image); cut the
  boss into parts and animate them (fins, mast saucer, pods, porthole, lance).
