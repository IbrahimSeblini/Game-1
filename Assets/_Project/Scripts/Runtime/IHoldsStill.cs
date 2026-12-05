namespace Game
{
    /// <summary>A movement with a phase where the enemy stays in place (so it can aim a beam).</summary>
    public interface IHoldsStill
    {
        bool IsHolding { get; }
    }
}
