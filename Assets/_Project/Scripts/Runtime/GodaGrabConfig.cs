using UnityEngine;

namespace Game
{
    [CreateAssetMenu(menuName = "Game/Goda Grab Config")]
    public class GodaGrabConfig : ScriptableObject
    {
        [Tooltip("At the end of the warning the aim holds still this long, so the ship can leave the lane.")]
        [Min(0)] public float lockTime = 0.35f;
        [Tooltip("How far the hand draws back while it winds up.")]
        [Min(0)] public float pullBack = 0.8f;
        [Min(0.1f)] public float shootSpeed = 20f;
        [Min(0)] public float reach = 24f;
        [Tooltip("A hand that catches nothing stops where it reaches the edge of the play area (it would be cleared off screen).")]
        public Vector2 bounds = new(7.5f, 13.5f);
        [Min(0)] public float catchRadius = 0.7f;
        [Tooltip("Health a caught ship loses (owner: 1).")]
        [Min(1)] public int damage = 1;
        [Tooltip("The squeeze: held, shaking, lifted a little.")]
        [Min(0)] public float squeezeTime = 0.6f;
        [Min(0)] public float shake = 0.08f;
        [Min(0)] public float lift = 0.6f;
        [Tooltip("Then thrown towards the bottom, still out of control (owner: a short throw).")]
        [Min(0)] public float throwDistance = 4.5f;
        [Min(0.05f)] public float throwTime = 0.5f;
        [Tooltip("Speed of the hand on its way back.")]
        [Min(0.1f)] public float reelSpeed = 12f;
        [Tooltip("Seconds between hands when several grab at once.")]
        [Min(0)] public float stagger = 0.6f;
    }
}
