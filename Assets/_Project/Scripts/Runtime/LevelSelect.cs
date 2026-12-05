using UnityEngine;
using UnityEngine.UI;

namespace Game
{
    /// <summary>
    /// A row of numbered buttons, one per level; only levels already opened can be chosen,
    /// unless the catalog opens all levels. Then a last button starts the developer boss test.
    /// </summary>
    public class LevelSelect : MonoBehaviour
    {
        [SerializeField] Button buttonTemplate;
        [SerializeField] LevelDirector director;
        [SerializeField] LevelRestart restart;
        [SerializeField] Color currentColor = new(0.94f, 0.75f, 0.19f);
        [SerializeField] string bossTestLabel = "BOSS";
        [SerializeField] float bossTestWidth = 120f;

        Button[] _buttons;

        void Start()
        {
            LevelCatalog catalog = director.Catalog;
            int levels = catalog != null ? catalog.Count : 0;
            int count = levels + (catalog != null && catalog.OffersBossTest ? 1 : 0);
            _buttons = new Button[count];
            for (int i = 0; i < count; i++)
            {
                Button button = i == 0 ? buttonTemplate : Instantiate(buttonTemplate, buttonTemplate.transform.parent);
                bool bossTest = i == levels;
                button.name = bossTest ? "BossTest" : $"Level{i + 1}";
                button.GetComponentInChildren<Text>().text = bossTest ? bossTestLabel : (i + 1).ToString();
                if (bossTest)
                {
                    var rect = (RectTransform)button.transform;
                    rect.sizeDelta = new Vector2(bossTestWidth, rect.sizeDelta.y);
                }
                int index = i;
                button.onClick.AddListener(() => restart.PlayLevel(index));
                if (bossTest ? director.Level == catalog.bossTest : i == director.Index)
                    button.targetGraphic.color = currentColor;
                _buttons[i] = button;
            }
            if (count == 0) buttonTemplate.gameObject.SetActive(false);
            Refresh();
        }

        // The pause panel is shown again after a level is won and opened.
        void OnEnable() => Refresh();

        void Refresh()
        {
            if (_buttons == null) return;
            bool allOpen = director.Catalog != null && director.Catalog.allLevelsOpen;
            for (int i = 0; i < _buttons.Length; i++) _buttons[i].interactable = allOpen || LevelProgress.IsUnlocked(i);
        }
    }
}
