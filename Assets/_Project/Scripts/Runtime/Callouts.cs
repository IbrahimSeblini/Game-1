using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Game
{
    /// <summary>
    /// Short shouted messages in the middle of the screen: items picked up, the Star Lance, upgrades at work
    /// and a Watcher's alarm.
    /// </summary>
    public class Callouts : MonoBehaviour
    {
        [SerializeField] PickupCollector collector;
        [SerializeField] StarLance lance;
        [Tooltip("Gives the flown plane's special, shouted by name when it fires.")]
        [SerializeField] PlaneLoadout loadout;
        [SerializeField] PlayerHealth health;
        [SerializeField] HullRepair repair;
        [SerializeField] Wingmen wingmen;
        [SerializeField] WingmanRecall recall;
        [SerializeField] PowerLevel power;
        [SerializeField] PlayerWeapon weapon;
        [SerializeField] TMP_Text label;
        [SerializeField] CanvasGroup group;
        [SerializeField] float showTime = 1.1f;
        [SerializeField] float popScale = 1.4f;
        [SerializeField] Color powerColor = new(1f, 0.82f, 0.25f);
        [SerializeField] Color wingmenColor = new(0.5f, 0.92f, 1f);
        [SerializeField] Color lanceColor = new(1f, 0.95f, 0.6f);
        [SerializeField] Color rescueColor = new(1f, 0.5f, 0.3f);
        [SerializeField] Color repairColor = new(0.55f, 1f, 0.6f);
        [SerializeField] Color shieldColor = new(0.45f, 0.9f, 1f);
        [SerializeField] Color jamColor = new(0.85f, 0.55f, 1f);
        [SerializeField] Color alarmColor = new(1f, 0.3f, 0.35f);

        float _age = float.MaxValue;
        ISpecialAbility _special;
        string _specialCall;

        void OnEnable()
        {
            collector.Collected += OnCollected;
            lance.Activated += OnLance;
            if (loadout != null && loadout.Special != null)
            {
                _special = loadout.Special;
                _specialCall = loadout.Plane.specialName.ToUpperInvariant() + "!";
                _special.Activated += OnSpecial;
            }
            health.Rescued += OnRescued;
            repair.Repaired += OnRepaired;
            wingmen.HeldOn += OnWingmenHeld;
            recall.Returned += OnWingmenBack;
            health.Blocked += OnShield;
            power.Guarded += OnPowerHeld;
            collector.Mended += OnRepaired;
            weapon.JamStarted += OnJammed;
            Searchlight.Alarmed += OnAlarm;
            group.alpha = 0f;
        }

        void OnDisable()
        {
            collector.Collected -= OnCollected;
            lance.Activated -= OnLance;
            if (_special != null) _special.Activated -= OnSpecial;
            _special = null;
            health.Rescued -= OnRescued;
            repair.Repaired -= OnRepaired;
            wingmen.HeldOn -= OnWingmenHeld;
            recall.Returned -= OnWingmenBack;
            health.Blocked -= OnShield;
            power.Guarded -= OnPowerHeld;
            collector.Mended -= OnRepaired;
            weapon.JamStarted -= OnJammed;
            Searchlight.Alarmed -= OnAlarm;
        }

        void OnRescued() => Show("LAST STAND!", rescueColor);
        void OnRepaired() => Show("REPAIRED +1", repairColor);
        void OnWingmenHeld() => Show("WINGMEN HOLD!", wingmenColor);
        void OnWingmenBack() => Show("WINGMEN BACK!", wingmenColor);
        void OnShield() => Show("SHIELD!", shieldColor);
        void OnPowerHeld() => Show("POWER HELD!", powerColor);
        void OnJammed() => Show("GUNS JAMMED!", jamColor);
        void OnAlarm() => Show("ALARM!", alarmColor);

        void OnCollected(PickupKind kind, bool used)
        {
            if (!used) Show("STAR CHARGE +", lanceColor);
            else if (kind == PickupKind.Wingmen) Show(wingmen.Callout, wingmenColor);
            else Show("POWER UP!", powerColor);
        }

        void OnLance() => Show("STAR LANCE!", lanceColor);
        void OnSpecial() => Show(_specialCall, wingmenColor);

        public void Show(string text, Color color)
        {
            label.text = text;
            label.color = color;
            _age = 0f;
        }

        void Update()
        {
            if (_age > showTime) return;
            _age += Time.deltaTime;
            float t = _age / showTime;
            // Pops in large, settles, then fades out over the last third.
            float scale = Mathf.Lerp(popScale, 1f, Mathf.Clamp01(t * 6f));
            transform.localScale = new Vector3(scale, scale, 1f);
            group.alpha = Mathf.Clamp01((1f - t) * 3f);
        }
    }
}
