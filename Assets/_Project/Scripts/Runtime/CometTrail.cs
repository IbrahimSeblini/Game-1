using System.Collections.Generic;
using UnityEngine;

namespace Game
{
    /// <summary>
    /// The Comet: dives at the ship like a Diver and leaves a trail of burning patches along its dive that hurt for a
    /// moment. Do not cross the trail while it burns.
    /// </summary>
    [RequireComponent(typeof(DiverMovement))]
    public class CometTrail : MonoBehaviour, IEnemyPart, IMarksDanger
    {
        [SerializeField] CometConfig config;

        readonly List<Ember> _lit = new();
        DiverMovement _diver;
        Pool<Ember> _pool;
        Vector2 _last;
        bool _wasDiving;

        public CometConfig Config => config;
        /// <summary>Patches it has lit that still burn.</summary>
        public int Burning
        {
            get
            {
                Prune();
                return _lit.Count;
            }
        }

        void Awake() => _diver = GetComponent<DiverMovement>();

        public void Arm(in EnemyContext context)
        {
            _pool = context.Pools.For(config.ember);
            _lit.Clear();
            _wasDiving = false;
        }

        void Update()
        {
            if (_pool == null) return;
            bool diving = _diver.Diving;
            Vector2 at = transform.position;
            if (diving && !_wasDiving) _last = at;
            _wasDiving = diving;
            if (!diving) return;
            // Only on screen: patches off the edge would never be seen.
            if (Mathf.Abs(at.x) > config.onScreen.x || Mathf.Abs(at.y) > config.onScreen.y) return;
            while ((at - _last).sqrMagnitude >= config.gap * config.gap)
            {
                _last = Vector2.MoveTowards(_last, at, config.gap);
                Ember ember = _pool.Get(_last);
                ember.Light(config.life, _pool.ReleaseAction);
                _lit.Add(ember);
            }
            Prune();
        }

        void Prune()
        {
            for (int i = _lit.Count - 1; i >= 0; i--)
                if (!_lit[i].gameObject.activeSelf || !_lit[i].Burning) _lit.RemoveAt(i);
        }

        /// <summary>The patches still burning.</summary>
        public void AddDanger(List<DangerSpot> into)
        {
            foreach (Ember ember in _lit)
                if (ember.gameObject.activeSelf && ember.Burning)
                    into.Add(new DangerSpot { Position = ember.transform.position, Radius = config.radius });
        }
    }
}
