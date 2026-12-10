using UnityEngine;

namespace Game
{
    /// <summary>The Dreadnought's turret pods: separate machines on its hull, each its own target.</summary>
    [CreateAssetMenu(menuName = "Game/Turret Mount Config")]
    public class TurretMountConfig : ScriptableObject
    {
        public Enemy pod;
        [Tooltip("Where each pod sits, from the hull's middle, in units.")]
        public Vector2[] mounts = { new(0f, 0.9f), new(0f, 0f), new(0f, -0.9f) };
        [Tooltip("The hull takes no harm while any pod is left.")]
        public bool armouredWhilePods = true;
    }
}
