using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Game
{
    /// <summary>The boss's name and a long health bar, shown while a boss is in play.</summary>
    public class BossHealthBar : MonoBehaviour
    {
        [SerializeField] LevelDirector director;
        [SerializeField] GameObject panel;
        [SerializeField] TMP_Text title;
        [SerializeField] RectTransform fill;

        BossBrain _boss;
        float _shown = -1f;

        public bool IsShown => panel.activeSelf;

        void Awake() => panel.SetActive(false);
        void OnEnable() => director.Spawned += OnSpawned;
        void OnDisable() => director.Spawned -= OnSpawned;

        void OnSpawned(Enemy enemy, int wave)
        {
            if (!enemy.TryGetComponent(out BossBrain brain)) return;
            _boss = brain;
            _shown = -1f;
            // A boss with no machine name (Goda Goda, owner) shows his own name alone.
            title.text = string.IsNullOrEmpty(brain.Config.machineName)
                ? brain.Config.pilotName
                : $"{brain.Config.pilotName}  -  {brain.Config.machineName}";
            panel.SetActive(true);
        }

        void Update()
        {
            if (_boss == null) return;
            if (!_boss.gameObject.activeSelf)
            {
                _boss = null;
                panel.SetActive(false);
                return;
            }
            // Changing the rect rebuilds the canvas, so only do it for a visible difference.
            float health = _boss.Health01;
            if (Mathf.Abs(health - _shown) < 0.002f) return;
            _shown = health;
            fill.anchorMax = new Vector2(health, 1f);
        }
    }
}
