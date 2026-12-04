using System.Collections.Generic;
using UnityEngine;

namespace Game
{
    /// <summary>Reuses instances of one prefab. Released instances are deactivated, never destroyed.</summary>
    public class Pool<T> where T : Component
    {
        readonly T _prefab;
        readonly Transform _parent;
        readonly Stack<T> _free = new();

        public Pool(T prefab, Transform parent, int prewarm)
        {
            _prefab = prefab;
            _parent = parent;
            for (int i = 0; i < prewarm; i++) _free.Push(Create());
        }

        T Create()
        {
            T item = Object.Instantiate(_prefab, _parent);
            item.gameObject.SetActive(false);
            return item;
        }

        public T Get(Vector3 position)
        {
            T item = _free.Count > 0 ? _free.Pop() : Create();
            item.transform.position = position;
            item.gameObject.SetActive(true);
            return item;
        }

        public void Release(T item)
        {
            // An inactive item is already in the pool (e.g. two hits in one physics step).
            if (!item.gameObject.activeSelf) return;
            item.gameObject.SetActive(false);
            _free.Push(item);
        }
    }
}
