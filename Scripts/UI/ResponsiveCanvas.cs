using UnityEngine;
using UnityEngine.UI;

namespace Boreal
{
    /// <summary>
    /// Keeps the whole layout visible on phones and tablets. It scales by width on narrow screens
    /// and by height on wide ones, compared with the reference resolution.
    /// </summary>
    [AddComponentMenu("Boreal/UI/Responsive Canvas")]
    [RequireComponent(typeof(CanvasScaler))]
    public class ResponsiveCanvas : MonoBehaviour
    {
        [Tooltip("The resolution you designed for.")]
        public Vector2 ReferenceResolution = new Vector2(1080f, 1920f);
        [Tooltip("Optional objects shown only on tablets or only on phones.")]
        public GameObject[] TabletOnly;
        public GameObject[] PhoneOnly;

        /// <summary>Tablets are close to 4:3. Phones are longer than 16:10.</summary>
        public static bool IsTablet =>
            Mathf.Max(Screen.width, Screen.height) / (float)Mathf.Max(1, Mathf.Min(Screen.width, Screen.height)) < 1.6f;

        CanvasScaler scaler;
        Vector2Int applied;

        void Awake() => scaler = GetComponent<CanvasScaler>();

        void OnEnable() => Apply();

        void Update()
        {
            if (applied.x != Screen.width || applied.y != Screen.height) Apply();
        }

        void Apply()
        {
            applied = new Vector2Int(Screen.width, Screen.height);
            float screenAspect = Screen.width / (float)Mathf.Max(1, Screen.height);
            float designAspect = ReferenceResolution.x / Mathf.Max(1f, ReferenceResolution.y);
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.referenceResolution = ReferenceResolution;
            scaler.matchWidthOrHeight = screenAspect > designAspect ? 1f : 0f;

            bool tablet = IsTablet;
            SetActive(TabletOnly, tablet);
            SetActive(PhoneOnly, !tablet);
        }

        static void SetActive(GameObject[] objects, bool active)
        {
            if (objects == null) return;
            foreach (GameObject target in objects)
                if (target != null) target.SetActive(active);
        }
    }
}
