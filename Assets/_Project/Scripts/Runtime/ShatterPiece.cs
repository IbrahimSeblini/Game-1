using UnityEngine;

namespace Game
{
    /// <summary>One flying piece of a broken picture: its bit of the picture, of its outline, and the fire behind it.</summary>
    public class ShatterPiece : MonoBehaviour
    {
        [SerializeField] SpriteRenderer body;
        [SerializeField] SpriteRenderer outline;
        [SerializeField] SpriteRenderer heat;

        public SpriteRenderer Body => body;
        public SpriteRenderer Outline => outline;
        public SpriteRenderer Heat => heat;
    }
}
