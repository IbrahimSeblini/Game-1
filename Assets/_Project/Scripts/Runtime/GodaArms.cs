using System;
using UnityEngine;

namespace Game
{
    /// <summary>
    /// Goda Goda's arms: puts his hands and his drill into play with him, each on its arm, and finds a free one for
    /// an attack.
    /// </summary>
    public class GodaArms : MonoBehaviour, IEnemyPart, IBringsEnemies
    {
        [SerializeField] GodaArmsConfig config;
        [Tooltip("His body picture: it bobs and breathes, and the limbs rest on it so that they stay attached (owner).")]
        [SerializeField] Transform body;

        Enemy _self;
        GodaLimb[] _limbs = Array.Empty<GodaLimb>();

        public GodaArmsConfig Config => config;
        public GodaLimb[] Limbs => _limbs;
        public GodaLimb Drill { get; private set; }

        public Enemy[] Brought
        {
            get
            {
                var prefabs = new Enemy[config.limbs.Length];
                for (int i = 0; i < prefabs.Length; i++) prefabs[i] = config.limbs[i].prefab;
                return prefabs;
            }
        }

        void Awake() => _self = GetComponent<Enemy>();

        public void Arm(in EnemyContext context)
        {
            foreach (GodaLimb old in _limbs)
                if (old != null && old.gameObject.activeSelf) old.Enemy.Despawn();
            _limbs = new GodaLimb[config.limbs.Length];
            Drill = null;
            for (int i = 0; i < _limbs.Length; i++)
            {
                GodaArmsConfig.Limb limb = config.limbs[i];
                Enemy part = context.Spawner.Spawn(limb.prefab, (Vector2)transform.position + limb.home);
                _limbs[i] = part.GetComponent<GodaLimb>();
                _limbs[i].Attach(_self, body, limb.shoulder, limb.home, limb.restAngle);
                if (limb.drill) Drill = _limbs[i];
            }
        }

        /// <summary>The free hand (not the drill) nearest to a point, or null.</summary>
        public GodaLimb ReadyHand(Vector2 near)
        {
            GodaLimb best = null;
            float closest = float.MaxValue;
            foreach (GodaLimb limb in _limbs)
            {
                if (limb == Drill || !limb.Ready) continue;
                float d = (limb.Position - near).sqrMagnitude;
                if (d >= closest) continue;
                closest = d;
                best = limb;
            }
            return best;
        }

        /// <summary>A free hand on each side of his body.</summary>
        public bool ReadyPair(out GodaLimb left, out GodaLimb right)
        {
            left = right = null;
            foreach (GodaLimb limb in _limbs)
            {
                if (limb == Drill || !limb.Ready) continue;
                if (limb.HomeOffset.x < 0f) left ??= limb;
                else right ??= limb;
            }
            return left != null && right != null;
        }
    }
}
