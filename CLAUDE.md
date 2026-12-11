# CLAUDE.md — Untitled Space Shooter (Unity 6, 2D URP)

A private gift game for the owner's father, played locally on the owner's PC. Not sold or published.
Read `docs/PROGRESS.md` first: it says where we are and what is next. Design: `docs/GDD.md`. Lore: `docs/WORLD_BIBLE.md`.

## Rules
- One milestone at a time; each ends with compile + console check + tests + git commit + playtest instructions, then STOP.
- Test only the sector being worked on (owner): older sectors are already tested. If shared code they use changes,
  say so and ask before running their tests.
- Never claim something works without verifying it; state what was not checked.
- Ask before installing software, spending paid credits (PixelLab, ElevenLabs) or deleting files.
- Balancing data lives in ScriptableObjects under `Assets/_Project/Data`; no magic numbers in code.
- One responsibility per script. Pool bullets, enemies and VFX. One frame per screen refresh: 144 FPS on the owner's
  144 Hz 2560x1440 screen (owner requirement). Measure it each milestone (PerfProbe, see PROGRESS).
- Final art must be fully detailed (owner requirement); simple shapes are placeholders only.
- Art/audio: original designs only (owner's exception: the hero is the owner's own PixelLab design, see WORLD_BIBLE).
  Never put a franchise, character, studio or artist name in any generation prompt.
  Log every asset in `docs/ASSET_LOG.md`. Placeholders until the owner approves a sample.
- Secrets only in `.env` (git-ignored) or environment variables. Never print or commit them.
- Models: Opus for architecture/boss design/stubborn bugs; Sonnet for routine work. Tell the owner when to `/model`.
- Keep this file, GDD and PROGRESS short.

## Environment
- Unity 6000.4.10f1 (owner chose to stay on it; not LTS), URP 2D, new Input System only, Test Framework 1.6.
- Unity Editor must be open; Claude drives it with the Unity CLI (`unity command ...`, `unity status`).
- Repo: https://github.com/IbrahimSeblini/Game-1 (private), branch `main`, Git LFS for images/audio/fonts.

## Structure
```
Assets/_Project/
  Scripts/Runtime  (asmdef Game.Runtime, namespace Game)   Scripts/Editor (Game.Editor)
  Tests/EditMode (Game.Tests.EditMode)  Tests/PlayMode (Game.Tests.PlayMode)
  Data/  Prefabs/  Scenes/  Materials/
  Art/{Sprites,Backgrounds,VFX}   Audio/{Music,SFX}
tools/   scripts (see below)   tools/staging/ = incoming assets (git-ignored)
docs/    GDD, PROGRESS, WORLD_BIBLE, STYLE_GUIDE, ASSET_LOG
```

## Commands (run from the project root in the VS Code terminal)
| Task | Command |
|---|---|
| Is Unity connected? | `unity status` |
| Compile + show errors | `unity recompile` ; `unity command console get --level error` |
| Test the current sector | `.\tools\test.ps1 -Mode EditMode` ; `-Mode PlayMode -Filter SectorThree` ; bot: `-Mode PlayMode -Filter BeatsSector3` |
| Windows build | `.\tools\build.ps1` -> `Builds\Windows\Game.exe` |
| Import staged assets | `.\tools\import_assets.ps1` (staging\sprites, sfx, music) |
| Audio | PixelLab create_music / create_sound_effect (Tier 2) -> `tools\staging`; data in Editor/AudioKits; log in ASSET_LOG |
| Placeholder assets | `python tools\make_placeholders.py` |
| Temporary sounds | `python tools\make_sounds.py` |
| Rebuild scenes (levels, title) | `unity command editor invoke_menu --path "Game/Build Levels"` |
| MCP servers | `claude mcp list` (pixellab must be Connected) |

Gotchas: PlayMode tests must run async (`test run --async-tests true`, then `test status`). Multi-line C# for
`unity command script eval` must go through `--file`, not `--code`, from PowerShell.
