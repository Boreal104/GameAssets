using UnityEngine;

namespace Boreal
{
    /// <summary>
    /// Parallax for every child of this object. Children further away on Z follow the camera more,
    /// so they look further away. Can repeat sideways forever.
    /// </summary>
    [AddComponentMenu("Boreal/Camera/Parallax")]
    [DefaultExecutionOrder(900)] // after the camera has moved, before the shake is added
    public class Parallax : MonoBehaviour
    {
        [Tooltip("Uses the main camera when empty.")]
        public Transform CameraTransform;
        [Tooltip("Z distance at which a layer moves almost together with the camera.")]
        [Min(0.01f)] public float FarDistance = 50f;
        [Tooltip("How much of the effect is applied on X and Y.")]
        public Vector2 Strength = new Vector2(1f, 0.5f);
        [Tooltip("Width of the whole repeating pattern. Place enough copies to fill the screen plus one. 0 turns repeating off.")]
        [Min(0f)] public float RepeatWidth;

        Transform[] layers;
        Vector3[] startPositions;
        Vector3 cameraStart;

        void Start()
        {
            if (CameraTransform == null && Camera.main != null) CameraTransform = Camera.main.transform;
            if (CameraTransform == null)
            {
                Debug.LogWarning("Parallax: no camera found.", this);
                enabled = false;
                return;
            }
            cameraStart = CameraTransform.position;
            layers = new Transform[transform.childCount];
            startPositions = new Vector3[layers.Length];
            for (int i = 0; i < layers.Length; i++)
            {
                layers[i] = transform.GetChild(i);
                startPositions[i] = layers[i].position;
            }
        }

        void LateUpdate()
        {
            Vector3 moved = CameraTransform.position - cameraStart;
            for (int i = 0; i < layers.Length; i++)
            {
                if (layers[i] == null) continue;
                // Positive Z is behind the action, negative Z is in front of it.
                float depth = Mathf.Clamp(startPositions[i].z / FarDistance, -1f, 1f);
                Vector3 position = startPositions[i];
                position.x += moved.x * depth * Strength.x;
                position.y += moved.y * depth * Strength.y;
                if (RepeatWidth > 0f)
                    position.x += Mathf.Round(moved.x * (1f - depth * Strength.x) / RepeatWidth) * RepeatWidth;
                layers[i].position = position;
            }
        }
    }
}
