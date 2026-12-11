using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Game
{
    /// <summary>
    /// What every Fleet special shares: the special keys, acting for a while (or at once), then a cooldown.
    /// Each plane's special says what happens when it starts, while it acts and when it ends.
    /// </summary>
    public abstract class PlaneSpecial : MonoBehaviour, ISpecialAbility
    {
        [SerializeField] protected PlayerHealth health;

        InputAction _fire;
        float _remaining, _cooldown;

        /// <summary>Seconds it acts; 0 = all at once.</summary>
        protected abstract float Duration { get; }
        protected abstract float CooldownTime { get; }
        /// <summary>False while something it needs is missing (the Prism's stored shards).</summary>
        protected virtual bool CanStart => true;
        /// <summary>0 when it starts acting, 1 when it ends.</summary>
        protected float Progress => Duration > 0f ? 1f - Mathf.Clamp01(_remaining / Duration) : 1f;
        protected float CooldownLeft => _cooldown;

        public bool IsActive => _remaining > 0f;
        public bool IsReady => !IsActive && _cooldown <= 0f && CanStart;
        public virtual float CooldownShare => CooldownTime > 0f ? Mathf.Clamp01(_cooldown / CooldownTime) : 0f;

        public event Action Activated;

        protected virtual void Awake() => _fire = SpecialKeys.Create(GetType().Name);

        protected virtual void OnEnable() => _fire.Enable();

        protected virtual void OnDisable()
        {
            _fire.Disable();
            if (IsActive) Finish();
        }

        void OnDestroy() => _fire?.Dispose();

        public bool Activate()
        {
            if (!isActiveAndEnabled || !IsReady || health.IsDead || Time.timeScale <= 0f) return false;
            _remaining = Duration;
            Begin();
            Activated?.Invoke();
            if (_remaining <= 0f) Finish();
            return true;
        }

        protected virtual void Update()
        {
            if (_fire.WasPressedThisFrame()) Activate();
            if (!IsActive)
            {
                if (_cooldown > 0f) _cooldown -= Time.deltaTime;
                return;
            }
            _remaining -= Time.deltaTime;
            Act(Time.deltaTime);
            if (_remaining <= 0f) Finish();
        }

        void Finish()
        {
            _remaining = 0f;
            _cooldown = CooldownTime;
            End();
        }

        protected abstract void Begin();
        protected virtual void Act(float deltaTime) { }
        protected virtual void End() { }
    }
}
