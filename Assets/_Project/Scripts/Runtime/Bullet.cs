using System;
using UnityEngine;

namespace Game
{
    public class Bullet : MonoBehaviour
    {
        [SerializeField] float despawnHalfWidth;
        [SerializeField] float despawnHalfHeight;
        [SerializeField] bool hostile;
        [Tooltip("Drawn instead for a critical shot (player bullets). Optional.")]
        [SerializeField] Sprite criticalSprite;

        Vector2 _velocity;
        Action<Bullet> _release;
        SpriteRenderer _renderer;
        Sprite _normalSprite;

        static int _launches;

        public bool Hostile => hostile;
        public float Damage { get; private set; }
        public bool Critical { get; private set; }
        public Vector2 Velocity => _velocity;
        /// <summary>
        /// Different for every launch: whoever keeps hold of a fired bullet (a Stasis volley) can tell that it is
        /// still the same shot and not the pool's reuse of it.
        /// </summary>
        public int Serial { get; private set; }

        void Awake()
        {
            _renderer = GetComponent<SpriteRenderer>();
            if (_renderer != null) _normalSprite = _renderer.sprite;
        }

        public void Launch(Vector2 velocity, float damage, Action<Bullet> release, bool critical = false)
        {
            _velocity = velocity;
            Damage = damage;
            _release = release;
            Serial = ++_launches;
            if (critical == Critical) return;
            Critical = critical;
            if (criticalSprite != null && _renderer != null) _renderer.sprite = critical ? criticalSprite : _normalSprite;
        }

        /// <summary>Bends its flight (a Lodestone's field): new velocity, picture turned to match.</summary>
        public void Steer(Vector2 velocity)
        {
            _velocity = velocity;
            transform.rotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(velocity.y, velocity.x) * Mathf.Rad2Deg - 90f);
        }

        public void Despawn() => _release?.Invoke(this);

        void Update()
        {
            transform.position += (Vector3)(_velocity * Time.deltaTime);
            Vector3 p = transform.position;
            if (Mathf.Abs(p.x) > despawnHalfWidth || Mathf.Abs(p.y) > despawnHalfHeight) Despawn();
        }
    }
}
