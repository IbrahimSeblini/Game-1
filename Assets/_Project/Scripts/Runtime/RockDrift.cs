using UnityEngine;

namespace Game
{
    /// <summary>A breakable asteroid: drifts down and across, slowly turning; some come in from the side.</summary>
    [RequireComponent(typeof(Enemy))]
    public class RockDrift : MonoBehaviour
    {
        [SerializeField] RockConfig config;
        [SerializeField] Transform visual;

        Enemy _enemy;
        float _sideways, _spin;

        void Awake() => _enemy = GetComponent<Enemy>();

        void OnEnable()
        {
            float towardsMiddle = transform.position.x > 0f ? -1f : 1f;
            _sideways = towardsMiddle * Random.Range(config.drift.x, config.drift.y);
            if (config.fromSide)
            {
                float y = Random.Range(config.sideHeight.x, config.sideHeight.y);
                transform.position = new Vector3(-towardsMiddle * config.sideEntryX, y, 0f);
                _sideways = towardsMiddle * Random.Range(config.sideSpeed.x, config.sideSpeed.y);
            }
            _spin = Random.Range(-config.spin, config.spin);
            visual.localRotation = Quaternion.Euler(0f, 0f, Random.Range(0f, 360f));
        }

        /// <summary>Sets the sideways speed (a piece of a broken rock flies apart).</summary>
        public void Push(float sideways) => _sideways = sideways;

        void Update()
        {
            transform.position += new Vector3(_sideways, -_enemy.Config.fallSpeed, 0f) * Time.deltaTime;
            visual.Rotate(0f, 0f, _spin * Time.deltaTime);
        }
    }
}
