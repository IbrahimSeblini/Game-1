using UnityEngine;

namespace Game
{
    /// <summary>
    /// The Herald: while it lives, its horn makes every enemy near it fire faster. A golden ring pulses out from its
    /// bell to the edge of its reach, and the circle it covers glows faintly. Shoot it first.
    /// </summary>
    [RequireComponent(typeof(Enemy))]
    public class HeraldHorn : MonoBehaviour, IEnemyPart
    {
        [SerializeField] HeraldConfig config;
        [Tooltip("The pulse ring, scaled from nothing to the reach.")]
        [SerializeField] Transform pulse;
        [SerializeField] SpriteRenderer pulsePicture;
        [Tooltip("The faint circle showing its reach.")]
        [SerializeField] Transform reach;

        EnemySpawner _spawner;
        float _clock;
        Color _pulseColor;

        public HeraldConfig Config => config;

        void Awake() => _pulseColor = pulsePicture.color;

        public void Arm(in EnemyContext context)
        {
            _spawner = context.Spawner;
            _clock = 0f;
            SetSize(reach, reach.GetComponent<SpriteRenderer>().sprite, config.radius);
        }

        void Update()
        {
            if (_spawner == null) return;
            Vector2 centre = transform.position;
            float range = config.radius * config.radius;
            foreach (Enemy enemy in _spawner.Alive)
            {
                if (enemy.gameObject == gameObject || enemy.Defeated) continue;
                if (((Vector2)enemy.transform.position - centre).sqrMagnitude > range) continue;
                if (enemy.TryGetComponent(out EnemyShooter shooter)) shooter.Hasten(config.haste);
            }

            _clock += Time.deltaTime;
            float t = Mathf.Repeat(_clock, config.pulseInterval) / config.pulseTime;
            pulse.gameObject.SetActive(t < 1f);
            if (t >= 1f) return;
            SetSize(pulse, pulsePicture.sprite, config.radius * t);
            Color c = _pulseColor;
            c.a *= 1f - t;
            pulsePicture.color = c;
        }

        /// <summary>Scales a ring picture so that its edge is <paramref name="radius"/> units from the Herald.</summary>
        void SetSize(Transform ring, Sprite picture, float radius)
        {
            float across = Mathf.Max(0.01f, picture.bounds.size.x);
            ring.localScale = Vector3.one * (radius * 2f / across / Mathf.Max(0.01f, transform.lossyScale.x));
        }
    }
}
