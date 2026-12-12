"""Synthesize 16-bit mono 44.1kHz WAV Foley cues for Ghost God Go: The Bureau Desk."""
import math
import random
import struct
import wave
from pathlib import Path

SAMPLE_RATE = 44100
OUT_DIR = Path(__file__).resolve().parents[1] / "Assets/Resources/Sound"


def write_wav(path: Path, samples: list[float]) -> None:
    """Write floating-point samples in [-1, 1] as 16-bit signed little-endian mono PCM."""
    path.parent.mkdir(parents=True, exist_ok=True)
    # Remove any residual DC offset and gently fade ends to prevent clicks.
    if samples:
        mean = sum(samples) / len(samples)
        samples = [s - mean for s in samples]
        fade = min(64, len(samples) // 8)
        for i in range(fade):
            gain = i / fade
            samples[i] *= gain
            samples[-1 - i] *= gain

    pcm = bytearray(len(samples) * 2)
    for i, x in enumerate(samples):
        clamped = max(-1.0, min(1.0, x))
        struct.pack_into("<h", pcm, i * 2, int(round(clamped * 32767.0)))

    with wave.open(str(path), "wb") as wf:
        wf.setnchannels(1)
        wf.setsampwidth(2)
        wf.setframerate(SAMPLE_RATE)
        wf.writeframes(bytes(pcm))


def make_stamp() -> list[float]:
    """Wooden stamp thud + crisp desk slap."""
    rng = random.Random(16901)
    duration = 0.24
    n_samples = int(SAMPLE_RATE * duration)
    buf = [0.0] * n_samples

    phase_thud = 0.0
    phase_body = 0.0
    lp = 0.0
    hp_prev = 0.0
    hp_out = 0.0

    for i in range(n_samples):
        t = i / SAMPLE_RATE

        # Primary wooden thud (pitch drops quickly from 175 Hz to 54 Hz).
        f_thud = 54.0 + 121.0 * math.exp(-t * 36.0)
        phase_thud += 2.0 * math.pi * f_thud / SAMPLE_RATE
        env_thud = min(1.0, t / 0.003) * math.exp(-t * 22.0)
        thud = math.sin(phase_thud) * env_thud

        # Hollow wood block resonance (~320 Hz and ~690 Hz).
        phase_body += 2.0 * math.pi * 320.0 / SAMPLE_RATE
        env_body = min(1.0, t / 0.002) * math.exp(-t * 48.0)
        wood = (0.55 * math.sin(phase_body) + 0.25 * math.sin(phase_body * 2.16)) * env_body

        # Crisp slap transient (bandpassed noise burst, ~18ms).
        noise = rng.uniform(-1.0, 1.0)
        lp += 0.35 * (noise - lp)
        hp_out = 0.84 * (hp_out + lp - hp_prev)
        hp_prev = lp
        slap = hp_out * math.exp(-t * 145.0) * 0.85

        # Tiny secondary handle settle tap around t = 0.068s.
        settle = 0.0
        if t >= 0.068:
            ts = t - 0.068
            settle = (
                math.sin(2.0 * math.pi * 240.0 * ts)
                * math.exp(-ts * 95.0)
                * 0.14
            )

        buf[i] = 0.62 * thud + 0.30 * wood + 0.42 * slap + settle

    return buf


def make_paper() -> list[float]:
    """Crisp paper swipe rustle across a wooden desk."""
    rng = random.Random(16902)
    duration = 0.25
    n_samples = int(SAMPLE_RATE * duration)
    buf = [0.0] * n_samples

    lp1 = 0.0
    lp2 = 0.0
    hp_prev = 0.0
    hp_out = 0.0

    for i in range(n_samples):
        t = i / SAMPLE_RATE
        raw = rng.uniform(-1.0, 1.0)
        # Two-stage bandpass emphasizing crisp paper fibers (~1.2–5 kHz).
        lp1 += 0.42 * (raw - lp1)
        lp2 += 0.36 * (lp1 - lp2)
        hp_out = 0.78 * (hp_out + lp2 - hp_prev)
        hp_prev = lp2

        # Double-swell slide envelope (sheet lift + swipe settle).
        env1 = math.exp(-((t - 0.045) / 0.038) ** 2)
        env2 = 0.72 * math.exp(-((t - 0.125) / 0.058) ** 2)
        crinkle = 0.75 + 0.25 * math.sin(2.0 * math.pi * 38.0 * t + 0.4 * math.sin(2.0 * math.pi * 11.0 * t))
        attack = min(1.0, t / 0.010)
        tail = math.exp(-max(0.0, t - 0.16) * 26.0)

        buf[i] = hp_out * (env1 + env2) * crinkle * attack * tail * 0.95

    return buf


def make_brush() -> list[float]:
    """Sumi ink brush bristle scratch on washi paper."""
    rng = random.Random(16903)
    duration = 0.28
    n_samples = int(SAMPLE_RATE * duration)
    buf = [0.0] * n_samples

    lp = 0.0
    hp_prev = 0.0
    hp_out = 0.0
    grain_lp = 0.0

    for i in range(n_samples):
        t = i / SAMPLE_RATE
        raw = rng.uniform(-1.0, 1.0)

        # Softer, warmer bristle band than paper swipe.
        lp += 0.28 * (raw - lp)
        hp_out = 0.86 * (hp_out + lp - hp_prev)
        hp_prev = lp

        # Irregular bristle-fiber amplitude texture.
        grain_lp += 0.012 * (rng.uniform(0.35, 1.0) - grain_lp)

        # Stroke press -> glide -> clean brush lift.
        u = t / duration
        stroke_env = math.sin(math.pi * min(1.0, u)) ** 0.75
        press = 1.0 + 0.35 * math.exp(-((t - 0.05) / 0.03) ** 2)
        # Subtle papery drag resonance.
        drag = math.sin(2.0 * math.pi * (820.0 - 240.0 * u) * t) * 0.06 * hp_out

        buf[i] = (hp_out * grain_lp * 1.15 + drag) * stroke_env * press * 0.68

    return buf


def make_punch() -> list[float]:
    """Mechanical timecard punch lever click + heavy die clack."""
    rng = random.Random(16904)
    duration = 0.24
    n_samples = int(SAMPLE_RATE * duration)
    buf = [0.0] * n_samples

    hp_prev = 0.0
    hp_out = 0.0

    for i in range(n_samples):
        t = i / SAMPLE_RATE
        noise = rng.uniform(-1.0, 1.0)
        hp_out = 0.72 * (hp_out + noise - hp_prev)
        hp_prev = noise

        sample = 0.0

        # Stage 1 (t = 0.000s): card guide latch click.
        if t < 0.05:
            e1 = min(1.0, t / 0.001) * math.exp(-t * 140.0)
            sample += (
                0.35 * math.sin(2.0 * math.pi * 1680.0 * t)
                + 0.25 * math.sin(2.0 * math.pi * 3120.0 * t)
                + 0.30 * hp_out
            ) * e1 * 0.45

        # Stage 2 (t = 0.052s): heavy steel punch clack + chassis thud.
        if t >= 0.052:
            t2 = t - 0.052
            e_impact = min(1.0, t2 / 0.0012) * math.exp(-t2 * 75.0)
            e_body = min(1.0, t2 / 0.002) * math.exp(-t2 * 30.0)
            metal = (
                0.42 * math.sin(2.0 * math.pi * 1180.0 * t2)
                + 0.34 * math.sin(2.0 * math.pi * 2460.0 * t2)
                + 0.22 * math.sin(2.0 * math.pi * 4190.0 * t2)
                + 0.45 * hp_out
            ) * e_impact
            chassis = (
                0.65 * math.sin(2.0 * math.pi * (145.0 - 45.0 * min(1.0, t2 * 18.0)) * t2)
                + 0.25 * math.sin(2.0 * math.pi * 310.0 * t2)
            ) * e_body
            sample += 0.62 * metal + 0.50 * chassis

        # Stage 3 (t = 0.125s): spring return tick.
        if t >= 0.125:
            t3 = t - 0.125
            e3 = min(1.0, t3 / 0.001) * math.exp(-t3 * 130.0)
            sample += (
                0.40 * math.sin(2.0 * math.pi * 2150.0 * t3)
                + 0.25 * hp_out
            ) * e3 * 0.24

        buf[i] = max(-0.98, min(0.98, sample))

    return buf


def make_bombshell() -> list[float]:
    """Dramatic low two-tone warning chime (D3 -> Ab2/G2 tension drop)."""
    duration = 1.05
    n_samples = int(SAMPLE_RATE * duration)
    buf = [0.0] * n_samples

    # Two overlapping bell/chime strikes: 220 Hz (A3) then 155.56 Hz (Eb3) for stark bureaucratic alarm.
    strikes = [
        (0.00, 220.0, 0.56, 4.2),
        (0.24, 155.56, 0.74, 2.7),
    ]
    # Bell-like partial ratios and relative weights.
    partials = [
        (0.5, 0.28, 1.3),
        (1.0, 0.62, 1.0),
        (2.0, 0.26, 1.8),
        (2.756, 0.14, 2.8),
        (4.07, 0.07, 4.2),
    ]

    for i in range(n_samples):
        t = i / SAMPLE_RATE
        val = 0.0
        for onset, freq, gain, decay in strikes:
            if t < onset:
                continue
            dt = t - onset
            attack = min(1.0, dt / 0.007)
            tone = 0.0
            for ratio, weight, p_decay in partials:
                # Slight beating detune on fundamental for richness.
                env = math.exp(-dt * decay * p_decay)
                tone += weight * math.sin(2.0 * math.pi * freq * ratio * dt) * env
            # Soft hammer click at onset.
            hammer = math.sin(2.0 * math.pi * freq * 5.4 * dt) * math.exp(-dt * 95.0) * 0.12
            val += (tone + hammer) * attack * gain
        buf[i] = math.tanh(val * 1.1) * 0.85

    return buf


def make_tick() -> list[float]:
    """Quiet crisp typewriter click for text crawl."""
    rng = random.Random(16906)
    duration = 0.042
    n_samples = int(SAMPLE_RATE * duration)
    buf = [0.0] * n_samples

    hp_prev = 0.0
    hp_out = 0.0

    for i in range(n_samples):
        t = i / SAMPLE_RATE
        noise = rng.uniform(-1.0, 1.0)
        hp_out = 0.76 * (hp_out + noise - hp_prev)
        hp_prev = noise

        env_fast = min(1.0, t / 0.0006) * math.exp(-t * 240.0)
        env_ring = min(1.0, t / 0.0008) * math.exp(-t * 145.0)

        click = (
            0.48 * hp_out * env_fast
            + 0.38 * math.sin(2.0 * math.pi * 2350.0 * t) * env_ring
            + 0.24 * math.sin(2.0 * math.pi * 4320.0 * t) * env_fast
            + 0.22 * math.sin(2.0 * math.pi * 640.0 * t) * env_fast
        )
        # Keep typewriter ticks subtle and clean.
        buf[i] = click * 0.34

    return buf


def main() -> None:
    cues = {
        "bureau-stamp.wav": make_stamp,
        "bureau-paper.wav": make_paper,
        "bureau-brush.wav": make_brush,
        "bureau-punch.wav": make_punch,
        "bureau-bombshell.wav": make_bombshell,
        "bureau-tick.wav": make_tick,
    }
    for filename, generator in cues.items():
        out_path = OUT_DIR / filename
        samples = generator()
        write_wav(out_path, samples)
        print(f"Wrote {out_path} ({len(samples)} samples, {len(samples) / SAMPLE_RATE:.3f}s)")


if __name__ == "__main__":
    main()
