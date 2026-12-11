using UnityEngine;
using UnityEngine.InputSystem;

namespace Game
{
    /// <summary>Any key, click, tap or gamepad button moves a <see cref="Film"/> on (skips it, or leaves its last card).</summary>
    public class FilmSkip : MonoBehaviour
    {
        [SerializeField] Film film;
        [Tooltip("Presses this early are ignored: a key still held from the fight before must not skip the film.")]
        [Min(0)] [SerializeField] float ignoreFor = 1f;

        void Update()
        {
            if (film.Time < ignoreFor || !Pressed()) return;
            film.Skip();
        }

        static bool Pressed()
        {
            if (Keyboard.current != null && Keyboard.current.anyKey.wasPressedThisFrame) return true;
            if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame) return true;
            if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.wasPressedThisFrame) return true;
            Gamepad pad = Gamepad.current;
            return pad != null && (pad.buttonSouth.wasPressedThisFrame || pad.startButton.wasPressedThisFrame);
        }
    }
}
