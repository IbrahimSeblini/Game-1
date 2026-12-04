using NUnit.Framework;

namespace Game.Tests
{
    public class SmokeTests
    {
        [Test]
        public void SaveVersion_IsPositive()
        {
            Assert.Greater(GameInfo.SaveVersion, 0);
        }
    }
}
