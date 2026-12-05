using System;
using UnityEngine;

namespace Game
{
    /// <summary>What an enemy's parts may need when it enters play.</summary>
    public struct EnemyContext
    {
        public Transform Target;
        public EnemySpawner Spawner;
        public Pools Pools;
        public Action ShotFired;
        public LevelDefinition.Difficulty Difficulty;
    }

    /// <summary>A behaviour the spawner readies each time its enemy enters play (after OnEnable).</summary>
    public interface IEnemyPart
    {
        void Arm(in EnemyContext context);
    }
}
