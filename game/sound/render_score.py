"""Render the original casebook underscore to a loopable, mono Ogg/Vorbis track."""
from array import array
from math import cos, exp, pi, sin
from pathlib import Path
from random import Random
import subprocess

rate = 24000
duration = 32
size = rate * duration
samples = [0.0] * size
notes = [
    (0.4, 62), (1.65, 69), (3.1, 72), (5.6, 67),
    (8.1, 65), (9.8, 62), (12.2, 57), (14.5, 60),
    (16.45, 62), (18.7, 69), (19.15, 74), (22.15, 72),
    (24.5, 67), (26.55, 65), (28.6, 60), (30.4, 57)
]
for onset, midi in notes:
    frequency = 440 * 2 ** ((midi - 69) / 12)
    for i in range(int(rate * 3.2)):
        t = i / rate
        wave = 2 * pi * frequency * t
        pluck = (sin(wave) + 0.38 * sin(2.002 * wave) * exp(-t * 2.8)
                 + 0.19 * sin(4.003 * wave) * exp(-t * 5))
        env = min(1, t * 140) * exp(-1.72 * t) * min(1, (3.2 - t) * 3)
        spot = (round(onset * rate) + i) % size
        samples[spot] += pluck * env * 0.23
        samples[(spot + int(rate * 0.245)) % size] += pluck * env * 0.039
rng = Random(1878)
hush = 0
pcm = array("h")
for i, val in enumerate(samples):
    t = i / rate
    # Frequencies and swells span integral cycles to meet cleanly at the seam.
    low = 0.028 * sin(2 * pi * 73.4375 * t) + 0.014 * sin(2 * pi * 110 * t)
    hush = 0.93 * hush + 0.07 * rng.uniform(-1, 1)
    pcm.append(round(32767 * (val + low * (0.65 - 0.35 * cos(2*pi*t/16)) + 0.014*hush)))
target = Path(__file__).resolve().parents[1] / "slice/sound/evening-register.ogg"
subprocess.run(["ffmpeg","-hide_banner","-loglevel","error","-y","-f","s16le","-ar",str(rate),
    "-ac","1","-i","pipe:0","-c:a","libvorbis","-q:a","3","-metadata",
    "title=Evening Register",str(target)],input=pcm.tobytes(),check=True)
