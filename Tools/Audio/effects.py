"""Original Kıyı interface, foley and reward cues. Mono for dry player actions."""
import numpy as np

from synthesis import TAU, add, clock, fade, hz, master, noise, phase, write

RATE = 32000


def bell(note, length=.61, bright=1.):
    t = clock(length, RATE)
    a = TAU * hz(note) * t
    core = np.sin(a + .18 * np.sin(2 * a)) * np.exp(-6.1 * t)
    sparkle = (.23 * np.sin(2.004 * a) + .26 * np.sin(3.022 * a)
               + .15 * np.sin(4.99 * a)) * bright * np.exp(-15 * t)
    return (core + sparkle) * fade(t, .004, .12)


def sale():
    t = clock(1.217, RATE)
    x = np.zeros_like(t)
    for note, time, amplitude in [(74, .008, .72), (81, .088, .68),
                                   (86, .17, .85), (89, .292, .78), (93, .308, .41)]:
        add(x, bell(note, .765) * amplitude, time, RATE, False)
    add(x, bell(62, .75, .2) * .34, .17, RATE, False)
    return x + .145 * np.roll(x, round(.126 * RATE))


def win(rng):
    t = clock(2.87, RATE)
    x = np.zeros_like(t)
    # A bright D major resolution of the title hook over a little drum fill.
    for note, time, gain in [(69, 0., .83), (73, .144, .8), (74, .26, .89),
                             (81, .41, .93), (78, .687, .81), (86, .949, 1.)]:
        add(x, bell(note, .96 if time < .9 else 1.56) * gain, time, RATE, False)
        add(x, bell(note + 12, .76, .24) * gain * .38, time, RATE, False)
    for i, note in enumerate((50, 57, 66, 69, 73)):
        u = clock(1.73, RATE)
        a = TAU * hz(note) * u
        pad = .24 * (np.sin(a) + .37 * np.sin(1.004 * a) + .17 * np.sin(2 * a))
        add(x, pad * fade(u, .061, 1.33), .93 + i * .027, RATE, False)
    for i, time in enumerate((.024, .205, .438, .716, .802, .945)):
        u = clock(.37, RATE)
        skin = np.sin(phase((75 if i == 5 else 147) + 92 * np.exp(-33 * u), RATE))
        skin += .34 * noise(rng, u, 620, 3920, RATE)
        add(x, .49 * skin * np.exp(-15 * u) * fade(u, .002), time, RATE, False)
    u = clock(1.27, RATE)
    add(x, .18 * noise(rng, u, 4340, 12250, RATE) * fade(u, .014, 1.22) * np.exp(-2 * u),
        .947, RATE, False)
    return x + .148 * np.roll(x, round(.15 * RATE))


def tick(rng):
    t = clock(.087, RATE)
    tone = np.sin(phase(830 + 440 * np.exp(-92 * t), RATE))
    x = .34 * tone * np.exp(-95 * t) + .53 * noise(rng, t, 1450, 6800, RATE) * np.exp(-225 * t)
    x += .22 * np.sin(2 * TAU * 840 * t) * np.exp(-86 * t)
    return x * fade(t, .0013)


def count():
    t = clock(.276, RATE)
    a = TAU * 740 * t
    x = np.sin(a) + .22 * np.sin(2 * a) + .09 * np.sin(3 * a)
    return x * (.7 + .3 * np.exp(-22 * t)) * fade(t, .006, .144)


def deny():
    x = np.zeros(round(.456 * RATE))
    for f, onset in [(276, .004), (207, .133)]:
        t = clock(.262, RATE)
        a = phase(f * (1 + .09 * np.exp(-49 * t)) - 26 * t, RATE)
        voice = np.tanh(np.sin(a) * 1.5 + .21 * np.sin(a * 2))
        add(x, voice * fade(t, .009, .154) * np.exp(-6 * t), onset, RATE, False)
    return x


def snapshot(rng):
    t = clock(.46, RATE)
    x = np.zeros_like(t)
    # Mirror lift, front curtain, shutter travel, return spring and quiet end stop.
    for onset, f, level, duration in [(0, 855, .43, .017), (.015, 361, .63, .018),
                                      (.036, 1270, .82, .027), (.121, 660, .86, .017),
                                      (.133, 342, .58, .049), (.158, 962, .34, .021)]:
        u = clock(.21, RATE)
        clack = .63 * noise(rng, u, f * .73, f * 5.3, RATE)
        clack += .45 * np.sin(TAU * f * u) + .18 * np.sin(TAU * f * 1.7 * u)
        add(x, clack * np.exp(-u / duration) * fade(u, .001) * level, onset, RATE, False)
    u = clock(.147, RATE)
    spring = np.sin(phase(1470 + 790 * np.exp(-22 * u), RATE))
    add(x, .12 * spring * fade(u, .016, .115), .145, RATE, False)
    return x


def step(rng):
    t = clock(.36, RATE)
    x = np.zeros_like(t)
    for onset, body, amp in [(.004, 95, .8), (.032, 154, .41), (.106, 118, .67)]:
        u = clock(.194, RATE)
        sound = .44 * noise(rng, u, 72, 307, RATE) + .57 * np.sin(TAU * body * u)
        sound += .145 * noise(rng, u, 680, 5200, RATE)
        add(x, amp * sound * np.exp(-39 * u) * fade(u, .004), onset, RATE, False)
    for time in rng.uniform(.033, .177, 27):
        u = clock(.071, RATE)
        grain = noise(rng, u, 470, 7220, RATE) * np.exp(-182 * u) * fade(u, .001)
        add(x, grain * rng.uniform(.015, .058), time, RATE, False)
    return x


def wash(rng):
    t = clock(2.39, RATE)
    hiss = .46 * noise(rng, t, 1640, 11400, RATE)
    foam = .42 * noise(rng, t, 360, 2100, RATE)
    wobble = np.sin(TAU * (.96 * t + .2 * t ** 2))
    spray = (hiss * (.66 + .31 * wobble) + foam * (.84 - .2 * wobble))
    spray *= fade(t, .16, .69) * (.91 + .06 * np.sin(TAU * t * 17))
    for onset in rng.uniform(.061, 2.21, 67):
        u = clock(.103, RATE)
        a = phase(rng.uniform(390, 1930) * (1 + .48 * np.exp(-40 * u)), RATE)
        bubble = np.sin(a) * fade(u, .001, .061) * np.exp(-66 * u)
        add(spray, bubble * rng.uniform(.15, .36), onset, RATE, False)
    return spray


def render(out):
    rng = np.random.default_rng(218)
    for name, x in (("click", tick(rng)), ("sale", sale()), ("deny", deny()),
                    ("photo", snapshot(rng)), ("step", step(rng)), ("wash", wash(rng)),
                    ("count", count()), ("win", win(rng))):
        write(out, name, master(x, .73, 1.25, RATE, 52), RATE)
