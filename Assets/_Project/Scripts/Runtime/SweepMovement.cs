using UnityEngine;

namespace Game
{
    /// <summary>
    /// Enters from the side of the screen its wave position points to and crosses to the other side (Pincer, Sower).
    /// </summary>
    [RequireComponent(typeof(Enemy))]
    public class SweepMovement : MonoBehaviour
    {
        [SerializeField] SweepConfig config;

        float _direction, _baseY, _age;

        void OnEnable()
        {
            float side = transform.position.x < 0f ? -1f : 1f;
            _direction = -side;
            _baseY = Random.Range(config.height.x, config.height.y);
            _age = 0f;
            transform.position = new Vector3(side * config.entryX, _baseY, 0f);
        }

        void Update()
        {
            _age += Time.deltaTime;
            Vector3 p = transform.position;
            p.x += _direction * config.speed * Time.deltaTime;
            _baseY -= config.sink * Time.deltaTime;
            p.y = _baseY + Mathf.Sin(_age * config.bobFrequency) * config.bobAmplitude;
            transform.position = p;
        }
    }
}
