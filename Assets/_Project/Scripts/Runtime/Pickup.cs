using System;
using UnityEngine;

namespace Game
{
    public enum PickupKind
    {
        Power,
        Wingmen,
        /// <summary>Fills the Star Lance (owner 2026-12-12: 3% of kills drop one).</summary>
        LanceCharge
    }

    /// <summary>An item that drifts down the screen until the player flies over it, or the item magnet pulls it in.</summary>
    public class Pickup : MonoBehaviour
    {
        [SerializeField] PickupKind kind;
        [SerializeField] PickupConfig config;

        Action<Pickup> _release;
        Transform _magnet;
        float _x, _age;

        public PickupKind Kind => kind;

        public void Drop(Action<Pickup> release)
        {
            _release = release;
            _x = transform.position.x;
            _age = 0f;
            _magnet = null;
        }

        /// <summary>From now on the item glides to <paramref name="target"/>.</summary>
        public void Attract(Transform target) => _magnet = target;

        public void Despawn() => _release?.Invoke(this);

        void Update()
        {
            if (_magnet != null && _magnet.gameObject.activeInHierarchy)
            {
                transform.position =
                    Vector3.MoveTowards(transform.position, _magnet.position, config.magnetSpeed * Time.deltaTime);
                return;
            }
            _age += Time.deltaTime;
            Vector3 p = transform.position;
            p.y -= config.fallSpeed * Time.deltaTime;
            p.x = _x + Mathf.Sin(_age * config.swayFrequency * Mathf.PI * 2f) * config.swayAmplitude;
            transform.position = p;
            if (p.y < -config.despawnHeight) Despawn();
        }
    }
}
