using UnityEngine;

namespace Boreal
{
    /// <summary>
    /// Keeps UI away from notches and rounded corners. Put it on a full-screen panel
    /// directly under the Canvas and place your UI inside.
    /// </summary>
    [AddComponentMenu("Boreal/UI/Safe Area")]
    [RequireComponent(typeof(RectTransform))]
    public class SafeArea : MonoBehaviour
    {
        Rect applied;
        Vector2Int appliedScreen;

        void OnEnable() => Apply();

        void Update()
        {
            if (applied != Screen.safeArea || appliedScreen.x != Screen.width || appliedScreen.y != Screen.height) Apply();
        }

        void Apply()
        {
            if (Screen.width <= 0 || Screen.height <= 0) return;
            applied = Screen.safeArea;
            appliedScreen = new Vector2Int(Screen.width, Screen.height);
            var size = new Vector2(Screen.width, Screen.height);
            var rect = (RectTransform)transform;
            rect.anchorMin = applied.position / size;
            rect.anchorMax = (applied.position + applied.size) / size;
            rect.offsetMin = rect.offsetMax = Vector2.zero;
        }
    }
}
