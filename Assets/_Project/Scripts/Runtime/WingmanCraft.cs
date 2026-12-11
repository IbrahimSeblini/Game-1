using UnityEngine;

namespace Game
{
    /// <summary>
    /// One craft of a wingman squad (escort, gunship, shield drone, bomber): it holds a station beside the ship and
    /// takes the Wingmen upgrades. What it does there is the squad's own.
    /// </summary>
    public abstract class WingmanCraft : MonoBehaviour
    {
        protected Transform Leader { get; private set; }
        protected Vector2 Offset { get; private set; }
        /// <summary>-1 on the ship's left, +1 on its right.</summary>
        public int Side { get; private set; } = 1;

        /// <summary>The squad's owner on the ship: its upgrades.</summary>
        protected Wingmen Squad { get; private set; }

        /// <summary>Called by <see cref="Wingmen"/> before the craft joins.</summary>
        public void Assign(Wingmen squad) => Squad = squad;

        /// <summary>What the squad's own upgrade <paramref name="stat"/> adds; 0 when none is bought.</summary>
        protected float Bonus(UpgradeStat stat) => Squad != null ? Squad.Bonus(stat) : 0f;

        /// <summary>How quickly it catches up with its station; lower trails further behind.</summary>
        protected abstract float FollowSharpness { get; }

        /// <summary>Where it flies beside the ship.</summary>
        protected Vector3 Station => Leader.position + (Vector3)Offset;

        public virtual void Join(Transform leader, Vector2 offset)
        {
            Leader = leader;
            Offset = offset;
            Side = offset.x < 0f ? -1 : 1;
            transform.position = leader.position;
            gameObject.SetActive(true);
        }

        protected void FollowLeader(float deltaTime)
        {
            float follow = 1f - Mathf.Exp(-FollowSharpness * deltaTime);
            transform.position = Vector3.Lerp(transform.position, Station, follow);
        }
    }
}
