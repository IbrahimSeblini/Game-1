using UnityEngine;
using UnityEngine.UI;

namespace Game
{
    /// <summary>The Star Lance button: its fill shows the charge, and it pulses when ready.</summary>
    public class SpecialHud : MonoBehaviour
    {
        [SerializeField] SpecialMeter meter;
        [SerializeField] StarLance lance;
        [SerializeField] Button button;
        [SerializeField] RectTransform fill;
        [SerializeField] Image glow;
        [SerializeField] float pulseSpeed = 5f;

        float _shown = -1f;

        void Awake() => button.onClick.AddListener(() => lance.Activate());

        void Update()
        {
            float charge = meter.Charge;
            if (!Mathf.Approximately(charge, _shown))
            {
                _shown = charge;
                fill.anchorMax = new Vector2(1f, charge);
            }

            bool ready = meter.IsFull && !lance.IsActive;
            button.interactable = ready;
            Color c = glow.color;
            c.a = ready ? 0.45f + 0.35f * Mathf.Sin(Time.unscaledTime * pulseSpeed) : 0f;
            glow.color = c;
        }
    }
}
