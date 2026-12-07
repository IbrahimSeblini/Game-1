using UnityEngine;

namespace Game
{
    /// <summary>Falls at the enemy's fall speed while circling round a falling centre.</summary>
    [RequireComponent(typeof(Enemy))]
    public class CorkscrewMovement : MonoBehaviour
    {
        [SerializeField] CorkscrewConfig config;

        Enemy _enemy;
        Vector2 _centre;
        float _angle, _turn;

        void Awake() => _enemy = GetComponent<Enemy>();

        void OnEnable()
        {
            // Starts on the outer side of its circle, where it spawned: turning clockwise on the left half of the
            // screen and the other way on the right, so that the two halves mirror each other.
            float side = transform.position.x > 0f ? -1f : 1f;
            _centre = (Vector2)transform.position + new Vector2(config.radius * side, 0f);
            _angle = side > 0f ? Mathf.PI : 0f;
            _turn = -side * config.turns * 2f * Mathf.PI;
        }

        void Update()
        {
            _centre.y -= _enemy.Config.fallSpeed * Time.deltaTime;
            _angle += _turn * Time.deltaTime;
            transform.position = _centre + new Vector2(Mathf.Cos(_angle), Mathf.Sin(_angle) * config.squash) * config.radius;
        }
    }
}
