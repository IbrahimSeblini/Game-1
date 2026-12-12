using System;
using System.Collections.Generic;
using UnityEngine;

namespace Game
{
    /// <summary>Creates enemies from pools and tracks the living ones.</summary>
    public class EnemySpawner : MonoBehaviour
    {
        [SerializeField] SpawnConfig config;
        [SerializeField] Transform target;
        [SerializeField] Pools pools;

        readonly List<Enemy> _alive = new();
        readonly Dictionary<Enemy, Pool<Enemy>> _owners = new();
        Action<Enemy> _release;
        Action<Enemy> _kill;
        Action _shotFired;
        Action<Vector3> _hit;

        LevelDefinition.Difficulty _difficulty = LevelDefinition.Difficulty.Normal;

        public IReadOnlyList<Enemy> Alive => _alive;
        public SpawnConfig Config => config;

        /// <summary>The current level's difficulty, applied to every enemy spawned from now on.</summary>
        public LevelDefinition.Difficulty Difficulty
        {
            get => _difficulty;
            set
            {
                // An unset value (0) means no change from the base values.
                _difficulty.health = value.health > 0f ? value.health : 1f;
                _difficulty.bulletSpeed = value.bulletSpeed > 0f ? value.bulletSpeed : 1f;
                _difficulty.fireRate = value.fireRate > 0f ? value.fireRate : 1f;
            }
        }

        public event Action<Vector3, Enemy> Killed;
        public event Action ShotFired;
        public event Action<Vector3> Hit;
        /// <summary>An enemy left play, destroyed or not (Killed comes first when it was destroyed).</summary>
        public event Action<Enemy> Removed;

        void Awake()
        {
            _release = Release;
            _kill = enemy => Killed?.Invoke(enemy.transform.position, enemy);
            _shotFired = () => ShotFired?.Invoke();
            _hit = position => Hit?.Invoke(position);
        }

        /// <summary>Creates instances up front so that none are created mid-fight.</summary>
        public void Prewarm(Enemy prefab, int count)
        {
            if (prefab.TryGetComponent(out SwarmDive swarm)) count = Mathf.Max(count, swarm.Config.prewarm);
            pools.For(prefab).Prewarm(count);
            if (prefab.Config.bulletPrefab != null)
                pools.For(prefab.Config.bulletPrefab).Prewarm(config.bulletPrewarm);
            if (prefab.TryGetComponent(out SplitOnDeath split)) Prewarm(split.Config.piece, count * split.Config.count);
            if (prefab.TryGetComponent(out MineLayer layer)) Prewarm(layer.Config.mine, count * 3);
            if (prefab.TryGetComponent(out PylonPair pair)) Prewarm(pair.Config.partner, count);
            if (prefab.TryGetComponent(out GateFence gate)) Prewarm(gate.Config.partner, count);
            if (prefab.TryGetComponent(out OrbitGuard orbit)) Prewarm(orbit.Config.drone, count * orbit.Config.drones);
            if (prefab.TryGetComponent(out WebSpinner web)) pools.For(web.Config.strandPrefab).Prewarm(count);
            if (prefab.TryGetComponent(out CometTrail comet)) pools.For(comet.Config.ember).Prewarm(comet.Config.prewarm);
            if (prefab.TryGetComponent(out Necromancy necro)) Prewarm(necro.Config.ghost, count * necro.Config.maxGhosts);
            if (prefab.TryGetComponent(out Launcher launcher)) Prewarm(launcher.Config.launched, count * launcher.Config.maxAlive);
            if (prefab.TryGetComponent(out DiskThrower thrower))
                pools.For(thrower.Config.piecePrefab).Prewarm(count * thrower.Config.pieces * 3);
            foreach (IBringsEnemies part in prefab.GetComponents<IBringsEnemies>())
                foreach (Enemy brought in part.Brought)
                    if (brought != null) Prewarm(brought, count * 2);
            foreach (IFiresBullets part in prefab.GetComponents<IFiresBullets>())
                if (part.BulletPrefab != null) pools.For(part.BulletPrefab).Prewarm(config.bulletPrewarm);
            if (prefab.TryGetComponent(out BossWebs webs))
                pools.For(webs.Config.web.strandPrefab).Prewarm(webs.Config.prewarm);
            if (!prefab.TryGetComponent(out BossBrain boss)) return;
            pools.For(boss.Config.bulletPrefab).Prewarm(boss.Config.bulletPrewarm);
            foreach (BossConfig.Part part in boss.Config.parts) Prewarm(part.enemy, 1);
            foreach (BossConfig.Phase phase in boss.Config.phases)
                foreach (BossConfig.Attack attack in phase.attacks)
                {
                    // Enough of what it launches for one whole attack (one from each muzzle a volley).
                    int muzzles = attack.muzzles != null ? Mathf.Max(1, attack.muzzles.Length) : 1;
                    if (attack.summon != null) Prewarm(attack.summon, Mathf.Max(count, attack.volleys * muzzles));
                    if (attack.bullet != null) pools.For(attack.bullet).Prewarm(boss.Config.bulletPrewarm);
                }
        }

        /// <param name="toughness">Extra hit point multiplier for this enemy (the level's non-boss toughness).</param>
        public Enemy Spawn(Enemy prefab, Vector2 position, float toughness = 1f)
        {
            Pool<Enemy> pool = pools.For(prefab);
            Enemy enemy = pool.Get(position);
            _owners[enemy] = pool;
            enemy.transform.rotation = Quaternion.identity;
            enemy.Spawn(_release, _kill, _hit, _difficulty.health * toughness);
            if (prefab.Config.bulletPrefab != null && enemy.TryGetComponent(out EnemyShooter shooter))
                shooter.Arm(target, pools.For(prefab.Config.bulletPrefab), _shotFired, _difficulty);
            if (enemy.TryGetComponent(out DiverMovement diver)) diver.Arm(target);
            if (enemy.TryGetComponent(out BossBrain boss)) boss.Arm(target, pools, this, _shotFired, _difficulty);
            var context = new EnemyContext
            {
                Target = target, Spawner = this, Pools = pools, ShotFired = _shotFired, Difficulty = _difficulty
            };
            foreach (IEnemyPart part in enemy.Parts) part.Arm(context);
            _alive.Add(enemy);
            return enemy;
        }

        void Update()
        {
            for (int i = _alive.Count - 1; i >= 0; i--)
            {
                Vector3 p = _alive[i].transform.position;
                if (p.y < -config.despawnHeight || Mathf.Abs(p.x) > config.despawnHalfWidth) _alive[i].Despawn();
            }
        }

        void Release(Enemy enemy)
        {
            if (!_alive.Remove(enemy)) return;
            _owners[enemy].Release(enemy);
            Removed?.Invoke(enemy);
        }
    }
}
