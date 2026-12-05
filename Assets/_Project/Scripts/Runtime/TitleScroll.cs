using UnityEngine;

namespace Game
{
    /// <summary>Drifts a picture downward forever: its two copies are one <see cref="height"/> apart.</summary>
    public class TitleScroll : MonoBehaviour
    {
        [SerializeField] float speed = 20f;
        [SerializeField] float height = 1280f;

        RectTransform _rect;
        float _offset;

        void Awake() => _rect = (RectTransform)transform;

        void Update()
        {
            _offset = Mathf.Repeat(_offset + speed * Time.unscaledDeltaTime, height);
            _rect.anchoredPosition = new Vector2(0f, -_offset);
        }
    }
}
