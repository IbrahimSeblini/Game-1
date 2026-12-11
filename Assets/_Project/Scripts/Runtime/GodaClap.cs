using System;
using System.Collections;
using UnityEngine;

namespace Game
{
    /// <summary>
    /// Goda Goda's clap: a hand flies to each side of the screen at the ship's height, the lane between them warns,
    /// then they slam together in the middle with a burst of shots. Move up or down out of the lane.
    /// </summary>
    public class GodaClap : MonoBehaviour, IEnemyPart, IBossAttack, IFiresBullets
    {
        [SerializeField] GodaClapConfig config;

        GodaArms _arms;
        Transform _target;
        PlayerHealth _health;
        Pool<Bullet> _bullets;
        Action _fired;
        float _speedScale = 1f;

        public GodaClapConfig Config => config;
        public Bullet BulletPrefab => config.bulletPrefab;
        /// <summary>Where the last clap met.</summary>
        public Vector2 LastMeeting { get; private set; }

        public event Action Clapped;

        void Awake() => _arms = GetComponent<GodaArms>();

        public void Arm(in EnemyContext context)
        {
            _target = context.Target;
            _health = _target != null ? _target.GetComponent<PlayerHealth>() : null;
            _bullets = context.Pools.For(config.bulletPrefab);
            _fired = context.ShotFired;
            _speedScale = context.Difficulty.bulletSpeed;
        }

        // Calls out the attack's moments, for its sounds.
        BossBrain _brain;
        BossBrain Brain => _brain ??= GetComponent<BossBrain>();

        public bool Performs(BossAttackKind kind) => kind == BossAttackKind.Clap;

        bool ShipAlive => _target != null && _target.gameObject.activeSelf;

        float Height => ShipAlive ? Mathf.Max(config.lowest, _target.position.y) : config.lowest;

        public IEnumerator Perform(BossConfig.Attack attack)
        {
            GodaLimb left, right;
            for (float waited = 0f; !_arms.ReadyPair(out left, out right); waited += Time.deltaTime)
            {
                if (waited > config.waitForHands) yield break;
                yield return null;
            }
            if (!ShipAlive) yield break;
            left.Send();
            right.Send();
            left.Glow(true);
            right.Glow(true);
            left.Point(Vector2.right);
            right.Point(Vector2.left);

            // To the sides, at the ship's height.
            float y = left.Position.y;
            while (left.IsOut || right.IsOut)
            {
                y = Mathf.MoveTowards(y, Height, config.gatherSpeed * Time.deltaTime);
                bool leftThere = Gather(left, -1f, y), rightThere = Gather(right, 1f, y);
                if (leftThere && rightThere && Mathf.Approximately(y, Height)) break;
                yield return null;
            }

            // The lane warns; the hands follow the ship's height, then hold still.
            Show(left, true);
            Show(right, true);
            Brain.Cue(BossAttackKind.Clap, BossCue.Charge, attack.telegraph);
            for (float t = 0f; t < attack.telegraph && (left.IsOut || right.IsOut); t += Time.deltaTime)
            {
                if (t < attack.telegraph - config.lockTime)
                    y = Mathf.MoveTowards(y, Height, config.trackSpeed * Time.deltaTime);
                Place(left, -config.sideX, y);
                Place(right, config.sideX, y);
                yield return null;
            }
            Show(left, false);
            Show(right, false);

            // The slam.
            Brain.Cue(BossAttackKind.Clap, BossCue.Fire);
            bool hit = false;
            for (float x = config.sideX; x > 0f && (left.IsOut || right.IsOut);)
            {
                x = Mathf.Max(0f, x - config.slamSpeed * Time.deltaTime);
                Place(left, -x, y);
                Place(right, x, y);
                if (!hit) hit = Strike(left) || Strike(right);
                yield return null;
            }
            if (left.IsOut || right.IsOut) Burst(new Vector2(0f, y));
            for (float t = 0f; t < config.rest; t += Time.deltaTime) yield return null;

            // The hands go home while his next attack starts (owner: no waiting).
            StartCoroutine(left.Return(config.returnSpeed));
            StartCoroutine(right.Return(config.returnSpeed));
        }

        bool Gather(GodaLimb hand, float side, float y)
        {
            if (!hand.IsOut) return true;
            var to = new Vector2(side * config.sideX, y);
            hand.MoveTo(Vector2.MoveTowards(hand.Position, to, config.gatherSpeed * Time.deltaTime));
            return (hand.Position - to).sqrMagnitude < 0.0004f;
        }

        static void Place(GodaLimb hand, float x, float y)
        {
            if (hand.IsOut) hand.MoveTo(new Vector2(x, y));
        }

        static void Show(GodaLimb hand, bool on)
        {
            bool shown = on && hand.IsOut;
            hand.Column.Show(shown);
            hand.Glow(shown);
        }

        bool Strike(GodaLimb hand)
        {
            if (!hand.IsOut || !ShipAlive || !_health.CanBeHurt) return false;
            if (Vector2.Distance(hand.Position, _target.position) > config.hitRadius) return false;
            _health.TakeDamage(config.damage);
            return true;
        }

        void Burst(Vector2 at)
        {
            LastMeeting = at;
            float speed = config.shotSpeed * _speedScale;
            for (int i = 0; i < config.shots; i++)
                _bullets.Get(at).Launch(BulletPatterns.Ring(i, config.shots, 0f) * speed, config.shotDamage,
                    _bullets.ReleaseAction);
            _fired?.Invoke();
            Clapped?.Invoke();
        }
    }
}
