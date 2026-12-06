using UnityEngine;

namespace Game
{
    /// <summary>Turns a picture at a steady rate (the Spinner's crystal).</summary>
    public class Spin : MonoBehaviour
    {
        [SerializeField] float degreesPerSecond = 120f;

        void OnEnable() => transform.localRotation = Quaternion.identity;

        void Update() => transform.Rotate(0f, 0f, degreesPerSecond * Time.deltaTime);
    }
}
