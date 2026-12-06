using UnityEngine;

namespace Game
{
    /// <summary>
    /// A silk thread from this point up past the top of the screen (a hanging spider). The thread picture runs along its
    /// own x and is turned a quarter, as the Widowling's.
    /// </summary>
    public class HangingThread : MonoBehaviour
    {
        [SerializeField] SpriteRenderer thread;
        [Tooltip("World height the thread is tied to, above the top of the screen.")]
        [SerializeField] float top = 16f;

        void LateUpdate()
        {
            Vector3 p = transform.position;
            float length = Mathf.Max(0f, top - p.y);
            thread.size = new Vector2(Mathf.Max(0.01f, length), thread.size.y);
            thread.transform.position = new Vector3(p.x, p.y + length / 2f, p.z);
        }
    }
}
