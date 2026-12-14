using System;
using System.Linq;
using System.Reflection;
using LastDawn.Audio;
using UnityEditor;
using UnityEngine;
using UnityEngine.Audio;

namespace LastDawn.EditorTools.AudioTools
{
    /// <summary>
    /// Crea el AudioMixer (Master → Music, SFX, Ambience) con volúmenes expuestos y la biblioteca de sonidos
    /// a partir de los WAV de Assets/Audio (generados por Tools/audio/generate_audio.py).
    /// </summary>
    public static class AudioBuilder
    {
        public const string MixerPath = "Assets/Audio/LastDawnMixer.mixer";
        public const string LibraryPath = "Assets/Audio/AudioCueLibrary.asset";

        /// <summary>(nombre, canal, volumen, variación de tono, bucle)</summary>
        static readonly (string name, AudioChannel channel, float volume, float pitch, bool loop)[] Cues =
        {
            ("plasma_shot", AudioChannel.Sfx, 0.7f, 0.06f, false), ("katana_slash", AudioChannel.Sfx, 0.8f, 0.08f, false),
            ("hit_flesh", AudioChannel.Sfx, 0.8f, 0.1f, false), ("plasma_impact", AudioChannel.Sfx, 0.6f, 0.1f, false),
            ("rat_bite", AudioChannel.Sfx, 0.7f, 0.12f, false), ("roach_charge", AudioChannel.Sfx, 0.7f, 0.08f, false),
            ("enemy_hurt", AudioChannel.Sfx, 0.6f, 0.12f, false), ("enemy_death", AudioChannel.Sfx, 0.8f, 0.08f, false),
            ("player_hurt", AudioChannel.Sfx, 0.8f, 0.05f, false), ("player_death", AudioChannel.Sfx, 0.9f, 0f, false),
            ("jump", AudioChannel.Sfx, 0.4f, 0.08f, false), ("land", AudioChannel.Sfx, 0.4f, 0.1f, false),
            ("footstep", AudioChannel.Sfx, 0.25f, 0.15f, false), ("interact_beep", AudioChannel.Sfx, 0.5f, 0f, false),
            ("coop_tick", AudioChannel.Sfx, 0.4f, 0f, false), ("coop_complete", AudioChannel.Sfx, 0.8f, 0f, false),
            ("door_heavy", AudioChannel.Sfx, 0.9f, 0f, false), ("elevator_clunk", AudioChannel.Sfx, 0.9f, 0.05f, false),
            ("debris_crash", AudioChannel.Sfx, 0.9f, 0.1f, false), ("platform_crack", AudioChannel.Sfx, 0.8f, 0.1f, false),
            ("steam_hiss", AudioChannel.Sfx, 0.6f, 0.1f, false), ("spark", AudioChannel.Sfx, 0.5f, 0.2f, false),
            ("terminal_text", AudioChannel.Sfx, 0.5f, 0f, false), ("capsule_open", AudioChannel.Sfx, 0.8f, 0f, false),
            ("rumble", AudioChannel.Sfx, 0.8f, 0.1f, false),
            ("ui_move", AudioChannel.UI, 0.5f, 0f, false), ("ui_confirm", AudioChannel.UI, 0.6f, 0f, false), ("ui_back", AudioChannel.UI, 0.6f, 0f, false),
            ("alarm", AudioChannel.Ambience, 0.35f, 0f, true), ("elevator_hum", AudioChannel.Ambience, 0.6f, 0f, true),
            ("music_bunker", AudioChannel.Music, 0.6f, 0f, true), ("music_collapse", AudioChannel.Music, 0.6f, 0f, true),
            ("music_reveal", AudioChannel.Music, 0.7f, 0f, true), ("music_menu", AudioChannel.Music, 0.6f, 0f, true),
            // Nivel 2 (Tools/audio/generate_audio.py --city).
            ("creak", AudioChannel.Sfx, 0.7f, 0.15f, false), ("alpha_roar", AudioChannel.Sfx, 1f, 0.05f, false),
            ("alpha_impact", AudioChannel.Sfx, 1f, 0.08f, false), ("alpha_attack", AudioChannel.Sfx, 0.9f, 0.1f, false),
            ("slime_attack", AudioChannel.Sfx, 0.6f, 0.15f, false), ("bat_screech", AudioChannel.Sfx, 0.5f, 0.15f, false),
            ("car_push", AudioChannel.Sfx, 0.6f, 0.05f, false), ("metal_ramp", AudioChannel.Sfx, 0.8f, 0.05f, false),
            ("city_wind", AudioChannel.Ambience, 0.4f, 0f, true),
            ("music_city", AudioChannel.Music, 0.55f, 0f, true), ("music_boss", AudioChannel.Music, 0.65f, 0f, true),
            ("forest_wood_ground_crack", AudioChannel.Sfx, 0.7f, 0.05f, false),
            ("forest_wind_loop", AudioChannel.Ambience, 0.35f, 0f, true),
            ("music_dead_forest_loop", AudioChannel.Music, 0.55f, 0f, true),
        };

        public class Result
        {
            public AudioMixer Mixer;
            public AudioMixerGroup Music, Sfx, Ambience;
            public AudioCueLibrary Library;
        }

        [MenuItem("Last Dawn/Audio/Construir audio")]
        public static string BuildMenu() => Build() != null ? "Audio construido" : "Error construyendo el audio";

        public static Result Build()
        {
            AssetDatabase.Refresh();
            var mixer = AssetDatabase.LoadAssetAtPath<AudioMixer>(MixerPath) ?? CreateMixer();
            var groups = mixer.FindMatchingGroups("Master");
            AudioMixerGroup G(string n) => groups.FirstOrDefault(g => g.name == n) ?? groups.First();

            var lib = AssetDatabase.LoadAssetAtPath<AudioCueLibrary>(LibraryPath);
            if (lib == null)
            {
                lib = ScriptableObject.CreateInstance<AudioCueLibrary>();
                AssetDatabase.CreateAsset(lib, LibraryPath);
            }
            lib.cues.Clear();
            foreach (var (name, channel, volume, pitch, loop) in Cues)
            {
                var folder = channel switch { AudioChannel.Music => "Music", AudioChannel.Ambience => "Ambience", _ => "SFX" };
                var clip = AssetDatabase.LoadAssetAtPath<AudioClip>($"Assets/Audio/{folder}/{name}.wav");
                if (clip == null) continue;
                lib.cues.Add(new AudioCue { name = name, clips = new[] { clip }, channel = channel, volume = volume, pitchVariance = pitch, loop = loop });
            }
            EditorUtility.SetDirty(lib);
            AssetDatabase.SaveAssets();
            return new Result { Mixer = mixer, Music = G("Music"), Sfx = G("SFX"), Ambience = G("Ambience"), Library = lib };
        }

        /// <summary>
        /// Crea el mixer con la API interna del editor (no hay API pública para crear grupos ni exponer parámetros).
        /// </summary>
        static AudioMixer CreateMixer()
        {
            var asm = typeof(Editor).Assembly;
            var controllerType = asm.GetType("UnityEditor.Audio.AudioMixerController");
            const BindingFlags all = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static;
            var controller = controllerType.GetMethod("CreateMixerControllerAtPath", all).Invoke(null, new object[] { MixerPath });
            var master = controllerType.GetProperty("masterGroup", all).GetValue(controller);
            var createGroup = controllerType.GetMethod("CreateNewGroup", all);
            var addChild = controllerType.GetMethods(all).First(m => m.Name == "AddChildToParent" && m.GetParameters().Length == 2);
            var pathType = asm.GetType("UnityEditor.Audio.AudioGroupParameterPath");
            var addExposed = controllerType.GetMethod("AddExposedParameter", all);

            void Expose(object group, string paramName)
            {
                var guid = group.GetType().GetMethod("GetGUIDForVolume", all).Invoke(group, null);
                var path = Activator.CreateInstance(pathType, group, guid);
                addExposed.Invoke(controller, new[] { path });
                // Renombrar el último parámetro expuesto.
                var so = new SerializedObject((UnityEngine.Object)controller);
                var arr = so.FindProperty("m_ExposedParameters");
                // El array se reordena al añadir: se renombra el que conserva el nombre por defecto.
                for (var i = 0; i < arr.arraySize; i++)
                {
                    var n = arr.GetArrayElementAtIndex(i).FindPropertyRelative("name");
                    if (n.stringValue.StartsWith("MyExposedParam")) { n.stringValue = paramName; break; }
                }
                so.ApplyModifiedPropertiesWithoutUndo();
            }

            Expose(master, AudioManager.MasterParam);
            foreach (var (groupName, param) in new[] { ("Music", AudioManager.MusicParam), ("SFX", AudioManager.SfxParam), ("Ambience", "AmbienceVolume") })
            {
                var g = createGroup.Invoke(controller, new object[] { groupName, false });
                addChild.Invoke(controller, new[] { g, master });
                Expose(g, param);
            }
            EditorUtility.SetDirty((UnityEngine.Object)controller);
            AssetDatabase.SaveAssets();
            AssetDatabase.ImportAsset(MixerPath);
            return AssetDatabase.LoadAssetAtPath<AudioMixer>(MixerPath);
        }

        /// <summary>Añade el AudioManager a la escena abierta.</summary>
        public static AudioManager AddManager(Transform parent)
        {
            var r = Build();
            var go = new GameObject("AudioManager");
            go.transform.SetParent(parent, false);
            var m = go.AddComponent<AudioManager>();
            m.Configure(r.Library, r.Mixer, r.Music, r.Sfx, r.Ambience);
            return m;
        }
    }
}
