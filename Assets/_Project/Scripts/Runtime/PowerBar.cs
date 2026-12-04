using UnityEngine;

namespace Game
{
    /// <summary>One pip per weapon power level.</summary>
    public class PowerBar : MonoBehaviour
    {
        [SerializeField] PowerLevel power;
        [SerializeField] PipRow pips;

        void Start()
        {
            pips.Build(power.Max);
            pips.Show(power.Current);
        }

        void OnEnable() => power.Changed += pips.Show;

        void OnDisable() => power.Changed -= pips.Show;
    }
}
