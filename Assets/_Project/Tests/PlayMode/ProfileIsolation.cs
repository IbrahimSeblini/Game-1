using NUnit.Framework;
using UnityEngine;

namespace Game.Tests.PlayMode
{
    /// <summary>A profile kept in memory: what was saved is kept as JSON, like the real file.</summary>
    public sealed class MemoryProfileStore : IProfileStore
    {
        string _json;

        public int Saves { get; private set; }
        public ProfileData Saved => _json == null ? null : JsonUtility.FromJson<ProfileData>(_json);

        public ProfileData Load() => Saved;

        public void Save(ProfileData data)
        {
            _json = JsonUtility.ToJson(data);
            Saves++;
        }
    }

    /// <summary>Every play-mode test uses a profile in memory: tests never touch a saved game.</summary>
    [SetUpFixture]
    public class ProfileIsolation
    {
        [OneTimeSetUp]
        public void UseMemory() => Profile.Store = new MemoryProfileStore();

        [OneTimeTearDown]
        public void Restore() => Profile.Store = null;
    }
}
