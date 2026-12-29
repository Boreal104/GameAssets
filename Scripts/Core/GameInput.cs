using UnityEngine;
using UnityEngine.EventSystems;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace Boreal
{
    public enum GameButton { Jump, Fire, AltFire, Dash, Interact, Pause }

    /// <summary>
    /// One place to read input. Works with the new Input System, the old Input Manager, or both,
    /// and merges in on-screen controls (VirtualJoystick, HoldButton).
    /// Read it from Update, not FixedUpdate, or button presses can be missed.
    /// </summary>
    public static class GameInput
    {
        const int ButtonCount = 6;
        const float StickLookSpeed = 75f;

        static readonly bool[] virtualHeld = new bool[ButtonCount];
        static readonly int[] virtualDownFrame = new int[ButtonCount];

        /// <summary>Set by on-screen sticks. Range -1..1 on each axis.</summary>
        public static Vector2 VirtualMove { get; set; }
        public static Vector2 VirtualLook { get; set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetState()
        {
            VirtualMove = VirtualLook = Vector2.zero;
            for (int i = 0; i < ButtonCount; i++)
            {
                virtualHeld[i] = false;
                virtualDownFrame[i] = -1;
            }
        }

        /// <summary>Press or release a button from UI code.</summary>
        public static void SetVirtualButton(GameButton button, bool held)
        {
            int i = (int)button;
            if (held && !virtualHeld[i]) virtualDownFrame[i] = Time.frameCount;
            virtualHeld[i] = held;
        }

        /// <summary>WASD, arrows, left stick or on-screen stick. Never longer than 1.</summary>
        public static Vector2 Move => Vector2.ClampMagnitude(HardwareMove() + VirtualMove, 1f);

        /// <summary>Look movement for this frame. Multiply by a sensitivity, not by deltaTime.</summary>
        public static Vector2 LookDelta =>
            HardwareLook() + VirtualLook * (StickLookSpeed * Time.deltaTime);

        public static bool GetButton(GameButton button) =>
            virtualHeld[(int)button] || HardwareButton(button, false);

        public static bool GetButtonDown(GameButton button) =>
            virtualDownFrame[(int)button] == Time.frameCount || HardwareButton(button, true);

        /// <summary>True while the mouse or first finger is over a UI element.</summary>
        public static bool PointerOverUI
        {
            get
            {
                EventSystem events = EventSystem.current;
                if (events == null) return false;
#if !ENABLE_INPUT_SYSTEM && ENABLE_LEGACY_INPUT_MANAGER
                if (Input.touchCount > 0) return events.IsPointerOverGameObject(Input.GetTouch(0).fingerId);
#endif
                return events.IsPointerOverGameObject();
            }
        }

#if ENABLE_INPUT_SYSTEM
        public static Vector2 PointerPosition => Pointer.current != null ? Pointer.current.position.ReadValue() : Vector2.zero;
        public static bool PointerDown => Pointer.current != null && Pointer.current.press.wasPressedThisFrame;
        public static bool PointerHeld => Pointer.current != null && Pointer.current.press.isPressed;
        public static bool PointerUp => Pointer.current != null && Pointer.current.press.wasReleasedThisFrame;

        /// <summary>1 to 9 when that number key was pressed this frame, otherwise 0.</summary>
        public static int NumberKeyDown
        {
            get
            {
                if (Keyboard.current == null) return 0;
                for (int i = 0; i < 9; i++)
                    if (Keyboard.current[(Key)((int)Key.Digit1 + i)].wasPressedThisFrame) return i + 1;
                return 0;
            }
        }

        static Vector2 HardwareMove()
        {
            Vector2 move = Vector2.zero;
            Keyboard k = Keyboard.current;
            if (k != null)
            {
                if (k.aKey.isPressed || k.leftArrowKey.isPressed) move.x -= 1f;
                if (k.dKey.isPressed || k.rightArrowKey.isPressed) move.x += 1f;
                if (k.sKey.isPressed || k.downArrowKey.isPressed) move.y -= 1f;
                if (k.wKey.isPressed || k.upArrowKey.isPressed) move.y += 1f;
            }
            if (Gamepad.current != null) move += Gamepad.current.leftStick.ReadValue();
            return move;
        }

        static Vector2 HardwareLook()
        {
            Vector2 look = Vector2.zero;
            if (Mouse.current != null) look += Mouse.current.delta.ReadValue() * 0.05f;
            if (Gamepad.current != null)
                look += Gamepad.current.rightStick.ReadValue() * (StickLookSpeed * Time.deltaTime);
            return look;
        }

        static bool HardwareButton(GameButton button, bool down)
        {
            Keyboard k = Keyboard.current;
            Mouse m = Mouse.current;
            Gamepad g = Gamepad.current;
            switch (button)
            {
                case GameButton.Jump: return Read(k?.spaceKey, down) || Read(g?.buttonSouth, down);
                case GameButton.Fire: return (Read(m?.leftButton, down) && !PointerOverUI) || Read(g?.rightTrigger, down);
                case GameButton.AltFire: return (Read(m?.rightButton, down) && !PointerOverUI) || Read(g?.leftTrigger, down);
                case GameButton.Dash: return Read(k?.leftShiftKey, down) || Read(g?.buttonEast, down);
                case GameButton.Interact: return Read(k?.eKey, down) || Read(g?.buttonWest, down);
                case GameButton.Pause: return Read(k?.escapeKey, down) || Read(g?.startButton, down);
                default: return false;
            }
        }

        static bool Read(UnityEngine.InputSystem.Controls.ButtonControl control, bool down) =>
            control != null && (down ? control.wasPressedThisFrame : control.isPressed);
#elif ENABLE_LEGACY_INPUT_MANAGER
        public static Vector2 PointerPosition => Input.mousePosition;
        public static bool PointerDown => Input.GetMouseButtonDown(0);
        public static bool PointerHeld => Input.GetMouseButton(0);
        public static bool PointerUp => Input.GetMouseButtonUp(0);

        /// <summary>1 to 9 when that number key was pressed this frame, otherwise 0.</summary>
        public static int NumberKeyDown
        {
            get
            {
                for (int i = 0; i < 9; i++)
                    if (Input.GetKeyDown(KeyCode.Alpha1 + i)) return i + 1;
                return 0;
            }
        }

        static Vector2 HardwareMove() => new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));

        static Vector2 HardwareLook() =>
            Input.touchCount > 0 ? Vector2.zero : new Vector2(Input.GetAxis("Mouse X"), Input.GetAxis("Mouse Y"));

        static bool HardwareButton(GameButton button, bool down)
        {
            switch (button)
            {
                case GameButton.Jump: return Key(KeyCode.Space, down) || Key(KeyCode.JoystickButton0, down);
                // Touches also count as mouse clicks here, so on-screen controls must drive Fire on phones.
                case GameButton.Fire: return Input.touchCount == 0 && Key(KeyCode.Mouse0, down) && !PointerOverUI;
                case GameButton.AltFire: return Input.touchCount == 0 && Key(KeyCode.Mouse1, down) && !PointerOverUI;
                case GameButton.Dash: return Key(KeyCode.LeftShift, down) || Key(KeyCode.JoystickButton1, down);
                case GameButton.Interact: return Key(KeyCode.E, down) || Key(KeyCode.JoystickButton2, down);
                case GameButton.Pause: return Key(KeyCode.Escape, down) || Key(KeyCode.JoystickButton7, down);
                default: return false;
            }
        }

        static bool Key(KeyCode key, bool down) => down ? Input.GetKeyDown(key) : Input.GetKey(key);
#else
        public static Vector2 PointerPosition => Vector2.zero;
        public static bool PointerDown => false;
        public static bool PointerHeld => false;
        public static bool PointerUp => false;
        public static int NumberKeyDown => 0;
        static Vector2 HardwareMove() => Vector2.zero;
        static Vector2 HardwareLook() => Vector2.zero;
        static bool HardwareButton(GameButton button, bool down) => false;
#endif
    }
}
