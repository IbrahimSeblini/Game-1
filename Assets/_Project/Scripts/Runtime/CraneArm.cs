using System.Collections.Generic;
using UnityEngine;

namespace Game
{
    /// <summary>
    /// The Crane: holds at the screen's edge and swings its long girder arm up and down across the screen. The arm
    /// hurts the ship and stops its shots (it carries a hazard and a shot wall); only the cab can be destroyed.
    /// The crane is drawn from the side: its picture stays upright with the boom towards the middle, and the girder hangs
    /// from the boom's tip.
    /// </summary>
    public class CraneArm : MonoBehaviour, IEnemyPart, IMarksDanger
    {
        [SerializeField] CraneConfig config;
        [Tooltip("The arm's pivot at the cab; the arm runs along its local down (the crane's front).")]
        [SerializeField] Transform arm;
        [Tooltip("The picture (kept upright) and the renderers drawn from it (flipped to face the middle).")]
        [SerializeField] Transform picture;
        [SerializeField] SpriteRenderer[] flipped;

        /// <summary>The bot sees the arm as a row of spots this far apart.</summary>
        const float SpotStep = 0.8f, SpotMargin = 0.1f;
        float _clock, _fireRate = 1f, _lastAngle;
        IHoldsStill _hold;

        public CraneConfig Config => config;
        /// <summary>The arm's angle now, in degrees from pointing at the middle of the screen.</summary>
        public float Angle { get; private set; }
        /// <summary>How far the girder is out, 0 (folded in while it arrives or leaves) to 1.</summary>
        public float Extension { get; private set; }

        void Awake() => _hold = GetComponent<IHoldsStill>();

        public void Arm(in EnemyContext context)
        {
            _fireRate = Mathf.Max(0.1f, context.Difficulty.fireRate);
            // Starts at one end of the swing, picked at random, so two cranes do not move together.
            _clock = Random.value < 0.5f ? 0f : 0.5f;
            Turn(0f);
            _lastAngle = Angle;
            SetExtension(0f);
        }

        void Update()
        {
            Turn(Time.deltaTime);
            bool reaching = _hold == null || _hold.IsHolding;
            SetExtension(Mathf.MoveTowards(Extension, reaching ? 1f : 0f, Time.deltaTime / config.extendTime));
        }

        void SetExtension(float share)
        {
            Extension = share;
            arm.gameObject.SetActive(share > 0.01f);
            arm.localScale = new Vector3(1f, Mathf.Max(0.01f, share), 1f);
        }

        // After the movement: the crane may have been turned to face across the screen.
        void LateUpdate()
        {
            float side = transform.position.x < 0f ? -1f : 1f;
            picture.rotation = Quaternion.identity;
            foreach (SpriteRenderer r in flipped) r.flipX = side > 0f;
            arm.position = transform.position + new Vector3(-side * config.boomTip.x, config.boomTip.y, 0f);
        }

        void Turn(float deltaTime)
        {
            _lastAngle = Angle;
            _clock += deltaTime * _fireRate / config.period;
            float share = 0.5f - 0.5f * Mathf.Cos(_clock * 2f * Mathf.PI);
            Angle = Mathf.Lerp(config.swingFrom, config.swingTo, share);
            arm.localRotation = Quaternion.Euler(0f, 0f, Angle);
        }

        public void AddDanger(List<DangerSpot> into)
        {
            Vector2 pivot = arm.position, along = -arm.up;
            float turn = (Angle - _lastAngle) * Mathf.Deg2Rad / Mathf.Max(Time.deltaTime, 0.0001f);
            if (Extension <= 0.01f) return;
            for (float d = SpotStep; d <= config.length * Extension; d += SpotStep)
            {
                // A point on a turning arm moves across it, faster the further out it is.
                Vector2 across = new Vector2(-along.y, along.x) * (turn * d);
                into.Add(new DangerSpot { Position = pivot + along * d, Velocity = across, Radius = config.halfWidth + SpotMargin });
            }
        }
    }
}
