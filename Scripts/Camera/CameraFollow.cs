using UnityEngine;

namespace Boreal
{
    /// <summary>
    /// Smooth follow camera for 3D and simple 2D games. Put it on the camera and set Target.
    /// Grew out of CameraMovement.cs, but needs no Rigidbody and behaves the same at any frame rate.
    /// </summary>
    [AddComponentMenu("Boreal/Camera/Camera Follow")]
    public class CameraFollow : MonoBehaviour
    {
        public Transform Target;
        [Tooltip("Keep the distance the camera has in the scene when the game starts.")]
        public bool UseStartOffset = true;
        public Vector3 Offset = new Vector3(0f, 8f, -8f);
        [Tooltip("Higher is snappier.")]
        [Min(0f)] public float FollowSpeed = 6f;
        [Tooltip("Rotate the offset with the target, for a third person view.")]
        public bool RotateWithTarget;
        [Tooltip("Always look at the target.")]
        public bool LookAtTarget;

        [Header("Axes to follow")]
        public bool FollowX = true;
        public bool FollowY = true;
        public bool FollowZ = true;

        [Header("Limits")]
        public bool UseLimits;
        public Vector3 MinPosition = new Vector3(-50f, -50f, -50f);
        public Vector3 MaxPosition = new Vector3(50f, 50f, 50f);

        void Start()
        {
            if (Target == null)
            {
                Debug.LogWarning("CameraFollow: no Target assigned.", this);
                return;
            }
            if (!UseStartOffset) return;
            Offset = transform.position - Target.position;
            if (RotateWithTarget) Offset = Quaternion.Inverse(Target.rotation) * Offset;
        }

        void LateUpdate()
        {
            if (Target == null) return;
            transform.position = Vector3.Lerp(transform.position, DesiredPosition(), BorealExtensions.Damp(FollowSpeed, Time.deltaTime));
            if (LookAtTarget) transform.LookAt(Target);
        }

        /// <summary>Jump straight to the target, for example after a respawn.</summary>
        public void SnapToTarget()
        {
            if (Target != null) transform.position = DesiredPosition();
        }

        Vector3 DesiredPosition()
        {
            Vector3 wanted = Target.position + (RotateWithTarget ? Target.rotation * Offset : Offset);
            Vector3 current = transform.position;
            if (!FollowX) wanted.x = current.x;
            if (!FollowY) wanted.y = current.y;
            if (!FollowZ) wanted.z = current.z;
            if (UseLimits) wanted = Vector3.Max(MinPosition, Vector3.Min(MaxPosition, wanted));
            return wanted;
        }
    }
}
