using System.Collections;
using System.Collections.Generic;
using LastDawn.Core;
using UnityEngine;
using UnityEngine.Audio;

namespace LastDawn.Audio
{
    /// <summary>
    /// Reproductor central: pool de fuentes para efectos (con panorama según la posición en pantalla),
    /// bucles de ambiente y música con fundido. Todo pasa por el AudioMixer (grupos Music, SFX y Ambience).
    /// </summary>
    public class AudioManager : MonoBehaviour
    {
        public const string MasterParam = "MasterVolume";
        public const string MusicParam = "MusicVolume";
        public const string SfxParam = "SFXVolume";

        [SerializeField] AudioCueLibrary library;
        [SerializeField] AudioMixer mixer;
        [SerializeField] AudioMixerGroup musicGroup;
        [SerializeField] AudioMixerGroup sfxGroup;
        [SerializeField] AudioMixerGroup ambienceGroup;
        [SerializeField, Min(1)] int poolSize = 16;
        [SerializeField, Min(0f)] float musicFade = 1.5f;
        [Tooltip("Los efectos situados más lejos de la cámara (en x) no suenan (u).")]
        [SerializeField, Min(1f)] float audibleDistance = 14f;

        readonly List<AudioSource> _pool = new List<AudioSource>();
        readonly Dictionary<string, AudioSource> _loops = new Dictionary<string, AudioSource>();
        AudioSource _musicA, _musicB;
        int _next;

        public static AudioManager Instance { get; private set; }
        public string CurrentMusic { get; private set; }
        public int PlayedCount { get; private set; }
        public string LastPlayed { get; private set; }
        /// <summary>Últimos sonidos reproducidos (pruebas y depuración).</summary>
        public readonly System.Collections.Generic.List<string> Recent = new System.Collections.Generic.List<string>();
        public AudioCueLibrary Library => library;

        public void Configure(AudioCueLibrary cueLibrary, AudioMixer audioMixer, AudioMixerGroup music, AudioMixerGroup sfx, AudioMixerGroup ambience)
        {
            library = cueLibrary;
            mixer = audioMixer;
            musicGroup = music;
            sfxGroup = sfx;
            ambienceGroup = ambience;
        }

        void Awake()
        {
            Instance = this;
            for (var i = 0; i < poolSize; i++) _pool.Add(NewSource("Sfx_" + i, sfxGroup));
            _musicA = NewSource("MusicA", musicGroup);
            _musicB = NewSource("MusicB", musicGroup);
            _musicA.loop = _musicB.loop = true;
            GameSettings.Changed += ApplyVolumes;
        }

        void Start() => ApplyVolumes(GameSettings.Current);

        void OnDestroy()
        {
            GameSettings.Changed -= ApplyVolumes;
            if (Instance == this) Instance = null;
        }

        AudioSource NewSource(string sourceName, AudioMixerGroup group)
        {
            var go = new GameObject(sourceName);
            go.transform.SetParent(transform, false);
            var s = go.AddComponent<AudioSource>();
            s.playOnAwake = false;
            s.spatialBlend = 0f;
            s.outputAudioMixerGroup = group;
            return s;
        }

        public static float ToDecibels(float linear) => linear <= 0.0001f ? -80f : Mathf.Log10(linear) * 20f;

        public void ApplyVolumes(GameSettings s)
        {
            if (mixer == null || s == null) return;
            mixer.SetFloat(MasterParam, ToDecibels(s.masterVolume));
            mixer.SetFloat(MusicParam, ToDecibels(s.musicVolume));
            mixer.SetFloat(SfxParam, ToDecibels(s.sfxVolume));
        }

        AudioMixerGroup GroupFor(AudioChannel c) => c switch
        {
            AudioChannel.Music => musicGroup,
            AudioChannel.Ambience => ambienceGroup,
            _ => sfxGroup
        };

        /// <summary>Reproduce un efecto. Con posición, se panoramiza según dónde esté en pantalla.</summary>
        public static void Play(string cueName, Vector3? position = null, float volumeScale = 1f)
        {
            if (Instance != null) Instance.PlayInternal(cueName, position, volumeScale);
        }

        void PlayInternal(string cueName, Vector3? position, float volumeScale)
        {
            var cue = library != null ? library.Get(cueName) : null;
            if (cue == null || cue.clips == null || cue.clips.Length == 0) return;
            var cam = Camera.main;
            if (position != null && cam != null && Mathf.Abs(position.Value.x - cam.transform.position.x) > audibleDistance) return;
            var src = _pool[_next];
            _next = (_next + 1) % _pool.Count;
            src.clip = cue.clips[Random.Range(0, cue.clips.Length)];
            src.outputAudioMixerGroup = GroupFor(cue.channel);
            src.volume = cue.volume * volumeScale;
            src.pitch = 1f + Random.Range(-cue.pitchVariance, cue.pitchVariance);
            src.panStereo = Pan(position);
            src.loop = false;
            src.Play();
            PlayedCount++;
            LastPlayed = cueName;
            Recent.Add(cueName);
            if (Recent.Count > 16) Recent.RemoveAt(0);
        }

        static float Pan(Vector3? position)
        {
            var cam = Camera.main;
            if (position == null || cam == null) return 0f;
            var half = cam.orthographicSize * cam.aspect;
            return Mathf.Clamp((position.Value.x - cam.transform.position.x) / half, -1f, 1f) * 0.6f;
        }

        /// <summary>Bucle de ambiente con clave (alarma, zumbido del ascensor).</summary>
        public static void StartLoop(string key, string cueName, float volumeScale = 1f)
        {
            if (Instance == null) return;
            var m = Instance;
            if (m._loops.ContainsKey(key)) return;
            var cue = m.library != null ? m.library.Get(cueName) : null;
            if (cue == null || cue.clips.Length == 0) return;
            var src = m.NewSource("Loop_" + key, m.GroupFor(cue.channel));
            src.clip = cue.clips[0];
            src.loop = true;
            src.volume = cue.volume * volumeScale;
            src.Play();
            m._loops[key] = src;
        }

        public static void StopLoop(string key)
        {
            if (Instance == null || !Instance._loops.TryGetValue(key, out var src)) return;
            Instance._loops.Remove(key);
            Destroy(src.gameObject);
        }

        public static bool IsLooping(string key) => Instance != null && Instance._loops.ContainsKey(key);

        /// <summary>Cambia la música con fundido cruzado.</summary>
        public static void PlayMusic(string cueName)
        {
            if (Instance == null || Instance.CurrentMusic == cueName) return;
            var cue = Instance.library != null ? Instance.library.Get(cueName) : null;
            if (cue == null || cue.clips.Length == 0) return;
            Instance.CurrentMusic = cueName;
            Instance.StopAllCoroutines();
            Instance.StartCoroutine(Instance.Crossfade(cue));
        }

        IEnumerator Crossfade(AudioCue cue)
        {
            var from = _musicA.isPlaying ? _musicA : _musicB;
            var to = from == _musicA ? _musicB : _musicA;
            to.clip = cue.clips[0];
            to.volume = 0f;
            to.Play();
            var startVol = from.volume;
            for (var t = 0f; t < musicFade; t += Time.unscaledDeltaTime)
            {
                var k = t / musicFade;
                to.volume = cue.volume * k;
                from.volume = startVol * (1f - k);
                yield return null;
            }
            to.volume = cue.volume;
            from.Stop();
        }
    }
}
