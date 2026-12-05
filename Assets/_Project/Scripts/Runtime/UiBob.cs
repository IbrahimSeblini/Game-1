using UnityEngine;

namespace Game
{
    /// <summary>A picture in the interface gently floating up and down.</summary>
    public class UiBob : MonoBehaviour
    {
        [SerializeField] float height = 10f;
        [SerializeField] float speed = 1.8f;

        RectTransform _rect;
        Vector2 _rest;

        void Awake()
        {
            _rect = (RectTransform)transform;
            _rest = _rect.anchoredPosition;
        }

        void Update() => _rect.anchoredPosition = _rest + Vector2.up * (Mathf.Sin(Time.unscaledTime * speed) * height);
    }
}
