using UnityEngine;

namespace Game
{
    /// <summary>
    /// A porthole mine: dropped one after another, the mines glide out to places side by side, forming a line across
    /// the screen below the Emperor, then the whole line sinks slowly down the screen.
    /// </summary>
    [RequireComponent(typeof(Enemy))]
    public class MineDrift : MonoBehaviour, IEnemyPart
    {
        [SerializeField] PortholeMineConfig config;

        // The line being laid: mines dropped close together belong to the same line.
        static int _lineCount, _nextPlace;
        static float _lastDrop = float.NegativeInfinity;

        Vector2 _from, _to;
        float _clock;

        public PortholeMineConfig Config => config;
        /// <summary>Which line it belongs to, and its place in it (0 is leftmost).</summary>
        public int Line { get; private set; }
        public int Place { get; private set; }
        /// <summary>It has reached its place in the line.</summary>
        public bool Settled => _clock >= config.glideTime;

        public void Arm(in EnemyContext context)
        {
            if (Time.time - _lastDrop > config.newLineAfter || _nextPlace >= config.places)
            {
                _lineCount++;
                _nextPlace = 0;
            }
            _lastDrop = Time.time;
            Line = _lineCount;
            // Places fill from the middle outwards, so a short line still blocks the middle.
            int order = _nextPlace++;
            int middle = config.places / 2, step = (order + 1) / 2;
            Place = Mathf.Clamp(order % 2 == 1 ? middle - step : middle + step, 0, config.places - 1);

            _from = transform.position;
            float spacing = config.halfWidth * 2f / (config.places - 1);
            _to = new Vector2(-config.halfWidth + Place * spacing, _from.y - config.drop);
            _clock = 0f;
        }

        void Update()
        {
            _clock += Time.deltaTime;
            if (!Settled)
            {
                transform.position = Vector2.Lerp(_from, _to, Mathf.SmoothStep(0f, 1f, _clock / config.glideTime));
                return;
            }
            transform.position += Vector3.down * (config.sinkSpeed * Time.deltaTime);
        }
    }
}
