using UnityEngine;

namespace Game
{
    [CreateAssetMenu(menuName = "Game/Gust Config")]
    public class GustConfig : ScriptableObject
    {
        [Min(0)] public float firstDelay = 1.2f;
        [Tooltip("Seconds the lane shows faintly (its turbine spinning up) before the gust blows.")]
        [Min(0.1f)] public float warnTime = 1f;
        [Tooltip("Seconds the gust blows.")]
        [Min(0.1f)] public float blowTime = 2.2f;
        [Tooltip("Seconds between gusts (divided by the level's fire rate).")]
        [Min(0)] public float pause = 3f;
        [Tooltip("Half the lane's height, in units: the gust blows across the whole screen at the Gale's height.")]
        [Min(0.2f)] public float halfHeight = 1.3f;
        [Tooltip("Units a second the gust pushes the ship away from the Gale while it is in the lane.")]
        [Min(0)] public float pushSpeed = 4.5f;
        [Tooltip("Half the lane's length, in units (it is centred on the screen).")]
        [Min(1f)] public float halfLength = 8f;
    }
}
