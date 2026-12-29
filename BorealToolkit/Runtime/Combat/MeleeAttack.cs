using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace Boreal
{
    /// <summary>
    /// Hits everything in a circle in front of the character. For punches, kicks and swords, in 2D and 3D.
    /// Call Attack from input, ComboInput or an AI.
    /// </summary>
    [AddComponentMenu("Boreal/Combat/Melee Attack")]
    public class MeleeAttack : MonoBehaviour
    {
        public bool Is2D = true;
        [Tooltip("Center of the hit area. Place it in front of the character.")]
        public Transform HitPoint;
        [Min(0.01f)] public float Radius = 0.8f;
        public LayerMask TargetLayers = ~0;
        [Min(0f)] public float Damage = 10f;
        [Min(0f)] public float Knockback = 5f;
        [Min(0f)] public float Cooldown = 0.4f;
        [Tooltip("Seconds between starting the swing and the hit.")]
        [Min(0f)] public float HitDelay = 0.1f;

        [Tooltip("Optional animator and trigger name.")]
        public Animator Animator;
        public string TriggerName = "Attack";
        [Tooltip("Attack with the Fire button.")]
        public bool PlayerControlled;

        public UnityEvent OnAttack = new UnityEvent();
        public UnityEvent OnHit = new UnityEvent();

        float nextAttackTime;

        void Awake()
        {
            if (HitPoint == null) HitPoint = transform;
        }

        void Update()
        {
            if (PlayerControlled && Time.timeScale > 0f && GameInput.GetButtonDown(GameButton.Fire)) Attack();
        }

        public void Attack() => TryAttack(1f);

        /// <summary>Use the multiplier for heavy attacks and combos. Returns false during the cooldown.</summary>
        public bool TryAttack(float damageMultiplier)
        {
            if (Time.time < nextAttackTime || !isActiveAndEnabled) return false;
            nextAttackTime = Time.time + Cooldown;
            int trigger = Animator.StringToHash(TriggerName);
            if (Animator.HasParameter(trigger)) Animator.SetTrigger(trigger);
            OnAttack.Invoke();
            StartCoroutine(HitAfterDelay(damageMultiplier));
            return true;
        }

        IEnumerator HitAfterDelay(float multiplier)
        {
            if (HitDelay > 0f) yield return new WaitForSeconds(HitDelay);
            Component[] targets = Is2D
                ? (Component[])Physics2D.OverlapCircleAll(HitPoint.position, Radius, TargetLayers)
                : Physics.OverlapSphere(HitPoint.position, Radius, TargetLayers);

            var alreadyHit = new HashSet<IDamageable>(); // a target can have several colliders
            foreach (Component target in targets)
            {
                if (target.transform.IsChildOf(transform)) continue;
                IDamageable damageable = target.GetComponentInParent<IDamageable>();
                if (damageable == null || !alreadyHit.Add(damageable)) continue;
                Vector3 push = target.transform.position - transform.position;
                if (Is2D) push.z = 0f;
                damageable.TakeDamage(Damage * multiplier, push.normalized * Knockback);
            }
            if (alreadyHit.Count > 0) OnHit.Invoke();
        }

        void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(HitPoint != null ? HitPoint.position : transform.position, Radius);
        }
    }
}
