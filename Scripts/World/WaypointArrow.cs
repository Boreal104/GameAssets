using UnityEngine;

namespace Boreal
{
    /// <summary>
    /// UI arrow that stays on the target, or at the screen edge pointing to it when it is off screen.
    /// Put it on a UI image inside a full-screen Canvas. The art should point up.
    /// </summary>
    [AddComponentMenu("Boreal/World/Waypoint Arrow")]
    [RequireComponent(typeof(RectTransform))]
    public class WaypointArrow : MonoBehaviour
    {
        public Transform Target;
        public Vector3 WorldOffset = Vector3.up;
        [Tooltip("Distance from the screen edge in pixels.")]
        [Min(0f)] public float EdgeMargin = 60f;
        [Tooltip("Hide while the target is visible.")]
        public bool HideOnScreen;
        [Tooltip("Optional, shows the distance in meters.")]
        public TMPro.TMP_Text DistanceText;
        [Tooltip("The distance is measured from here. Uses the camera when empty.")]
        public Transform Player;

        RectTransform rect;
        Canvas canvas;
        CanvasGroup group;
        Camera view;

        void Awake()
        {
            rect = (RectTransform)transform;
            canvas = GetComponentInParent<Canvas>();
            // Fading keeps this script running. Switching the object off would stop it.
            if (!TryGetComponent(out group)) group = gameObject.AddComponent<CanvasGroup>();
            group.blocksRaycasts = false;
        }

        void LateUpdate()
        {
            if (view == null) view = Camera.main;
            if (Target == null || view == null || !Target.gameObject.activeInHierarchy)
            {
                group.alpha = 0f;
                return;
            }

            Vector3 screen = view.WorldToScreenPoint(Target.position + WorldOffset);
            var size = new Vector2(Screen.width, Screen.height);
            Vector2 position = Place(screen, size, EdgeMargin, out bool onScreen, out Vector2 direction);

            group.alpha = onScreen && HideOnScreen ? 0f : 1f;
            Camera uiCamera = canvas != null && canvas.renderMode != RenderMode.ScreenSpaceOverlay ? canvas.worldCamera : null;
            if (RectTransformUtility.ScreenPointToWorldPointInRectangle((RectTransform)rect.parent, position, uiCamera, out Vector3 world))
                rect.position = world;
            // On screen it points down at the target.
            Vector2 pointing = onScreen ? Vector2.down : direction;
            rect.localRotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(pointing.y, pointing.x) * Mathf.Rad2Deg - 90f);

            if (DistanceText == null) return;
            Vector3 from = Player != null ? Player.position : view.transform.position;
            DistanceText.text = Mathf.RoundToInt(Vector3.Distance(from, Target.position)) + " m";
            DistanceText.transform.rotation = canvas != null ? canvas.transform.rotation : Quaternion.identity;
        }

        /// <summary>Works out where the arrow goes. screen.z is negative when the target is behind the camera.</summary>
        public static Vector2 Place(Vector3 screen, Vector2 size, float margin, out bool onScreen, out Vector2 direction)
        {
            Vector2 center = size * 0.5f;
            Vector2 offset = new Vector2(screen.x, screen.y) - center;
            bool behind = screen.z < 0f;
            if (behind) offset = -offset; // Unity mirrors points behind the camera

            var half = new Vector2(Mathf.Max(1f, center.x - margin), Mathf.Max(1f, center.y - margin));
            onScreen = !behind && Mathf.Abs(offset.x) <= half.x && Mathf.Abs(offset.y) <= half.y;
            if (offset.sqrMagnitude < 0.01f) offset = Vector2.down;
            direction = offset.normalized;
            if (onScreen) return center + offset;

            float scale = Mathf.Min(
                half.x / Mathf.Max(0.0001f, Mathf.Abs(offset.x)),
                half.y / Mathf.Max(0.0001f, Mathf.Abs(offset.y)));
            return center + offset * scale;
        }
    }
}
