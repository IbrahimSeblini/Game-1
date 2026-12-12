using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Game
{
    /// <summary>
    /// The special attack. When the meter is full: a lightning column from the horns hurts every enemy in it,
    /// enemy bullets on screen vanish, and the ship can't be hurt until it ends.
    /// Space, right mouse button, gamepad A / right trigger, or the on-screen button.
    /// </summary>
    public class StarLance : MonoBehaviour
    {
        [SerializeField] SpecialConfig config;
        [SerializeField] SpecialMeter meter;
        [SerializeField] PlayerHealth health;
        [SerializeField] CameraShake shake;
        [SerializeField] GameObject column;
        [SerializeField] LayerMask enemies;
        [SerializeField] LayerMask enemyShots;

        static readonly Vector2 WholeScreen = new(40f, 40f);

        readonly List<Collider2D> _found = new();
        InputAction _fire;
        float _remaining, _tick;

        public bool IsActive => _remaining > 0f;
        public SpecialConfig Config => config;
        /// <summary>Seconds added to each strike (Lance duration upgrade).</summary>
        public float ExtraDuration { get; set; }
        /// <summary>Multiplies the damage (High voltage upgrade).</summary>
        public float DamageScale { get; set; } = 1f;
        /// <summary>Multiplies the column's width (Wide strike upgrade).</summary>
        public float WidthScale { get; set; } = 1f;
        public float Duration => config.duration + ExtraDuration;
        public float Width => config.width * WidthScale;

        public event Action Activated;

        void Awake()
        {
            _fire = new InputAction("StarLance", InputActionType.Button);
            _fire.AddBinding("<Keyboard>/space");
            _fire.AddBinding("<Mouse>/rightButton");
            _fire.AddBinding("<Gamepad>/buttonSouth");
            _fire.AddBinding("<Gamepad>/rightTrigger");
            column.SetActive(false);
        }

        void OnEnable() => _fire.Enable();

        void OnDisable()
        {
            _fire.Disable();
            if (IsActive) Stop();
        }

        void OnDestroy() => _fire.Dispose();

        /// <summary>Returns false when the meter is not full, the attack is already running or the game is paused.</summary>
        /// <summary>Bought in the hangar (owner 2026-12-12); until then it can't fire.</summary>
        public bool Owned { get; set; } = true;

        public bool Activate()
        {
            if (!Owned || IsActive || health.IsDead || Time.timeScale <= 0f || !meter.Spend()) return false;
            _remaining = Duration;
            _tick = 0f;
            meter.Locked = true;
            health.Shielded = true;
            Vector3 scale = column.transform.localScale;
            column.transform.localScale = new Vector3(WidthScale, scale.y, scale.z);
            column.SetActive(true);
            shake.Shake(config.shake);
            Activated?.Invoke();
            return true;
        }

        void Update()
        {
            if (_fire.WasPressedThisFrame()) Activate();
            if (!IsActive) return;

            _remaining -= Time.deltaTime;
            _tick -= Time.deltaTime;
            if (_tick <= 0f)
            {
                _tick += config.tickInterval;
                Strike();
            }
            if (_remaining <= 0f) Stop();
        }

        void Strike()
        {
            var filter = new ContactFilter2D { useLayerMask = true, useTriggers = true };

            // Enemy bullets anywhere on screen vanish.
            filter.layerMask = enemyShots;
            Physics2D.OverlapBox(Vector2.zero, WholeScreen, 0f, filter, _found);
            foreach (Collider2D found in _found)
                if (found.TryGetComponent(out Bullet bullet)) bullet.Despawn();

            // Enemies in the column take damage.
            float bottom = transform.position.y + config.noseOffset;
            var centre = new Vector2(transform.position.x, bottom + WholeScreen.y / 2f);
            filter.layerMask = enemies;
            Physics2D.OverlapBox(centre, new Vector2(Width, WholeScreen.y), 0f, filter, _found);
            foreach (Collider2D found in _found)
                if (found.TryGetComponent(out Enemy enemy) && enemy.gameObject.activeSelf)
                    enemy.TakeDamage(config.damagePerTick * DamageScale, found.transform.position, pierce: true);
        }

        void Stop()
        {
            _remaining = 0f;
            meter.Locked = false;
            health.Shielded = false;
            column.SetActive(false);
        }
    }
}
