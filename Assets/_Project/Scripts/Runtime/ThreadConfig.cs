using UnityEngine;

namespace Game
{
    /// <summary>A Widowling: drops on a thread to a spot above the ship, hangs there, then climbs back up.</summary>
    [CreateAssetMenu(menuName = "Game/Thread Config")]
    public class ThreadConfig : ScriptableObject
    {
        [Tooltip("The thread hangs from this height (above the top of the screen).")]
        public float anchorHeight = 16f;
        [Tooltip("It comes down over the ship: the wave's x is added to the ship's x, kept this far inside the sides.")]
        [Min(0)] public float maxX = 6.3f;
        [Tooltip("How low it drops.")]
        public Vector2 stopHeight = new(3.5f, 7.5f);
        [Min(0.1f)] public float dropSpeed = 9f;
        [Min(0)] public float hangTime = 3.4f;
        [Min(0.1f)] public float climbSpeed = 7f;
    }
}
