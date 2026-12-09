using System.Collections.Generic;
using UnityEngine;

namespace Game
{
    /// <summary>
    /// The Lodestone: a magnetic field round it bends the ship's shots away. Shots aimed off-centre curve past it;
    /// only shots fired straight at its middle, or from close in, get through.
    /// </summary>
    public class MagnetField : MonoBehaviour
    {
        [SerializeField] MagnetConfig config;

        static readonly List<Collider2D> Found = new();
        ContactFilter2D _playerShots;

        public MagnetConfig Config => config;

        void Awake() => _playerShots = new ContactFilter2D
        {
            useLayerMask = true, layerMask = LayerMask.GetMask("PlayerShot"), useTriggers = true
        };

        void Update()
        {
            Vector2 centre = transform.position;
            Physics2D.OverlapCircle(centre, config.radius, _playerShots, Found);
            foreach (Collider2D c in Found)
            {
                if (!c.TryGetComponent(out Bullet bullet) || bullet.Hostile) continue;
                Vector2 velocity = bullet.Velocity, away = (Vector2)bullet.transform.position - centre;
                float speed = velocity.magnitude;
                if (speed < 0.01f || away.sqrMagnitude < 0.0001f) continue;
                // Stronger near the middle, nothing at the rim.
                float strength = config.push * (1f - away.magnitude / config.radius);
                Vector2 bent = velocity + away.normalized * (strength * Time.deltaTime);
                bullet.Steer(bent.normalized * speed);
            }
        }
    }
}
