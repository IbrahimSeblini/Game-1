using UnityEngine;
using UnityEngine.UI;

namespace Game
{
    /// <summary>The Disc Laser button: its fill shows the cooldown running out, and it pulses when ready.</summary>
    public class LaserHud : MonoBehaviour
    {
        [SerializeField] DiscLaser laser;
        [SerializeField] Button button;
        [SerializeField] Image fill;
        [SerializeField] Image glow;
        [SerializeField] float pulseSpeed = 5f;

        void Awake() => button.onClick.AddListener(() => laser.Activate());

        void Update()
        {
            // Full while firing, then it refills as the cooldown runs out.
            fill.fillAmount = laser.IsActive ? 1f : 1f - laser.CooldownShare;
            bool ready = laser.IsReady;
            button.interactable = ready;
            Color c = glow.color;
            c.a = ready ? 0.45f + 0.35f * Mathf.Sin(Time.unscaledTime * pulseSpeed) : 0f;
            glow.color = c;
        }
    }
}
