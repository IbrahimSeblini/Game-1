using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using static Game.EditorTools.LevelBuilder;

namespace Game.EditorTools
{
    /// <summary>
    /// The game's sound (owner picks, 2026-12-11): the sound effects (Data/Sounds) and the music (Data/Music), with the
    /// import settings each kind needs, and the sound parts of the menu and ending scenes. Written on every build, so
    /// this file is where the volumes live.
    /// </summary>
    internal static class AudioKits
    {
        const string Sfx = Root + "/Audio/SFX/";
        // The explosions of creatures, rocks, crystals, ghosts and bones, named after their EnemyConfig (made with
        // tools/prep_sfx.py). Every other enemy has a plain arcade explosion its size (Blasts).
        const string Deaths = Sfx + "Deaths/";
        const string Blasts = Sfx + "Blasts/";
        const string BossSfx = Sfx + "Bosses/";
        const string Music = Root + "/Audio/Music/";
        const string MenuFile = Music + "Menu/menu_theme.mp3";
        const string EndingFile = Music + "Ending/ending_theme.mp3";
        const string InterludeFile = Music + "Interlude/interlude_theme.mp3";

        /// <summary>How loud the music sits (average level, dB below full scale), under the sound effects.</summary>
        const float MusicLoudness = -23f;
        /// <summary>Boss tracks sit this much louder than the sector music (dB): the big fights.</summary>
        const float BossLift = 2f;
        /// <summary>The menus have no sound effects to make room for (dB).</summary>
        const float MenuLift = 3f;
        /// <summary>The films (ending, interludes): the music carries them (dB).</summary>
        const float EndingLift = 5f;
        /// <summary>Average level (dB) assumed for a track not yet measured.</summary>
        const float UnmeasuredLoudness = -14f;

        static readonly string[] SectorNames =
            { "Earth", "Pallas", "Ruby", "Red Ghost", "Planet Vega's frontier", "The Dark Moon", "Outer Rings", "Planet Vega" };
        // Each sector's three tracks: deep void, synthwave, orchestral (owner: three per sector).
        static readonly string[] Styles = { "A", "B", "C" };

        // Boss data, track file, and where its loop starts and ends (seconds, from the looping take).
        static readonly (string boss, string file, float loopStart, float loopEnd)[] Bosses =
        {
            ("BossGraxHornAttacks", "boss_grax", 75.906f, 254.186f),
            ("BossSkarvoAttacks", "boss_skarvo", 82.361f, 216.012f),
            ("BossRuvaneAttacks", "boss_ruvane", 75.836f, 214.157f),
            ("BossMirethAttacks", "boss_mireth", 71.843f, 240.532f),
            ("BossBlakiAttacks", "boss_blaki", 74.420f, 225.272f),
            ("BossGodaAttacks", "boss_goda", 75.743f, 221.915f),
            ("BossMinosAttacks", "boss_minos", 77.903f, 218.291f),
            ("BossEmperorAttacks", "boss_vega", 86.959f, 266.940f)
        };

        // The plain explosions, small to big: blast_{size}_{take}.wav, for enemies drawn up to that size.
        static readonly (string size, float upToScale)[] BlastSizes =
            { ("tiny", 0.9f), ("small", 1.2f), ("medium", 1.5f), ("large", 2f), ("huge", float.MaxValue) };
        // Arcade explosions vary a little in pitch; one type's come no closer together than this (seconds).
        const float BlastGap = 0.06f, BlastPitchJitter = 0.06f;

        // A level's own track (owner: level 40 builds up to the final boss), played from its start.
        static readonly (int level, string file)[] LevelTracks = { (40, "level40_final_approach") };

        // Boss attack sounds: a charge rises to the moment the attack fires, then the fire, then (for some) an end.
        // Volumes, and the shortest gap between two fire sounds of one attack (hands and bars come in quick turns).
        const float ChargeVolume = 0.55f, FireVolume = 0.75f, SustainVolume = 0.6f, EndVolume = 0.6f, FireGap = 0.2f;
        const float BossPitchJitter = 0.03f;

        /// <summary>One attack's sounds: file names in Audio/SFX/Bosses ("" for none).</summary>
        readonly struct Move
        {
            public readonly BossAttackKind Kind;
            public readonly string Charge, Fire, End;
            public readonly bool Sustain, Ducks;

            public Move(BossAttackKind kind, string charge, string fire, string end = "", bool sustain = false,
                bool ducks = false)
            {
                Kind = kind;
                Charge = charge;
                Fire = fire;
                End = end;
                Sustain = sustain;
                Ducks = ducks;
            }
        }

        // Every boss shares its signature charge on its plain attacks (fans, rings, summons): its own family of sounds.
        static Move[] Plain(string boss) =>
            new[]
            {
                new Move(BossAttackKind.AimedFan, boss + "_charge", boss + "_fan"),
                new Move(BossAttackKind.Ring, boss + "_charge", boss + "_ring"),
                new Move(BossAttackKind.Summon, boss + "_charge", boss + "_summon")
            };

        // A beam's three parts: it charges, roars while it fires, and switches off cleanly (owner).
        static Move Beam(BossAttackKind kind, string name, bool ducks = false) =>
            new(kind, name + "_charge", name, name + "_end", sustain: true, ducks: ducks);

        static readonly (string boss, Move[] moves)[] BossMoves =
        {
            ("BossGraxHornAttacks", Plain("grax")),
            ("BossSkarvoAttacks", Plain("skarvo").Append(Beam(BossAttackKind.Beam, "skarvo_beam")).ToArray()),
            ("BossRuvaneAttacks", Plain("ruvane").Append(Beam(BossAttackKind.Beam, "ruvane_beam")).ToArray()),
            ("BossMirethAttacks", Plain("mireth").Concat(new[]
            {
                new Move(BossAttackKind.Web, "mireth_charge", "mireth_web"),
                new Move(BossAttackKind.Descend, "mireth_drop", "mireth_ring"),
                new Move(BossAttackKind.Shuffle, "", "mireth_shuffle")
            }).ToArray()),
            ("BossBlakiAttacks", Plain("blaki").Concat(new[]
            {
                Beam(BossAttackKind.Beam, "blaki_beam"), Beam(BossAttackKind.Tractor, "blaki_tractor")
            }).ToArray()),
            ("BossGodaAttacks", Plain("goda").Concat(new[]
            {
                new Move(BossAttackKind.Grab, "goda_charge", "goda_grab"),
                new Move(BossAttackKind.Pierce, "goda_drill_charge", "goda_drill"),
                new Move(BossAttackKind.HeadRockets, "goda_rocket_charge", "goda_rocket"),
                new Move(BossAttackKind.Clap, "goda_clap_charge", "goda_clap")
            }).ToArray()),
            ("BossMinosAttacks", Plain("minos").Concat(new[]
            {
                new Move(BossAttackKind.Lash, "minos_lash_charge", "minos_lash"),
                Beam(BossAttackKind.Tractor, "minos_tractor"),
                new Move(BossAttackKind.Thunder, "minos_thunder_charge", "minos_thunder"),
                Beam(BossAttackKind.Beam, "minos_beam"),
                Beam(BossAttackKind.Whirl, "minos_whirl")
            }).ToArray()),
            ("BossEmperorAttacks", Plain("vega").Concat(new[]
            {
                new Move(BossAttackKind.Descend, "vega_charge", "vega_ring"),
                Beam(BossAttackKind.Lance, "vega_lance", ducks: true),
                new Move(BossAttackKind.FinGlaives, "vega_fins_charge", "vega_fins"),
                new Move(BossAttackKind.Broadside, "vega_broadside_charge", "vega_broadside"),
                Beam(BossAttackKind.Pendulum, "vega_pendulum"),
                new Move(BossAttackKind.StasisNet, "vega_stasis_charge", "vega_stasis", "vega_stasis_end"),
                new Move(BossAttackKind.Grid, "vega_grid_charge", "vega_grid"),
                new Move(BossAttackKind.StormHalo, "vega_halo_charge", "vega_halo"),
                Beam(BossAttackKind.Embers, "vega_embers")
            }).ToArray())
        };

        // The menu track's loop (seconds, from its looping take).
        const float MenuLoopStart = 75.326f, MenuLoopEnd = 192.990f;
        // The ending film's track: when it starts in the film, where in the track, and its fade in (seconds). Started
        // 5.1 s in, the swell it builds to (19.3 s into the track) lands on the planet's blast (14.2 s into the film).
        const float EndingDelay = 0f, EndingStartAt = 5.1f, EndingFadeIn = 2f;
        // The interludes' track opens on its fanfare: from its start, at once, as the film fades in from black.
        const float InterludeDelay = 0f, InterludeStartAt = 0f, InterludeFadeIn = 0.5f;

        // Each track's measured average level (RMS dB, read through Unity's decoder), so all play equally loud.
        static readonly Dictionary<string, float> Loudness = new()
        {
            { "s1_A", -15.7f }, { "s1_B", -17.8f }, { "s1_C", -16.4f },
            { "s2_A", -13.5f }, { "s2_B", -16.0f }, { "s2_C", -14.9f },
            { "s3_A", -15.3f }, { "s3_B", -16.3f }, { "s3_C", -18.0f },
            { "s4_A", -14.9f }, { "s4_B", -15.1f }, { "s4_C", -16.8f },
            { "s5_A", -13.3f }, { "s5_B", -15.4f }, { "s5_C", -16.5f },
            { "s6_A", -14.1f }, { "s6_B", -15.3f }, { "s6_C", -15.4f },
            { "s7_A", -15.7f }, { "s7_B", -15.4f }, { "s7_C", -16.5f },
            { "s8_A", -17.1f }, { "s8_B", -16.1f }, { "s8_C", -17.5f },
            { "boss_grax", -16.2f }, { "boss_skarvo", -16.2f }, { "boss_ruvane", -16.7f }, { "boss_mireth", -16.8f },
            { "boss_blaki", -16.2f }, { "boss_goda", -14.5f }, { "boss_minos", -16.0f }, { "boss_vega", -17.3f },
            { "menu_theme", -16.1f }, { "ending_theme", -18.2f }, { "interlude_theme", -18.8f }, { "level40_final_approach", -16.0f }
        };

        /// <summary>The game's sound effects. Shots have no sound (owner).</summary>
        internal static SoundBank Sounds()
        {
            SoundBank bank = Data<SoundBank>("Sounds", _ => { });
            bank.enemyHit = Effect("enemy_hit", 0.35f, 0.06f, 0.08f);
            bank.deaths = DeathSounds();
            bank.blasts = BlastSounds();
            bank.enemyExplosion = Effect("small_kill", 0.35f, 0.07f, 0.07f);
            bank.bigExplosion = Effect("big_kill", 0.55f, 0.15f, 0.05f);
            bank.bigExplosionScale = 1.5f;
            bank.bossExplosion = Effect("boss_explosion", 0.9f, 0f, 0f, ducks: true);
            bank.bossWarning = Effect("boss_warning", 0.75f, 0f, 0f, ducks: true);
            bank.playerHit = Effect("player_hit", 0.6f, 0.1f, 0.04f);
            bank.playerExplosion = Effect("player_explosion", 0.8f);
            bank.levelComplete = Effect("level_complete", 0.8f);
            // The chosen chime was made quiet: full volume.
            bank.gold = Effect("gold", 1f);
            bank.pickup = Effect("powerup", 0.7f, 0f, 0.03f);
            bank.powerDown = Effect("power_down", 0.5f);
            bank.starLance = Effect("lance", 0.75f, 0f, 0f, ducks: true);
            bank.shieldBlock = Effect("shield_block", 0.6f);
            bank.click = Effect("ui_click", 0.6f, 0f, 0.03f);
            // Written now: a reimport later in the build can reload the asset from disk.
            EditorUtility.SetDirty(bank);
            AssetDatabase.SaveAssetIfDirty(bank);
            return bank;
        }

        // Every enemy type with a sound of its own; full trim, so its size alone sets how loud it is.
        static SoundBank.Death[] DeathSounds()
        {
            var deaths = new List<SoundBank.Death>();
            foreach (string guid in AssetDatabase.FindAssets("t:EnemyConfig", new[] { Root + "/Data" }))
            {
                var config = AssetDatabase.LoadAssetAtPath<EnemyConfig>(AssetDatabase.GUIDToAssetPath(guid));
                string path = $"{Deaths}{config.name}.wav";
                if (!File.Exists(path)) continue;
                deaths.Add(new SoundBank.Death { enemy = config, sound = Clip(path, 1f, 0.06f, 0.05f, false) });
            }
            return deaths.OrderBy(d => d.enemy.name).ToArray();
        }

        // Each size's takes; full trim, so the enemy's size alone sets how loud it is.
        static SoundBank.Blast[] BlastSounds()
        {
            var blasts = new List<SoundBank.Blast>();
            foreach (var (size, upToScale) in BlastSizes)
            {
                AudioClip[] takes = Directory.GetFiles(Blasts, $"blast_{size}_*.wav").OrderBy(f => f)
                    .Select(f => Clip(f.Replace('\\', '/'), 1f, 0f, 0f, false).clip).ToArray();
                if (takes.Length == 0) continue;
                blasts.Add(new SoundBank.Blast
                {
                    upToScale = upToScale, takes = takes,
                    sound = new SoundBank.Sound
                        { clip = takes[0], volume = 1f, minInterval = BlastGap, pitchJitter = BlastPitchJitter }
                });
            }
            return blasts.ToArray();
        }

        /// <summary>Each boss's attack sounds (Data/BossSounds), written on every build.</summary>
        internal static BossSounds[] BossSounds()
        {
            if (!AssetDatabase.IsValidFolder(Root + "/Data/BossSounds"))
                AssetDatabase.CreateFolder(Root + "/Data", "BossSounds");
            var sets = new List<BossSounds>();
            foreach (var (boss, moves) in BossMoves)
            {
                var config = AssetDatabase.LoadAssetAtPath<BossConfig>($"{Root}/Data/{boss}.asset");
                if (config == null) continue;
                BossSounds.Move[] made = moves.Select(m => new BossSounds.Move
                {
                    kind = m.Kind, sustain = m.Sustain,
                    charge = BossSound(m.Charge, ChargeVolume, 0f, false),
                    fire = BossSound(m.Fire, m.Sustain ? SustainVolume : FireVolume, FireGap, m.Ducks),
                    end = BossSound(m.End, EndVolume, 0f, false)
                }).ToArray();
                BossSounds set = Data<BossSounds>("BossSounds/" + boss.Replace("Attacks", "Sounds"), _ => { });
                set.boss = config;
                set.moves = made;
                EditorUtility.SetDirty(set);
                AssetDatabase.SaveAssetIfDirty(set);
                sets.Add(set);
            }
            return sets.ToArray();
        }

        // A charge or sustained sound plays at its own pitch (BossVoice); the others vary a little each time.
        static SoundBank.Sound BossSound(string name, float volume, float minInterval, bool ducks)
        {
            if (string.IsNullOrEmpty(name)) return default;
            string path = $"{BossSfx}{name}.wav";
            if (!File.Exists(path)) return default;
            return Clip(path, volume, minInterval, BossPitchJitter, ducks);
        }

        /// <summary>Three tracks per sector, one per boss, the menus' track and the ending film's.</summary>
        internal static MusicCatalog MusicCatalog()
        {
            var sectors = new MusicCatalog.Sector[SectorNames.Length];
            for (int s = 0; s < sectors.Length; s++)
            {
                var tracks = new List<MusicCatalog.Track>();
                foreach (string style in Styles)
                {
                    string path = $"{Music}Sectors/s{s + 1}_{style}.mp3";
                    if (!File.Exists(path)) continue;
                    tracks.Add(Track(path, AudioClipLoadType.Streaming, 0f));
                }
                sectors[s] = new MusicCatalog.Sector { name = SectorNames[s], tracks = tracks.ToArray() };
            }
            var bosses = new List<MusicCatalog.BossTrack>();
            foreach (var (boss, file, loopStart, loopEnd) in Bosses)
            {
                string path = $"{Music}Bosses/{file}.mp3";
                var config = AssetDatabase.LoadAssetAtPath<BossConfig>($"{Root}/Data/{boss}.asset");
                if (config == null || !File.Exists(path)) continue;
                bosses.Add(new MusicCatalog.BossTrack
                {
                    boss = config, track = Track(path, AudioClipLoadType.DecompressOnLoad, BossLift),
                    loopStart = loopStart, loopEnd = loopEnd
                });
            }
            var levels = new List<MusicCatalog.LevelTrack>();
            foreach (var (level, file) in LevelTracks)
            {
                string path = $"{Music}Levels/{file}.mp3";
                if (File.Exists(path))
                    levels.Add(new MusicCatalog.LevelTrack
                        { level = level, track = Track(path, AudioClipLoadType.Streaming, 0f) });
            }
            var menu = new MusicCatalog.MenuTrack
            {
                track = Track(MenuFile, AudioClipLoadType.DecompressOnLoad, MenuLift),
                loopStart = MenuLoopStart, loopEnd = MenuLoopEnd
            };
            var ending = new MusicCatalog.FilmTrack
            {
                track = Track(EndingFile, AudioClipLoadType.Streaming, EndingLift),
                delay = EndingDelay, startAt = EndingStartAt, fadeIn = EndingFadeIn
            };
            var interlude = new MusicCatalog.FilmTrack
            {
                track = Track(InterludeFile, AudioClipLoadType.Streaming, EndingLift),
                delay = InterludeDelay, startAt = InterludeStartAt, fadeIn = InterludeFadeIn
            };
            // Filled after the imports above, and written at once, so a later reimport can't bring back an old copy.
            MusicCatalog catalog = Data<MusicCatalog>("Music", _ => { });
            catalog.sectors = sectors;
            catalog.bosses = bosses.ToArray();
            catalog.levels = levels.ToArray();
            catalog.menu = menu;
            catalog.ending = ending;
            catalog.interlude = interlude;
            EditorUtility.SetDirty(catalog);
            AssetDatabase.SaveAssetIfDirty(catalog);
            return catalog;
        }

        /// <summary>The gold chime on a menu screen, whenever gold is spent there.</summary>
        internal static void AddPurchaseSound(GameObject host)
        {
            var source = host.AddComponent<AudioSource>();
            source.playOnAwake = false;
            Set(host.AddComponent<PurchaseSound>(), ("bank", Sounds()), ("source", source));
        }

        /// <summary>The menus' music, carried from one menu scene to the next (one per scene; the first keeps playing).</summary>
        internal static void AddMenuMusic()
        {
            var host = new GameObject("MenuMusic");
            Set(host.AddComponent<MenuMusic>(), ("catalog", MusicCatalog()), ("voices", LevelBuilder.Voices(host, 2)));
        }

        /// <summary>A film's music (the ending's or the interludes').</summary>
        internal static void AddFilmMusic(Film film, FilmMusic.Score score)
        {
            var host = new GameObject("FilmMusic");
            var source = host.AddComponent<AudioSource>();
            source.playOnAwake = false;
            Set(host.AddComponent<FilmMusic>(), ("catalog", MusicCatalog()), ("score", (int)score), ("film", film),
                ("source", source));
        }

        /// <summary>
        /// The click on every button in the open scene, but <paramref name="silent"/> ones (ship abilities, which have
        /// their own sounds). Copies made of a button while the game runs click too.
        /// </summary>
        internal static void AddClickSounds(params Button[] silent)
        {
            SoundBank.Sound click = Sounds().click;
            foreach (Button button in Object.FindObjectsByType<Button>(FindObjectsInactive.Include))
                if (!silent.Contains(button) && !button.TryGetComponent(out ClickSound _))
                    Set(button.gameObject.AddComponent<ClickSound>(), ("click.clip", click.clip),
                        ("click.volume", click.volume), ("click.pitchJitter", click.pitchJitter));
        }

        /// <summary>The ship-ability buttons in the open level (Star Lance, the plane's special): they make no click.</summary>
        internal static Button[] AbilityButtons() =>
            Object.FindObjectsByType<SpecialHud>(FindObjectsInactive.Include)
                .Cast<Object>()
                .Concat(Object.FindObjectsByType<AbilityHud>(FindObjectsInactive.Include))
                .Select(hud => new SerializedObject(hud).FindProperty("button").objectReferenceValue as Button)
                .Where(button => button != null)
                .ToArray();

        static SoundBank.Sound Effect(string name, float volume, float minInterval = 0f, float pitchJitter = 0f,
            bool ducks = false) => Clip($"{Sfx}{name}.wav", volume, minInterval, pitchJitter, ducks);

        static SoundBank.Sound Clip(string path, float volume, float minInterval, float pitchJitter, bool ducks) => new()
        {
            clip = Import(path, AudioClipLoadType.DecompressOnLoad, AudioCompressionFormat.PCM, true),
            volume = volume, minInterval = minInterval, pitchJitter = pitchJitter, ducksMusic = ducks
        };

        static MusicCatalog.Track Track(string path, AudioClipLoadType load, float lift)
        {
            AudioClip clip = Import(path, load, AudioCompressionFormat.Vorbis, false);
            float loudness = Loudness.TryGetValue(Path.GetFileNameWithoutExtension(path), out float db)
                ? db
                : UnmeasuredLoudness;
            return new MusicCatalog.Track
                { clip = clip, volume = Mathf.Clamp01(Mathf.Pow(10f, (MusicLoudness + lift - loudness) / 20f)) };
        }

        // Only reimports when a setting changes: encoding the long tracks is slow.
        static AudioClip Import(string path, AudioClipLoadType load, AudioCompressionFormat format, bool preload)
        {
            if (AssetImporter.GetAtPath(path) == null) AssetDatabase.ImportAsset(path);
            if (AssetImporter.GetAtPath(path) is not AudioImporter importer)
                throw new FileNotFoundException("Missing sound: " + path);
            AudioImporterSampleSettings settings = importer.defaultSampleSettings;
            bool changed = settings.loadType != load || settings.compressionFormat != format ||
                           settings.preloadAudioData != preload || importer.loadInBackground == preload;
            if (changed)
            {
                settings.loadType = load;
                settings.compressionFormat = format;
                settings.quality = 0.7f;
                settings.preloadAudioData = preload;
                importer.defaultSampleSettings = settings;
                importer.loadInBackground = !preload;
                importer.SaveAndReimport();
            }
            return AssetDatabase.LoadAssetAtPath<AudioClip>(path);
        }
    }
}
