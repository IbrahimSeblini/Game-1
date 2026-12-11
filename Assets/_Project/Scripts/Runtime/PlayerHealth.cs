using System;
using UnityEngine;

namespace Game
{
    /// <summary>
    /// Health bar rules: bullets and collisions cost health, then a short recovery during which nothing hurts.
    /// Upgrades add health points, lengthen the recovery, turn deadly hits into near misses (Last stand) and add
    /// shields that take whole hits (Energy shield).
    /// </summary>
    public class PlayerHealth : MonoBehaviour
    {
        [SerializeField] PlayerConfig config;
        [SerializeField] CircleCollider2D hitbox;

        float _recovery;
        int _armour;

        public int Current { get; private set; }
        public int Max => Mathf.Max(1, config.maxHealth + _armour + PlaneHealth);
        /// <summary>Health points the plane flown adds or takes away (PlaneLoadout, before Awake).</summary>
        public int PlaneHealth { get; set; }
        /// <summary>Multiplies the hitbox radius for the plane flown (PlaneLoadout, before Awake).</summary>
        public float HitRadiusScale { get; set; } = 1f;
        public bool IsDead { get; private set; }
        public bool IsRecovering => _recovery > 0f;
        public float RecoveryTime => config.recoveryTime + ExtraRecovery;
        /// <summary>Seconds added to the recovery after a hit (Shock absorbers upgrade).</summary>
        public float ExtraRecovery { get; set; }
        /// <summary>Hits left this level that would destroy the ship but leave it at 1 health instead.</summary>
        public int LastStands { get; set; }
        /// <summary>Hits left this level that the shield takes instead of the hull (Energy shield upgrade).</summary>
        public int Shields { get; set; }

        /// <summary>Set after the level is won, and by tests and the performance probe.</summary>
        public bool Invulnerable { get; set; }

        /// <summary>Set while the Star Lance fires.</summary>
        public bool Shielded { get; set; }

        public event Action<int> HealthChanged;
        public event Action Damaged;
        public event Action Died;
        /// <summary>A Last stand saved the ship (raised after Damaged).</summary>
        public event Action Rescued;
        /// <summary>The shield took a hit: no health or power lost (Damaged is not raised).</summary>
        public event Action Blocked;

        void Awake()
        {
            hitbox.radius = config.hitRadius * HitRadiusScale;
            Current = Max;
        }

        /// <summary>Health points added to the standard ones (Armour plating upgrade). Refills the health.</summary>
        public void SetArmour(int points)
        {
            _armour = Mathf.Max(0, points);
            Current = Max;
            HealthChanged?.Invoke(Current);
        }

        void Update()
        {
            if (_recovery > 0f) _recovery -= Time.deltaTime;
        }

        void OnTriggerEnter2D(Collider2D other) => Touch(other);

        // Staying inside an enemy keeps hurting once the recovery is over.
        void OnTriggerStay2D(Collider2D other) => Touch(other);

        void Touch(Collider2D other)
        {
            if (other.TryGetComponent(out Bullet bullet))
            {
                // While blinking, bullets pass through, which is easier to read than vanishing.
                if (!bullet.Hostile || !bullet.gameObject.activeSelf || !CanBeHurt) return;
                bullet.Despawn();
                TakeDamage(Mathf.CeilToInt(bullet.Damage));
            }
            else if (other.TryGetComponent(out Enemy enemy)) TakeDamage(enemy.Config.contactDamage);
            else if (other.TryGetComponent(out Hazard hazard)) TakeDamage(hazard.Damage);
        }

        /// <summary>A hit now would count: not blinking, shielded by the Lance, or protected.</summary>
        public bool CanBeHurt => !IsDead && !Invulnerable && !Shielded && !IsRecovering && !Phased;

        /// <summary>Passing through everything for a moment (the Red Comet's dash): no hit counts.</summary>
        public bool Phased { get; set; }

        /// <summary>Starts a whole recovery again (let go by a claw after its hit).</summary>
        public void Recover()
        {
            if (!IsDead) _recovery = Mathf.Max(_recovery, RecoveryTime);
        }

        public void TakeDamage(int amount)
        {
            if (!CanBeHurt || amount <= 0) return;
            if (Shields > 0)
            {
                // The usual short recovery, so one burst of bullets can't strip every shield at once.
                Shields--;
                _recovery = RecoveryTime;
                Blocked?.Invoke();
                return;
            }
            bool rescued = amount >= Current && LastStands > 0;
            if (rescued) LastStands--;
            Current = rescued ? 1 : Mathf.Max(0, Current - amount);
            HealthChanged?.Invoke(Current);
            if (Current == 0)
            {
                Die();
                return;
            }
            _recovery = RecoveryTime;
            Damaged?.Invoke();
            if (rescued) Rescued?.Invoke();
        }

        /// <summary>Gives back health, up to the most. Returns false when nothing was given.</summary>
        public bool Heal(int amount)
        {
            if (IsDead || amount <= 0 || Current >= Max) return false;
            Current = Mathf.Min(Max, Current + amount);
            HealthChanged?.Invoke(Current);
            return true;
        }

        public void Kill()
        {
            if (IsDead || Invulnerable) return;
            Current = 0;
            HealthChanged?.Invoke(Current);
            Die();
        }

        void Die()
        {
            IsDead = true;
            gameObject.SetActive(false);
            Died?.Invoke();
        }
    }
}
