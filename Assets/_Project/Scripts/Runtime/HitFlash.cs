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

        Enemy _enemy;
        float _timer;

        void Awake() => _enemy = GetComponent<Enemy>();

        void OnEnable()
        {
            _enemy.Damaged += Flash;
            _timer = 0f;
            body.color = Color.white;
        }

        void OnDisable() => _enemy.Damaged -= Flash;

        void Flash()
        {
            _timer = duration;
            body.color = flashColor;
        }

        void Update()
        {
            if (_timer <= 0f) return;
            _timer -= Time.deltaTime;
            if (_timer <= 0f) body.color = Color.white;
        }
    }
}
