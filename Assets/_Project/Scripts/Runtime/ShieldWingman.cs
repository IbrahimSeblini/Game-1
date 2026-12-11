using System;
using System.Collections.Generic;
using UnityEngine;

namespace Game
{
    /// <summary>
    /// The shield drone squad's craft: flies close beside the ship with an energy arc on its outer side that catches
    /// enemy shots. After a few it breaks, and comes back after a while.
    /// </summary>
    public class ShieldWingman : WingmanCraft
    {
        [SerializeField] ShieldDroneConfig config;
        [Tooltip("The drone's picture, mirrored for the one on the left so the arc faces out.")]
        [SerializeField] Transform visual;
        [SerializeField] SpriteRenderer arc;

        readonly List<Collider2D> _found = new();
        ContactFilter2D _enemyShots;
        int _caught;
        float _brokenLeft, _flashLeft;

        public ShieldDroneConfig Config => config;
        /// <summary>Shots the arc holds before it breaks (more with Thick arcs).</summary>
        public int Capacity => Mathf.Max(1, config.hits + Mathf.RoundToInt(Bonus(UpgradeStat.ShieldArcs)));
        /// <summary>Seconds a broken arc takes to come back (Quick recharge sets it).</summary>
        public float RechargeTime => Bonus(UpgradeStat.ShieldRecharge) > 0f ? Bonus(UpgradeStat.ShieldRecharge) : config.rechargeTime;
        public SpriteRenderer Arc => arc;
        public bool ShieldUp => _brokenLeft <= 0f;
        public int HitsLeft => ShieldUp ? Capacity - _caught : 0;
        /// <summary>Where it catches shots.</summary>
        public Vector3 CatchPoint => transform.position + new Vector3(config.catchOffset.x * Side, config.catchOffset.y);

        /// <summary>A shot was caught (for sound or effects).</summary>
        public event Action Caught;
        /// <summary>The arc broke.</summary>
        public event Action Broke;

        protected override float FollowSharpness => config.followSharpness;

        void Awake() => _enemyShots = new ContactFilter2D
        {
            useLayerMask = true, layerMask = LayerMask.GetMask("EnemyShot"), useTriggers = true
        };

        public override void Join(Transform leader, Vector2 offset)
        {
            base.Join(leader, offset);
            Vector3 scale = visual.localScale;
            scale.x = Mathf.Abs(scale.x) * Side;
            visual.localScale = scale;
            _caught = 0;
            _brokenLeft = 0f;
            ShowArc();
        }

        void Update()
        {
            if (Time.deltaTime <= 0f || Leader == null) return;
            FollowLeader(Time.deltaTime);
            if (!ShieldUp)
            {
                _brokenLeft -= Time.deltaTime;
                if (ShieldUp)
                {
                    _caught = 0;
                    ShowArc();
                }
                return;
            }
            CatchShots();
            if (_flashLeft > 0f && (_flashLeft -= Time.deltaTime) <= 0f) ShowArc();
        }

        void CatchShots()
        {
            Physics2D.OverlapCircle(CatchPoint, config.catchRadius, _enemyShots, _found);
            foreach (Collider2D c in _found)
            {
                if (!c.TryGetComponent(out Bullet shot) || !shot.Hostile || !shot.gameObject.activeSelf) continue;
                shot.Despawn();
                _caught++;
                Caught?.Invoke();
                if (_caught >= Capacity)
                {
                    _brokenLeft = RechargeTime;
                    arc.enabled = false;
                    Broke?.Invoke();
                    return;
                }
                _flashLeft = config.flashTime;
                arc.color = Color.white;
            }
        }

        /// <summary>The arc as strong as it is: fainter with each shot it has taken.</summary>
        void ShowArc()
        {
            arc.enabled = true;
            float strength = 1f - (float)_caught / Capacity;
            arc.color = new Color(1f, 1f, 1f, Mathf.Lerp(config.weakestAlpha, 1f, strength));
        }
    }
}
