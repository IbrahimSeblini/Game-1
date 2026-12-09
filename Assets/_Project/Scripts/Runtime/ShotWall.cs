using System.Collections.Generic;
using UnityEngine;

namespace Game
{
    /// <summary>
    /// Solid steel that stops shots (dock walls, a crane's arm, a barge). It sits on the enemy layer with a body of its
    /// own, so the player's shots that fly into it stop there instead of hitting the enemy; it can also stop the
    /// enemies' shots inside it, which makes it cover for both sides.
    /// </summary>
    [RequireComponent(typeof(BoxCollider2D))]
    public class ShotWall : MonoBehaviour
    {
        [SerializeField] bool stopsEnemyShots;

        static readonly List<Collider2D> Found = new();
        BoxCollider2D _box;
        ContactFilter2D _enemyShots;

        public bool StopsEnemyShots => stopsEnemyShots;

        void Awake()
        {
            _box = GetComponent<BoxCollider2D>();
            _enemyShots = new ContactFilter2D
            {
                useLayerMask = true, layerMask = LayerMask.GetMask("EnemyShot"), useTriggers = true
            };
        }

        void OnTriggerEnter2D(Collider2D other)
        {
            if (other.TryGetComponent(out Bullet bullet) && !bullet.Hostile && bullet.gameObject.activeSelf)
                bullet.Despawn();
        }

        void Update()
        {
            if (!stopsEnemyShots) return;
            Vector2 size = Vector2.Scale(_box.size, transform.lossyScale);
            Vector2 centre = transform.TransformPoint(_box.offset);
            Physics2D.OverlapBox(centre, new Vector2(Mathf.Abs(size.x), Mathf.Abs(size.y)),
                transform.eulerAngles.z, _enemyShots, Found);
            foreach (Collider2D c in Found)
                if (c.TryGetComponent(out Bullet bullet) && bullet.Hostile && bullet.gameObject.activeSelf)
                    bullet.Despawn();
        }
    }
}
