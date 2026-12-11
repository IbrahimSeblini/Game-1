"""Readies generated sound effects for the game: trims silence at the start, evens loudness, fades the tail.

Usage: python tools/prep_sfx.py <in_folder> <out_folder> [target_rms_db] [looping_names]
Each 16-bit WAV in <in_folder> is written to <out_folder> under the same name. The gain brings the clip to the
target average level (RMS dB), but never lifts the peak above -1 dB, so quiet clips are not pushed into clipping.
Clips named in looping_names (comma-separated, no .wav) repeat seamlessly: instead of a fade, their tail is blended
into their start.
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
LOOP_MS = 200     # a looping clip's last 200 ms are blended into its first 200 ms


def prep(src, dst, target, loop=False):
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
    fade = 0 if loop else min(n, rate * FADE_MS // 1000)
    blend = min(n // 4, rate * LOOP_MS // 1000) if loop else 0
    kept = n - blend
    out = array.array("h", bytes(kept * ch * 2))
    for i in range(kept):
        g = gain * (min(1.0, (n - i) / fade) if fade and i >= n - fade else 1.0)
        # Equal-power blend of the tail into the start, so the end runs straight on into the beginning.
        k = i / blend if i < blend else 1.0
        for c in range(ch):
            x = body[i * ch + c] * math.sqrt(k)
            if i < blend:
                x += body[(kept + i) * ch + c] * math.sqrt(1.0 - k)
            out[i * ch + c] = max(-32768, min(32767, round(x * g)))
    with wave.open(dst, "wb") as w:
        w.setnchannels(ch)
        w.setsampwidth(2)
        w.setframerate(rate)
        w.writeframes(out.tobytes())
    return start / rate * 1000, gain_db


def main():
    src, dst = sys.argv[1], sys.argv[2]
    target = float(sys.argv[3]) if len(sys.argv) > 3 else -14.0
    looping = set(sys.argv[4].split(",")) if len(sys.argv) > 4 else set()
    os.makedirs(dst, exist_ok=True)
    for name in sorted(os.listdir(src)):
        if name.endswith(".wav"):
            trimmed, gain = prep(os.path.join(src, name), os.path.join(dst, name), target, name[:-4] in looping)
            print(f"{name[:-4]:24} trimmed {trimmed:5.0f} ms  gain {gain:+5.1f} dB")


if __name__ == "__main__":
    main()
