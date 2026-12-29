using UnityEngine;
using UnityEngine.UI;

namespace Boreal
{
    /// <summary>
    /// Health, mana, boost or XP bar. Connect any 0..1 event to SetValue (dynamic),
    /// such as Health, Meter or PlayerExperience.
    /// </summary>
    [AddComponentMenu("Boreal/UI/Stat Bar")]
    public class StatBar : MonoBehaviour
    {
        [Tooltip("Image with Image Type set to Filled.")]
        public Image Fill;
        [Tooltip("Optional second image that follows slowly, so players see how much they lost.")]
        public Image Trail;
        [Min(0.1f)] public float FillSpeed = 12f;
        [Min(0.1f)] public float TrailSpeed = 3f;
        public bool UseColors;
        public Gradient Colors = new Gradient();
        [Tooltip("Hide while full. Good for bars above enemies. Needs a CanvasGroup.")]
        public CanvasGroup HideWhenFull;

        public float Value { get; private set; } = 1f;

        float shown = 1f, trail = 1f;

        public void SetValue(float value) => Value = Mathf.Clamp01(value);

        void OnEnable()
        {
            shown = trail = Value;
            Draw();
        }

        void Update()
        {
            shown = Mathf.Lerp(shown, Value, BorealExtensions.Damp(FillSpeed, Time.unscaledDeltaTime));
            trail = shown > trail ? shown : Mathf.Lerp(trail, shown, BorealExtensions.Damp(TrailSpeed, Time.unscaledDeltaTime));
            if (Mathf.Abs(shown - Value) < 0.001f) shown = Value;
            Draw();
        }

        void Draw()
        {
            if (Fill != null)
            {
                Fill.fillAmount = shown;
                if (UseColors) Fill.color = Colors.Evaluate(shown);
            }
            if (Trail != null) Trail.fillAmount = trail;
            if (HideWhenFull != null) HideWhenFull.alpha = shown >= 0.999f ? 0f : 1f;
        }
    }
}
