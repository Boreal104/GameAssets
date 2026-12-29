using UnityEngine;

namespace Boreal
{
    /// <summary>
    /// Bullet, arrow or fireball for 2D and 3D. Weapon launches it, or call Launch yourself.
    /// It sweeps along its path, so fast bullets do not fly through thin walls.
    /// Needs no Rigidbody or Collider of its own.
    /// </summary>
    [AddComponentMenu("Boreal/Combat/Projectile")]
    public class Projectile : MonoBehaviour
    {
        public bool Is2D;
        [Tooltip("Everything that stops the projectile: walls and targets.")]
        public LayerMask HitLayers = ~0;
        [Min(0.01f)] public float Radius = 0.1f;
        [Min(0f)] public float Lifetime = 4f;
        [Tooltip("Added to the speed every second, for arcs. Example: 0, -9.81, 0.")]
        public Vector3 Gravity;
        [Min(0f)] public float Knockback = 2f;
        [Tooltip("How many damageable targets it passes through before it stops.")]
        [Min(0)] public int Pierce;
        public GameObject HitEffect;

        Vector3 velocity;
        float damage;
        float timer;
        int pierceLeft;
        Transform owner;
        Component lastTarget;

        public void Launch(Vector3 launchVelocity, float launchDamage, Transform launchOwner = null)
        {
            velocity = launchVelocity;
            damage = launchDamage;
            owner = launchOwner;
            timer = Lifetime;
            pierceLeft = Pierce;
            lastTarget = null;
            PointAlongPath();
        }

        void Update()
        {
            timer -= Time.deltaTime;
            if (timer <= 0f)
            {
                Pool.Despawn(gameObject);
                return;
            }

            velocity += Gravity * Time.deltaTime;
            Vector3 step = velocity * Time.deltaTime;
            if (Sweep(step)) return;
            transform.position += step;
            if (Gravity != Vector3.zero) PointAlongPath();
        }

        /// <summary>Returns true when the projectile stopped.</summary>
        bool Sweep(Vector3 step)
        {
            float distance = step.magnitude;
            if (distance <= 0f) return false;
            Vector3 direction = step / distance;

            if (Is2D)
            {
                RaycastHit2D[] hits = Physics2D.CircleCastAll(transform.position, Radius, direction, distance, HitLayers);
                foreach (RaycastHit2D hit in hits) // already sorted by distance
                    if (Hit(hit.collider, hit.collider.isTrigger, hit.point, direction)) return true;
            }
            else
            {
                RaycastHit[] hits = Physics.SphereCastAll(transform.position, Radius, direction, distance, HitLayers);
                System.Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));
                foreach (RaycastHit hit in hits)
                {
                    // Unity reports a zero point when the sweep starts inside a collider.
                    Vector3 point = hit.distance > 0f ? hit.point : transform.position;
                    if (Hit(hit.collider, hit.collider.isTrigger, point, direction)) return true;
                }
            }
            return false;
        }

        bool Hit(Component target, bool isTrigger, Vector3 point, Vector3 direction)
        {
            if (target.transform.IsChildOf(transform)) return false;
            if (owner != null && target.transform.IsChildOf(owner)) return false;

            var damageable = target.GetComponentInParent<IDamageable>() as Component;
            if (damageable == null && isTrigger) return false; // ignore zones and pickups
            if (damageable != null && damageable == lastTarget) return false; // still inside a pierced target

            if (damageable != null)
            {
                Damage.TryDeal(target, damage, direction * Knockback);
                lastTarget = damageable;
            }
            if (HitEffect != null) Pool.Spawn(HitEffect, point, Quaternion.identity);
            if (damageable != null && pierceLeft-- > 0) return false;

            Pool.Despawn(gameObject);
            return true;
        }

        void PointAlongPath()
        {
            if (velocity == Vector3.zero) return;
            // 2D art points right, 3D art points forward.
            if (Is2D) transform.rotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(velocity.y, velocity.x) * Mathf.Rad2Deg);
            else transform.rotation = Quaternion.LookRotation(velocity);
        }
    }
}
