using System;
using UnityEngine;

namespace Game
{
    public class Bullet : MonoBehaviour
    {
        [SerializeField] float despawnHalfWidth;
        [SerializeField] float despawnHalfHeight;
        [SerializeField] bool hostile;

        Vector2 _velocity;
        Action<Bullet> _release;

        public bool Hostile => hostile;
        public int Damage { get; private set; }
        public Vector2 Velocity => _velocity;

        public void Launch(Vector2 velocity, int damage, Action<Bullet> release)
        {
            _velocity = velocity;
            Damage = damage;
            _release = release;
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
