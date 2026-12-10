using System.Collections;
using UnityEngine;

namespace Game
{
    /// <summary>
    /// Plays the ending film (times and places in <see cref="EndingConfig"/>):
    /// 1. King Vega's warship falls apart; his fleets lift off the throne world and flee.
    /// 2. The world cracks, the hero escapes, and it blows up.
    /// 3. The long flight home past the worlds of the earlier sectors, down to Earth.
    /// 4. The hero leaves Earth again for his burned homeworld, Najmara, and green comes back to it. THE END.
    /// </summary>
    public class EndingDirector : MonoBehaviour
    {
        [SerializeField] EndingConfig config;

        [Header("The throne world")]
        [Tooltip("Holds the world's pictures: it sinks away below.")]
        [SerializeField] Transform world;
        [SerializeField] SpriteRenderer throne;
        [Tooltip("The world breaking apart, shown over it as the cracks spread.")]
        [SerializeField] SpriteRenderer throneCracked;
        [Tooltip("The cracks alone, drawn as added light: they glow and pulse.")]
        [SerializeField] SpriteRenderer cracksGlow;
        [Tooltip("King Vega's warship as he fell: it breaks apart as the film opens.")]
        [SerializeField] GameObject wreck;
        [SerializeField] FleetExodus fleet;
        [SerializeField] SpriteRenderer ring;

        [Header("The way home")]
        [SerializeField] Transform hero;
        [SerializeField] StarStream stars;
        [Tooltip("Worlds of the earlier sectors flashing past, in this order.")]
        [SerializeField] Transform[] landmarks;
        [SerializeField] Transform earth;
        [SerializeField] Transform najmara;
        [Tooltip("Najmara with green coming back: fades in over the burned world.")]
        [SerializeField] SpriteRenderer najmaraReborn;
        [SerializeField] SpriteRenderer rebirthGlow;

        [Header("Effects")]
        [SerializeField] CameraShake shake;
        [SerializeField] Shatter shatter;
        [SerializeField] ShatterConfig wreckBreak;
        [SerializeField] ShatterConfig worldBreak;
        [SerializeField] Pools pools;
        [SerializeField] SpriteAnimation blast;
        [SerializeField] AudioSource sound;
        [SerializeField] AudioClip blastSound;

        [Header("Screen")]
        [SerializeField] CinematicCaptions captions;
        [SerializeField] ScreenFade fade;
        [SerializeField] CanvasGroup theEnd;

        float _time;
        bool _rumbling;
        Coroutine _film;

        /// <summary>Seconds since the film started.</summary>
        public float Time => _time;
        /// <summary>THE END is showing: a key press goes back to the title.</summary>
        public bool AtEnd { get; private set; }

        void Start()
        {
            theEnd.alpha = 0f;
            // Cut both pictures now, behind the white: cutting the world at the blast stalled that frame.
            shatter.Prepare(wreck, wreckBreak);
            shatter.Prepare(throneCracked.gameObject, worldBreak);
            captions.Prepare(config.captions);
            _film = StartCoroutine(Film());
            StartCoroutine(Captions());
        }

        void Update()
        {
            _time += UnityEngine.Time.deltaTime;
            if (_rumbling) shake.Shake(config.rumbleShake * Mathf.Clamp01((_time - config.rumbleAt) / config.crackTime));
        }

        /// <summary>A key was pressed: jump to THE END, or from there back to the title.</summary>
        public void Skip()
        {
            if (AtEnd)
            {
                GameScenes.OpenTitle();
                return;
            }
            StopAllCoroutines();
            _rumbling = false;
            captions.HideAll();
            StartCoroutine(EndCard(0.6f));
        }

        IEnumerator At(float time)
        {
            while (_time < time) yield return null;
        }

        IEnumerator Captions()
        {
            foreach (EndingConfig.Caption caption in config.captions)
            {
                yield return At(caption.time);
                captions.Show(caption.text, caption.heading, caption.duration);
            }
        }

        IEnumerator Film()
        {
            // ---- 1. The fall: from the white of the last blast, his wreck breaks up and his fleets flee.
            fade.Set(Color.white, 1f);
            StartCoroutine(fade.To(Color.white, 0f, config.fadeIn));
            stars.Speed = config.cruiseSpeed;
            StartCoroutine(Sink());
            hero.gameObject.SetActive(false);
            earth.gameObject.SetActive(false);
            najmara.gameObject.SetActive(false);
            ring.gameObject.SetActive(false);
            cracksGlow.color = Clear(cracksGlow.color);
            throneCracked.color = Clear(throneCracked.color);
            yield return null; // the wreck's pictures in place for one frame, then they break
            shatter.Break(wreck, wreck.transform.position, 0f, wreckBreak);
            wreck.SetActive(false);
            sound.PlayOneShot(blastSound, 0.6f);

            yield return At(config.fleetFrom);
            fleet.Launch(config.fleetTime);

            yield return At(config.heroArriveAt);
            hero.gameObject.SetActive(true);
            StartCoroutine(Tween.MoveFrom(hero, new Vector3(config.heroWatch.x, -16f), config.heroWatch, config.heroArriveTime));

            // ---- 2. The world cracks and blows up.
            yield return At(config.rumbleAt);
            _rumbling = true;
            StartCoroutine(Crack());
            StartCoroutine(Glow());

            yield return At(config.heroEscapeAt);
            Vector3 from = hero.position;
            StartCoroutine(Tween.Run(config.heroEscapeTime,
                k => hero.position = Vector3.LerpUnclamped(from, new Vector3(from.x, 18f), Tween.In(k)), false));

            yield return At(config.blastAt);
            _rumbling = false;
            yield return fade.To(Color.white, 1f, config.flashIn);
            Vector3 centre = throneCracked.bounds.center;
            shatter.Break(throneCracked, centre, 0f, worldBreak);
            throne.enabled = throneCracked.enabled = cracksGlow.enabled = false;
            Blast(centre);
            StartCoroutine(Ring(centre));
            shake.Shake(config.blastShake);
            sound.PlayOneShot(blastSound, 1f);
            StartCoroutine(fade.To(Color.white, 0f, config.flashOut));

            // ---- 3. Home: the worlds of the earlier sectors flash past, then Earth.
            yield return At(config.homeAt);
            yield return fade.To(Color.black, 1f, config.cutTime);
            world.gameObject.SetActive(false);
            hero.gameObject.SetActive(true);
            hero.position = new Vector3(0f, -6.5f);
            stars.Speed = config.warpSpeed;
            StartCoroutine(fade.To(Color.black, 0f, config.cutTime));
            for (int i = 0; i < landmarks.Length; i++)
                StartCoroutine(PassBy(landmarks[i], config.homeAt + config.cutTime + i * config.landmarkGap));

            yield return At(config.earthAt);
            StartCoroutine(Speed(config.warpSpeed, config.cruiseSpeed * 0.4f, config.earthArriveTime));
            earth.gameObject.SetActive(true);
            StartCoroutine(Tween.MoveFrom(earth, new Vector3(config.earthPlace.x, 26f), config.earthPlace,
                config.earthArriveTime));

            yield return At(config.heroLandsAt);
            yield return Into(config.earthPlace + new Vector2(0.6f, -0.4f), config.heroLandTime);

            // ---- 4. Najmara: he leaves Earth again, for the world Zharuun burned.
            yield return At(config.heroLeavesAt);
            hero.gameObject.SetActive(true);
            StartCoroutine(OutOf(config.earthPlace + new Vector2(-0.8f, 0.5f), new Vector3(0f, -6.5f), config.heroLeaveTime));
            StartCoroutine(Speed(stars.Speed, config.cruiseSpeed * 2.5f, config.heroLeaveTime));
            Vector3 earthFrom = earth.position;
            StartCoroutine(Tween.Run(config.heroLeaveTime * 1.6f,
                k => earth.position = Vector3.Lerp(earthFrom, earthFrom + Vector3.down * 30f, Tween.In(k)), false));

            yield return At(config.najmaraAt);
            najmara.gameObject.SetActive(true);
            najmaraReborn.color = Clear(najmaraReborn.color);
            rebirthGlow.color = Clear(rebirthGlow.color);
            StartCoroutine(Tween.MoveFrom(najmara, new Vector3(config.najmaraPlace.x, 27f), config.najmaraPlace,
                config.najmaraArriveTime));
            StartCoroutine(Speed(stars.Speed, config.cruiseSpeed * 0.3f, config.najmaraArriveTime));

            yield return At(config.heroToNajmaraAt);
            StartCoroutine(Into(config.najmaraPlace + new Vector2(-1.1f, 1.2f), config.heroToNajmaraTime));

            yield return At(config.rebirthAt);
            StartCoroutine(Tween.Fade(najmaraReborn, 1f, config.rebirthTime));
            StartCoroutine(Rebirth());

            // ---- THE END
            yield return At(config.endAt);
            yield return EndCard(1.6f);
        }

        IEnumerator EndCard(float fadeTime)
        {
            yield return fade.To(Color.black, 1f, fadeTime);
            yield return Tween.Run(1.2f, k => theEnd.alpha = k);
            AtEnd = true;
            yield return new WaitForSeconds(config.endHold);
            GameScenes.OpenTitle();
        }

        /// <summary>The throne world sinks away below while the hero climbs away from it.</summary>
        IEnumerator Sink()
        {
            while (world.gameObject.activeSelf)
            {
                world.position += Vector3.down * (config.throneDrift * UnityEngine.Time.deltaTime);
                yield return null;
            }
        }

        /// <summary>
        /// The cracked world shows over the whole one, then the whole one goes: its edge is not quite the cracked one's,
        /// and both at once showed two rings.
        /// </summary>
        IEnumerator Crack()
        {
            yield return Tween.Fade(throneCracked, 1f, config.crackTime);
            yield return Tween.Fade(throne, 0f, config.crackTime * 0.25f);
        }

        /// <summary>The cracks light up, brighter and faster until the blast.</summary>
        IEnumerator Glow()
        {
            Color c = cracksGlow.color;
            while (cracksGlow.enabled)
            {
                float k = Mathf.Clamp01((_time - config.rumbleAt) / config.crackTime);
                float beat = 0.6f + 0.4f * Mathf.Sin(_time * Mathf.Lerp(5f, 22f, k));
                cracksGlow.color = new Color(c.r, c.g, c.b, k * beat);
                yield return null;
            }
        }

        void Blast(Vector3 at)
        {
            Pool<SpriteAnimation> pool = pools.For(blast);
            SpriteAnimation effect = pool.Get(at);
            effect.transform.localScale = Vector3.one * config.blastScale;
            effect.Play(pool.ReleaseAction);
            // Smaller blasts round it, where the world's crust tears away.
            for (int i = 0; i < 6; i++)
            {
                SpriteAnimation side = pool.Get(at + (Vector3)(Random.insideUnitCircle * 6f));
                side.transform.localScale = Vector3.one * (config.blastScale * Random.Range(0.25f, 0.45f));
                side.Play(pool.ReleaseAction);
            }
        }

        IEnumerator Ring(Vector3 at)
        {
            ring.gameObject.SetActive(true);
            ring.transform.position = at;
            float size = Mathf.Max(0.01f, ring.sprite.bounds.size.x);
            Color c = ring.color;
            yield return Tween.Run(config.ringTime, k =>
            {
                ring.transform.localScale = Vector3.one * (Mathf.Lerp(1f, config.ringSize, k) / size);
                ring.color = new Color(c.r, c.g, c.b, c.a * (1f - k));
            }, false);
            ring.gameObject.SetActive(false);
        }

        /// <summary>A world from an earlier sector flies past from top to bottom.</summary>
        IEnumerator PassBy(Transform landmark, float at)
        {
            yield return At(at);
            landmark.gameObject.SetActive(true);
            Vector3 start = landmark.position;
            start.y = 22f;
            Vector3 end = new(start.x, -22f);
            yield return Tween.Run(44f / Mathf.Max(0.1f, config.landmarkSpeed),
                k => landmark.position = Vector3.Lerp(start, end, k), false);
            landmark.gameObject.SetActive(false);
        }

        IEnumerator Speed(float from, float to, float duration) =>
            Tween.Run(duration, k => stars.Speed = Mathf.Lerp(from, to, k));

        /// <summary>The hero flies away into a world, shrinking to a speck.</summary>
        IEnumerator Into(Vector2 place, float duration)
        {
            Vector3 from = hero.position, scale = hero.localScale;
            yield return Tween.Run(duration, k =>
            {
                hero.position = Vector3.Lerp(from, place, k);
                hero.localScale = scale * Mathf.Lerp(1f, 0.05f, k);
            });
            hero.gameObject.SetActive(false);
            hero.localScale = scale;
        }

        /// <summary>The hero rises out of a world, growing as he nears.</summary>
        IEnumerator OutOf(Vector2 place, Vector3 to, float duration)
        {
            Vector3 scale = hero.localScale;
            yield return Tween.Run(duration, k =>
            {
                hero.position = Vector3.Lerp(place, to, k);
                hero.localScale = scale * Mathf.Lerp(0.05f, 1f, k);
            });
        }

        /// <summary>A warm light flares where life comes back, then settles low and breathes, so the green shows.</summary>
        IEnumerator Rebirth()
        {
            Color c = rebirthGlow.color;
            Vector3 size = rebirthGlow.transform.localScale;
            float start = _time;
            while (true)
            {
                float t = _time - start;
                float swell = Mathf.Clamp01(t / config.rebirthTime);
                float flare = swell < 0.5f ? Tween.Smooth(swell * 2f)
                    : Mathf.Lerp(1f, config.rebirthGlowRest, Tween.Smooth(swell * 2f - 1f));
                float breathe = 0.75f + 0.25f * Mathf.Sin(t * 2.2f);
                rebirthGlow.color = new Color(c.r, c.g, c.b, flare * breathe);
                rebirthGlow.transform.localScale = size * Mathf.Lerp(0.4f, 1f, swell);
                yield return null;
            }
        }

        static Color Clear(Color c) => new(c.r, c.g, c.b, 0f);
    }
}
