using UnityEngine;

namespace Game
{
    /// <summary>
    /// A marked spot where something is about to land (the Mortar's bomb): a ring with a disc that fills it as the
    /// moment comes. It stays where it was put while its enemy moves. The test bot reads it too, as a player would.
    /// </summary>
    public class DangerCircle : MonoBehaviour, IEnemyPart
    {
        [Tooltip("A ring and a disc, both one unit wide at scale 1.")]
        [SerializeField] Transform ring;
        [SerializeField] Transform fill;

        public bool Active => ring.gameObject.activeSelf;
        public Vector2 Centre { get; private set; }
        public float Radius { get; private set; }

        public void Arm(in EnemyContext context) => Hide();

        public void Show(Vector2 centre, float radius)
        {
            Centre = centre;
            Radius = radius;
            ring.gameObject.SetActive(true);
            fill.gameObject.SetActive(true);
            ring.localScale = Vector3.one * (radius * 2f);
            Fill(0f);
            Place();
        }

        /// <param name="progress">0 when marked, 1 when it lands.</param>
        public void Fill(float progress) => fill.localScale = Vector3.one * (Radius * 2f * Mathf.Clamp01(progress));

        public void Hide()
        {
            ring.gameObject.SetActive(false);
            fill.gameObject.SetActive(false);
        }

        // The enemy carries the pictures along; they are put back on their spot after it has moved.
        void LateUpdate()
        {
            if (Active) Place();
        }

        void Place()
        {
            ring.SetPositionAndRotation(Centre, Quaternion.identity);
            fill.SetPositionAndRotation(Centre, Quaternion.identity);
        }
    }
}
