using System.Collections;
using UnityEngine;

namespace Boreal
{
    /// <summary>
    /// Platformer camera with two zones. Inside FrameSize the camera only drifts a little.
    /// When the target leaves FrameSize the frame shifts in steps, and speeds up if the target is far away.
    /// Put it on the camera. Add CameraShake next to it for shakes.
    /// </summary>
    [AddComponentMenu("Boreal/Camera/Camera Follow 2D")]
    public class CameraFollow2D : MonoBehaviour
    {
        public Transform Target;
        public Vector3 Offset = new Vector3(0f, 1f, -10f);

        [Header("Zones")]
        [Tooltip("The target can move inside this area without shifting the frame.")]
        public Vector2 FrameSize = new Vector2(8f, 5f);
        [Tooltip("How far the camera may drift inside the frame. Keep it smaller than Frame Size.")]
        public Vector2 DriftSize = new Vector2(3f, 2f);
        [Tooltip("Smallest distance the frame moves when the target leaves it.")]
        public Vector2 FrameStep = new Vector2(2f, 1.5f);

        [Header("Speed")]
        [Min(0f)] public float DriftSpeed = 2f;
        [Min(0f)] public float ShiftSpeed = 4f;
        [Min(0f)] public float MaxShiftSpeed = 14f;

        [Header("Level limits")]
        public bool UseLimits;
        public Vector2 MinPosition = new Vector2(-50f, -50f);
        public Vector2 MaxPosition = new Vector2(50f, 50f);

        Vector3 framePosition;
        Coroutine flow;
        bool flowing;

        void Start()
        {
            if (Target == null) Debug.LogWarning("CameraFollow2D: no Target assigned.", this);
            else SnapToTarget();
        }

        public void SnapToTarget()
        {
            if (Target == null) return;
            framePosition = Target.position + Offset;
            transform.position = Limit(framePosition);
        }

        void LateUpdate()
        {
            if (Target == null) return;

            Vector3 wanted = Target.position + Offset;
            // Keep shifting during a cinematic, so the frame is correct when it ends.
            framePosition.x = ShiftAxis(framePosition.x, wanted.x, FrameSize.x, FrameStep.x);
            framePosition.y = ShiftAxis(framePosition.y, wanted.y, FrameSize.y, FrameStep.y);
            if (flowing) return;

            Vector3 goal = wanted;
            goal.x = Mathf.Clamp(wanted.x, framePosition.x - DriftSize.x * 0.5f, framePosition.x + DriftSize.x * 0.5f);
            goal.y = Mathf.Clamp(wanted.y, framePosition.y - DriftSize.y * 0.5f, framePosition.y + DriftSize.y * 0.5f);
            goal = Limit(goal);

            float distance = Vector2.Distance(transform.position, goal);
            float speed = distance > 0.5f ? Mathf.Clamp(ShiftSpeed * distance, ShiftSpeed, Mathf.Max(ShiftSpeed, MaxShiftSpeed)) : DriftSpeed;
            transform.position = Vector3.Lerp(transform.position, goal, BorealExtensions.Damp(speed, Time.deltaTime));
        }

        static float ShiftAxis(float frame, float wanted, float size, float step)
        {
            float difference = wanted - frame;
            float excess = Mathf.Abs(difference) - size * 0.5f;
            if (excess <= 0f) return frame;
            step = Mathf.Max(0.01f, step);
            return frame + Mathf.Sign(difference) * Mathf.Ceil(excess / step) * step;
        }

        Vector3 Limit(Vector3 position)
        {
            if (!UseLimits) return position;
            position.x = Mathf.Clamp(position.x, MinPosition.x, MaxPosition.x);
            position.y = Mathf.Clamp(position.y, MinPosition.y, MaxPosition.y);
            return position;
        }

        /// <summary>Cinematic: jump to one point, glide to another, then follow the target again.</summary>
        public void Flow(Vector3 from, Vector3 to, float duration) => StartFlow(from, to, false, duration);

        /// <summary>Cinematic: jump to a point, then glide back to the target even if it moves.</summary>
        public void FlowToTarget(Vector3 from, float duration) => StartFlow(from, Vector3.zero, true, duration);

        void StartFlow(Vector3 from, Vector3 to, bool toTarget, float duration)
        {
            if (flow != null) StopCoroutine(flow);
            flow = StartCoroutine(FlowRoutine(from, to, toTarget, duration));
        }

        IEnumerator FlowRoutine(Vector3 from, Vector3 to, bool toTarget, float duration)
        {
            flowing = true;
            yield return Ease.Run(duration, EaseType.InOutQuad, t =>
            {
                Vector3 end = toTarget && Target != null ? Limit(Target.position + Offset) : to;
                transform.position = Vector3.Lerp(from, end, t);
            }, null, false);
            flowing = false;
        }

        void OnDisable() => flowing = false;

        void OnDrawGizmosSelected()
        {
            Vector3 center = Application.isPlaying ? framePosition : Target != null ? Target.position + Offset : transform.position;
            center.z = 0f;
            Gizmos.color = Color.red;
            Gizmos.DrawWireCube(center, FrameSize);
            Gizmos.color = Color.green;
            Gizmos.DrawWireCube(center, DriftSize);
        }
    }
}
