using UnityEngine;

namespace Game
{
    /// <summary>A Serpent's shot: it weaves from side to side across its line, so a stream of them slithers.</summary>
    [RequireComponent(typeof(Bullet))]
    public class WavyShot : MonoBehaviour
    {
        [SerializeField] ShotMotionConfig config;

        Bullet _bullet;
        int _serial = -1;
        Vector2 _line;
        float _age;

        public ShotMotionConfig Config => config;

        void Awake() => _bullet = GetComponent<Bullet>();

        void Update()
        {
            if (_bullet.Serial != _serial)
            {
                _serial = _bullet.Serial;
                _line = _bullet.Velocity;
                _age = 0f;
            }
            else _age += Time.deltaTime;
            if (_line.sqrMagnitude < 0.0001f) return;
            Vector2 side = new Vector2(-_line.y, _line.x).normalized;
            float w = config.frequency * Mathf.PI * 2f;
            // The derivative of amplitude * sin(w t): it swings about its line and never drifts off it.
            _bullet.Steer(_line + side * (config.amplitude * w * Mathf.Cos(w * _age)));
        }
    }
}
