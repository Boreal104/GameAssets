using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

namespace Boreal
{
    /// <summary>
    /// Connects a UI Slider to a volume and saves it.
    /// With a mixer, expose the group's volume and type its name. Without one it changes the overall volume.
    /// </summary>
    [AddComponentMenu("Boreal/Audio/Volume Slider")]
    [RequireComponent(typeof(Slider))]
    public class VolumeSlider : MonoBehaviour
    {
        public AudioMixer Mixer;
        [Tooltip("Name of the exposed mixer parameter. Also used as the save key.")]
        public string Parameter = "MasterVolume";
        [Range(0f, 1f)] public float DefaultVolume = 0.8f;

        Slider slider;

        // Start instead of Awake: Unity ignores mixer changes made in Awake.
        void Start()
        {
            slider = GetComponent<Slider>();
            slider.minValue = 0f;
            slider.maxValue = 1f;
            slider.SetValueWithoutNotify(PlayerPrefs.GetFloat(Parameter, DefaultVolume));
            slider.onValueChanged.AddListener(Change);
            Apply(slider.value);
        }

        void OnDestroy()
        {
            if (slider != null) slider.onValueChanged.RemoveListener(Change);
        }

        void Change(float volume)
        {
            PlayerPrefs.SetFloat(Parameter, volume);
            Apply(volume);
        }

        void Apply(float volume)
        {
            if (Mixer != null) Mixer.SetFloat(Parameter, ToDecibels(volume));
            else AudioListener.volume = volume;
        }

        /// <summary>Applies a saved volume without a slider, for example when the game starts.</summary>
        public static void ApplySaved(AudioMixer mixer, string parameter, float defaultVolume = 0.8f) =>
            mixer.SetFloat(parameter, ToDecibels(PlayerPrefs.GetFloat(parameter, defaultVolume)));

        /// <summary>1 is 0 dB, 0.5 is about -6 dB and 0 is silent at -80 dB.</summary>
        public static float ToDecibels(float volume) => Mathf.Log10(Mathf.Clamp(volume, 0.0001f, 1f)) * 20f;
    }
}
