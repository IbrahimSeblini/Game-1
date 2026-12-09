using System;
using System.Collections.Generic;
using UnityEngine;

namespace Game
{
    /// <summary>
    /// The ships on their way up from the moon: pictures only (they can't be hit and can't hurt) that start tiny on
    /// the surface and grow as they come. On arrival the level director puts the real enemy there.
    /// </summary>
    public class MoonLaunches : MonoBehaviour
    {
        struct View
        {
            public Transform Root;
            public SpriteRenderer Body, Glow;
        }

        struct Flight
        {
            public View View;
            public Enemy Prefab;
            public Vector2 From, To, Drift;
            public float Age, Scale, Bow;
            public int Wave;
        }

        [SerializeField] MoonLaunchConfig config;

        readonly List<Flight> _flights = new();
        readonly Stack<View> _free = new();

        public MoonLaunchConfig Config => config;
        /// <summary>Ships still on their way up.</summary>
        public int Pending => _flights.Count;

        void Awake()
        {
            for (int i = _free.Count; i < config.prewarm; i++) _free.Push(Create());
        }

        View Create()
        {
            var root = new GameObject("Rising").transform;
            root.SetParent(transform, false);
            var body = new GameObject("Body").AddComponent<SpriteRenderer>();
            body.transform.SetParent(root, false);
            var glow = new GameObject("Glow").AddComponent<SpriteRenderer>();
            glow.transform.SetParent(root, false);
            glow.transform.localPosition = new Vector3(0f, -0.5f, 0f);
            glow.sprite = config.glow;
            body.sortingOrder = config.sortingOrder;
            glow.sortingOrder = config.sortingOrder - 1;
            root.gameObject.SetActive(false);
            return new View { Root = root, Body = body, Glow = glow };
        }

        /// <summary>Sends up one <paramref name="prefab"/> from around <paramref name="site"/>.</summary>
        /// <param name="x">Where it should arrive across the screen.</param>
        public void Launch(Enemy prefab, Vector2 site, float x, int wave) =>
            Launch(prefab, site, x, wave, Vector2.zero, config.siteSpread);

        /// <summary>
        /// Sends up one <paramref name="prefab"/> from within <paramref name="spread"/> of <paramref name="site"/>; the
        /// place it leaves from keeps moving at <paramref name="drift"/> (a port on the scrolling ground).
        /// </summary>
        public void Launch(Enemy prefab, Vector2 site, float x, int wave, Vector2 drift, float spread)
        {
            View view = _free.Count > 0 ? _free.Pop() : Create();
            SpriteRenderer picture = prefab.transform.Find("Visual").GetComponent<SpriteRenderer>();
            view.Body.sprite = picture.sprite;
            view.Body.sharedMaterial = picture.sharedMaterial;
            view.Glow.sharedMaterial = picture.sharedMaterial;
            var to = new Vector2(Mathf.Clamp(x, -config.maxArrivalX, config.maxArrivalX), config.arrivalHeight);
            var flight = new Flight
            {
                View = view, Prefab = prefab, Wave = wave, To = to,
                From = site + UnityEngine.Random.insideUnitCircle * spread, Drift = drift,
                Scale = picture.transform.localScale.x,
                // Bows out away from the middle, so that a stream fans a little.
                Bow = to.x >= 0f ? config.arc : -config.arc
            };
            Place(flight);
            view.Root.gameObject.SetActive(true);
            _flights.Add(flight);
        }

        /// <param name="arrived">Called for each ship that got there: its prefab, the place and its wave.</param>
        public void Tick(float deltaTime, Action<Enemy, Vector2, int> arrived)
        {
            // In launch order, so that a stream arrives in the order it left.
            for (int i = 0; i < _flights.Count; i++)
            {
                Flight flight = _flights[i];
                flight.Age += deltaTime;
                if (flight.Age < config.flightTime)
                {
                    _flights[i] = flight;
                    Place(flight);
                    continue;
                }
                Retire(flight.View);
                _flights.RemoveAt(i--);
                arrived(flight.Prefab, flight.To, flight.Wave);
            }
        }

        public void Clear()
        {
            foreach (Flight flight in _flights) Retire(flight.View);
            _flights.Clear();
        }

        void Retire(View view)
        {
            view.Root.gameObject.SetActive(false);
            _free.Push(view);
        }

        void Place(in Flight flight)
        {
            float t = Mathf.Clamp01(flight.Age / config.flightTime);
            float along = t * t * (3f - 2f * t);
            Vector2 at = Vector2.Lerp(flight.From + flight.Drift * flight.Age, flight.To, along);
            at.x += Mathf.Sin(t * Mathf.PI) * flight.Bow;
            flight.View.Root.position = at;
            // Grows a little faster the closer it gets, like something coming up towards us.
            float size = Mathf.Lerp(config.startScale, 1f, Mathf.Pow(t, config.growth));
            flight.View.Root.localScale = Vector3.one * (size * flight.Scale);
            flight.View.Body.color = Color.Lerp(config.farTint, Color.white, t);
            // A bright spark while it is tiny, so that the eye finds it; it settles into an engine glow.
            flight.View.Glow.color = new Color(1f, 1f, 1f, Mathf.Lerp(1f, 0.35f, t));
            flight.View.Glow.transform.localScale = Vector3.one * Mathf.Lerp(config.glowScale.x, config.glowScale.y, t);
        }
    }
}
