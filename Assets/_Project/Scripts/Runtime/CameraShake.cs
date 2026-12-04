using UnityEngine;

namespace Game
{
    /// <summary>Short shake on big events. Strength is in world units.</summary>
    public class CameraShake : MonoBehaviour
    {
        [SerializeField] float decay = 6f;
        [SerializeField] float maxStrength = 0.35f;

        Vector3 _rest;
        float _strength;

        /// <summary>Switch for the future "screen shake" setting.</summary>
        public static bool Enabled = true;

        void Awake() => _rest = transform.localPosition;

        public void Shake(float strength)
        {
            if (Enabled) _strength = Mathf.Min(maxStrength, Mathf.Max(_strength, strength));
        }

        void LateUpdate()
        {
            if (_strength <= 0.001f)
            {
                transform.localPosition = _rest;
                return;
            }
            transform.localPosition = _rest + (Vector3)(Random.insideUnitCircle * _strength);
            _strength *= Mathf.Exp(-decay * Time.unscaledDeltaTime);
        }
    }
}
