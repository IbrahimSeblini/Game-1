using System;
using UnityEngine;

namespace Game
{
    /// <summary>
    /// The bomber squad's craft: holds its place beside the ship, then dives into the toughest enemy near it and
    /// explodes. A new one flies back in after a while.
    /// </summary>
    public class BomberWingman : WingmanCraft
    {
        public enum State { Escort, Dive, Away }

        [SerializeField] BomberConfig config;
        [SerializeField] EnemySpawner spawner;
        [SerializeField] AreaBlast blast;
        [Tooltip("The picture, shadow and outline: hidden while a new bomber is on its way.")]
        [SerializeField] GameObject visual;

        Enemy _target;
        Vector3 _aim;
        float _timer;

        public BomberConfig Config => config;
        public State Now { get; private set; }
        public Enemy Target => _target;
        /// <summary>Big warheads upgrade.</summary>
        public float BlastDamage => config.blastDamage * (1f + Bonus(UpgradeStat.BomberWarheads));
        /// <summary>Seconds before a new bomber flies in (Quick turnaround sets it).</summary>
        public float ReturnTime =>
            Bonus(UpgradeStat.BomberTurnaround) > 0f ? Bonus(UpgradeStat.BomberTurnaround) : config.returnTime;

        /// <summary>It exploded (where).</summary>
        public event Action<Vector3> Exploded;

        protected override float FollowSharpness => config.followSharpness;

        public override void Join(Transform leader, Vector2 offset)
        {
            base.Join(leader, offset);
            Now = State.Escort;
            _target = null;
            _timer = config.firstDelay + (Side > 0 ? config.stagger : 0f);
            transform.rotation = Quaternion.identity;
            visual.SetActive(true);
        }

        void Update()
        {
            float dt = Time.deltaTime;
            if (dt <= 0f || Leader == null) return;
            switch (Now)
            {
                case State.Escort: Escort(dt); break;
                case State.Dive: Dive(dt); break;
                case State.Away: Away(dt); break;
            }
        }

        void Escort(float dt)
        {
            FollowLeader(dt);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, Quaternion.identity, config.turnRate * dt);
            if ((_timer -= dt) > 0f) return;
            _target = EnemyPicks.Toughest(spawner.Alive, transform.position, config.reach, config.targetArea);
            if (_target == null) return;
            _aim = _target.transform.position;
            _timer = config.maxDiveTime;
            Now = State.Dive;
        }

        void Dive(float dt)
        {
            if (_target != null && _target.gameObject.activeInHierarchy && !_target.Defeated)
                _aim = _target.transform.position;
            Vector3 to = _aim - transform.position;
            float step = config.diveSpeed * dt;
            if (to.magnitude <= Mathf.Max(config.hitDistance, step) || (_timer -= dt) <= 0f)
            {
                Explode();
                return;
            }
            // Nose toward the aim (the art points up), turning at a set rate so the dive curves.
            float angle = Mathf.Atan2(to.y, to.x) * Mathf.Rad2Deg - 90f;
            float turn = to.magnitude < config.lockOnDistance ? 360f : config.turnRate * dt;
            transform.rotation = Quaternion.RotateTowards(transform.rotation, Quaternion.Euler(0f, 0f, angle), turn);
            transform.position += transform.up * step;
        }

        void Explode()
        {
            Vector3 at = transform.position;
            blast.Blast(at, config.blastRadius, BlastDamage, config.effectScale);
            Exploded?.Invoke(at);
            _target = null;
            visual.SetActive(false);
            _timer = ReturnTime;
            Now = State.Away;
        }

        void Away(float dt)
        {
            if ((_timer -= dt) > 0f) return;
            transform.position = Station + Vector3.down * config.returnDrop;
            transform.rotation = Quaternion.identity;
            visual.SetActive(true);
            _timer = config.readyDelay;
            Now = State.Escort;
        }
    }
}
