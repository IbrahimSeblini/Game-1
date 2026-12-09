using System.Collections.Generic;
using UnityEngine;

namespace Game
{
    /// <summary>A spot that is dangerous to fly through: where it is, how big, and how it moves.</summary>
    public struct DangerSpot
    {
        public Vector2 Position, Velocity;
        public float Radius;
        /// <summary>Better avoided, but it does no harm by itself (a searchlight).</summary>
        public bool Soft;
        /// <summary>
        /// Part of a marked area that stays where it is (a lane about to be struck): what counts is how long a path
        /// stays inside it, so the quickest way out is best even when the ship is already in it.
        /// </summary>
        public bool Area;
    }

    /// <summary>
    /// A part whose danger is neither a bullet nor the enemy's own body (a whip, a crane arm, a wall). It describes
    /// where that danger is as a set of spots, the way a player reads it on screen; the test bot reads them too.
    /// </summary>
    public interface IMarksDanger
    {
        void AddDanger(List<DangerSpot> into);
    }
}
