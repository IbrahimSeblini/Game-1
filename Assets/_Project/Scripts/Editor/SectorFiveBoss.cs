using UnityEditor;
using UnityEngine;
using static Game.EditorTools.LevelBuilder;
using static Game.EditorTools.SectorOne;
using Wave = Game.LevelDefinition.Wave;

namespace Game.EditorTools
{
    /// <summary>
    /// Admiral Blaki (owner's drawing), the boss of Sector 5, and level 25 that leads to him. His flagship is a pink
    /// saucer: its two big hangar holes launch his whole fleet, the small ports round the rim fire broadsides that close
    /// on the ship, and the gun hub underneath has three long guns (bullets), two short laser cannons that can be shot
    /// off, and the red core, his weak point. His own tractor beam drags the ship up into the guns.
    /// </summary>
    public static partial class SectorFive
    {
        // Final art (owner's pick F2, 512 px). Points are measured on it, in pixels from the top left; drawn BlakiScale
        // times its size, so the disk is about 11 units wide.
        const string BlakiPicture = "boss_blaki";
        const float BlakiScale = 1.2f, BlakiPictureCentre = 256f;
        const float BlakiHover = 8.2f;

        static Vector2 OnBlaki(float px, float py) =>
            new Vector2(px - BlakiPictureCentre, BlakiPictureCentre - py) * (BlakiScale / ProceduralArt.PixelsPerUnit);

        /// <summary>The red core of the gun hub: the weak point, always open (the cannons are guns, not shields).</summary>
        static Vector2 BlakiCore => OnBlaki(256f, 421f);
        const float BlakiCoreRadius = 0.6f;
        // The bullet guns: the big barrel in the middle and the red-tipped one on each side of the hub.
        static Vector2[] LongGuns => new[] { OnBlaki(168f, 440f), OnBlaki(256f, 499f), OnBlaki(344f, 440f) };
        static Vector2[] LaserCannons => new[] { OnBlaki(203f, 452f), OnBlaki(308f, 452f) };
        static Vector2[] Hangars => new[] { OnBlaki(107f, 346f), OnBlaki(405f, 346f) };
        static Vector2[] HangarLeft => new[] { Hangars[0] };
        static Vector2[] HangarRight => new[] { Hangars[1] };
        /// <summary>The small black ports round the rim (owner's drawing).</summary>
        static Vector2[] RimPorts => new[]
        {
            OnBlaki(74f, 259f), OnBlaki(91f, 293f), OnBlaki(170f, 347f), OnBlaki(194f, 353f), OnBlaki(219f, 359f),
            OnBlaki(293f, 358f), OnBlaki(318f, 353f), OnBlaki(342f, 347f), OnBlaki(421f, 293f), OnBlaki(437f, 259f)
        };
        /// <summary>The ring on the antenna mast (its very tip is off the top of the screen).</summary>
        static Vector2 AntennaRing => OnBlaki(256f, 92f);

        /// <summary>Where a Raptor launched from the left hangar starts its run (the right hangar mirrors it).</summary>
        static Vector2 HangarRunStart => new Vector2(0f, BlakiHover) + Hangars[0];

        static readonly Color CoreRed = Hex("#FF3B3B");
        const float CannonRadius = 0.5f, CannonMuzzle = 0.45f;

        static BossLook BlakiLook() => new()
        {
            Sprite = SectorTwo.Picture(BlakiPicture),
            Scale = BlakiScale,
            Core = BlakiCore,
            CoreRadius = BlakiCoreRadius,
            Warnings = new[] { LongGuns[0], LongGuns[1], LongGuns[2], Hangars[0], Hangars[1] },
            WarningSize = 1.4f,
            ExplosionScale = 5f,
            CoreColor = CoreRed,
            Wrecks = LaserCannons,
            WreckSize = 1.2f,
            Extra = BlakiKit
        };

        /// <summary>His tractor beam from the gun hub, and a red light blinking on the antenna mast.</summary>
        static void BlakiKit(GameObject go)
        {
            TractorConfig pull = Data<TractorConfig>("BlakiTractor", c =>
            {
                c.halfWidth = 3.2f; c.length = 24f; c.pullSpeed = 3.45f; c.warnAlpha = 0.35f; c.warnFlicker = 12f;
            });
            Sprite art = ProceduralArt.TractorCone("tractor_cone_blaki", pull.halfWidth, pull.length);
            GameObject picture = Child(go, "TractorCone", BlakiCore + new Vector2(0f, -pull.length / 2f));
            SpriteRenderer cone = AddSprite(picture, art, EnemyOrder - 3);
            cone.enabled = false;
            var tractor = go.AddComponent<BossTractor>();
            Set(tractor, ("config", pull), ("cone", cone));
            var settings = new SerializedObject(tractor);
            settings.FindProperty("emitter").vector2Value = BlakiCore;
            settings.ApplyModifiedPropertiesWithoutUndo();

            GameObject beacon = Child(go, "AntennaLight", AntennaRing);
            beacon.transform.localScale = Vector3.one * 0.9f;
            SpriteRenderer light = AddSprite(beacon, ProceduralArt.Glow("glow_antenna", 32, CoreRed), EnemyOrder + 1);
            Set(beacon.AddComponent<Flicker>(), ("targets", new[] { light }), ("amount", 0.8f), ("speed", 4f));
        }

        /// <summary>
        /// One short laser cannon of the gun hub (used twice): it can be shot off, and fires an orange laser down, which
        /// may sweep.
        /// </summary>
        static Enemy LaserCannon()
        {
            var config = Data<EnemyConfig>("BossBlakiCannon", c =>
            {
                c.hitPoints = 36; c.fallSpeed = 0f; c.contactDamage = 3; c.specialCharge = 0.1f; c.gold = 300;
                c.bulletPrefab = null;
            });
            const string name = "BossBlakiCannon";
            var go = new GameObject(name) { layer = EnemyShip };
            var circle = go.AddComponent<CircleCollider2D>();
            circle.isTrigger = true;
            circle.radius = CannonRadius;
            AddKinematicBody(go);
            var enemy = go.AddComponent<Enemy>();
            Set(enemy, ("config", config));
            var settings = new SerializedObject(enemy);
            settings.FindProperty("explosionScale").floatValue = 2.5f;
            settings.ApplyModifiedPropertiesWithoutUndo();

            GameObject mark = Child(go, "WeakPoint");
            mark.transform.localScale = Vector3.one * (CannonRadius * 2.4f);
            SpriteRenderer glow = AddSprite(mark, ProceduralArt.Glow("glow_cannon_blaki", 32, Hex("#FF8A1E")),
                EnemyOrder + 1);
            glow.color = new Color(1f, 1f, 1f, 0.45f);
            Set(go.AddComponent<Flicker>(), ("targets", new[] { glow }));

            GameObject warning = Child(go, "AttackWarning");
            warning.transform.localScale = Vector3.one * 1.6f;
            AddSprite(warning, ProceduralArt.Glow("glow_boss", 32, Hex("#FF7A1E")), EnemyOrder + 3);
            warning.SetActive(false);
            Set(go.AddComponent<BossPart>(), ("warning", warning));

            Sprite line = ProceduralArt.WarningColumn("warning_beam", SectorTwo.BeamHitWidth, SectorTwo.ColumnLength,
                SectorTwo.BeamTaper);
            Sprite[] frames = ProceduralArt.Beam("beam_saucer", SectorTwo.BeamPictureWidth, SectorTwo.ColumnLength, 6,
                SectorTwo.BeamTaper, 0f, new[] { "#FFF1D6", "#FF8A1E", "#8A2A00" });
            GameObject beam = SectorTwo.BeamObject(go, frames, SectorTwo.BeamHitWidth, CannonMuzzle);
            SectorTwo.Column(go, line, SectorTwo.BeamHitWidth / 2f, CannonMuzzle, beam);
            return SavePrefab(go, name).GetComponent<Enemy>();
        }

        static EnemyConfig BlakiBody() => Data<EnemyConfig>("BossBlaki", c =>
        {
            c.hitPoints = 480; c.fallSpeed = 0f; c.contactDamage = 3; c.specialCharge = 0f; c.gold = 4500;
            c.bulletPrefab = null;
        });

        /// <summary>
        /// Three phases; every Sector 5 saucer comes out of his hangars (owner). The Flagship: Disklets and Raptors,
        /// gun fans, sweeping lasers, broadsides from the rim. All hangars open (two thirds): the tractor beam, and
        /// Probes, Blinkers, Beamers, Hatchers and Tractors. Enraged (one third): faster, spirals under the tractor,
        /// and his heaviest ships: Bulwarks, Gates and Orbiters.
        /// </summary>
        static BossConfig BlakiAttacks(Cast c, Enemy cannon)
        {
            var core = new[] { BlakiCore };

            BossConfig.Attack Fan(int count, float angle, float speed, int volleys, float gap, float pause) => new()
            {
                kind = BossAttackKind.AimedFan, count = count, angle = angle, bulletSpeed = speed, volleys = volleys,
                volleyGap = gap, muzzles = LongGuns, telegraph = 0.55f, pauseAfter = pause
            };
            BossConfig.Attack Ring(int count, float twist, float speed, int volleys, float gap, float pause) => new()
            {
                kind = BossAttackKind.Ring, count = count, angle = twist, bulletSpeed = speed, volleys = volleys,
                volleyGap = gap, muzzles = core, telegraph = 0.55f, pauseAfter = pause
            };
            // One shot from every rim port, each aimed at the ship: they close in from all along the hull.
            BossConfig.Attack Broadside(float speed, int volleys, float gap, float pause) => new()
            {
                kind = BossAttackKind.AimedFan, count = 1, bulletSpeed = speed, volleys = volleys, volleyGap = gap,
                muzzles = RimPorts, telegraph = 0.6f, pauseAfter = pause
            };
            BossConfig.Attack Launch(Enemy what, Vector2[] from, int volleys, float gap, float pause) => new()
            {
                kind = BossAttackKind.Summon, count = 1, volleys = volleys, volleyGap = gap, muzzles = from,
                telegraph = 0.5f, pauseAfter = pause, summon = what
            };
            BossConfig.Attack Laser(int part, float from, float to, bool overlap, float pause) => new()
            {
                kind = BossAttackKind.Beam, part = part, count = 1, volleys = 1, telegraph = 1f, duration = 1.3f,
                sweepFrom = from, sweepTo = to, overlap = overlap, pauseAfter = pause
            };
            // Runs alongside the attacks after it.
            BossConfig.Attack Tractor(float warn, float pull) => new()
            {
                kind = BossAttackKind.Tractor, count = 1, volleys = 1, telegraph = warn, duration = pull, overlap = true
            };

            return Data<BossConfig>("BossBlakiAttacks", b =>
            {
                b.pilotName = "ADMIRAL BLAKI";
                b.machineName = "PINK DREADNOUGHT";
                b.entryHeight = 19.5f; b.hoverHeight = BlakiHover; b.entrySpeed = 2.5f;
                b.swayAmplitude = 1f; b.swayFrequency = 0.5f;
                b.parts = new[]
                {
                    new BossConfig.Part { enemy = cannon, offset = LaserCannons[0] },
                    new BossConfig.Part { enemy = cannon, offset = LaserCannons[1] }
                };
                b.partsArmourCore = false;
                b.bulletPrefab = c.Bullet; b.bulletDamage = 1; b.bulletPrewarm = 600; b.phaseChangePause = 1.4f;
                // Times level 25's fire rate (2.95): about 6 % faster than Mireth in level 20 (2.3 x 1.15).
                b.attackRate = 0.95f;
                b.blasts = 24; b.blastArea = new Vector2(4.5f, 3f); b.finalBlastScale = 5.5f;
                b.phases = new[]
                {
                    // The Flagship.
                    new BossConfig.Phase
                    {
                        fromHealth = 1f, maxPartsLeft = 2, moveScale = 1f, attacks = new[]
                        {
                            Launch(c.Disklet, Hangars, 3, 0.5f, 0.5f),
                            Fan(3, 20f, 4.6f, 3, 0.45f, 0.8f),
                            Laser(1, -22f, 12f, true, 0f),
                            Laser(2, 22f, -12f, false, 0.9f),
                            Broadside(4.2f, 1, 0f, 0.9f),
                            Launch(c.RaptorHangar, Hangars, 1, 0f, 0.8f),
                            Ring(14, 12f, 3.8f, 2, 0.6f, 1f)
                        }
                    },
                    // All hangars open: the tractor beam, and the middle of his fleet.
                    new BossConfig.Phase
                    {
                        fromHealth = 0.68f, maxPartsLeft = 2, moveScale = 1.15f,
                        shout = "ALL HANGARS OPEN!\nHIS WHOLE FLEET IS COMING!",
                        attacks = new[]
                        {
                            Tractor(0.9f, 2.2f),
                            Broadside(4.2f, 2, 0.7f, 0.7f),
                            Launch(c.Probe, Hangars, 2, 0.7f, 0.6f),
                            Fan(5, 40f, 4.6f, 2, 0.5f, 0.8f),
                            Launch(c.BeamerEscort, HangarLeft, 1, 0f, 0.6f),
                            Laser(1, -28f, 18f, true, 0f),
                            Laser(2, 28f, -18f, false, 0.8f),
                            Launch(c.Blinker, HangarRight, 1, 0f, 0.6f),
                            Launch(c.HatcherEscort, HangarLeft, 1, 0f, 0.6f),
                            Ring(12, 14f, 3.8f, 2, 0.6f, 0.8f),
                            Launch(c.TractorEscort, HangarRight, 1, 0f, 0.8f)
                        }
                    },
                    // Enraged: spirals while the tractor drags, and his heaviest ships.
                    new BossConfig.Phase
                    {
                        fromHealth = 0.35f, maxPartsLeft = 2, moveScale = 1.35f,
                        shout = "ADMIRAL BLAKI\nIS ENRAGED!",
                        attacks = new[]
                        {
                            Launch(c.BulwarkEscort, HangarLeft, 1, 0f, 0.4f),
                            Tractor(0.8f, 2.2f),
                            Ring(4, 19f, 4f, 10, 0.24f, 0.6f),
                            Launch(c.Gate, HangarLeft, 1, 0f, 0.6f),
                            Laser(1, -35f, 25f, true, 0f),
                            Laser(2, 35f, -25f, false, 0.7f),
                            Launch(c.OrbiterEscort, HangarRight, 1, 0f, 0.6f),
                            Broadside(4.4f, 2, 0.6f, 0.7f),
                            Fan(5, 50f, 4.6f, 2, 0.45f, 0.9f),
                            Launch(c.Disklet, Hangars, 2, 0.5f, 0.6f),
                            Launch(c.RaptorHangar, Hangars, 1, 0f, 0.8f)
                        }
                    }
                };
            });
        }

        static Enemy BlakiPrefab(Cast c) => BossPrefab("BossBlaki", BlakiLook(), BlakiBody(), BlakiAttacks(c, LaserCannon()));

        // ------------------------------------------------------------------------------------------ level 25

        static LevelDefinition.Difficulty Level25Difficulty => Hard(3.85f, 1.71f, 2.95f);
        static (float offence, float defence) Level25Strength => Built(4.4f, 2.3f);
        /// <summary>Blaki arrives at this time, after two and a half minutes of his whole fleet.</summary>
        const float BlakiTime = 150f;

        /// <summary>Level 25: every Sector 5 saucer and the convoys, thicker than ever, then Admiral Blaki.</summary>
        static Wave[] Level25Waves(Cast c, Pickup power, Pickup wingmen)
        {
            var w = new Waves();
            // A first half-minute to power up: Disklet swarms that drop power.
            w.Add(3, c.Disklet, 7, 0.42f, -0.5f, 0f, power);
            w.Add(9, c.Disklet, 7, 0.42f, 0.5f, 0f, power);
            w.Add(15, c.Probe, 3, 0.7f, -0.7f, 0.7f);
            w.Add(20, c.Disklet, 8, 0.4f, -0.4f, 0f, power);
            w.Add(26, c.RaptorStrafe, 3, 0.45f, 0.5f, 0f);
            w.Add(32, c.Beamer, 1, 0f, 0.3f, 0f, power);
            w.Add(38, c.Disklet, 8, 0.38f, -0.5f, 0f, wingmen);
            w.Add(43, c.Blinker, 1, 0f, 0f);
            w.Add(49, c.Hatcher, 1, 0f, 0.4f, 0f, power);
            w.Add(55, c.Tractor, 1, 0f, -0.3f);
            w.Add(60, c.Disklet, 9, 0.36f, 0.5f, 0f, power);
            w.Add(66, c.Gate, 1, 0f, -0.45f);
            w.Add(72, c.Orbiter, 1, 0f, 0.3f, 0f, power);
            w.Add(78, c.RaptorLoop, 3, 0.45f, -0.5f, 0f);
            w.Add(84, c.Bulwark, 1, 0f, -0.2f);
            w.Add(85, c.Disklet, 8, 0.36f, -0.3f, 0f, power);
            w.Add(92, c.Probe, 4, 0.5f, -0.7f, 0.47f);
            w.Add(98, c.Beamer, 1, 0f, -0.4f);
            w.Add(103, c.Disklet, 9, 0.34f, 0.5f, 0f, power);
            w.Add(109, c.Blinker, 1, 0f, 0f, 0f, wingmen);
            w.Add(114, c.RaptorDive, 3, 0.45f, 0.5f, 0f);
            w.Add(120, c.Hatcher, 1, 0f, -0.4f, 0f, power);
            w.Add(126, c.Gate, 1, 0f, -0.1f);
            w.Add(131, c.Disklet, 10, 0.32f, -0.5f, 0f, power);
            w.Add(137, c.Tractor, 1, 0f, 0.4f);
            w.Add(141, c.Disklet, 9, 0.32f, 0.5f, 0f, power);
            float[] side = { -0.5f, 0.5f };
            SectorThree.Serpent[] paths = { c.Arc, c.Zig, c.Hook, c.Low };
            // Fewer convoys than in levels 21-24: the boss level is shorter.
            for (int i = 0; i < 8; i++)
                SectorThree.Snake(w, 20f + i * 16f, paths[i % 4], side[i % 2], i % 3 == 1 ? power : null);
            w.Add(BlakiTime, c.Boss, 1, 0f, 0f);
            return w.ToArray();
        }

        static LevelDefinition Level25(Cast c, Pickup power, Pickup wingmen)
        {
            // Blaki has only two parts to break: each new phase drops a power item too, a way back for a weak ship.
            BossConfig blaki = c.Boss.GetComponent<BossBrain>().Config;
            blaki.partReward = power;
            blaki.phaseReward = power;
            EditorUtility.SetDirty(blaki);
            return Level("Level25", "LEVEL 25", "Admiral Blaki's flagship", Level25Difficulty, 4f,
                Level25Waves(c, power, wingmen), Pay(4.1f, 9000), Level25Strength);
        }

        /// <summary>Developer level (owner request): level 25 from just before Blaki, powered up. Pays nothing.</summary>
        static LevelDefinition BossTest5(Cast c, Pickup power, Pickup wingmen)
        {
            LevelDefinition bossTest = Level("LevelBossTest5", "BOSS TEST 5", "Developer level - Admiral Blaki",
                Level25Difficulty, 4f, Level25Waves(c, power, wingmen), Pay(0f, 0), Level25Strength);
            bossTest.startTime = BlakiTime - 4f;
            bossTest.startPower = 5;
            bossTest.startWingmen = true;
            EditorUtility.SetDirty(bossTest);
            return bossTest;
        }

        /// <summary>The admiral's own station: carriers and docks everywhere, the throne world nearer than ever.</summary>
        static void Level25Scenery(LevelDefinition level, Skies s) =>
            s.Apply(level, new Vector2(2.6f, 6.4f), 0.9f, 12, Sky("#1A0A28", "#180A22", "#100616"), new[]
            {
                s.Far(s.CityA, -4.4f, -30f, 0.32f, 1.5f),
                s.Far(s.Moons[1], 5.2f, 40f, 0.16f, 0.9f),
                s.Far(s.CityB, -4.6f, 100f, 0.32f, 1.5f),
                s.Near(s.Dock, 4.4f, -14f, 0.9f, 1.8f),
                s.Near(s.Carrier, -2.6f, 6f, 0.6f, 2.2f),
                s.Near(s.Beacon, 5.4f, 26f, 0.9f, 1.1f),
                s.Near(s.Shipyard, 3.8f, 40f, 0.85f, 1.8f),
                s.Near(s.Dock, -4.4f, 58f, 0.9f, 1.6f),
                s.Near(s.Monument, 3.8f, 74f, 0.7f, 2.3f),
                s.Near(s.Carrier, -2.4f, 90f, 0.55f, 2.4f),
                s.Near(s.Gate, 3.6f, 116f, 0.75f, 2f),
                s.Near(s.Beacon, -5.4f, 130f, 0.9f, 1.1f),
                s.Near(s.Dock, 4.2f, 140f, 0.9f, 1.7f)
            });
    }
}
