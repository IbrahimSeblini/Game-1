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
        [SerializeField] Image fill;
        [SerializeField] Image glow;
        [SerializeField] float pulseSpeed = 5f;

        float _shown = -1f;

        void Awake() => button.onClick.AddListener(() => lance.Activate());

        void Update()
        {
            // Not bought yet: no button at all (owner 2026-12-12).
            if (button.gameObject.activeSelf != lance.Owned) button.gameObject.SetActive(lance.Owned);
            if (!lance.Owned) return;
            float charge = meter.Charge;
            if (!Mathf.Approximately(charge, _shown))
            {
                _shown = charge;
                fill.fillAmount = charge;
            }

            bool ready = meter.IsFull && !lance.IsActive;
            button.interactable = ready;
            Color c = glow.color;
            c.a = ready ? 0.45f + 0.35f * Mathf.Sin(Time.unscaledTime * pulseSpeed) : 0f;
            glow.color = c;
        }
    }
}
