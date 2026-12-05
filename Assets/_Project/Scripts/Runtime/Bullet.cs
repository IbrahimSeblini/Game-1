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

        public bool Hostile => hostile;
        public float Damage { get; private set; }
        public bool Critical { get; private set; }
        public Vector2 Velocity => _velocity;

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
            if (critical == Critical) return;
            Critical = critical;
            if (criticalSprite != null && _renderer != null) _renderer.sprite = critical ? criticalSprite : _normalSprite;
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
