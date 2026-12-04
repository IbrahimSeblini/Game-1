# Progress

## Status: Milestone 0 (setup) — DONE
Done (2026-12-04):
- Standalone Claude CLI 2.1.336, Unity plugin for Claude (enabled), PixelLab MCP connected.
- Unity 6000.4.10f1 2D URP project, Input System / Test Framework / VS Editor packages, Pipeline package; VS Code set as script editor; VS Code Unity extension installed.
- Folder structure, asmdefs, smoke tests (EditMode + PlayMode pass).
- tools/: test.ps1, build.ps1, import_assets.ps1, gen_audio.py, make_placeholders.py — all ran OK; gen_audio.py unused (no ElevenLabs).
- Test build OK (Builds/Windows/Game.exe). Placeholder sprite + sound imported.
- Git repo with LFS; GitHub CLI installed.

Open items:
- [x] Pushed to github.com/IbrahimSeblini/Game-1 (merged GitHub's initial .gitignore commit, kept ours).
- [x] No ElevenLabs. Owner's PixelLab key is in `.env` as PIXELLAB_API_KEY. Audio: free licensed packs (CC0 preferred).
- [x] PixelLab: tools load; Tier 1 plan, 2000 generations/cycle (resets 2027-01-04), $0 credits. No music/SFX on Tier 1. Test sprite generated, imported, logged.
- [x] WORLD_BIBLE v2 approved (8 sectors x 5 levels = 40). STYLE_GUIDE.md written.
- Later: opening/ending dedication to the owner's father (owner writes it near the end).

## Milestone 1 — done (owner playtested: "great")
- Scene `Scenes/Level.unity`: move (WASD/arrows/stick/hold left mouse), auto-fire, one enemy type with a warned aimed shot, one-hit death, restart after 0.7 s.
- Placeholder art; no sound yet. Balance in `Data/`. Rebuild scene/prefabs: menu Game > Build Milestone 1 Level (keeps Data assets).
- 9/9 tests pass, Windows build OK. Not checked: gamepad, feel, frame rate, the built exe running.

## Milestone 2 (Complete Level 1) — done, playtested
- Earth level, ~5 min: scouts, divers, gunships; progress bar, title, pause (Esc/P/Start), level-complete screen.
- Art approved by owner: hero = round design "hero_3". Their reference photo of the show's saucer was NOT copied or uploaded.
- Enemies (PixelLab), backdrop/explosions/bullets (code-drawn). 56/2000 generations used (Milestone budget 200: 55 used).
- 60 FPS verified in the build at 2560x1440 (owner's screen), finale section: capped 60.0, 0 slow frames; uncapped ~2700.
  Re-measure: Game.exe -perftest 30 -perfout <file> -perffrom 262 [-perfuncapped].
- Rebuild: menu Game > Build Level 1 (keeps Data assets). Level timeline lives in Data/Level01.asset.
- Sounds/music are our own synthesized stand-ins. Owner to download Kenney "Sci-Fi Sounds" (CC0) into tools/staging/
  (the site refuses scripted downloads).
- Not checked: gamepad, menu clicks by hand, how it feels/difficulty, GC allocations.

## Owner feedback on Level 1
- Good: gameplay, difficulty for level 1, buttons work, enemy art, "good first prototype".
- Main problem: art is not harmonious. Hero looks like a sprite sliding over an unrelated background; no animation.
- Later: tweak hero size; missiles; nicer menu; sound/music/SFX at the end.

## Agreed order (2026-12-04)
1. M3 Look & feel: portrait, health bar, harmonious tile-based art, shadows, animation (PixelLab budget 250).
2. M4 1945-style mechanics: power-ups, special attack, wingmen, levels 1-5 (5 min each), first boss.
3. M5 Money + ship upgrades. 4. Android port (Xiaomi 15T Pro). 5. Menus + sound polish.

## Next: M3 Look & feel (Opus).
