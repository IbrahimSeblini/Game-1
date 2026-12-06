using UnityEngine;

namespace Game
{
    /// <summary>
    /// One link of a snake: follows the shared path from its start, facing the way it goes. Links sent one after
    /// another make a train.
    /// </summary>
    [RequireComponent(typeof(Enemy))]
    public class SnakeMovement : MonoBehaviour, IEnemyPart
    {
        const float LookAhead = 0.2f;

        [SerializeField] SnakePathConfig path;

        Enemy _enemy;
        float _travelled, _mirror = 1f;

        public SnakePathConfig Path => path;

        void Awake() => _enemy = GetComponent<Enemy>();

        // In Arm, not OnEnable: the spawner sets the rotation after enabling an enemy.
        public void Arm(in EnemyContext context)
        {
            // A wave on the right half mirrors the path.
            _mirror = transform.position.x > 0f ? -1f : 1f;
            _travelled = 0f;
            Place();
        }

        void OnDisable() => transform.rotation = Quaternion.identity;

        void Update()
        {
            _travelled += path.speed * Time.deltaTime;
            if (_travelled >= path.Length)
            {
                _enemy.Despawn();
                return;
            }
            Place();
        }

        Vector2 Point(float distance)
        {
            Vector2 p = path.At(distance);
            p.x *= _mirror;
            return p;
        }

        void Place()
        {
            Vector2 at = Point(_travelled), ahead = Point(_travelled + LookAhead) - at;
            transform.position = at;
            // Its front is its local down.
            if (ahead.sqrMagnitude > 1e-6f)
                transform.rotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(ahead.y, ahead.x) * Mathf.Rad2Deg + 90f);
        }
    }
}
