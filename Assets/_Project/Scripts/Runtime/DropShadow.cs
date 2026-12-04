using UnityEngine;

namespace Game
{
    /// <summary>A dark copy of the picture on the ground below, so flying objects sit in the world.</summary>
    [DefaultExecutionOrder(100)]
    public class DropShadow : MonoBehaviour
    {
        [SerializeField] SpriteRenderer source;
        [SerializeField] SpriteRenderer shadow;
        [Tooltip("World offset: light comes from the top left.")]
        [SerializeField] Vector2 offset = new(0.55f, -0.8f);
        [Tooltip("Smaller than the ship, since the ground is further from the viewer.")]
        [SerializeField] float scale = 0.8f;

        void LateUpdate()
        {
            if (shadow.sprite != source.sprite) shadow.sprite = source.sprite;
            Transform s = shadow.transform, src = source.transform;
            s.SetPositionAndRotation(transform.position + (Vector3)offset, src.rotation);
            s.localScale = src.localScale * scale;
        }
    }
}
