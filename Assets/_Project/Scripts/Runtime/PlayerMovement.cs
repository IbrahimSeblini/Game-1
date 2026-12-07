using UnityEngine;
using UnityEngine.InputSystem;

namespace Game
{
    /// <summary>Keys / stick move the ship; dragging with the mouse button or a finger moves it by the same amount.</summary>
    public class PlayerMovement : MonoBehaviour
    {
        [SerializeField] PlayerConfig config;
        [SerializeField] GameScreen screen;

        InputAction _move;

        public PlayerConfig Config => config;
        /// <summary>Multiplies the keyboard and stick speed (Thrusters upgrade); dragging follows the finger anyway.</summary>
        public float SpeedScale { get; set; } = 1f;
        /// <summary>Caught in a web (Sector 4): below 1 slows keys, stick and dragging alike.</summary>
        public float SlowScale { get; set; } = 1f;
        /// <summary>Caught in a claw (Sector 6): keys, stick and dragging do nothing; <see cref="Drag"/> still moves it.</summary>
        public bool Held { get; set; }

        void Awake() => _move = InputSystem.actions.FindAction("Player/Move", true);

        void OnEnable()
        {
            Held = false;
            _move.Enable();
        }

        void Update()
        {
            if (Time.timeScale <= 0f || Held) return;
            Pointer pointer = Pointer.current;
            if (pointer != null && pointer.press.isPressed)
            {
                Vector2 delta = pointer.delta.ReadValue();
                if (delta != Vector2.zero)
                    SetPosition((Vector2)transform.position + screen.ScreenDeltaToWorld(delta) * (config.dragSensitivity * SlowScale));
            }
            else Move(_move.ReadValue<Vector2>(), Time.deltaTime);
        }

        public void Move(Vector2 input, float deltaTime)
        {
            if (Held) return;
            Vector2 step = Vector2.ClampMagnitude(input, 1f) * (config.moveSpeed * SpeedScale * SlowScale * deltaTime);
            SetPosition((Vector2)transform.position + step);
        }

        /// <summary>Moved by something else (a tractor beam), still kept on screen.</summary>
        public void Drag(Vector2 delta) => SetPosition((Vector2)transform.position + delta);

        void SetPosition(Vector2 position) => transform.position = Clamp(position, config.boundsHalfSize);

        public static Vector2 Clamp(Vector2 p, Vector2 half) =>
            new(Mathf.Clamp(p.x, -half.x, half.x), Mathf.Clamp(p.y, -half.y, half.y));
    }
}
