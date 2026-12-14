using System.Collections.Generic;
using System.IO;
using System.Linq;
using LastDawn.Animation;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

namespace LastDawn.EditorTools.Level2
{
    /// <summary>
    /// Arte del Nivel 2 (Assets/Art/Nivel2_Ciudad), preparado por Tools/art/prepare_city_art.py desde Docs/NIVEL2.
    ///
    /// Escala: el arte del escenario es de alta resolución y cada hoja tiene su propio tamaño de píxel, así que el PPU va
    /// por hoja para que las piezas midan lo correcto frente a Alex y Eva (40 px = 1,75 u):
    ///   S2_PG / S3_PG a 64 PPU (el sedán de 257 px mide 4 u), S1_PG a 80 PPU (barrera de 82 px = 1 u de alto),
    ///   S1_FG a 96 PPU (sedán de 385 px = 4 u). Algunas piezas tienen su propio PPU (<see cref="PieceOverrides"/>).
    /// Enemigos: Slime y Bat con el mismo tamaño de píxel que los protagonistas (22,857 PPU). Alfa (carpeta Mimic) al
    /// doble (11,43 PPU): con su tamaño original (~44 px) mediría lo mismo que un protagonista y el diseño pide una criatura
    /// de gran tamaño e intimidante.
    /// </summary>
    public static class CityArt
    {
        public const string Root = "Assets/Art/Nivel2_Ciudad/";
        public const string Pieces = Root + "Piezas/";
        public const string Layers = Root + "Capas/";
        public const string Enemies = Root + "Enemigos/";

        public const float CharacterPPU = 160f / 7f;     // 22,857: mismo tamaño de píxel que Alex y Eva
        public const float AlphaPPU = CharacterPPU / 2f; // Alfa al doble

        static readonly Dictionary<string, float> SheetPPU = new Dictionary<string, float>
        {
            { "S1_PG", 80f }, { "S1_FG", 96f }, { "S2_PG", 64f }, { "S3_PG", 64f },
        };

        /// <summary>Piezas con escala propia (en la hoja original están dibujadas pequeñas para lo que representan).</summary>
        static readonly Dictionary<string, float> PieceOverrides = new Dictionary<string, float>
        {
            { "S1_FG_03", 64f },  // autobús: 9,9 × 2,8 u
            { "S1_FG_16", 64f }, { "S1_FG_17", 64f }, { "S1_FG_18", 64f }, { "S1_FG_19", 64f }, // farolas y postes: ~3,7 u
            { "S1_FG_20", 64f }, { "S1_FG_21", 64f }, { "S1_FG_22", 64f },                      // semáforos y pórtico
            { "S1_FG_23", 64f }, { "S1_FG_24", 64f },                                            // árboles secos
        };

        /// <summary>Capas de fondo: (archivo, PPU). El Far Background cubre la vista (743 px ≈ 12 u).</summary>
        static readonly Dictionary<string, float> LayerPPU = new Dictionary<string, float>
        {
            { "BG_Ciudad_Atardecer", 62f }, { "BG_Ciudad_Atardecer_SinHumo", 62f },
            { "MG_Siluetas_S1", 62f }, { "MG_Calles_S2", 70f },
            { "BG_Edificio_Derrumbado", 52f },
        };

        /// <summary>Enemigos: tamaño del fotograma cuadrado (px) y línea de los pies (px desde arriba; 0 = centrado).</summary>
        public static readonly Dictionary<string, (int frame, int feet, float ppu)> EnemySheets = new Dictionary<string, (int, int, float)>
        {
            { "Slime", (156, 87, CharacterPPU) },
            { "Bat", (87, 0, CharacterPPU) },
            { "Mimic", (146, 83, AlphaPPU) },
        };

        // ------------------------------------------------------------------------------------------------ importación

        public static float PpuFor(string path)
        {
            var name = Path.GetFileNameWithoutExtension(path);
            if (path.StartsWith(Enemies))
            {
                foreach (var kv in EnemySheets)
                    if (path.Contains("/" + kv.Key + "/")) return kv.Value.ppu;
                return CharacterPPU;
            }
            if (path.StartsWith(Layers)) return LayerPPU.TryGetValue(name, out var l) ? l : 64f;
            if (PieceOverrides.TryGetValue(name, out var o)) return o;
            var sheet = name.Length >= 5 ? name.Substring(0, 5) : name;
            return SheetPPU.TryGetValue(sheet, out var p) ? p : 64f;
        }

        public static void ApplyImportSettings(TextureImporter importer, string path)
        {
            importer.textureType = TextureImporterType.Sprite;
            var enemy = path.StartsWith(Enemies);
            importer.spriteImportMode = enemy ? SpriteImportMode.Multiple : SpriteImportMode.Single;
            importer.spritePixelsPerUnit = PpuFor(path);
            importer.filterMode = FilterMode.Point;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.mipmapEnabled = false;
            importer.alphaIsTransparency = true;
            importer.maxTextureSize = 4096;
            // El fondo lejano y las siluetas se repiten en horizontal.
            importer.wrapMode = path.StartsWith(Layers) ? TextureWrapMode.Repeat : TextureWrapMode.Clamp;
            var settings = new TextureImporterSettings();
            importer.ReadTextureSettings(settings);
            settings.spriteMeshType = SpriteMeshType.FullRect;
            settings.spriteExtrude = 0;
            // Piezas: pivote abajo-centro (se colocan por su base). Capas: centro.
            settings.spriteAlignment = (int)(path.StartsWith(Pieces) ? SpriteAlignment.BottomCenter : SpriteAlignment.Center);
            importer.SetTextureSettings(settings);
        }

        /// <summary>Reaplica los ajustes a todo el arte del Nivel 2 y corta las hojas de los enemigos.</summary>
        [MenuItem("Last Dawn/Nivel 2/Reimportar arte")]
        public static string Reimport()
        {
            var guids = AssetDatabase.FindAssets("t:Texture2D", new[] { Root.TrimEnd('/') });
            foreach (var g in guids)
            {
                var path = AssetDatabase.GUIDToAssetPath(g);
                var importer = (TextureImporter)AssetImporter.GetAtPath(path);
                ApplyImportSettings(importer, path);
                importer.SaveAndReimport();
            }
            var sliced = SliceEnemies();
            return $"Arte del Nivel 2 reimportado: {guids.Length} texturas, {sliced} hojas de enemigos cortadas";
        }

        public static Sprite Piece(string name)
        {
            var sheet = name.Substring(0, 5);
            var s = AssetDatabase.LoadAssetAtPath<Sprite>($"{Pieces}{sheet}/{name}.png");
            if (s == null) Debug.LogWarning($"[CityArt] Falta la pieza {name}");
            return s;
        }

        public static Sprite Layer(string name) => AssetDatabase.LoadAssetAtPath<Sprite>($"{Layers}{name}.png");

        // ------------------------------------------------------------------------------------------- enemigos y clips

        /// <summary>Corta cada tira de animación en fotogramas cuadrados con el pivote en los pies (o centrado si vuela).</summary>
        public static int SliceEnemies()
        {
            var count = 0;
            foreach (var kv in EnemySheets)
            {
                var folder = Enemies + kv.Key;
                if (!AssetDatabase.IsValidFolder(folder)) continue;
                foreach (var g in AssetDatabase.FindAssets("t:Texture2D", new[] { folder }))
                {
                    var path = AssetDatabase.GUIDToAssetPath(g);
                    var tex = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
                    var (frame, feet, _) = kv.Value;
                    var n = Mathf.Max(1, tex.width / frame);
                    var pivotY = feet <= 0 ? 0.5f : (frame - feet) / (float)frame;
                    var importer = (TextureImporter)AssetImporter.GetAtPath(path);
                    ApplyImportSettings(importer, path);
                    var baseName = Path.GetFileNameWithoutExtension(path);
#pragma warning disable 618 // spritesheet: API clásica, suficiente para una rejilla regular
                    importer.spritesheet = Enumerable.Range(0, n).Select(i => new SpriteMetaData
                    {
                        name = $"{baseName}_{i}",
                        rect = new Rect(i * frame, 0, frame, frame),
                        alignment = (int)SpriteAlignment.Custom,
                        pivot = new Vector2(0.5f, pivotY),
                    }).ToArray();
#pragma warning restore 618
                    importer.SaveAndReimport();
                    count++;
                }
            }
            return count;
        }

        public static Sprite[] Frames(string enemy, string file) =>
            AssetDatabase.LoadAllAssetsAtPath($"{Enemies}{enemy}/{file}.png").OfType<Sprite>()
                .OrderBy(s => int.Parse(s.name.Substring(s.name.LastIndexOf('_') + 1))).ToArray();

        public static Sprite FirstFrame(string enemy, string file) => Frames(enemy, file).FirstOrDefault();

        static AnimationClip MakeClip(string enemy, string file, string clipName, float fps, bool loop)
        {
            var dir = $"{Enemies}{enemy}/Animaciones";
            ProjectSetup.EnsureFolder(dir);
            var path = $"{dir}/{clipName}.anim";
            var clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(path);
            if (clip == null)
            {
                clip = new AnimationClip();
                AssetDatabase.CreateAsset(clip, path);
            }
            clip.frameRate = fps;
            var frames = Frames(enemy, file);
            var binding = EditorCurveBinding.PPtrCurve("", typeof(SpriteRenderer), "m_Sprite");
            var keys = new ObjectReferenceKeyframe[frames.Length + (frames.Length > 1 ? 1 : 0)];
            for (var i = 0; i < frames.Length; i++) keys[i] = new ObjectReferenceKeyframe { time = i / fps, value = frames[i] };
            // Último fotograma repetido al final para que dure lo mismo que los demás.
            if (frames.Length > 1) keys[frames.Length] = new ObjectReferenceKeyframe { time = frames.Length / fps, value = frames[frames.Length - 1] };
            AnimationUtility.SetObjectReferenceCurve(clip, binding, keys);
            var settings = AnimationUtility.GetAnimationClipSettings(clip);
            settings.loopTime = loop;
            AnimationUtility.SetAnimationClipSettings(clip, settings);
            EditorUtility.SetDirty(clip);
            return clip;
        }

        static AnimatorController NewController(string enemy)
        {
            var path = $"{Enemies}{enemy}/{enemy}.controller";
            if (File.Exists(path)) AssetDatabase.DeleteAsset(path);
            return AnimatorController.CreateAnimatorControllerAtPath(path);
        }

        public static string ControllerPath(string enemy) => $"{Enemies}{enemy}/{enemy}.controller";

        /// <summary>Clips y Animator Controllers de Slime, Bat y Alfa.</summary>
        [MenuItem("Last Dawn/Nivel 2/Construir animaciones de enemigos")]
        public static string BuildAnimators()
        {
            SliceEnemies();
            BuildSlime();
            BuildBat();
            BuildAlpha();
            AssetDatabase.SaveAssets();
            return "Animators del Nivel 2: Slime, Bat y Alfa";
        }

        /// <summary>
        /// Slime: mismos parámetros que la rata y la cucaracha (EnemyAnimatorDriver): Speed, Attack, Hurt, Dead.
        /// El ataque (19 fotogramas a 18 fps) da el salto hacia delante en el fotograma 9 (0,5 s = attackWindup).
        /// </summary>
        static void BuildSlime()
        {
            var c = NewController("Slime");
            c.AddParameter(AnimParams.Speed, AnimatorControllerParameterType.Float);
            c.AddParameter(AnimParams.Attack, AnimatorControllerParameterType.Trigger);
            c.AddParameter(AnimParams.Hurt, AnimatorControllerParameterType.Trigger);
            c.AddParameter(AnimParams.Dead, AnimatorControllerParameterType.Bool);
            var sm = c.layers[0].stateMachine;
            var idle = State(sm, "idle", MakeClip("Slime", "idle", "slime_idle", 10f, true));
            var walk = State(sm, "walk", MakeClip("Slime", "walk", "slime_walk", 9f, true));
            var attack = State(sm, "attack", MakeClip("Slime", "attack", "slime_attack", 18f, false));
            var hurt = State(sm, "hurt", MakeClip("Slime", "hurt", "slime_hurt", 12f, false));
            var death = State(sm, "death", MakeClip("Slime", "death", "slime_death", 14f, false));
            sm.defaultState = idle;
            Cond(Tr(idle, walk), AnimatorConditionMode.Greater, 0.1f, AnimParams.Speed);
            Cond(Tr(walk, idle), AnimatorConditionMode.Less, 0.1f, AnimParams.Speed);
            Exit(attack, idle);
            Exit(hurt, idle);
            AnyTo(sm, attack, AnimParams.Attack);
            AnyTo(sm, hurt, AnimParams.Hurt);
            var die = sm.AddAnyStateTransition(death);
            die.duration = 0f;
            die.canTransitionToSelf = false;
            die.AddCondition(AnimatorConditionMode.If, 0, AnimParams.Dead);
        }

        /// <summary>Bat: lo controla BatBrain con Animator.Play (estados con los nombres de los archivos).</summary>
        static void BuildBat()
        {
            var c = NewController("Bat");
            var sm = c.layers[0].stateMachine;
            // «fall»: colgado boca abajo en una estructura elevada. «fly-to-fall»: pasar de volar a colgado (al revés = despertar).
            var hang = State(sm, "fall", MakeClip("Bat", "fall", "bat_fall", 6f, true));
            State(sm, "fly-to-fall", MakeClip("Bat", "fly-to-fall", "bat_fly-to-fall", 10f, false));
            var wake = State(sm, "wake", AssetDatabase.LoadAssetAtPath<AnimationClip>($"{Enemies}Bat/Animaciones/bat_fly-to-fall.anim"));
            wake.speed = -1f; // la transición de volar a colgarse, reproducida al revés
            State(sm, "fly", MakeClip("Bat", "fly", "bat_fly", 14f, true));
            State(sm, "attack", MakeClip("Bat", "attack", "bat_attack", 16f, false));
            State(sm, "hurt", MakeClip("Bat", "hurt", "bat_hurt", 12f, false));
            State(sm, "death", MakeClip("Bat", "death", "bat_death", 8f, false));
            sm.defaultState = hang;
        }

        /// <summary>Alfa: los diez estados conservan los nombres originales del documento (ATACK1, OPENINIG…). Los controla AlphaBoss.</summary>
        static void BuildAlpha()
        {
            var c = NewController("Mimic");
            var sm = c.layers[0].stateMachine;
            var closed = State(sm, "IDLE CLOSED", MakeClip("Mimic", "Idle_closed", "IDLE CLOSED", 6f, true));
            State(sm, "OPENINIG", MakeClip("Mimic", "opening", "OPENINIG", 8f, false));
            State(sm, "IDLE OPEN", MakeClip("Mimic", "idle_open", "IDLE OPEN", 6f, true));
            State(sm, "WALK", MakeClip("Mimic", "walk", "WALK", 9f, true));
            State(sm, "ATACK1", MakeClip("Mimic", "attack_1", "ATACK1", 14f, false));
            State(sm, "ATTACK2", MakeClip("Mimic", "attack_2", "ATTACK2", 13f, false));
            State(sm, "HURT", MakeClip("Mimic", "hurt", "HURT", 12f, false));
            State(sm, "TRANSFORM", MakeClip("Mimic", "transform", "TRANSFORM", 7f, false));
            State(sm, "IDLE TRANSFORMED", MakeClip("Mimic", "idle_transformed", "IDLE TRANSFORMED", 9f, true));
            State(sm, "DEATH", MakeClip("Mimic", "death", "DEATH", 7f, false));
            sm.defaultState = closed;
        }

        static AnimatorState State(AnimatorStateMachine sm, string name, AnimationClip clip)
        {
            var s = sm.AddState(name);
            s.motion = clip;
            s.writeDefaultValues = false;
            return s;
        }

        static AnimatorStateTransition Tr(AnimatorState from, AnimatorState to)
        {
            var t = from.AddTransition(to);
            t.hasExitTime = false;
            t.duration = 0f;
            return t;
        }

        static void Exit(AnimatorState from, AnimatorState to)
        {
            var t = from.AddTransition(to);
            t.hasExitTime = true;
            t.exitTime = 1f;
            t.duration = 0f;
        }

        static void Cond(AnimatorStateTransition t, AnimatorConditionMode mode, float threshold, string param) =>
            t.AddCondition(mode, threshold, param);

        static void AnyTo(AnimatorStateMachine sm, AnimatorState to, string trigger)
        {
            var t = sm.AddAnyStateTransition(to);
            t.duration = 0f;
            t.canTransitionToSelf = false;
            t.AddCondition(AnimatorConditionMode.If, 0, trigger);
            t.AddCondition(AnimatorConditionMode.IfNot, 0, AnimParams.Dead);
        }
    }
}
