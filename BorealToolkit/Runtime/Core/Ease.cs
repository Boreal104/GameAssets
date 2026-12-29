using System;
using System.Collections;
using UnityEngine;

namespace Boreal
{
    public enum EaseType { Linear, InQuad, OutQuad, InOutQuad, OutCubic, InBack, OutBack }

    /// <summary>
    /// Small easing and tween helper, so UI scripts do not need LeanTween or DOTween.
    /// StartCoroutine(Ease.Run(0.3f, EaseType.OutBack, t => panel.localScale = Vector3.one * t));
    /// </summary>
    public static class Ease
    {
        public static float Evaluate(EaseType type, float t)
        {
            t = Mathf.Clamp01(t);
            const float back = 1.70158f;
            switch (type)
            {
                case EaseType.InQuad: return t * t;
                case EaseType.OutQuad: return 1f - (1f - t) * (1f - t);
                case EaseType.InOutQuad: return t < 0.5f ? 2f * t * t : 1f - 2f * (1f - t) * (1f - t);
                case EaseType.OutCubic: return 1f - (1f - t) * (1f - t) * (1f - t);
                case EaseType.InBack: return t * t * ((back + 1f) * t - back);
                case EaseType.OutBack:
                    float u = t - 1f;
                    return 1f + u * u * ((back + 1f) * u + back);
                default: return t;
            }
        }

        /// <summary>Calls apply with eased values and always finishes on exactly 1.</summary>
        public static IEnumerator Run(float duration, EaseType type, Action<float> apply, Action onComplete = null, bool unscaled = true)
        {
            for (float time = 0f; time < duration; time += unscaled ? Time.unscaledDeltaTime : Time.deltaTime)
            {
                apply(Evaluate(type, time / duration));
                yield return null;
            }
            apply(1f);
            onComplete?.Invoke();
        }
    }
}
