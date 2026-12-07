using System.Collections;

namespace Game
{
    /// <summary>An attack a boss's own component performs (Goda Goda's grab, drill and rocket heads).</summary>
    public interface IBossAttack
    {
        bool Performs(BossAttackKind kind);

        /// <summary>The attack, start to end; the brain adds the rest after it.</summary>
        IEnumerator Perform(BossConfig.Attack attack);
    }
}
