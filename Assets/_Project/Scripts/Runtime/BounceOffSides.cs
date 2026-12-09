using UnityEngine;

namespace Game
{
    /// <summary>
    /// The Ricochet's shot: bounces off the sides of the screen a few times, so it comes back at the ship from an
    /// angle.
    /// </summary>
    [RequireComponent(typeof(Bullet))]
    public class BounceOffSides : MonoBehaviour
    {
        [SerializeField] BounceConfig config;

        Bullet _bullet;
        int _serial, _bounces;

        public BounceConfig Config => config;
        /// <summary>Bounces since this shot was fired.</summary>
        public int Bounces => _bullet.Serial == _serial ? _bounces : 0;

        void Awake() => _bullet = GetComponent<Bullet>();

        void Update()
        {
            // A new launch (the pool reuses the shot): count again from nothing.
            if (_bullet.Serial != _serial)
            {
                _serial = _bullet.Serial;
                _bounces = 0;
            }
            if (_bounces >= config.maxBounces) return;
            float x = transform.position.x;
            Vector2 v = _bullet.Velocity;
            if (Mathf.Abs(x) < config.halfWidth || Mathf.Sign(v.x) != Mathf.Sign(x) || v.x == 0f) return;
            _bullet.Steer(new Vector2(-v.x, v.y));
            _bounces++;
        }
    }
}
