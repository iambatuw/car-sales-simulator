"""Mechanical textures. Engine order, combustion asymmetry and intake are synthesized."""
import numpy as np

from synthesis import TAU, add, clock, energy, fade, filter_audio, master, noise, normalized, phase, write

RATE = 32000


def running(out, rng, loaded, cylinders=4):
    t = clock(3.0, RATE)
    lap = TAU * t / 3
    # Four-stroke. Each cylinder contributes one ignition per two crank revolutions.
    # Everything is locked to the three-second period, down to the low idle wobble.
    rpm = 3120 if loaded else 960
    revs = (rpm / 60) * 3
    angle = lap * revs
    angle += (.035 if loaded else .086) * np.sin(4 * lap)
    angle += (.018 if loaded else .041) * np.sin(13 * lap + .24)
    angle += .011 * np.sin(37 * lap + .56)
    pulse = .5 * cylinders * angle
    firing = (1 + .11 * np.sin(angle * .5 + .08)
              + .058 * np.sin(angle - .35) + .03 * np.sin(angle * 1.5))
    if cylinders == 8:
        # A cross-plane exhaust bank emphasizes pairs of unevenly spaced firings.
        firing *= 1 + .29 * np.sin(.5 * angle) + .26 * np.sin(1.5 * angle + 1.3)
        pulse += .14 * np.cos(1.5 * angle)
    elif cylinders == 3:
        firing *= 1 + .27 * np.sin(.5 * angle)
    elif cylinders == 6:
        firing = 1 + .5 * (firing - 1)
    ignition = (.5 + .5 * np.cos(pulse)) ** (9 if loaded else 17)
    combustion = np.zeros_like(t)
    for i in range(1, 35 if loaded else 27):
        f = i * rpm * cylinders / 120
        # Exhaust resonances with a sharper intake bark under load.
        color = (.74 * np.exp(-f / (500 if loaded else 230))
                 + .56 * np.exp(-((f - 125) / 42) ** 2)
                 + .37 * np.exp(-((f - 240) / 64) ** 2)
                 + (.22 if loaded else .072) * np.exp(-((f - 620) / 175) ** 2))
        combustion += color * np.sin(i * pulse - .52 * np.log(i) + .04 * np.sin(lap * (i + 1))) / i ** .45
    # The half-orders of the camshaft and alternating pistons soften the pure harmonic.
    uneven = .45 * np.sin(angle * 1.5 + .93) + .32 * np.sin(angle * 2.5 + .48)
    uneven += .23 * np.sin(angle * 3.5 - .71) + .26 * np.sin(angle * 5.5 + .42)
    if cylinders == 8:
        uneven += .62 * np.sin(2 * angle - .51) + .43 * np.sin(1.5 * angle)
    if cylinders == 6:
        uneven *= .46
    exhaust = energy(combustion * firing) + uneven * (.24 if loaded else .43)
    turbulence = noise(rng, t, 48, 330, RATE, True) * (.35 if loaded else .46)
    valves = noise(rng, t, 670, 2960, RATE, True) * (.055 if loaded else .082)
    intake = noise(rng, t, 275, 1220, RATE, True) * (.25 if loaded else .13)
    whine = .056 * np.sin(14 * angle + .21 * np.sin(3 * lap))
    tone = (.84 * exhaust + .31 * np.tanh(exhaust * 1.32) + whine
            + (turbulence + intake + valves) * (.65 + 1.5 * ignition))
    tone = filter_audio(tone, high=4100 if loaded else 3300, sr=RATE, circular=True)
    x = master(tone, .755, 1.87, RATE, low=34 if loaded else 27, circular=True)
    write(out, ("rev" if loaded else "idle") + str(cylinders), x, RATE, loop=True)


def rolling(out, rng):
    t = clock(4, RATE)
    angle = TAU * t / 4
    asphalt = noise(rng, t, 110, 825, RATE, True)
    dry = noise(rng, t, 2800, 7800, RATE, True)
    gust = noise(rng, t, 45, 220, RATE, True)
    texture = .86 + .13 * np.sin(2 * angle) + .05 * np.sin(47 * angle)
    x = (.64 * asphalt + .16 * dry) * texture + .48 * gust * (1 + .27 * np.sin(3 * angle))
    write(out, "road", master(x, .67, 1.45, RATE, circular=True), RATE, loop=True)


def startup(rng):
    t = clock(1.52, RATE)
    # Solenoid, struggling crank, then four firing cylinders and a catch above idle.
    starter = np.clip((t - .044) / .045, 0., 1.) * np.clip((.62 - t) / .14, 0., 1.)
    uneven = .5 + .5 * np.sin(TAU * (5.3 * t + .9 * t * t))
    starter_phase = phase(420 + 193 * uneven + 75 * np.sin(6 * t), RATE)
    whirr = (.39 * np.sin(starter_phase) + .15 * np.sin(2 * starter_phase)
             + .13 * np.sin(4 * starter_phase) + noise(rng, t, 350, 1680, RATE) * .22)
    handle = noise(rng, t, 320, 4480, RATE) * fade(t, .003) * np.exp(-74 * t)
    rpm = np.interp(t, [0, .44, .52, .68, .83, 1.25, 1.52], [170, 260, 710, 1480, 1440, 988, 941])
    fire = phase(rpm / 30 * (1 + .017 * np.sin(TAU * 9 * t)), RATE)
    body = sum(np.sin(i * fire - .3 * np.log(i)) / i ** .79 for i in range(1, 14))
    body += .33 * noise(rng, t, 55, 527, RATE) + .075 * noise(rng, t, 550, 2160, RATE)
    body *= np.interp(t, [0, .41, .45, .53, .70, 1.2, 1.52], [0, 0, .34, .8, 1., .51, .04])
    x = .77 * handle + .74 * starter * whirr * (.4 + .6 * uneven) + np.tanh(body)
    return x * fade(t, .002, .35)


def horn(rng):
    t = clock(.596, RATE)
    lift = -20 * np.exp(-70 * t) - 14 * np.clip((t - .33) / .09, 0, 1)
    x = np.zeros_like(t)
    for f in [392, 486]:
        a = phase(f + lift + .78 * np.sin(TAU * 15 * t), RATE)
        x += sum(g * np.sin(i * a + .3 * i) for i, g in enumerate((0, .66, .94, .48, .21, .19, .09, .03)))
    x = np.tanh(.61 * x) * np.exp(-24 * np.maximum(0, t - .342)) * fade(t, .023, .135)
    return x + .11 * np.roll(x, round(.066 * RATE)) + .033 * noise(rng, t, 433, 1650, RATE) * np.exp(-9 * t)


def skid(rng):
    t = clock(.83, RATE)
    base = 720 + 450 * np.sin(np.pi * t / .83) - 90 * t
    waver = noise(rng, t, 0, 15, RATE)
    y = np.zeros_like(t)
    for i in range(3):
        f = base * (1 + i * .166) + 56 * waver + 22 * noise(rng, t, 3, 37, RATE)
        a = phase(f, RATE)
        y += .23 * np.sin(a + .14 * np.sin(a * 2.1)) * (1 + .32 * np.sin(TAU * (9 + i) * t))
    y += .26 * noise(rng, t, 430, 2860, RATE) + .25 * noise(rng, t, 110, 440, RATE)
    return y * fade(t, .15, .29)


def door(rng):
    t = clock(.7, RATE)
    x = np.zeros_like(t)
    # Latch release, rubber stop, main padded sheet-metal thump and a catch.
    for onset, tone, duration, volume, top in [(.009, 840, .019, .35, 6700), (.049, 580, .038, .24, 4300),
                                              (.193, 142, .056, .45, 960), (.209, 73, .092, 1., 415),
                                              (.224, 258, .04, .37, 1120), (.255, 940, .035, .26, 4550)]:
        color = .65 * np.sin(TAU * tone * t) + .32 * np.sin(TAU * 1.74 * tone * t)
        color += .37 * noise(rng, t, tone * .6, top, RATE)
        add(x, volume * color * np.exp(-t / duration) * fade(t, .002), onset, RATE, False)
    return x


def render(out):
    rng = np.random.default_rng(318)
    for cylinder in (4, 3, 6, 8):
        running(out, rng, False, cylinder)
        running(out, rng, True, cylinder)
    rolling(out, rng)
    for name, synth, volume in (("door", door, .75), ("start", startup, .76),
                                ("horn", horn, .65), ("skid", skid, .70)):
        effect = master(synth(rng), volume, 1.34, RATE, 39)
        write(out, name, effect, RATE)
