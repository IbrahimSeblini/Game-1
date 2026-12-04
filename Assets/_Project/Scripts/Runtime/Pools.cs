using System.Collections.Generic;
using UnityEngine;

namespace Game
{
    /// <summary>One shared pool per prefab for the whole level.</summary>
    public class Pools : MonoBehaviour
    {
        readonly Dictionary<Component, object> _pools = new();

        public Pool<T> For<T>(T prefab) where T : Component
        {
            if (_pools.TryGetValue(prefab, out object existing)) return (Pool<T>)existing;
            var pool = new Pool<T>(prefab, transform, 0);
            _pools.Add(prefab, pool);
            return pool;
        }
    }
}
