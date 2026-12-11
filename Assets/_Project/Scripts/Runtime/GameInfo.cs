namespace Game
{
    /// <summary>Build-wide constants. Save files store SaveVersion so old saves can be migrated.</summary>
    public static class GameInfo
    {
        /// <summary>The game's name on the title screen (owner, 2026-12-11).</summary>
        public const string Title = "Happy Birthday Dad !";
        /// <summary>The hero machine's name (owner, 2026-12-11).</summary>
        public const string HeroName = "larva2000";
        public const int SaveVersion = 1;
    }
}
