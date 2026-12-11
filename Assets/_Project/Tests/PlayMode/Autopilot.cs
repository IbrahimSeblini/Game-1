using System.Collections.Generic;
using UnityEngine;

namespace Game.Tests.PlayMode
{
    /// <summary>
    /// Flies the ship like a careful human player, for the beatability tests. It sees what is on screen (no
    /// knowledge of what comes next), notices a new bullet only after a moment, decides where to go only a few
    /// times a second, keeps a little distance from bullets, flies at keyboard speed, stays out of marked lines and
    /// beams, lines up under enemies (the shield carrier first), picks up items and fires the Star Lance when cornered
    /// or when the boss is in its path.
    /// </summary>
    public class Autopilot : MonoBehaviour
    {
        /// <summary>The human limits the bot plays with.</summary>
        public struct Limits
        {
            [Tooltip("Seconds between decisions; the ship keeps its course in between.")]
            public float reactionTime;
            [Tooltip("A new bullet is ignored for this long after it appears.")]
            public float noticeTime;
            [Tooltip("How far ahead, in seconds, a decision looks.")]
            public float lookahead;
            [Tooltip("Bullets and enemies are treated as this much bigger: aiming is not pixel-perfect.")]
            public float margin;

            [Tooltip("Keyboard: eight directions at full speed, or standing still.")]
            public bool keyboard;

            public static Limits Human => new()
                { reactionTime = 0.25f, noticeTime = 0.2f, lookahead = 0.6f, margin = 0.12f, keyboard = true };
        }

        struct Threat
        {
            public Vector2 Position, Velocity;
            public float Radius;
        }

        // Preferences once it is safe; a path that gets hit always costs more than any of these.
        const float HitCost = 1000f, NearCost = 25f, NearDistance = 1f;
        // A short gun's target is kept this share of its reach away.
        const float ReachShare = 0.75f, TopRoom = 4f;
        const float HomeHeight = -7f, HomeWeight = 1f, AimWeight = 2f, AimReach = 4f, PickupWeight = 3f;
        const float EdgeMargin = 1.5f, EdgeWeight = 5f, AimClearance = 1.5f, PlanStep = 1f / 30f;
        // A laser fence is seen as a row of small dots.
        const float FenceStep = 0.4f, FenceRadius = 0.25f;
        // A dock wall this close above the ship makes its gap the place to be.
        const float WallLookAhead = 7f;
        // Being lined up with that gap matters more than any pickup: the steel cannot be dodged late.
        const float GapWeight = 8f;
        static readonly Vector2 WholeScreen = new(24f, 32f);
        static readonly Vector2[] KeyboardDirections = MakeDirections(8, 1f);
        static readonly Vector2[] AnyDirection = MakeDirections(16, 1f, 0.5f);

        readonly List<Collider2D> _found = new();
        readonly List<Threat> _threats = new();
        // Marked lines and beams: x, half width, top.
        readonly List<ColumnWarning> _columns = new();
        readonly Dictionary<Enemy, float> _columnSeen = new();
        // Marked landing spots, kept out of like marked lines.
        readonly List<DangerCircle> _circles = new();
        readonly Dictionary<Enemy, float> _circleSeen = new();
        // Jammers' fields: no harm, but the guns stop in them.
        readonly List<JamField> _fields = new();
        // Dangers enemies mark themselves (whips, blades, flames, arms, walls); soft ones (a searchlight) only cost a
        // little to stand in.
        readonly List<DangerSpot> _spots = new();
        readonly List<DangerSpot> _soft = new();
        readonly List<DangerSpot> _areas = new();
        readonly List<IMarksDanger> _markers = new();
        readonly Dictionary<Bullet, float> _firstSeen = new();
        readonly Dictionary<Bullet, int> _seenFrame = new();
        readonly List<Bullet> _stale = new();
        // Bullets on screen in the order physics lists them (dictionary order changes between runs).
        readonly List<Bullet> _visible = new();
        readonly Dictionary<Transform, Vector2> _lastPosition = new();
        readonly Dictionary<Transform, Vector2> _velocity = new();
        Vector2[] _path;

        PlayerMovement _movement;
        PlayerHealth _health;
        CircleCollider2D _hitbox;
        EnemySpawner _spawner;
        SpecialMeter _meter;
        StarLance _lance;
        float _lanceWidth;
        Limits _limits;
        ContactFilter2D _bulletFilter, _pickupFilter;
        Vector2 _input;
        float _sincePlan = float.MaxValue;
        float _clock; // its own: absolute game time rounds differently from run to run

        public int LancesFired { get; private set; }
        /// <summary>Every way it could move gets hit: when a pilot would use an escape (the Red Comet's dash).</summary>
        public bool Cornered { get; private set; }
        /// <summary>How far the gun reaches (0 = the whole screen): with a short gun it flies up to its target.</summary>
        public float GunReach { get; set; }

        public void Arm(EnemySpawner spawner, Limits limits, float lanceWidth)
        {
            _movement = GetComponent<PlayerMovement>();
            _health = GetComponent<PlayerHealth>();
            _hitbox = GetComponent<CircleCollider2D>();
            _meter = FindAnyObjectByType<SpecialMeter>();
            _lance = FindAnyObjectByType<StarLance>();
            _spawner = spawner;
            _limits = limits;
            _lanceWidth = lanceWidth;
            _path = new Vector2[Mathf.CeilToInt(limits.lookahead / PlanStep)];
            _bulletFilter = Filter("EnemyShot");
            _pickupFilter = Filter("Pickups");
        }

        static ContactFilter2D Filter(string layer) =>
            new() { useLayerMask = true, layerMask = LayerMask.GetMask(layer), useTriggers = true };

        void Update()
        {
            if (_movement == null || _health.IsDead || Time.deltaTime <= 0f) return;
            _clock += Time.deltaTime;
            Track();
            _sincePlan += Time.deltaTime;
            if (_sincePlan >= _limits.reactionTime)
            {
                _sincePlan = 0f;
                Plan();
            }
            _movement.Move(_input, Time.deltaTime);
        }

        /// <summary>Notes when each bullet was first seen and how fast enemies and items move.</summary>
        void Track()
        {
            Physics2D.OverlapBox(Vector2.zero, WholeScreen, 0f, _bulletFilter, _found);
            int frame = Time.frameCount;
            _visible.Clear();
            foreach (Collider2D c in _found)
            {
                if (!c.TryGetComponent(out Bullet bullet)) continue;
                _visible.Add(bullet);
                if (!_seenFrame.ContainsKey(bullet)) _firstSeen[bullet] = _clock;
                _seenFrame[bullet] = frame;
            }
            _stale.Clear();
            foreach (KeyValuePair<Bullet, int> seen in _seenFrame)
                if (seen.Value != frame) _stale.Add(seen.Key);
            foreach (Bullet gone in _stale)
            {
                _seenFrame.Remove(gone);
                _firstSeen.Remove(gone);
            }

            foreach (Enemy enemy in _spawner.Alive)
            {
                Measure(enemy.transform);
                if (!Column(enemy, out _)) _columnSeen.Remove(enemy);
                else if (!_columnSeen.ContainsKey(enemy)) _columnSeen[enemy] = _clock;
                if (!Circle(enemy, out _)) _circleSeen.Remove(enemy);
                else if (!_circleSeen.ContainsKey(enemy)) _circleSeen[enemy] = _clock;
            }
            Physics2D.OverlapBox(Vector2.zero, WholeScreen, 0f, _pickupFilter, _found);
            foreach (Collider2D c in _found) Measure(c.transform);
        }

        /// <summary>An enemy's marked line or firing beam, if it shows one.</summary>
        static bool Column(Enemy enemy, out ColumnWarning column)
        {
            if (!enemy.TryGetComponent(out column)) return false;
            return column.Active || column.Firing;
        }

        static bool Circle(Enemy enemy, out DangerCircle circle) =>
            enemy.TryGetComponent(out circle) && circle.Active;

        void Measure(Transform t)
        {
            Vector2 p = t.position;
            _velocity[t] = _lastPosition.TryGetValue(t, out Vector2 last) ? (p - last) / Time.deltaTime : Vector2.zero;
            _lastPosition[t] = p;
        }

        Vector2 VelocityOf(Transform t) => _velocity.TryGetValue(t, out Vector2 v) ? v : Vector2.zero;

        void Plan()
        {
            GatherThreats();
            Vector2 start = transform.position;
            float aimX = AimTarget(start, out bool hasAim, out bool isGap, out float aimY);
            float home = GunReach > 0f && hasAim && !isGap
                ? Mathf.Clamp(aimY - GunReach * ReachShare, HomeHeight, _movement.Config.boundsHalfSize.y - TopRoom)
                : HomeHeight;
            bool hasPickup = NearestPickup(start, out Vector2 pickup, out Vector2 pickupVelocity) && !isGap;

            float best = float.MaxValue, bestDanger = 0f;
            Vector2 bestInput = Vector2.zero;
            foreach (Vector2 input in _limits.keyboard ? KeyboardDirections : AnyDirection)
            {
                float danger = Danger(start, input);
                Vector2 end = _path[^1];
                float cost = danger + HomeWeight * Mathf.Abs(end.y - home);
                if (isGap) cost += GapWeight * Mathf.Abs(end.x - aimX);
                else if (hasAim) cost += AimWeight * Mathf.Min(Mathf.Abs(end.x - aimX), AimReach);
                if (hasPickup) cost += PickupWeight * Vector2.Distance(end, pickup + pickupVelocity * _limits.lookahead);
                cost += EdgeWeight * Mathf.Max(0f, Mathf.Abs(end.x) - (_movement.Config.boundsHalfSize.x - EdgeMargin));
                if (cost >= best) continue;
                best = cost;
                bestDanger = danger;
                bestInput = input;
            }
            _input = bestInput;
            Cornered = bestDanger >= HitCost;
            ConsiderStarLance(Cornered, start);
        }

        void GatherThreats()
        {
            _threats.Clear();
            _columns.Clear();
            float now = _clock;
            foreach (Enemy enemy in _spawner.Alive)
                if (Column(enemy, out ColumnWarning column) && _columnSeen.TryGetValue(enemy, out float seen) &&
                    now - seen >= _limits.noticeTime - 0.001f)
                    _columns.Add(column);
            _circles.Clear();
            foreach (Enemy enemy in _spawner.Alive)
                if (Circle(enemy, out DangerCircle circle) && _circleSeen.TryGetValue(enemy, out float marked) &&
                    now - marked >= _limits.noticeTime - 0.001f)
                    _circles.Add(circle);
            foreach (Bullet b in _visible)
            {
                if (now - _firstSeen[b] < _limits.noticeTime - 0.001f || !b.gameObject.activeInHierarchy) continue;
                var circle = (CircleCollider2D)b.GetComponent<Collider2D>();
                _threats.Add(new Threat { Position = b.transform.position, Velocity = b.Velocity, Radius = circle.radius });
            }
            foreach (Enemy enemy in _spawner.Alive)
            {
                if (!enemy.TryGetComponent(out CircleCollider2D body)) continue;
                _threats.Add(new Threat
                {
                    Position = (Vector2)enemy.transform.position + body.offset, Velocity = VelocityOf(enemy.transform),
                    Radius = body.radius
                });
            }
            GatherFences();
            GatherBallsAndFields();
            GatherMarkedSpots();
        }

        /// <summary>Spots enemies mark as dangerous themselves (Sector 7 onwards).</summary>
        void GatherMarkedSpots()
        {
            _spots.Clear();
            _soft.Clear();
            foreach (Enemy enemy in _spawner.Alive)
            {
                enemy.GetComponents(_markers);
                foreach (IMarksDanger marker in _markers) marker.AddDanger(_spots);
            }
            _areas.Clear();
            foreach (DangerSpot spot in _spots)
            {
                if (spot.Soft) _soft.Add(spot);
                else if (spot.Area) _areas.Add(spot);
                else _threats.Add(new Threat { Position = spot.Position, Velocity = spot.Velocity, Radius = spot.Radius });
            }
        }

        /// <summary>Flail balls, which hurt like shots, and jamming fields.</summary>
        void GatherBallsAndFields()
        {
            _fields.Clear();
            foreach (Enemy enemy in _spawner.Alive)
            {
                if (enemy.TryGetComponent(out JamField field)) _fields.Add(field);
                if (!enemy.TryGetComponent(out FlailSwing flail)) continue;
                var circle = flail.Ball.GetComponent<CircleCollider2D>();
                _threats.Add(new Threat
                {
                    Position = flail.Ball.position, Velocity = VelocityOf(enemy.transform) + flail.BallVelocity,
                    Radius = circle.radius * flail.Ball.lossyScale.x
                });
            }
        }

        /// <summary>Gate fences, marked while they warm up and burning after.</summary>
        void GatherFences()
        {
            foreach (Enemy enemy in _spawner.Alive)
            {
                if (!enemy.TryGetComponent(out GateFence gate) || gate.Partner == null) continue;
                Vector2 velocity = VelocityOf(enemy.transform);
                for (float x = FenceStep; x < gate.Config.gap; x += FenceStep)
                    _threats.Add(new Threat
                    {
                        Position = (Vector2)enemy.transform.position + new Vector2(x, 0f), Velocity = velocity,
                        Radius = FenceRadius
                    });
            }
        }

        /// <summary>How dangerous it is to steer <paramref name="input"/> for the look-ahead time (fills the path).</summary>
        float Danger(Vector2 start, Vector2 input)
        {
            PlayerConfig config = _movement.Config;
            for (int k = 0; k < _path.Length; k++)
                _path[k] = PlayerMovement.Clamp(start + input * (config.moveSpeed * PlanStep * (k + 1)), config.boundsHalfSize);

            float danger = 0f, own = _hitbox.radius + _limits.margin;
            foreach (Threat threat in _threats)
            {
                float reach = threat.Radius + own, nearest = float.MaxValue;
                for (int k = 0; k < _path.Length; k++)
                {
                    Vector2 at = threat.Position + threat.Velocity * (PlanStep * (k + 1));
                    float d = Vector2.Distance(_path[k], at) - reach;
                    if (d < 0f)
                    {
                        // Sooner hits are worse: there is less time to fix them at the next decision.
                        danger += HitCost * (2f - (float)k / _path.Length);
                        nearest = float.MaxValue;
                        break;
                    }
                    nearest = Mathf.Min(nearest, d);
                }
                if (nearest < NearDistance) danger += NearCost * (NearDistance - nearest);
            }
            foreach (ColumnWarning column in _columns)
            {
                int inside = 0;
                bool endsInside = false;
                for (int k = 0; k < _path.Length; k++)
                {
                    endsInside = column.Covers(_path[k], own);
                    if (endsInside) inside++;
                }
                // The way out that leaves the line soonest costs least.
                if (inside > 0) danger += HitCost * ((endsInside ? 1f : 0f) + 2f * inside / _path.Length);
            }
            foreach (DangerCircle circle in _circles)
            {
                float reach = circle.Radius + own;
                int inside = 0;
                bool endsInside = false;
                for (int k = 0; k < _path.Length; k++)
                {
                    endsInside = Vector2.Distance(_path[k], circle.Centre) < reach;
                    if (endsInside) inside++;
                }
                if (inside > 0) danger += HitCost * ((endsInside ? 1f : 0f) + 2f * inside / _path.Length);
            }
            // Marked areas, like the lines above: by how long the path stays in any of them.
            if (_areas.Count > 0)
            {
                int inside = 0;
                bool endsInside = false;
                for (int k = 0; k < _path.Length; k++)
                {
                    endsInside = false;
                    foreach (DangerSpot spot in _areas)
                        if (Vector2.Distance(_path[k], spot.Position) < spot.Radius + own)
                        {
                            endsInside = true;
                            break;
                        }
                    if (endsInside) inside++;
                }
                if (inside > 0) danger += HitCost * ((endsInside ? 1f : 0f) + 2f * inside / _path.Length);
            }
            foreach (JamField field in _fields)
                if (Vector2.Distance(_path[^1], field.transform.position) < field.Config.radius) danger += NearCost;
            foreach (DangerSpot spot in _soft)
                if (Vector2.Distance(_path[^1], spot.Position) < spot.Radius + own) danger += NearCost;
            return danger;
        }

        /// <summary>The x of the enemy to shoot first: a shield carrier, else the lowest unshielded one above the ship.</summary>
        float AimTarget(Vector2 from, out bool found, out bool isGap, out float y)
        {
            found = isGap = false;
            float lowest = float.MaxValue, x = 0f;
            y = 0f;
            foreach (Enemy enemy in _spawner.Alive)
            {
                // Aim at the part that can be hit (a boss's core).
                Vector2 p = enemy.transform.position;
                // A dock wall cannot be hit: line up with its gap instead, before it arrives.
                if (enemy.TryGetComponent(out DockWall _))
                {
                    if (p.y > from.y && p.y < from.y + WallLookAhead)
                    {
                        found = isGap = true;
                        y = p.y;
                        return p.x;
                    }
                    continue;
                }
                if (enemy.TryGetComponent(out CircleCollider2D body))
                {
                    // An armoured weak point (a boss whose heads still stand) cannot be hit.
                    if (!body.enabled) continue;
                    p += body.offset;
                }
                if (p.y < from.y + AimClearance || p.y > _movement.Config.boundsHalfSize.y + 1f) continue;
                if (enemy.TryGetComponent(out ShieldAura _))
                {
                    found = true;
                    y = p.y;
                    return p.x;
                }
                if (enemy.IsShielded || p.y >= lowest) continue;
                lowest = p.y;
                x = p.x;
                y = p.y;
                found = true;
            }
            return x;
        }

        bool NearestPickup(Vector2 from, out Vector2 position, out Vector2 velocity)
        {
            Physics2D.OverlapBox(Vector2.zero, WholeScreen, 0f, _pickupFilter, _found);
            float nearest = float.MaxValue;
            position = velocity = Vector2.zero;
            foreach (Collider2D c in _found)
            {
                float d = Vector2.Distance(from, c.transform.position);
                if (d >= nearest || !c.gameObject.activeInHierarchy) continue;
                nearest = d;
                position = c.transform.position;
                velocity = VelocityOf(c.transform);
            }
            return nearest < float.MaxValue;
        }

        void ConsiderStarLance(bool cornered, Vector2 from)
        {
            if (!_meter.IsFull || _lance.IsActive) return;
            bool bossInPath = false;
            foreach (Enemy enemy in _spawner.Alive)
            {
                // A boss's weak point that can be hit, or one of its heads.
                bool boss = enemy.TryGetComponent(out BossBrain brain) && brain.Engaged ||
                            enemy.TryGetComponent(out BossPart part) && part.Boss != null &&
                            part.Boss.GetComponent<BossBrain>().Engaged;
                if (!boss || !enemy.TryGetComponent(out CircleCollider2D body) || !body.enabled) continue;
                if (Mathf.Abs(enemy.transform.position.x + body.offset.x - from.x) < _lanceWidth / 2f) bossInPath = true;
            }
            if ((cornered || bossInPath) && _lance.Activate()) LancesFired++;
        }

        /// <summary>Standing still, and <paramref name="angles"/> directions at each of the speeds.</summary>
        static Vector2[] MakeDirections(int angles, params float[] speeds)
        {
            var list = new List<Vector2> { Vector2.zero };
            foreach (float speed in speeds)
                for (int i = 0; i < angles; i++)
                {
                    float a = i * Mathf.PI * 2f / angles;
                    list.Add(new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * speed);
                }
            return list.ToArray();
        }
    }
}
