using System.Collections.Generic;
using System.IO;
using System.Linq;
using LastDawn.Combat;
using LastDawn.Config;
using LastDawn.EditorTools.Builders;
using LastDawn.Enemies;
using Unity.Cinemachine;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

namespace LastDawn.EditorTools.Level3
{
    /// <summary>
    /// Recursos del jefe del Nivel 3, El Padre de los Gusanos: importa los fotogramas que recorta
    /// <c>Tools/art/prepare_boss_art.py</c>, crea las animaciones, el Animator Controller y el prefab.
    /// </summary>
    public static class WormFatherBuilder
    {
        public const string ArtRoot = "Assets/Art/Nivel3_DeadForest/Jefe";
        public const string AnimRoot = ArtRoot + "/Animations";
        public const string ControllerPath = ArtRoot + "/WormFather.controller";
        public const string PrefabPath = "Assets/Prefabs/Enemies/Forest/WormFather.prefab";

        // Lienzo común de todos los fotogramas (161×96 px) y punto de apoyo: centro de la sombra de la base.
        // 11 px por unidad: en reposo mide ~5,5 u (Alex y Eva, 1,75 u).
        const float PixelsPerUnit = 11f;
        static readonly Vector2 FramePivot = new Vector2(78f / 161f, 2f / 96f);

        [MenuItem("Last Dawn/Nivel 3/Jefe: importar arte y crear prefab")]
        public static string BuildMenu()
        {
            var prefab = Build();
            return $"Padre de los Gusanos listo: {AssetDatabase.GetAssetPath(prefab)}";
        }

        public static GameObject Build()
        {
            ImportFrames();
            var clips = CreateClips();
            var controller = CreateController(clips);
            var prefab = CreatePrefab(controller);
            AssetDatabase.SaveAssets();
            return prefab;
        }

        // -------------------------------------------------------------------------------- importación

        static void ImportFrames()
        {
            foreach (var path in Directory.GetFiles(ArtRoot, "*.png", SearchOption.AllDirectories).Select(p => p.Replace('\\', '/')))
            {
                var importer = (TextureImporter)AssetImporter.GetAtPath(path);
                if (importer == null) continue;
                var principal = path.EndsWith("Boss_Principal.png");
                var settings = new TextureImporterSettings();
                importer.ReadTextureSettings(settings);
                settings.textureType = TextureImporterType.Sprite;
                settings.spriteMode = (int)SpriteImportMode.Single;
                settings.spritePixelsPerUnit = principal ? 85f : PixelsPerUnit;
                settings.spriteAlignment = (int)SpriteAlignment.Custom;
                settings.spritePivot = principal ? new Vector2(0.5f, 0f) : FramePivot;
                settings.spriteMeshType = SpriteMeshType.FullRect;
                settings.filterMode = FilterMode.Point;
                settings.mipmapEnabled = false;
                settings.alphaIsTransparency = true;
                importer.SetTextureSettings(settings);
                importer.textureCompression = TextureImporterCompression.Uncompressed;
                importer.SaveAndReimport();
            }
        }

        static Sprite[] Frames(string folder, string prefix) =>
            Directory.GetFiles($"{ArtRoot}/{folder}", $"{prefix}_*.png").Select(p => p.Replace('\\', '/')).OrderBy(p => p)
                .Select(AssetDatabase.LoadAssetAtPath<Sprite>).ToArray();

        // -------------------------------------------------------------------------------- animaciones

        static Dictionary<string, AnimationClip> CreateClips()
        {
            if (!AssetDatabase.IsValidFolder(AnimRoot)) AssetDatabase.CreateFolder(ArtRoot, "Animations");
            var idle = Frames("Idle", "Boss_Idle");
            var crawl = Frames("Crawl", "Boss_Crawl");
            var attack = Frames("Attack", "Boss_Attack");
            var hurt = Frames("Hurt", "Boss_Hurt");
            var row4 = Frames("Retreat", "Boss_Retreat");
            // La fila 4 dibuja al gusano saliendo de la tierra (0–6) y volviendo a enterrarse (6–15).
            // RETREAT usa la segunda mitad (se entierra y se va); la primera mitad sirve para su aparición.
            var peak = 6;
            return new Dictionary<string, AnimationClip>
            {
                ["Boss_Idle"] = Clip("Boss_Idle", idle, 8f, true),
                ["Boss_Crawl"] = Clip("Boss_Crawl", crawl, 10f, true),
                ["Boss_Attack"] = Clip("Boss_Attack", attack, 8f, false),
                ["Boss_Hurt"] = Clip("Boss_Hurt", hurt, 10f, false),
                ["Boss_Recover"] = Clip("Boss_Recover", hurt.Reverse().ToArray(), 10f, false),
                ["Boss_Retreat"] = Clip("Boss_Retreat", row4.Skip(peak).ToArray(), 7f, false),
                ["Boss_Emerge"] = Clip("Boss_Emerge", row4.Take(peak + 1).ToArray(), 7f, false),
            };
        }

        static AnimationClip Clip(string name, Sprite[] frames, float fps, bool loop)
        {
            var path = $"{AnimRoot}/{name}.anim";
            var clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(path);
            if (clip == null)
            {
                clip = new AnimationClip();
                AssetDatabase.CreateAsset(clip, path);
            }
            clip.ClearCurves();
            clip.frameRate = fps;
            var binding = EditorCurveBinding.PPtrCurve("", typeof(SpriteRenderer), "m_Sprite");
            var keys = new ObjectReferenceKeyframe[frames.Length + (loop ? 1 : 0)];
            for (var i = 0; i < frames.Length; i++) keys[i] = new ObjectReferenceKeyframe { time = i / fps, value = frames[i] };
            // Un bucle necesita repetir el primer fotograma al final para que el último dure lo mismo que los demás;
            // sin bucle, el último fotograma se mantiene un fotograma extra.
            if (loop) keys[frames.Length] = new ObjectReferenceKeyframe { time = frames.Length / fps, value = frames[0] };
            AnimationUtility.SetObjectReferenceCurve(clip, binding, keys);
            var settings = AnimationUtility.GetAnimationClipSettings(clip);
            settings.loopTime = loop;
            settings.stopTime = loop ? frames.Length / fps : frames.Length / fps;
            AnimationUtility.SetAnimationClipSettings(clip, settings);
            EditorUtility.SetDirty(clip);
            return clip;
        }

        // -------------------------------------------------------------------------------- animator

        static AnimatorController CreateController(Dictionary<string, AnimationClip> clips)
        {
            AssetDatabase.DeleteAsset(ControllerPath);
            var controller = AnimatorController.CreateAnimatorControllerAtPath(ControllerPath);
            controller.AddParameter(WormFatherBoss.ParamMoving, AnimatorControllerParameterType.Bool);
            controller.AddParameter(WormFatherBoss.ParamAttacking, AnimatorControllerParameterType.Bool);
            controller.AddParameter(WormFatherBoss.ParamHurt, AnimatorControllerParameterType.Bool);
            controller.AddParameter(WormFatherBoss.ParamRetreating, AnimatorControllerParameterType.Bool);
            controller.AddParameter(WormFatherBoss.ParamEmerging, AnimatorControllerParameterType.Bool);
            controller.AddParameter(new AnimatorControllerParameter { name = WormFatherBoss.ParamAttackSpeed, type = AnimatorControllerParameterType.Float, defaultFloat = 1f });
            controller.AddParameter(new AnimatorControllerParameter { name = WormFatherBoss.ParamMoveSpeed, type = AnimatorControllerParameterType.Float, defaultFloat = 1f });

            var sm = controller.layers[0].stateMachine;
            AnimatorState State(string name, string clip, Vector2 pos)
            {
                var s = sm.AddState(name, pos);
                s.motion = clips[clip];
                s.writeDefaultValues = false;
                return s;
            }
            var emerge = State("EMERGE", "Boss_Emerge", new Vector2(250, -80));
            var idle = State("IDLE", "Boss_Idle", new Vector2(250, 60));
            var crawl = State("CRAWL", "Boss_Crawl", new Vector2(520, 60));
            var attack = State("ATTACK", "Boss_Attack", new Vector2(250, 200));
            var hurt = State("HURT", "Boss_Hurt", new Vector2(520, 200));
            var recover = State("RECOVER", "Boss_Recover", new Vector2(520, 320));
            var retreat = State("RETREAT", "Boss_Retreat", new Vector2(250, 340));
            crawl.speedParameter = WormFatherBoss.ParamMoveSpeed;
            crawl.speedParameterActive = true;
            attack.speedParameter = WormFatherBoss.ParamAttackSpeed;
            attack.speedParameterActive = true;
            sm.defaultState = emerge;

            // Pixel art: cambios instantáneos (sin mezcla) y sin esperar al final salvo donde se indica.
            AnimatorStateTransition T(AnimatorState from, AnimatorState to, bool exit = false)
            {
                var t = from.AddTransition(to);
                t.duration = 0f;
                t.hasExitTime = exit;
                t.exitTime = 1f;
                return t;
            }
            AnimatorStateTransition Any(AnimatorState to)
            {
                var t = sm.AddAnyStateTransition(to);
                t.duration = 0f;
                t.hasExitTime = false;
                t.canTransitionToSelf = false;
                return t;
            }

            // RETREAT tiene prioridad sobre todo; después HURT y ATTACK (ninguno durante la retirada).
            Any(retreat).AddCondition(AnimatorConditionMode.If, 0, WormFatherBoss.ParamRetreating);
            var toHurt = Any(hurt);
            toHurt.AddCondition(AnimatorConditionMode.If, 0, WormFatherBoss.ParamHurt);
            toHurt.AddCondition(AnimatorConditionMode.IfNot, 0, WormFatherBoss.ParamRetreating);
            var toAttack = Any(attack);
            toAttack.AddCondition(AnimatorConditionMode.If, 0, WormFatherBoss.ParamAttacking);
            toAttack.AddCondition(AnimatorConditionMode.IfNot, 0, WormFatherBoss.ParamRetreating);
            toAttack.AddCondition(AnimatorConditionMode.IfNot, 0, WormFatherBoss.ParamHurt);

            T(emerge, idle).AddCondition(AnimatorConditionMode.IfNot, 0, WormFatherBoss.ParamEmerging);
            T(idle, crawl).AddCondition(AnimatorConditionMode.If, 0, WormFatherBoss.ParamMoving);
            T(crawl, idle).AddCondition(AnimatorConditionMode.IfNot, 0, WormFatherBoss.ParamMoving);
            var attackToCrawl = T(attack, crawl);
            attackToCrawl.AddCondition(AnimatorConditionMode.IfNot, 0, WormFatherBoss.ParamAttacking);
            attackToCrawl.AddCondition(AnimatorConditionMode.If, 0, WormFatherBoss.ParamMoving);
            var attackToIdle = T(attack, idle);
            attackToIdle.AddCondition(AnimatorConditionMode.IfNot, 0, WormFatherBoss.ParamAttacking);
            attackToIdle.AddCondition(AnimatorConditionMode.IfNot, 0, WormFatherBoss.ParamMoving);
            T(hurt, recover).AddCondition(AnimatorConditionMode.IfNot, 0, WormFatherBoss.ParamHurt);
            T(recover, idle, true);
            EditorUtility.SetDirty(controller);
            return controller;
        }

        // -------------------------------------------------------------------------------- prefab

        static GameObject CreatePrefab(RuntimeAnimatorController controller)
        {
            var config = ProjectSetup.EnsureAsset<WormFatherConfig>("WormFatherConfig");
            var root = new GameObject("WormFather") { layer = Layer.Enemy };
            var rb = root.AddComponent<Rigidbody2D>();
            rb.bodyType = RigidbodyType2D.Kinematic;
            rb.useFullKinematicContacts = true;
            rb.interpolation = RigidbodyInterpolation2D.Interpolate;
            rb.freezeRotation = true;
            root.AddComponent<Health>().Configure(Team.Enemies, config.maxHealth, 0f);
            var impulse = root.AddComponent<CinemachineImpulseSource>();
            impulse.DefaultVelocity = new Vector3(0f, -0.35f, 0f);

            var visual = new GameObject("Visual");
            visual.transform.SetParent(root.transform, false);
            var sprite = visual.AddComponent<SpriteRenderer>();
            sprite.sprite = Frames("Idle", "Boss_Idle")[0];
            sprite.sortingLayerName = "Characters";
            sprite.sortingOrder = -2;
            var animator = visual.AddComponent<Animator>();
            animator.runtimeAnimatorController = controller;

            var bossBody = Box(root.transform, "Cuerpo");
            var weak = Box(root.transform, "PuntoDebil");
            var marker = new GameObject("Marca_PuntoDebil");
            marker.transform.SetParent(root.transform, false);
            var markerSprite = marker.AddComponent<SpriteRenderer>();
            markerSprite.sprite = PlaceholderArt.Load(PlaceholderArt.Block);
            markerSprite.color = new Color(1f, 0.85f, 0.2f, 0.5f);
            markerSprite.sortingLayerName = "Effects";

            var acid = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/Nivel2_Ciudad/FX/FX_Residuo_32_Verde.png");
            var boss = root.AddComponent<WormFatherBoss>();
            boss.Configure(config, animator, sprite, bossBody, weak, markerSprite, 0f, 0f, 0f, acid);
            // Geometría medida en los fotogramas, en píxeles desde el apoyo (sombra de la base): el cuerpo va de -20 a 40 px
            // y 61 px de alto; la cabeza y la boca, delante (36–56 px); tumbado (HURT), la cabeza queda detrás, a ras
            // de suelo.
            Vector2 Px(float x, float y) => new Vector2(x, y) / PixelsPerUnit;
            boss.SetGeometry(Px(10f, 29f), Px(59f, 56f), Px(46f, 29f), Px(21f, 28f), Px(-22f, 14f), Px(52f, 25f));
            bossBody.GetComponent<BossHitbox>().Configure(boss, false);
            weak.GetComponent<BossHitbox>().Configure(boss, true);

            var prefab = PrefabUtility.SaveAsPrefabAsset(root, PrefabPath);
            Object.DestroyImmediate(root);
            return prefab;
        }

        static BoxCollider2D Box(Transform parent, string name)
        {
            var go = new GameObject(name) { layer = Layer.Enemy };
            go.transform.SetParent(parent, false);
            var box = go.AddComponent<BoxCollider2D>();
            box.isTrigger = true;
            go.AddComponent<BossHitbox>();
            return box;
        }
    }
}
