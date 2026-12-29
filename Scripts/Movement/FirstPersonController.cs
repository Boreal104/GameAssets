using UnityEngine;

namespace Boreal
{
    /// <summary>
    /// First person walking and looking with a CharacterController.
    /// Put the camera on a child object and assign it as Head.
    /// Call SetInputEnabled(false) while a menu is open.
    /// </summary>
    [AddComponentMenu("Boreal/Movement/First Person Controller")]
    [RequireComponent(typeof(CharacterController))]
    public class FirstPersonController : MonoBehaviour
    {
        [Tooltip("The camera transform. Finds a child camera when empty.")]
        public Transform Head;

        [Header("Move")]
        [Min(0f)] public float WalkSpeed = 4.5f;
        [Tooltip("Speed while the Dash button is held.")]
        [Min(0f)] public float RunSpeed = 7.5f;
        [Min(0f)] public float JumpHeight = 1.2f;
        public float Gravity = -20f;

        [Header("Look")]
        [Min(0f)] public float Sensitivity = 2f;
        [Range(0f, 90f)] public float MaxLookAngle = 80f;
        [Tooltip("Hide and lock the mouse. Ignored on phones.")]
        public bool LockCursor = true;

        public bool InputEnabled { get; private set; } = true;

        CharacterController controller;
        float pitch;
        float verticalSpeed;

        void Awake()
        {
            controller = GetComponent<CharacterController>();
            if (Head == null)
            {
                Camera childCamera = GetComponentInChildren<Camera>();
                if (childCamera != null) Head = childCamera.transform;
            }
            if (Head != null) pitch = BorealExtensions.WrapAngle(Head.localEulerAngles.x);
        }

        void OnEnable() => ApplyCursor();

        void OnDisable() => SetCursorLocked(false);

        public void SetInputEnabled(bool value)
        {
            InputEnabled = value;
            ApplyCursor();
        }

        void ApplyCursor()
        {
            if (LockCursor && !Application.isMobilePlatform) SetCursorLocked(InputEnabled);
        }

        static void SetCursorLocked(bool locked)
        {
            Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !locked;
        }

        void Update()
        {
            if (InputEnabled && Time.timeScale > 0f) Look(GameInput.LookDelta * Sensitivity);
            Walk(InputEnabled ? GameInput.Move : Vector2.zero);
        }

        void Look(Vector2 delta)
        {
            transform.Rotate(0f, delta.x, 0f);
            pitch = Mathf.Clamp(pitch - delta.y, -MaxLookAngle, MaxLookAngle);
            if (Head != null) Head.localRotation = Quaternion.Euler(pitch, 0f, 0f);
        }

        void Walk(Vector2 input)
        {
            if (controller.isGrounded && verticalSpeed < 0f) verticalSpeed = -2f; // keeps it on slopes
            if (controller.isGrounded && InputEnabled && GameInput.GetButtonDown(GameButton.Jump))
                verticalSpeed = Mathf.Sqrt(2f * JumpHeight * Mathf.Abs(Gravity));
            verticalSpeed += Gravity * Time.deltaTime;

            float speed = InputEnabled && GameInput.GetButton(GameButton.Dash) ? RunSpeed : WalkSpeed;
            Vector3 motion = (transform.right * input.x + transform.forward * input.y) * speed;
            motion.y = verticalSpeed;
            controller.Move(motion * Time.deltaTime);
        }
    }
}
