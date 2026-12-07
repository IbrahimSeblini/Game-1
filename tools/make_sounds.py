"""Synthesizes temporary sound effects and a looping tune (our own work, standard library only).

Run from the project root: python tools/make_sounds.py
They are stand-ins until a licensed sound pack is dropped in.
"""
import math
import random
import struct
import wave
from pathlib import Path

RATE = 22050
ROOT = Path(__file__).resolve().parent.parent / "Assets" / "_Project" / "Audio"
random.seed(7)


def save(folder, name, samples):
    peak = max(1.0, max(abs(s) for s in samples))
    path = ROOT / folder / f"{name}.wav"
    path.parent.mkdir(parents=True, exist_ok=True)
    with wave.open(str(path), "wb") as out:
        out.setnchannels(1)
        out.setsampwidth(2)
        out.setframerate(RATE)
        out.writeframes(b"".join(struct.pack("<h", int(s / peak * 30000)) for s in samples))
    print(path)


def square(phase, duty=0.5):
    return 1.0 if phase % 1.0 < duty else -1.0


def triangle(phase):
    return 4.0 * abs(phase % 1.0 - 0.5) - 1.0


def sweep(seconds, start, end, duty, volume=0.5):
    out, phase = [], 0.0
    count = int(seconds * RATE)
    for i in range(count):
        t = i / count
        phase += (start + (end - start) * t) / RATE
        out.append(square(phase, duty) * volume * (1 - t) ** 2)
    return out


def explosion(seconds, rumble):
    out, held, low, phase = [], 0.0, 0.0, 0.0
    count = int(seconds * RATE)
    for i in range(count):
        t = i / count
        if i % (3 + int(t * 14)) == 0:
            held = random.uniform(-1, 1)
        low += (held - low) * 0.35
        phase += (rumble * (1 - 0.6 * t)) / RATE
        out.append((low * 0.8 + math.sin(phase * math.tau) * 0.5) * (1 - t) ** 2)
    return out


def note(midi):
    return 440.0 * 2 ** ((midi - 69) / 12)


def tone(buffer, start, seconds, midi, volume, shape):
    first = int(start * RATE)
    count = int(seconds * RATE)
    freq = note(midi)
    for i in range(count):
        if first + i >= len(buffer):
            break
        envelope = min(1.0, i / 120) * (1 - i / count)
        buffer[first + i] += shape(freq * i / RATE) * volume * envelope


def fanfare():
    out = [0.0] * int(RATE * 1.8)
    for step, midi in enumerate([60, 64, 67, 72]):
        tone(out, step * 0.16, 0.3, midi, 0.35, lambda p: square(p, 0.25))
    for midi in [60, 64, 67, 72]:
        tone(out, 0.66, 1.1, midi, 0.22, triangle)
    return out


def tune():
    """16 bars in D minor at 140 BPM: bass, arpeggio, lead and drums."""
    beat = 60 / 140
    bars = 16
    out = [0.0] * int(round(bars * 4 * beat * RATE))
    chords = [(38, (62, 65, 69)), (34, (58, 62, 65)), (36, (60, 64, 67)), (33, (57, 61, 64))]
    melody = [
        [(0, 74, 1.5), (1.5, 77, .5), (2, 81, 2)],
        [(0, 82, 1), (1, 81, 1), (2, 77, 2)],
        [(0, 79, 1.5), (1.5, 76, .5), (2, 72, 1), (3, 76, 1)],
        [(0, 76, 1), (1, 73, 1), (2, 69, 2)],
    ]
    for bar in range(bars):
        root, notes = chords[bar % 4]
        at = bar * 4 * beat
        for eighth in range(8):
            tone(out, at + eighth * beat / 2, beat / 2, root + (12 if eighth % 2 else 0), 0.30, triangle)
        for step in range(16):
            tone(out, at + step * beat / 4, beat / 4, notes[step % 3], 0.07, lambda p: square(p, 0.125))
        if bar >= 4:
            for when, midi, length in melody[bar % 4]:
                tone(out, at + when * beat, length * beat, midi - (12 if bar >= 12 else 0), 0.16,
                     lambda p: square(p, 0.5))
        for quarter in range(4):
            first = int((at + quarter * beat) * RATE)
            if quarter % 2 == 0:  # kick
                for i in range(int(0.11 * RATE)):
                    t = i / RATE
                    out[first + i] += math.sin(math.tau * (110 * t - 320 * t * t)) * 0.55 * (1 - i / (0.11 * RATE))
            else:  # snare
                for i in range(int(0.09 * RATE)):
                    out[first + i] += random.uniform(-1, 1) * 0.22 * (1 - i / (0.09 * RATE)) ** 2
    return out


save("SFX", "player_shot", sweep(0.07, 1250, 480, 0.25, 0.35))
save("SFX", "enemy_shot", sweep(0.18, 420, 190, 0.5, 0.45))
save("SFX", "enemy_explosion", explosion(0.45, 90))
save("SFX", "player_explosion", explosion(1.1, 70))
save("SFX", "level_complete", fanfare())
save("Music", "level1_loop", tune())


def pickup():
    out = [0.0] * int(RATE * 0.45)
    for step, midi in enumerate([72, 76, 79, 84]):
        tone(out, step * 0.06, 0.2, midi, 0.3, lambda p: square(p, 0.25))
    return out


def lightning(seconds):
    """Crackling noise bursts over a rising hum."""
    out, held, phase = [], 0.0, 0.0
    count = int(seconds * RATE)
    for i in range(count):
        t = i / count
        if random.random() < 0.08:
            held = random.uniform(-1, 1)
        crackle = held * (0.6 if random.random() < 0.5 + 0.4 * math.sin(t * 60) else 0.1)
        phase += (90 + 260 * t) / RATE
        out.append((crackle * 0.7 + square(phase, 0.5) * 0.25) * min(1.0, i / 400) * (1 - t) ** 0.7)
    return out


save("SFX", "pickup", pickup())
save("SFX", "power_down", sweep(0.3, 700, 160, 0.5, 0.4))
save("SFX", "star_lance", lightning(1.6))


def boss_tune():
    """8 bars in E minor at 160 BPM: pounding bass, a menacing half-step motif and heavy drums."""
    beat = 60 / 160
    bars = 8
    out = [0.0] * int(round(bars * 4 * beat * RATE))
    roots = [40, 40, 41, 40, 43, 41, 40, 39]
    motif = [(0, 76, .5), (.5, 77, .5), (1, 76, 1), (2.5, 71, .5), (3, 70, 1)]
    for bar in range(bars):
        root = roots[bar]
        at = bar * 4 * beat
        for sixteenth in range(16):
            tone(out, at + sixteenth * beat / 4, beat / 4, root + (12 if sixteenth % 4 == 2 else 0), 0.28,
                 lambda p: square(p, 0.5))
        for when, midi, length in motif:
            tone(out, at + when * beat, length * beat, midi - (0 if bar % 2 == 0 else 3), 0.14,
                 lambda p: square(p, 0.25))
        for eighth in range(8):
            first = int((at + eighth * beat / 2) * RATE)
            if eighth % 4 in (0, 3):  # kick
                for i in range(int(0.12 * RATE)):
                    t = i / RATE
                    out[first + i] += math.sin(math.tau * (95 * t - 300 * t * t)) * 0.6 * (1 - i / (0.12 * RATE))
            elif eighth % 4 == 2:  # snare
                for i in range(int(0.1 * RATE)):
                    out[first + i] += random.uniform(-1, 1) * 0.26 * (1 - i / (0.1 * RATE)) ** 2
    return out


save("Music", "boss_loop", boss_tune())


def shield_block():
    """A bright ping over a falling hum: the ship's shield taking a hit."""
    count = int(0.42 * RATE)
    out, hum, ping = [], 0.0, 0.0
    for i in range(count):
        t = i / count
        hum += (330 - 150 * t) / RATE
        ping += 1560 / RATE
        wobble = 1 + 0.25 * math.sin(math.tau * 18 * i / RATE)
        out.append((triangle(hum) * 0.5 * wobble + math.sin(ping * math.tau) * 0.35 * (1 - t) ** 6) * (1 - t) ** 1.5)
    return out


save("SFX", "shield_block", shield_block())
