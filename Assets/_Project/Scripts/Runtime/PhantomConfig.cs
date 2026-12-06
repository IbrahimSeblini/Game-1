using UnityEngine;

namespace Game
{
    [CreateAssetMenu(menuName = "Game/Phantom Config")]
    public class PhantomConfig : ScriptableObject
    {
        [Tooltip("Gone, with a glint where it will reappear.")]
        [Min(0)] public float hiddenTime = 0.9f;
        [Tooltip("Fading in and out; it cannot be hit then.")]
        [Min(0.05f)] public float fadeTime = 0.35f;
        [Tooltip("Fully there: the time to hit it.")]
        [Min(0)] public float solidTime = 2.2f;
        [Tooltip("Fires this long after becoming solid.")]
        [Min(0)] public float shotDelay = 0.7f;
        [Tooltip("How many times it appears before it flies off.")]
        [Min(1)] public int appearances = 4;
        [Tooltip("It reappears within this distance of the middle...")]
        [Min(0)] public float maxX = 5.5f;
        [Tooltip("...and between these heights.")]
        public Vector2 height = new(2.5f, 10f);
        [Min(0)] public float leaveSpeed = 8f;
        public Bullet shardPrefab;
        [Tooltip("Shards in the fan it fires at the ship.")]
        [Min(1)] public int shards = 5;
        [Range(0, 180)] public float spreadAngle = 56f;
        [Min(0)] public float shardSpeed = 4.6f;
        [Min(1)] public int shardDamage = 1;
    }
}
