using UnityEngine;

namespace Game
{
    /// <summary>
    /// A part of a boss with its own health (one of Skarvo's heads): it stays where it sits on the boss, and a hit on it
    /// flashes the whole boss.
    /// </summary>
    [RequireComponent(typeof(Enemy))]
    [DefaultExecutionOrder(50)] // after the boss has moved this frame
    public class BossPart : MonoBehaviour
    {
        [Tooltip("Glows before this part attacks.")]
        [SerializeField] GameObject warning;

        Enemy _enemy;
        Transform _boss;
        HitFlash _flash;
        Vector2 _offset;

        public Transform Boss => _boss;
        public GameObject Warning => warning;

        void Awake() => _enemy = GetComponent<Enemy>();

        void OnEnable() => _enemy.Damaged += Flash;
        void OnDisable() => _enemy.Damaged -= Flash;

        public void Attach(Transform boss, Vector2 offset)
        {
            _boss = boss;
            _offset = offset;
            _flash = boss.GetComponent<HitFlash>();
            warning.SetActive(false);
            Update();
        }

        void Flash()
        {
            if (_flash != null) _flash.Flash();
        }

        void Update()
        {
            if (_boss != null) transform.position = _boss.position + (Vector3)_offset;
        }
    }
}
