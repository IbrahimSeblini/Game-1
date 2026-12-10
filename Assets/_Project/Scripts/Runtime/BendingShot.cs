using UnityEngine;

namespace Game
{
    /// <summary>A broadside shot of the Emperor's bands: fired out sideways, it bends down as it flies.</summary>
    [RequireComponent(typeof(Bullet))]
    public class BendingShot : MonoBehaviour
    {
        [SerializeField] ShotMotionConfig config;

        Bullet _bullet;

        public ShotMotionConfig Config => config;

        void Awake() => _bullet = GetComponent<Bullet>();

        void Update()
        {
            Vector2 v = _bullet.Velocity;
            if (v.y <= -config.maxFall) return;
            v.y = Mathf.Max(-config.maxFall, v.y - config.gravity * Time.deltaTime);
            _bullet.Steer(v);
        }
    }
}
