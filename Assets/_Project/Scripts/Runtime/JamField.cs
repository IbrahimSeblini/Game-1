using UnityEngine;

namespace Game
{
    /// <summary>
    /// The Jammer: a shimmering circle round it. While the ship is inside, its guns (and the wingmen's) do not fire;
    /// shoot the Jammer from outside the circle. The Star Lance still works.
    /// </summary>
    public class JamField : MonoBehaviour, IEnemyPart
    {
        [SerializeField] JamConfig config;

        PlayerWeapon _guns;

        public JamConfig Config => config;

        public void Arm(in EnemyContext context) =>
            _guns = context.Target != null ? context.Target.GetComponent<PlayerWeapon>() : null;

        void Update()
        {
            if (_guns == null || !_guns.gameObject.activeSelf) return;
            if (Vector2.Distance(_guns.transform.position, transform.position) < config.radius) _guns.Jam();
        }
    }
}
