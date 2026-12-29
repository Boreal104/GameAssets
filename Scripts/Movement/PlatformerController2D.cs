using System.Collections;
using UnityEngine;
using UnityEngine.Events;

namespace Boreal
{
    /// <summary>
    /// 2D platformer movement: run, jump, extra jumps, dash, coyote time and jump buffering.
    /// Needs a Rigidbody2D and a Collider2D. Put the ground on its own layer and select it in Ground Layers.
    /// Optional animator parameters: Speed (float), Grounded (bool), VerticalSpeed (float), Dash (trigger).
    /// </summary>
    [AddComponentMenu("Boreal/Movement/Platformer Controller 2D")]
    [RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
    public class PlatformerController2D : MonoBehaviour
    {
        [Header("Run")]
        [Min(0f)] public float Speed = 7f;
        [Min(0f)] public float Acceleration = 70f;
        [Tooltip("Share of the acceleration that is available in the air.")]
        [Range(0f, 1f)] public float AirControl = 0.7f;

        [Header("Jump")]
        [Min(0f)] public float JumpSpeed = 13f;
        [Min(0)] public int ExtraJumps;
        [Tooltip("Upward speed kept when the jump button is released early.")]
        [Range(0f, 1f)] public float ShortJumpFactor = 0.5f;
        [Tooltip("You can still jump this long after walking off a ledge.")]
        [Min(0f)] public float CoyoteTime = 0.1f;
        [Tooltip("A jump pressed this long before landing still counts.")]
        [Min(0f)] public float JumpBuffer = 0.12f;
        [Min(0f)] public float MaxFallSpeed = 25f;

        [Header("Dash")]
        public bool CanDash = true;
        [Min(0f)] public float DashSpeed = 20f;
        [Min(0f)] public float DashDuration = 0.15f;
        [Min(0f)] public float DashCooldown = 0.6f;

        [Header("Ground")]
        public LayerMask GroundLayers = 1;
        [Min(0.01f)] public float GroundCheckDistance = 0.08f;

        [Header("Visuals")]
        public Animator Animator;
        [Tooltip("Object that turns left and right. Uses this object when empty.")]
        public Transform Visual;
        public bool ArtFacesRight = true;

        public UnityEvent OnJump = new UnityEvent();
        public UnityEvent OnLand = new UnityEvent();
        public UnityEvent OnDash = new UnityEvent();

        /// <summary>Turn off to freeze the player in dialogue or cutscenes.</summary>
        public bool InputEnabled { get; set; } = true;
        public bool IsGrounded { get; private set; }
        public bool IsDashing { get; private set; }
        public int Facing { get; private set; } = 1;

        static readonly int SpeedId = Animator.StringToHash("Speed");
        static readonly int GroundedId = Animator.StringToHash("Grounded");
        static readonly int VerticalId = Animator.StringToHash("VerticalSpeed");
        static readonly int DashId = Animator.StringToHash("Dash");

        Rigidbody2D body;
        Collider2D bodyCollider;
        readonly RaycastHit2D[] hits = new RaycastHit2D[4];
        float moveInput, lastGroundedTime = -99f, lastJumpPressTime = -99f, lastJumpTime = -99f, nextDashTime, normalGravity;
        int jumpsLeft;
        bool jumpReleased, jumping, dashRequested;

        void Awake()
        {
            body = GetComponent<Rigidbody2D>();
            bodyCollider = GetComponent<Collider2D>();
            body.freezeRotation = true;
            normalGravity = body.gravityScale;
            if (Visual == null) Visual = transform;
            if (Animator == null) Animator = GetComponentInChildren<Animator>();
        }

        void OnDisable()
        {
            if (IsDashing) body.gravityScale = normalGravity;
            IsDashing = false;
        }

        void Update()
        {
            moveInput = InputEnabled ? GameInput.Move.x : 0f;
            if (InputEnabled)
            {
                if (GameInput.GetButtonDown(GameButton.Jump)) Jump();
                if (jumping && !GameInput.GetButton(GameButton.Jump)) jumpReleased = true;
                if (GameInput.GetButtonDown(GameButton.Dash)) Dash();
            }
            if (Mathf.Abs(moveInput) > 0.05f && !IsDashing) Face(moveInput > 0f ? 1 : -1);

            if (Animator == null || Animator.runtimeAnimatorController == null) return;
            Vector2 velocity = body.GetVelocity();
            SetFloat(SpeedId, Mathf.Abs(velocity.x));
            SetFloat(VerticalId, velocity.y);
            if (Has(GroundedId)) Animator.SetBool(GroundedId, IsGrounded);
        }

        /// <summary>Request a jump. Also usable from a UI button.</summary>
        public void Jump() => lastJumpPressTime = Time.time;

        public void Dash()
        {
            if (CanDash && Time.time >= nextDashTime) dashRequested = true;
        }

        void FixedUpdate()
        {
            CheckGround();
            if (dashRequested && !IsDashing) StartCoroutine(DashRoutine());
            dashRequested = false;
            if (IsDashing) return;

            Vector2 velocity = body.GetVelocity();
            float acceleration = Acceleration * (IsGrounded ? 1f : AirControl);
            velocity.x = Mathf.MoveTowards(velocity.x, moveInput * Speed, acceleration * Time.fixedDeltaTime);

            if (Time.time - lastJumpPressTime <= JumpBuffer) velocity = TryJump(velocity);

            if (jumpReleased)
            {
                if (velocity.y > 0f) velocity.y *= ShortJumpFactor;
                jumpReleased = jumping = false;
            }
            if (velocity.y <= 0f) jumping = false;
            velocity.y = Mathf.Max(velocity.y, -MaxFallSpeed);
            body.SetVelocity(velocity);
        }

        Vector2 TryJump(Vector2 velocity)
        {
            bool fromGround = Time.time - lastGroundedTime <= CoyoteTime;
            if (!fromGround)
            {
                if (jumpsLeft <= 0) return velocity;
                jumpsLeft--;
            }
            velocity.y = JumpSpeed;
            lastJumpPressTime = lastGroundedTime = -99f;
            lastJumpTime = Time.time;
            jumping = true;
            jumpReleased = IsGrounded = false;
            OnJump.Invoke();
            return velocity;
        }

        void CheckGround()
        {
            bool wasGrounded = IsGrounded;
            IsGrounded = false;
            if (Time.time - lastJumpTime > 0.1f) // the feet still touch the ground right after a jump
            {
                var filter = new ContactFilter2D { useTriggers = false };
                filter.SetLayerMask(GroundLayers);
                int count = bodyCollider.Cast(Vector2.down, filter, hits, GroundCheckDistance);
                for (int i = 0; i < count; i++)
                    if (hits[i].normal.y > 0.5f) IsGrounded = true;
            }
            if (!IsGrounded) return;
            lastGroundedTime = Time.time;
            jumpsLeft = ExtraJumps;
            if (!wasGrounded) OnLand.Invoke();
        }

        IEnumerator DashRoutine()
        {
            IsDashing = true;
            nextDashTime = Time.time + DashDuration + DashCooldown;
            normalGravity = body.gravityScale;
            body.gravityScale = 0f;
            body.SetVelocity(new Vector2(Facing * DashSpeed, 0f));
            if (Animator != null && Has(DashId)) Animator.SetTrigger(DashId);
            OnDash.Invoke();
            yield return new WaitForSeconds(DashDuration);
            body.gravityScale = normalGravity;
            body.SetVelocity(new Vector2(Facing * Speed, 0f));
            IsDashing = false;
        }

        void Face(int direction)
        {
            Facing = direction;
            bool turned = direction > 0 != ArtFacesRight;
            Visual.localRotation = Quaternion.Euler(0f, turned ? 180f : 0f, 0f);
        }

        void SetFloat(int id, float value)
        {
            if (Has(id)) Animator.SetFloat(id, value);
        }

        bool Has(int id) => Animator.HasParameter(id);
    }
}
