using UnityEngine;

namespace Boreal
{
    /// <summary>
    /// Coin, gem, medkit, ammo or XP orb. Needs a trigger collider, 2D or 3D.
    /// It can fly to the player like a magnet.
    /// </summary>
    [AddComponentMenu("Boreal/Progression/Pickup")]
    public class Pickup : MonoBehaviour
    {
        public enum Kind { Currency, Score, Health, Ammo, Experience, EventOnly }

        public Kind Type = Kind.Currency;
        [Min(0)] public int Amount = 1;
        [Tooltip("Currency name for the Wallet.")]
        public string Currency = "Coins";
        public string CollectorTag = "Player";

        [Header("Magnet")]
        [Tooltip("0 turns the magnet off.")]
        [Min(0f)] public float MagnetRange;
        [Min(0f)] public float MagnetSpeed = 10f;

        [Header("Look")]
        public Vector3 Spin = new Vector3(0f, 90f, 0f);
        public GameObject CollectEffect;
        public AudioClip CollectSound;

        public TriggerEvents.ObjectEvent OnCollected = new TriggerEvents.ObjectEvent();

        Transform collector;
        float searchTimer;
        bool collected;

        void OnEnable()
        {
            collected = false;
            collector = null;
            searchTimer = 0f;
        }

        void Update()
        {
            transform.Rotate(Spin * Time.deltaTime);
            if (MagnetRange <= 0f) return;
            if (collector == null)
            {
                searchTimer -= Time.deltaTime;
                if (searchTimer > 0f) return;
                searchTimer = 0.5f;
                GameObject found = GameObject.FindGameObjectWithTag(CollectorTag);
                if (found == null) return;
                collector = found.transform;
            }
            if (Vector3.Distance(transform.position, collector.position) <= MagnetRange)
                transform.position = Vector3.MoveTowards(transform.position, collector.position, MagnetSpeed * Time.deltaTime);
        }

        void OnTriggerEnter(Collider other) => TryCollect(other.gameObject, other.attachedRigidbody);
        void OnTriggerEnter2D(Collider2D other) => TryCollect(other.gameObject, other.attachedRigidbody);

        void TryCollect(GameObject other, Component body)
        {
            // The player often has its tag on the body and the collider on a child.
            GameObject owner = body != null ? body.gameObject : other;
            if (collected || (!other.CompareTag(CollectorTag) && !owner.CompareTag(CollectorTag))) return;
            if (!Give(owner)) return;

            collected = true;
            if (CollectEffect != null) Pool.Spawn(CollectEffect, transform.position, Quaternion.identity);
            AudioManager.Play(CollectSound);
            OnCollected.Invoke(owner);
            Pool.Despawn(gameObject);
        }

        /// <summary>Returns false when the player cannot use it, so it stays in the world.</summary>
        bool Give(GameObject owner)
        {
            switch (Type)
            {
                case Kind.Currency:
                    Wallet.Add(Currency, Amount);
                    return true;
                case Kind.Score:
                    if (ScoreManager.Instance != null) ScoreManager.Instance.Add(Amount);
                    return true;
                case Kind.Health:
                    Health health = owner.GetComponentInParent<Health>();
                    if (health == null || health.IsDead || health.Current >= health.Max) return false;
                    health.Heal(Amount);
                    return true;
                case Kind.Ammo:
                    Weapon weapon = owner.GetComponentInChildren<Weapon>();
                    if (weapon == null) return false;
                    weapon.AddAmmo(Amount);
                    return true;
                case Kind.Experience:
                    PlayerExperience experience = owner.GetComponentInParent<PlayerExperience>();
                    if (experience == null) return false;
                    experience.Add(Amount);
                    return true;
                default:
                    return true;
            }
        }
    }
}
