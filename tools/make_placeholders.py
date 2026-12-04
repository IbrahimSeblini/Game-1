"""Create placeholder assets with no external tools (stdlib only):
a 16x16 ship sprite PNG and a short synthesized laser WAV, written to tools/staging."""
import math, pathlib, struct, wave, zlib, random

ROOT = pathlib.Path(__file__).resolve().parent
ship = ["......RR......",
        ".....RWWR.....",
        ".....RBBR.....",
        "....RRBBRR....",
        "...YRRRRRRY...",
        "..RRRRWWRRRR..",
        ".RRBRRRRRRBRR.",
        "RRBBRRRRRRBBRR",
        "RR..RRYYRR..RR",
        "R....OOOO....R",
        ".....O..O....."]
pal = {"R": (220, 40, 40, 255), "W": (255, 255, 255, 255), "B": (40, 90, 220, 255),
       "Y": (250, 210, 40, 255), "O": (255, 140, 20, 255), ".": (0, 0, 0, 0)}

def png(path, rows):
    w, h = 16, 16
    pix = [[(0, 0, 0, 0)] * w for _ in range(h)]
    for y, line in enumerate(rows):
        for x, c in enumerate(line):
            pix[y + 2][x + 1] = pal[c]
    raw = b"".join(b"\x00" + b"".join(bytes(p) for p in row) for row in pix)
    chunk = lambda t, d: struct.pack(">I", len(d)) + t + d + struct.pack(">I", zlib.crc32(t + d) & 0xffffffff)
    data = b"\x89PNG\r\n\x1a\n" + chunk(b"IHDR", struct.pack(">IIBBBBB", w, h, 8, 6, 0, 0, 0)) \
        + chunk(b"IDAT", zlib.compress(raw)) + chunk(b"IEND", b"")
    path.write_bytes(data)

def laser(path, sr=44100, dur=0.25):
    with wave.open(str(path), "wb") as f:
        f.setnchannels(1); f.setsampwidth(2); f.setframerate(sr)
        phase, frames = 0.0, bytearray()
        for i in range(int(sr * dur)):
            t = i / sr
            freq = 1800 * math.exp(-t * 9) + 200
            phase += 2 * math.pi * freq / sr
            s = (1 if math.sin(phase) > 0 else -1) * 0.35 * math.exp(-t * 10)
            frames += struct.pack("<h", int(s * 32767))
        f.writeframes(bytes(frames))

(ROOT / "staging/sprites").mkdir(parents=True, exist_ok=True)
(ROOT / "staging/sfx").mkdir(parents=True, exist_ok=True)
png(ROOT / "staging/sprites/placeholder_ship.png", ship)
laser(ROOT / "staging/sfx/placeholder_laser.wav")
print("placeholders written to tools/staging")
