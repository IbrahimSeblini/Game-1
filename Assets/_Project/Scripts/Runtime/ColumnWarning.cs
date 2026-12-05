using UnityEngine;

namespace Game
{
    /// <summary>
    /// A marked column below an enemy: where its drill charge or beam is about to come. The test bot reads it too,
    /// as a player would.
    /// </summary>
    public class ColumnWarning : MonoBehaviour
    {
        [SerializeField] GameObject line;
        [SerializeField] float halfWidth = 0.6f;

        public bool Active => line.activeSelf;
        public float HalfWidth => halfWidth;
        public float X => transform.position.x;
        public float Top => transform.position.y;

        public void Show(bool show)
        {
            if (line.activeSelf != show) line.SetActive(show);
        }
    }
}
