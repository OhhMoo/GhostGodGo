"""Render the browser edition's three short Web Audio envelopes as Unity-importable PCM."""
import array
import math
import random
import wave
from pathlib import Path

rate = 22050
root = Path(__file__).resolve().parents[1] / "Assets/Resources/Sound"
for cue, starts, length in [("die", (0, .095, .195), .09), ("stamp", (0,), .09), ("page", (0,), .15)]:
    rng = random.Random(169)
    result = [0.0] * (math.ceil(rate * (starts[-1] + length)) + 1)
    for i, start in enumerate(starts):
        last = phase = 0
        for n in range(int(length * rate)):
            t = n / rate
            if cue == "page":
                last = .7 * last + .3 * rng.uniform(-1, 1)
                sample = last
            else:
                f0, f1 = (135, 55) if cue == "stamp" else (425 - 75*i, 145)
                phase += f0 * (f1/f0)**(t/length) / rate
                sample = 4 * abs(phase % 1 - .5) - 1
            envelope = t/.008 if t < .008 else .001**((t-.008)/(length-.008))
            result[int(start * rate)+n] += .6 * sample * envelope
    with wave.open(str(root/(cue+".wav")), "wb") as out:
        out.setparams((1, 2, rate, 0, "NONE", "not compressed"))
        pcm = array.array("h", (round(max(-1,min(1,x)) * 32767) for x in result))
        import sys
        if sys.byteorder != "little":
            pcm.byteswap()
        out.writeframes(pcm.tobytes())
