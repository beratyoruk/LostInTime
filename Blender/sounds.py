"""Oyunun özgün sesleri: kısa efektler ve döngülü arka plan müziği (hepsi hesaplanarak üretilir).

Üretir: Assets/Sounds/*.wav
"""
import os
import sys
import wave

sys.path.append(os.path.dirname(os.path.abspath(__file__)))
import numpy as np
from common import ASSETS

RATE = 22050


def note(semitone):
    """A4 = 0 kabul edilerek nota frekansı."""
    return 440.0 * 2 ** (semitone / 12)


def tone(frequency, seconds, decay=4.0, harmonics=(1, 0.35, 0.12)):
    t = np.arange(int(RATE * seconds)) / RATE
    wave_sum = sum(a * np.sin(2 * np.pi * frequency * (i + 1) * t) for i, a in enumerate(harmonics))
    attack = np.minimum(1, t / 0.008)
    return wave_sum * attack * np.exp(-decay * t)


def mix(seconds, parts):
    """parts: (başlangıç saniyesi, ses, şiddet) listesi."""
    out = np.zeros(int(RATE * seconds))
    for start, sound, volume in parts:
        begin = int(start * RATE)
        length = min(len(sound), len(out) - begin)
        out[begin:begin + length] += sound[:length] * volume
    return out


def save(name, data, peak=0.8):
    folder = os.path.join(ASSETS, "Sounds")
    os.makedirs(folder, exist_ok=True)
    data = data / max(1e-6, np.max(np.abs(data))) * peak
    with wave.open(os.path.join(folder, name), "wb") as file:
        file.setnchannels(1)
        file.setsampwidth(2)
        file.setframerate(RATE)
        file.writeframes((data * 32767).astype(np.int16).tobytes())
    print("SAVED:", name)


def music():
    """32 saniyelik sakin döngü: Am - F - C - G akorları, çan arpejleri ve saat tik takları."""
    seconds, chord_length = 32.0, 4.0
    total = int(RATE * seconds)
    out = np.zeros(total)
    chords = [(-24, -12, -9, -5), (-28, -16, -12, -9), (-21, -14, -9, -5), (-26, -14, -10, -7)] * 2

    def add(start, sound, volume):
        """Sona taşan sesi başa ekler; böylece döngüde kesinti duyulmaz."""
        index = (int(start * RATE) + np.arange(len(sound))) % total
        np.add.at(out, index, sound * volume)

    for i, chord in enumerate(chords):
        t = np.arange(int(RATE * (chord_length + 2.5))) / RATE
        envelope = np.minimum(1, t / 1.6) * np.minimum(1, (t[-1] - t) / 2.4)
        for j, semitone in enumerate(chord):
            frequency = note(semitone)
            pad = np.sin(2 * np.pi * frequency * t) + 0.5 * np.sin(2 * np.pi * frequency * 1.003 * t) + 0.18 * np.sin(4 * np.pi * frequency * t)
            add(i * chord_length, pad * envelope, 0.20 if j else 0.30)
        pattern = [1, 2, 3, 2, 1, 3, 2, 3]
        for step, voice in enumerate(pattern):
            if (i + step) % 5 != 4:
                add(i * chord_length + step * 0.5, tone(note(chord[voice] + 12), 1.6, 3.2, (1, 0.2, 0.05)), 0.15)
    tick = tone(2100, 0.05, 90, (1,))
    tock = tone(1600, 0.05, 90, (1,))
    for beat in range(int(seconds)):
        add(beat, tick if beat % 2 == 0 else tock, 0.06)
    save("Music.wav", out, peak=0.7)


def noise(seconds, decay, low, high, seed=1):
    """Verilen frekans aralığındaki kısa hışırtı: adım, taş sürtünmesi, rüzgâr."""
    n = int(RATE * seconds)
    spectrum = np.fft.rfft(np.random.default_rng(seed).normal(size=n))
    frequency = np.fft.rfftfreq(n, 1 / RATE)
    spectrum *= np.exp(-((np.log(np.maximum(frequency, 1)) - np.log((low * high) ** 0.5)) / np.log(high / low) * 1.6) ** 2)
    data = np.fft.irfft(spectrum, n)
    t = np.arange(n) / RATE
    return data / np.max(np.abs(data)) * np.minimum(1, t / 0.006) * np.exp(-decay * t)


def sweep(start, end, seconds, decay=2.0):
    """Frekansı kayan ses: portal ve enerji."""
    t = np.arange(int(RATE * seconds)) / RATE
    frequency = start * (end / start) ** (t / seconds)
    phase = 2 * np.pi * np.cumsum(frequency) / RATE
    return (np.sin(phase) + 0.4 * np.sin(2.01 * phase)) * np.sin(np.pi * np.minimum(1, t / seconds)) ** 0.7 * np.exp(-decay * t)


save("Correct.wav", mix(0.7, [(0, tone(note(3), 0.5, 7), 0.8), (0.09, tone(note(7), 0.5, 7), 0.8), (0.18, tone(note(15), 0.5, 6), 1)]))
save("Wrong.wav", mix(0.6, [(0, tone(note(-14), 0.4, 7, (1, 0.6, 0.4, 0.2)), 1), (0.16, tone(note(-18), 0.44, 6, (1, 0.6, 0.4, 0.2)), 1)]))
save("Warning.wav", mix(0.5, [(0, tone(note(12), 0.12, 18), 1), (0.2, tone(note(12), 0.2, 18), 1)]), peak=0.55)
save("Success.wav", mix(2.0, [(i * 0.12, tone(note(n), 1.2, 3.2), 0.8) for i, n in enumerate((-9, -5, -2, 3, 7, 10, 15))]))
save("Fail.wav", mix(1.5, [(i * 0.24, tone(note(n), 0.8, 4, (1, 0.5, 0.25)), 1) for i, n in enumerate((-2, -5, -9, -14))]))

# ---------------------------------------------------------------- Sahnelerin sesleri

save("Portal.wav", mix(1.1, [(0, sweep(180, 900, 1.0, 1.2), 0.7), (0.05, sweep(270, 1350, 0.95, 1.4), 0.4), (0, noise(1.0, 2.5, 500, 4000, 3), 0.25)]), peak=0.6)
save("Place.wav", mix(0.35, [(0, tone(note(-9), 0.3, 16), 0.8), (0.05, tone(note(-2), 0.28, 14), 0.6), (0, noise(0.08, 50, 800, 5000), 0.4)]), peak=0.6)
save("Rotate.wav", mix(0.2, [(0, noise(0.05, 80, 1500, 7000, 5), 0.7), (0.0, tone(note(-7), 0.12, 35), 0.6), (0.09, noise(0.05, 90, 1800, 7000, 6), 0.8)]), peak=0.45)
save("Power.wav", mix(0.6, [(0, sweep(420, 1260, 0.4, 2), 0.6), (0.2, tone(note(15), 0.4, 8), 0.5)]), peak=0.5)
save("Step.wav", mix(0.12, [(0, noise(0.1, 45, 250, 1600, 8), 1), (0, tone(150, 0.08, 45, (1,)), 0.5)]), peak=0.28)
save("Push.wav", mix(0.5, [(0, noise(0.48, 6, 120, 900, 9), 1), (0, tone(70, 0.3, 10, (1, 0.5)), 0.6)]), peak=0.6)
save("Blocked.wav", mix(0.22, [(0, tone(130, 0.2, 22, (1, 0.6, 0.3)), 1), (0, noise(0.06, 60, 200, 1500, 10), 0.5)]), peak=0.5)
save("Gear.wav", mix(1.1, [(i * 0.13, noise(0.05, 70, 1200, 6000, 20 + i), 0.7) for i in range(7)] + [(0, tone(note(-21), 1.0, 2.5, (1, 0.7, 0.4)), 0.5), (0.8, tone(note(3), 0.3, 9), 0.6)]), peak=0.6)
for i, semitone in enumerate((3, 5, 7, 10, 12)):  # her kitabın notası (pentatonik: her sıra kulağa hoş gelir)
    save(f"Note{i + 1}.wav", mix(1.1, [(0, tone(note(semitone), 1.1, 3.6, (1, 0.4, 0.18, 0.06)), 1), (0, tone(note(semitone + 12), 0.6, 8), 0.25)]), peak=0.7)
music()
