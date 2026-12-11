using System;
using System.Collections;
using UnityEngine;

namespace Game
{
    /// <summary>
    /// Flies in from above the screen, sways along the top and runs the attacks of its current phase in a loop.
    /// A new phase starts when its health drops far enough, or when one of its parts (heads) is destroyed: a short
    /// roar, then the new attacks. While any part is left, its own weak point is armoured (cannot be hit), and so is it
    /// while a <see cref="BossMirror"/> is closed.
    /// </summary>
    [RequireComponent(typeof(Enemy))]
    public class BossBrain : MonoBehaviour
    {
        [SerializeField] BossConfig config;
        [SerializeField] GameObject warning;
        [Tooltip("Marks the weak point; shown only while it can be hit.")]
        [SerializeField] GameObject coreMarker;
        [Tooltip("Shown where each part was once it is destroyed (smoke, fire), in the order of the config's parts.")]
        [SerializeField] GameObject[] wrecks = Array.Empty<GameObject>();

        static readonly Vector2[] Centre = { Vector2.zero };

        Enemy _enemy;
        Collider2D _core;
        // Optional: what can seal the core for a while (a mirror once the parts are gone, a cloud of mist).
        ISealsCore[] _seals;
        // Optional: drops on a thread, hides among copies, spins webs (Queen Mireth).
        BossDescent _descent;
        BossDecoys _decoys;
        BossWebs _webs;
        BossTractor _tractor;
        // Optional: attacks of its own (Goda Goda's hands, drill and heads).
        IBossAttack[] _moves;
        Transform _target;
        EnemySpawner _spawner;
        Pools _pools;
        Pool<Bullet> _bullets;
        Action _fired;
        LevelDefinition.Difficulty _difficulty;
        Enemy[] _parts = Array.Empty<Enemy>();
        float _sway, _swayScale = 1f;

        public BossConfig Config => config;
        public int Phase { get; private set; }
        /// <summary>True once it has flown in and started fighting.</summary>
        public bool Engaged { get; private set; }
        /// <summary>Its own weak point can be hit (no part is left to protect it).</summary>
        public bool CoreExposed => (!config.partsArmourCore || PartsLeft == 0) && !Sealed;

        bool Sealed
        {
            get
            {
                foreach (ISealsCore seal in _seals)
                    if (seal.Sealed) return true;
                return false;
            }
        }

        /// <summary>The middle of its side-to-side movement (a boss that hides among copies changes it).</summary>
        public float AnchorX { get; set; }

        /// <summary>Something else moves it for now (a drop on its thread): the brain leaves it where it is.</summary>
        public bool Steered { get; set; }

        /// <summary>Where it would be now if nothing else moved it: on its side-to-side path at hover height.</summary>
        public Vector3 RestPosition =>
            new(AnchorX + Mathf.Sin(_sway) * config.swayAmplitude, config.hoverHeight, transform.position.z);

        /// <summary>Health of the boss and its parts together, from 1 to 0.</summary>
        public float Health01
        {
            get
            {
                float left = Mathf.Max(0f, _enemy.HitPoints), most = _enemy.MaxHitPoints;
                foreach (Enemy part in _parts)
                {
                    if (part == null) continue;
                    most += part.MaxHitPoints;
                    if (part.gameObject.activeSelf) left += Mathf.Max(0f, part.HitPoints);
                }
                return most > 0f ? Mathf.Clamp01(left / most) : 0f;
            }
        }

        public int PartsLeft
        {
            get
            {
                int left = 0;
                foreach (Enemy part in _parts)
                    if (part != null && part.gameObject.activeSelf) left++;
                return left;
            }
        }

        /// <summary>A new phase started (its index).</summary>
        public event Action<int> PhaseChanged;

        /// <summary>A moment of an attack, for its sounds; for a charge, the seconds until it fires.</summary>
        public event Action<BossAttackKind, BossCue, float> Cued;

        /// <summary>Called out by the brain, and by attacks of the boss's own components at their moments.</summary>
        public void Cue(BossAttackKind kind, BossCue cue, float lead = 0f) => Cued?.Invoke(kind, cue, lead);

        // Gone (destroyed, or a test ending): whatever its attacks were doing is cut short.
        void OnDisable() => Cue(default, BossCue.Halt);

        void Awake()
        {
            _enemy = GetComponent<Enemy>();
            _core = GetComponent<Collider2D>();
            _seals = GetComponents<ISealsCore>();
            _descent = GetComponent<BossDescent>();
            _decoys = GetComponent<BossDecoys>();
            _webs = GetComponent<BossWebs>();
            _tractor = GetComponent<BossTractor>();
            _moves = GetComponents<IBossAttack>();
        }

        public void Arm(Transform target, Pools pools, EnemySpawner spawner, Action fired, LevelDefinition.Difficulty difficulty)
        {
            _target = target;
            _spawner = spawner;
            _pools = pools;
            _bullets = pools.For(config.bulletPrefab);
            _fired = fired;
            _difficulty = difficulty;
            Phase = 0;
            Engaged = false;
            Steered = false;
            AnchorX = 0f;
            _sway = 0f;
            _swayScale = config.phases.Length > 0 ? config.phases[0].moveScale : 1f;
            transform.position = new Vector3(0f, config.entryHeight, 0f);
            warning.SetActive(false);

            _parts = new Enemy[config.parts.Length];
            for (int i = 0; i < _parts.Length; i++)
            {
                BossConfig.Part part = config.parts[i];
                _parts[i] = spawner.Spawn(part.enemy, (Vector2)transform.position + part.offset);
                _parts[i].GetComponent<BossPart>().Attach(transform, part.offset);
            }
            foreach (GameObject wreck in wrecks) wreck.SetActive(false);
            UpdateArmour();

            StopAllCoroutines();
            StartCoroutine(Fight());
        }

        void Update()
        {
            if (Steered)
            {
                UpdateArmour();
                return;
            }
            Vector3 p = transform.position;
            if (!Engaged)
            {
                p.y = Mathf.MoveTowards(p.y, config.hoverHeight, config.entrySpeed * Time.deltaTime);
                Engaged = p.y <= config.hoverHeight;
            }
            else
            {
                _sway += Time.deltaTime * config.swayFrequency * _swayScale;
                p.x = AnchorX + Mathf.Sin(_sway) * config.swayAmplitude;
            }
            transform.position = p;
            UpdateArmour();
        }

        void UpdateArmour()
        {
            bool exposed = CoreExposed;
            if (_core.enabled != exposed) _core.enabled = exposed;
            if (coreMarker != null && coreMarker.activeSelf != exposed) coreMarker.SetActive(exposed);
            for (int i = 0; i < wrecks.Length && i < _parts.Length; i++)
            {
                bool gone = !_parts[i].gameObject.activeSelf;
                if (wrecks[i].activeSelf == gone) continue;
                wrecks[i].SetActive(gone);
                if (gone) Drop(config.partReward, _parts[i].transform.position);
            }
        }

        void Drop(Pickup reward, Vector3 at)
        {
            if (reward == null) return;
            Pool<Pickup> pool = _pools.For(reward);
            pool.Get(at).Drop(pool.ReleaseAction);
        }

        /// <summary>How fast attacks follow each other: the level's fire rate and the boss's own.</summary>
        float AttackRate => _difficulty.fireRate * config.attackRate;

        int DuePhase => config.PhaseFor(Health01, PartsLeft);
        bool PhaseDue => DuePhase > Phase;

        bool TargetAlive => _target != null && _target.gameObject.activeSelf;

        /// <summary>The part doing an attack, or null for the boss itself; false if that part is gone.</summary>
        bool Performer(BossConfig.Attack attack, out Enemy part)
        {
            part = null;
            if (attack.part <= 0) return true;
            if (attack.part > _parts.Length) return false;
            part = _parts[attack.part - 1];
            return part.gameObject.activeSelf;
        }

        IEnumerator Fight()
        {
            while (!Engaged) yield return null;
            while (true)
            {
                BossConfig.Attack[] attacks = config.phases[Phase].attacks;
                for (int a = 0; a < attacks.Length && !PhaseDue; a++)
                {
                    if (!Performer(attacks[a], out _)) continue;
                    if (attacks[a].overlap) StartCoroutine(Perform(attacks[a]));
                    else yield return Perform(attacks[a]);
                }
                // At least one frame per cycle, even if every attack is instant or skipped.
                yield return null;
                if (!PhaseDue) continue;

                Phase = DuePhase;
                _swayScale = config.phases[Phase].moveScale;
                PhaseChanged?.Invoke(Phase);
                Drop(config.phaseReward, transform.position);
                warning.SetActive(true);
                yield return Wait(config.phaseChangePause);
                warning.SetActive(false);
            }
        }

        IEnumerator Perform(BossConfig.Attack attack)
        {
            switch (attack.kind)
            {
                case BossAttackKind.Beam:
                    yield return Beam(attack);
                    yield break;
                case BossAttackKind.Descend:
                    yield return Descend(attack);
                    yield break;
                case BossAttackKind.Tractor:
                    if (_tractor != null && TargetAlive)
                    {
                        Cue(attack.kind, BossCue.Charge, attack.telegraph);
                        yield return _tractor.Pull(_target, attack.telegraph, attack.duration);
                        Cue(attack.kind, BossCue.End);
                    }
                    yield return Wait(attack.pauseAfter / AttackRate);
                    yield break;
                case BossAttackKind.Shuffle:
                    if (_decoys != null)
                    {
                        Cue(attack.kind, BossCue.Fire);
                        yield return _decoys.Shuffle(attack.telegraph);
                        Cue(attack.kind, BossCue.End);
                    }
                    yield return Wait(attack.pauseAfter / AttackRate);
                    yield break;
            }
            foreach (IBossAttack move in _moves)
            {
                if (!move.Performs(attack.kind)) continue;
                // Its own moments (charge, fire) it calls out itself.
                if (TargetAlive) yield return move.Perform(attack);
                Cue(attack.kind, BossCue.End);
                yield return Wait(attack.pauseAfter / AttackRate);
                yield break;
            }
            if (attack.telegraph > 0f && Performer(attack, out Enemy part))
            {
                // A part's attack glows on that part.
                GameObject glow = part != null ? part.GetComponent<BossPart>().Warning : warning;
                glow.SetActive(true);
                Cue(attack.kind, BossCue.Charge, attack.telegraph);
                yield return Wait(attack.telegraph);
                glow.SetActive(false);
            }
            float turn = 0f;
            for (int v = 0; v < attack.volleys && !PhaseDue && Performer(attack, out _); v++)
            {
                if (TargetAlive)
                {
                    if (v == 0) Cue(attack.kind, BossCue.Fire);
                    Volley(attack, turn);
                }
                turn += attack.angle;
                if (v + 1 < attack.volleys) yield return Wait(attack.volleyGap / AttackRate);
            }
            Cue(attack.kind, BossCue.End);
            yield return Wait(attack.pauseAfter / AttackRate);
        }

        /// <summary>
        /// Drops on its thread over the ship (its copies fade first), fires its rings while it hangs low, climbs back.
        /// It always climbs back, even when a new phase is due.
        /// </summary>
        IEnumerator Descend(BossConfig.Attack attack)
        {
            if (_descent == null) yield break;
            if (_decoys != null) _decoys.Dismiss();
            Cue(attack.kind, BossCue.Charge, attack.telegraph);
            yield return _descent.Drop(attack, _target);
            float turn = 0f;
            for (int v = 0; v < attack.volleys && !PhaseDue; v++)
            {
                if (TargetAlive)
                {
                    if (v == 0) Cue(attack.kind, BossCue.Fire);
                    Volley(attack, turn);
                }
                turn += attack.angle;
                yield return Wait(attack.volleyGap / AttackRate);
            }
            Cue(attack.kind, BossCue.End);
            yield return _descent.Climb();
            yield return Wait(attack.pauseAfter / AttackRate);
        }

        // Share of the warning time the line takes to travel a sweep's path; in the rest it comes back to the start.
        const float SweepShown = 0.6f;

        /// <summary>
        /// The boss or a part marks the column below it, then fires its beam down it. Only the pause shortens with fire
        /// rate. A beam still marked or firing from before is let finish first. A part's beam may sweep: its warning
        /// line travels the path and comes back to where the beam starts, then the beam follows the path.
        /// </summary>
        IEnumerator Beam(BossConfig.Attack attack)
        {
            if (!Performer(attack, out Enemy part)) yield break;
            ColumnWarning column = (part != null ? part.gameObject : gameObject).GetComponent<ColumnWarning>();
            if (column == null) yield break;
            while (column.Active || column.Firing)
            {
                if (PhaseDue || !column.isActiveAndEnabled) yield break;
                yield return null;
            }
            // Only a part turns: the boss itself is a giant picture.
            Transform turn = part != null ? column.transform : null;
            if (turn != null) column.PlanSweep(attack.sweepFrom, attack.sweepTo);
            Aim(turn, attack.sweepFrom);
            column.Show(true);
            Cue(attack.kind, BossCue.Charge, attack.telegraph);
            for (float t = 0f; t < attack.telegraph && column.isActiveAndEnabled && !PhaseDue; t += Time.deltaTime)
            {
                float shown = t / attack.telegraph;
                Aim(turn, Sweep(attack, shown < SweepShown ? shown / SweepShown : (1f - shown) / (1f - SweepShown)));
                yield return null;
            }
            column.Show(false);
            if (column.isActiveAndEnabled && !PhaseDue && TargetAlive)
            {
                Aim(turn, attack.sweepFrom);
                column.Fire(true);
                Cue(attack.kind, BossCue.Fire);
                _fired?.Invoke();
                for (float t = 0f; t < attack.duration && column.isActiveAndEnabled; t += Time.deltaTime)
                {
                    Aim(turn, Sweep(attack, t / attack.duration));
                    yield return null;
                }
                column.Fire(false);
            }
            Cue(attack.kind, BossCue.End);
            Aim(turn, 0f);
            column.PlanSweep(0f, 0f);
            yield return Wait(attack.pauseAfter / AttackRate);
        }

        static float Sweep(BossConfig.Attack attack, float progress) =>
            Mathf.Lerp(attack.sweepFrom, attack.sweepTo, Mathf.SmoothStep(0f, 1f, progress));

        /// <summary>Turns a part so its beam points <paramref name="degrees"/> from straight down (positive: right).</summary>
        static void Aim(Transform part, float degrees)
        {
            if (part != null) part.rotation = Quaternion.Euler(0f, 0f, degrees);
        }

        /// <summary>One volley from the boss, and from each copy too if the attack is echoed.</summary>
        void Volley(BossConfig.Attack attack, float turn)
        {
            VolleyFrom(attack, turn, transform.position);
            if (attack.echo && _decoys != null)
                for (int i = 0; i < _decoys.Copies.Length; i++)
                    if (_decoys.Shown(i)) VolleyFrom(attack, turn, _decoys.Copies[i].position);
            _fired?.Invoke();
        }

        void VolleyFrom(BossConfig.Attack attack, float turn, Vector2 origin)
        {
            Vector2[] muzzles = attack.muzzles != null && attack.muzzles.Length > 0 ? attack.muzzles : Centre;
            float speed = attack.bulletSpeed * _difficulty.bulletSpeed;
            Pool<Bullet> shots = attack.bullet != null ? _pools.For(attack.bullet) : _bullets;
            foreach (Vector2 muzzle in muzzles)
            {
                Vector2 from = origin + muzzle;
                Vector2 aim = ((Vector2)_target.position - from).normalized;
                switch (attack.kind)
                {
                    case BossAttackKind.Summon:
                        if (attack.summon != null) _spawner.Spawn(attack.summon, from);
                        break;
                    case BossAttackKind.Ring:
                    case BossAttackKind.Descend:
                        for (int i = 0; i < attack.count; i++)
                            Shoot(shots, from, BulletPatterns.Ring(i, attack.count, turn) * speed);
                        break;
                    case BossAttackKind.Web:
                        if (_webs != null) _webs.Spin(from, aim, attack.count, attack.angle);
                        break;
                    default:
                        for (int i = 0; i < attack.count; i++)
                            Shoot(shots, from, BulletPatterns.Fan(aim, i, attack.count, attack.angle) * speed);
                        break;
                }
            }
        }

        void Shoot(Pool<Bullet> shots, Vector2 from, Vector2 velocity) =>
            shots.Get(from).Launch(velocity, config.bulletDamage, shots.ReleaseAction);

        static IEnumerator Wait(float seconds)
        {
            for (float t = 0f; t < seconds; t += Time.deltaTime) yield return null;
        }
    }
}
