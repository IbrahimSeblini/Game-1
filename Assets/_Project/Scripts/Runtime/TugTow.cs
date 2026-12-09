using System.Collections.Generic;
using UnityEngine;

namespace Game
{
    /// <summary>
    /// The Tug flies down the screen towing a steel barge behind it (above it) on a cable. The barge (a child with a
    /// shot wall and a hazard) cannot be destroyed: it stops both sides' shots, so it is cover as well as an obstacle.
    /// This part only tells the bot where the barge is; the builder places it.
    /// </summary>
    public class TugTow : MonoBehaviour, IMarksDanger
    {
        [SerializeField] TowConfig config;
        [SerializeField] Transform barge;

        /// <summary>The bot sees the barge as a row of spots this far apart.</summary>
        const float SpotStep = 0.6f;
        Enemy _enemy;

        public TowConfig Config => config;
        public Transform Barge => barge;

        void Awake() => _enemy = GetComponent<Enemy>();

        public void AddDanger(List<DangerSpot> into)
        {
            Vector2 centre = barge.position;
            var velocity = new Vector2(0f, _enemy != null ? -_enemy.Config.fallSpeed : 0f);
            for (float y = -config.halfSize.x; y <= config.halfSize.x; y += SpotStep)
                into.Add(new DangerSpot
                {
                    Position = centre + new Vector2(0f, y), Velocity = velocity, Radius = config.halfSize.y
                });
        }
    }
}
