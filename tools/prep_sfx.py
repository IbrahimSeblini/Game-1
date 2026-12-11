"""Readies generated sound effects for the game: trims silence at the start, evens loudness, fades the tail.

Usage: python tools/prep_sfx.py <in_folder> <out_folder> [target_rms_db]
Each 16-bit WAV in <in_folder> is written to <out_folder> under the same name. The gain brings the clip to the
target average level (RMS dB), but never lifts the peak above -1 dB, so quiet clips are not pushed into clipping.
"""
import array
import math
import os
import sys
import wave

ONSET = 0.05      # start where the sound first reaches 5% of its peak...
LEAD_MS = 4       # ...keeping a few milliseconds before it, so the attack is not cut
FADE_MS = 40      # fade out the last 40 ms, so a clip never ends on a click
PEAK_DB = -1.0


def prep(src, dst, target):
    with wave.open(src) as w:
        ch, width, rate = w.getnchannels(), w.getsampwidth(), w.getframerate()
        if width != 2:
            raise ValueError(f"{src}: only 16-bit WAV is supported")
        data = array.array("h", w.readframes(w.getnframes()))
    frames = len(data) // ch
    peak = max(abs(x) for x in data) or 1
    first = next(i for i in range(frames) if any(abs(data[i * ch + c]) >= peak * ONSET for c in range(ch)))
    start = max(0, first - rate * LEAD_MS // 1000)
    body = data[start * ch:]
    n = len(body) // ch
    rms = math.sqrt(sum(x * x for x in body) / len(body)) / 32768 or 1e-9
    gain_db = min(target - 20 * math.log10(rms), PEAK_DB - 20 * math.log10(peak / 32768))
    gain = 10 ** (gain_db / 20)
    fade = min(n, rate * FADE_MS // 1000)
    out = array.array("h", bytes(len(body) * 2))
    for i in range(n):
        g = gain * (min(1.0, (n - i) / fade) if i >= n - fade else 1.0)
        for c in range(ch):
            out[i * ch + c] = max(-32768, min(32767, round(body[i * ch + c] * g)))
    with wave.open(dst, "wb") as w:
        w.setnchannels(ch)
        w.setsampwidth(2)
        w.setframerate(rate)
        w.writeframes(out.tobytes())
    return start / rate * 1000, gain_db


def main():
    src, dst = sys.argv[1], sys.argv[2]
    target = float(sys.argv[3]) if len(sys.argv) > 3 else -14.0
    os.makedirs(dst, exist_ok=True)
    for name in sorted(os.listdir(src)):
        if name.endswith(".wav"):
            trimmed, gain = prep(os.path.join(src, name), os.path.join(dst, name), target)
            print(f"{name[:-4]:24} trimmed {trimmed:5.0f} ms  gain {gain:+5.1f} dB")


if __name__ == "__main__":
    main()
