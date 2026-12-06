using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Game.Tests.PlayMode
{
    /// <summary>The Sector 4 enemies (revenants, webs, decoys, bone snakes...) and Queen Mireth.</summary>
    public class SectorFourTests
    {
        PlayerHealth _player;
        EnemySpawner _spawner;
        LevelDirector _director;
        Pools _pools;
        int _savedUnlocked;

        [UnitySetUp]
        public IEnumerator LoadLevel()
        {
            _savedUnlocked = PlayerPrefs.GetInt(LevelProgress.UnlockedKey, 1);
            Profile.Clear();
            LevelProgress.Current = 0;
            yield return SceneManager.LoadSceneAsync("Level");
            _player = Object.FindAnyObjectByType<PlayerHealth>();
            _spawner = Object.FindAnyObjectByType<EnemySpawner>();
            _director = Object.FindAnyObjectByType<LevelDirector>();
            _pools = Object.FindAnyObjectByType<Pools>();
            yield return null;
            // An empty level, so that only what a test spawns is there; the ship holds its fire.
            var empty = ScriptableObject.CreateInstance<LevelDefinition>();
            empty.waves = new[] { new LevelDefinition.Wave { time = 1000f, enemy = Prefab("EnemyWisp"), count = 1 } };
            _director.Load(empty);
            _player.GetComponent<PlayerWeapon>().enabled = false;
            _player.Invulnerable = true;
        }

        [TearDown]
        public void RestoreProgress()
        {
            LevelProgress.Current = 0;
            PlayerPrefs.SetInt(LevelProgress.UnlockedKey, _savedUnlocked);
        }

        Enemy Prefab(string name) =>
            _director.Catalog.levels.SelectMany(l => l.waves).First(w => w.enemy.name == name).enemy;

        Enemy Spawn(string name, float x, float y) => _spawner.Spawn(Prefab(name), new Vector2(x, y));

        int Alive(Enemy prefab) => _spawner.Alive.Count(e => e.name.StartsWith(prefab.name + "("));

        static IEnumerator WaitUntil(System.Func<bool> done, float seconds)
        {
            float deadline = Time.time + seconds;
            while (!done() && Time.time < deadline) yield return null;
        }

        static Bullet[] Hostile() => Object.FindObjectsByType<Bullet>()
            .Where(b => b.Hostile && b.gameObject.activeInHierarchy).ToArray();

        static void Destroy(Enemy enemy) => enemy.TakeDamage(enemy.HitPoints, enemy.transform.position);

        /// <summary>One of the ship's own shots, fired straight up from <paramref name="from"/>.</summary>
        void ShootUp(Vector2 from)
        {
            Bullet prefab = Resources.FindObjectsOfTypeAll<Bullet>().First(b => !b.Hostile && b.name == "PlayerBullet");
            Pool<Bullet> pool = _pools.For(prefab);
            pool.Get(from).Launch(Vector2.up * 20f, 1f, pool.ReleaseAction);
        }

        [UnityTest]
        public IEnumerator Hound_Destroyed_RisesOnceAsAGhost_ThatCannotBeHitUntilItIsThere()
        {
            _player.transform.position = new Vector3(6f, -11f, 0f);
            Enemy hound = Spawn("EnemyHound", 0f, 9f);
            Enemy ghostPrefab = hound.GetComponent<SplitOnDeath>().Config.piece;
            yield return null;
            Destroy(hound);
            yield return null;
            Enemy ghost = _spawner.Alive.Single(e => e.name.StartsWith(ghostPrefab.name + "("));
            var rise = ghost.GetComponent<Materialise>();
            Assert.IsFalse(rise.IsSolid, "it fades in first");
            Assert.Less(Vector2.Distance(ghost.transform.position, new Vector2(0f, 9f)), 0.6f, "where the hound fell");

            float health = ghost.HitPoints;
            ShootUp((Vector2)ghost.transform.position + Vector2.down * 2f);
            yield return new WaitForSeconds(0.2f);
            Assert.AreEqual(health, ghost.HitPoints, "shots pass through while it fades in");

            yield return WaitUntil(() => rise.IsSolid, 2f);
            Assert.IsTrue(rise.IsSolid, "then it is there");
            yield return new WaitForSeconds(0.6f);
            Assert.Less(ghost.transform.position.y, 8.5f, "and lunges at the ship");

            Destroy(ghost);
            yield return null;
            Assert.AreEqual(0, Alive(ghostPrefab), "it does not rise a second time");
        }

        [UnityTest]
        public IEnumerator Weaver_SpinsAWeb_ThatSlowsTheShip_AndStaysAfterIt()
        {
            _player.transform.position = new Vector3(0f, -12f, 0f);
            Enemy weaver = Spawn("EnemyWeaver", -3f, 14f);
            var spinner = weaver.GetComponent<WebSpinner>();
            Assert.Less(weaver.transform.position.x, -8f, "it comes in from the left");
            yield return WaitUntil(() => weaver.transform.position.x > 1f, 8f);
            WebStrand strand = spinner.Strand;
            Assert.IsNotNull(strand);
            Assert.Greater(Vector2.Distance(strand.From, strand.To), 8f, "the strand reaches back to where it came in");

            var slow = _player.GetComponent<ShipSlow>();
            var movement = _player.GetComponent<PlayerMovement>();
            Assert.IsFalse(slow.IsSlowed);
            Vector2 start = _player.transform.position;
            movement.Move(Vector2.right, 0.1f);
            float free = Vector2.Distance(start, _player.transform.position);

            _player.transform.position = Vector2.Lerp(strand.From, strand.To, 0.4f);
            yield return null;
            Assert.IsTrue(slow.IsSlowed, "caught in the web");
            start = _player.transform.position;
            movement.Move(Vector2.right, 0.1f);
            Assert.AreEqual(free * spinner.Config.slowFactor, Vector2.Distance(start, _player.transform.position),
                free * 0.05f, "slower");

            _player.transform.position = new Vector3(0f, -12f, 0f);
            yield return new WaitForSeconds(1.2f);
            Assert.IsFalse(slow.IsSlowed, "free again soon after leaving it");

            Destroy(weaver);
            yield return new WaitForSeconds(1f);
            Assert.IsTrue(strand.gameObject.activeInHierarchy, "the web stays after the Weaver is gone");
            yield return WaitUntil(() => !strand.gameObject.activeInHierarchy, 8f);
            Assert.IsFalse(strand.gameObject.activeInHierarchy, "then fades away");
        }

        [UnityTest]
        public IEnumerator Mirage_FliesWithTwoCopies_OnlyTheRealOneIsHurt_AndAllThreeFire()
        {
            _player.transform.position = new Vector3(0f, -11f, 0f);
            Enemy mirage = Spawn("EnemyMirage", 0f, 14f);
            var copies = mirage.GetComponent<MirageCopies>();
            var hold = mirage.GetComponent<HoverMovement>();
            float[] xs = copies.Copies.Select(c => c.position.x).Append(mirage.transform.position.x).OrderBy(x => x)
                .ToArray();
            float spacing = copies.Config.spacing;
            Assert.AreEqual(spacing, xs[1] - xs[0], 0.01f, "three in a row");
            Assert.AreEqual(spacing, xs[2] - xs[1], 0.01f);
            Assert.AreEqual(0f, xs[1], 0.01f, "centred where the wave put it");

            yield return WaitUntil(() => hold.IsHolding, 8f);
            float health = mirage.HitPoints;
            ShootUp((Vector2)copies.Copies[0].position + Vector2.down * 3f);
            yield return new WaitForSeconds(0.3f);
            Assert.AreEqual(health, mirage.HitPoints, "shots pass through a copy");
            ShootUp((Vector2)mirage.transform.position + Vector2.down * 3f);
            yield return new WaitForSeconds(0.3f);
            Assert.Less(mirage.HitPoints, health, "the real one is hurt");

            var shooter = mirage.GetComponent<EnemyShooter>();
            bool fired = false;
            shooter.Fired += () => fired = true;
            yield return WaitUntil(() => fired, 6f);
            Assert.IsTrue(fired);
            float row = mirage.transform.position.y;
            Assert.AreEqual(3 * mirage.Config.bulletCount,
                Hostile().Count(b => Mathf.Abs(b.transform.position.y - row) < 1f), "the copies fire with it");

            Transform copy = copies.Copies[0];
            Destroy(mirage);
            yield return null;
            Assert.IsFalse(copy.gameObject.activeInHierarchy, "the copies vanish with it");
        }

        static Bullet[] Pieces() => Hostile().Where(b => b.name.StartsWith("EnemyPiece")).ToArray();

        static Vector2 Middle(Bullet[] pieces) =>
            pieces.Aggregate(Vector2.zero, (sum, b) => sum + (Vector2)b.transform.position) / pieces.Length;

        [UnityTest]
        public IEnumerator Slinger_ThrowsASmallDisk_ThatBurstsIntoFourPieces_FlyingOffInAnX_WhereTheShipWas()
        {
            Vector2 aimedAt = new(-2f, -6f);
            _player.transform.position = aimedAt;
            Enemy slinger = Spawn("EnemySlinger", 0f, 14f);
            var thrower = slinger.GetComponent<DiskThrower>();
            bool thrown = false;
            thrower.Thrown += () => thrown = true;
            yield return WaitUntil(() => thrown, 10f);
            Assert.IsTrue(thrown, "it throws");
            Bullet disk = Hostile().Single(b => b.GetComponent<DiskSplit>() != null);
            Assert.Less(disk.transform.localScale.x, 1f, "a small disk");
            // Out of the way: the disk flies on to where the ship was.
            _player.transform.position = new Vector3(5f, -11f, 0f);

            yield return WaitUntil(() => Pieces().Length > 0, 4f);
            Assert.IsFalse(disk.gameObject.activeInHierarchy, "the disk is gone");
            Bullet[] pieces = Pieces();
            Assert.AreEqual(4, pieces.Length, "four pieces");
            Assert.Less(Vector2.Distance(Middle(pieces), aimedAt), 0.6f, "around where the ship was");
            foreach (Bullet piece in pieces)
            {
                Vector2 v = piece.Velocity;
                Assert.Greater(v.magnitude, 1f, "it flies off");
                Assert.AreEqual(Mathf.Abs(v.x), Mathf.Abs(v.y), 0.05f, "in an X");
            }
            Assert.AreEqual(4, pieces.Select(b => Mathf.Sign(b.Velocity.x) + 3f * Mathf.Sign(b.Velocity.y)).Distinct().Count(),
                "each its own way");
        }

        [UnityTest]
        public IEnumerator Disk_ThatHitsTheShip_DoesNotBurst()
        {
            _player.transform.position = new Vector3(0f, -6f, 0f);
            _player.Invulnerable = false;
            int health = _player.Current;
            Enemy slinger = Spawn("EnemySlinger", 0f, 14f);
            bool thrown = false;
            slinger.GetComponent<DiskThrower>().Thrown += () => thrown = true;
            yield return WaitUntil(() => thrown, 10f);
            slinger.GetComponent<DiskThrower>().enabled = false;
            yield return WaitUntil(() => _player.Current < health, 4f);
            Assert.Less(_player.Current, health, "the disk hits the ship standing still");
            yield return new WaitForSeconds(0.5f);
            Assert.AreEqual(0, Pieces().Length, "and does not burst");
        }

        [UnityTest]
        public IEnumerator Harrower_CrossesHigh_BombingDownToTheShipsHeight_InPluses()
        {
            const float shipY = -8f;
            _player.transform.position = new Vector3(0f, shipY, 0f);
            Enemy harrower = Spawn("EnemyHarrower", -3f, 14f);
            Assert.Less(harrower.transform.position.x, -8f, "it comes in from the left");
            Assert.Greater(harrower.transform.position.y, 5f, "high up");
            var thrower = harrower.GetComponent<DiskThrower>();
            var throwsAt = new System.Collections.Generic.List<float>();
            thrower.Thrown += () => throwsAt.Add(harrower.transform.position.x);
            yield return WaitUntil(() => throwsAt.Count >= 2, 10f);
            Assert.GreaterOrEqual(throwsAt.Count, 2, "a run of throws");
            Assert.Greater(throwsAt[1], throwsAt[0], "along its path");
            Assert.LessOrEqual(Mathf.Abs(throwsAt[0]), thrower.Config.throwWithinX + 0.01f, "not from off screen");

            // The first disk bursts before the second one does.
            yield return WaitUntil(() => Pieces().Length >= 4, 3f);
            Bullet[] first = Pieces();
            Assert.AreEqual(4, first.Length);
            Vector2 middle = Middle(first);
            Assert.AreEqual(shipY, middle.y, 0.5f, "at the ship's height");
            Assert.AreEqual(throwsAt[0], middle.x, 0.5f, "straight below where it was thrown");
            Assert.AreEqual(2, first.Count(b => Mathf.Abs(b.Velocity.x) < 0.01f), "a +: two up and down");
            Assert.AreEqual(2, first.Count(b => Mathf.Abs(b.Velocity.y) < 0.01f), "and two left and right");
        }

        static float AngleOf(Vector2 v) => Mathf.Atan2(v.y, v.x) * Mathf.Rad2Deg;

        [UnityTest]
        public IEnumerator Banshee_WailsARing_WithAGap_ThatOpensOffToOneSideOfTheShip()
        {
            _player.transform.position = new Vector3(0f, -11f, 0f);
            Enemy banshee = Spawn("EnemyBanshee", 0f, 14f);
            var wail = banshee.GetComponent<RingWail>();
            int rings = 0;
            wail.Wailed += () => rings++;
            yield return WaitUntil(() => rings >= 1, 12f);
            Assert.GreaterOrEqual(rings, 1, "it wails");
            yield return null;
            Vector2 from = banshee.transform.position;
            Bullet[] shots = Hostile().Where(b => Vector2.Distance(b.transform.position, from) < 1.2f).ToArray();
            WailConfig config = wail.Config;
            Assert.Less(shots.Length, config.bullets, "bullets are missing from the ring");
            Assert.GreaterOrEqual(shots.Length, config.bullets - 5, "but only the gap's worth");

            // The widest hole between neighbouring shots is the gap; its middle is off to one side of the ship.
            float[] angles = shots.Select(b => AngleOf(b.Velocity)).OrderBy(a => a).ToArray();
            float widest = 0f, middle = 0f;
            for (int i = 0; i < angles.Length; i++)
            {
                float next = i + 1 < angles.Length ? angles[i + 1] : angles[0] + 360f;
                if (next - angles[i] <= widest) continue;
                widest = next - angles[i];
                middle = angles[i] + widest * 0.5f;
            }
            Assert.GreaterOrEqual(widest, config.gapDegrees * 0.9f, "a gap the ship fits through");
            float toShip = AngleOf((Vector2)_player.transform.position - from);
            float off = Mathf.Abs(Mathf.DeltaAngle(middle, toShip));
            Assert.Greater(off, 8f, "not straight at the ship");
            Assert.Less(off, config.gapOffset + 25f, "but near it");
        }

        [UnityTest]
        public IEnumerator Derelict_SleepsUntilTheShipComesNear_ThenWakesAndFiresRings()
        {
            _player.transform.position = new Vector3(6f, -12f, 0f);
            Enemy derelict = Spawn("EnemyDerelict", -5f, 10f);
            var wreck = derelict.GetComponent<WreckWake>();
            bool fired = false;
            wreck.Fired += () => fired = true;
            yield return new WaitForSeconds(1.5f);
            Assert.IsTrue(wreck.IsAsleep, "far from the ship it sleeps");
            Assert.IsTrue(derelict.transform.Find("Dim").gameObject.activeSelf, "dark");
            Assert.AreEqual(0, Hostile().Length);

            _player.transform.position = derelict.transform.position + Vector3.down * 3f;
            yield return WaitUntil(() => fired, wreck.Config.wakeTime + 1f);
            Assert.IsTrue(fired, "it wakes and fires");
            Assert.IsFalse(wreck.IsAsleep);
            Assert.IsFalse(derelict.transform.Find("Dim").gameObject.activeSelf, "and lights up");
            yield return null;
            Assert.GreaterOrEqual(Hostile().Length, wreck.Config.bullets, "a ring");
        }

        [UnityTest]
        public IEnumerator Widowling_DropsOnAThreadOverTheShip_HangsFiring_ThenClimbsAway()
        {
            _player.transform.position = new Vector3(3f, -10f, 0f);
            Enemy widowling = Spawn("EnemyWidowling", 0f, 15f);
            var drop = widowling.GetComponent<ThreadDrop>();
            var shooter = widowling.GetComponent<EnemyShooter>();
            bool fired = false;
            shooter.Fired += () => fired = true;
            Assert.AreEqual(3f, widowling.transform.position.x, 0.01f, "over the ship");
            yield return WaitUntil(() => drop.IsHolding, 4f);
            Assert.IsTrue(drop.IsHolding, "it drops and hangs");
            float y = widowling.transform.position.y;
            Assert.GreaterOrEqual(y, drop.Config.stopHeight.x - 0.01f);
            Assert.LessOrEqual(y, drop.Config.stopHeight.y + 0.01f);
            yield return null;
            var thread = widowling.transform.Find("Thread").GetComponent<SpriteRenderer>();
            Assert.AreEqual(drop.Config.anchorHeight - y, thread.size.x, 0.05f, "the thread reaches the top");

            yield return WaitUntil(() => drop.IsClimbing, drop.Config.hangTime + 1f);
            Assert.IsTrue(fired, "it fired while it hung");
            Assert.IsTrue(drop.IsClimbing, "then it climbs");
            yield return WaitUntil(() => !widowling.gameObject.activeInHierarchy, 4f);
            Assert.IsFalse(widowling.gameObject.activeInHierarchy, "and is gone");
        }

        [UnityTest]
        public IEnumerator Hexer_SetsACurseOrb_ThatFollowsTheShip_AndCanBeShotDown()
        {
            _player.transform.position = new Vector3(0f, -11f, 0f);
            Enemy hexer = Spawn("EnemyHexer", 0f, 14f);
            Enemy orbPrefab = hexer.GetComponent<MineLayer>().Config.mine;
            yield return WaitUntil(() => Alive(orbPrefab) > 0, 10f);
            Enemy orb = _spawner.Alive.First(e => e.name.StartsWith(orbPrefab.name + "("));
            var homing = orb.GetComponent<HomingMovement>();
            Assert.IsNotNull(homing);
            // Lead it: the ship goes to the right, and the orb turns that way.
            _player.transform.position = new Vector3(6f, -11f, 0f);
            yield return new WaitForSeconds(1.2f);
            Assert.Greater(homing.Heading.x, 0.15f, "it turns towards the ship");

            hexer.GetComponent<MineLayer>().enabled = false;
            Vector2 at = orb.transform.position;
            for (int i = 0; i < 5 && orb.gameObject.activeInHierarchy; i++)
            {
                ShootUp((Vector2)orb.transform.position + Vector2.down * 2f);
                yield return new WaitForSeconds(0.12f);
            }
            Assert.IsFalse(orb.gameObject.activeInHierarchy, "it can be shot down");
            Assert.AreEqual(0, Hostile().Count(b => Vector2.Distance(b.transform.position, at) < 3f), "without bursting");
        }

        [UnityTest]
        public IEnumerator CurseOrb_LeftAlone_BurstsIntoARing()
        {
            _player.transform.position = new Vector3(6f, -12f, 0f);
            Enemy orbPrefab = Prefab("EnemyHexer").GetComponent<MineLayer>().Config.mine;
            Enemy orb = _spawner.Spawn(orbPrefab, new Vector2(-4f, 8f));
            MineConfig fuse = orb.GetComponent<MineFuse>().Config;
            yield return WaitUntil(() => !orb.gameObject.activeInHierarchy, fuse.fuse + 1f);
            Assert.IsFalse(orb.gameObject.activeInHierarchy);
            Assert.GreaterOrEqual(Hostile().Length, fuse.bullets, "a ring of shots");
        }

        [UnityTest]
        public IEnumerator Gravecaller_RaisesWhatDiesNearIt_Once_AndOnlyWhileItLives()
        {
            _player.transform.position = new Vector3(6f, -12f, 0f);
            Enemy gravecaller = Spawn("EnemyGravecaller", 0f, 14f);
            Enemy ghost = gravecaller.GetComponent<Necromancy>().Config.ghost;
            float radius = gravecaller.GetComponent<Necromancy>().Config.radius;
            yield return WaitUntil(() => gravecaller.GetComponent<HoverMovement>().IsHolding, 6f);
            Vector2 at = gravecaller.transform.position;

            Enemy wisp = _spawner.Spawn(Prefab("EnemyWisp"), at + new Vector2(1f, -2f));
            Destroy(wisp);
            yield return null;
            Assert.AreEqual(1, Alive(ghost), "what dies inside its reach rises");
            Enemy risen = _spawner.Alive.Single(e => e.name.StartsWith(ghost.name + "("));
            Assert.IsFalse(risen.GetComponent<Materialise>().IsSolid, "fading in");

            Enemy far = _spawner.Spawn(Prefab("EnemyWisp"), at + new Vector2(radius + 2f, -3f));
            Destroy(far);
            yield return null;
            Assert.AreEqual(1, Alive(ghost), "what dies outside it does not");

            Destroy(risen);
            yield return null;
            Assert.AreEqual(0, Alive(ghost), "a ghost does not rise again");

            Destroy(gravecaller);
            Enemy late = _spawner.Spawn(Prefab("EnemyWisp"), at + new Vector2(1f, -2f));
            Destroy(late);
            yield return null;
            Assert.AreEqual(0, Alive(ghost), "with the Gravecaller gone, nothing rises");
        }

        [UnityTest]
        public IEnumerator Ossuary_LaunchesWisps_AndItsPiecesRiseAsWraiths()
        {
            _player.transform.position = new Vector3(6f, -12f, 0f);
            Enemy ossuary = Spawn("EnemyOssuary", 0f, 14f);
            var launcher = ossuary.GetComponent<Launcher>();
            Enemy wisp = launcher.Config.launched;
            bool launched = false;
            launcher.Launched += () => launched = true;
            yield return WaitUntil(() => launched, 10f);
            Assert.IsTrue(launched, "it launches");
            Assert.GreaterOrEqual(Alive(wisp), launcher.Config.perLaunch, "Wisps from its bay");

            SplitConfig rise = ossuary.GetComponent<SplitOnDeath>().Config;
            Destroy(ossuary);
            yield return null;
            Assert.AreEqual(rise.count, Alive(rise.piece), "three revenants rise");
            Assert.IsTrue(_spawner.Alive.Where(e => e.name.StartsWith(rise.piece.name + "("))
                .All(e => !e.GetComponent<Materialise>().IsSolid), "fading in");
        }

        [UnityTest]
        public IEnumerator BoneSnake_IsAHeadAndATrainOfWagons()
        {
            LevelDefinition level16 = _director.Catalog.levels[15];
            LevelDefinition.Wave[] snake = level16.waves.Where(w => w.enemy.name.StartsWith("EnemyBone"))
                .OrderBy(w => w.time).Take(2).ToArray();
            Assert.IsTrue(snake[0].enemy.name.StartsWith("EnemyBoneHead"));
            Assert.IsTrue(snake[1].enemy.name.StartsWith("EnemyBoneLink"));
            Assert.GreaterOrEqual(snake[1].count, 14);
            Enemy head = _spawner.Spawn(snake[0].enemy, new Vector2(-3f, 14f));
            yield return new WaitForSeconds(1f);
            Assert.IsTrue(head.gameObject.activeInHierarchy);
            Assert.Less(head.transform.position.y, 14f, "it follows its path down");
        }

        // ------------------------------------------------------------------------------------------ Queen Mireth

        /// <summary>Mireth, flown in and fighting, with the ship below her at <paramref name="shipX"/>.</summary>
        IEnumerator SpawnMireth(float shipX, System.Action<BossBrain> ready)
        {
            _player.Invulnerable = true;
            _player.transform.position = new Vector3(shipX, -10f, 0f);
            var boss = Spawn("BossMireth", 0f, 14f).GetComponent<BossBrain>();
            yield return WaitUntil(() => boss.Engaged, 12f);
            Assert.IsTrue(boss.Engaged, "she comes in");
            ready(boss);
        }

        static WebStrand[] Strands() => Object.FindObjectsByType<WebStrand>().Where(s => s.gameObject.activeInHierarchy)
            .ToArray();

        [UnityTest]
        public IEnumerator Mireth_WebsTheShipIn_ThenCrossesOverIt_MarksTheColumn_DropsLow_FiresRings_AndClimbsBack()
        {
            BossBrain boss = null;
            yield return SpawnMireth(3f, b => boss = b);
            var descent = boss.GetComponent<BossDescent>();
            var column = boss.GetComponent<ColumnWarning>();
            Assert.IsTrue(boss.CoreExposed, "no parts, no mist yet: she can be hit");

            // Her first attack: a fan of web strands from her mouth, reaching down past the ship.
            yield return WaitUntil(() => Strands().Length >= 4, 4f);
            WebStrand[] webs = Strands();
            Assert.GreaterOrEqual(webs.Length, 4, "a fan of strands");
            Assert.IsTrue(webs.All(w => w.From.y > 4f && w.To.y < -8f), "from her, down past the ship");

            // Then she crosses over the ship and marks the column she will drop down.
            yield return WaitUntil(() => column.Active, 10f);
            Assert.IsTrue(column.Active, "the column is marked first");
            Assert.IsTrue(boss.Steered, "she moves on her own now");
            Assert.AreEqual(3f, boss.transform.position.x, 0.3f, "right over the ship");
            Assert.IsTrue(column.Contains(_player.transform.position, 0f), "the ship is in the marked column");
            Assert.Greater(boss.transform.position.y, 7f);

            int lowVolleys = 0;
            System.Action counted = () => { if (descent.Low) lowVolleys++; };
            _spawner.ShotFired += counted;
            yield return WaitUntil(() => descent.Low, 4f);
            Assert.IsTrue(descent.Low, "she drops");
            Assert.Less(boss.transform.position.y, 1f, "into the middle of the screen");
            Assert.IsFalse(column.Active, "the mark is gone once she is down");

            yield return WaitUntil(() => !boss.Steered, 8f);
            _spawner.ShotFired -= counted;
            Assert.AreEqual(boss.Config.phases[0].attacks.First(a => a.kind == BossAttackKind.Descend).volleys, lowVolleys,
                "her rings, all while she hangs low");
            Assert.IsFalse(boss.Steered, "she climbs back");
            Assert.AreEqual(boss.Config.hoverHeight, boss.transform.position.y, 0.05f, "to where she hangs");
        }

        [UnityTest]
        public IEnumerator Mireth_Wounded_HidesInMist_AmongTwoCopies_ThatFireWithHer_AndFadeBeforeSheDrops()
        {
            BossBrain boss = null;
            yield return SpawnMireth(0f, b => boss = b);
            var decoys = boss.GetComponent<BossDecoys>();
            var descent = boss.GetComponent<BossDescent>();
            Assert.IsFalse(decoys.Shown(0) || decoys.Shown(1), "no copies before she is hurt");

            Enemy body = boss.GetComponent<Enemy>();
            body.TakeDamage(body.MaxHitPoints * 0.4f, body.transform.position);
            yield return WaitUntil(() => boss.Phase == 1, 15f);
            Assert.AreEqual(1, boss.Phase, "the mist phase");
            Assert.IsTrue(Object.FindObjectsByType<Pickup>(FindObjectsSortMode.None).Any(p => p.Kind == PickupKind.Power),
                "a new phase drops power: she has no parts to break");

            yield return WaitUntil(() => decoys.Sealed, 4f);
            Assert.IsTrue(decoys.Sealed, "into the mist");
            Assert.IsFalse(boss.CoreExposed, "she cannot be hit in the mist");
            yield return WaitUntil(() => !decoys.Sealed, 4f);
            Assert.IsTrue(boss.CoreExposed, "out of it, she can");
            Assert.IsTrue(decoys.Shown(0) && decoys.Shown(1), "two copies");
            float[] xs = { boss.AnchorX, decoys.Copies[0].position.x - (boss.transform.position.x - boss.AnchorX),
                decoys.Copies[1].position.x - (boss.transform.position.x - boss.AnchorX) };
            CollectionAssert.AreEquivalent(decoys.Config.spots, xs.Select(x => Mathf.Round(x * 10f) / 10f).ToArray(),
                "one at each hanging spot");
            Assert.IsTrue(decoys.Copies.All(c => c.GetComponentInChildren<Collider2D>() == null), "shots pass through");

            // The copies fire with her: shots appear at each copy's mouth.
            Vector2 mouth = boss.Config.phases[1].attacks[1].muzzles[0];
            var seen = new bool[2];
            for (float t = 0f; t < 5f && !(seen[0] && seen[1]); t += Time.deltaTime)
            {
                foreach (Bullet b in Hostile())
                    for (int i = 0; i < 2; i++)
                        if (Vector2.Distance(b.transform.position, (Vector2)decoys.Copies[i].position + mouth) < 1.2f)
                            seen[i] = true;
                yield return null;
            }
            Assert.IsTrue(seen[0] && seen[1], "both copies fire");

            // Before she drops, the copies fade: the one coming down is always the real one.
            yield return WaitUntil(() => descent.Low, 25f);
            Assert.IsTrue(descent.Low, "she drops in this phase too");
            Assert.IsFalse(decoys.Shown(0) || decoys.Shown(1), "alone when she comes down");
        }
    }
}
