using System;
using System.Collections.Generic;
using UnityEngine;

namespace Game
{
    /// <summary>
    /// The Ruby Prism's crystals: they circle the ship and catch the enemy shots they touch, storing them as shards
    /// for the Burst special.
    /// </summary>
    public class CrystalOrbit : MonoBehaviour
    {
        [SerializeField] CrystalOrbitConfig config;
        [Tooltip("The crystals, children of the ship.")]
        [SerializeField] Transform[] crystals;
        [SerializeField] LayerMask enemyShots;

        readonly List<Collider2D> _found = new();
        float _angle;

        public CrystalOrbitConfig Config => config;
        public int Stored { get; private set; }
        public Transform[] Crystals => crystals;

        /// <summary>The number stored changed.</summary>
        public event Action<int> StoredChanged;

        void OnDisable() => Stored = 0;

        void Update()
        {
            float dt = Time.deltaTime;
            if (dt <= 0f) return;
            _angle += config.orbitSpeed * dt;
            var filter = new ContactFilter2D { useLayerMask = true, useTriggers = true, layerMask = enemyShots };
            for (int i = 0; i < crystals.Length; i++)
            {
                float a = (_angle + i * 360f / crystals.Length) * Mathf.Deg2Rad;
                Transform crystal = crystals[i];
                crystal.localPosition = new Vector3(Mathf.Cos(a), Mathf.Sin(a), 0f) * config.orbitRadius;
                crystal.Rotate(0f, 0f, config.spin * dt);
                Physics2D.OverlapCircle(crystal.position, config.catchRadius, filter, _found);
                foreach (Collider2D found in _found)
                    if (found.TryGetComponent(out Bullet shot) && shot.gameObject.activeSelf) Catch(shot);
            }
        }

        void Catch(Bullet shot)
        {
            shot.Despawn();
            if (Stored >= config.maxStored) return;
            Stored++;
            StoredChanged?.Invoke(Stored);
        }

        /// <summary>Gives every stored shard (the Burst), leaving none.</summary>
        public int Take()
        {
            int taken = Stored;
            Stored = 0;
            StoredChanged?.Invoke(0);
            return taken;
        }
    }
}
