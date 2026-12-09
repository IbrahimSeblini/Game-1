using UnityEngine;

namespace Game
{
    [CreateAssetMenu(menuName = "Game/Stasis Config")]
    public class StasisConfig : ScriptableObject
    {
        [Min(0)] public float firstDelay = 1.4f;
        [Tooltip("Seconds its crystal glows before a volley.")]
        [Min(0.1f)] public float warnTime = 0.5f;
        [Tooltip("Shots in a volley, spread in a fan towards the ship.")]
        [Min(1)] public int count = 7;
        [Tooltip("Width of the fan, in degrees.")]
        [Min(0)] public float spreadAngle = 100f;
        [Tooltip("Units a second the shots fly out (times the level's bullet speed).")]
        [Min(0.1f)] public float speed = 5f;
        [Tooltip("Seconds the shots fly out before they stop dead.")]
        [Min(0.05f)] public float travelTime = 0.55f;
        [Tooltip("Seconds the shots hang still (the crystal glowing) before they all turn on the ship.")]
        [Min(0.05f)] public float holdTime = 0.8f;
        [Tooltip("Units a second the shots fly at the ship once they move again (times the level's bullet speed).")]
        [Min(0.1f)] public float aimedSpeed = 5.5f;
        [Tooltip("Seconds between volleys (divided by the level's fire rate).")]
        [Min(0)] public float pause = 3.2f;
        [Min(1)] public int damage = 1;
        public Bullet bullet;
    }
}
