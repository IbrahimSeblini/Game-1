using UnityEngine;
using UnityEngine.InputSystem;

namespace Game
{
    /// <summary>Keys / stick move the ship; holding the left mouse button makes it fly to the pointer.</summary>
    public class PlayerMovement : MonoBehaviour
    {
        [SerializeField] PlayerConfig config;
        [SerializeField] Camera view;

        InputAction _move;

        void Awake() => _move = InputSystem.actions.FindAction("Player/Move", true);

        void OnEnable() => _move.Enable();

        void Update()
        {
            Mouse mouse = Mouse.current;
            if (mouse != null && mouse.leftButton.isPressed)
                MoveTowards(view.ScreenToWorldPoint(mouse.position.ReadValue()), Time.deltaTime);
            else
                Move(_move.ReadValue<Vector2>(), Time.deltaTime);
        }

        public void Move(Vector2 input, float deltaTime)
        {
            Vector2 step = Vector2.ClampMagnitude(input, 1f) * (config.moveSpeed * deltaTime);
            SetPosition((Vector2)transform.position + step);
        }

        public void MoveTowards(Vector2 target, float deltaTime) =>
            SetPosition(Vector2.MoveTowards(transform.position, target, config.moveSpeed * deltaTime));

        void SetPosition(Vector2 position) => transform.position = Clamp(position, config.boundsHalfSize);

        public static Vector2 Clamp(Vector2 p, Vector2 half) =>
            new(Mathf.Clamp(p.x, -half.x, half.x), Mathf.Clamp(p.y, -half.y, half.y));
    }
}
