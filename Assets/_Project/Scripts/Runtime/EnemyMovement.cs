using UnityEngine;

namespace Game
{
    [RequireComponent(typeof(Enemy))]
    public class EnemyMovement : MonoBehaviour
    {
        Enemy _enemy;
        float _age;
        float _originX;

        void Awake() => _enemy = GetComponent<Enemy>();

        void OnEnable()
        {
            _age = 0f;
            _originX = transform.position.x;
        }

        void Update()
        {
            EnemyConfig config = _enemy.Config;
            _age += Time.deltaTime;
            Vector3 p = transform.position;
            p.x = _originX + Mathf.Sin(_age * config.swayFrequency) * config.swayAmplitude;
            p.y -= config.fallSpeed * Time.deltaTime;
            transform.position = p;
        }
    }
}
