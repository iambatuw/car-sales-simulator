using UnityEngine;
using static Kiyi.StreetRoute;

namespace Kiyi
{
    /// <summary>
    /// Local ambient population. No rigidbodies, input, background updates or scene searches per frame.
    /// The game clock supplies elapsed time, so a paused view or listing photograph stays still.
    /// </summary>
    public sealed class StreetMotion
    {
        sealed class Driver
        {
            internal VehicleView view;
            internal Transform root;
            internal Vector3 node, position, forward;
            internal int incoming, turn, reservation = -1;
            internal float distance, cruise, speed, lateral, wait;
            internal bool live;
        }

        sealed class Walker
        {
            internal CitizenView view;
            internal Transform root;
            internal Vector3 centre, position, forward;
            internal int direction;
            internal float distance, cruise, speed, pause, untilRest, poseAge, sideStep;
            internal bool live;
        }

        static readonly int[] Models = { 0, 1, 3, 9, 1, 6, 0, 10, 5, 3, 1, 2, 0 };
        static readonly Color32[] Paint =
        {
            new Color32(240,235,216,255), new Color32(41,95,134,255), new Color32(105,125,111,255),
            new Color32(148,168,178,255), new Color32(186,55,48,255), new Color32(245,187,96,255),
            new Color32(81,163,158,255), new Color32(226,100,55,255), new Color32(52,64,81,255),
            new Color32(232,235,237,255), new Color32(142,171,188,255), new Color32(38,73,94,255),
            new Color32(181,58,75,255)
        };
        readonly Driver[] drivers = new Driver[Models.Length];
        readonly Walker[] walkers = new Walker[19];
        readonly Driver[] priority = new Driver[64];
        readonly System.Random random = new System.Random(4069);
        readonly Transform world;
        readonly CoastGulls gulls;
        Camera camera;
        Vector3 player, velocity;
        float createIn, age;
        int driversBuilt, walkersBuilt;
        bool driving, wasRacing;

        public StreetMotion(Transform parent)
        {
            world = new GameObject("Cadde yaşamı").transform;
            world.SetParent(parent, false);
            camera = Camera.main;
            gulls = new CoastGulls(world);
        }

        float Range(float a, float b) => a + (float)random.NextDouble() * (b - a);

        DisplayCar vehicle;

        static void AddBody(GameObject root,float width,float length)
        {
            root.layer=8;
            var box=root.AddComponent<BoxCollider>();
            box.center=Vector3.up*.75f;
            box.size=new Vector3(width,1.3f,length);
        }

        // Each actor yields before advancing into the player's oriented footprint.
        // The opposite direction is handled by Roll/Walk against the same actor layer.
        bool Occupied(Vector3 p,Vector3 forward,float width,float length)
        {
            var delta=player-p;
            if(delta.sqrMagnitude>64) return false;
            Vector3 heading=driving?vehicle.Transform.forward:Vector3.forward;
            Vector3 side=Right(forward), across=Right(heading);
            float w=driving?vehicle.model.Width*.47f:.315f;
            float l=driving?vehicle.model.Length*.5f:.315f;
            float c=Mathf.Abs(Vector3.Dot(forward,heading)), s=Mathf.Abs(Vector3.Dot(side,heading));
            return Mathf.Abs(Vector3.Dot(delta,forward))<length+l*c+w*s &&
                   Mathf.Abs(Vector3.Dot(delta,side))<width+w*c+l*s &&
                   Mathf.Abs(Vector3.Dot(delta,heading))<l+length*c+width*s &&
                   Mathf.Abs(Vector3.Dot(delta,across))<w+width*c+length*s;
        }

        public void Tick(float dt, Vector3 player, DisplayCar driven, bool night, bool race)
        {
            if (dt <= 0) return;
            player.y = 0;
            var delta = player - this.player;
            bool arrived = age == 0 || delta.sqrMagnitude > 24 * 24;
            velocity = arrived ? Vector3.zero : Vector3.Lerp(velocity, Vector3.ClampMagnitude(delta / dt, 53), 9 * dt);
            if (!camera && arrived) camera = Camera.main;
            this.player = player;
            vehicle = driven;
            driving = driven != null;
            dt = Mathf.Min(dt, .12f);
            age += dt;

            // Only one new model per tick, even when the first frame was unusually long.
            if ((createIn -= dt) <= 0 && (walkersBuilt < walkers.Length || (!race && driversBuilt < drivers.Length)))
            {
                if (!race && driversBuilt < drivers.Length && driversBuilt * 3 <= walkersBuilt * 2)
                {
                    int i = driversBuilt++;
                    var view = VehicleArt.Create(world, Models[i], Paint[i], 0, 707 + i * 19);
                    AddBody(view.gameObject,view.Width*.94f,view.Length);
                    view.SetDirt(Range(.025f, .36f));
                    view.gameObject.SetActive(false);
                    drivers[i] = new Driver { view = view, root = view.transform, cruise = Range(8.35f, 11.45f) };
                }
                else if (walkersBuilt < walkers.Length)
                {
                    int i = walkersBuilt++;
                    var view = CitizenArt.Create(world, 35109 + 7919 * i, (i % 4 == 0 || i % 4 == 3));
                    view.gameObject.SetActive(false);
                    AddBody(view.gameObject,.48f,.48f);
                    walkers[i] = new Walker { view = view, root = view.transform, cruise = Range(1.03f, 1.53f) };
                }
                createIn = .029f;
            }

            if (race && !wasRacing)
                for (int i = 0; i < driversBuilt; i++) Retire(drivers[i]);

            int edge = (Mathf.Abs(player.x) > 160 ? 1 : 0) + (Mathf.Abs(player.z) > 160 ? 1 : 0);
            if (!race)
            {
                for (int i = 0; i < driversBuilt; i++)
                {
                    Driver car = drivers[i];
                    bool surplus = i >= drivers.Length - 2 * edge;
                    if (car.live && (car.position - player).sqrMagnitude > (surplus ? 96 * 96 : 146 * 146)) Retire(car);
                    if (!car.live && surplus) continue;
                    if (!car.live && !PlaceDriver(car, i, arrived || wasRacing || age < 1.8f)) continue;
                    Drive(car, dt, night);
                }
            }
            for (int i = 0; i < walkersBuilt; i++)
            {
                Walker person = walkers[i];
                float range = (person.position - player).sqrMagnitude;
                bool surplus = i >= walkers.Length - 4 * edge;
                if (person.live && range > (surplus ? 78 * 78 : 119 * 119)) Retire(person);
                if (!person.live && surplus) continue;
                if (!person.live && !PlaceWalker(person, i, arrived || age < 1.8f)) continue;
                Walk(person, dt);
            }
            wasRacing = race;
            gulls.Tick(dt, player);
        }

        // Score a few valid places around the player. Prefer well-spaced arrivals outside the
        // camera's forward cone and heading towards the part of town the player is entering.
        float Cost(Vector3 point, float target, bool initial)
        {
            Vector3 rel = point - player;
            float radius = rel.magnitude;
            if (radius > 111 || radius < (initial ? 10 : 45)) return float.MaxValue;
            float score = Mathf.Abs(radius - target) - .024f * Vector3.Dot(rel, velocity);
            if (!initial && camera && Vector3.Dot(camera.transform.forward, rel) > radius * .39f)
                score += Mathf.Max(0, 98 - radius) * 3.8f;
            return score;
        }

        bool PlaceDriver(Driver car, int id, bool initial)
        {
            float best = float.MaxValue;
            float desired = initial ? 28 + 6 * id : 89;
            int x = Mathf.RoundToInt((player.x + 210) / 60), z = Mathf.RoundToInt((player.z + 210) / 60);
            for (int attempt = 0; attempt < 52; attempt++)
            {
                var node = new Vector3(60 * (x + random.Next(-2, 3)) - 210, 0, 60 * (z + random.Next(-2, 3)) - 210);
                int incoming = random.Next(4);
                Vector3 f = Axis(incoming);
                if (!OnMap(node) || !OnMap(node - f * 60)) continue;
                if (BlockedRoute(node - f * 60, f)) continue;
                float distance = Range(-Gap + 6, -12);
                var p = Road(node, incoming, 0, distance, out _);
                float score = Cost(p, desired, initial);
                if (score >= float.MaxValue) continue;
                score += Vector3.Dot(f, p - player) * .17f;
                for (int j = 0; j < driversBuilt; j++)
                {
                    var other = drivers[j];
                    if (!other.live) continue;
                    float separation = (other.position - p).sqrMagnitude;
                    if (separation < 16 * 16 || (other.node == node && other.incoming == incoming))
                    {
                        score = float.MaxValue;
                        break;
                    }
                    if (separation < 36 * 36) score += 17;
                }
                if (score >= best) continue;
                best = score;
                car.node = node;
                car.incoming = incoming;
                car.distance = distance;
                car.position = p;
                car.forward = f;
            }
            if (best == float.MaxValue) return false;
            car.turn = Exit(car);
            car.speed = car.cruise * .76f;
            car.lateral = car.wait = 0;
            car.live = true;
            car.root.SetPositionAndRotation(car.position, Quaternion.LookRotation(car.forward));
            car.root.gameObject.SetActive(true);
            return true;
        }

        // A stopped player can hold a lane indefinitely. Route the next arrivals around
        // that segment at an earlier junction, leaving one vehicle free to wait politely.
        bool BlockedRoute(Vector3 node, Vector3 f)
        {
            if (velocity.sqrMagnitude > 3.24f) return false;
            var relative = player - node;
            if ((relative - f * 60).sqrMagnitude < 12 * 12) return true;
            float along = Vector3.Dot(relative, f);
            float across = Vector3.Dot(relative, Right(f)) - Shoulder;
            return along > 3 && along < 58 && Mathf.Abs(across) < (driving ? 3.1f : 2.02f);
        }

        int Exit(Driver car)
        {
            int choice = 0;
            float best = -1000;
            for (int turn = -1; turn <= 1; turn++)
            {
                var f = Axis(car.incoming + turn);
                if (!OnMap(car.node + f * 60)) continue;
                float score = Range(0, 1) + (turn == 0 ? .19f : 0);
                if (BlockedRoute(car.node, f)) score -= 12;
                for (int j = 0; j < driversBuilt; j++)
                {
                    var other = drivers[j];
                    if (other == car || !other.live || other.wait < 1.08f) continue;
                    if (other.node == car.node + f * 60 && other.incoming == ((car.incoming + turn) & 3))
                        score -= 2.25f;
                }
                if ((car.node - player).sqrMagnitude > 84 * 84)
                    score += .0039f * Vector3.Dot(player - car.node, f);
                if (score <= best) continue;
                best = score;
                choice = turn;
            }
            return choice;
        }

        void Release(Driver car)
        {
            if (car.reservation < 0) return;
            priority[car.reservation] = null;
            car.reservation = -1;
        }

        void Retire(Driver car)
        {
            Release(car);
            car.live = false;
            car.root.gameObject.SetActive(false);
        }

        bool FirstInLane(Driver car)
        {
            for (int j = 0; j < driversBuilt; j++)
            {
                var other = drivers[j];
                if (other.live && other.node == car.node && car.incoming == other.incoming
                    && other.distance > car.distance) return false;
            }
            return true;
        }

        void Drive(Driver car, float dt, bool night)
        {
            // Hold right of way until the rear axle has cleared the exit crosswalk.
            float s = car.distance;
            if (s > -Gap + 4.3f && s < -22) Release(car);
            int junction = Index(car.node);
            float free = 45;
            if (s >= -16 && car.reservation != junction)
            {
                if (priority[junction] == null && FirstInLane(car))
                {
                    if (BlockedRoute(car.node, Axis(car.incoming + car.turn))) car.turn = Exit(car);
                    car.reservation = junction;
                    priority[junction] = car;
                }
                else free = -s - 3.65f;
            }

            var f = car.forward;
            var r = Right(f);
            for (int j = 0; j < driversBuilt; j++)
            {
                Driver lead = drivers[j];
                if (lead == car || !lead.live) continue;
                var delta = lead.position - car.position;
                if (delta.sqrMagnitude > 24 * 24 || Vector3.Dot(f, lead.forward) < .38f) continue;
                float ahead = Vector3.Dot(delta, f);
                if (ahead > 0 && Mathf.Abs(Vector3.Dot(delta, r)) < 2.45f)
                    free = Mathf.Min(free, ahead - 5.86f);
            }

            var local = player - car.position;
            float aheadOfCar = Vector3.Dot(local, f), alongside = Vector3.Dot(local, r);
            float buffer = driving ? 2.26f : 1.57f;
            float clearance = driving ? 5.91f : 3.99f;
            float shoulder = 0;
            if (local.sqrMagnitude < 44 * 44)
            {
                float relative = Vector3.Dot(velocity, f);
                bool closing = driving && relative < -2.2f && aheadOfCar > -5;
                bool overtaking = driving && relative > car.speed + 1 && aheadOfCar < 2;
                if ((closing || overtaking || (aheadOfCar < 15 && car.wait > 2.35f) || car.lateral > .21f)
                    && Mathf.Abs(alongside + car.lateral) < buffer + .21f && aheadOfCar > -7 && s < -1.7f)
                    shoulder = Mathf.Min(1.79f, Mathf.Min((-s - 1.7f) * .15f, (Gap + s) * .29f));

                if (aheadOfCar > 0 && Mathf.Abs(alongside) < buffer)
                    free = Mathf.Min(free, aheadOfCar - clearance);

                // Test the next part of the actual curved path. A person crossing at an
                // angle can be outside the front bumper's current line of sight.
                if (local.sqrMagnitude < 24 * 24)
                {
                    for (float step = 2; step <= 18; step += 2)
                    {
                        var p = Road(car.node, car.incoming, car.turn, s + step, out var dir);
                        p += Right(dir) * car.lateral;
                        float seconds = Mathf.Min(1.38f, step / Mathf.Max(car.speed, 4));
                        var gap = player + velocity * seconds - p;
                        if (gap.sqrMagnitude > (buffer + .06f) * (buffer + .06f)) continue;
                        free = Mathf.Min(free, step - clearance);
                        break;
                    }
                }
            }

            float limit = car.cruise;
            float crossing = car.turn == 0 ? 7.15f : car.turn > 0 ? 4.35f : 5.36f;
            if (s > -17) limit = Mathf.Min(limit, Mathf.Sqrt(crossing * crossing + 6.5f * Mathf.Max(0, -s)));
            float desired = Mathf.Min(limit, Mathf.Sqrt(9f * Mathf.Max(0, free)));
            float old = car.speed;
            car.speed = Mathf.MoveTowards(old, desired, dt * (desired < old ? 6.7f : 2.73f));
            float movement = Mathf.Min(Mathf.Max(0, free), dt * car.speed);
            car.speed = movement / dt;
            car.wait = car.speed < .09f ? car.wait + dt : 0;
            if (car.wait > 13 && local.sqrMagnitude > 58 * 58)
            {
                Retire(car);
                return;
            }

            float prior = car.lateral;
            car.lateral = Mathf.MoveTowards(prior, Mathf.Max(0, shoulder), dt * (shoulder > prior ? 2.27f : 1.64f));
            if (local.sqrMagnitude < 64)
            {
                var next = Road(car.node,car.incoming,car.turn,car.distance+movement,out var facing);
                next += Right(facing)*car.lateral;
                if (Occupied(next,facing,car.view.Width*.47f,car.view.Length*.5f))
                {
                    car.lateral=prior;
                    car.speed=0;
                    car.view.Drive(0,0,true,night,dt);
                    return;
                }
            }
            car.distance += movement;
            float length = Length(car.turn);
            if (car.distance >= length)
            {
                car.incoming = (car.incoming + car.turn) & 3;
                car.node += Axis(car.incoming) * 60;
                car.distance -= length + Gap;
                car.turn = Exit(car);
            }
            var centre = Road(car.node, car.incoming, car.turn, car.distance, out car.forward);
            car.position = centre + Right(car.forward) * car.lateral;
            float slip = Mathf.Clamp((car.lateral - prior) / Mathf.Max(dt * 8, movement), -.19f, .19f);
            var face = car.forward + Right(car.forward) * slip;
            car.root.SetPositionAndRotation(car.position, Quaternion.LookRotation(face));
            float steer = car.distance > -1 ? car.turn * .87f : slip * 2;
            car.view.Drive(car.speed, steer, old - car.speed > dt * .37f || car.speed < .2f, night, dt);
        }

        bool PlaceWalker(Walker person, int id, bool initial)
        {
            int x = Mathf.RoundToInt(player.x / 60), z = Mathf.RoundToInt(player.z / 60);
            float best = float.MaxValue;
            float target = initial ? 19 + id * 4.2f : 78;
            person.direction = (id & 1) == 0 ? 1 : -1;
            for (int attempt = 0; attempt < 45; attempt++)
            {
                var block = new Vector3(60 * (x + random.Next(-2, 3)), 0, 60 * (z + random.Next(-2, 3)));
                if (!OnMap(block)) continue;
                float distance = Range(0, 176);
                var p = Footpath(block, person.direction, distance, out var heading);
                float score = Cost(p, target, initial);
                if (score >= best) continue;
                for (int j = 0; j < walkersBuilt; j++)
                {
                    var other = walkers[j];
                    if (!other.live) continue;
                    float gap = (p - other.position).sqrMagnitude;
                    if (gap < 7 * 7) { score = float.MaxValue; break; }
                    if (gap < 18 * 18) score += 14;
                    if (other.centre == block && other.direction == person.direction) score += 9;
                }
                if (score >= best) continue;
                best = score;
                person.centre = block;
                person.distance = distance;
                person.position = p;
                person.forward = heading;
            }
            if (best == float.MaxValue) return false;
            person.live = true;
            person.speed = person.cruise;
            person.pause = person.poseAge = person.sideStep = 0;
            person.untilRest = Range(9, 54);
            person.root.SetPositionAndRotation(person.position, Quaternion.LookRotation(person.forward));
            person.root.gameObject.SetActive(true);
            return true;
        }

        static void Retire(Walker person)
        {
            person.live = false;
            person.root.gameObject.SetActive(false);
        }

        void Walk(Walker person, float dt)
        {
            var local = player - person.position;
            float range = local.sqrMagnitude;
            if ((person.untilRest -= dt) < 0)
            {
                person.pause = Range(1.3f, 4.18f);
                person.untilRest = Range(37, 72);
            }
            person.pause -= dt;
            float goal = person.pause > 0 ? 0 : person.cruise;
            // Use the remaining width of this walker's own lane when the player
            // shares it. On narrow corners people wait instead of stepping into the road.
            var side = Right(person.forward);
            float offset = Vector3.Dot(local, side) + person.sideStep;
            float shift = 0;
            if (!driving && range < 5.5f * 5.5f && Mathf.Abs(offset) < .93f)
            {
                float room = person.direction > 0 ? .404f : .302f;
                shift = Mathf.Clamp01((5.5f - Mathf.Sqrt(range)) * .43f) * room;
            }
            person.sideStep = Mathf.MoveTowards(person.sideStep, shift, 1.41f * dt);
            float ahead = Vector3.Dot(local, person.forward);
            if (ahead > 0 && Mathf.Abs(Vector3.Dot(local, Right(person.forward))) < (driving ? 1.78f : .73f))
                goal *= Mathf.Clamp01((ahead - (driving ? 3.5f : 1.2f)) * .91f);

            for (int j = 0; j < walkersBuilt; j++)
            {
                var next = walkers[j];
                if (!next.live || next == person || next.centre != person.centre || next.direction != person.direction) continue;
                var delta = next.position - person.position;
                if (delta.sqrMagnitude < 6.25f && Vector3.Dot(person.forward, delta) > 0)
                    goal = Mathf.Min(goal, Mathf.Max(0, (delta.magnitude - 1.19f) * 1.21f));
            }
            person.speed = Mathf.MoveTowards(person.speed, goal, 2.86f * dt);
            float distance=person.distance + person.speed * person.direction * dt;
            var position=Footpath(person.centre,person.direction,distance,out var facing);
            position+=Right(facing)*person.sideStep;
            if(Occupied(position,facing,.24f,.24f)) person.speed=0;
            else
            {
                person.distance=distance;
                person.position=position;
                person.forward=facing;
            }
            bool visible = range < 93 * 93;
            if (person.root.gameObject.activeSelf != visible) person.root.gameObject.SetActive(visible);
            if (!visible) return;
            person.root.SetPositionAndRotation(person.position, Quaternion.LookRotation(person.forward));

            // Keep travel continuous, decouple only the expensive full-body rig update.
            person.poseAge += dt;
            float interval = range < 29 * 29 ? 0 : range < 62 * 62 ? .05f : range < 92 * 92 ? .111f : .19f;
            if (person.poseAge < interval) return;
            person.view.Animate(person.speed, false, person.poseAge);
            person.poseAge = 0;
        }
    }
}
