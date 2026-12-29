using UnityEngine;

namespace Boreal
{
    /// <summary>
    /// Side-view enemy: patrols, turns at ledges and walls, chases the player and attacks up close.
    /// Needs a Rigidbody2D and a Collider2D. Add Health so it can die, and MeleeAttack or Weapon so it can attack.
    /// Optional animator parameters: Speed (float), Dead (bool).
    /// </summary>
    [AddComponentMenu("Boreal/Combat/Enemy AI 2D")]
    [RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
    public class EnemyAI2D : MonoBehaviour
    {
        public enum State { Idle, Patrol, Chase, Attack, Dead }

        [Header("Movement")]
        [Min(0f)] public float PatrolSpeed = 2f;
        [Min(0f)] public float ChaseSpeed = 3.5f;
        public Vector2 WalkTime = new Vector2(2f, 4f);
        public Vector2 IdleTime = new Vector2(1f, 2.5f);
        public bool ArtFacesRight = true;
        [Tooltip("Seconds without control after a hit, so knockback can move it.")]
        [Min(0f)] public float HitStun = 0.2f;

        [Header("Senses")]
        public string TargetTag = "Player";
        [Min(0f)] public float SightRange = 7f;
        [Tooltip("Gives up when the target is further away than Sight Range times this.")]
        [Min(1f)] public float LoseMultiplier = 1.5f;
        [Tooltip("Gap between both colliders at which it attacks.")]
        [Min(0f)] public float AttackRange = 0.6f;
        [Tooltip("Walls and floor. The enemy itself must not be on these layers.")]
        public LayerMask GroundLayers = 1;
        public bool StopAtLedges = true;

        public State Current { get; private set; }

        static readonly int SpeedId = Animator.StringToHash("Speed");
        static readonly int DeadId = Animator.StringToHash("Dead");

        Rigidbody2D body;
        Collider2D bodyCollider;
        Health health;
        MeleeAttack melee;
        Weapon weapon;
        Animator animator;
        Transform target;
        Collider2D targetCollider;
        Health targetHealth;
        float stunnedUntil, moveSpeed, stateTimer, searchTimer, turnTimer;
        int facing = 1;

        void Awake()
        {
            body = GetComponent<Rigidbody2D>();
            body.freezeRotation = true;
            bodyCollider = GetComponent<Collider2D>();
            health = GetComponent<Health>();
            melee = GetComponentInChildren<MeleeAttack>();
            weapon = GetComponentInChildren<Weapon>();
            animator = GetComponentInChildren<Animator>();
            if (weapon != null) weapon.PlayerControlled = false;
        }

        void OnEnable()
        {
            if (health != null)
            {
                health.OnDied.AddListener(HandleDeath);
                health.OnDamaged.AddListener(HandleHit);
            }
            stunnedUntil = 0f;
            Animate(DeadId, false);
            Enter(State.Patrol);
        }

        void OnDisable()
        {
            if (health == null) return;
            health.OnDied.RemoveListener(HandleDeath);
            health.OnDamaged.RemoveListener(HandleHit);
        }

        void Update()
        {
            if (Current == State.Dead) return;
            FindTarget();
            stateTimer -= Time.deltaTime;
            turnTimer -= Time.deltaTime;
            float distance = HasTarget ? Vector2.Distance(bodyCollider.bounds.center, targetCollider.bounds.center) : Mathf.Infinity;

            switch (Current)
            {
                case State.Idle:
                    moveSpeed = 0f;
                    if (distance <= SightRange) Enter(State.Chase);
                    else if (stateTimer <= 0f) Enter(State.Patrol);
                    break;
                case State.Patrol:
                    if (turnTimer <= 0f && (WallAhead() || LedgeAhead()))
                    {
                        Face(-facing);
                        turnTimer = 0.3f;
                    }
                    moveSpeed = PatrolSpeed;
                    if (distance <= SightRange) Enter(State.Chase);
                    else if (stateTimer <= 0f) Enter(State.Idle);
                    break;
                case State.Chase:
                    if (distance > SightRange * LoseMultiplier)
                    {
                        Enter(State.Patrol);
                        break;
                    }
                    FaceTarget();
                    moveSpeed = WallAhead() || (StopAtLedges && LedgeAhead()) ? 0f : ChaseSpeed;
                    if (GapToTarget() <= AttackRange) Enter(State.Attack);
                    break;
                case State.Attack:
                    moveSpeed = 0f;
                    if (!HasTarget)
                    {
                        Enter(State.Idle);
                        break;
                    }
                    FaceTarget();
                    if (melee != null) melee.Attack();
                    if (weapon != null)
                    {
                        weapon.AimAt(targetCollider.bounds.center);
                        weapon.TryFire();
                    }
                    if (GapToTarget() > AttackRange + 0.3f) Enter(State.Chase);
                    break;
            }
            if (animator.HasParameter(SpeedId)) animator.SetFloat(SpeedId, moveSpeed);
        }

        void FixedUpdate()
        {
            if (Current != State.Dead && Time.time >= stunnedUntil) body.SetVelocity(new Vector2(facing * moveSpeed, body.GetVelocity().y));
        }

        void Enter(State next)
        {
            Current = next;
            if (next == State.Idle) stateTimer = Random.Range(IdleTime.x, IdleTime.y);
            if (next != State.Patrol) return;
            stateTimer = Random.Range(WalkTime.x, WalkTime.y);
            Face(Random.value < 0.5f ? -1 : 1);
        }

        bool HasTarget => target != null && targetCollider != null && target.gameObject.activeInHierarchy
            && (targetHealth == null || !targetHealth.IsDead);

        void FindTarget()
        {
            searchTimer -= Time.deltaTime;
            if (target != null || searchTimer > 0f) return;
            searchTimer = 0.5f;
            GameObject found = GameObject.FindGameObjectWithTag(TargetTag);
            if (found == null) return;
            target = found.transform;
            targetCollider = found.GetComponentInChildren<Collider2D>();
            targetHealth = found.GetComponentInParent<Health>();
        }

        float GapToTarget() => HasTarget ? bodyCollider.Distance(targetCollider).distance : Mathf.Infinity;

        void FaceTarget()
        {
            if (!HasTarget) return;
            float difference = targetCollider.bounds.center.x - bodyCollider.bounds.center.x;
            if (Mathf.Abs(difference) > 0.1f) Face(difference > 0f ? 1 : -1);
        }

        bool WallAhead()
        {
            Bounds bounds = bodyCollider.bounds;
            return Physics2D.Raycast(bounds.center, Vector2.right * facing, bounds.extents.x + 0.15f, GroundLayers);
        }

        bool LedgeAhead()
        {
            Bounds bounds = bodyCollider.bounds;
            var foot = new Vector2(bounds.center.x + facing * (bounds.extents.x + 0.1f), bounds.min.y + 0.1f);
            return !Physics2D.Raycast(foot, Vector2.down, 0.6f, GroundLayers);
        }

        void Face(int direction)
        {
            facing = direction;
            bool turned = direction > 0 != ArtFacesRight;
            transform.rotation = Quaternion.Euler(0f, turned ? 180f : 0f, 0f);
        }

        void HandleHit(float amount)
        {
            stunnedUntil = Time.time + HitStun;
            if (Current == State.Idle || Current == State.Patrol)
            {
                FaceTarget();
                Enter(State.Chase);
            }
        }

        void HandleDeath()
        {
            Current = State.Dead;
            moveSpeed = 0f;
            body.SetVelocity(new Vector2(0f, body.GetVelocity().y));
            Animate(DeadId, true);
        }

        void Animate(int id, bool value)
        {
            if (animator.HasParameter(id)) animator.SetBool(id, value);
        }

        void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, SightRange);
        }
    }
}
