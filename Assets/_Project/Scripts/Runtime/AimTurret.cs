using UnityEngine;

namespace Game
{
    /// <summary>A turret that turns its guns (drawn pointing down) towards the ship, only so far and so fast.</summary>
    public class AimTurret : MonoBehaviour, IEnemyPart
    {
        [Tooltip("The picture that turns.")]
        [SerializeField] Transform turret;
        [Tooltip("Furthest it turns from straight down, in degrees.")]
        [SerializeField, Range(0f, 180f)] float maxAngle = 70f;
        [Tooltip("Degrees a second.")]
        [SerializeField, Min(0f)] float turnRate = 120f;

        Transform _target;

        public void Arm(in EnemyContext context)
        {
            _target = context.Target;
            turret.localRotation = Quaternion.identity;
        }

        void Update()
        {
            if (_target == null || !_target.gameObject.activeSelf) return;
            Vector2 to = _target.position - turret.position;
            float want = Mathf.Clamp(Vector2.SignedAngle(Vector2.down, to), -maxAngle, maxAngle);
            turret.rotation = Quaternion.RotateTowards(turret.rotation, Quaternion.Euler(0f, 0f, want),
                turnRate * Time.deltaTime);
        }
    }
}
