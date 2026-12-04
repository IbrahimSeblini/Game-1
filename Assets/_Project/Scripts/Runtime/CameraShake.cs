using UnityEngine;

namespace Game
{
    /// <summary>Short shake on big events. Strength is in world units.</summary>
    public class CameraShake : MonoBehaviour
    {
        [SerializeField] float decay = 6f;
        [SerializeField] float maxStrength = 0.35f;

        // Its own random numbers: how many frames a shake lasts depends on the frame rate, and that must not change
        // the game's random stream (raider stop heights...), so a level plays the same at 60 or 144 Hz.
        readonly System.Random _jitter = new();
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
            transform.localPosition = _rest + (Vector3)(Jitter() * _strength);
            _strength *= Mathf.Exp(-decay * Time.unscaledDeltaTime);
        }

        /// <summary>A random point in the unit circle.</summary>
        Vector2 Jitter()
        {
            float angle = (float)(_jitter.NextDouble() * Mathf.PI * 2.0), radius = Mathf.Sqrt((float)_jitter.NextDouble());
            return new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * radius;
        }
    }
}
