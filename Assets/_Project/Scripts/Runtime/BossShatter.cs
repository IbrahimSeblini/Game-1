using UnityEngine;

namespace Game
{
    /// <summary>
    /// A felled boss breaks apart: its hull, outline and every part on it crack into pieces that shake while the blasts
    /// go off, then burst out (see <see cref="Shatter"/>). A part destroyed on its own while the boss fights on (a
    /// head) bursts at once. The level's bosses are cut when it loads, so nothing is cut mid-fight.
    /// </summary>
    public class BossShatter : MonoBehaviour
    {
        [SerializeField] EnemySpawner spawner;
        [SerializeField] LevelDirector director;
        [SerializeField] Shatter shatter;
        [Tooltip("Seconds a part destroyed on its own holds together before it bursts.")]
        [Min(0)] [SerializeField] float partHold = 0.25f;

        void OnEnable()
        {
            spawner.Killed += OnKilled;
            director.Loaded += Prepare;
        }

        void OnDisable()
        {
            spawner.Killed -= OnKilled;
            director.Loaded -= Prepare;
        }

        void Prepare()
        {
            foreach (LevelDefinition.Wave wave in director.Level.waves)
            {
                if (wave.enemy == null || !wave.enemy.TryGetComponent(out BossBrain boss)) continue;
                shatter.Prepare(wave.enemy.gameObject);
                foreach (BossConfig.Part part in boss.Config.parts)
                    if (part.enemy != null) shatter.Prepare(part.enemy.gameObject);
            }
        }

        void OnKilled(Vector3 position, Enemy enemy)
        {
            if (enemy.TryGetComponent(out BossBrain _))
            {
                shatter.Break(enemy.gameObject, position);
                return;
            }
            if (!enemy.TryGetComponent(out BossPart part)) return;
            // Its boss still flying: it falls off now. Its boss felled too (it goes down with it): with the boss.
            bool bossAlive = part.Boss != null && part.Boss.gameObject.activeInHierarchy &&
                             part.Boss.TryGetComponent(out Enemy boss) && !boss.Defeated;
            shatter.Break(enemy.gameObject, part.Boss != null ? part.Boss.position : position, bossAlive ? partHold : -1f);
        }
    }
}
