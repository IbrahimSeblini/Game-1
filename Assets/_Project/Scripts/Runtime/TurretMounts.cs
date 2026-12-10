using UnityEngine;

namespace Game
{
    /// <summary>
    /// The Dreadnought: its turret pods are machines of their own, riding on its hull and firing; shoot them off one
    /// by one (a burnt socket is left), and the hull, armoured until then, can be hurt. Destroy the hull and any pods
    /// left go with it.
    /// </summary>
    [RequireComponent(typeof(Enemy))]
    public class TurretMounts : MonoBehaviour, IEnemyPart, IBringsEnemies
    {
        [SerializeField] TurretMountConfig config;
        [Tooltip("A burnt socket at each mount, shown once its pod is shot off.")]
        [SerializeField] GameObject[] sockets;
        [Tooltip("The hull's middle, under the pods: it takes hits only once every pod is gone, so shots aimed at a pod are not stopped by the armour behind it.")]
        [SerializeField] Collider2D[] spine;

        Enemy _enemy;
        Enemy[] _pods;
        EnemySpawner _spawner;

        public TurretMountConfig Config => config;
        public Enemy[] Brought => new[] { config.pod };

        public int Pods
        {
            get
            {
                int n = 0;
                if (_pods != null)
                    foreach (Enemy pod in _pods)
                        if (pod != null) n++;
                return n;
            }
        }

        void Awake()
        {
            _enemy = GetComponent<Enemy>();
            _enemy.Destroyed += DestroyPods;
        }

        public void Arm(in EnemyContext context)
        {
            _spawner = context.Spawner;
            _pods ??= new Enemy[config.mounts.Length];
            for (int i = 0; i < _pods.Length; i++)
            {
                _pods[i] = _spawner.Spawn(config.pod, At(i));
                if (i < sockets.Length) sockets[i].SetActive(false);
            }
            _spawner.Removed += OnRemoved;
        }

        Vector2 At(int i) => (Vector2)transform.position + config.mounts[i];

        void Update()
        {
            if (_pods == null) return;
            bool any = false;
            for (int i = 0; i < _pods.Length; i++)
            {
                if (_pods[i] == null) continue;
                _pods[i].transform.position = At(i);
                any = true;
            }
            if (any && config.armouredWhilePods) _enemy.Shield();
            foreach (Collider2D part in spine) part.enabled = !any;
        }

        // Pods are pooled: one that leaves play is let go at once, so a reused one is never taken for a pod.
        void OnRemoved(Enemy enemy)
        {
            for (int i = 0; i < _pods.Length; i++)
            {
                if (_pods[i] != enemy) continue;
                _pods[i] = null;
                if (i < sockets.Length && gameObject.activeSelf) sockets[i].SetActive(true);
            }
        }

        void DestroyPods()
        {
            for (int i = 0; i < _pods.Length; i++)
            {
                Enemy pod = _pods[i];
                if (pod == null) continue;
                _pods[i] = null;
                pod.TakeDamage(pod.HitPoints + 1f, pod.transform.position, pierce: true);
            }
        }

        void OnDisable()
        {
            if (_spawner == null) return;
            _spawner.Removed -= OnRemoved;
            _spawner = null;
            // Gone off screen with pods left: they go too.
            for (int i = 0; i < _pods.Length; i++)
            {
                Enemy pod = _pods[i];
                _pods[i] = null;
                if (pod != null) pod.Despawn();
            }
        }
    }
}
