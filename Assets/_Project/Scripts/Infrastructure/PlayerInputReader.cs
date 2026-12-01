using UnityEngine;
using UnityEngine.InputSystem;

namespace Spread.Infrastructure
{
    /// <summary>Mouse and gamepad turned into aiming and shooting. The mouse only counts while captured.</summary>
    public class PlayerInputReader : MonoBehaviour
    {
        [SerializeField] private float mouseDegreesPerPixel = 0.03f;
        [SerializeField] private float stickDegreesPerSecond = 30f;

        private bool _capturingClick;

        private void Update()
        {
            Mouse mouse = Mouse.current;
            if (mouse != null)
            {
                // The click that captures the mouse does not shoot.
                if (mouse.leftButton.wasPressedThisFrame && Cursor.lockState != CursorLockMode.Locked)
                {
                    Cursor.lockState = CursorLockMode.Locked;
                    _capturingClick = true;
                }
                else if (!mouse.leftButton.isPressed)
                {
                    _capturingClick = false;
                }
            }

            if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
                Cursor.lockState = CursorLockMode.None;
        }

        private void OnDisable() => Cursor.lockState = CursorLockMode.None;

        /// <summary>Degrees: x to the right, y up.</summary>
        public Vector2 ReadTurn(float deltaTime)
        {
            Vector2 turn = Vector2.zero;
            if (Mouse.current != null && Cursor.lockState == CursorLockMode.Locked)
                turn += Mouse.current.delta.ReadValue() * mouseDegreesPerPixel;
            if (Gamepad.current != null)
                turn += Gamepad.current.rightStick.ReadValue() * (stickDegreesPerSecond * deltaTime);
            return turn;
        }

        /// <summary>WASD or left stick: x to the right, y forward.</summary>
        public Vector2 ReadMove()
        {
            Vector2 move = Vector2.zero;
            Keyboard keys = Keyboard.current;
            if (keys != null)
            {
                if (keys.aKey.isPressed) move.x -= 1f;
                if (keys.dKey.isPressed) move.x += 1f;
                if (keys.sKey.isPressed) move.y -= 1f;
                if (keys.wKey.isPressed) move.y += 1f;
            }

            if (Gamepad.current != null) move += Gamepad.current.leftStick.ReadValue();

            return Vector2.ClampMagnitude(move, 1f);
        }

        public bool JumpPressed() =>
            (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame)
            || (Gamepad.current != null && Gamepad.current.buttonSouth.wasPressedThisFrame);

        /// <summary>True while shooting (left click or right trigger).</summary>
        public bool Firing()
        {
            Mouse mouse = Mouse.current;
            bool click = mouse != null && Cursor.lockState == CursorLockMode.Locked && !_capturingClick
                         && (mouse.leftButton.isPressed || mouse.leftButton.wasPressedThisFrame);
            return click || (Gamepad.current != null && Gamepad.current.rightTrigger.isPressed);
        }
    }
}
