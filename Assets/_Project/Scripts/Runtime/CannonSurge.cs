using UnityEngine;

namespace Game
{
    /// <summary>The Iron Anvil's special: for a few seconds the Charge Cannon fires slug after slug.</summary>
    public class CannonSurge : PlaneSpecial
    {
        [SerializeField] ChargeCannon cannon;

        protected override float Duration => cannon.Config.surgeDuration;
        protected override float CooldownTime => cannon.Config.surgeCooldown;

        protected override void Begin() => cannon.Surging = true;
        protected override void End() => cannon.Surging = false;
    }
}
