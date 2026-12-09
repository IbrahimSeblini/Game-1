using UnityEngine;

namespace Game
{
    [CreateAssetMenu(menuName = "Game/Whip Config")]
    public class WhipConfig : ScriptableObject
    {
        [Min(0)] public float firstDelay = 1f;
        [Tooltip("The lines along which the whips will lash flicker this long first.")]
        [Min(0)] public float warnTime = 0.8f;
        [Tooltip("Seconds to lash out to full reach.")]
        [Min(0.01f)] public float outTime = 0.15f;
        [Tooltip("Seconds held out at full reach.")]
        [Min(0)] public float holdTime = 0.45f;
        [Min(0.01f)] public float backTime = 0.25f;
        [Tooltip("Seconds between lashes (divided by the level's fire rate).")]
        [Min(0)] public float pause = 2.2f;
        [Tooltip("How far each whip reaches from the enemy's side, in units.")]
        [Min(0.1f)] public float reach = 4.5f;
        [Tooltip("Thickness that hurts, in units.")]
        [Min(0.05f)] public float width = 0.35f;
        [Min(1)] public int damage = 1;
    }
}
