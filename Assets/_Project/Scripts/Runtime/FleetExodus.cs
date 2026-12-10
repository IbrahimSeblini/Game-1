using System.Collections.Generic;
using UnityEngine;

namespace Game
{
    /// <summary>
    /// The beaten fleets lift off the throne world and run: ships climb from far below (small), growing as they near,
    /// speeding up, engines burning, and leave over the top of the screen. All ships are made when the scene starts.
    /// </summary>
    public class FleetExodus : MonoBehaviour
    {
        [SerializeField] FleetConfig config;
        [Tooltip("A ship: its picture, with an engine glow child named \"Engine\".")]
        [SerializeField] SpriteRenderer shipPrefab;

        struct Ship
        {
            public SpriteRenderer Renderer;
            public Transform Engine;
            public SpriteRenderer EngineGlow;
            public float LaunchAt;
            public float Age;
            public float Speed;
            public Vector2 Heading;
            public bool Flying;
        }

        readonly List<Ship> _ships = new();
        float _clock;

        public FleetConfig Config => config;
        public int InFlight { get; private set; }

        void Awake()
        {
            for (int i = 0; i < config.count; i++)
            {
                SpriteRenderer ship = Instantiate(shipPrefab, transform);
                ship.gameObject.SetActive(false);
                Transform engine = ship.transform.Find("Engine");
                _ships.Add(new Ship
                {
                    Renderer = ship, Engine = engine, LaunchAt = -1f,
                    EngineGlow = engine != null ? engine.GetComponent<SpriteRenderer>() : null
                });
            }
        }

        /// <summary>The whole fleet lifts off over the next <paramref name="duration"/> seconds.</summary>
        public void Launch(float duration)
        {
            for (int i = 0; i < _ships.Count; i++)
            {
                Ship s = _ships[i];
                // More of them early: the rout starts at once.
                s.LaunchAt = _clock + duration * Mathf.Pow(Random.value, 1.4f);
                s.Flying = false;
                _ships[i] = s;
            }
        }

        void Update()
        {
            float dt = Time.deltaTime;
            _clock += dt;
            InFlight = 0;
            for (int i = 0; i < _ships.Count; i++)
            {
                Ship s = _ships[i];
                if (s.LaunchAt < 0f) continue;
                if (!s.Flying)
                {
                    if (_clock < s.LaunchAt) continue;
                    LiftOff(ref s);
                }

                s.Age += dt;
                s.Speed += config.acceleration * dt;
                Transform t = s.Renderer.transform;
                t.position += (Vector3)(s.Heading * (s.Speed * dt));
                float grow = Mathf.Clamp01(s.Age / config.growTime);
                t.localScale = Vector3.one * Mathf.Lerp(config.startScale, config.endScale, grow * (2f - grow));
                // Far away below, they are dim and bluish; near, in full colour.
                float near = Mathf.Lerp(0.45f, 1f, grow);
                s.Renderer.color = new Color(near * 0.9f, near * 0.92f, near, 1f);
                if (t.position.y > config.exitY)
                {
                    s.Renderer.gameObject.SetActive(false);
                    s.LaunchAt = -1f;
                    s.Flying = false;
                }
                else InFlight++;
                _ships[i] = s;
            }
        }

        void LiftOff(ref Ship s)
        {
            s.Flying = true;
            s.Age = 0f;
            s.Speed = Random.Range(config.minSpeed, config.maxSpeed);
            float lean = Random.Range(-config.maxLean, config.maxLean);
            s.Heading = Quaternion.Euler(0f, 0f, lean) * Vector2.up;

            SpriteRenderer r = s.Renderer;
            r.sprite = config.ships[Random.Range(0, config.ships.Length)];
            // Turned round: the ships are drawn facing down, at the hero.
            r.transform.SetPositionAndRotation(
                new Vector3(Random.Range(-config.halfWidth, config.halfWidth),
                    config.launchY + Random.Range(0f, config.launchSpread), 0f),
                Quaternion.Euler(0f, 0f, 180f + lean));
            r.transform.localScale = Vector3.one * config.startScale;
            // Engines at the back, which now faces down the screen.
            if (s.Engine != null) s.Engine.localPosition = new Vector3(0f, r.sprite.bounds.extents.y * 0.85f, 0f);
            // Mixed drawing order, each engine just behind its own ship.
            r.sortingOrder = Random.Range(1, 40) * 2;
            if (s.EngineGlow != null) s.EngineGlow.sortingOrder = r.sortingOrder - 1;
            r.gameObject.SetActive(true);
        }
    }
}
