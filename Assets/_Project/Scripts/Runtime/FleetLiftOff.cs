using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Game
{
    /// <summary>
    /// When King Vega falls (the last fight only), the last of his Guard lift off Planet Vega and flee: each rises out
    /// of a ground port as it opens, tiny and far below, grows as it climbs, turns and speeds off over the top of the
    /// screen. Pictures only: they can't be hit and can't hurt. All ships are made when the scene starts.
    /// </summary>
    public class FleetLiftOff : MonoBehaviour
    {
        struct View
        {
            public Transform Root;
            public SpriteRenderer Body, Glow;
        }

        struct Flight
        {
            public View View;
            public Vector2 Position, Drift, Heading;
            public float Age, Speed;
        }

        [SerializeField] FleetLiftOffConfig config;
        [SerializeField] EnemySpawner spawner;
        [SerializeField] LevelDirector director;
        [Tooltip("The planet's ports, opened under each ship as it leaves. Optional.")]
        [SerializeField] PortOpenings ports;
        [SerializeField] Material material;

        readonly List<Flight> _flights = new();
        readonly Stack<View> _free = new();
        bool _started;

        public FleetLiftOffConfig Config => config;
        /// <summary>Ships on screen.</summary>
        public int InFlight => _flights.Count;
        /// <summary>The lift-off has begun (the final boss fell).</summary>
        public bool Started => _started;

        void Awake()
        {
            for (int i = 0; i < config.count; i++) _free.Push(Create());
        }

        void OnEnable()
        {
            spawner.Killed += OnKilled;
            director.Loaded += Clear;
        }

        void OnDisable()
        {
            spawner.Killed -= OnKilled;
            director.Loaded -= Clear;
        }

        void OnKilled(Vector3 position, Enemy enemy)
        {
            if (_started || !director.IsFinale || !enemy.TryGetComponent(out BossBrain _)) return;
            _started = true;
            StartCoroutine(Launches());
        }

        IEnumerator Launches()
        {
            yield return new WaitForSeconds(config.delay);
            float gap = config.count > 1 ? config.launchTime / (config.count - 1) : 0f;
            for (int i = 0; i < config.count; i++)
            {
                // Spread evenly across the screen in a jumbled order (golden-ratio steps), not bunched.
                float across = (i * 0.618034f + Random.Range(-0.05f, 0.05f)) % 1f;
                Launch(Mathf.Lerp(-config.halfWidth, config.halfWidth, (across + 1f) % 1f));
                yield return new WaitForSeconds(gap * Random.Range(0.6f, 1.4f));
            }
        }

        void Launch(float x)
        {
            Vector2 from = new(x, config.fallbackY), drift = Vector2.zero;
            if (ports != null && ports.TryOpen(director.Level, director.Elapsed, x, out SurfacePorts.Port port))
            {
                from = port.Position;
                drift = port.Drift;
            }
            View view = _free.Count > 0 ? _free.Pop() : Create();
            view.Body.sprite = config.ships.Length > 0 ? config.ships[Random.Range(0, config.ships.Length)] : null;
            float lean = Random.Range(-config.maxLean, config.maxLean);
            // Turned round: the ships are drawn facing down, at the hero.
            view.Root.rotation = Quaternion.Euler(0f, 0f, 180f + lean);
            if (view.Body.sprite != null)
                view.Glow.transform.localPosition = new Vector3(0f, view.Body.sprite.bounds.extents.y * 0.85f, 0f);
            var flight = new Flight
            {
                View = view, Position = from, Drift = drift, Heading = Quaternion.Euler(0f, 0f, lean) * Vector2.up
            };
            Place(flight);
            view.Root.gameObject.SetActive(true);
            _flights.Add(flight);
        }

        void Update()
        {
            float dt = Time.deltaTime;
            for (int i = 0; i < _flights.Count; i++)
            {
                Flight f = _flights[i];
                f.Age += dt;
                float climb = Mathf.Clamp01(f.Age / config.riseTime);
                // Carried along with the ground while low down, less and less as it climbs.
                f.Position += f.Drift * ((1f - climb) * dt);
                if (climb >= config.leaveFrom)
                {
                    f.Speed += config.acceleration * dt;
                    f.Position += f.Heading * (f.Speed * dt);
                }
                if (f.Position.y > config.exitY)
                {
                    Retire(f.View);
                    _flights.RemoveAt(i--);
                    continue;
                }
                Place(f);
                _flights[i] = f;
            }
        }

        void Place(in Flight f)
        {
            float climb = Mathf.Clamp01(f.Age / config.riseTime);
            f.View.Root.position = f.Position;
            f.View.Root.localScale = Vector3.one * Mathf.Lerp(config.startScale, config.flyScale,
                Mathf.Pow(climb, config.growth));
            f.View.Body.color = Color.Lerp(config.farTint, Color.white, climb);
            // A bright spark while it is tiny, so that the eye finds it; it settles into an engine glow.
            f.View.Glow.color = new Color(1f, 1f, 1f, Mathf.Lerp(1f, 0.7f, climb));
            f.View.Glow.transform.localScale = Vector3.one * Mathf.Lerp(config.glowScale.x, config.glowScale.y, climb);
        }

        public void Clear()
        {
            StopAllCoroutines();
            _started = false;
            foreach (Flight f in _flights) Retire(f.View);
            _flights.Clear();
        }

        View Create()
        {
            var root = new GameObject("Fleeing").transform;
            root.SetParent(transform, false);
            var body = new GameObject("Body").AddComponent<SpriteRenderer>();
            body.transform.SetParent(root, false);
            var glow = new GameObject("Glow").AddComponent<SpriteRenderer>();
            glow.transform.SetParent(root, false);
            glow.sprite = config.glow;
            body.sharedMaterial = glow.sharedMaterial = material;
            body.sortingOrder = config.sortingOrder;
            glow.sortingOrder = config.sortingOrder - 1;
            root.gameObject.SetActive(false);
            return new View { Root = root, Body = body, Glow = glow };
        }

        void Retire(View view)
        {
            view.Root.gameObject.SetActive(false);
            _free.Push(view);
        }
    }
}
