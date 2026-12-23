"""Günbatımı Sürüşü, an original instrumental loop for Kıyı. D minor, 100 BPM."""
import numpy as np

from synthesis import SR, TAU, add, clock, energy, fade, filter_audio, hz, master, noise, normalized, phase, room, stereo, write

BEAT = .6
TICK = BEAT / 4
BARS = 24
FRAME_COUNT = round(BARS * 4 * BEAT * SR)

# Each bar carries the bass root and an open electric piano voicing.
# The last two bars resolve through A Phrygian dominant back to D minor.
DM = 38, (53, 57, 60, 64)
GM = 31, (53, 57, 58, 62)
BB = 34, (53, 57, 62, 65)
A7 = 33, (52, 55, 61, 70)
C9 = 36, (52, 55, 58, 62)
FM = 29, (52, 57, 60, 67)
EM = 40, (55, 58, 62, 65)
G9 = 31, (53, 57, 59, 64)
FORM = (DM, GM, BB, A7, DM, C9, BB, A7,
        GM, C9, FM, BB, GM, DM, EM, A7,
        DM, G9, BB, A7, DM, GM, EM, A7)

# (sixteenth, pitch, gate in sixteenths, optional grace pitch).
# Pairs of short attacks borrow the shape of a picked bağlama flourish.
A = (
    ((0, 69, 2.6, 67), (3, 72, .75), (4, 74, 3.8), (9, 72, 1.5), (11, 69, 1.4), (13, 65, 2.4)),
    ((1, 67, 2.1), (3.7, 69, .68), (4.5, 70, 2.6, 69), (8, 69, 1.5), (10, 67, 1), (11.5, 65, 1), (13, 62, 2.2)),
    ((0, 65, 1.6), (2, 69, 2.1), (5, 70, 1.1), (6.5, 69, 2.3), (10, 65, 1.3), (12, 64, 1.2), (14, 62, 1.6)),
    ((0, 61, 2.8, 62), (4, 64, 2.2), (7, 67, 1.4), (9, 70, 1), (10, 69, 2.5, 70), (14, 67, 1.7)),
    ((0, 69, 2.3, 67), (3, 72, .71), (4, 74, 3), (7.5, 76, 1), (9, 77, 2.6, 76), (13, 74, 2)),
    ((1, 72, 3.6, 74), (6, 70, 1.2), (8, 67, 2.8), (12, 64, 1.4), (14, 67, 1.1)),
    ((0, 65, 3), (4.5, 69, 1.3), (6, 70, 2.7, 69), (10, 69, 1.3), (11.5, 65, 1.1), (13, 62, 2.1)),
    ((0, 64, 3), (5, 61, 1.2), (7, 62, .75), (8, 61, 1.25), (10, 58, 1.2), (12, 57, 2.6)),
)
B = (
    ((1, 62, 2.6), (5, 65, 1), (6.5, 67, 3.2, 65), (12, 70, 2.6)),
    ((0, 69, 2.2), (3, 67, 1.6), (6, 64, 3.4), (11, 62, 1), (13, 60, 2.2)),
    ((0, 64, 1.5), (2, 65, 4.4, 64), (8, 69, 3.4), (13, 72, 1.6)),
    ((0, 74, 3.4, 72), (5, 72, 1.2), (7, 69, 1), (9, 65, 3.1), (14, 62, 1.7)),
    ((0, 67, 3, 65), (5, 70, 1.7), (7, 69, 3), (12, 67, 1.8)),
    ((0, 65, 2.8), (4, 64, 1.6), (7, 62, 4.7), (13, 60, 1.4)),
    ((0, 62, 1.5), (3, 64, 1.4), (6, 67, 2.9), (10, 70, 1), (12, 74, 2.8)),
    ((0, 73, 3.2, 74), (5, 70, .9), (6, 69, 1.4), (8, 67, 1.8), (10, 64, 1), (12, 61, 1), (14, 58, .8), (15, 57, .8)),
)
CODA = (
    ((0, 74, 2), (2.5, 72, 1.2), (4, 69, 2.1), (8, 65, 2.4), (11, 64, 1), (13, 62, 2.5)),
    ((0, 67, 1.3), (2, 70, 1.3), (4, 74, 3.5, 72), (9, 72, 1), (10, 70, 1.2), (12, 67, 2.7)),
    ((0, 64, 3.1), (4, 67, 2.4), (8, 70, 2), (11, 69, 1.1), (13, 65, 1.4)),
    ((0, 64, 2.5, 65), (4, 61, 1.4), (6, 58, 1.2), (8, 57, 1.7), (12, 61, .8), (13, 64, .75), (14, 67, 1.3)),
)


def piano(note, hold, tremolo):
    t = clock(hold + .35)
    f = hz(note)
    a = TAU * t * f
    # Tine and slightly detuned pickup. The bright bell decays into a soft reed tone.
    fm = (.66 * np.exp(-11 * t) + .13) * np.sin(a * 2.002)
    core = np.sin(a + fm) + .26 * np.sin(.9986 * a + .3 + fm)
    hammer = .23 * np.sin(a * 3.006 + .18 * np.sin(4 * a)) * np.exp(-13 * t)
    result = (core + hammer) * (.86 + .14 * np.sin(TAU * 4.6 * t + tremolo))
    result *= (1 - np.exp(-230 * t)) * np.exp(-1.1 * t - 14 * np.maximum(0, t - hold))
    return result * fade(t, release=.07)


def bass(rng, note, hold, previous=None):
    t = clock(hold + .098)
    f = hz(note)
    # A quick fret slide on anticipations; let the low partial sustain.
    slide = 0 if previous is None else (hz(previous) - f) * np.exp(-65 * t)
    a = phase(f * (1 + .035 * np.exp(-61 * t)) + slide)
    harmonic = (np.sin(a) + .44 * np.sin(2 * a - .31) * np.exp(-4 * t)
                + .26 * np.sin(3 * a - .72) * np.exp(-8 * t)
                + .12 * np.sin(4 * a + .4) * np.exp(-10 * t))
    fret = noise(rng, t, 730, 3600) * .047 * np.exp(-72 * t)
    tone = .9 * np.tanh(harmonic * 1.28) + fret
    envelope = np.exp(-1.15 * t - 60 * np.maximum(0, t - hold))
    return tone * envelope * fade(t, .004, .035)


def course(rng, note, hold, grace=None, mute=False):
    """A bright double-course pick, body resonances and a short plectrum scrape."""
    t = clock(hold + (.1 if mute else .19))
    f = hz(note)
    gliss = 0 if grace is None else (hz(grace) - f) * np.clip(1 - t / .058, 0, 1) ** 1.6
    flutter = .004 * np.sin(TAU * t * 5.7) * np.clip((t - .16) * 5., 0, 1)
    a = phase(f * (1 + flutter + .008 * np.exp(-80 * t)) + gliss)
    x = np.zeros_like(t)
    pick = rng.uniform(.135, .215) if not mute else .24
    for n in range(1, 12 if not mute else 6):
        freq = f * n
        resonance = 1 + .5 * np.exp(-((freq - 575) / 270) ** 2) + .2 * np.exp(-((freq - 1410) / 360) ** 2)
        weight = np.sin(n * np.pi * pick) * resonance / n ** 1.28
        partial = n * a * (1 + n * n * .000013)
        band = np.sin(partial) + .31 * np.sin(partial * 1.0029 + .32)
        x += weight * np.exp(-(1.85 + 1.36 * n + (14 if mute else 0)) * t) * band
    x += .069 * noise(rng, t, 1220, 6250) * np.exp(-83 * t)
    x *= np.exp(-np.maximum(0, t - hold) * (57 if mute else 27))
    return x * fade(t, .002, .028)


def reed(rng, note, hold, grace):
    t = clock(hold + .15)
    f = hz(note)
    slide = 0 if grace is None else (hz(grace) - f) * np.exp(-52 * t)
    vibrato = .005 * np.sin(TAU * 5.4 * t) * np.clip((t - .068) * 9, 0., 1.)
    a = phase((1 + vibrato - .017 * np.exp(-52 * t)) * f + slide)
    air = noise(rng, t, 660, 2920)
    x = np.sin(a + .15 * np.sin(a)) + .19 * np.sin(3 * a + .35) + .058 * np.sin(4 * a)
    x += .034 * air * (1.3 + .23 * np.sin(2 * a))
    x *= np.exp(-.52 * t - 21 * np.maximum(0, t - hold))
    return x * fade(t, .049, .088)


def drum_bank(rng):
    t = clock(.55)
    down = lambda pitch, shift, speed: np.sin(phase(pitch + shift * np.exp(-speed * t)))
    kick = (down(49, 112, 35) * np.exp(-10.7 * t)
            + .12 * noise(rng, t, 2300, 7700) * np.exp(-140 * t)) * fade(t, .0012)
    rim = (.7 * down(198, 82, 43) * np.exp(-21 * t)
           + .36 * down(359, 110, 110) * np.exp(-41 * t)
           + .25 * noise(rng, t, 960, 7400) * np.exp(-19 * t)) * fade(t, .0013)
    slap = np.zeros_like(t)
    for onset, length, loud in [(0, .021, .61), (.011, .029, .83), (.019, .063, .65), (.031, .098, .27)]:
        add(slap, loud * noise(rng, t, 765, 3670) * np.exp(-t / length) * fade(t, .001, .03), onset, wrap=False)
    skins = []
    for tone in (152, 318, 455):
        skin = (down(tone, 61, 65) + .5 * down(tone * 1.49, 80, 38)) * np.exp(-15 * t)
        skin += .11 * noise(rng, t, 890, 5800) * np.exp(-55 * t)
        skins.append(normalized(skin * fade(t, .0018)))
    return normalized(kick), normalized(rim), normalized(slap), skins


def metal(rng, open_hat=False):
    t = clock(.47 if open_hat else .13)
    resonators = sum(np.sin(TAU * f * t) for f in (3217, 4651, 6781, 7779, 8188, 9307))
    x = noise(rng, t, 6500, 14900) + .09 * resonators
    return energy(x) * np.exp((-10 if open_hat else -49) * t) * fade(t, .002, .016)


def render(out):
    rng = np.random.default_rng(1027)
    beats, low, keys, strings, tune, space = [np.zeros((FRAME_COUNT, 2), np.float32) for _ in range(6)]
    kick, rim, clap, skins = drum_bank(rng)
    envelope = np.ones((FRAME_COUNT, 1), dtype=np.float32)
    dip = 1 - .25 * fade(clock(.21), .007, .15)
    for i, (root, stack) in enumerate(FORM):
        bridge = 8 <= i < 16
        small = i in (8, 9, 15, 23)
        def pos(tick, swing=.012, human=.003):
            return (i * 16 + tick) * TICK + (swing if int(tick) % 2 else 0.) + rng.uniform(-human, human)

        pattern = ((0, 6, 10), (0, 3, 8, 10), (0, 6, 8, 14), (0, 6, 10, 11.5))[i % 4]
        if small:
            pattern = (0, 8) if i != 15 else (0, 6)
        for tick in pattern:
            time = pos(tick, .004, 0)
            add(beats, stereo(kick * (.61 if tick in (0, 8) else .47), 0), time)
            index = round(time * SR)
            envelope[index:index+len(dip), 0] *= dip
        for tick in (4, 12):
            if not (small and tick == 12):
                onset = pos(tick, 0) + .009
                add(beats, stereo(rim * (.36 if bridge else .42), -.04), onset)
                if not bridge or i > 11:
                    add(beats, stereo(clap * .222, .14), onset + .005)
                    add(space, stereo(clap * .17, -.05), onset)
        if i % 4 == 1 and not small:
            add(beats, stereo(rim * .093, -.16), pos(9))
        if i % 8 in (3, 7):
            for j, tick in enumerate((12.5, 13.5, 14.5, 15.2)):
                add(beats, stereo(skins[(1, 2, 1, 0)[j]] * (.10 + .046 * j), .39 - j * .17), pos(tick))
        elif i % 4 == 2:
            for j, tick in enumerate((3, 5, 7, 11, 13)):
                add(beats, stereo(skins[1 + j % 2] * (.088 if j % 2 else .123), .37), pos(tick))
        for tick in range(16):
            if small and tick % 4 != 2:
                continue
            if tick % 2 == 0:
                opened = tick in (6, 14) and i % 2 == 1 and not small
                v = .050 if tick % 4 == 2 else .032
                add(beats, stereo(metal(rng, opened) * v * rng.uniform(.8, 1.1), -.31), pos(tick))
            if i >= 2 and tick % 4 != 0:
                t = clock(.091)
                sh = .020 * noise(rng, t, 5400, 11200) * fade(t, .017, .068)
                add(beats, stereo(sh * (1 if tick % 2 else .51), .44), pos(tick) - .008)

        # Alternate fifths, off-beat octaves and chromatic pickups into the next harmony.
        next_root = FORM[(i + 1) % BARS][0]
        approach = next_root - 1 if next_root > root else next_root + 1
        fifth = root + (6 if FORM[i] == EM else 7)
        notes = [(0, root, 2.76), (3, root + 12, .8), (6, fifth, 1.55),
                 (8, root, 1.83), (10.5, root + 12, 1.35), (14, approach, 1.62)]
        if i % 2:
            notes = [(0, root, 3.8), (5.5, fifth, 1.1), (7, root + 12, .87),
                     (9, root, 2.35), (12.5, fifth, 1.1), (14.5, approach, 1.23)]
        if small:
            notes = [(0, root, 4.61), (6, fifth, 1.2), (8, root + 12, 2.34)]
        for k, (tick, note, duration) in enumerate(notes):
            glide = root if k == 1 and i % 4 == 0 else None
            value = .40 if k == 0 else .29 if duration < 1.5 else .37
            add(low, stereo(bass(rng, note, duration * TICK, glide) * value, 0), pos(tick, .009) + .003)

        chords = ((0, 4.7, 1.), (6.25, 1.75, .82), (10, 3.5, .93))
        if i % 2:
            chords = ((0, 5.7, .96), (7, 2, .78), (11, 3.75, .87))
        if bridge:
            chords = ((0, 6.28, 1.), (8, 5.23, .82))
        for tick, gate, vol in chords:
            onset = pos(tick) + .009
            for j, note in enumerate(stack):
                line = piano(note, gate * TICK, i * .4 + j * .76) * vol * .088
                addition = stereo(line, -.53 + .258 * j)
                add(keys, addition, onset + j * .006)
                add(space, addition * .94, onset + j * .006)

        if not small:
            for tick in ((2, 7, 10, 15) if i % 2 == 0 else (2, 6, 10, 13)):
                onset = pos(tick, .022)
                for j, note in enumerate(stack[-3:]):
                    pluck = course(rng, note + 12, .067, mute=True)
                    add(strings, stereo(.071 * pluck, -.52 + .054 * j), onset + j * .007)
        line = B[i-8] if bridge else CODA[i-20] if i >= 20 else A[i % 8]
        for j, event in enumerate(line):
            tick, note, gate, *graces = event
            grace = graces[0] if graces else None
            if i == 17 and note == 70:
                note = 71
            duration = gate * TICK
            onset = pos(tick, .012, .004)
            strength = (1. if gate > 1.5 else .8) * rng.uniform(.96, 1.035)
            if bridge:
                melody = reed(rng, note, duration, grace) * .137
                if tick in (0, 8) or j == len(line) - 1:
                    answer = course(rng, note + 12, duration * .55) * .093
                    add(strings, stereo(answer, .4), onset + .020)
            else:
                melody = course(rng, note, duration, grace) * .253
                if i >= 16 and j % 2 == 0:
                    harmony = course(rng, note - 12, duration * .86, None) * .082
                    add(strings, stereo(harmony, -.29), onset + .013)
            part = stereo(melody * strength, -.09 if bridge else .1)
            add(tune, part, onset)
            add(space, part * 1.22, onset)
            if not bridge and i % 4 == 2 and gate >= 2.7:
                # A short tremolo answer on the answering phrase.
                for k in (1, 2, 3):
                    alt = course(rng, note, .061) * (.068 + .014 * k)
                    add(tune, stereo(alt, .23 - k * .04), onset + k * .081)
            for repeat, amount in ((1, .165), (2, .071)):
                add(tune, stereo(melody * amount, -.54 if repeat == 1 else .55), onset + .75 * repeat * BEAT)

    # Modulated Rhodes chorus, a short stereo plate and light kick-controlled bass ducking.
    k = np.arange(FRAME_COUNT)
    for side in range(2):
        delay = SR * (.013 + .00117 * np.sin(TAU * k * 23 / FRAME_COUNT + side * np.pi))
        keys[:, side] += .19 * keys[(k - np.rint(delay).astype(int)) % FRAME_COUNT, 1-side]
    wet = room(space, rng, 1.45, .028)
    mix = (beats + low * envelope + keys + strings + tune + .18 * wet)
    mix = master(mix, .827, 1.61, low=28, high=16700, circular=True)
    write(out, "sunset", mix, loop=True, ogg=True, compression=.22)
