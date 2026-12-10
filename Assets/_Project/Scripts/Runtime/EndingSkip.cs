using UnityEngine;
using UnityEngine.InputSystem;

namespace Game
{
    /// <summary>Any key, click, tap or gamepad button skips the ending film to THE END, and from there to the title.</summary>
    public class EndingSkip : MonoBehaviour
    {
        [SerializeField] EndingDirector director;
        [Tooltip("Presses this early are ignored: a key still held from the boss fight must not skip the film.")]
        [Min(0)] [SerializeField] float ignoreFor = 1f;

        void Update()
        {
            if (director.Time < ignoreFor || !Pressed()) return;
            director.Skip();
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
