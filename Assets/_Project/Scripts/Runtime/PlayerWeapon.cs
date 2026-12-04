using UnityEngine;

namespace Game
{
    /// <summary>Fires upwards all the time.</summary>
    public class PlayerWeapon : MonoBehaviour
    {
        [SerializeField] WeaponConfig config;

        Pool<Bullet> _pool;
        float _cooldown;

        void Start() => _pool = new Pool<Bullet>(config.bulletPrefab, null, config.prewarm);

        void Update()
        {
            _cooldown -= Time.deltaTime;
            if (_cooldown > 0f) return;
            _cooldown = Mathf.Max(0f, _cooldown + 1f / config.shotsPerSecond);
            Bullet bullet = _pool.Get(transform.position + Vector3.up * config.muzzleOffset);
            bullet.Launch(Vector2.up * config.bulletSpeed, config.damage, _pool.Release);
        }
    }
}
