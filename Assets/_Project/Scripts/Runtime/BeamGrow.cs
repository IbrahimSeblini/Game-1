using UnityEngine;

namespace Game
{
    /// <summary>
    /// A beam shoots out of its emitter when it fires: it grows from nothing to its full length. Sits on the beam's
    /// root, which is at the emitter, with the beam picture and hit box hanging below it.
    /// </summary>
    public class BeamGrow : MonoBehaviour
    {
        [SerializeField, Min(0.01f)] float growTime = 0.12f;
        [Tooltip("Length share at the first frame (never zero, so the hit box keeps a size).")]
        [SerializeField, Range(0.001f, 1f)] float startShare = 0.02f;

        float _age;

        void OnEnable()
        {
            _age = 0f;
            Apply();
        }

        void Update()
        {
            if (_age >= growTime) return;
            _age += Time.deltaTime;
            Apply();
        }

        void Apply()
        {
            float share = Mathf.Lerp(startShare, 1f, Mathf.Clamp01(_age / growTime));
            transform.localScale = new Vector3(1f, share, 1f);
        }
    }
}
