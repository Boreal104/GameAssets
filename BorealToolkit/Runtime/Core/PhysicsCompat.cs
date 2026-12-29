using UnityEngine;

namespace Boreal
{
    /// <summary>
    /// Unity 6 renamed velocity to linearVelocity. These helpers let the same script
    /// compile on Unity 2022 and every Unity 6 version.
    /// </summary>
    public static class PhysicsCompat
    {
#if UNITY_6000_0_OR_NEWER
        public static Vector3 GetVelocity(this Rigidbody body) => body.linearVelocity;
        public static void SetVelocity(this Rigidbody body, Vector3 value) => body.linearVelocity = value;
#else
        public static Vector3 GetVelocity(this Rigidbody body) => body.velocity;
        public static void SetVelocity(this Rigidbody body, Vector3 value) => body.velocity = value;
#endif

        // The 2D rename came later: 6000.0.3f1 does not have Rigidbody2D.linearVelocity yet.
#if UNITY_6000_1_OR_NEWER
        public static Vector2 GetVelocity(this Rigidbody2D body) => body.linearVelocity;
        public static void SetVelocity(this Rigidbody2D body, Vector2 value) => body.linearVelocity = value;
#else
#pragma warning disable 618 // later 6000.0 versions mark velocity as obsolete, but it still works
        public static Vector2 GetVelocity(this Rigidbody2D body) => body.velocity;
        public static void SetVelocity(this Rigidbody2D body, Vector2 value) => body.velocity = value;
#pragma warning restore 618
#endif
    }
}
