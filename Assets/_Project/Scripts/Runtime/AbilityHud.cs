using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Game
{
    /// <summary>
    /// The special's button (Disc Laser, Dash, Slam...): it shows the flown plane's icon and word, its fill shows the
    /// cooldown running out, and it pulses when ready.
    /// </summary>
    public class AbilityHud : MonoBehaviour
    {
        [SerializeField] PlaneLoadout loadout;
        [SerializeField] Button button;
        [SerializeField] Image fill;
        [SerializeField] Image glow;
        [SerializeField] Image icon;
        [SerializeField] TMP_Text label;
        [SerializeField] float pulseSpeed = 5f;

        ISpecialAbility _special;

        void Awake()
        {
            _special = loadout.Special;
            PlaneDefinition plane = loadout.Plane;
            if (plane.specialIcon != null) icon.sprite = plane.specialIcon;
            if (!string.IsNullOrEmpty(plane.specialLabel)) label.text = plane.specialLabel;
            button.onClick.AddListener(() => _special?.Activate());
            if (_special == null) button.gameObject.SetActive(false);
        }

        void Update()
        {
            if (_special == null) return;
            // Not bought yet: no button at all (owner 2026-12-12).
            if (button.gameObject.activeSelf != _special.Owned) button.gameObject.SetActive(_special.Owned);
            if (!_special.Owned) return;
            // Full while it acts, then it refills as the cooldown runs out.
            fill.fillAmount = _special.IsActive ? 1f : 1f - _special.CooldownShare;
            bool ready = _special.IsReady;
            button.interactable = ready;
            Color c = glow.color;
            c.a = ready ? 0.45f + 0.35f * Mathf.Sin(Time.unscaledTime * pulseSpeed) : 0f;
            glow.color = c;
        }
    }
}
