using UnityEngine;

namespace Game
{
    /// <summary>
    /// A marked column below an enemy: where its drill charge or beam is about to come, and for a beam enemy the beam
    /// itself. The test bot reads it too, as a player would.
    /// </summary>
    public class ColumnWarning : MonoBehaviour, IEnemyPart
    {
        [SerializeField] GameObject line;
        [Tooltip("The beam fired down the column. Optional.")]
        [SerializeField] GameObject beam;
        [SerializeField] float halfWidth = 0.6f;

        /// <summary>The warning line is showing.</summary>
        public bool Active => line.activeSelf;
        public bool Firing => beam != null && beam.activeSelf;
        public float HalfWidth => halfWidth;
        public float X => transform.position.x;
        public float Top => transform.position.y;

        public void Show(bool show)
        {
            if (line.activeSelf != show) line.SetActive(show);
        }

        public void Fire(bool fire)
        {
            if (beam != null && beam.activeSelf != fire) beam.SetActive(fire);
        }

        public void Arm(in EnemyContext context)
        {
            Show(false);
            Fire(false);
        }
    }
}
