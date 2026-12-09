using System.Collections.Generic;
using UnityEngine;

namespace Game
{
    /// <summary>
    /// A wall of the labyrinth docks: two girder walls drifting down the screen with a gap between them where the wave
    /// put it. The walls hurt the ship and stop everyone's shots; fly through the gap. It cannot be destroyed (it has
    /// no body of its own: only its walls touch anything) and leaves at the bottom of the screen.
    /// </summary>
    public class DockWall : MonoBehaviour, IMarksDanger
    {
        [SerializeField] DockWallConfig config;

        /// <summary>Only the part of a wall on screen matters to the bot: this far either side of the middle.</summary>
        const float ScreenHalfWidth = 8f;
        /// <summary>The bot sees each wall as a row of spots this far apart.</summary>
        const float SpotStep = 0.7f;
        Enemy _enemy;

        public DockWallConfig Config => config;

        void Awake() => _enemy = GetComponent<Enemy>();

        public void AddDanger(List<DangerSpot> into)
        {
            Vector2 centre = transform.position;
            var velocity = new Vector2(0f, _enemy != null ? -_enemy.Config.fallSpeed : 0f);
            float gap = config.gapHalfWidth, outer = gap + config.wallLength;
            for (float x = gap + SpotStep * 0.5f; x <= outer; x += SpotStep)
                foreach (float side in Sides)
                {
                    float at = centre.x + side * x;
                    if (Mathf.Abs(at) > ScreenHalfWidth) continue;
                    into.Add(new DangerSpot
                    {
                        Position = new Vector2(at, centre.y), Velocity = velocity, Radius = config.halfThickness + SpotStep * 0.5f
                    });
                }
        }

        static readonly float[] Sides = { -1f, 1f };
    }
}
