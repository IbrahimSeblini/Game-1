using System;
using UnityEngine;

namespace Game
{
    [CreateAssetMenu(menuName = "Game/Goda Arms Config")]
    public class GodaArmsConfig : ScriptableObject
    {
        [Serializable]
        public struct Limb
        {
            public Enemy prefab;
            [Tooltip("Where its arm leaves the body, from the boss centre.")]
            public Vector2 shoulder;
            [Tooltip("Where the hand rests, from the boss centre.")]
            public Vector2 home;
            [Tooltip("The way it points at rest, in degrees (0: right, 90: up).")]
            public float restAngle;
            [Tooltip("His drill, not a hand.")]
            public bool drill;
        }

        public Limb[] limbs = Array.Empty<Limb>();
    }
}
