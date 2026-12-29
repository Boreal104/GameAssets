using UnityEngine;

namespace Boreal
{
    /// <summary>
    /// Put it on the camera, then call CameraShake.Shake(0.4f) from anywhere.
    /// Works on top of any follow script that moves the camera in LateUpdate.
    /// </summary>
    [AddComponentMenu("Boreal/Camera/Camera Shake")]
    [DefaultExecutionOrder(1000)] // after the follow scripts
    public class CameraShake : MonoBehaviour
    {
        static CameraShake active;

        public Vector2 MaxOffset = new Vector2(0.6f, 0.6f);
        [Tooltip("Degrees of roll at full strength.")]
        public float MaxAngle = 4f;
        public float Frequency = 25f;
        [Tooltip("Strength lost per second.")]
        public float Decay = 1.5f;

        float trauma;
        float seed;
        Vector3 appliedOffset;
        Quaternion appliedRotation = Quaternion.identity;

        void OnEnable()
        {
            active = this;
            seed = Random.value * 100f;
        }

        void OnDisable()
        {
            RemoveShake();
            trauma = 0f;
            if (active == this) active = null;
        }

        /// <summary>0.2 is a light hit, 0.8 and above is an explosion. Calls add up.</summary>
        public static void Shake(float strength)
        {
            if (active != null) active.AddShake(strength);
        }

        public void AddShake(float strength) => trauma = Mathf.Clamp01(trauma + strength);

        // Take the shake off again before the follow script reads the camera position.
        void Update() => RemoveShake();

        void LateUpdate()
        {
            if (trauma <= 0f) return;
            float power = trauma * trauma;
            float time = Time.time * Frequency;
            appliedOffset = transform.rotation * new Vector3(Noise(0f, time) * MaxOffset.x, Noise(10f, time) * MaxOffset.y, 0f) * power;
            appliedRotation = Quaternion.Euler(0f, 0f, Noise(20f, time) * MaxAngle * power);
            transform.position += appliedOffset;
            transform.rotation *= appliedRotation;
            trauma = Mathf.Max(0f, trauma - Decay * Time.deltaTime);
        }

        void RemoveShake()
        {
            transform.position -= appliedOffset;
            transform.rotation *= Quaternion.Inverse(appliedRotation);
            appliedOffset = Vector3.zero;
            appliedRotation = Quaternion.identity;
        }

        float Noise(float row, float time) => Mathf.PerlinNoise(seed + row, time) * 2f - 1f;
    }
}
