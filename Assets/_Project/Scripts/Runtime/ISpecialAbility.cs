using System;

namespace Game
{
    /// <summary>A plane's special: a button press, then a cooldown (the Disc Laser, the Dash, the Slam...).</summary>
    public interface ISpecialAbility
    {
        /// <summary>False until bought in the shop (the Disc Laser); the HUD hides it then.</summary>
        bool Owned => true;
        bool IsActive { get; }
        bool IsReady { get; }
        /// <summary>1 just after it was used, falling to 0 when it is ready again (0 while it acts).</summary>
        float CooldownShare { get; }
        /// <summary>Returns false while it acts or cools down, when the ship is dead or the game paused.</summary>
        bool Activate();
        event Action Activated;
    }
}
