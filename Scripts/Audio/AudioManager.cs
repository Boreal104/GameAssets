using System.Collections;
using UnityEngine;

namespace Boreal
{
    /// <summary>
    /// Plays sound effects and music from anywhere: AudioManager.Play(clip).
    /// Creates itself on first use. Put one in your first scene only if you want to set mixer groups.
    /// </summary>
    [AddComponentMenu("Boreal/Audio/Audio Manager")]
    public class AudioManager : Singleton<AudioManager>
    {
        [Min(1)] public int Voices = 12;
        [Tooltip("Random pitch change, so repeated sounds do not feel robotic.")]
        [Range(0f, 0.5f)] public float PitchVariation = 0.05f;
        [Tooltip("The same clip is not started again within this many seconds.")]
        [Min(0f)] public float RepeatDelay = 0.03f;
        [Tooltip("Optional, needed for VolumeSlider.")]
        public UnityEngine.Audio.AudioMixerGroup EffectsGroup;
        public UnityEngine.Audio.AudioMixerGroup MusicGroup;

        protected override bool Persistent => true;

        AudioSource[] voices;
        AudioSource music;
        int nextVoice;
        AudioClip lastClip;
        float lastClipTime;
        Coroutine fade;

        static AudioManager Ready
        {
            get
            {
                if (Instance == null && Application.isPlaying) new GameObject("Audio Manager").AddComponent<AudioManager>();
                return Instance;
            }
        }

        protected override void Awake()
        {
            base.Awake();
            if (Instance != this) return;
            voices = new AudioSource[Voices];
            for (int i = 0; i < Voices; i++) voices[i] = CreateSource(EffectsGroup);
            music = CreateSource(MusicGroup);
            music.ignoreListenerPause = true;
        }

        AudioSource CreateSource(UnityEngine.Audio.AudioMixerGroup group)
        {
            AudioSource source = gameObject.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.outputAudioMixerGroup = group;
            return source;
        }

        /// <summary>Plays a sound effect. Does nothing when the clip is empty.</summary>
        public static void Play(AudioClip clip, float volume = 1f)
        {
            if (clip == null) return;
            AudioManager manager = Ready;
            if (manager != null) manager.PlayInternal(clip, volume);
        }

        /// <summary>UnityEvent-friendly version for buttons.</summary>
        public void PlayEffect(AudioClip clip) => Play(clip);

        void PlayInternal(AudioClip clip, float volume)
        {
            float now = Time.unscaledTime;
            if (clip == lastClip && now - lastClipTime < RepeatDelay) return;
            lastClip = clip;
            lastClipTime = now;

            AudioSource source = voices[nextVoice];
            nextVoice = (nextVoice + 1) % voices.Length;
            source.clip = clip;
            source.volume = volume;
            source.pitch = 1f + Random.Range(-PitchVariation, PitchVariation);
            source.Play();
        }

        public static bool MusicPlaying => Instance != null && Instance.music.isPlaying;

        /// <summary>Fades from the current music to the new clip. An empty clip fades to silence.</summary>
        public static void PlayMusic(AudioClip clip, float volume = 1f, float fadeTime = 1f, bool loop = true)
        {
            AudioManager manager = Ready;
            if (manager == null || (clip != null && manager.music.clip == clip && manager.music.isPlaying)) return;
            if (manager.fade != null) manager.StopCoroutine(manager.fade);
            manager.fade = manager.StartCoroutine(manager.FadeTo(clip, volume, fadeTime, loop));
        }

        public static void StopMusic(float fadeTime = 1f) => PlayMusic(null, 0f, fadeTime);

        IEnumerator FadeTo(AudioClip clip, float volume, float fadeTime, bool loop)
        {
            if (music.isPlaying && fadeTime > 0f)
            {
                float from = music.volume;
                yield return Ease.Run(fadeTime * 0.5f, EaseType.Linear, t => music.volume = from * (1f - t));
            }
            music.Stop();
            music.clip = clip;
            if (clip == null) yield break;
            music.loop = loop;
            music.volume = fadeTime > 0f ? 0f : volume;
            music.Play();
            if (fadeTime > 0f) yield return Ease.Run(fadeTime * 0.5f, EaseType.Linear, t => music.volume = volume * t);
        }
    }
}
