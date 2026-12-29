using UnityEngine;
using UnityEngine.EventSystems;

namespace Boreal
{
    /// <summary>
    /// On-screen stick for phones. Every Boreal movement script reads it automatically.
    /// Put it on an Image (the touch area) and assign a background and a handle.
    /// </summary>
    [AddComponentMenu("Boreal/UI/Virtual Joystick")]
    public class VirtualJoystick : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
    {
        public enum Target { Move, Look }

        public Target Controls = Target.Move;
        public RectTransform Background;
        [Tooltip("Child of the background, anchored to its center.")]
        public RectTransform Handle;
        [Tooltip("The stick jumps to where the finger lands.")]
        public bool Floating;
        [Range(0f, 0.9f)] public float DeadZone = 0.1f;

        public Vector2 Value { get; private set; }

        int pointerId = int.MinValue;
        Vector3 homePosition;

        void Awake()
        {
            if (Background == null) Background = (RectTransform)transform;
            homePosition = Background.localPosition;
        }

        void OnDisable() => Release();

        public void OnPointerDown(PointerEventData data)
        {
            if (pointerId != int.MinValue) return; // a second finger must not steal the stick
            pointerId = data.pointerId;
            if (Floating && Background != transform && RectTransformUtility.ScreenPointToWorldPointInRectangle(
                    (RectTransform)Background.parent, data.position, data.pressEventCamera, out Vector3 world))
                Background.position = world;
            OnDrag(data);
        }

        public void OnDrag(PointerEventData data)
        {
            if (data.pointerId != pointerId) return;
            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
                    Background, data.position, data.pressEventCamera, out Vector2 local)) return;
            Vector2 offset = local - Background.rect.center;
            float radius = Mathf.Max(1f, Background.rect.width * 0.5f);
            Vector2 raw = Vector2.ClampMagnitude(offset / radius, 1f);
            // Start from 0 at the edge of the dead zone instead of jumping.
            float strength = Mathf.InverseLerp(DeadZone, 1f, raw.magnitude);
            if (Handle != null) Handle.anchoredPosition = raw * radius;
            Send(raw.normalized * strength);
        }

        public void OnPointerUp(PointerEventData data)
        {
            if (data.pointerId == pointerId) Release();
        }

        void Release()
        {
            pointerId = int.MinValue;
            if (Handle != null) Handle.anchoredPosition = Vector2.zero;
            if (Floating && Background != null && Background != transform) Background.localPosition = homePosition;
            Send(Vector2.zero);
        }

        void Send(Vector2 value)
        {
            Value = value;
            if (Controls == Target.Move) GameInput.VirtualMove = value;
            else GameInput.VirtualLook = value;
        }
    }
}
