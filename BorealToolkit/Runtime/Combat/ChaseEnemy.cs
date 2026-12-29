using UnityEngine;

namespace Boreal
{
    /// <summary>
    /// Simple 3D enemy that runs at the player and attacks up close. For wave and survival games.
    /// WaveSpawner makes later waves stronger through SetStrength.
    /// </summary>
    [AddComponentMenu("Boreal/Combat/Chase Enemy")]
    [RequireComponent(typeof(Rigidbody))]
    public class ChaseEnemy : MonoBehaviour
    {
        public string TargetTag = "Player";
        [Min(0f)] public float Speed = 3.5f;
        [Min(0f)] public float TurnSpeed = 8f;
        [Tooltip("Only chase within this distance. 0 means always.")]
        [Min(0f)] public float SightRange;

        [Tooltip("Seconds without control after a hit, so knockback can move it.")]
        [Min(0f)] public float HitStun = 0.2f;

        [Header("Attack")]
        [Min(0f)] public float AttackRange = 1.8f;
        [Min(0f)] public float AttackDamage = 10f;
        [Min(0.05f)] public float AttackInterval = 1f;
        [Min(0f)] public float AttackKnockback = 3f;

        Rigidbody body;
        Health health;
        Transform target;
        float searchTimer, nextAttackTime, stunnedUntil;
        float strength = 1f;
        float baseHealth;

        void Awake()
        {
            body = GetComponent<Rigidbody>();
            body.constraints |= RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
            if (TryGetComponent(out health)) baseHealth = health.Max;
        }

        void OnEnable()
        {
            stunnedUntil = 0f;
            if (health != null) health.OnDamaged.AddListener(HandleHit);
        }

        void OnDisable()
        {
            if (health != null) health.OnDamaged.RemoveListener(HandleHit);
        }

        void HandleHit(float amount) => stunnedUntil = Time.time + HitStun;

        /// <summary>1 is normal, 2 doubles health and damage.</summary>
        public void SetStrength(float value)
        {
            strength = Mathf.Max(0.01f, value);
            if (health != null) health.SetMax(baseHealth * strength, true);
        }

        void FixedUpdate()
        {
            if (Time.time < stunnedUntil || (health != null && health.IsDead)) return;
            if (target == null)
            {
                searchTimer -= Time.fixedDeltaTime;
                if (searchTimer > 0f) return;
                searchTimer = 0.5f;
                GameObject found = GameObject.FindGameObjectWithTag(TargetTag);
                if (found == null) return;
                target = found.transform;
            }

            Vector3 toTarget = target.position - body.position;
            toTarget.y = 0f;
            float distance = toTarget.magnitude;
            bool sees = target.gameObject.activeInHierarchy && (SightRange <= 0f || distance <= SightRange);

            Vector3 move = sees && distance > AttackRange ? toTarget / distance * Speed : Vector3.zero;
            body.SetVelocity(new Vector3(move.x, body.GetVelocity().y, move.z));
            if (!sees || distance < 0.01f) return;

            Quaternion wanted = Quaternion.LookRotation(toTarget);
            body.MoveRotation(Quaternion.Slerp(body.rotation, wanted, BorealExtensions.Damp(TurnSpeed, Time.fixedDeltaTime)));

            if (distance > AttackRange || Time.time < nextAttackTime) return;
            nextAttackTime = Time.time + AttackInterval;
            Damage.TryDeal(target, AttackDamage * strength, toTarget.normalized * AttackKnockback);
        }
    }
}
