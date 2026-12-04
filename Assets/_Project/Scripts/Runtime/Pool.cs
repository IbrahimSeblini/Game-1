using System;
using System.Collections.Generic;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Game
{
    /// <summary>Instances made by all pools together, so a performance check can see pools growing mid-level.</summary>
    public static class PoolStats
    {
        public static int Instantiated;
    }

    /// <summary>Reuses instances of one prefab. Released instances are deactivated, never destroyed.</summary>
    public class Pool<T> where T : Component
    {
        readonly T _prefab;
        readonly Transform _parent;
        readonly Stack<T> _free = new();

        /// <summary>Cached so that launching an object does not allocate a delegate.</summary>
        public Action<T> ReleaseAction { get; }

        public int Created { get; private set; }

        public Pool(T prefab, Transform parent, int prewarm)
        {
            _prefab = prefab;
            _parent = parent;
            ReleaseAction = Release;
            Prewarm(prewarm);
        }

        public void Prewarm(int count)
        {
            while (_free.Count < count) _free.Push(Create());
        }

        T Create()
        {
            T item = Object.Instantiate(_prefab, _parent);
            item.gameObject.SetActive(false);
            Created++;
            PoolStats.Instantiated++;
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
