using UnityEngine;

namespace Game
{
    /// <summary>Spins web strands from a boss out towards the ship; touching one slows the ship (Queen Mireth).</summary>
    [RequireComponent(typeof(BossBrain))]
    public class BossWebs : MonoBehaviour, IEnemyPart
    {
        [SerializeField] BossWebConfig config;

        Pool<WebStrand> _strands;
        ShipSlow _ship;

        public BossWebConfig Config => config;

        public void Arm(in EnemyContext context)
        {
            _strands = context.Pools.For(config.web.strandPrefab);
            _ship = context.Target != null ? context.Target.GetComponent<ShipSlow>() : null;
        }

        /// <summary><paramref name="count"/> strands fanned <paramref name="spread"/> degrees around <paramref name="aim"/>.</summary>
        public void Spin(Vector2 from, Vector2 aim, int count, float spread)
        {
            if (_strands == null) return;
            for (int i = 0; i < count; i++)
            {
                WebStrand strand = _strands.Get(from);
                strand.Spin(from, config.web, _ship, _strands.ReleaseAction);
                strand.Pull(from + BulletPatterns.Fan(aim, i, count, spread) * config.length);
                strand.CutLoose();
            }
        }
    }
}
