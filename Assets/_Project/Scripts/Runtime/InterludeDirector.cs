using System.Collections;
using UnityEngine;

namespace Game
{
    /// <summary>
    /// Plays the story film between two sectors (chapters, times and places in <see cref="InterludeConfig"/>):
    /// 1. The boss just beaten burns over its world and blows up.
    /// 2. The hero rises into view, then speeds off: the stars streak and the old world falls away.
    /// 3. The next sector's world comes up, and he flies down into it. Then its first level starts.
    /// Any key skips to the level. The chapter is chosen by the level about to start (<see cref="LevelProgress"/>).
    /// </summary>
    public class InterludeDirector : Film
    {
        [SerializeField] InterludeConfig config;

        [Header("Pictures")]
        [Tooltip("The fallen boss: it breaks into pieces in the blast.")]
        [SerializeField] SpriteRenderer boss;
        [SerializeField] SpriteRenderer oldWorld;
        [SerializeField] SpriteRenderer newWorld;
        [SerializeField] Transform hero;
        [SerializeField] StarStream stars;

        [Header("Effects")]
        [SerializeField] CameraShake shake;
        [SerializeField] Shatter shatter;
        [SerializeField] ShatterConfig bossBreak;
        [SerializeField] Pools pools;
        [SerializeField] SpriteAnimation blast;
        [SerializeField] AudioSource sound;
        [SerializeField] AudioClip blastSound;
        [SerializeField] AudioClip burnSound;

        [Header("Screen")]
        [SerializeField] CinematicCaptions captions;
        [SerializeField] ScreenFade fade;

        float _time;
        bool _leaving;
        float _leaveFade;
        int _level;
        InterludeConfig.Chapter _chapter;

        public override float Time => _time;
        public override bool MusicOut => _leaving;
        public override float MusicFadeOut => _leaveFade;

        /// <summary>The level the film leads into (from 0).</summary>
        public int Level => _level;

        /// <summary>The chapter playing.</summary>
        public InterludeConfig.Chapter Chapter => _chapter;

        void Start()
        {
            _level = LevelProgress.Current;
            if (!config.TryChapter(_level, out _chapter))
            {
                GameScenes.EnterLevel(_level);
                return;
            }
            StoryProgress.MarkSeen(_level);
            boss.sprite = _chapter.boss;
            boss.transform.localScale = Vector3.one * _chapter.bossScale;
            oldWorld.sprite = _chapter.oldWorld;
            oldWorld.transform.localScale = Vector3.one * _chapter.oldWorldScale;
            newWorld.sprite = _chapter.newWorld;
            newWorld.transform.localScale = Vector3.one * _chapter.newWorldScale;
            // Cut the boss now, behind the black: cutting it at the blast would stall that frame.
            shatter.Prepare(boss.gameObject, bossBreak);
            captions.Prepare(_chapter.captions);
            StartCoroutine(Film());
            StartCoroutine(Captions());
        }

        void Update() => _time += UnityEngine.Time.deltaTime;

        /// <summary>A key was pressed: on to the level.</summary>
        public override void Skip()
        {
            if (_leaving) return;
            StopAllCoroutines();
            captions.HideAll();
            StartCoroutine(Leave(config.skipFade));
        }

        IEnumerator At(float time)
        {
            while (_time < time) yield return null;
        }

        IEnumerator Captions()
        {
            foreach (EndingConfig.Caption caption in _chapter.captions)
            {
                yield return At(caption.time);
                captions.Show(caption.text, caption.heading, caption.duration);
            }
        }

        IEnumerator Film()
        {
            // ---- 1. From black: the boss burning over its world, then the blast.
            fade.Set(Color.black, 1f);
            StartCoroutine(fade.To(Color.black, 0f, config.fadeIn));
            stars.Speed = config.cruiseSpeed;
            boss.transform.position = config.bossPlace;
            oldWorld.transform.position = config.oldWorldPlace;
            hero.gameObject.SetActive(false);
            newWorld.gameObject.SetActive(false);
            StartCoroutine(Drift());
            StartCoroutine(Burn());

            yield return At(config.bossBlastAt);
            yield return fade.To(Color.white, 1f, config.flashIn);
            Vector3 centre = boss.bounds.center;
            shatter.Break(boss, centre, 0f, bossBreak);
            boss.enabled = false;
            Blast(centre, config.blastScale);
            shake.Shake(config.blastShake);
            if (blastSound != null) sound.PlayOneShot(blastSound, GameSettings.Sounds);
            StartCoroutine(fade.To(Color.white, 0f, config.flashOut));

            // ---- 2. The hero rises into view, then speeds off.
            yield return At(config.heroArriveAt);
            hero.gameObject.SetActive(true);
            StartCoroutine(Tween.MoveFrom(hero, new Vector3(config.heroWatch.x, -16f), config.heroWatch,
                config.heroArriveTime));

            yield return At(config.warpAt);
            StartCoroutine(Speed(stars.Speed, config.warpSpeed, config.warpRamp));
            StartCoroutine(Tween.Move(hero, config.heroWarp, config.warpRamp));
            Vector3 from = oldWorld.transform.position;
            StartCoroutine(Tween.Run(config.oldWorldLeaveTime, k =>
                oldWorld.transform.position = Vector3.Lerp(from, from + Vector3.down * 22f, Tween.In(k)), false));

            // ---- 3. The next sector's world comes up, and he flies down into it.
            yield return At(config.newWorldAt);
            newWorld.gameObject.SetActive(true);
            StartCoroutine(Tween.MoveFrom(newWorld.transform, new Vector3(config.newWorldPlace.x, 26f),
                config.newWorldPlace, config.newWorldArriveTime));
            StartCoroutine(Speed(stars.Speed, config.cruiseSpeed * 0.4f, config.newWorldArriveTime));

            yield return At(config.heroIntoAt);
            StartCoroutine(Into(config.newWorldPlace + config.heroIntoOffset, config.heroIntoTime));

            yield return At(config.endAt);
            yield return Leave(config.endFade);
        }

        IEnumerator Leave(float fadeTime)
        {
            _leaving = true;
            _leaveFade = fadeTime;
            yield return fade.To(Color.black, 1f, fadeTime);
            GameScenes.EnterLevel(_level);
        }

        /// <summary>The boss and its world sink slowly while it burns, until the old world is sent away.</summary>
        IEnumerator Drift()
        {
            while (_time < config.warpAt)
            {
                Vector3 step = Vector3.down * (config.drift * UnityEngine.Time.deltaTime);
                oldWorld.transform.position += step;
                if (boss.enabled) boss.transform.position += step;
                yield return null;
            }
        }

        /// <summary>Small blasts burst all over the boss, more and more of them, while it darkens.</summary>
        IEnumerator Burn()
        {
            Color tint = boss.color;
            float next = 0f;
            while (_time < config.bossBlastAt)
            {
                float k = Mathf.Clamp01(_time / config.bossBlastAt);
                boss.color = Color.Lerp(tint, config.burnTint, k);
                if (_time >= next)
                {
                    Bounds b = boss.bounds;
                    var at = new Vector3(Random.Range(b.min.x, b.max.x) * 0.7f + b.center.x * 0.3f,
                        Random.Range(b.min.y, b.max.y) * 0.7f + b.center.y * 0.3f);
                    Blast(at, Random.Range(config.burnScale.x, config.burnScale.y), 0);
                    if (burnSound != null) sound.PlayOneShot(burnSound, 0.5f * GameSettings.Sounds);
                    next = _time + config.burnGap * Mathf.Lerp(1f, 0.45f, k);
                }
                yield return null;
            }
        }

        void Blast(Vector3 at, float scale, int sides = 6)
        {
            Pool<SpriteAnimation> pool = pools.For(blast);
            SpriteAnimation effect = pool.Get(at);
            effect.transform.localScale = Vector3.one * scale;
            effect.Play(pool.ReleaseAction);
            for (int i = 0; i < sides; i++)
            {
                SpriteAnimation side = pool.Get(at + (Vector3)(Random.insideUnitCircle * scale * 0.6f));
                side.transform.localScale = Vector3.one * (scale * Random.Range(0.3f, 0.5f));
                side.Play(pool.ReleaseAction);
            }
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
    }
}
