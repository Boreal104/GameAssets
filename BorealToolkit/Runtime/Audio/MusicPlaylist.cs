using System.Collections.Generic;
using UnityEngine;

namespace Boreal
{
    /// <summary>Plays songs one after another. Shuffle plays every song once before any repeats.</summary>
    [AddComponentMenu("Boreal/Audio/Music Playlist")]
    [RequireComponent(typeof(AudioSource))]
    public class MusicPlaylist : MonoBehaviour
    {
        public AudioClip[] Songs;
        public bool Shuffle = true;
        public bool PlayOnStart = true;

        public AudioClip Current => source.clip;

        AudioSource source;
        readonly List<AudioClip> queue = new List<AudioClip>();
        bool playing;

        void Awake()
        {
            source = GetComponent<AudioSource>();
            source.loop = false;
        }

        void Start()
        {
            if (PlayOnStart) Next();
        }

        void Update()
        {
            // Sounds also stop when the app loses focus or the listener is paused. That is not the end of the song.
            if (!playing || AudioListener.pause || !Application.isFocused || source.isPlaying) return;
            Next();
        }

        public void Next()
        {
            if (queue.Count == 0) Refill();
            if (queue.Count == 0) return;
            source.clip = queue[0];
            queue.RemoveAt(0);
            source.Play();
            playing = true;
        }

        public void Pause()
        {
            playing = false;
            source.Pause();
        }

        public void Resume()
        {
            playing = true;
            source.UnPause();
        }

        void Refill()
        {
            if (Songs == null) return;
            foreach (AudioClip song in Songs)
                if (song != null) queue.Add(song);
            if (!Shuffle) return;
            queue.Shuffle();
            if (queue.Count > 1 && queue[0] == source.clip) // no song twice in a row
                (queue[0], queue[queue.Count - 1]) = (queue[queue.Count - 1], queue[0]);
        }
    }
}
