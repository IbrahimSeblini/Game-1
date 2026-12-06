using UnityEngine;

namespace Game
{
    /// <summary>
    /// A marked lane in front of an enemy (below it, unless the enemy is turned): where its drill charge or beam is
    /// about to come, and for a beam enemy the beam itself. The test bot reads it too, as a player would.
    /// </summary>
    public class ColumnWarning : MonoBehaviour, IEnemyPart
    {
        [SerializeField] GameObject line;
        [Tooltip("The beam fired down the lane. Optional.")]
        [SerializeField] GameObject beam;
        [SerializeField] float halfWidth = 0.6f;
        [Tooltip("How far the lane reaches from the enemy.")]
        [SerializeField, Min(0)] float length = 30f;

        /// <summary>The warning line is showing.</summary>
        public bool Active => line.activeSelf;
        public bool Firing => beam != null && beam.activeSelf;
        public float HalfWidth => halfWidth;
        /// <summary>The way the lane runs from the enemy: its own down.</summary>
        public Vector2 Direction => -transform.up;

        // The angles (degrees from straight down, positive: right) the lane turns between during this attack.
        float _sweepLow, _sweepHigh;
        bool _sweeping;

        /// <summary>
        /// This attack turns the lane from one angle to another (degrees from straight down, positive: right); equal
        /// angles: it does not turn.
        /// </summary>
        public void PlanSweep(float from, float to)
        {
            _sweepLow = Mathf.Min(from, to);
            _sweepHigh = Mathf.Max(from, to);
            _sweeping = !Mathf.Approximately(from, to);
        }

        /// <summary>
        /// The point is anywhere the lane passes during this attack (the whole wedge of a sweep), or within
        /// <paramref name="margin"/> of it. Without a sweep, the same as <see cref="Contains"/>.
        /// </summary>
        public bool Covers(Vector2 point, float margin)
        {
            if (!_sweeping) return Contains(point, margin);
            Vector2 offset = point - (Vector2)transform.position;
            float distance = offset.magnitude;
            if (distance >= length) return false;
            float angle = Vector2.SignedAngle(Vector2.down, offset);
            float slack = distance > halfWidth + margin
                ? Mathf.Asin((halfWidth + margin) / distance) * Mathf.Rad2Deg
                : 90f;
            return angle >= _sweepLow - slack && angle <= _sweepHigh + slack;
        }

        /// <summary>The point is in the lane, or within <paramref name="margin"/> of its sides.</summary>
        public bool Contains(Vector2 point, float margin)
        {
            Vector2 offset = point - (Vector2)transform.position, along = Direction;
            float forward = Vector2.Dot(offset, along);
            float aside = Mathf.Abs(offset.x * along.y - offset.y * along.x);
            return forward > 0f && forward < length && aside < halfWidth + margin;
        }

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
            PlanSweep(0f, 0f);
            Show(false);
            Fire(false);
        }
    }
}
