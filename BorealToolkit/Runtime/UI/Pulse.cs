using UnityEngine;

namespace Boreal
{
    /// <summary>Makes a button, icon or pickup grow and shrink to get attention.</summary>
    [AddComponentMenu("Boreal/UI/Pulse")]
    public class Pulse : MonoBehaviour
    {
        [Min(0f)] public float MinScale = 0.95f;
        [Min(0f)] public float MaxScale = 1.08f;
        [Tooltip("Pulses per second.")]
        [Min(0f)] public float Speed = 1f;
        [Tooltip("Keep going while the game is paused.")]
        public bool Unscaled = true;

        Vector3 normalScale;
        float time;

        void Awake() => normalScale = transform.localScale;

        void OnEnable() => time = 0f;

        void OnDisable() => transform.localScale = normalScale;

        void Update()
        {
            time += Unscaled ? Time.unscaledDeltaTime : Time.deltaTime;
            float wave = (Mathf.Sin(time * Speed * Mathf.PI * 2f) + 1f) * 0.5f;
            transform.localScale = normalScale * Mathf.Lerp(MinScale, MaxScale, wave);
        }
    }
}
