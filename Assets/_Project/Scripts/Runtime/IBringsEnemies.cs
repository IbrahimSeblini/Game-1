namespace Game
{
    /// <summary>A part that puts enemies of its own into play (a boss's hands), so the spawner can create them up front.</summary>
    public interface IBringsEnemies
    {
        Enemy[] Brought { get; }
    }
}
