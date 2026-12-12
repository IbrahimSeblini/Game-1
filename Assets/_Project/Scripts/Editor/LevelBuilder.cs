using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using Wave = Game.LevelDefinition.Wave;
using Layer = Game.LevelDefinition.Layer;
using CloudLayer = Game.LevelDefinition.CloudLayer;

namespace Game.EditorTools
{
    /// <summary>
    /// Creates the data assets, prefabs and the one scene that plays every level (portrait). Level content: SectorOne and
    /// SectorTwo.
    /// Existing data assets are kept unless the "reset balance" menu is used, so hand-tuned values survive.
    /// </summary>
    public static class LevelBuilder
    {
        internal const string Root = "Assets/_Project";
        const string ScenePath = Root + "/Scenes/Level.unity";

        // Physics layers, so that only pairs which can actually hit each other are tested.
        internal const int PlayerShip = 8, PlayerShot = 9, EnemyShip = 10, EnemyShot = 11, Pickups = 12;

        // Drawing order, back to front.
        internal const int FarStarsOrder = -120, NebulaOrder = -115, NearStarsOrder = -110, PlanetOrder = -105,
            FarRockOrder = -100, LandmarkOrder = -95, ShadowOrder = -90, NearRockOrder = -60, PlayerShotOrder = 3,
            EnemyOrder = 10, PlayerOrder = 20, EffectOrder = 30, EnemyShotOrder = 40;

        // Ship outlines: friend and foe read at a glance on any background.
        internal static readonly Color HeroOutline = new(0.62f, 0.95f, 1f, 0.9f);
        internal static readonly Color EnemyOutline = new(1f, 0.36f, 0.22f, 0.85f);

        // Scenery is kept darker than the ships.
        internal static readonly Color SceneryTint = new(0.62f, 0.66f, 0.76f);
        static readonly Color ShadowColor = new(0.02f, 0.03f, 0.1f, 0.45f);

        static Material _unlit;
        static bool _resetData;

        [MenuItem("Game/Build Levels")]
        public static void Build() => Build(false);

        [MenuItem("Game/Build Levels (reset balance data)")]
        public static void BuildAndReset() => Build(true);

        static void Build(bool resetData)
        {
            _resetData = resetData;
            foreach (string dir in new[] { "Data", "Prefabs", "Scenes", "Settings" })
                Directory.CreateDirectory($"{Root}/{dir}");
            AssetDatabase.Refresh();
            ConfigureLayers();

            // Must come first: opening a scene unloads assets, which would null references loaded earlier.
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            _unlit = AssetDatabase.LoadAssetAtPath<Material>(
                "Packages/com.unity.render-pipelines.universal/Runtime/Materials/Sprite-Unlit-Default.mat");

            var display = Data<DisplayConfig>("Display", c =>
            {
                c.referenceWidth = 720; c.referenceHeight = 1280; c.pixelsPerUnit = ProceduralArt.PixelsPerUnit;
                c.maxSupersample = 3;
            });

            HeroArt.Frames hero = HeroArt.Load();
            Sprite scoutArt = ProceduralArt.Load($"{Root}/Art/Sprites/enemy_scout.png");
            Sprite diverArt = ProceduralArt.Load($"{Root}/Art/Sprites/enemy_diver.png");
            Sprite gunshipArt = ProceduralArt.Load($"{Root}/Art/Sprites/enemy_gunship.png");
            Sprite raiderArt = ProceduralArt.Load($"{Root}/Art/Sprites/enemy_raider.png");
            Sprite orbArt = ProceduralArt.Load($"{Root}/Art/Sprites/enemy_orb.png");
            Sprite enemyShotArt = ProceduralArt.EnemyBullet();

            Bullet playerBullet = BulletPrefab("PlayerBullet", ProceduralArt.PlayerBullet(), false,
                critical: ProceduralArt.PlayerBulletCritical());
            Bullet enemyBullet = BulletPrefab("EnemyBullet", enemyShotArt, true);
            Bullet bossBullet = BulletPrefab("BossBullet", ProceduralArt.BossBullet(), true, 0.2f);
            SpriteAnimation smallBlast = EffectPrefab("EnemyExplosion", ProceduralArt.Explosion("blast_small", 96, 10, 3), 24f);
            SpriteAnimation bigBlast = EffectPrefab("PlayerExplosion", ProceduralArt.Explosion("blast_big", 192, 12, 9), 20f);
            SpriteAnimation spark = EffectPrefab("HitSpark", ProceduralArt.HitSpark(), 30f);

            // Portrait play area: 15 x 26.7 world units. Enemies are more aggressive since the player has health.
            var scoutConfig = Data<EnemyConfig>("EnemyScout", c =>
            {
                c.hitPoints = 3; c.fallSpeed = 2.6f; c.swayAmplitude = 1.4f; c.swayFrequency = 1.6f; c.contactDamage = 2;
                c.specialCharge = 0.05f; c.gold = 6;
                c.firstShotDelay = 0.9f; c.shotInterval = 1.8f; c.telegraphTime = 0.35f;
                c.bulletSpeed = 6f; c.bulletDamage = 1; c.bulletCount = 1; c.spreadAngle = 0f; c.bulletPrefab = enemyBullet;
            });
            var diverConfig = Data<EnemyConfig>("EnemyDiver", c =>
            {
                c.hitPoints = 2; c.fallSpeed = 4.5f; c.swayAmplitude = 0f; c.swayFrequency = 0f; c.contactDamage = 2;
                c.specialCharge = 0.05f; c.gold = 5;
                c.bulletPrefab = null;
            });
            var gunshipConfig = Data<EnemyConfig>("EnemyGunship", c =>
            {
                c.hitPoints = 26; c.fallSpeed = 1.1f; c.swayAmplitude = 0.8f; c.swayFrequency = 0.7f; c.contactDamage = 3;
                c.specialCharge = 0.2f; c.gold = 20;
                c.firstShotDelay = 2f; c.shotInterval = 2.3f; c.telegraphTime = 0.6f;
                c.bulletSpeed = 5.2f; c.bulletDamage = 1; c.bulletCount = 7; c.spreadAngle = 70f; c.bulletPrefab = enemyBullet;
            });
            var dive = Data<DiverConfig>("DiverAttack", c =>
            {
                c.aimHeight = 6f; c.warnTime = 0.65f; c.diveSpeed = 12f;
            });

            Enemy scout = EnemyPrefab("EnemyScout", scoutArt, enemyShotArt, scoutConfig, 0.5f, new Vector2(0f, 0.2f), 1f);
            Enemy diver = EnemyPrefab("EnemyDiver", diverArt, enemyShotArt, diverConfig, 0.45f, new Vector2(0f, -0.2f), 1f, dive);
            Enemy gunship = EnemyPrefab("EnemyGunship", gunshipArt, enemyShotArt, gunshipConfig, 1.05f,
                new Vector2(0f, 0.33f), 2.2f);

            // Raider (from Level 2): stops high up, strafes and fires bursts of aimed shots, then leaves.
            var raiderConfig = Data<EnemyConfig>("EnemyRaider", c =>
            {
                c.hitPoints = 8; c.fallSpeed = 6f; c.contactDamage = 2; c.specialCharge = 0.08f; c.gold = 12;
                c.firstShotDelay = 1.2f; c.shotInterval = 2.2f; c.telegraphTime = 0.45f;
                c.bulletSpeed = 7f; c.bulletDamage = 1; c.bulletCount = 1; c.spreadAngle = 0f; c.bulletPrefab = enemyBullet;
                c.pattern = ShotPattern.Aimed; c.burstCount = 3; c.burstGap = 0.13f;
            });
            var raiderHover = Data<HoverConfig>("RaiderHover", c =>
            {
                c.stopHeight = new Vector2(5.5f, 9.5f); c.brakeDistance = 3f; c.strafeAmplitude = 1.6f;
                c.strafeFrequency = 1.3f; c.maxCentreX = 5f; c.stayTime = 5f; c.leaveSpeed = 7f; c.leaveSink = 0.3f;
            });
            // Orb mine (from Level 3): drifts down slowly and fires turning rings of bullets.
            var orbConfig = Data<EnemyConfig>("EnemyOrb", c =>
            {
                c.hitPoints = 14; c.fallSpeed = 1.5f; c.swayAmplitude = 0.5f; c.swayFrequency = 0.6f; c.contactDamage = 3;
                c.specialCharge = 0.12f; c.gold = 15;
                c.firstShotDelay = 1.5f; c.shotInterval = 2.4f; c.telegraphTime = 0.5f;
                c.bulletSpeed = 4.2f; c.bulletDamage = 1; c.bulletCount = 10; c.spreadAngle = 0f; c.bulletPrefab = enemyBullet;
                c.pattern = ShotPattern.Ring; c.burstCount = 1; c.ringTwist = 18f;
            });
            Enemy raider = EnemyPrefab("EnemyRaider", raiderArt, enemyShotArt, raiderConfig, 0.55f, new Vector2(0f, -0.45f),
                1.3f, hover: raiderHover);
            Enemy orb = EnemyPrefab("EnemyOrb", orbArt, enemyShotArt, orbConfig, 0.45f, Vector2.zero, 1.4f);
            Enemy boss = BossPrefab("BossGraxHorn", SectorOne.GraxHornLook(), SectorOne.GraxHornBody(),
                SectorOne.GraxHornAttacks(bossBullet, scout, diver, raider));

            var playerConfig = Data<PlayerConfig>("Player", c =>
            {
                c.moveSpeed = 11f; c.dragSensitivity = 1f; c.boundsHalfSize = new Vector2(6.9f, 12.4f);
                c.maxHealth = 5; c.recoveryTime = 1.2f; c.blinksPerSecond = 12f; c.hitRadius = 0.14f;
            });
            var weapon = Data<WeaponConfig>("PlayerWeapon", c =>
            {
                c.shotsPerSecond = 7f; c.bulletSpeed = 24f; c.damage = 1; c.muzzleOffset = 1.2f;
                // Top power with Overdrive and Rapid fire keeps about 130 bullets in the air.
                c.bulletPrefab = playerBullet; c.prewarm = 160;
                c.stages = PowerStages();
                c.standardLevels = 5; c.criticalMultiplier = 2f;
            });
            var pickupConfig = Data<PickupConfig>("Pickups", c =>
            {
                c.fallSpeed = 2f; c.swayAmplitude = 0.6f; c.swayFrequency = 0.8f; c.despawnHeight = 14.5f;
                c.overflowCharge = 0.25f;
                // Owner balance rule (chaos is fun): a wave that loses a straggler still pays out.
                c.waveEscapeShare = 0.25f;
                // Owner playtests: levels were too empty and easy. Busier levels must not leave a weak ship stuck at
                // power 1 (one missed item made every later item wave too hard): below power 3, any hit wave pays.
                c.catchUpBelowPower = 3;
            });
            var special = Data<SpecialConfig>("StarLance", c =>
            {
                c.duration = 1.6f; c.width = 2.6f; c.tickInterval = 0.1f; c.damagePerTick = 3; c.noseOffset = 1.1f;
                c.shake = 0.3f; c.levelShare = 0.5f; c.minimumKills = 150;
            });
            var wingmanConfig = Data<WingmanConfig>("Wingmen", c =>
            {
                c.offsets = new[] { new Vector2(-1.7f, -0.7f), new Vector2(1.7f, -0.7f) };
                c.followSharpness = 9f; c.shotsPerSecond = 5f; c.bulletSpeed = 22f; c.damage = 1; c.muzzleOffset = 0.6f;
                c.bulletPrefab = playerBullet;
            });
            Pickup powerItem = PickupPrefab("PickupPower", "pickup_power", PickupKind.Power, pickupConfig, Hex("#FFC23A"));
            Pickup wingmenItem = PickupPrefab("PickupWingmen", "pickup_wingmen", PickupKind.Wingmen, pickupConfig,
                Hex("#5FE6FF"));
            var area = Data<SpawnConfig>("LevelSpawns", c =>
            {
                c.spawnHeight = 14.6f; c.spawnHalfWidth = 6f; c.despawnHeight = 14.8f; c.despawnHalfWidth = 9.5f;
                c.bulletPrewarm = 160;
            });
            var config = Data<LevelConfig>("Level", c => { c.restartDelay = 0.7f; c.maxFrameRate = 0; });
            var sounds = AudioKits.Sounds();
            UiArt.Kit kit = UiArt.Build();
            EconomyConfig economy = UpgradeData.Economy();
            UpgradeCatalog upgrades = UpgradeData.Catalog(kit);

            var cast = new SectorOne.Cast
            {
                Scout = scout, Diver = diver, Gunship = gunship, Raider = raider, Orb = orb, Boss = boss,
                Power = powerItem, Wingmen = wingmenItem
            };
            LevelCatalog catalog = SectorOne.Build(display, cast);
            SectorTwo.Build(display, catalog, SectorTwo.Cast.Build(enemyShotArt, enemyBullet, bossBullet), cast);
            Bullet shard = BulletPrefab("EnemyShard", ProceduralArt.ShardBullet(), true, 0.14f);
            Bullet needle = BulletPrefab("EnemyNeedle", ProceduralArt.NeedleBullet(), true, 0.12f);
            SectorThree.Build(display, catalog, SectorThree.Cast.Build(shard, needle), cast);
            SectorFour.Build(display, catalog, SectorFour.Cast.Build(enemyBullet), cast);
            Bullet saucerShot = BulletPrefab("SaucerShot", ProceduralArt.SaucerBullet(), true, 0.12f);
            SectorFive.Cast saucers = SectorFive.Cast.Build(saucerShot);
            SectorFive.Build(display, catalog, saucers, cast);
            Bullet godaShot = BulletPrefab("GodaShot", ProceduralArt.GodaBullet(), true, 0.12f);
            SectorSix.Cast goda = SectorSix.Cast.Build(godaShot);
            SectorSix.Build(display, catalog, goda, cast);
            Bullet minosShot = BulletPrefab("MinosShot", ProceduralArt.MinosBullet(), true, 0.12f);
            SectorSeven.Build(display, catalog, SectorSeven.Cast.Build(minosShot), cast);
            // Sector 8 brings back fleets from Sectors 5 and 6.
            Bullet throneShot = BulletPrefab("ThroneShot", ProceduralArt.ThroneBullet(), true, 0.12f);
            SectorEight.Build(display, catalog, SectorEight.Cast.Build(throneShot, saucers, goda), cast);

            BuildScene(scene, display, hero, playerConfig, weapon, area, config, catalog, sounds, smallBlast, bigBlast, spark,
                pickupConfig, special, wingmanConfig, kit, economy, upgrades);
            TitleBuilder.Build();
            HangarBuilder.Build();
            FleetBuilder.Build();
            EndingBuilder.Build(smallBlast);
            InterludeBuilder.Build(smallBlast);
            // The title screen is first: it is where the game starts.
            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene(TitleBuilder.ScenePath, true), new EditorBuildSettingsScene(ScenePath, true),
                new EditorBuildSettingsScene(HangarBuilder.ScenePath, true),
                new EditorBuildSettingsScene(EndingBuilder.ScenePath, true),
                new EditorBuildSettingsScene(FleetBuilder.ScenePath, true),
                new EditorBuildSettingsScene(InterludeBuilder.ScenePath, true)
            };
            AssetDatabase.SaveAssets();
            EditorSceneManager.OpenScene(ScenePath);
            Debug.Log("Sectors 1 to 4 built: " + ScenePath);
        }

        internal static Sprite[] Numbered(string prefix, int count)
        {
            var sprites = new Sprite[count];
            for (int i = 0; i < count; i++) sprites[i] = ProceduralArt.Load($"{prefix}{i}.png");
            return sprites;
        }

        /// <summary>Sound effects that can play at once.</summary>
        const int EffectVoices = 24;
        /// <summary>Boss charges and sustained attack sounds that can play at once.</summary>
        const int BossVoices = 6;

        internal static AudioSource[] Voices(GameObject host, int count)
        {
            var voices = new AudioSource[count];
            for (int i = 0; i < count; i++)
            {
                voices[i] = host.AddComponent<AudioSource>();
                voices[i].playOnAwake = false;
            }
            return voices;
        }

        internal static Color Hex(string hex) => ColorUtility.TryParseHtmlString(hex, out Color c) ? c : Color.magenta;

        static void BuildScene(UnityEngine.SceneManagement.Scene scene, DisplayConfig display, HeroArt.Frames hero,
            PlayerConfig playerConfig, WeaponConfig weapon, SpawnConfig area, LevelConfig config, LevelCatalog catalog,
            SoundBank sounds, SpriteAnimation smallBlast, SpriteAnimation bigBlast, SpriteAnimation spark,
            PickupConfig pickupConfig, SpecialConfig special, WingmanConfig wingmanConfig, UiArt.Kit kit,
            EconomyConfig economy, UpgradeCatalog upgrades)
        {
            // Draws the game into a texture (see GameScreen).
            var cameraObject = new GameObject("GameCamera") { tag = "MainCamera" };
            cameraObject.transform.position = new Vector3(0, 0, -10);
            var camera = cameraObject.AddComponent<Camera>();
            camera.orthographic = true;
            camera.orthographicSize = display.WorldHeight / 2f;
            camera.clearFlags = CameraClearFlags.SolidColor;
            cameraObject.AddComponent<AudioListener>();
            cameraObject.AddComponent<UniversalAdditionalCameraData>().renderPostProcessing = true;
            var shake = cameraObject.AddComponent<CameraShake>();

            // Clears the real screen; the interface (with the game picture) is drawn on top.
            var screenCamera = new GameObject("ScreenCamera").AddComponent<Camera>();
            screenCamera.cullingMask = 0;
            screenCamera.clearFlags = CameraClearFlags.SolidColor;
            screenCamera.backgroundColor = Color.black;
            screenCamera.depth = -10;

            var volume = new GameObject("PostEffects").AddComponent<Volume>();
            volume.isGlobal = true;
            volume.sharedProfile = PostEffects();

            var pools = new GameObject("Pools").AddComponent<Pools>();
            // The Fleet (owner, 2026-12-11): every plane's data; the ship is built with all their parts.
            FleetData.Set fleet = FleetData.Build(hero, kit.IconLaser);

            // ---- Player
            var player = new GameObject("Player") { layer = PlayerShip };
            player.transform.position = new Vector3(0, -9f, 0);
            SpriteRenderer body = AddSprite(Child(player, "Visual"), hero.Still, PlayerOrder);
            SpriteRenderer shadow = Shadow(player, body);
            // The art shows the bank itself, so the picture is only squeezed a little on top of it.
            var bank = player.AddComponent<ShipBank>();
            Set(bank, ("visual", body.transform), ("squash", 0.05f), ("tiltDegrees", 3f));
            SpriteRenderer heroOutline = HeroArt.Animate(player, body, hero, bank, PlayerOrder - 2, HeroOutline);

            // A soft glow over the two engine nozzles; the flames themselves are drawn in the frames.
            Sprite engineGlow = ProceduralArt.Glow("glow_cyan", 24, Hex("#5FE6FF"));
            var glows = new List<SpriteRenderer>();
            foreach (float x in new[] { -0.37f, 0.37f })
            {
                GameObject g = Child(body.gameObject, "EngineGlow", new Vector2(x, -0.92f));
                g.transform.localScale = new Vector3(0.8f, 1f, 1f);
                glows.Add(AddSprite(g, engineGlow, PlayerOrder - 1));
            }
            Set(player.AddComponent<Flicker>(), ("targets", glows.ToArray()));

            GameObject flash = Child(body.gameObject, "MuzzleFlash", new Vector2(0f, 1.15f));
            AddSprite(flash, ProceduralArt.MuzzleFlash(), PlayerOrder + 1);

            // Centred on the star emblem.
            var core = new Vector2(0f, 0.08f);
            AddSprite(Child(player, "HitboxMarker", core), ProceduralArt.HitboxMarker(), PlayerOrder + 1);
            var hitbox = player.AddComponent<CircleCollider2D>();
            hitbox.isTrigger = true;
            hitbox.offset = core;
            AddKinematicBody(player);

            var movement = player.AddComponent<PlayerMovement>();
            // Sector 4's webs slow the ship; the web shows on it while it is caught.
            SectorFour.Webbed(player, PlayerOrder + 2);
            var gun = player.AddComponent<PlayerWeapon>();
            Set(player.AddComponent<MuzzleFlash>(), ("weapon", gun), ("flash", flash));
            var health = player.AddComponent<PlayerHealth>();
            Set(health, ("config", playerConfig), ("hitbox", hitbox));
            var power = player.AddComponent<PowerLevel>();
            Set(power, ("weapon", weapon), ("health", health));
            Set(gun, ("config", weapon), ("pools", pools), ("power", power));
            var blinking = new List<SpriteRenderer>(glows) { body, shadow, heroOutline };
            Set(player.AddComponent<DamageBlink>(), ("health", health), ("config", playerConfig),
                ("renderers", blinking.ToArray()));
            ShieldDome(player, health);
            Set(player.AddComponent<DropShadow>(), ("source", body), ("shadow", shadow));

            // ---- Level
            var spawner = new GameObject("EnemySpawner").AddComponent<EnemySpawner>();
            Set(spawner, ("config", area), ("target", player.transform), ("pools", pools));

            var director = new GameObject("LevelDirector").AddComponent<LevelDirector>();
            var adaptive = director.gameObject.AddComponent<AdaptiveDifficulty>();
            Set(adaptive, ("balance", UpgradeData.Balance()), ("upgrades", upgrades), ("player", playerConfig),
                ("weapon", weapon), ("planes", fleet.catalog));
            PortOpenings ports = PortOpeningsPad(display);
            Set(director, ("level", catalog.levels[0]), ("catalog", catalog), ("spawner", spawner), ("player", health),
                ("adaptive", adaptive), ("moon", MoonLaunchPad()), ("ports", ports));
            Set(director.gameObject.AddComponent<LevelUnlocker>(), ("director", director));
            Set(director.gameObject.AddComponent<FinalVictory>(), ("director", director));
            Set(new GameObject("BossDefeat").AddComponent<BossDefeat>(), ("spawner", spawner));

            // ---- Arsenal: Star Lance, wingmen, items
            var meter = player.AddComponent<SpecialMeter>();
            Set(meter, ("spawner", spawner), ("config", special), ("director", director));
            StarLance lance = StarLanceColumn(player, special, meter, health, shake);
            // The owner's extra power: crescents and a laser from the side discs, missiles from the tail wing tips.
            HeroWeapons.Kit heroWeapons = HeroWeapons.Add(player, pools, gun, health, spawner, shake);
            var heroOnly = new GameObject[glows.Count];
            for (int i = 0; i < glows.Count; i++) heroOnly[i] = glows[i].gameObject;
            PlaneLoadout loadout = FleetKits.Add(new FleetKits.Ship
            {
                player = player, body = body, outline = heroOutline, heroOnly = heroOnly, hero = heroWeapons, pools = pools,
                gun = gun, power = power, health = health, movement = movement, spawner = spawner, shake = shake,
                upgrades = upgrades
            }, fleet);

            // The wingman squads (owner, 2026-12-11): every one built in; the hangar's choice flies.
            Wingmen wingmen = SquadKits.Add(SquadKits.Build(), new SquadKits.Level
            {
                player = player, pools = pools, health = health, spawner = spawner, explosion = smallBlast,
                escortConfig = wingmanConfig
            });

            var collector = player.AddComponent<PickupCollector>();
            Set(player.AddComponent<StartingLoadout>(), ("director", director), ("power", power), ("wingmen", wingmen));

            // ---- Gold and the upgrades bought in the hangar
            var gold = new GameObject("LevelGold").AddComponent<LevelGold>();
            Set(gold, ("config", economy), ("director", director), ("spawner", spawner));
            var repair = player.AddComponent<HullRepair>();
            Set(repair, ("health", health));
            var magnet = player.AddComponent<ItemMagnet>();
            Set(magnet, ("health", health), ("items", (LayerMask)(1 << Pickups)));
            var recall = player.AddComponent<WingmanRecall>();
            Set(recall, ("wingmen", wingmen), ("health", health));
            Set(player.AddComponent<ShipUpgrades>(), ("catalog", upgrades), ("weapon", gun), ("power", power),
                ("health", health), ("repair", repair), ("movement", movement), ("magnet", magnet), ("gold", gold),
                ("meter", meter), ("lance", lance), ("wingmen", wingmen), ("recall", recall),
                ("collector", collector), ("loadout", loadout));
            Set(collector, ("config", pickupConfig), ("health", health), ("power", power), ("wingmen", wingmen),
                ("meter", meter));
            // A Star Lance charge: the Lance's own icon in a cyan glow (owner 2026-12-12: 3% of kills).
            Pickup lanceItem = PickupPrefab("PickupLance", "lance_item", PickupKind.LanceCharge, pickupConfig,
                Hex("#5FE6FF"), $"{Root}/Art/UI/ui_icon_lance.png");
            Set(new GameObject("LanceDrops").AddComponent<LanceDrops>(), ("spawner", spawner), ("pools", pools),
                ("config", pickupConfig), ("item", lanceItem), ("lance", lance));
            // Power and wingmen items: 3% of kills each instead of wave rewards (owner 2026-12-12).
            foreach (string drop in new[] { "PickupPower", "PickupWingmen" })
                Set(new GameObject($"{drop}Drops").AddComponent<ItemDrops>(), ("spawner", spawner), ("pools", pools),
                    ("config", pickupConfig),
                    ("item", AssetDatabase.LoadAssetAtPath<Pickup>($"{Root}/Prefabs/{drop}.prefab")));
            Set(new GameObject("WaveRewards").AddComponent<WaveRewards>(), ("director", director), ("spawner", spawner),
                ("pools", pools), ("config", pickupConfig), ("power", power));

            var backdrop = new GameObject("Backdrop").AddComponent<ScrollingBackdrop>();
            Set(backdrop, ("director", director), ("display", display), ("material", _unlit), ("view", camera));
            var cloudField = new GameObject("Clouds").AddComponent<CloudField>();
            Set(cloudField, ("director", director), ("display", display), ("material", _unlit));

            var effects = new GameObject("LevelEffects").AddComponent<LevelEffects>();
            Set(effects, ("pools", pools), ("spawner", spawner), ("player", health), ("shake", shake),
                ("enemyExplosion", smallBlast), ("playerExplosion", bigBlast), ("hitSpark", spark),
                ("collector", collector), ("wingmen", wingmen));
            // Felled bosses break into pieces (owner, 12e).
            Shatter shatter = ShatterKit.Make(ShatterKit.BossConfig(), pools, smallBlast);
            Set(new GameObject("BossShatter").AddComponent<BossShatter>(), ("spawner", spawner), ("director", director),
                ("shatter", shatter));
            // When King Vega falls, the last of his Guard lift off Planet Vega and flee (owner, 12e follow-up).
            Set(new GameObject("FleetLiftOff").AddComponent<FleetLiftOff>(), ("config", LiftOffData()),
                ("spawner", spawner), ("director", director), ("ports", ports), ("material", _unlit));

            // Music: two voices for the sector tracks' crossfades, two for the boss loop.
            var musicObject = new GameObject("LevelMusic");
            var music = musicObject.AddComponent<LevelMusic>();
            Set(music, ("catalog", AudioKits.MusicCatalog()), ("director", director), ("spawner", spawner),
                ("voices", Voices(musicObject, 4)));
            var audioObject = new GameObject("LevelAudio");
            var soundPlayer = audioObject.AddComponent<SoundPlayer>();
            Set(soundPlayer, ("voices", Voices(audioObject, EffectVoices)));
            Set(audioObject.AddComponent<LevelAudio>(), ("bank", sounds), ("player", soundPlayer), ("music", music),
                ("health", health), ("spawner", spawner), ("director", director), ("collector", collector),
                ("power", power), ("lance", lance), ("gold", gold));
            // The bosses' attack sounds: each charge and each beam under way needs a voice of its own.
            var bossVoiceObject = new GameObject("BossVoice");
            Set(bossVoiceObject.AddComponent<BossVoice>(), ("bosses", AudioKits.BossSounds()), ("director", director),
                ("player", soundPlayer), ("music", music), ("voices", Voices(bossVoiceObject, BossVoices)));

            var flow = new GameObject("LevelFlow");
            var restart = flow.AddComponent<LevelRestart>();
            Set(restart, ("config", config), ("player", health));
            Set(flow.AddComponent<FramePacing>(), ("config", config));
            flow.AddComponent<NativeResolution>();
            Set(flow.AddComponent<PerfProbe>(), ("director", director), ("player", health), ("collector", collector),
                ("spawner", spawner));

            GameScreen screen = LevelUiBuilder.Build(new UiFactory(kit), display, camera, director, health,
                restart, power, meter, lance, loadout, collector, spawner, gold, repair, wingmen, recall);
            Set(movement, ("config", playerConfig), ("screen", screen));
            AudioKits.AddClickSounds(AudioKits.AbilityButtons());

            EditorSceneManager.SaveScene(scene, ScenePath);
        }

        /// <summary>Soft bloom so bullets, engines and explosions glow, plus a light vignette to frame the action.</summary>
        internal static VolumeProfile PostEffects()
        {
            string path = $"{Root}/Settings/LevelPostEffects.asset";
            var profile = AssetDatabase.LoadAssetAtPath<VolumeProfile>(path);
            if (profile != null && !_resetData) return profile;
            if (profile == null)
            {
                profile = ScriptableObject.CreateInstance<VolumeProfile>();
                AssetDatabase.CreateAsset(profile, path);
            }
            foreach (VolumeComponent existing in profile.components.ToArray())
            {
                profile.Remove(existing.GetType());
                UnityEngine.Object.DestroyImmediate(existing, true);
            }

            var bloom = profile.Add<Bloom>(true);
            bloom.threshold.Override(0.75f);
            bloom.intensity.Override(0.9f);
            bloom.scatter.Override(0.6f);
            var vignette = profile.Add<Vignette>(true);
            vignette.intensity.Override(0.22f);
            vignette.smoothness.Override(0.5f);
            var grade = profile.Add<ColorAdjustments>(true);
            grade.contrast.Override(8f);
            grade.saturation.Override(10f);
            foreach (VolumeComponent component in profile.components)
            {
                component.name = component.GetType().Name;
                AssetDatabase.AddObjectToAsset(component, profile);
            }
            EditorUtility.SetDirty(profile);
            return profile;
        }

        /// <summary>The ships rising from the moon in the background, before they join a wave.</summary>
        static MoonLaunches MoonLaunchPad()
        {
            var config = Data<MoonLaunchConfig>("MoonLaunch", c =>
            {
                c.flightTime = 2.6f; c.startScale = 0.18f; c.growth = 1.2f; c.glowScale = new Vector2(4f, 1.2f);
                c.farTint = new Color(0.8f, 0.9f, 1f, 1f);
                c.arrivalHeight = 13.2f; c.maxArrivalX = 5f; c.arc = 1.6f; c.siteSpread = 0.6f; c.sortingOrder = -40;
                c.prewarm = 32;
            });
            config.glow = ProceduralArt.Glow("glow_launch", 24, Hex("#3CD8FF"));
            EditorUtility.SetDirty(config);
            var pad = new GameObject("MoonLaunches").AddComponent<MoonLaunches>();
            Set(pad, ("config", config));
            return pad;
        }

        /// <summary>King Vega's Guard fleeing the planet after the last fight (see FleetLiftOff).</summary>
        static FleetLiftOffConfig LiftOffData()
        {
            var config = Data<FleetLiftOffConfig>("FleetLiftOff", c =>
            {
                c.count = 14; c.delay = 1f; c.launchTime = 3.2f; c.halfWidth = 5.5f; c.fallbackY = -2f; c.riseTime = 1.7f;
                c.startScale = 0.15f; c.flyScale = 1f; c.growth = 1.3f; c.acceleration = 9f; c.leaveFrom = 0.55f;
                c.maxLean = 12f; c.glowScale = new Vector2(5f, 1.6f); c.farTint = new Color(0.8f, 0.85f, 1f, 1f);
                c.exitY = 15f; c.sortingOrder = -40;
            });
            // Tied to the art, not balance: rewritten on every build.
            config.ships = EndingBuilder.GuardShips();
            // The Guard's engine light (drawn with Sector 8's art).
            config.glow = AssetDatabase.LoadAssetAtPath<Sprite>($"{Root}/Art/VFX/glow_throne_engine.png");
            EditorUtility.SetDirty(config);
            return config;
        }

        /// <summary>The planet's ports opening for launches (levels with ground ports only; see SurfacePortsConfig).</summary>
        static PortOpenings PortOpeningsPad(DisplayConfig display)
        {
            var pad = new GameObject("PortOpenings").AddComponent<PortOpenings>();
            Set(pad, ("display", display), ("material", _unlit));
            return pad;
        }

        internal static GameObject Child(GameObject parent, string name, Vector2 position = default)
        {
            var go = new GameObject(name) { layer = parent.layer };
            go.transform.SetParent(parent.transform, false);
            go.transform.localPosition = position;
            return go;
        }

        /// <summary>
        /// The Energy shield around the ship: up to three rings (one per shield left, each a little larger and fainter)
        /// and a burst for each blocked hit. Hidden until the upgrade is bought.
        /// </summary>
        static void ShieldDome(GameObject player, PlayerHealth health)
        {
            const float radius = 1.55f, ringStep = 0.1f;
            float[] alphas = { 0.95f, 0.6f, 0.4f };
            Sprite dome = ProceduralArt.PlayerShield(radius);
            var shield = Child(player, "Shield", new Vector2(0f, 0.08f));
            var layers = new SpriteRenderer[alphas.Length];
            for (int i = 0; i < layers.Length; i++)
            {
                GameObject ring = Child(shield, $"Ring{i + 1}");
                ring.transform.localScale = Vector3.one * (1f + i * ringStep);
                layers[i] = AddSprite(ring, dome, PlayerOrder + 3);
                layers[i].color = new Color(1f, 1f, 1f, alphas[i]);
                layers[i].enabled = false;
            }
            SpriteRenderer burst = AddSprite(Child(shield, "Burst"), dome, EffectOrder);
            burst.enabled = false;
            Set(shield.AddComponent<ShieldBubble>(), ("health", health), ("layers", layers), ("burst", burst));
        }

        /// <summary>The Star Lance: a flickering lightning column from the ship's nose, hidden until fired.</summary>
        static StarLance StarLanceColumn(GameObject player, SpecialConfig special, SpecialMeter meter, PlayerHealth health,
            CameraShake shake)
        {
            const int width = 120, height = 1280;
            float length = height / (float)ProceduralArt.PixelsPerUnit;
            Sprite[] bolts = ProceduralArt.Lightning(width, height, 6, 11);
            GameObject column = Child(player, "StarLance", new Vector2(0f, special.noseOffset + length / 2f));
            AddSprite(column, bolts[0], EffectOrder - 1);
            Set(column.AddComponent<FrameLoop>(), ("frames", bolts));
            GameObject flare = Child(column, "Flare", new Vector2(0f, -length / 2f));
            flare.transform.localScale = Vector3.one * 3f;
            SpriteRenderer flareGlow = AddSprite(flare, ProceduralArt.Glow("glow_gold", 32, Hex("#FFC23A")), EffectOrder);
            Set(column.AddComponent<Flicker>(), ("targets", new[] { flareGlow }));

            var lance = player.AddComponent<StarLance>();
            Set(lance, ("config", special), ("meter", meter), ("health", health), ("shake", shake), ("column", column),
                ("enemies", (LayerMask)(1 << EnemyShip)), ("enemyShots", (LayerMask)(1 << EnemyShot)));
            return lance;
        }

        static Pickup PickupPrefab(string name, string art, PickupKind kind, PickupConfig config, Color glowColor,
            string artPath = null)
        {
            var go = new GameObject(name) { layer = Pickups };
            GameObject glow = Child(go, "Glow");
            glow.transform.localScale = Vector3.one * 2.2f;
            SpriteRenderer halo = AddSprite(glow, ProceduralArt.Glow($"glow_{art}", 32, glowColor), EnemyOrder + 1);
            Set(go.AddComponent<Flicker>(), ("targets", new[] { halo }));
            GameObject visual = Child(go, "Visual");
            visual.transform.localScale = new Vector3(2f, 2f, 1f);
            AddSprite(visual, ProceduralArt.Load(artPath ?? $"{Root}/Art/Sprites/{art}.png"), EnemyOrder + 2);
            var circle = go.AddComponent<CircleCollider2D>();
            circle.isTrigger = true;
            circle.radius = 0.7f;
            AddKinematicBody(go);
            var pickup = go.AddComponent<Pickup>();
            Set(pickup, ("config", config));
            var serialized = new SerializedObject(pickup);
            serialized.FindProperty("kind").enumValueIndex = (int)kind;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            return SavePrefab(go, name).GetComponent<Pickup>();
        }

        /// <summary>Bullet patterns for power levels 1 to 5: more bullets, then a wider spread.</summary>
        static WeaponConfig.Stage[] PowerStages()
        {
            WeaponConfig.Barrel B(float x, float y, float angle = 0f) => new() { offset = new Vector2(x, y), angle = angle };
            WeaponConfig.Stage S(params WeaponConfig.Barrel[] barrels) => new() { barrels = barrels };
            return new[]
            {
                S(B(0f, 0f)),
                S(B(-0.3f, 0f), B(0.3f, 0f)),
                S(B(0f, 0.1f), B(-0.45f, 0f, -6f), B(0.45f, 0f, 6f)),
                S(B(-0.25f, 0.1f), B(0.25f, 0.1f), B(-0.6f, -0.1f, -10f), B(0.6f, -0.1f, 10f)),
                S(B(0f, 0.15f), B(-0.35f, 0.05f), B(0.35f, 0.05f), B(-0.7f, -0.1f, -14f), B(0.7f, -0.1f, 14f)),
                // Overdrive (upgrade): power 6 and 7.
                S(B(-0.2f, 0.15f), B(0.2f, 0.15f), B(-0.55f, 0.05f, -5f), B(0.55f, 0.05f, 5f), B(-0.85f, -0.1f, -13f),
                    B(0.85f, -0.1f, 13f)),
                S(B(0f, 0.2f), B(-0.35f, 0.1f), B(0.35f, 0.1f), B(-0.65f, 0f, -6f), B(0.65f, 0f, 6f),
                    B(-0.9f, -0.1f, -14f), B(0.9f, -0.1f, 14f), B(-1.1f, -0.2f, -24f), B(1.1f, -0.2f, 24f))
            };
        }

        /// <summary>A coloured edge drawn just behind the ship, moving with its visual.</summary>
        internal static SpriteRenderer Outline(SpriteRenderer body, int order, Color color, int width = 2)
        {
            SpriteRenderer outline = AddSprite(Child(body.gameObject, "Outline"), ProceduralArt.Outline(body.sprite, width), order);
            outline.color = color;
            return outline;
        }

        internal static SpriteRenderer Shadow(GameObject owner, SpriteRenderer source)
        {
            SpriteRenderer shadow = AddSprite(Child(owner, "Shadow"), source.sprite, ShadowOrder);
            shadow.color = ShadowColor;
            return shadow;
        }

        /// <param name="box">A player shot's hit box (before <paramref name="scale"/>); default the main gun's.</param>
        /// <param name="extra">Adds more components before the prefab is saved.</param>
        internal static Bullet BulletPrefab(string name, Sprite sprite, bool hostile, float radius = 0.15f, Sprite critical = null,
            Vector2? box = null, float scale = 1f, Action<GameObject> extra = null)
        {
            var go = new GameObject(name) { layer = hostile ? EnemyShot : PlayerShot };
            go.transform.localScale = new Vector3(scale, scale, 1f);
            AddSprite(go, sprite, hostile ? EnemyShotOrder : PlayerShotOrder);
            if (hostile)
            {
                var circle = go.AddComponent<CircleCollider2D>();
                circle.isTrigger = true;
                circle.radius = radius;
            }
            else
            {
                var hitBox = go.AddComponent<BoxCollider2D>();
                hitBox.isTrigger = true;
                hitBox.size = box ?? new Vector2(0.38f, 0.5f);
            }
            AddKinematicBody(go);
            var bullet = go.AddComponent<Bullet>();
            extra?.Invoke(go);
            var serialized = new SerializedObject(bullet);
            serialized.FindProperty("despawnHalfWidth").floatValue = 8.5f;
            serialized.FindProperty("despawnHalfHeight").floatValue = 14.2f;
            serialized.FindProperty("hostile").boolValue = hostile;
            serialized.FindProperty("criticalSprite").objectReferenceValue = critical;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            return SavePrefab(go, name).GetComponent<Bullet>();
        }

        internal static SpriteAnimation EffectPrefab(string name, Sprite[] frames, float framesPerSecond)
        {
            var go = new GameObject(name);
            AddSprite(go, frames[0], EffectOrder);
            var animation = go.AddComponent<SpriteAnimation>();
            var serialized = new SerializedObject(animation);
            SerializedProperty list = serialized.FindProperty("frames");
            list.arraySize = frames.Length;
            for (int i = 0; i < frames.Length; i++) list.GetArrayElementAtIndex(i).objectReferenceValue = frames[i];
            serialized.FindProperty("framesPerSecond").floatValue = framesPerSecond;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            return SavePrefab(go, name).GetComponent<SpriteAnimation>();
        }

        /// <summary>
        /// An enemy: picture, outline, shadow, round hitbox and a hidden warning orb. <paramref name="behaviour"/> adds
        /// its own components instead of the usual movement and shooter.
        /// </summary>
        internal static Enemy EnemyPrefab(string name, Sprite sprite, Sprite warningSprite, EnemyConfig config, float radius,
            Vector2 warningPosition, float explosionScale, DiverConfig dive = null, HoverConfig hover = null,
            Action<GameObject, SpriteRenderer, GameObject> behaviour = null)
        {
            var go = new GameObject(name) { layer = EnemyShip };
            SpriteRenderer body = AddSprite(Child(go, "Visual"), sprite, EnemyOrder);
            SpriteRenderer shadow = Shadow(go, body);
            Outline(body, EnemyOrder - 1, EnemyOutline);
            var collider = go.AddComponent<CircleCollider2D>();
            collider.isTrigger = true;
            collider.radius = radius;
            AddKinematicBody(go);

            GameObject warning = Child(go, "ShotWarning", warningPosition);
            AddSprite(warning, warningSprite, EnemyOrder + 3);
            warning.SetActive(false);

            var enemy = go.AddComponent<Enemy>();
            Set(enemy, ("config", config));
            var serialized = new SerializedObject(enemy);
            serialized.FindProperty("explosionScale").floatValue = explosionScale;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            Set(go.AddComponent<HitFlash>(), ("body", body));
            Set(go.AddComponent<DropShadow>(), ("source", body), ("shadow", shadow));

            if (behaviour != null) behaviour(go, body, warning);
            else if (dive != null) Set(go.AddComponent<DiverMovement>(), ("config", dive), ("warning", warning));
            else
            {
                if (hover != null) Set(go.AddComponent<HoverMovement>(), ("config", hover));
                else go.AddComponent<EnemyMovement>();
                Set(go.AddComponent<EnemyShooter>(), ("warning", warning));
                Set(go.AddComponent<Hover>(), ("visual", body.transform));
            }
            return SavePrefab(go, name).GetComponent<Enemy>();
        }

        /// <summary>How a boss looks, and the one small part of it that can be hit.</summary>
        internal struct BossLook
        {
            public Sprite Sprite;
            [Tooltip("Bosses are giants: the picture is drawn this many times its normal size.")]
            public float Scale;
            [Tooltip("Width of its red edge in picture pixels; 0: the usual 2.")]
            public int OutlineWidth;
            [Tooltip("The weak point, from the boss centre (world units): the only part shots and the ship touch.")]
            public Vector2 Core;
            public float CoreRadius;
            [Tooltip("Where the warning glows light up before an attack (mouth, cannons).")]
            public Vector2[] Warnings;
            public float WarningSize;
            public float ExplosionScale;
            [Tooltip("Colour of the glow over the weak point (clear: gold).")]
            public Color CoreColor;
            [Tooltip("Where the pulsing glow sits, if not on the weak point (a body that is all weak point). Optional.")]
            public Vector2 GlowAt;
            [Tooltip("Size of that glow; 0: three times the weak point's radius, on the weak point.")]
            public float GlowSize;
            [Tooltip("Where each part (head) sits: a scorch and fire appear there once it is destroyed.")]
            public Vector2[] Wrecks;
            public float WreckSize;
            [Tooltip("Adds anything else the boss carries (a beam from its core). Optional.")]
            public Action<GameObject> Extra;
        }

        /// <summary>
        /// A boss: a giant body with a small glowing weak point (its only hitbox), warning glows where its attacks
        /// come from, and the brain that moves it and runs its attacks.
        /// </summary>
        internal static Enemy BossPrefab(string name, BossLook look, EnemyConfig config, BossConfig attacks)
        {
            var go = new GameObject(name) { layer = EnemyShip };
            // Scaled here, above the picture, because Hover sets the picture's own scale when it breathes.
            GameObject giant = Child(go, "Giant");
            giant.transform.localScale = new Vector3(look.Scale, look.Scale, 1f);
            SpriteRenderer body = AddSprite(Child(giant, "Visual"), look.Sprite, EnemyOrder);
            SpriteRenderer shadow = Shadow(giant, body);
            Outline(body, EnemyOrder - 1, EnemyOutline, look.OutlineWidth > 0 ? look.OutlineWidth : 2);
            var collider = go.AddComponent<CircleCollider2D>();
            collider.isTrigger = true;
            collider.offset = look.Core;
            collider.radius = look.CoreRadius;
            AddKinematicBody(go);

            // The weak point pulses so it is clear where to shoot.
            bool glowElsewhere = look.GlowSize > 0f;
            GameObject coreGlow = Child(go, "CoreGlow", glowElsewhere ? look.GlowAt : look.Core);
            coreGlow.transform.localScale = Vector3.one * (glowElsewhere ? look.GlowSize : look.CoreRadius * 3f);
            bool gold = look.CoreColor.a <= 0f;
            Sprite coreArt = gold
                ? ProceduralArt.Glow("glow_core", 32, Hex("#FFC23A"))
                : ProceduralArt.Glow($"glow_core_{name}", 32, look.CoreColor);
            SpriteRenderer coreRenderer = AddSprite(coreGlow, coreArt, EnemyOrder + 1);
            coreRenderer.color = new Color(1f, 1f, 1f, 0.55f);
            Set(go.AddComponent<Flicker>(), ("targets", new[] { coreRenderer }));

            GameObject warning = Child(go, "AttackWarning");
            Sprite glow = ProceduralArt.Glow("glow_boss", 32, Hex("#FF7A1E"));
            foreach (Vector2 at in look.Warnings)
            {
                GameObject w = Child(warning, "Glow", at);
                w.transform.localScale = Vector3.one * look.WarningSize;
                AddSprite(w, glow, EnemyOrder + 3);
            }
            warning.SetActive(false);

            var enemy = go.AddComponent<Enemy>();
            Set(enemy, ("config", config));
            var serialized = new SerializedObject(enemy);
            serialized.FindProperty("explosionScale").floatValue = look.ExplosionScale;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            // Always under fire: a lighter tint that blinks, so the boss keeps its own colours.
            var flash = go.AddComponent<HitFlash>();
            Set(flash, ("body", body));
            var flashSettings = new SerializedObject(flash);
            flashSettings.FindProperty("flashColor").colorValue = new Color(1f, 0.72f, 0.66f);
            flashSettings.FindProperty("cooldown").floatValue = 0.18f;
            flashSettings.ApplyModifiedPropertiesWithoutUndo();
            var dropShadow = go.AddComponent<DropShadow>();
            Set(dropShadow, ("source", body), ("shadow", shadow));
            // A giant flies higher above the ground, so its shadow falls further away.
            var shadowSettings = new SerializedObject(dropShadow);
            SerializedProperty offset = shadowSettings.FindProperty("offset");
            offset.vector2Value *= look.Scale;
            shadowSettings.ApplyModifiedPropertiesWithoutUndo();
            // Destroyed parts leave a burning scorch on the body.
            var wrecks = new List<GameObject>();
            Vector2[] wreckSpots = look.Wrecks ?? Array.Empty<Vector2>();
            for (int i = 0; i < wreckSpots.Length; i++)
            {
                GameObject wreck = Child(go, $"Wreck{i + 1}", wreckSpots[i]);
                wreck.transform.localScale = Vector3.one * look.WreckSize;
                AddSprite(wreck, ProceduralArt.Scorch($"scorch_{i}", 48, 7 + i * 13), EnemyOrder + 1);
                GameObject fire = Child(wreck, "Fire", new Vector2(0.15f, 0.1f));
                fire.transform.localScale = Vector3.one * 0.3f;
                SpriteRenderer flame = AddSprite(fire, ProceduralArt.Glow("glow_fire", 32, Hex("#FF5A1E")), EnemyOrder + 2);
                Set(wreck.AddComponent<Flicker>(), ("targets", new[] { flame }));
                wreck.SetActive(false);
                wrecks.Add(wreck);
            }
            Set(go.AddComponent<BossBrain>(), ("config", attacks), ("warning", warning), ("coreMarker", coreGlow),
                ("wrecks", wrecks.ToArray()));
            Set(go.AddComponent<Hover>(), ("visual", body.transform));
            look.Extra?.Invoke(go);
            return SavePrefab(go, name).GetComponent<Enemy>();
        }

        internal static GameObject SavePrefab(GameObject go, string name)
        {
            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(go, $"{Root}/Prefabs/{name}.prefab");
            UnityEngine.Object.DestroyImmediate(go);
            return prefab;
        }

        internal static SpriteRenderer AddSprite(GameObject go, Sprite sprite, int order)
        {
            var renderer = go.AddComponent<SpriteRenderer>();
            renderer.sprite = sprite;
            renderer.sortingOrder = order;
            // Unlit: the scene has no 2D lights.
            renderer.sharedMaterial = _unlit;
            return renderer;
        }

        internal static void AddKinematicBody(GameObject go)
        {
            var body = go.AddComponent<Rigidbody2D>();
            body.bodyType = RigidbodyType2D.Kinematic;
            body.useFullKinematicContacts = true;
        }

        internal static void Set(UnityEngine.Object target, params (string field, object value)[] values)
        {
            var serialized = new SerializedObject(target);
            foreach ((string field, object value) in values)
            {
                SerializedProperty property = serialized.FindProperty(field);
                if (property == null) throw new ArgumentException($"{target.GetType().Name} has no field '{field}'");
                if (value is Array array)
                {
                    property.arraySize = array.Length;
                    for (int i = 0; i < array.Length; i++)
                        property.GetArrayElementAtIndex(i).objectReferenceValue = (UnityEngine.Object)array.GetValue(i);
                }
                else if (value is int number) property.intValue = number;
                else if (value is float real) property.floatValue = real;
                else if (value is bool flag) property.boolValue = flag;
                else if (value is LayerMask mask) property.intValue = mask.value;
                else if (value is Color colour) property.colorValue = colour;
                else property.objectReferenceValue = (UnityEngine.Object)value;
            }
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        internal static T Data<T>(string name, Action<T> init) where T : ScriptableObject
        {
            string path = $"{Root}/Data/{name}.asset";
            var asset = AssetDatabase.LoadAssetAtPath<T>(path);
            if (asset != null && !_resetData) return asset;
            if (asset == null)
            {
                // Filled before it is written: a reimport later in the build (new art) can reload an asset from
                // disk, and one written empty would come back empty.
                asset = ScriptableObject.CreateInstance<T>();
                init(asset);
                AssetDatabase.CreateAsset(asset, path);
                return asset;
            }
            init(asset);
            EditorUtility.SetDirty(asset);
            return asset;
        }

        static void ConfigureLayers()
        {
            var tags = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
            SerializedProperty layers = tags.FindProperty("layers");
            layers.GetArrayElementAtIndex(PlayerShip).stringValue = nameof(PlayerShip);
            layers.GetArrayElementAtIndex(PlayerShot).stringValue = nameof(PlayerShot);
            layers.GetArrayElementAtIndex(EnemyShip).stringValue = nameof(EnemyShip);
            layers.GetArrayElementAtIndex(EnemyShot).stringValue = nameof(EnemyShot);
            layers.GetArrayElementAtIndex(Pickups).stringValue = nameof(Pickups);
            tags.ApplyModifiedPropertiesWithoutUndo();

            int[] ours = { PlayerShip, PlayerShot, EnemyShip, EnemyShot, Pickups };
            foreach (int a in ours)
                foreach (int b in ours)
                {
                    bool hits = Pair(a, b, PlayerShip, EnemyShip) || Pair(a, b, PlayerShip, EnemyShot) ||
                                Pair(a, b, PlayerShot, EnemyShip) || Pair(a, b, PlayerShip, Pickups);
                    Physics2D.IgnoreLayerCollision(a, b, !hits);
                }
        }

        static bool Pair(int a, int b, int x, int y) => (a == x && b == y) || (a == y && b == x);
    }
}
