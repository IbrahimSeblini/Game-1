using UnityEngine;

namespace Game
{
    /// <summary>Turns a fired bullet towards its target at a limited rate; flies straight on once the target is gone.</summary>
    [RequireComponent(typeof(Bullet))]
    public class SeekerMissile : MonoBehaviour
    {
        Bullet _bullet;
        Enemy _target;
        float _turnRate;

        public Enemy Target => _target;

        void Awake() => _bullet = GetComponent<Bullet>();

        void OnDisable() => _target = null;

        public void Chase(Enemy target, float turnRate)
        {
            _target = target;
            _turnRate = turnRate;
        }

        void Update()
        {
            if (_target == null || Time.deltaTime <= 0f) return;
            if (!_target.gameObject.activeInHierarchy)
            {
                _target = null;
                return;
            }
            Vector2 velocity = _bullet.Velocity;
            Vector2 toTarget = _target.transform.position - transform.position;
            float turn = Mathf.Clamp(Vector2.SignedAngle(velocity, toTarget), -_turnRate * Time.deltaTime,
                _turnRate * Time.deltaTime);
            _bullet.Steer(Quaternion.Euler(0f, 0f, turn) * velocity);
        }
    }
}
