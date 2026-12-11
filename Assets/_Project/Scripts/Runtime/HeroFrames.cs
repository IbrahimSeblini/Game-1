using UnityEngine;

namespace Game
{
    /// <summary>
    /// Animates the hero's picture: plays its engine loop, and swaps to the half or fully banked loop on the side it
    /// is turning to (lean from ShipBank). Runs in Update, so OutlineFrames and DropShadow follow in the same frame.
    /// </summary>
    public class HeroFrames : MonoBehaviour
    {
        [SerializeField] HeroAnimationConfig config;
        [SerializeField] ShipBank bank;
        [SerializeField] SpriteRenderer body;
        [SerializeField] Sprite[] level;
        [SerializeField] Sprite[] halfLeft;
        [SerializeField] Sprite[] fullLeft;
        [SerializeField] Sprite[] halfRight;
        [SerializeField] Sprite[] fullRight;

        float _age;

        /// <summary>The loop shown now, for tests.</summary>
        public Sprite[] Showing { get; private set; }

        public Sprite[] Level => level;
        public Sprite[] FullLeft => fullLeft;
        public Sprite[] FullRight => fullRight;

        void OnEnable() => _age = 0f;

        /// <summary>Shows another plane's loops (PlaneLoadout, as a level starts).</summary>
        public void Use(Sprite[] level, Sprite[] halfLeft, Sprite[] fullLeft, Sprite[] halfRight, Sprite[] fullRight)
        {
            this.level = level; this.halfLeft = halfLeft; this.fullLeft = fullLeft;
            this.halfRight = halfRight; this.fullRight = fullRight;
            body.sprite = level[0];
        }

        void Update()
        {
            _age += Time.deltaTime;
            Showing = Pick(bank != null ? bank.Lean : 0f);
            if (Showing == null || Showing.Length == 0) return;
            body.sprite = Showing[(int)(_age * config.framesPerSecond) % Showing.Length];
        }

        Sprite[] Pick(float lean)
        {
            float amount = Mathf.Abs(lean);
            if (amount < config.halfBankAt) return level;
            bool left = lean < 0f;
            if (amount < config.fullBankAt) return left ? halfLeft : halfRight;
            return left ? fullLeft : fullRight;
        }
    }
}
