namespace Game
{
    /// <summary>Something on a boss that can seal its weak point for a while (a closed mirror, a cloud of mist).</summary>
    public interface ISealsCore
    {
        bool Sealed { get; }
    }
}
