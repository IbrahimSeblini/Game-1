using UnityEngine;

namespace Game
{
    /// <summary>A Hurler's shell: it leaves slowly, then speeds up along its line, so it looks easier than it is.</summary>
    [RequireComponent(typeof(Bullet))]
    public class AcceleratingShot : MonoBehaviour
    {
        [SerializeField] ShotMotionConfig config;

        Bullet _bullet;
        int _serial = -1;
        float _top;

        public ShotMotionConfig Config => config;

        void Awake() => _bullet = GetComponent<Bullet>();

        void Update()
        {
            // A new launch (pooled shots are reused): its top speed comes from its launch speed.
            if (_bullet.Serial != _serial)
            {
                _serial = _bullet.Serial;
                _top = _bullet.Velocity.magnitude * config.maxFactor;
            }
            Vector2 v = _bullet.Velocity;
            float speed = v.magnitude;
            if (speed <= 0.0001f || speed >= _top) return;
            _bullet.Steer(v * Mathf.Min(_top / speed, Mathf.Exp(config.growth * Time.deltaTime)));
        }
    }
}
