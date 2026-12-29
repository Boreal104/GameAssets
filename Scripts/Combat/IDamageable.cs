using UnityEngine;

namespace Boreal
{
    /// <summary>Anything that can be hurt. Health implements it, and your own scripts can too.</summary>
    public interface IDamageable
    {
        void TakeDamage(float amount, Vector3 knockback);
    }

    public static class Damage
    {
        /// <summary>Hurts the target if it, or one of its parents, is damageable.</summary>
        public static bool TryDeal(Component target, float amount, Vector3 knockback = default)
        {
            if (target == null) return false;
            IDamageable damageable = target.GetComponentInParent<IDamageable>();
            if (damageable == null) return false;
            damageable.TakeDamage(amount, knockback);
            return true;
        }
    }
}
