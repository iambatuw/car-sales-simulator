"""Small deterministic synthesis and mixing library for the Kıyı soundtrack.

All sounds originate here. Instruments use physical decay approximations, FM,
additive synthesis and filtered noise. No recordings, sample packs or MIDI inputs.
"""
from __future__ import annotations

from math import pi
from pathlib import Path

import numpy as np
import soundfile as sf
from scipy import signal
from scipy.fft import irfft, rfft

SR = 44100
TAU = 2 * pi


def clock(seconds: float, sr: int = SR):
    return np.arange(round(seconds * sr), dtype=np.float64) / sr


def hz(note: float):
    return 440 * 2 ** ((note - 69) / 12)


def phase(frequencies, sr=SR):
    """Radians from a possibly time-varying oscillator frequency."""
    return np.cumsum(frequencies, dtype=np.float64) * (TAU / sr)


def fade(t, attack=.005, release=.008):
    a = np.minimum(1., t / attack)
    b = np.minimum(1., (t[-1] - t) / release)
    return np.sin(.5 * pi * a) ** 2 * np.sin(.5 * pi * b) ** 2


def peak(x):
    return float(np.max(np.abs(x)))


def rms(x):
    return float(np.sqrt(np.mean(np.square(x))))


def normalized(x, level=1.):
    return x * (level / max(peak(x), 1.e-9))


def energy(x, level=1.):
    return x * (level / max(rms(x), 1.e-9))


def filter_audio(x, low=0., high=0., sr=SR, order=2, circular=False):
    if low and high:
        cutoff, kind = [low, high], "bandpass"
    elif low:
        cutoff, kind = low, "highpass"
    elif high:
        cutoff, kind = high, "lowpass"
    else:
        return x
    coeff = signal.butter(order, cutoff, btype=kind, fs=sr, output="sos")
    if not circular:
        return signal.sosfilt(coeff, x, axis=0)
    # Roll the filter state in from the preceding lap to avoid an edge transient.
    n = min(len(x), sr)
    return signal.sosfilt(coeff, np.concatenate((x[-n:], x)), axis=0)[n:]


def noise(rng, t, low, high, sr=SR, circular=False):
    return energy(filter_audio(rng.standard_normal(len(t)), low, high, sr=sr, circular=circular))


def stereo(x, pan):
    pan = (np.asarray(pan) + 1.) * .25 * pi
    return np.column_stack((x * np.cos(pan), x * np.sin(pan)))


def add(dst, src, at, sr=SR, wrap=True):
    """Put sound at a time in seconds. Fold tails back onto the downbeat on loops."""
    pos = round(at * sr)
    if wrap:
        pos %= len(dst)
    else:
        if pos < 0:
            src, pos = src[-pos:], 0
        if pos >= len(dst):
            return
    first = min(len(src), len(dst) - pos)
    dst[pos:pos+first] += src[:first]
    if first != len(src) and wrap:
        dst[:len(src)-first] += src[first:]


def room(x, rng, rt60=1.3, pre=.023, sr=SR, circular=True):
    """Decaying stereo reflections. Short room modes and diffuse, damped late tail."""
    t = clock(rt60, sr)
    wet = np.zeros((len(x), 2), dtype=np.float32)
    for ch in range(2):
        # Sparse early taps followed by a progressively darker dense field.
        impulse = (noise(rng, t, 235, 5950, sr) * np.exp(-11.7 * t / rt60)
                   + noise(rng, t, 170, 2440, sr) * np.exp(-7.1 * t / rt60))
        impulse *= np.clip((t - pre - .012) * 33, 0, 1)
        impulse /= np.linalg.norm(impulse)
        for delay, strength in ((.001, .25), (.012, -.21), (.021, .17), (.043, -.12), (.061, .12)):
            impulse[round((pre + delay + rng.uniform(0, .004)) * sr)] += strength
        signal_in = x if x.ndim == 1 else .74 * x[:, ch] + .26 * x[:, 1-ch]
        if circular:
            wet[:, ch] = irfft(rfft(signal_in) * rfft(impulse, n=len(x)), n=len(x))
        else:
            wet[:, ch] = signal.fftconvolve(signal_in, impulse, mode="full")[:len(x)]
    return wet


def master(x, level, saturation=1.1, sr=SR, low=25, circular=False, high=0):
    x = filter_audio(x, low=low, high=high, sr=sr, circular=circular)
    x = normalized(np.tanh(normalized(x, saturation)), level)
    if not circular:
        envelope = fade(clock(len(x) / sr, sr), .005, min(.022, len(x) / sr / 4))
        x *= envelope if x.ndim == 1 else envelope[:, None]
    return x


def write(out: Path, name: str, x, sr=SR, *, loop=False, ogg=False, compression=.27):
    """Write the real asset, decode it and measure the on-disk result."""
    out.mkdir(parents=True, exist_ok=True)
    path = out / (name + (".ogg" if ogg else ".wav"))
    x = np.asarray(x, dtype=np.float32)
    if not np.isfinite(x).all() or peak(x) >= 1:
        raise ValueError(f"Bad PCM for {name}")
    if ogg:
        # Keep codec buffers small. Some Windows Vorbis builds allocate the
        # raw input block on the thread stack before the first encode pass.
        with sf.SoundFile(path, "w", sr, x.shape[1] if x.ndim == 2 else 1,
                          subtype="VORBIS", compression_level=compression) as encoded:
            for offset in range(0, len(x), 4096):
                encoded.write(x[offset:offset + 4096])
    else:
        sf.write(path, x, sr, subtype="PCM_16")
    data, rate = sf.read(path, dtype="float32", always_2d=True)
    if rate != sr or len(data) != len(x) or not .001 < rms(data) or peak(data) > .985:
        raise ValueError(f"Unexpected coded levels or length for {name}")
    delta = np.abs(np.diff(data, axis=0))
    seam = peak(data[-1] - data[0])
    if loop and seam > np.percentile(delta, 99.99) + .002:
        raise ValueError(f"Loop seam transient in {name} at {seam:.6f}")
    if not loop and peak(data[[0, -1]]) > .001:
        raise ValueError(f"Unfaded effect {name}")
    print(f"{path.name:21} {len(data)/rate:6.3f}s {data.shape[1]}ch {rate} Hz "
          f"peak {20*np.log10(peak(data)):6.2f} dBFS  rms {20*np.log10(rms(data)):6.2f} dBFS "
          f"edge {seam:.5f} {path.stat().st_size/1024:6.1f} KiB", flush=True)
