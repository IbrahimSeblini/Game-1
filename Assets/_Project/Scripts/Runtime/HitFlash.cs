using UnityEngine;

namespace Game
{
    /// <summary>Briefly tints the sprite when the enemy takes a hit.</summary>
    [RequireComponent(typeof(Enemy))]
    public class HitFlash : MonoBehaviour
    {
        [SerializeField] SpriteRenderer body;
        [SerializeField] Color flashColor = new(1f, 0.45f, 0.45f);
        [SerializeField] float duration = 0.06f;
        [Tooltip("Untinted time after a flash before the next, so steady fire blinks instead of keeping it tinted.")]
        [SerializeField] float cooldown;

        Enemy _enemy;
        float _timer, _ready;

        void Awake() => _enemy = GetComponent<Enemy>();

        void OnEnable()
        {
            _enemy.Damaged += Flash;
            _timer = _ready = 0f;
            body.color = Color.white;
        }

        void OnDisable() => _enemy.Damaged -= Flash;

        public void Flash()
        {
            if (_ready > 0f) return;
            _timer = duration;
            _ready = duration + cooldown;
            body.color = flashColor;
        }

        void Update()
        {
            if (_ready > 0f) _ready -= Time.deltaTime;
            if (_timer <= 0f) return;
            _timer -= Time.deltaTime;
            if (_timer <= 0f) body.color = Color.white;
        }
    }
}
