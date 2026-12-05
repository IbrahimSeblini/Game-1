using UnityEngine;
using UnityEngine.UI;

namespace Game
{
    /// <summary>
    /// A row of pips: the first ones lit, the rest dark. It can be built again with another count (hangar cards), and
    /// can widen the plate behind it to fit (upgraded health and power).
    /// </summary>
    public class PipRow : MonoBehaviour
    {
        [SerializeField] Image pipTemplate;
        [SerializeField] Color full = new(0.82f, 0.16f, 0.16f);
        [SerializeField] Color empty = new(0.1f, 0.1f, 0.16f, 0.8f);
        [Tooltip("Plate behind the row, in the same parent; widened when more pips need room. Optional.")]
        [SerializeField] RectTransform frame;
        [Tooltip("Room left on the plate after the last pip.")]
        [SerializeField] float frameEnd = 12f;

        Image[] _pips = System.Array.Empty<Image>();
        int _count;

        public int Count => _count;

        public void Build(int count)
        {
            if (count > _pips.Length)
            {
                var pips = new Image[count];
                for (int i = 0; i < count; i++)
                    pips[i] = i < _pips.Length ? _pips[i]
                        : i == 0 ? pipTemplate : Instantiate(pipTemplate, pipTemplate.transform.parent);
                _pips = pips;
            }
            _count = count;
            for (int i = 0; i < _pips.Length; i++) _pips[i].gameObject.SetActive(i < count);
            if (frame != null) FitFrame();
        }

        public void Show(int lit)
        {
            for (int i = 0; i < _count; i++) _pips[i].color = i < lit ? full : empty;
        }

        void FitFrame()
        {
            var row = (RectTransform)transform;
            float spacing = TryGetComponent(out HorizontalLayoutGroup layout) ? layout.spacing : 0f;
            float width = _count * pipTemplate.rectTransform.sizeDelta.x + (_count - 1) * spacing;
            float needed = row.anchoredPosition.x - frame.anchoredPosition.x + width + frameEnd;
            if (needed > frame.sizeDelta.x) frame.sizeDelta = new Vector2(needed, frame.sizeDelta.y);
        }
    }
}
