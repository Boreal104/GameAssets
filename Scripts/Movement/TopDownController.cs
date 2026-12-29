using UnityEngine;

namespace Boreal
{
    /// <summary>
    /// Top-down or isometric movement on the XZ plane with a Rigidbody.
    /// Works with keyboard, gamepad and VirtualJoystick.
    /// </summary>
    [AddComponentMenu("Boreal/Movement/Top Down Controller")]
    [RequireComponent(typeof(Rigidbody))]
    public class TopDownController : MonoBehaviour
    {
        public enum FaceMode { MoveDirection, Pointer, None }

        [Min(0f)] public float Speed = 6f;
        [Min(0f)] public float Acceleration = 50f;
        public FaceMode Facing = FaceMode.MoveDirection;
        [Min(0f)] public float TurnSpeed = 15f;
        [Tooltip("Up on the stick moves away from the camera, even when the camera is rotated.")]
        public bool RelativeToCamera = true;

        public bool InputEnabled { get; set; } = true;
        /// <summary>Set by power-ups, for example 1.5 for a speed boost.</summary>
        public float SpeedMultiplier { get; set; } = 1f;

        Rigidbody body;
        Camera view;
        Vector3 moveDirection;
        Vector3 lookDirection;

        void Awake()
        {
            body = GetComponent<Rigidbody>();
            body.constraints |= RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
            view = Camera.main;
            lookDirection = transform.forward;
        }

        void Update()
        {
            Vector2 input = InputEnabled ? GameInput.Move : Vector2.zero;
            moveDirection = new Vector3(input.x, 0f, input.y);
            if (view == null) view = Camera.main;
            if (RelativeToCamera && view != null)
                moveDirection = Quaternion.Euler(0f, view.transform.eulerAngles.y, 0f) * moveDirection;

            if (Facing == FaceMode.MoveDirection && moveDirection.sqrMagnitude > 0.01f) lookDirection = moveDirection;
            else if (Facing == FaceMode.Pointer && InputEnabled && view != null) LookAtPointer();
        }

        void LookAtPointer()
        {
            Ray ray = view.ScreenPointToRay(GameInput.PointerPosition);
            var ground = new Plane(Vector3.up, transform.position);
            if (!ground.Raycast(ray, out float distance)) return;
            Vector3 direction = ray.GetPoint(distance) - transform.position;
            direction.y = 0f;
            if (direction.sqrMagnitude > 0.01f) lookDirection = direction;
        }

        void FixedUpdate()
        {
            Vector3 velocity = body.GetVelocity();
            Vector3 flat = new Vector3(velocity.x, 0f, velocity.z);
            flat = Vector3.MoveTowards(flat, moveDirection * (Speed * SpeedMultiplier), Acceleration * Time.fixedDeltaTime);
            body.SetVelocity(new Vector3(flat.x, velocity.y, flat.z));

            if (Facing == FaceMode.None) return;
            Quaternion wanted = Quaternion.LookRotation(lookDirection);
            body.MoveRotation(Quaternion.Slerp(body.rotation, wanted, BorealExtensions.Damp(TurnSpeed, Time.fixedDeltaTime)));
        }
    }
}
