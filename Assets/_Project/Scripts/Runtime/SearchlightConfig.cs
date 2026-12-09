using UnityEngine;

namespace Game
{
    [CreateAssetMenu(menuName = "Game/Searchlight Config")]
    public class SearchlightConfig : ScriptableObject
    {
        [Tooltip("Half the width of the light, in degrees.")]
        [Range(1, 45)] public float halfAngle = 12f;
        [Tooltip("How far the light reaches, in units.")]
        [Min(1)] public float length = 18f;
        [Tooltip("It sweeps this many degrees either side of straight down.")]
        [Range(0, 80)] public float sweep = 45f;
        [Tooltip("Seconds for one sweep there and back.")]
        [Min(0.5f)] public float sweepPeriod = 4.5f;
        [Tooltip("Seconds the light must stay on the ship before the alarm goes off.")]
        [Min(0.05f)] public float catchTime = 0.5f;
        [Tooltip("Seconds between the alarm and the shots: every enemy turns its guns on the ship.")]
        [Min(0)] public float alarmDelay = 0.35f;
        [Tooltip("Seconds the light stays off after an alarm.")]
        [Min(0)] public float cooldown = 3.5f;
        [Tooltip("The most enemies that fire at one alarm (the nearest ones).")]
        [Min(1)] public int maxShooters = 10;
        public Bullet alarmBullet;
        [Min(0)] public float alarmBulletSpeed = 5.5f;
        [Min(1)] public int alarmBulletDamage = 1;
    }
}
