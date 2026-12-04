"""Generate a sound effect or music track with the ElevenLabs API.

Reads ELEVENLABS_API_KEY from the environment or from the git-ignored .env file.
Writes the mp3 to tools/staging/sfx or tools/staging/music, appends a row to
docs/ASSET_LOG.md, then run tools/import_assets.ps1 to bring it into Unity.

  python tools/gen_audio.py sfx   laser_small "short retro laser shot, bright, punchy" --seconds 0.6
  python tools/gen_audio.py music sector1     "heroic 80s synth space battle theme, loopable" --seconds 90
  python tools/gen_audio.py sfx   test "..." --dry-run     # prints the request, spends nothing

Uses only the Python standard library.
"""
import argparse, datetime, json, os, pathlib, sys, urllib.error, urllib.request

ROOT = pathlib.Path(__file__).resolve().parent.parent
API = "https://api.elevenlabs.io/v1"


def load_key():
    key = os.environ.get("ELEVENLABS_API_KEY")
    env = ROOT / ".env"
    if not key and env.exists():
        for line in env.read_text(encoding="utf-8").splitlines():
            if line.strip().startswith("ELEVENLABS_API_KEY="):
                key = line.split("=", 1)[1].strip().strip('"').strip("'")
    if not key:
        sys.exit("ELEVENLABS_API_KEY not set. Put it in .env (see .env.example) or the environment.")
    return key


def request(kind, prompt, seconds):
    if kind == "sfx":
        url = f"{API}/sound-generation?output_format=mp3_44100_128"
        body = {"text": prompt, "duration_seconds": seconds, "prompt_influence": 0.5}
    else:
        url = f"{API}/music?output_format=mp3_44100_128"
        body = {"prompt": prompt, "music_length_ms": int(seconds * 1000)}
    return url, body


def log_asset(path, kind, prompt):
    log = ROOT / "docs" / "ASSET_LOG.md"
    rel = path.relative_to(ROOT).as_posix()
    tool = "ElevenLabs Sound Effects API" if kind == "sfx" else "ElevenLabs Music API"
    row = f"| {rel} | {tool} | {prompt.replace('|', '/')} | {datetime.date.today()} | ElevenLabs terms of your plan; private use |\n"
    with log.open("a", encoding="utf-8") as f:
        f.write(row)


def main():
    p = argparse.ArgumentParser()
    p.add_argument("kind", choices=["sfx", "music"])
    p.add_argument("name", help="file name without extension")
    p.add_argument("prompt")
    p.add_argument("--seconds", type=float, default=None, help="sfx 0.5-30, music 10-300")
    p.add_argument("--dry-run", action="store_true")
    a = p.parse_args()
    if a.kind == "music" and not a.seconds:
        a.seconds = 60
    url, body = request(a.kind, a.prompt, a.seconds)
    out = ROOT / "tools" / "staging" / ("sfx" if a.kind == "sfx" else "music") / f"{a.name}.mp3"
    if a.dry_run:
        print(json.dumps({"url": url, "body": body, "out": str(out)}, indent=2))
        return
    req = urllib.request.Request(url, data=json.dumps(body).encode(), method="POST",
                                 headers={"xi-api-key": load_key(), "Content-Type": "application/json"})
    try:
        with urllib.request.urlopen(req, timeout=300) as r:
            data = r.read()
    except urllib.error.HTTPError as e:
        sys.exit(f"ElevenLabs error {e.code}: {e.read().decode(errors='replace')[:500]}")
    out.parent.mkdir(parents=True, exist_ok=True)
    out.write_bytes(data)
    log_asset(out, a.kind, a.prompt)
    print(f"Saved {out} ({len(data) // 1024} KB). Now run: tools/import_assets.ps1")


if __name__ == "__main__":
    main()
