"""Kıyıkent waterfront. Looping waves, traffic in the distance, gulls and evening insects."""
import numpy as np

from synthesis import TAU, add, clock, fade, master, noise, phase, room, stereo, write

RATE = 32000


def gull(rng, length, pitch):
    t = clock(length, RATE)
    p = t / length
    f = np.interp(p, (0., .12, .18, .41, .7, .88, 1.), (585, 940, 1025, 954, 825, 669, 580))
    f *= pitch * (1 + .015 * np.sin(TAU * t * 14) + .011 * noise(rng, t, 0, 65, RATE))
    a = phase(f, RATE)
    voice = (.77 * np.sin(a + .26 * np.sin(a)) + .37 * np.sin(2 * a)
             + .21 * np.sin(3 * a + .31) + .085 * np.sin(4 * a))
    wind = .136 * noise(rng, t, 1190, 4330, RATE)
    return (voice + wind) * fade(t, .105, length * .67) * (.88 + .12 * np.sin(TAU * 21 * t))


def swift(rng, f, length):
    t = clock(length, RATE)
    slope = np.interp(t / length, (0, .3, .42, 1), (1, 1.26, 1.22, .83))
    a = phase(f * slope * (1 + .022 * np.sin(TAU * 44 * t)), RATE)
    return (np.sin(a + .19 * np.sin(a)) + .018 * noise(rng, t, 2510, 6100, RATE)) * fade(t, .029, .066)


def distant_car(rng, seconds):
    t = clock(seconds, RATE)
    u = t / seconds
    tire = noise(rng, t, 168, 1090, RATE)
    engine = phase(94 + 25 * np.cos(u * np.pi), RATE)
    sound = .7 * tire + .32 * np.sin(2 * engine) + .17 * np.sin(3 * engine) + .19 * np.sin(4 * engine)
    return stereo(sound * fade(t, seconds * .57, seconds * .42), .96 - 1.92 * u)


def insects(rng, seconds):
    t = clock(seconds, RATE)
    x = np.zeros_like(t)
    step = rng.uniform(.49, .71)
    for onset in np.arange(.07, seconds - .32, step):
        f = rng.uniform(3200, 3390)
        for k in range(4):
            u = clock(.046, RATE)
            a = phase(f + 130 * u / .046, RATE)
            chirp = (np.sin(a) + .12 * np.sin(2 * a)) * fade(u, .011, .028)
            add(x, chirp, onset + k * .06, RATE, False)
    return x * fade(t, seconds * .4, seconds * .4)


def coast(out, night):
    rng = np.random.default_rng(71 if night else 205)
    t = clock(29.3 if night else 32.7, RATE)
    lap = np.arange(len(t)) * (TAU / len(t))
    x = np.zeros((len(t), 2), dtype=np.float32)
    birds = np.zeros_like(x)
    # Three stereo depth planes. Shared swell, small independent differences in foam.
    city = noise(rng, t, 69, 245, RATE, True)
    swell = .62 + .36 * np.sin(6 * lap + .79 * np.sin(2 * lap)) + .095 * np.cos(3 * lap)
    for ch in range(2):
        sea = noise(rng, t, 91, 582, RATE, True)
        breeze = noise(rng, t, 230, 1230, RATE, True)
        foam = noise(rng, t, 780, 4160, RATE, True)
        air = noise(rng, t, 3350, 8760, RATE, True)
        curl = swell + .073 * np.sin(16 * lap + ch * 1.22)
        x[:, ch] += (.29 * city * (.74 if night else 1.)
                     + .45 * sea * curl
                     + .15 * breeze * (1 + .19 * np.sin(4 * lap + ch * .9))
                     + .31 * foam * curl ** 2
                     + .067 * air * curl)
    for i, onset in enumerate((4.7, 23.) if night else (2.3, 11.4, 18.7, 28.)):
        passer = distant_car(rng, rng.uniform(3.2, 4.5))
        if i % 2:
            passer = passer[:, ::-1]
        add(x, (.19 if night else .28) * passer, onset, RATE)
    if night:
        for onset, pan in ((1.1, .68), (5.2, -.45), (14.3, -.7), (21., .78), (28.5, -.51)):
            add(birds, stereo(insects(rng, rng.uniform(3., 6.5)), pan) * .171, onset, RATE)
    else:
        for onset, pitch, length, pan in ((2.2, 1., .77, -.55), (3.19, .92, .49, -.4),
                                          (15.94, 1.14, .83, .6), (17.23, .87, .59, .52),
                                          (28.6, .79, .91, -.31)):
            add(birds, stereo(gull(rng, length, pitch), pan) * rng.uniform(.54, .71), onset, RATE)
        for onset, pan in ((6.6, .8), (10.3, -.7), (16.2, -.15), (21.7, .45), (26.2, -.62)):
            f = rng.uniform(2180, 2460)
            for delta, scale in ((0., 1.), (.18, .83), (.43, 1.04), (.61, .92)):
                call = swift(rng, f * scale, rng.uniform(.115, .168))
                add(birds, stereo(call, pan) * rng.uniform(.14, .26), onset + delta, RATE)
    x += birds + .24 * room(birds, rng, 1.65, .069, RATE)
    mix = master(x, .638, 1.49, RATE, 54, True, 8370)
    write(out, "evening" if night else "coast", mix, RATE, loop=True, ogg=True, compression=.44)


def render(out):
    coast(out, False)
    coast(out, True)
