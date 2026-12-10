using System.Collections.Generic;
using UnityEngine;

namespace Game
{
    /// <summary>
    /// King Vega's fleets leave Planet Vega in clean convoys (see <see cref="FleetConfig"/>): from launch sites spread
    /// over the planet's face, one after another, each convoy climbs out along its own straight line, rows of ships
    /// lighting their engines in turn, growing from specks as they near and speeding away off the screen.
    /// All ships are made when the scene starts.
    /// </summary>
    public class FleetExodus : MonoBehaviour
    {
        [SerializeField] FleetConfig config;
        [Tooltip("A ship: its picture, with an engine glow child named \"Engine\" and a trail named \"Trail\".")]
        [SerializeField] SpriteRenderer shipPrefab;
        [Tooltip("The planet they leave: launch sites are on its face, so they move with it.")]
        [SerializeField] Transform planet;
        [Tooltip("The planet's radius on screen (world units), measured on its picture.")]
        [Min(0)] [SerializeField] float planetRadius = 6f;
        [Tooltip("Drawing order of the nearest ships; farther ones draw behind them, all over the planet.")]
        [SerializeField] int nearestOrder = 96;

        struct Ship
        {
            public SpriteRenderer Renderer;
            public Transform Engine, Trail;
            public SpriteRenderer EngineGlow, TrailGlow;
            public float LaunchAt, Age, Speed, Distance, Lane;
            public Vector2 Site, Heading;
            public bool Flying;
        }

        readonly List<Ship> _ships = new();
        float _clock;

        public FleetConfig Config => config;
        public int InFlight { get; private set; }

        void Awake()
        {
            for (int i = 0; i < config.Count; i++)
            {
                SpriteRenderer ship = Instantiate(shipPrefab, transform);
                ship.gameObject.SetActive(false);
                Transform engine = ship.transform.Find("Engine"), trail = ship.transform.Find("Trail");
                _ships.Add(new Ship
                {
                    Renderer = ship, Engine = engine, Trail = trail, LaunchAt = -1f,
                    EngineGlow = engine != null ? engine.GetComponent<SpriteRenderer>() : null,
                    TrailGlow = trail != null ? trail.GetComponent<SpriteRenderer>() : null
                });
            }
        }

        /// <summary>The convoys set off, one after another, over the next <paramref name="duration"/> seconds.</summary>
        public void Launch(float duration)
        {
            int sites = config.sites, rows = Mathf.CeilToInt(config.convoySize / (float)config.abreast);
            float convoyTime = (rows - 1) * config.rowGap;
            float step = sites > 1 ? Mathf.Max(0f, duration - convoyTime) / (sites - 1) : 0f;
            // Sites left to right across the face; they set off in a jumbled order, never two neighbours in turn.
            int[] order = Order(sites);
            for (int s = 0; s < sites; s++)
            {
                float across = (s + 0.5f + Random.Range(-0.25f, 0.25f)) / sites * 2f - 1f;
                float angle = across * config.maxSiteAngle * Mathf.Deg2Rad;
                float depth = Random.Range(config.siteDepth.x, config.siteDepth.y);
                var outward = new Vector2(Mathf.Sin(angle), Mathf.Cos(angle));
                Vector2 site = outward * (depth * planetRadius);
                // Straight out from the planet towards us, turned up the screen, away from the world.
                Vector2 heading = (outward * (0.4f + depth) + Vector2.up * config.upBias).normalized;
                Sprite sprite = config.ships[Random.Range(0, config.ships.Length)];
                float start = order[s] * step;
                for (int k = 0; k < config.convoySize; k++)
                {
                    int i = s * config.convoySize + k;
                    Ship ship = _ships[i];
                    int row = k / config.abreast, place = k % config.abreast;
                    int inRow = Mathf.Min(config.abreast, config.convoySize - row * config.abreast);
                    ship.LaunchAt = _clock + start + row * config.rowGap;
                    ship.Lane = place - (inRow - 1) * 0.5f;
                    ship.Site = site;
                    ship.Heading = heading;
                    ship.Flying = false;
                    ship.Renderer.sprite = sprite;
                    _ships[i] = ship;
                }
            }
        }

        /// <summary>0..n-1 shuffled so that no two neighbouring sites set off one after the other.</summary>
        static int[] Order(int n)
        {
            var order = new int[n];
            for (int i = 0; i < n; i++) order[i] = i;
            for (int tries = 0; tries < 50; tries++)
            {
                for (int i = n - 1; i > 0; i--)
                {
                    int j = Random.Range(0, i + 1);
                    (order[i], order[j]) = (order[j], order[i]);
                }
                bool apart = true;
                for (int i = 1; i < n && apart; i++) apart = Mathf.Abs(order[i] - order[i - 1]) > 1;
                if (apart) break;
            }
            return order;
        }

        void Update()
        {
            float dt = Time.deltaTime;
            _clock += dt;
            InFlight = 0;
            for (int i = 0; i < _ships.Count; i++)
            {
                Ship s = _ships[i];
                if (s.LaunchAt < 0f || !s.Flying && _clock < s.LaunchAt) continue;
                if (!s.Flying) LiftOff(ref s);
                else
                {
                    s.Age += dt;
                    s.Speed += config.acceleration * dt;
                    s.Distance += s.Speed * dt;
                }
                if (Place(s)) InFlight++;
                else
                {
                    s.Renderer.gameObject.SetActive(false);
                    s.LaunchAt = -1f;
                    s.Flying = false;
                }
                _ships[i] = s;
            }
        }

        void LiftOff(ref Ship s)
        {
            s.Flying = true;
            s.Age = s.Distance = 0f;
            s.Speed = config.startSpeed;
            // From where the site is now: the planet keeps sinking away.
            s.Site += (Vector2)planet.position;
            Transform t = s.Renderer.transform;
            // Nose along the heading (the pictures face down).
            t.rotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(s.Heading.y, s.Heading.x) * Mathf.Rad2Deg + 90f);
            // Engine and trail at the back, which is up the picture.
            float back = s.Renderer.sprite.bounds.extents.y * 0.85f;
            if (s.Engine != null) s.Engine.localPosition = new Vector3(0f, back, 0f);
            if (s.Trail != null) s.Trail.localPosition = new Vector3(0f, back, 0f);
            s.Renderer.gameObject.SetActive(true);
        }

        /// <returns>False once it has left the screen.</returns>
        bool Place(in Ship s)
        {
            float near = Mathf.Clamp01(s.Age / config.growTime);
            // Steady growth for a steady approach: the same factor each second.
            float scale = config.startScale * Mathf.Pow(config.endScale / config.startScale, near);
            var side = new Vector2(s.Heading.y, -s.Heading.x);
            Vector2 at = s.Site + s.Heading * s.Distance + side * (s.Lane * config.spacing * scale);
            if (Mathf.Abs(at.x) > config.exit.x || Mathf.Abs(at.y) > config.exit.y) return false;

            Transform t = s.Renderer.transform;
            t.position = at;
            t.localScale = Vector3.one * scale;
            s.Renderer.color = Color.Lerp(config.farTint, Color.white, near);
            // Nearer ships in front of farther ones, each one's engine and trail just behind it.
            int order = nearestOrder - 3 * Mathf.RoundToInt((1f - near) * 30f);
            s.Renderer.sortingOrder = order;
            float flash = 1f + config.ignitionFlash * Mathf.Clamp01(1f - s.Age / config.ignitionTime);
            if (s.EngineGlow != null)
            {
                s.EngineGlow.sortingOrder = order - 1;
                s.Engine.localScale = Vector3.one * (Mathf.Lerp(config.engineScale.x, config.engineScale.y, near) * flash);
            }
            if (s.TrailGlow != null)
            {
                s.TrailGlow.sortingOrder = order - 2;
                s.Trail.localScale = new Vector3(config.trailScale.x, config.trailScale.y, 1f);
                Color c = s.TrailGlow.color;
                c.a = config.trailAlpha * Mathf.Clamp01(s.Speed / config.trailFullSpeed);
                s.TrailGlow.color = c;
            }
            return true;
        }
    }
}
