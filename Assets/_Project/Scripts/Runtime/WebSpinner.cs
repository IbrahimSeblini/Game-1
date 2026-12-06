using UnityEngine;

namespace Game
{
    /// <summary>The Weaver spins a strand of web behind it as it crosses the screen.</summary>
    [RequireComponent(typeof(Enemy))]
    public class WebSpinner : MonoBehaviour, IEnemyPart
    {
        [SerializeField] WebConfig config;

        WebStrand _strand;

        public WebConfig Config => config;
        public WebStrand Strand => _strand;

        public void Arm(in EnemyContext context)
        {
            Pool<WebStrand> pool = context.Pools.For(config.strandPrefab);
            ShipSlow ship = context.Target != null ? context.Target.GetComponent<ShipSlow>() : null;
            _strand = pool.Get(transform.position);
            _strand.Spin(transform.position, config, ship, pool.ReleaseAction);
        }

        void LateUpdate()
        {
            if (_strand != null) _strand.Pull(transform.position);
        }

        // Destroyed or gone off the side: the strand stays behind.
        void OnDisable()
        {
            if (_strand == null) return;
            _strand.CutLoose();
            _strand = null;
        }
    }
}
