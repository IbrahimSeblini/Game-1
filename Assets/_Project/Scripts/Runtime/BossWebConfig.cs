using UnityEngine;

namespace Game
{
    /// <summary>The web strands a boss fans out towards the ship (Queen Mireth).</summary>
    [CreateAssetMenu(menuName = "Game/Boss Web Config")]
    public class BossWebConfig : ScriptableObject
    {
        [Tooltip("The strands: picture, how long they stay, how much they slow the ship.")]
        public WebConfig web;
        [Tooltip("How far each strand reaches from the boss.")]
        [Min(0)] public float length = 24f;
        [Tooltip("Strands made before the fight, so none are created during it.")]
        [Min(0)] public int prewarm = 24;
    }
}
