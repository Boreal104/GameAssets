using System;
using UnityEngine;
using UnityEngine.Events;

namespace Boreal
{
    /// <summary>
    /// Health for players, enemies, bosses and breakable objects.
    /// Connect a StatBar to show it, and DamageFeedback for flashes and damage numbers.
    /// </summary>
    [AddComponentMenu("Boreal/Combat/Health")]
    public class Health : MonoBehaviour, IDamageable
    {
        [Serializable] public class FloatEvent : UnityEvent<float> { }

        [Min(1f)] public float Max = 100f;
        [Tooltip("Takes hits and shows feedback, but never dies. Good for training dummies.")]
        public bool Unkillable;
        [Tooltip("Seconds without damage after each hit.")]
        [Min(0f)] public float InvulnerableTime;
        [Tooltip("Health gained per second.")]
        [Min(0f)] public float Regeneration;
        [Tooltip("How strongly hits push this object. 0 turns knockback off.")]
        [Min(0f)] public float KnockbackMultiplier = 1f;

        [Header("Death")]
        public bool RemoveOnDeath = true;
        [Min(0f)] public float RemoveDelay;
        [Tooltip("Optional explosion or ragdoll, spawned on death.")]
        public GameObject DeathEffect;

        [Tooltip("Sends health from 0 to 1 whenever it changes.")]
        public FloatEvent OnChanged = new FloatEvent();
        [Tooltip("Sends the amount of damage.")]
        public FloatEvent OnDamaged = new FloatEvent();
        public UnityEvent OnDied = new UnityEvent();

        public float Current { get; private set; }
        public float Normalized => Max > 0f ? Current / Max : 0f;
        public bool IsDead { get; private set; }
        /// <summary>Set from code for shields, dashes and cutscenes.</summary>
        public bool Invulnerable { get; set; }

        float vulnerableAt;
        float removeAt;

        void OnEnable() => Revive();

        void Update()
        {
            if (IsDead)
            {
                if (RemoveOnDeath && Time.time >= removeAt) Pool.Despawn(gameObject);
                return;
            }
            if (Regeneration > 0f && Current < Max) Set(Current + Regeneration * Time.deltaTime);
        }

        /// <summary>Back to full health. Runs by itself when the object is enabled.</summary>
        public void Revive()
        {
            IsDead = false;
            vulnerableAt = 0f;
            Set(Max);
        }

        /// <summary>UnityEvent-friendly version without knockback.</summary>
        public void Hurt(float amount) => TakeDamage(amount, Vector3.zero);

        public void TakeDamage(float amount, Vector3 knockback)
        {
            if (IsDead || Invulnerable || amount <= 0f || Time.time < vulnerableAt) return;
            vulnerableAt = Time.time + InvulnerableTime;
            Push(knockback * KnockbackMultiplier);

            float next = Current - amount;
            Set(Unkillable ? Mathf.Max(1f, next) : next);
            OnDamaged.Invoke(amount);
            if (Current <= 0f) Die();
        }

        public void Heal(float amount)
        {
            if (!IsDead && amount > 0f) Set(Current + amount);
        }

        /// <summary>Changes the maximum, for upgrades. Can fill health up at the same time.</summary>
        public void SetMax(float value, bool refill = false)
        {
            Max = Mathf.Max(1f, value);
            Set(refill ? Max : Current);
        }

        public void Kill()
        {
            if (IsDead) return;
            Set(0f);
            Die();
        }

        void Die()
        {
            IsDead = true;
            removeAt = Time.time + RemoveDelay;
            if (DeathEffect != null) Pool.Spawn(DeathEffect, transform.position, Quaternion.identity);
            OnDied.Invoke();
        }

        void Set(float value)
        {
            Current = Mathf.Clamp(value, 0f, Max);
            OnChanged.Invoke(Normalized);
        }

        void Push(Vector3 impulse)
        {
            if (impulse == Vector3.zero) return;
            if (TryGetComponent(out Rigidbody body)) body.AddForce(impulse, ForceMode.Impulse);
            else if (TryGetComponent(out Rigidbody2D body2D)) body2D.AddForce(impulse, ForceMode2D.Impulse);
        }
    }
}
