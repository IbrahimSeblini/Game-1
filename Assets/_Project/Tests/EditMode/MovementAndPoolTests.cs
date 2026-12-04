using NUnit.Framework;
using UnityEngine;

namespace Game.Tests.EditMode
{
    public class MovementAndPoolTests
    {
        [Test]
        public void Clamp_KeepsShipInsideBounds()
        {
            Vector2 result = PlayerMovement.Clamp(new Vector2(50f, -50f), new Vector2(9f, 5f));
            Assert.AreEqual(new Vector2(9f, -5f), result);
        }

        [Test]
        public void Pool_ReusesReleasedInstance_AndIgnoresDoubleRelease()
        {
            var prefab = new GameObject("prefab").transform;
            var parent = new GameObject("parent").transform;
            var pool = new Pool<Transform>(prefab, parent, 0);

            Transform first = pool.Get(Vector3.zero);
            pool.Release(first);
            pool.Release(first);

            Assert.AreSame(first, pool.Get(Vector3.zero));
            Assert.AreNotSame(first, pool.Get(Vector3.zero));

            Object.DestroyImmediate(parent.gameObject);
            Object.DestroyImmediate(prefab.gameObject);
        }
    }
}
