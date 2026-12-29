using UnityEngine;

namespace Boreal
{
    /// <summary>
    /// A fan of raycasts that tells an AI how much free space there is in each direction.
    /// Use Values as input for a neural network, or ask GetClearestDirection for simple avoidance.
    /// </summary>
    [AddComponentMenu("Boreal/Movement/Ray Sensor")]
    public class RaySensor : MonoBehaviour
    {
        [Range(1, 64)] public int RayCount = 9;
        [Range(0f, 360f)] public float FieldOfView = 120f;
        [Min(0.01f)] public float Range = 10f;
        public Vector3 OriginOffset = new Vector3(0f, 0.5f, 0f);
        public LayerMask Layers = ~0;

        /// <summary>One value per ray, left to right. 1 is free, 0 is touching.</summary>
        public float[] Values { get; private set; } = new float[0];

        void FixedUpdate() => Scan();

        public void Scan()
        {
            if (Values.Length != RayCount) Values = new float[RayCount];
            Vector3 origin = transform.TransformPoint(OriginOffset);
            for (int i = 0; i < RayCount; i++)
                Values[i] = Physics.Raycast(origin, Direction(i), out RaycastHit hit, Range, Layers, QueryTriggerInteraction.Ignore)
                    ? hit.distance / Range
                    : 1f;
        }

        /// <summary>World direction of a ray.</summary>
        public Vector3 Direction(int index) => Quaternion.AngleAxis(Angle(index), transform.up) * transform.forward;

        /// <summary>The direction with the most space. Prefers straight ahead when several are equal.</summary>
        public Vector3 GetClearestDirection()
        {
            int best = RayCount / 2;
            for (int i = 0; i < Values.Length; i++)
            {
                bool clearer = Values[i] > Values[best] + 0.001f;
                bool straighter = Mathf.Abs(Values[i] - Values[best]) <= 0.001f && Mathf.Abs(Angle(i)) < Mathf.Abs(Angle(best));
                if (clearer || straighter) best = i;
            }
            return Direction(best);
        }

        /// <summary>True when something is closer than distance within the given angle from straight ahead.</summary>
        public bool IsBlocked(float distance, float withinAngle = 15f)
        {
            for (int i = 0; i < Values.Length; i++)
                if (Mathf.Abs(Angle(i)) <= withinAngle && Values[i] * Range < distance) return true;
            return false;
        }

        float Angle(int index) => RayCount == 1 ? 0f : Mathf.Lerp(-FieldOfView * 0.5f, FieldOfView * 0.5f, index / (RayCount - 1f));

        void OnDrawGizmosSelected()
        {
            Vector3 origin = transform.TransformPoint(OriginOffset);
            for (int i = 0; i < RayCount; i++)
            {
                float value = i < Values.Length ? Values[i] : 1f;
                Gizmos.color = Color.Lerp(Color.red, Color.green, value);
                Gizmos.DrawRay(origin, Direction(i) * (Range * value));
            }
        }
    }
}
