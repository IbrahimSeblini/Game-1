using System;
using System.IO;
using UnityEngine;

namespace Game
{
    /// <summary>Where the profile is kept.</summary>
    public interface IProfileStore
    {
        /// <summary>The saved profile, or null when there is none.</summary>
        ProfileData Load();

        void Save(ProfileData data);
    }

    /// <summary>
    /// A JSON file in the player's data folder. A save writes a new file that then replaces the old one, which is kept
    /// as a backup; loading falls back to the backup when the file is missing or damaged.
    /// The Editor uses its own file, so playing and testing in the Editor never touch the game's profile.
    /// </summary>
    public sealed class FileProfileStore : IProfileStore
    {
        readonly string _path;

        public FileProfileStore(string path = null) => _path = path ?? DefaultPath;

        public static string DefaultPath =>
            Path.Combine(Application.persistentDataPath, Application.isEditor ? "profile-editor.json" : "profile.json");

        public string FilePath => _path;
        public string BackupPath => _path + ".bak";
        string NewPath => _path + ".new";

        public ProfileData Load() => Read(_path) ?? Read(BackupPath);

        public void Save(ProfileData data)
        {
            string folder = Path.GetDirectoryName(_path);
            if (!string.IsNullOrEmpty(folder)) Directory.CreateDirectory(folder);
            File.WriteAllText(NewPath, JsonUtility.ToJson(data, true));
            if (File.Exists(_path)) File.Replace(NewPath, _path, BackupPath);
            else File.Move(NewPath, _path);
        }

        static ProfileData Read(string path)
        {
            try
            {
                if (!File.Exists(path)) return null;
                string text = File.ReadAllText(path);
                if (string.IsNullOrWhiteSpace(text)) return null;
                var data = JsonUtility.FromJson<ProfileData>(text);
                if (data == null || data.version <= 0) return null;
                data.upgrades ??= new();
                data.levelsWon ??= new();
                data.planes ??= new();
                data.plane ??= "";
                return data;
            }
            catch (Exception e)
            {
                Debug.LogWarning($"The saved profile {path} could not be read: {e.Message}");
                return null;
            }
        }
    }

    /// <summary>Keeps nothing: a run that must leave the player's saved game alone (frame-time runs).</summary>
    public sealed class TransientProfileStore : IProfileStore
    {
        public ProfileData Load() => null;

        public void Save(ProfileData data) { }
    }
}
