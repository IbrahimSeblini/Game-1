using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Game.Tests.PlayMode
{
    /// <summary>King Vega breaking apart, and the ending film that winning the last fight opens (12e).</summary>
    public partial class SectorEightTests
    {
        [TearDown]
        public void NormalSpeed() => Time.timeScale = 1f;

        Enemy KingVegaPrefab() => _director.Catalog.bossTests.Last().waves
            .Select(w => w.enemy).First(e => e != null && e.GetComponent<BossBrain>() != null);

        [UnityTest]
        public IEnumerator KingVega_BreaksIntoPieces_ThatHoldTogether_ThenBurstApart()
        {
            var level = ScriptableObject.CreateInstance<LevelDefinition>();
            level.completeDelay = 30f;
            level.waves = new[] { new LevelDefinition.Wave { time = 0.05f, enemy = KingVegaPrefab(), count = 1 } };
            _director.Load(level);
            yield return WaitUntil(() => _spawner.Alive.Any(e => e.GetComponent<BossBrain>() != null), 3f);
            Enemy boss = _spawner.Alive.First(e => e.GetComponent<BossBrain>() != null);
            yield return WaitUntil(() => boss.GetComponent<BossBrain>().Engaged, 10f);
            Vector3 centre = boss.transform.position;

            var shatter = Object.FindAnyObjectByType<Shatter>();
            Assert.AreEqual(0, shatter.InFlight);
            for (int i = 0; i < 10 && boss.gameObject.activeSelf; i++)
            {
                boss.TakeDamage(boss.MaxHitPoints, centre);
                yield return null;
            }
            Assert.IsFalse(boss.gameObject.activeSelf, "felled");
            Assert.GreaterOrEqual(shatter.InFlight, 20, "into a lot of pieces");

            ShatterPiece[] pieces = Object.FindObjectsByType<ShatterPiece>().Where(p => p.gameObject.activeSelf).ToArray();
            float Spread() => pieces.Average(p => Vector2.Distance(p.transform.position, centre));
            float held = Spread();
            ShatterConfig config = shatter.Config;
            yield return new WaitForSeconds(config.holdTime * 0.5f);
            Assert.AreEqual(held, Spread(), 0.3f, "they hold together first, while the blasts go off");
            yield return new WaitForSeconds(config.holdTime * 0.5f + 0.6f);
            Assert.Greater(Spread(), held + 1f, "then they burst apart");
            yield return WaitUntil(() => shatter.InFlight == 0, config.flyTime + 1f);
            Assert.AreEqual(0, shatter.InFlight, "and are gone");
        }

        // Cutting needs Play Mode: Unity refuses to reshape sprites in Edit Mode.
        [UnityTest]
        public IEnumerator KingVegasHull_IsCutIntoAboutTheAskedNumberOfPieces_ThatTileThePicture()
        {
            Sprite hull = KingVegaPrefab().transform.Find("Giant/Visual").GetComponent<SpriteRenderer>().sprite;
            Sprite outline = KingVegaPrefab().transform.Find("Giant/Visual/Outline").GetComponent<SpriteRenderer>().sprite;
            // Already cut if an earlier test felled him (the first cut is kept, whatever count is asked later).
            SpriteCuts.Piece[] pieces = SpriteCuts.Cut(hull, outline, 30);
            Assert.GreaterOrEqual(pieces.Length, 24, "a lot of pieces");
            Assert.LessOrEqual(pieces.Length, ShatterKitMax());
            Assert.IsTrue(pieces.All(p => p.Body != null), "each has its bit of picture");
            Assert.GreaterOrEqual(pieces.Count(p => p.Outline != null), pieces.Length / 2, "and of the outline round it");
            Bounds bounds = hull.bounds;
            bounds.Expand(0.01f);
            Assert.IsTrue(pieces.All(p => bounds.Contains(p.Anchor)), "all within the picture");
            // No gaps and no overlaps: their areas add up to the picture's.
            Vector2 size = hull.rect.size / hull.pixelsPerUnit;
            float area = size.x * size.y, cut = pieces.Sum(p => Area(p.Body.vertices, p.Body.triangles));
            Assert.AreEqual(area, cut, area * 0.02f);
            yield break;
        }

        [UnityTest]
        public IEnumerator APicture_IsCutOnce_AndCutAgainIfAChangeOfSceneUnloadedThePieces()
        {
            Sprite hull = KingVegaPrefab().transform.Find("Giant/Visual").GetComponent<SpriteRenderer>().sprite;
            SpriteCuts.Piece[] first = SpriteCuts.Cut(hull, null, 12);
            Assert.AreSame(first, SpriteCuts.Cut(hull, null, 12), "kept, not cut again mid-fight");
            yield return SceneManager.LoadSceneAsync(GameScenes.Level);
            yield return Resources.UnloadUnusedAssets();
            Assert.IsTrue(SpriteCuts.Cut(hull, null, 12).All(p => p.Body != null), "usable after the change of scene");
        }

        static int ShatterKitMax() => Mathf.Max(30, Object.FindAnyObjectByType<Shatter>().Config.maxPieces);

        static float Area(Vector2[] vertices, ushort[] triangles)
        {
            float sum = 0f;
            for (int i = 0; i < triangles.Length; i += 3)
            {
                Vector2 a = vertices[triangles[i]], b = vertices[triangles[i + 1]], c = vertices[triangles[i + 2]];
                sum += Mathf.Abs((b.x - a.x) * (c.y - a.y) - (c.x - a.x) * (b.y - a.y)) * 0.5f;
            }
            return sum;
        }

        [UnityTest]
        public IEnumerator WinningTheLastFight_PlaysTheEndingFilm_ToTheEnd()
        {
            LevelProgress.Current = LevelProgress.BossTest;
            yield return SceneManager.LoadSceneAsync(GameScenes.Level);
            _director = Object.FindAnyObjectByType<LevelDirector>();
            _spawner = Object.FindAnyObjectByType<EnemySpawner>();
            _player = Object.FindAnyObjectByType<PlayerHealth>();
            yield return null;
            Assert.IsTrue(_director.IsFinale, "King Vega's fight is the last");
            _player.Invulnerable = true;
            Time.timeScale = 4f;
            yield return WaitUntil(() => _spawner.Alive.Any(e => e.GetComponent<BossBrain>() != null), 60f);
            Enemy boss = _spawner.Alive.First(e => e.GetComponent<BossBrain>() != null);
            for (int i = 0; i < 10 && boss.gameObject.activeSelf; i++)
            {
                boss.TakeDamage(boss.MaxHitPoints, boss.transform.position);
                yield return null;
            }
            yield return WaitUntil(() => SceneManager.GetActiveScene().name == GameScenes.Ending,
                _director.Level.completeDelay + 4f);
            Assert.AreEqual(GameScenes.Ending, SceneManager.GetActiveScene().name, "the ending film follows");

            var film = Object.FindAnyObjectByType<EndingDirector>();
            Time.timeScale = 8f;
            yield return WaitUntil(() => film.AtEnd, 60f); // game seconds
            Assert.IsTrue(film.AtEnd, "it plays through to THE END");
            Assert.Greater(film.Time, 40f, "the whole film, not skipped");
        }

        [UnityTest]
        public IEnumerator EndingFilm_AKeyPress_SkipsToTheEnd_ThenBackToTheTitle()
        {
            yield return SceneManager.LoadSceneAsync(GameScenes.Ending);
            var film = Object.FindAnyObjectByType<EndingDirector>();
            yield return new WaitForSeconds(2f);
            film.Skip();
            yield return WaitUntil(() => film.AtEnd, 3f);
            Assert.IsTrue(film.AtEnd, "straight to THE END");
            Assert.Less(film.Time, 10f);
            film.Skip();
            yield return WaitUntil(() => SceneManager.GetActiveScene().name == GameScenes.Title, 5f);
            Assert.AreEqual(GameScenes.Title, SceneManager.GetActiveScene().name);
        }
    }
}
