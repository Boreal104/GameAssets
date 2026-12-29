using UnityEngine;

namespace Boreal
{
    /// <summary>
    /// Moves at a constant speed. With Wrap Distance it jumps back and repeats,
    /// for scrolling stars, menu backgrounds and endless runner obstacles.
    /// </summary>
    [AddComponentMenu("Boreal/Movement/Constant Mover")]
    public class ConstantMover : MonoBehaviour
    {
        public Vector3 Velocity = new Vector3(-3f, 0f, 0f);
        public Vector3 RotationPerSecond;
        [Tooltip("Jump back after moving this far. 0 means never.")]
        [Min(0f)] public float WrapDistance;
        [Tooltip("Keep moving while the game is paused, for menus.")]
        public bool IgnorePause;

        Vector3 travelled;

        void OnEnable() => travelled = Vector3.zero;

        void Update()
        {
            float delta = IgnorePause ? Time.unscaledDeltaTime : Time.deltaTime;
            Vector3 step = Velocity * delta;
            travelled += step;
            if (WrapDistance > 0f && travelled.magnitude >= WrapDistance)
            {
                Vector3 back = travelled.normalized * WrapDistance;
                step -= back;
                travelled -= back;
            }
            transform.position += step;
            transform.Rotate(RotationPerSecond * delta);
        }
    }
}
