using UnityEngine;

namespace Game
{
    [CreateAssetMenu(menuName = "Game/Goda Pierce Config")]
    public class GodaPierceConfig : ScriptableObject
    {
        [Min(0)] public float lockTime = 0.3f;
        [Min(0)] public float pullBack = 1f;
        [Min(0.1f)] public float rushSpeed = 24f;
        [Min(0)] public float reach = 26f;
        [Tooltip("It stops where it reaches the edge of the play area.")]
        public Vector2 bounds = new(7.5f, 13.5f);
        [Tooltip("Stuck at the end of its rush before it flies back.")]
        [Min(0)] public float stuckTime = 0.35f;
        [Min(0.1f)] public float returnSpeed = 11f;
        [Tooltip("It flies back free on a curve that swings out this far, as a share of the distance (owner).")]
        [Min(0)] public float returnBend = 0.45f;
        [Tooltip("Longest wait for the drill to be back (or regrown) before a second rush.")]
        [Min(0)] public float waitForDrill = 3f;
    }
}
