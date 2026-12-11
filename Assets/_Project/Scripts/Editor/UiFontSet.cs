using UnityEngine;

namespace Game.EditorTools
{
    /// <summary>
    /// The interface's two fonts (Art/Fonts, .ttf names without extension) and how much larger than the layouts' sizes
    /// each is set, so every font fills the same room (narrow, low fonts need more).
    /// </summary>
    [CreateAssetMenu(menuName = "Game/UI Font Set")]
    public class UiFontSet : ScriptableObject
    {
        [Tooltip("Headings, titles, shouts.")] public string heading = "VT323-Regular";
        [Tooltip("Everything else: buttons, cards, hints.")] public string body = "VT323-Regular";
        [Min(0.1f)] public float headingScale = 1.41f, bodyScale = 1.41f;
    }
}
