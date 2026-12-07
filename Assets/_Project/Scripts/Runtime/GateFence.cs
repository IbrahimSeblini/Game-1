using UnityEngine;

namespace Game
{
    /// <summary>
    /// Two saucers with a laser fence between them, harmful to touch; destroying either one drops it. This sits on the
    /// left saucer and brings in the right one. Both fall at the same speed, so they stay level.
    /// </summary>
    public class GateFence : MonoBehaviour, IEnemyPart
    {
        [SerializeField] GateConfig config;
        [SerializeField] GameObject fence;
        [SerializeField] SpriteRenderer warning;

        EnemySpawner _spawner;
        Enemy _partner;
        float _warmUp;

        public GateConfig Config => config;
        public Enemy Partner => _partner;
        /// <summary>The fence burns (it has warmed up and both saucers stand).</summary>
        public bool FenceUp => fence.activeSelf;

        public void Arm(in EnemyContext context)
        {
            _spawner = context.Spawner;
            _partner = _spawner.Spawn(config.partner, (Vector2)transform.position + new Vector2(config.gap, 0f));
            _spawner.Removed += OnRemoved;
            _warmUp = config.warmUp;
            fence.SetActive(false);
            warning.enabled = true;
        }

        void Update()
        {
            if (_partner == null || _warmUp <= 0f) return;
            _warmUp -= Time.deltaTime;
            warning.enabled = _warmUp > 0f && Mathf.Sin(_warmUp * config.warnFlicker) > -0.3f;
            if (_warmUp <= 0f) fence.SetActive(true);
        }

        // The partner is pooled: it is let go the moment it leaves play.
        void OnRemoved(Enemy enemy)
        {
            if (enemy == _partner) Drop();
        }

        void Drop()
        {
            _partner = null;
            fence.SetActive(false);
            warning.enabled = false;
        }

        void OnDisable()
        {
            if (_spawner != null) _spawner.Removed -= OnRemoved;
            _spawner = null;
            Drop();
        }
    }
}
