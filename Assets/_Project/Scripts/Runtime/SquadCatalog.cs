using System;
using UnityEngine;

namespace Game
{
    /// <summary>Every wingman squad, the free escort first (flown until another is chosen).</summary>
    [CreateAssetMenu(menuName = "Game/Squad Catalog")]
    public class SquadCatalog : ScriptableObject
    {
        public SquadDefinition[] squads = Array.Empty<SquadDefinition>();

        public SquadDefinition Default => squads[0];

        /// <summary>The squad with this id, or the escort when there is none.</summary>
        public SquadDefinition Find(string id)
        {
            foreach (SquadDefinition squad in squads)
                if (squad != null && squad.id == id) return squad;
            return Default;
        }

        public int IndexOf(SquadDefinition squad) => Array.IndexOf(squads, squad);
    }
}
