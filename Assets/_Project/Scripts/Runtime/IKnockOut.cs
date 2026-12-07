namespace Game
{
    /// <summary>
    /// A part that is knocked out instead of destroyed when its health runs out (one of Goda Goda's hands): it gets
    /// its health back and deals with being knocked out itself.
    /// </summary>
    public interface IKnockOut
    {
        /// <returns>False: it is destroyed after all (its boss has fallen).</returns>
        bool KnockOut();
    }
}
