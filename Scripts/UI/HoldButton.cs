using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;

namespace Boreal
{
    /// <summary>
    /// On-screen button that knows when it is held, unlike the normal UI Button.
    /// It presses Jump, Fire and so on for all Boreal scripts.
    /// </summary>
    [AddComponentMenu("Boreal/UI/Hold Button")]
    public class HoldButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
    {
        public bool SendToGameInput = true;
        public GameButton Button = GameButton.Jump;
        [Tooltip("Size while pressed.")]
        [Range(0.5f, 1.5f)] public float PressedScale = 0.9f;

        public UnityEvent OnPressed = new UnityEvent();
        public UnityEvent OnReleased = new UnityEvent();

        public bool IsHeld { get; private set; }

        Vector3 normalScale;

        void Awake() => normalScale = transform.localScale;

        public void OnPointerDown(PointerEventData data) => Set(true);
        public void OnPointerUp(PointerEventData data) => Set(false);
        void OnDisable() => Set(false);

        void Set(bool held)
        {
            if (held == IsHeld) return;
            IsHeld = held;
            transform.localScale = held ? normalScale * PressedScale : normalScale;
            if (SendToGameInput) GameInput.SetVirtualButton(Button, held);
            (held ? OnPressed : OnReleased).Invoke();
        }
    }
}
