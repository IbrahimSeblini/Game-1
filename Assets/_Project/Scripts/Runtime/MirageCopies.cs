using UnityEngine;

namespace Game
{
    /// <summary>
    /// The Mirage flies with two ghost copies of itself, side by side; which of the three is real changes every time.
    /// The copies fire with it, but shots pass through them, and they have no shadow: only the real one casts one. They
    /// vanish when it is destroyed.
    /// </summary>
    [RequireComponent(typeof(Enemy), typeof(EnemyShooter))]
    public class MirageCopies : MonoBehaviour, IEnemyPart
    {
        [SerializeField] MirageConfig config;
        [Tooltip("The copies (children): picture and outline, no collider.")]
        [SerializeField] Transform[] copies = System.Array.Empty<Transform>();
        [SerializeField] SpriteRenderer[] copyPictures = System.Array.Empty<SpriteRenderer>();
        [Tooltip("Each copy's shot warning, lit together with the real one's.")]
        [SerializeField] GameObject[] copyWarnings = System.Array.Empty<GameObject>();
        [SerializeField] GameObject warning;

        Enemy _enemy;
        EnemyShooter _shooter;
        Transform _target;
        Pool<Bullet> _bullets;
        LevelDefinition.Difficulty _difficulty;
        float _seed;

        public MirageConfig Config => config;
        public Transform[] Copies => copies;

        void Awake()
        {
            _enemy = GetComponent<Enemy>();
            _shooter = GetComponent<EnemyShooter>();
        }

        void OnEnable() => _shooter.Fired += FireCopies;

        void OnDisable() => _shooter.Fired -= FireCopies;

        public void Arm(in EnemyContext context)
        {
            _target = context.Target;
            _bullets = context.Pools.For(_enemy.Config.bulletPrefab);
            _difficulty = context.Difficulty;
            _seed = Random.value * 100f;
            // Three places in a row; the real one takes one at random and the copies the other two. The row stays
            // centred where the wave put it.
            int real = Random.Range(0, copies.Length + 1);
            float centre = (copies.Length) / 2f;
            transform.position += Vector3.right * ((real - centre) * config.spacing);
            for (int slot = 0, copy = 0; slot <= copies.Length; slot++)
            {
                if (slot == real) continue;
                copies[copy++].localPosition = new Vector3((slot - real) * config.spacing, 0f, 0f);
            }
        }

        void LateUpdate()
        {
            bool warned = warning.activeSelf;
            float t = Time.time * config.flickerSpeed;
            for (int i = 0; i < copies.Length; i++)
            {
                if (copyWarnings[i].activeSelf != warned) copyWarnings[i].SetActive(warned);
                float n = Mathf.PerlinNoise(t, _seed + i * 5.1f);
                Color c = copyPictures[i].color;
                c.a = config.copyAlpha * (1f - config.flicker * n);
                copyPictures[i].color = c;
            }
        }

        /// <summary>The same volley as the real one, from each copy.</summary>
        void FireCopies()
        {
            if (_target == null || !_target.gameObject.activeSelf) return;
            EnemyConfig shot = _enemy.Config;
            float speed = shot.bulletSpeed * _difficulty.bulletSpeed;
            foreach (Transform copy in copies)
            {
                Vector2 from = copy.position;
                if (from.y <= _target.position.y) continue;
                Vector2 aim = ((Vector2)_target.position - from).normalized;
                for (int i = 0; i < shot.bulletCount; i++)
                    _bullets.Get(from).Launch(BulletPatterns.Fan(aim, i, shot.bulletCount, shot.spreadAngle) * speed,
                        shot.bulletDamage, _bullets.ReleaseAction);
            }
        }
    }
}
