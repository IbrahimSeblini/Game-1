using System.Collections;
using UnityEngine;

namespace Game
{
    /// <summary>
    /// Plays the ending film (times and places in <see cref="EndingConfig"/>):
    /// 1. Planet Vega seen from space: King Vega's fleets leave it in convoys and flee.
    /// 2. Glowing cracks spread across it, the hero escapes, and it blows up.
    /// 3. The long flight home past the worlds of the earlier sectors, down to Earth.
    /// 4. The hero leaves Earth again for his burned homeworld, Planet Fleed, and green comes back to it. THE END.
    /// </summary>
    public class EndingDirector : Film
    {
        [SerializeField] EndingConfig config;

        [Header("Planet Vega")]
        [Tooltip("Holds the planet's pictures: it sinks slowly away below.")]
        [SerializeField] Transform world;
        [Tooltip("The planet itself: it breaks into pieces in the blast.")]
        [SerializeField] SpriteRenderer planet;
        [Tooltip("The glow of its air round the edge, drawn as added light.")]
        [SerializeField] SpriteRenderer atmosphere;
        [Tooltip("The glowing cracks, drawn as added light over the planet: they spread frame by frame and pulse.")]
        [SerializeField] SpriteRenderer cracks;
        [Tooltip("The cracks spreading, in order: each frame has more of them than the one before.")]
        [SerializeField] Sprite[] crackFrames;
        [SerializeField] FleetExodus fleet;
        [SerializeField] SpriteRenderer ring;

        [Header("The way home")]
        [SerializeField] Transform hero;
        [SerializeField] StarStream stars;
        [Tooltip("Worlds of the earlier sectors flashing past, in this order.")]
        [SerializeField] Transform[] landmarks;
        [SerializeField] Transform earth;
        [SerializeField] Transform fleed;
        [Tooltip("Planet Fleed with green coming back: fades in over the burned world.")]
        [SerializeField] SpriteRenderer fleedReborn;
        [SerializeField] SpriteRenderer rebirthGlow;

        [Header("Effects")]
        [SerializeField] CameraShake shake;
        [SerializeField] Shatter shatter;
        [SerializeField] ShatterConfig worldBreak;
        [SerializeField] Pools pools;
        [SerializeField] SpriteAnimation blast;
        [SerializeField] AudioSource sound;
        [Tooltip("The calm music under the closing words (owner 2026-12-16). Optional.")]
        [SerializeField] AudioSource endMusic;
        [SerializeField] AudioClip blastSound;

        [Header("Screen")]
        [SerializeField] CinematicCaptions captions;
        [SerializeField] ScreenFade fade;
        [SerializeField] CanvasGroup theEnd;

        float _time;
        bool _rumbling, _atEnd, _closing;
        float _closeFade;
        Coroutine _film;

        public override float Time => _time;
        /// <summary>THE END is showing: a key press goes back to the title.</summary>
        public bool AtEnd => _atEnd;
        /// <summary>
        /// The music fades with the screen going black before THE END and stops as THE END comes up (owner,
        /// 2026-12-12: no music under THE END).
        /// </summary>
        public override bool MusicOut => _closing;
        public override float MusicFadeOut => _closeFade;

        void Start()
        {
            theEnd.alpha = 0f;
            // Cut the planet now, behind the white: cutting it at the blast stalled that frame.
            shatter.Prepare(planet.gameObject, worldBreak);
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
        public override void Skip()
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
            // ---- 1. From the white of the last blast: Planet Vega from space, his fleets leaving it in convoys.
            fade.Set(Color.white, 1f);
            StartCoroutine(fade.To(Color.white, 0f, config.fadeIn));
            stars.Speed = config.cruiseSpeed;
            StartCoroutine(Sink());
            hero.gameObject.SetActive(false);
            earth.gameObject.SetActive(false);
            fleed.gameObject.SetActive(false);
            ring.gameObject.SetActive(false);
            cracks.color = Clear(cracks.color);

            yield return At(config.fleetFrom);
            fleet.Launch(config.fleetTime);

            yield return At(config.heroArriveAt);
            hero.gameObject.SetActive(true);
            StartCoroutine(Tween.MoveFrom(hero, new Vector3(config.heroWatch.x, -16f), config.heroWatch, config.heroArriveTime));

            // ---- 2. The planet cracks and blows up.
            yield return At(config.rumbleAt);
            _rumbling = true;
            StartCoroutine(Crack());

            yield return At(config.heroEscapeAt);
            Vector3 from = hero.position;
            StartCoroutine(Tween.Run(config.heroEscapeTime,
                k => hero.position = Vector3.LerpUnclamped(from, new Vector3(from.x, 18f), Tween.In(k)), false));

            yield return At(config.blastAt);
            _rumbling = false;
            yield return fade.To(Color.white, 1f, config.flashIn);
            Vector3 centre = planet.bounds.center;
            shatter.Break(planet, centre, 0f, worldBreak);
            planet.enabled = atmosphere.enabled = cracks.enabled = false;
            Blast(centre);
            StartCoroutine(Ring(centre));
            shake.Shake(config.blastShake);
            sound.PlayOneShot(blastSound, GameSettings.Sounds);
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

            // Owner 2026-12-16: he doesn't go down into Earth; he glides slowly over it and flies on.
            yield return At(config.heroLandsAt);
            StartCoroutine(Glide(config.earthPlace + new Vector2(0.6f, -0.4f), config.heroLeavesAt - config.heroLandsAt));

            // ---- 4. Planet Fleed: he leaves Earth again, for the homeworld King Vega's empire burned.
            yield return At(config.heroLeavesAt);
            StartCoroutine(Glide(new Vector3(0f, -6.5f), config.heroLeaveTime));
            StartCoroutine(Speed(stars.Speed, config.cruiseSpeed * 2.5f, config.heroLeaveTime));
            Vector3 earthFrom = earth.position;
            StartCoroutine(Tween.Run(config.heroLeaveTime * 1.6f,
                k => earth.position = Vector3.Lerp(earthFrom, earthFrom + Vector3.down * 30f, Tween.In(k)), false));

            yield return At(config.fleedAt);
            fleed.gameObject.SetActive(true);
            fleedReborn.color = Clear(fleedReborn.color);
            rebirthGlow.color = Clear(rebirthGlow.color);
            StartCoroutine(Tween.MoveFrom(fleed, new Vector3(config.fleedPlace.x, 27f), config.fleedPlace,
                config.fleedArriveTime));
            StartCoroutine(Speed(stars.Speed, config.cruiseSpeed * 0.3f, config.fleedArriveTime));

            yield return At(config.heroToFleedAt);
            StartCoroutine(Into(config.fleedPlace + new Vector2(-1.1f, 1.2f), config.heroToFleedTime));

            yield return At(config.rebirthAt);
            StartCoroutine(Tween.Fade(fleedReborn, 1f, config.rebirthTime));
            StartCoroutine(Rebirth());

            // ---- THE END
            yield return At(config.endAt);
            yield return EndCard(1.6f);
        }

        IEnumerator EndCard(float fadeTime)
        {
            _closing = true;
            _closeFade = fadeTime;
            yield return fade.To(Color.black, 1f, fadeTime);
            // Owner 2026-12-16: a few seconds of silent black, then calm music and the closing words.
            yield return new WaitForSeconds(config.darkHold);
            if (endMusic != null && endMusic.clip != null)
            {
                endMusic.volume = 0f;
                endMusic.Play();
                StartCoroutine(Tween.Run(config.endMusicFadeIn,
                    k => endMusic.volume = k * config.endMusicVolume * GameSettings.Music, false));
            }
            yield return Tween.Run(1.2f, k => theEnd.alpha = k);
            _atEnd = true;
            yield return new WaitForSeconds(config.endHold);
            GameScenes.OpenTitle();
        }

        /// <summary>The planet sinks slowly away below while the hero climbs away from it.</summary>
        IEnumerator Sink()
        {
            while (world.gameObject.activeSelf)
            {
                world.position += Vector3.down * (config.planetDrift * UnityEngine.Time.deltaTime);
                yield return null;
            }
        }

        /// <summary>
        /// Glowing cracks spread across the planet, frame by frame, pulsing brighter and faster, while it dims and
        /// reddens as it burns from within, until the blast.
        /// </summary>
        IEnumerator Crack()
        {
            Color c = cracks.color, tint = planet.color;
            while (cracks.enabled)
            {
                float k = Mathf.Clamp01((_time - config.rumbleAt) / config.crackTime);
                if (crackFrames.Length > 0)
                    cracks.sprite = crackFrames[Mathf.Min(crackFrames.Length - 1, (int)(k * crackFrames.Length))];
                float beat = 0.7f + 0.3f * Mathf.Sin(_time * Mathf.Lerp(5f, 22f, k));
                cracks.color = new Color(c.r, c.g, c.b, Mathf.Clamp01(k * 4f) * beat);
                planet.color = Color.Lerp(tint, config.crackDarken, k);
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
        /// <summary>The hero flies to a place at his own size (over a world, not into it).</summary>
        IEnumerator Glide(Vector3 place, float duration)
        {
            Vector3 from = hero.position;
            yield return Tween.Run(duration, k => hero.position = Vector3.Lerp(from, place, k));
        }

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
