using System;
using UnityEngine;

namespace Game
{
    /// <summary>Health and collisions. Player bullets damage it.</summary>
    public class Enemy : MonoBehaviour
    {
        [SerializeField] EnemyConfig config;
        [SerializeField] float explosionScale = 1f;

        Action<Enemy> _despawned;
        Action<Enemy> _killed;
        Action<Vector3> _hit;
        // Fractional: upgraded shots deal fractions of a point.
        float _hitPoints;

        // A hit that leaves less than this counts as a kill, so float rounding never needs one more shot.
        const float Dead = 0.001f;

        // Long before frame 0, and small enough that "frames since" cannot overflow.
        const int NeverShielded = -1000;
        int _shieldFrame = NeverShielded;
        IEnemyPart[] _parts;
        IKnockOut _knockOut;
        bool _knockOutFound;

        public EnemyConfig Config => config;
        public float ExplosionScale => explosionScale;
        public float HitPoints => _hitPoints;
        /// <summary>Its health has run out (it may still be on screen for this frame).</summary>
        public bool Defeated => _hitPoints <= Dead;
        public int MaxHitPoints { get; private set; }
        /// <summary>Health left, from 1 (untouched) to 0.</summary>
        public float Health01 => MaxHitPoints > 0 ? Mathf.Clamp01(_hitPoints / MaxHitPoints) : 0f;

        /// <summary>A Warden's shield covers it: shots do no harm.</summary>
        public bool IsShielded => Time.frameCount - _shieldFrame <= 1;

        /// <summary>The parts the spawner readies (looked up once per instance).</summary>
        public IEnemyPart[] Parts => _parts ??= GetComponents<IEnemyPart>();

        public event Action Damaged;
        /// <summary>Destroyed by the player (not merely gone off screen).</summary>
        public event Action Destroyed;

        /// <summary>Covers it with a shield for this frame; a shield keeps calling.</summary>
        public void Shield() => _shieldFrame = Time.frameCount;

        /// <param name="healthScale">The level's difficulty: hit points are multiplied by it.</param>
        public void Spawn(Action<Enemy> despawned, Action<Enemy> killed, Action<Vector3> hit, float healthScale = 1f)
        {
            _despawned = despawned;
            _killed = killed;
            _hit = hit;
            MaxHitPoints = Mathf.Max(1, Mathf.RoundToInt(config.hitPoints * healthScale));
            _hitPoints = MaxHitPoints;
            _shieldFrame = NeverShielded;
        }

        public void Despawn() => _despawned?.Invoke(this);

        /// <summary>A Mender gives health back, up to full.</summary>
        public void Heal(float amount)
        {
            if (_hitPoints > 0f) _hitPoints = Mathf.Min(MaxHitPoints, _hitPoints + amount);
        }

        void OnTriggerEnter2D(Collider2D other)
        {
            if (!gameObject.activeSelf) return;
            if (!other.TryGetComponent(out Bullet bullet) || bullet.Hostile || !bullet.gameObject.activeSelf) return;
            if (!bullet.FirstTouch(this)) return; // a piercing shot crossing another of this enemy's colliders
            Vector3 at = bullet.transform.position;
            float damage = bullet.Damage;
            bullet.HitAndContinue();
            TakeDamage(damage, at);
        }

        /// <summary>Hurts the enemy; at zero hit points it is destroyed. <paramref name="at"/> is where the hit lands.</summary>
        /// <param name="pierce">Goes through a shield (the Star Lance).</param>
        public void TakeDamage(float amount, Vector3 at, bool pierce = false)
        {
            if (!gameObject.activeSelf || _hitPoints <= 0f) return;
            _hit?.Invoke(at);
            if (IsShielded && !pierce) return;
            _hitPoints -= amount;
            if (_hitPoints > Dead)
            {
                Damaged?.Invoke();
                return;
            }
            if (!_knockOutFound)
            {
                _knockOut = GetComponent<IKnockOut>();
                _knockOutFound = true;
            }
            if (_knockOut != null && _knockOut.KnockOut())
            {
                _hitPoints = MaxHitPoints;
                return;
            }
            _killed?.Invoke(this);
            Destroyed?.Invoke();
            Despawn();
        }
    }
}
