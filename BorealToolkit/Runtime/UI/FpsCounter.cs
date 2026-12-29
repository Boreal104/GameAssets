using TMPro;
using UnityEngine;

namespace Boreal
{
    /// <summary>Shows the average frame rate. Can also set the target frame rate, since phones default to 30.</summary>
    [AddComponentMenu("Boreal/UI/FPS Counter")]
    public class FpsCounter : MonoBehaviour
    {
        public TMP_Text Text;
        [Min(0.1f)] public float Interval = 0.5f;
        [Tooltip("0 leaves the setting alone.")]
        [Min(0)] public int TargetFrameRate;

        public float Fps { get; private set; }

        int frames;
        float time;

        void Awake()
        {
            if (Text == null) Text = GetComponent<TMP_Text>();
            if (TargetFrameRate > 0) Application.targetFrameRate = TargetFrameRate;
        }

        void Update()
        {
            frames++;
            time += Time.unscaledDeltaTime;
            if (time < Interval) return;
            Fps = frames / time;
            if (Text != null) Text.text = Mathf.RoundToInt(Fps) + " FPS";
            frames = 0;
            time = 0f;
        }
    }
}
