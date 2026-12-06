using System;
using UnityEngine;

namespace Game
{
    /// <summary>On a thrown disk: at the end of its flight it bursts into bomblets. A disk that hits the ship does not.</summary>
    [RequireComponent(typeof(Bullet))]
    public class DiskSplit : MonoBehaviour
    {
        Bullet _disk;
        DiskConfig _config;
        Pool<Bomblet> _bomblets;
        Action _fired;
        float _remaining;

        void Awake() => _disk = GetComponent<Bullet>();

        public void Arm(DiskConfig config, float flightTime, Pool<Bomblet> bomblets, Action fired)
        {
            _config = config;
            _bomblets = bomblets;
            _fired = fired;
            _remaining = flightTime;
        }

        void OnDisable() => _bomblets = null;

        void Update()
        {
            if (_bomblets == null) return;
            _remaining -= Time.deltaTime;
            if (_remaining <= 0f) Burst();
        }

        void Burst()
        {
            Vector2 at = transform.position;
            for (int i = 0; i < _config.bomblets; i++)
            {
                Vector2 spot = at + BulletPatterns.Ring(i, _config.bomblets, _config.turn) * _config.skidDistance;
                _bomblets.Get(spot).Launch(at, _config, _bomblets.ReleaseAction);
            }
            _fired?.Invoke();
            _bomblets = null;
            _disk.Despawn();
        }
    }
}
