using System;
using UnityEngine;

namespace Game
{
    /// <summary>Every plane of the Fleet, the hero's first (free, flown until another is chosen).</summary>
    [CreateAssetMenu(menuName = "Game/Plane Catalog")]
    public class PlaneCatalog : ScriptableObject
    {
        public PlaneDefinition[] planes = Array.Empty<PlaneDefinition>();

        public PlaneDefinition Default => planes[0];

        /// <summary>The plane with this id, or the hero's when there is none.</summary>
        public PlaneDefinition Find(string id)
        {
            foreach (PlaneDefinition plane in planes)
                if (plane != null && plane.id == id) return plane;
            return Default;
        }

        public int IndexOf(PlaneDefinition plane) => Array.IndexOf(planes, plane);
    }
}
