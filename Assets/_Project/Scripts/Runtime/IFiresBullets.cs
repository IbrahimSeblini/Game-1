namespace Game
{
    /// <summary>A part that fires bullets of its own (not the enemy's config bullet), so the spawner can create them up front.</summary>
    public interface IFiresBullets
    {
        Bullet BulletPrefab { get; }
    }
}
