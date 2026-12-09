using System.Collections.Generic;
using UnityEngine;

namespace Game
{
    /// <summary>
    /// Plays a ground port's opening (charge, flare, a ring of light) where a launch leaves the planet, moving with the
    /// ground as it scrolls. Pictures only: nothing here can hit or be hit.
    /// </summary>
    public class PortOpenings : MonoBehaviour
    {
        struct Opening
        {
            public SpriteRenderer View;
            public Vector2 Drift;
            public float Age;
        }

        [SerializeField] DisplayConfig display;
        [SerializeField] Material material;

        readonly List<Opening> _open = new();
        readonly Stack<SpriteRenderer> _free = new();
        SurfacePortsConfig _config;

        /// <summary>Openings still playing.</summary>
        public int Playing => _open.Count;

        /// <summary>
        /// The port a launch towards <paramref name="x"/> rises from at <paramref name="time"/>, opened (unless it is
        /// already opening). False if the level has no port on screen.
        /// </summary>
        public bool TryOpen(LevelDefinition level, float time, float x, out SurfacePorts.Port port)
        {
            if (!SurfacePorts.TryFind(level, display.WorldHeight, time, x, out port)) return false;
            Use(level.ports);
            foreach (Opening open in _open)
                if (Vector2.Distance(open.View.transform.position, port.Position) < _config.sharedWithin) return true;

            SpriteRenderer view = _free.Count > 0 ? _free.Pop() : Create();
            view.transform.position = port.Position;
            float width = _config.opening.Length > 0 ? _config.opening[0].bounds.size.x : 1f;
            view.transform.localScale = Vector3.one * (port.Radius * 2f * _config.openingScale / width);
            view.sprite = _config.opening.Length > 0 ? _config.opening[0] : null;
            view.gameObject.SetActive(true);
            _open.Add(new Opening { View = view, Drift = port.Drift });
            return true;
        }

        public void Clear()
        {
            foreach (Opening open in _open) Retire(open.View);
            _open.Clear();
        }

        void Use(SurfacePortsConfig config)
        {
            if (_config == config) return;
            Clear();
            _config = config;
            while (_free.Count < config.prewarm) _free.Push(Create());
        }

        SpriteRenderer Create()
        {
            var view = new GameObject("PortOpening").AddComponent<SpriteRenderer>();
            view.transform.SetParent(transform, false);
            view.sharedMaterial = material;
            view.sortingOrder = _config.sortingOrder;
            view.gameObject.SetActive(false);
            return view;
        }

        void Retire(SpriteRenderer view)
        {
            view.gameObject.SetActive(false);
            _free.Push(view);
        }

        void Update()
        {
            if (_config == null) return;
            float dt = Time.deltaTime;
            for (int i = 0; i < _open.Count; i++)
            {
                Opening open = _open[i];
                open.Age += dt;
                int frame = Mathf.FloorToInt(open.Age / _config.frameTime);
                if (frame >= _config.opening.Length)
                {
                    Retire(open.View);
                    _open.RemoveAt(i--);
                    continue;
                }
                open.View.sprite = _config.opening[frame];
                open.View.transform.position += (Vector3)(open.Drift * dt);
                _open[i] = open;
            }
        }
    }
}
