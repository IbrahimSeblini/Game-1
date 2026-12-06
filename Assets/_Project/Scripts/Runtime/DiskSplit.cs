using System;
using UnityEngine;

namespace Game
{
    /// <summary>On a thrown disk: at the end of its flight it bursts into pieces that fly off. A disk that hits the ship does not.</summary>
    [RequireComponent(typeof(Bullet))]
    public class DiskSplit : MonoBehaviour
    {
        Bullet _disk;
        DiskConfig _config;
        Pool<Bullet> _pieces;
        Action _fired;
        float _remaining, _speedScale;

        void Awake() => _disk = GetComponent<Bullet>();

        public void Arm(DiskConfig config, float flightTime, Pool<Bullet> pieces, float speedScale, Action fired)
        {
            _config = config;
            _pieces = pieces;
            _speedScale = speedScale;
            _fired = fired;
            _remaining = flightTime;
        }

        void OnDisable() => _pieces = null;

        void Update()
        {
            if (_pieces == null) return;
            _remaining -= Time.deltaTime;
            if (_remaining <= 0f) Burst();
        }

        void Burst()
        {
            Vector2 at = transform.position;
            float speed = _config.pieceSpeed * _speedScale;
            for (int i = 0; i < _config.pieces; i++)
                _pieces.Get(at).Launch(BulletPatterns.Ring(i, _config.pieces, _config.turn) * speed, _config.pieceDamage,
                    _pieces.ReleaseAction);
            _fired?.Invoke();
            _pieces = null;
            _disk.Despawn();
        }
    }
}
