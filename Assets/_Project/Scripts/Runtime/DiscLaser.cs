using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Game
{
    /// <summary>
    /// The Disc Laser: a beam straight up from each side disc for a few seconds, hurting every enemy it touches,
    /// then a cooldown. E, left Shift, middle mouse button, gamepad X / left trigger, or the on-screen button.
    /// </summary>
    public class DiscLaser : MonoBehaviour, ISpecialAbility
    {
        [SerializeField] DiscLaserConfig config;
        [SerializeField] PlayerHealth health;
        [SerializeField] PlayerWeapon weapon;
        [SerializeField] CameraShake shake;
        [Tooltip("The two beam pictures, right then left; shown while it fires.")]
        [SerializeField] GameObject[] beams;
        [SerializeField] LayerMask enemies;

        const float Reach = 40f;

        readonly List<Collider2D> _found = new();
        InputAction _fire;
        float _remaining, _tick, _cooldown;

        public DiscLaserConfig Config => config;
        public bool IsActive => _remaining > 0f;
        /// <summary>Bought in the hangar (owner 2026-12-12); until then it is never ready.</summary>
        public bool Owned { get; set; } = true;

        public bool IsReady => Owned && !IsActive && _cooldown <= 0f;
        /// <summary>Seconds taken off the cooldown (Quick cooling upgrade).</summary>
        public float CooldownCut { get; set; }
        /// <summary>Seconds after the beams stop before it can fire again, upgrades included.</summary>
        public float Cooldown => Mathf.Max(0f, config.cooldown - CooldownCut);
        /// <summary>Seconds added to how long the beams fire (Long burn upgrade).</summary>
        public float ExtraDuration { get; set; }
        /// <summary>Multiplies the beams' damage (Hot beams upgrade).</summary>
        public float DamageScale { get; set; } = 1f;
        /// <summary>1 just after firing, falling to 0 when it is ready again (0 while it fires).</summary>
        public float CooldownShare => Cooldown > 0f ? Mathf.Clamp01(_cooldown / Cooldown) : 0f;

        public event Action Activated;

        void Awake()
        {
            _fire = SpecialKeys.Create("DiscLaser");
            foreach (GameObject beam in beams) beam.SetActive(false);
        }

        void OnEnable() => _fire.Enable();

        void OnDisable()
        {
            _fire.Disable();
            if (IsActive) Stop();
        }

        void OnDestroy() => _fire.Dispose();

        /// <summary>Returns false while it fires, cools down, the ship is dead or the game is paused.</summary>
        public bool Activate()
        {
            if (!IsReady || health.IsDead || Time.timeScale <= 0f) return false;
            _remaining = config.duration + ExtraDuration;
            _tick = 0f;
            foreach (GameObject beam in beams) beam.SetActive(true);
            if (shake != null) shake.Shake(config.shake);
            Activated?.Invoke();
            return true;
        }

        void Update()
        {
            if (_fire.WasPressedThisFrame()) Activate();
            if (!IsActive)
            {
                if (_cooldown > 0f) _cooldown -= Time.deltaTime;
                return;
            }
            _remaining -= Time.deltaTime;
            _tick -= Time.deltaTime;
            if (_tick <= 0f)
            {
                _tick += config.tickInterval;
                Strike(1f);
                Strike(-1f);
            }
            if (_remaining <= 0f) Stop();
        }

        void Strike(float side)
        {
            var filter = new ContactFilter2D { useLayerMask = true, useTriggers = true, layerMask = enemies };
            float bottom = transform.position.y + config.discOffset.y;
            var centre = new Vector2(transform.position.x + config.discOffset.x * side, bottom + Reach / 2f);
            Physics2D.OverlapBox(centre, new Vector2(config.width, Reach), 0f, filter, _found);
            float damage = config.damagePerTick * weapon.DamageScale * DamageScale;
            foreach (Collider2D found in _found)
                if (found.TryGetComponent(out Enemy enemy) && enemy.gameObject.activeSelf)
                    enemy.TakeDamage(damage, new Vector3(centre.x, found.transform.position.y, 0f));
        }

        void Stop()
        {
            _remaining = 0f;
            _cooldown = Cooldown;
            foreach (GameObject beam in beams) beam.SetActive(false);
        }
    }
}
