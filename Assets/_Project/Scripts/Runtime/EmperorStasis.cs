using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Game
{
    /// <summary>
    /// The Emperor's stasis net: rings of shots spray out from his bands, each stopping dead a moment after it leaves,
    /// until the screen hangs full of them; then every one turns and flies at the ship at once. Keep moving while they
    /// hang, and take the gaps they leave.
    /// </summary>
    public class EmperorStasis : MonoBehaviour, IEnemyPart, IBossAttack, IFiresBullets
    {
        [SerializeField] StasisConfig config;
        [Tooltip("Lights up while he gets ready and while the net hangs.")]
        [SerializeField] GameObject glow;

        struct Shot
        {
            public Bullet Bullet;
            public int Serial;
            public float StopAt;
            public bool Stopped;
        }

        readonly List<Shot> _shots = new();
        Transform _target;
        Pool<Bullet> _pool;
        Action _fired;
        LevelDefinition.Difficulty _difficulty;

        public Bullet BulletPrefab => config.bullet;
        public StasisConfig Config => config;
        /// <summary>The whole net hangs still, about to turn on the ship.</summary>
        public bool Holding { get; private set; }
        public int ShotsInNet
        {
            get
            {
                int n = 0;
                foreach (Shot s in _shots) if (Alive(s)) n++;
                return n;
            }
        }

        public void Arm(in EnemyContext context)
        {
            _target = context.Target;
            _pool = context.Pools.For(config.bullet);
            _fired = context.ShotFired;
            _difficulty = context.Difficulty;
            StopAllCoroutines();
            _shots.Clear();
            Holding = false;
            glow.SetActive(false);
        }

        void OnDisable()
        {
            // Destroyed with the net hanging: the shots drop away instead of staying in the air for ever.
            Release(Vector2.down);
            Holding = false;
            if (glow != null) glow.SetActive(false);
        }

        // Calls out the attack's moments, for its sounds.
        BossBrain _brain;
        BossBrain Brain => _brain ??= GetComponent<BossBrain>();

        public bool Performs(BossAttackKind kind) => kind == BossAttackKind.StasisNet;

        public IEnumerator Perform(BossConfig.Attack attack)
        {
            _shots.Clear();
            glow.SetActive(true);
            Brain.Cue(BossAttackKind.StasisNet, BossCue.Charge, attack.telegraph);
            for (float t = 0f; t < attack.telegraph; t += Time.deltaTime) yield return null;
            glow.SetActive(false);

            Brain.Cue(BossAttackKind.StasisNet, BossCue.Fire);
            float speed = config.speed * _difficulty.bulletSpeed, turn = 0f, nextRing = 0f, clock = 0f;
            int rings = 0;
            while (rings < attack.volleys || !AllStopped())
            {
                if (rings < attack.volleys && clock >= nextRing)
                {
                    Ring(attack, turn, speed, clock + config.travelTime);
                    turn += attack.angle;
                    rings++;
                    nextRing = clock + attack.volleyGap;
                }
                StopDue(clock);
                clock += Time.deltaTime;
                yield return null;
            }

            Holding = true;
            glow.SetActive(true);
            for (float t = 0f; t < config.holdTime; t += Time.deltaTime) yield return null;
            glow.SetActive(false);
            Holding = false;
            Vector2 at = _target != null && _target.gameObject.activeSelf
                ? (Vector2)_target.position
                : (Vector2)transform.position + Vector2.down;
            Turn(at);
        }

        void Ring(BossConfig.Attack attack, float turn, float speed, float stopAt)
        {
            foreach (Vector2 muzzle in attack.muzzles)
            {
                Vector2 from = transform.TransformPoint(muzzle);
                for (int i = 0; i < attack.count; i++)
                {
                    Bullet b = _pool.Get(from);
                    b.Launch(BulletPatterns.Ring(i, attack.count, turn) * speed, config.damage, _pool.ReleaseAction);
                    _shots.Add(new Shot { Bullet = b, Serial = b.Serial, StopAt = stopAt });
                }
            }
            _fired?.Invoke();
        }

        static bool Alive(Shot s) => s.Bullet.gameObject.activeSelf && s.Bullet.Serial == s.Serial;

        bool AllStopped()
        {
            foreach (Shot s in _shots)
                if (!s.Stopped && Alive(s)) return false;
            return true;
        }

        void StopDue(float clock)
        {
            for (int i = 0; i < _shots.Count; i++)
            {
                Shot s = _shots[i];
                if (s.Stopped || clock < s.StopAt) continue;
                if (Alive(s)) s.Bullet.Steer(Vector2.zero);
                s.Stopped = true;
                _shots[i] = s;
            }
        }

        /// <summary>Every hanging shot flies straight at <paramref name="at"/>.</summary>
        void Turn(Vector2 at)
        {
            float speed = config.aimedSpeed * _difficulty.bulletSpeed;
            foreach (Shot s in _shots)
            {
                if (!Alive(s)) continue;
                Vector2 to = at - (Vector2)s.Bullet.transform.position;
                s.Bullet.Steer((to.sqrMagnitude > 0.0001f ? to.normalized : Vector2.down) * speed);
            }
            _shots.Clear();
            _fired?.Invoke();
        }

        void Release(Vector2 direction)
        {
            float speed = config.aimedSpeed * (_difficulty.bulletSpeed > 0f ? _difficulty.bulletSpeed : 1f);
            foreach (Shot s in _shots)
                if (Alive(s)) s.Bullet.Steer(direction * speed);
            _shots.Clear();
        }
    }
}
