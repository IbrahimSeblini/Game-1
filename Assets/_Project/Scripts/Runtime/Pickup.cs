using System;
using UnityEngine;

namespace Game
{
    public enum PickupKind
    {
        Power,
        Wingmen
    }

    /// <summary>An item that drifts down the screen until the player flies over it.</summary>
    public class Pickup : MonoBehaviour
    {
        [SerializeField] PickupKind kind;
        [SerializeField] PickupConfig config;

        Action<Pickup> _release;
        float _x, _age;

        public PickupKind Kind => kind;

        public void Drop(Action<Pickup> release)
        {
            _release = release;
            _x = transform.position.x;
            _age = 0f;
        }

        public void Despawn() => _release?.Invoke(this);

        void Update()
        {
            _age += Time.deltaTime;
            Vector3 p = transform.position;
            p.y -= config.fallSpeed * Time.deltaTime;
            p.x = _x + Mathf.Sin(_age * config.swayFrequency * Mathf.PI * 2f) * config.swayAmplitude;
            transform.position = p;
            if (p.y < -config.despawnHeight) Despawn();
        }
    }
}
