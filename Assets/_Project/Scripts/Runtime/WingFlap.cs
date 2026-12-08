using UnityEngine;

namespace Game
{
    /// <summary>
    /// Beats a pair of wings: each turns about its root (its own transform) and shortens a little at the top of the
    /// beat; the right wing mirrors the left. Wings belong to the body picture, so they bob and fall with it.
    /// </summary>
    public class WingFlap : MonoBehaviour
    {
        [SerializeField] WingFlapConfig config;
        [Tooltip("The left wing's root; the picture is its child.")]
        [SerializeField] Transform left;
        [SerializeField] Transform right;

        Quaternion _leftRest, _rightRest;
        float _age;

        void Awake()
        {
            _leftRest = left.localRotation;
            _rightRest = right.localRotation;
        }

        void Update()
        {
            _age += Time.deltaTime;
            float beat = Mathf.Sin(_age * config.beatsPerSecond * 2f * Mathf.PI);
            float turn = beat * config.angle;
            // Up the beat (towards the body) is positive for the left wing, negative for the mirrored right one.
            left.localRotation = _leftRest * Quaternion.Euler(0f, 0f, -turn);
            right.localRotation = _rightRest * Quaternion.Euler(0f, 0f, turn);
            float length = 1f - config.squash * Mathf.Max(0f, beat);
            left.localScale = right.localScale = new Vector3(1f, length, 1f);
        }
    }
}
