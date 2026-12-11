using System;
using System.Collections.Generic;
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
        float _rangeLeft;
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

        /// <summary>Enemies it may still go through (player shots).</summary>
        public int PiercesLeft { get; private set; }

        // Enemies this shot has already struck: a boss made of many colliders is still one enemy.
        readonly HashSet<Enemy> _struck = new();

        /// <summary>True the first time this shot touches <paramref name="enemy"/>, false after.</summary>
        public bool FirstTouch(Enemy enemy) => _struck.Add(enemy);

        public void Launch(Vector2 velocity, float damage, Action<Bullet> release, bool critical = false)
        {
            PiercesLeft = 0;
            _rangeLeft = 0f;
            _struck.Clear();
            _velocity = velocity;
            Damage = damage;
            _release = release;
            Serial = ++_launches;
            if (critical == Critical) return;
            Critical = critical;
            if (criticalSprite != null && _renderer != null) _renderer.sprite = critical ? criticalSprite : _normalSprite;
        }

        /// <summary>
        /// After Launch: goes through <paramref name="pierces"/> enemies, and fades after <paramref name="range"/>
        /// units (0 = flies to the edge of the screen).
        /// </summary>
        public void Reach(int pierces, float range)
        {
            PiercesLeft = pierces;
            _rangeLeft = range;
        }

        /// <summary>
        /// It hit an enemy: true when it flies on through (a pierce used up), false when it is spent and gone.
        /// </summary>
        public bool HitAndContinue()
        {
            if (PiercesLeft > 0)
            {
                PiercesLeft--;
                return true;
            }
            Despawn();
            return false;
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
            Vector2 step = _velocity * Time.deltaTime;
            transform.position += (Vector3)step;
            if (_rangeLeft > 0f)
            {
                _rangeLeft -= step.magnitude;
                if (_rangeLeft <= 0f)
                {
                    Despawn();
                    return;
                }
            }
            Vector3 p = transform.position;
            if (Mathf.Abs(p.x) > despawnHalfWidth || Mathf.Abs(p.y) > despawnHalfHeight) Despawn();
        }
    }
}
