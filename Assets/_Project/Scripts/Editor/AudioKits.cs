using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using static Game.EditorTools.LevelBuilder;

namespace Game.EditorTools
{
    /// <summary>
    /// The game's sound (owner picks, 2026-12-11): the level's sound effects (Data/Sounds) and its music (Data/Music),
    /// with the import settings each kind needs. Written on every build, so this file is where the volumes live.
    /// </summary>
    internal static class AudioKits
    {
        const string Sfx = Root + "/Audio/SFX/";
        const string Music = Root + "/Audio/Music/";

        /// <summary>How loud the music sits (average level, dB below full scale), under the sound effects.</summary>
        const float MusicLoudness = -23f;
        /// <summary>Boss tracks sit this much louder than the sector music (dB): the big fights.</summary>
        const float BossLift = 2f;
        /// <summary>Average level (dB) assumed for a track not yet measured.</summary>
        const float UnmeasuredLoudness = -14f;

        static readonly string[] SectorNames =
            { "Earth", "Pallas", "Ruby", "Red Ghost", "Zharuun's frontier", "The Dark Moon", "Outer Rings", "Planet Vega" };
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
            ("BossEmperorAttacks", "boss_vega", 86.796f, 237.855f)
        };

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
            { "boss_blaki", -16.2f }, { "boss_goda", -14.5f }, { "boss_minos", -16.0f }, { "boss_vega", -17.9f }
        };

        /// <summary>The level's sound effects. The player's own shots have no sound (owner).</summary>
        internal static SoundBank Sounds()
        {
            SoundBank bank = Data<SoundBank>("Sounds", _ => { });
            bank.enemyShot = Effect("enemy_shot", 0.3f, 0.08f, 0.05f);
            bank.enemyHit = Effect("enemy_hit", 0.35f, 0.06f, 0.08f);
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
            // Written now: a reimport later in the build can reload the asset from disk.
            EditorUtility.SetDirty(bank);
            AssetDatabase.SaveAssetIfDirty(bank);
            return bank;
        }

        /// <summary>Three tracks per sector and one per boss.</summary>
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
            // Filled after the imports above, and written at once, so a later reimport can't bring back an old copy.
            MusicCatalog catalog = Data<MusicCatalog>("Music", _ => { });
            catalog.sectors = sectors;
            catalog.bosses = bosses.ToArray();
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

        static SoundBank.Sound Effect(string name, float volume, float minInterval = 0f, float pitchJitter = 0f,
            bool ducks = false) => new()
        {
            clip = Import($"{Sfx}{name}.wav", AudioClipLoadType.DecompressOnLoad, AudioCompressionFormat.PCM, true),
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
