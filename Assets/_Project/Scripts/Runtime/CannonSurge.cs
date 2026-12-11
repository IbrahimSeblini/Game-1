using UnityEngine;

namespace Game
{
    /// <summary>The Iron Anvil's special: for a few seconds the Charge Cannon fires slug after slug.</summary>
    public class CannonSurge : PlaneSpecial
    {
        [SerializeField] ChargeCannon cannon;

        protected override float Duration => cannon.Config.surgeDuration + cannon.ExtraSurge;
        protected override float CooldownTime => Mathf.Max(1f, cannon.Config.surgeCooldown - cannon.SurgeCooldownCut);

        protected override void Begin() => cannon.Surging = true;
        protected override void End() => cannon.Surging = false;
    }
}
