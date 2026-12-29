using UnityEngine;
using UnityEngine.Events;

namespace Boreal
{
    /// <summary>
    /// Fires an event on every beat of an AudioSource. For rhythm games and visuals that react to music.
    /// It compares the energy of a frequency band with its recent average.
    /// </summary>
    [AddComponentMenu("Boreal/Audio/Beat Detector")]
    public class BeatDetector : MonoBehaviour
    {
        const int SampleCount = 1024;
        const int HistorySize = 43;

        [Tooltip("Uses the AudioSource on this object when empty.")]
        public AudioSource Source;
        [Tooltip("Hz. 20 to 150 catches kick drums. 2000 to 8000 catches hi-hats.")]
        public Vector2 FrequencyRange = new Vector2(20f, 150f);
        [Tooltip("A beat must be this many times louder than the recent average.")]
        [Range(1.01f, 4f)] public float Sensitivity = 1.4f;
        [Tooltip("Shortest time between beats. 0.2 allows up to 300 BPM.")]
        [Min(0.01f)] public float MinInterval = 0.2f;
        [Min(0f)] public float MinEnergy = 0.0001f;

        public UnityEvent OnBeat = new UnityEvent();

        public float Energy { get; private set; }

        readonly float[] spectrum = new float[SampleCount];
        readonly float[] history = new float[HistorySize];
        int filled, next;
        float lastBeatTime = -99f;

        void Awake()
        {
            if (Source == null) Source = GetComponent<AudioSource>();
        }

        void Update()
        {
            if (Source == null || !Source.isPlaying) return;
            Source.GetSpectrumData(spectrum, 0, FFTWindow.BlackmanHarris);

            // The spectrum covers 0 Hz to half the output sample rate.
            float hzPerBin = AudioSettings.outputSampleRate * 0.5f / SampleCount;
            int from = Mathf.Clamp(Mathf.FloorToInt(FrequencyRange.x / hzPerBin), 0, SampleCount - 1);
            int to = Mathf.Clamp(Mathf.CeilToInt(FrequencyRange.y / hzPerBin), from, SampleCount - 1);
            float energy = 0f;
            for (int i = from; i <= to; i++) energy += spectrum[i] * spectrum[i];
            Energy = energy;

            float average = 0f;
            for (int i = 0; i < filled; i++) average += history[i];
            if (filled > 0) average /= filled;

            bool beat = filled == HistorySize && energy > MinEnergy && energy > average * Sensitivity
                && Time.unscaledTime - lastBeatTime >= MinInterval;

            history[next] = energy;
            next = (next + 1) % HistorySize;
            filled = Mathf.Min(filled + 1, HistorySize);

            if (!beat) return;
            lastBeatTime = Time.unscaledTime;
            OnBeat.Invoke();
        }
    }
}
