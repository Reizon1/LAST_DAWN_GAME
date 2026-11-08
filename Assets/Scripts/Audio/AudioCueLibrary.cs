using System;
using System.Collections.Generic;
using UnityEngine;

namespace LastDawn.Audio
{
    public enum AudioChannel
    {
        Sfx = 0,
        Ambience = 1,
        Music = 2,
        UI = 3
    }

    [Serializable]
    public class AudioCue
    {
        public string name;
        public AudioClip[] clips;
        public AudioChannel channel;
        [Range(0f, 1f)] public float volume = 1f;
        [Tooltip("Variación aleatoria del tono (± fracción).")]
        [Range(0f, 0.5f)] public float pitchVariance = 0.05f;
        public bool loop;
    }

    /// <summary>Biblioteca de sonidos por nombre. Se rellena con Last Dawn/Audio/Construir audio.</summary>
    [CreateAssetMenu(menuName = "Last Dawn/Audio/Cue Library", fileName = "AudioCueLibrary")]
    public class AudioCueLibrary : ScriptableObject
    {
        public List<AudioCue> cues = new List<AudioCue>();

        Dictionary<string, AudioCue> _byName;

        public AudioCue Get(string cueName)
        {
            if (_byName == null || _byName.Count != cues.Count)
            {
                _byName = new Dictionary<string, AudioCue>();
                foreach (var c in cues) _byName[c.name] = c;
            }
            return _byName.TryGetValue(cueName, out var cue) ? cue : null;
        }
    }
}
