using UnityEngine;

namespace Game.EditorTools
{
    /// <summary>Which <see cref="UiTheme"/> and <see cref="UiFontSet"/> the next build draws the interface with.</summary>
    public class UiSettings : ScriptableObject
    {
        public UiTheme theme;
        public UiFontSet fonts;
    }
}
