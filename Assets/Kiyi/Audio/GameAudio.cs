using UnityEngine;

namespace Kiyi
{
    /// <summary>
    /// Listener-relative soundtrack, vehicle and action cues. The game supplies the
    /// current state on each tick and owns the single AudioListener on its camera.
    /// </summary>
    public sealed class GameAudio : MonoBehaviour
    {
        const string Folder = "KiyiSound/";

        // Firing order families and shift points follow the vehicle order in Catalog.
        readonly struct Motor
        {
            public readonly int cylinders, gears;
            public readonly float idle, redline, top;

            public Motor(int cylinders, int idle, int redline, int gears, float kmh)
            {
                this.cylinders = cylinders;
                this.idle = idle;
                this.redline = redline;
                this.gears = gears;
                top = kmh / 3.6f;
            }
        }

        static readonly Motor[] Motors =
        {
            new Motor(3, 920, 6350, 6, 189), new Motor(4, 810, 4700, 7, 206),
            new Motor(4, 940, 7250, 8, 250), new Motor(4, 770, 4350, 6, 181),
            new Motor(8, 740, 6450, 6, 267), new Motor(6, 815, 6200, 9, 250),
            new Motor(6, 780, 5550, 5, 195), new Motor(6, 800, 5400, 10, 185),
            new Motor(8, 990, 8170, 8, 327), new Motor(4, 845, 6030, 6, 188),
            new Motor(3, 980, 7350, 6, 230), new Motor(6, 755, 4650, 8, 273)
        };

        sealed class Cue
        {
            public readonly string key;
            public readonly float level, interval, variation;
            public AudioSource voice;
            public double next, end;

            public Cue(string key, float level, float interval, float variation = 0)
            {
                this.key = key;
                this.level = level;
                this.interval = interval;
                this.variation = variation;
            }
        }

        // Each effect has its own voice. Rapid requests can never stack instances of
        // a sustained tone, and the volume slider affects sounds already in progress.
        readonly Cue[] cues =
        {
            new Cue("click", .31f, .055f, .055f), new Cue("sale", .51f, .46f),
            new Cue("deny", .23f, .21f), new Cue("photo", .43f, .28f, .02f),
            new Cue("door", .48f, .34f, .045f), new Cue("start", .29f, .88f),
            new Cue("horn", .235f, .51f), new Cue("skid", .21f, .64f, .075f),
            new Cue("step", .245f, .158f, .105f), new Cue("wash", .205f, 1.95f),
            new Cue("count", .235f, .20f), new Cue("win", .54f, 1.5f)
        };

        AudioSource music, coast, evening, idle, rev, road;
        AudioClip[] low, high;
        float musicSetting = .8f, effectsSetting = .9f;
        float theme, shore, darkness, engineLevel, roadLevel, revBlend, rpm, load, duck;
        int family, gear, vehicle = -1, variation;
        double accentEnd, startTime = -100;
        Transform bank;

        void Awake()
        {
            bank = new GameObject("Kıyı • Ses").transform;
            bank.SetParent(transform, false);
            music = Voice("sunset", true);
            coast = Voice("coast", true);
            evening = Voice("evening", true);
            idle = Voice(null, true);
            rev = Voice(null, true);
            road = Voice("road", true);
            foreach (var cue in cues) cue.voice = Voice(cue.key, false);

            low = new AudioClip[9];
            high = new AudioClip[9];
            foreach (int count in new[] { 3, 4, 6, 8 })
            {
                low[count] = Resources.Load<AudioClip>(Folder + "idle" + count);
                high[count] = Resources.Load<AudioClip>(Folder + "rev" + count);
            }
        }

        AudioSource Voice(string key, bool loop)
        {
            var source = bank.gameObject.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.spatialBlend = 0;
            source.dopplerLevel = 0;
            source.volume = 0;
            source.loop = loop;
            if (key != null) source.clip = Resources.Load<AudioClip>(Folder + key);
            return source;
        }

        void OnEnable()
        {
            if (!bank) return;
            bank.gameObject.SetActive(true);
            music.Play();
            coast.Play();
            evening.Play();
        }

        void OnDisable()
        {
            if (!bank) return;
            bank.gameObject.SetActive(false);
            family = 0;
            vehicle = -1;
            engineLevel = roadLevel = 0;
            foreach (var cue in cues) cue.next = cue.end = 0;
        }

        void OnDestroy()
        {
            if (bank) Destroy(bank.gameObject);
        }

        public void SetVolume(float music01, float fx01)
        {
            musicSetting = Mathf.Clamp01(music01);
            effectsSetting = Mathf.Clamp01(fx01);
            if (bank) Mix(AudioSettings.dspTime);
        }

        public void Play(string name)
        {
            if (!isActiveAndEnabled || !bank || effectsSetting == 0) return;
            double now = AudioSettings.dspTime;
            foreach (var cue in cues)
            {
                if (cue.key != name) continue;
                if (now < cue.next || !cue.voice.clip) return;
                // Deterministic timing variation leaves game RNG and saved outcomes alone.
                variation = (variation + 7) % 17;
                cue.voice.pitch = 1 + cue.variation * (variation - 8) / 8f;
                cue.next = now + cue.interval;
                cue.end = now + cue.voice.clip.length / cue.voice.pitch + .055;
                if (name == "sale" || name == "win") accentEnd = cue.end;
                if (name == "start") startTime = now;
                Mix(now);
                cue.voice.Play();
                return;
            }
        }

        static float Ease(float from, float to, float rate, float dt) =>
            Mathf.Lerp(from, to, 1 - Mathf.Exp(-rate * dt));

        public void Tick(bool title, bool paused, bool driving, float speedMps, float throttle01,
            int model, bool night, float dt)
        {
            if (!isActiveAndEnabled || !bank) return;
            if (paused && dt <= 0) dt = Time.unscaledDeltaTime;
            dt = Mathf.Clamp(dt, 0, .25f);
            double now = AudioSettings.dspTime;
            bool moving = driving && !title && !paused;
            float speed = Mathf.Abs(speedMps);
            float musicGoal = title ? .62f : paused ? .235f : driving ? .085f : .158f;
            theme = Ease(theme, musicGoal, title ? 4 : 3, dt);
            duck = Ease(duck, now < accentEnd ? .60f : 0, now < accentEnd ? 13 : 3.4f, dt);
            darkness = Ease(darkness, night ? 1 : 0, 1.15f, dt);
            shore = Ease(shore, title ? .052f : paused ? .022f : driving ? .047f : .115f, 3, dt);
            load = Ease(load, moving ? Mathf.Clamp01(throttle01) : 0, 8, dt);

            if (moving)
            {
                MotorPitch(Mathf.Clamp(model, 0, Motors.Length - 1), speed, dt);
                float started = Mathf.InverseLerp(.34f, 1.17f, (float)(now - startTime));
                engineLevel = Ease(engineLevel, (.164f + .09f * load) * started, 10, dt);
                roadLevel = Ease(roadLevel, .116f * Mathf.InverseLerp(2, 54, speed), 4, dt);
                road.pitch = Mathf.Lerp(.67f, 1.39f, Mathf.Clamp01(speed / 70));
            }
            else if (family != 0)
            {
                engineLevel = Ease(engineLevel, 0, 12, dt);
                roadLevel = Ease(roadLevel, 0, 12, dt);
                if (engineLevel + roadLevel < .001f)
                {
                    idle.Stop();
                    rev.Stop();
                    road.Stop();
                    family = 0;
                    vehicle = -1;
                    engineLevel = roadLevel = 0;
                }
            }
            Mix(now);
        }

        void MotorPitch(int model, float speed, float dt)
        {
            Motor motor = Motors[model];
            if (vehicle != model)
            {
                vehicle = model;
                rpm = motor.idle;
                gear = 0;
                if (family != motor.cylinders)
                {
                    family = motor.cylinders;
                    idle.clip = low[family];
                    rev.clip = high[family];
                    idle.volume = rev.volume = road.volume = 0;
                    idle.Play();
                    rev.Play();
                    road.Play();
                }
            }

            // A speed-based gearbox with a dead band prevents hunting near a shift.
            float span = motor.top / motor.gears;
            float step = span * (.72f + .28f * load);
            while (gear < motor.gears - 1 && speed > (gear + 1) * step) gear++;
            while (gear > 0 && speed < gear * step - .24f * span) gear--;
            float fraction = Mathf.InverseLerp(gear * step, (gear + 1) * step, speed);
            float lowRpm = gear == 0 ? motor.idle + load * 920 : motor.redline * (.35f + .20f * load);
            float target = Mathf.Lerp(lowRpm, motor.redline * (.68f + .32f * load), fraction);
            rpm = Ease(rpm, target, rpm < target ? 8 : 13, dt);
            // Both recordings represent the same crank speed in their overlap.
            idle.pitch = Mathf.Clamp(rpm / 960, .5f, 2.5f);
            rev.pitch = Mathf.Clamp(rpm / 3120, .37f, 2.85f);
            revBlend = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(1250, 2200, rpm));
        }

        void Mix(double now)
        {
            float song = theme * musicSetting * (1 - duck);
            float active = shore + engineLevel + roadLevel;
            foreach (var cue in cues)
                if (now < cue.end) active += cue.level;
            // Reserve headroom even for simultaneous events and rapid scene transitions.
            float trim = 1 / Mathf.Max(1, song + active * effectsSetting);
            float fx = trim * effectsSetting;
            music.volume = song * trim;
            coast.volume = shore * (1 - darkness) * fx;
            evening.volume = shore * darkness * fx;
            idle.volume = engineLevel * (1 - revBlend) * fx;
            rev.volume = engineLevel * revBlend * fx;
            road.volume = roadLevel * fx;
            foreach (var cue in cues)
                if (now < cue.end) cue.voice.volume = cue.level * fx;
        }
    }
}
