using UnityEngine.InputSystem;

namespace Game
{
    /// <summary>The special's keys, the same for every plane: E, left Shift, middle mouse, gamepad X or left trigger.</summary>
    public static class SpecialKeys
    {
        public static InputAction Create(string name)
        {
            var action = new InputAction(name, InputActionType.Button);
            action.AddBinding("<Keyboard>/e");
            action.AddBinding("<Keyboard>/leftShift");
            action.AddBinding("<Mouse>/middleButton");
            action.AddBinding("<Gamepad>/buttonWest");
            action.AddBinding("<Gamepad>/leftTrigger");
            return action;
        }
    }
}
