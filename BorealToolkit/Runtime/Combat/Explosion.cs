using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace Boreal
{
    /// <summary>Damages and pushes everything in a radius. For bombs, mines and barrels.</summary>
    [AddComponentMenu("Boreal/Combat/Explosion")]
    public class Explosion : MonoBehaviour
    {
        public bool Is2D;
        [Min(0.01f)] public float Radius = 4f;
        [Min(0f)] public float Damage = 50f;
        [Tooltip("Share of the damage dealt at the edge of the radius.")]
        [Range(0f, 1f)] public float EdgeDamage = 0.25f;
        [Min(0f)] public float Force = 10f;
        public LayerMask Layers = ~0;
        [Tooltip("Seconds after spawning. Negative means only when Explode is called.")]
        public float Fuse = 2f;
        [Range(0f, 1f)] public float Shake = 0.7f;
        public GameObject Effect;
        public AudioClip Sound;
        public UnityEvent OnExplode = new UnityEvent();

        float timer;
        bool exploded;

        void OnEnable()
        {
            timer = Fuse;
            exploded = false;
        }

        void Update()
        {
            if (Fuse < 0f) return;
            timer -= Time.deltaTime;
            if (timer <= 0f) Explode();
        }

        public void Explode()
        {
            if (exploded) return; // two barrels must not set each other off forever
            exploded = true;

            Component[] targets = Is2D
                ? (Component[])Physics2D.OverlapCircleAll(transform.position, Radius, Layers)
                : Physics.OverlapSphere(transform.position, Radius, Layers);

            var done = new HashSet<Object>();
            foreach (Component target in targets)
            {
                if (target == null || target.transform.IsChildOf(transform)) continue;
                Vector3 away = target.transform.position - transform.position;
                float closeness = 1f - Mathf.Clamp01(away.magnitude / Radius);
                Vector3 push = away.normalized * (Force * Mathf.Lerp(0.3f, 1f, closeness));

                var damageable = target.GetComponentInParent<IDamageable>() as Component;
                if (damageable != null)
                {
                    if (done.Add(damageable))
                        ((IDamageable)damageable).TakeDamage(Damage * Mathf.Lerp(EdgeDamage, 1f, closeness), push);
                    continue; // Health applies the push itself
                }
                if (target is Collider c && c.attachedRigidbody != null && done.Add(c.attachedRigidbody))
                    c.attachedRigidbody.AddForce(push, ForceMode.Impulse);
                else if (target is Collider2D c2 && c2.attachedRigidbody != null && done.Add(c2.attachedRigidbody))
                    c2.attachedRigidbody.AddForce(push, ForceMode2D.Impulse);
            }

            if (Effect != null) Pool.Spawn(Effect, transform.position, Quaternion.identity);
            CameraShake.Shake(Shake);
            AudioManager.Play(Sound);
            OnExplode.Invoke();
            Pool.Despawn(gameObject);
        }

        void OnDrawGizmosSelected()
        {
            Gizmos.color = new Color(1f, 0.5f, 0f);
            Gizmos.DrawWireSphere(transform.position, Radius);
        }
    }
}
