using UnityEngine;

namespace Game
{
    /// <summary>A guard drone: held in place by its Orbiter, it flies in a straight line once let go.</summary>
    public class OrbitDrone : MonoBehaviour
    {
        Vector2 _velocity;

        void OnEnable() => _velocity = Vector2.zero;

        public void Scatter(Vector2 velocity) => _velocity = velocity;

        void Update() => transform.position += (Vector3)(_velocity * Time.deltaTime);
    }
}
