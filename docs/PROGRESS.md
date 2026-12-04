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

## Milestone 1 — built, awaiting owner playtest
- Scene `Scenes/Level.unity`: move (WASD/arrows/stick/hold left mouse), auto-fire, one enemy type with a warned aimed shot, one-hit death, restart after 0.7 s.
- Placeholder art; no sound yet. Balance in `Data/`. Rebuild scene/prefabs: menu Game > Build Milestone 1 Level (keeps Data assets).
- 9/9 tests pass, Windows build OK. Not checked: gamepad, feel, frame rate, the built exe running.

## Next: owner playtest feedback, then Milestone 2.
