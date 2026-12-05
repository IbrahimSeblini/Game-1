using UnityEngine;

namespace Game
{
    /// <summary>A small ally craft that trails beside the ship and fires straight ahead. It can't be hit.</summary>
    public class Wingman : MonoBehaviour
    {
        [SerializeField] WingmanConfig config;
        [SerializeField] Pools pools;

        Transform _leader;
        Vector2 _offset;
        Pool<Bullet> _pool;
        float _cooldown;

        public float DamageScale { get; set; } = 1f;

        public void Join(Transform leader, Vector2 offset)
        {
            _leader = leader;
            _offset = offset;
            transform.position = leader.position;
            _cooldown = 1f / config.shotsPerSecond;
            gameObject.SetActive(true);
        }

        void Update()
        {
            if (Time.deltaTime <= 0f || _leader == null) return;
            Vector3 target = _leader.position + (Vector3)_offset;
            float follow = 1f - Mathf.Exp(-config.followSharpness * Time.deltaTime);
            transform.position = Vector3.Lerp(transform.position, target, follow);

            _cooldown -= Time.deltaTime;
            if (_cooldown > 0f) return;
            _cooldown = Mathf.Max(0f, _cooldown + 1f / config.shotsPerSecond);
            _pool ??= pools.For(config.bulletPrefab);
            Bullet bullet = _pool.Get(transform.position + Vector3.up * config.muzzleOffset);
            bullet.transform.rotation = Quaternion.identity;
            bullet.Launch(Vector2.up * config.bulletSpeed, config.damage * DamageScale, _pool.ReleaseAction);
        }
    }
}
