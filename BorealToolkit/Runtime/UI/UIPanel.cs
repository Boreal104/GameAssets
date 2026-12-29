using System.Collections;
using UnityEngine;
using UnityEngine.Events;

namespace Boreal
{
    /// <summary>
    /// Opens and closes a panel with fade, scale or slide. Works while the game is paused.
    /// Put it on the panel and connect buttons to Open, Close or Toggle.
    /// </summary>
    [AddComponentMenu("Boreal/UI/UI Panel")]
    [RequireComponent(typeof(RectTransform), typeof(CanvasGroup))]
    public class UIPanel : MonoBehaviour
    {
        public bool StartOpen;
        [Min(0f)] public float Duration = 0.25f;
        public bool Fade = true;
        [Tooltip("Size when closed. 1 turns scaling off.")]
        [Min(0f)] public float ClosedScale = 0.8f;
        [Tooltip("Where it slides in from, in pixels. Example: 0, -800 comes from below.")]
        public Vector2 SlideFrom;
        public EaseType OpenEase = EaseType.OutBack;
        public EaseType CloseEase = EaseType.InQuad;

        public UnityEvent OnOpened = new UnityEvent();
        public UnityEvent OnClosed = new UnityEvent();

        public bool IsOpen { get; private set; }

        RectTransform rect;
        CanvasGroup group;
        Vector2 openPosition;
        Vector3 openScale;
        float amount;
        bool ready;

        void Awake()
        {
            Prepare();
            if (IsOpen) return; // Open was called before the panel was ever active
            IsOpen = StartOpen;
            Apply(StartOpen ? 1f : 0f);
            group.interactable = group.blocksRaycasts = StartOpen;
        }

        void Prepare()
        {
            if (ready) return;
            ready = true;
            rect = (RectTransform)transform;
            group = GetComponent<CanvasGroup>();
            openPosition = rect.anchoredPosition;
            openScale = rect.localScale;
        }

        void OnDisable()
        {
            // A disabled object stops its animation, so jump to the end.
            if (ready) Apply(IsOpen ? 1f : 0f);
        }

        public void Open() => Set(true);
        public void Close() => Set(false);
        public void Toggle() => Set(!IsOpen);

        void Set(bool open)
        {
            Prepare();
            if (open == IsOpen) return;
            IsOpen = open;
            group.interactable = group.blocksRaycasts = open;
            if (open) gameObject.SetActive(true);
            StopAllCoroutines();
            if (isActiveAndEnabled) StartCoroutine(Animate(open));
            else Apply(open ? 1f : 0f);
        }

        IEnumerator Animate(bool open)
        {
            float from = amount;
            float to = open ? 1f : 0f;
            yield return Ease.Run(Duration, open ? OpenEase : CloseEase, t => Apply(Mathf.LerpUnclamped(from, to, t)));
            (open ? OnOpened : OnClosed).Invoke();
        }

        void Apply(float value)
        {
            amount = value;
            if (Fade) group.alpha = Mathf.Clamp01(value);
            else group.alpha = value > 0f ? 1f : 0f;
            rect.localScale = openScale * Mathf.LerpUnclamped(ClosedScale, 1f, value);
            rect.anchoredPosition = openPosition + SlideFrom * (1f - value);
        }
    }
}
