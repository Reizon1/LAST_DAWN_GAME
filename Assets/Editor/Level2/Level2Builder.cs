using System.Text;
using LastDawn.CameraSystem;
using LastDawn.Cinematics;
using LastDawn.Config;
using LastDawn.Core;
using LastDawn.EditorTools.Builders;
using LastDawn.Player;
using LastDawn.UI;
using Unity.Cinemachine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace LastDawn.EditorTools.Level2
{
    /// <summary>
    /// Construye la escena del Nivel 2 — La Ciudad Muerta (Docs/NIVEL2) a partir de código, como el Nivel 1:
    /// una escena continua con seis sectores. Menú: Last Dawn/Construir nivel 2. No se edita a mano: los ajustes de
    /// equilibrio van en los ScriptableObjects (no se sobrescriben al reconstruir).
    /// Jerarquía: --- Systems --- · Level/Sector_1..6 (Environment, Platforms, Obstacles, Enemies, Interactions, Hazards,
    /// Cinematics) · Backdrop (capas de parallax) · Players · UI.
    /// </summary>
    public static class Level2Builder
    {
        public const string ScenePath = "Assets/Scenes/Nivel2_Ciudad.unity";
        public const float OrthoSize = LevelBuilder.OrthoSize;

        /// <summary>Lo que necesitan los constructores de cada sector.</summary>
        public class Context
        {
            public Transform Level, Systems;
            public GameObject SlimePrefab, BatPrefab;
            public CinemachineImpulseSource Impulse;
            public GameObject Hud;
            public CinematicBuilder.UIRefs UI;
            public LevelCompletion Completion;
            public GameObject BossBar;
            public Image BossBarFill;
            public CityMechanismConfig Mechanisms;
            public CityHazardConfig Hazards;
        }

        [MenuItem("Last Dawn/Construir nivel 2")]
        public static string Build()
        {
            var log = new StringBuilder();
            log.AppendLine(ProjectSetup.Run());
            log.AppendLine(CityArt.BuildAnimators());
            AudioTools.AudioBuilder.Build();

            var alexPrefab = CityKit.LoadPrefab("Assets/Prefabs/Players/Alex.prefab") ?? PrefabFactory.BuildPlayer(PlayerId.Alex);
            var evaPrefab = CityKit.LoadPrefab("Assets/Prefabs/Players/Eva.prefab") ?? PrefabFactory.BuildPlayer(PlayerId.Eva);
            var ctx = new Context
            {
                SlimePrefab = CityFactory.BuildSlime(),
                BatPrefab = CityFactory.BuildBat(),
                Mechanisms = CityFactory.MechanismConfig(),
                Hazards = CityFactory.HazardConfig(),
            };
            CityFactory.AlphaConfig();

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            ctx.Systems = new GameObject("--- Systems ---").transform;
            ctx.Level = new GameObject("Level").transform;
            var playersRoot = new GameObject("Players").transform;

            BuildLighting(ctx.Systems);
            AudioTools.AudioBuilder.AddManager(ctx.Systems);
            var audioHooks = new GameObject("GameAudioHooks").AddComponent<LastDawn.Audio.GameAudioHooks>();
            audioHooks.transform.SetParent(ctx.Systems);
            var so = new SerializedObject(audioHooks);
            so.FindProperty("levelMusic").stringValue = "music_city";
            so.ApplyModifiedPropertiesWithoutUndo();
            new GameObject("CityAudioHooks").AddComponent<LastDawn.Audio.CityAudioHooks>().transform.SetParent(ctx.Systems);
            VFXTools.VfxBuilder.AddToScene(ctx.Systems);

            var alex = ((GameObject)PrefabUtility.InstantiatePrefab(alexPrefab, playersRoot)).GetComponent<PlayerMotor>();
            var eva = ((GameObject)PrefabUtility.InstantiatePrefab(evaPrefab, playersRoot)).GetComponent<PlayerMotor>();
            alex.transform.position = new Vector3(CityLayout.AlexSpawnX, CityLayout.StreetY, 0f);
            eva.transform.position = new Vector3(CityLayout.EvaSpawnX, CityLayout.StreetY, 0f);

            // Interfaz: la misma del Nivel 1 (vida, pausa, reintento, mensajes, fundido) y la barra de Alfa.
            var canvas = UIBuilder.Canvas("UI_Nivel2", 10);
            UIBuilder.MessageBox(canvas.transform);
            var hud = UIBuilder.Rect(canvas.transform, "HUD", Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            MenuBuilder.HealthBar(hud, "Alex", alex.GetComponent<LastDawn.Combat.Health>(), false);
            MenuBuilder.HealthBar(hud, "Eva", eva.GetComponent<LastDawn.Combat.Health>(), true);
            (ctx.BossBar, ctx.BossBarFill) = BossBar(hud);
            MenuBuilder.GameMenus(canvas.transform);
            ctx.UI = CinematicBuilder.BuildUI(canvas.transform);
            ctx.Hud = hud.gameObject;

            // Cámara propia del Nivel 2: en exteriores se encuadra más alto (menos subsuelo, más ciudad).
            var baseCamera = ProjectSetup.EnsureAsset<CameraConfig>("CameraConfig");
            var cameraConfig = ProjectSetup.EnsureAsset<CameraConfig>("CityCameraConfig", c =>
            {
                c.visibleWidth = baseCamera.visibleWidth;
                c.visibleHeight = baseCamera.visibleHeight;
                c.screenEdgeMargin = baseCamera.screenEdgeMargin;
                c.leaderBias = baseCamera.leaderBias;
                c.damping = baseCamera.damping;
                c.verticalOffset = 3f;
            });
            var limiter = new GameObject("CoopSeparationLimiter").AddComponent<CoopSeparationLimiter>();
            limiter.transform.SetParent(ctx.Systems);
            limiter.Configure(cameraConfig, alex, eva);

            var flow = new GameObject("LevelFlow").AddComponent<LevelFlow>();
            flow.transform.SetParent(ctx.Systems);
            flow.Configure(ProjectSetup.EnsureAsset<LevelFlowConfig>("LevelFlowConfig"));

            ctx.Completion = new GameObject("LevelCompletion").AddComponent<LevelCompletion>();
            ctx.Completion.transform.SetParent(ctx.Systems);
            ctx.Completion.Configure(2);

            var bounds = BuildBounds(ctx.Level);
            var brain = LevelBuilder.BuildCamera(ctx.Systems, cameraConfig, alex.transform, eva.transform, bounds);
            var impulse = new GameObject("Temblor").AddComponent<CinemachineImpulseSource>();
            impulse.transform.SetParent(ctx.Systems);
            impulse.ImpulseDefinition.ImpulseShape = CinemachineImpulseDefinition.ImpulseShapes.Rumble;
            impulse.DefaultVelocity = new Vector3(0.25f, 0.25f, 0f);
            ctx.Impulse = impulse;

            // Red de seguridad: caer fuera del mundo equivale a caer a un abismo.
            CityKit.KillZone(ctx.Level, "KillZone_FueraDelMundo", -20f, CityLayout.WorldEnd + 20f, CityLayout.WorldFloor);

            CityBackdrop.Build(ctx.Level);
            CitySectors.BuildAll(ctx);
            BuildIntro(ctx, brain);
            BuildVolume(ctx.Systems, brain.GetComponent<Camera>());

            EditorSceneManager.SaveScene(scene, ScenePath);
            MenuBuilder.RegisterScenes();
            log.AppendLine(MenuBuilder.BuildMainMenu());
            EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            log.AppendLine($"Escena guardada en {ScenePath}");
            return log.ToString();
        }

        /// <summary>Atardecer rojizo: luz global cálida y algo más intensa que en el búnker.</summary>
        static void BuildLighting(Transform systems)
        {
            var light = new GameObject("Global Light 2D").AddComponent<Light2D>();
            light.transform.SetParent(systems);
            light.lightType = Light2D.LightType.Global;
            light.color = new Color(1f, 0.82f, 0.72f);
            light.intensity = 0.95f;
        }

        static PolygonCollider2D BuildBounds(Transform level)
        {
            var go = new GameObject("CameraBounds") { layer = Layer.Trigger };
            go.transform.SetParent(level, false);
            var poly = go.AddComponent<PolygonCollider2D>();
            poly.isTrigger = true;
            float l = CityLayout.WorldStart, r = CityLayout.WorldEnd, b = CityLayout.CameraBottom, t = CityLayout.CameraTop;
            poly.SetPath(0, new[] { new Vector2(l, b), new Vector2(r, b), new Vector2(r, t), new Vector2(l, t) });
            return poly;
        }

        static (GameObject, Image) BossBar(Transform hud)
        {
            var root = UIBuilder.Panel(hud, "BarraAlfa", new Vector2(0.25f, 0f), new Vector2(0.75f, 0f), new Vector2(0, 14), new Vector2(0, 26),
                new Color(0.05f, 0.03f, 0.04f, 0.85f));
            var fill = UIBuilder.Panel(root.transform, "Relleno", Vector2.zero, Vector2.one, new Vector2(2, 2), new Vector2(-2, -2),
                new Color(0.75f, 0.12f, 0.16f));
            fill.type = Image.Type.Filled;
            fill.fillMethod = Image.FillMethod.Horizontal;
            fill.sprite = PlaceholderArt.Load(PlaceholderArt.Block);
            var label = UIBuilder.Label(UIBuilder.Rect(root.transform, "Nombre", new Vector2(0, 1), Vector2.one, new Vector2(0, 0), new Vector2(0, 14)),
                "Texto", "ALFA", 10, TextAnchor.LowerCenter, new Color(1f, 0.85f, 0.8f));
            label.raycastTarget = false;
            return (root.gameObject, fill);
        }

        /// <summary>
        /// Llegada a la superficie (sector 1, tramo 1): continúa el final del Nivel 1. Los dos acaban de cruzar la puerta
        /// blindada: fundido desde negro, panorámica de la ciudad destruida con el título del capítulo y el control.
        /// </summary>
        static void BuildIntro(Context ctx, CinemachineBrain brain)
        {
            var go = new GameObject("Cinematica_Superficie");
            go.transform.SetParent(ctx.Level.Find(CityLayout.SectorName(0)) ?? ctx.Level, false);
            var cam = SequenceCamera(ctx.Systems, "CM_Superficie");
            var seq = go.AddComponent<CameraSequence>();
            seq.Configure(cam, new[]
            {
                new CameraSequence.Shot { position = new Vector2(16f, 7.5f), orthoSize = 7.5f, moveTime = 1.9f, holdTime = 0.8f },
                new CameraSequence.Shot { position = new Vector2(CityLayout.AlexSpawnX + 7f, 4.2f), orthoSize = OrthoSize, moveTime = 1.1f, holdTime = 0.1f },
            }, null, false, ctx.Hud);
            go.AddComponent<SurfaceArrival>().Configure(seq, ctx.UI.Fader, ctx.UI.Title);
        }

        public static CinemachineCamera SequenceCamera(Transform systems, string name)
        {
            var go = new GameObject(name);
            go.transform.SetParent(systems);
            var cam = go.AddComponent<CinemachineCamera>();
            var lens = LensSettings.Default;
            lens.OrthographicSize = OrthoSize;
            lens.NearClipPlane = 0.1f;
            lens.FarClipPlane = 100f;
            cam.Lens = lens;
            cam.Priority = 0;
            return cam;
        }

        /// <summary>Post-procesado cálido: viñeta suave, más contraste y un filtro anaranjado de atardecer.</summary>
        static void BuildVolume(Transform systems, Camera cam)
        {
            const string path = "Assets/Settings/PP_Ciudad.asset";
            var profile = AssetDatabase.LoadAssetAtPath<VolumeProfile>(path);
            if (profile == null)
            {
                profile = ScriptableObject.CreateInstance<VolumeProfile>();
                AssetDatabase.CreateAsset(profile, path);
                var vignette = profile.Add<Vignette>(true);
                vignette.intensity.Override(0.28f);
                vignette.smoothness.Override(0.5f);
                vignette.color.Override(new Color(0.12f, 0.03f, 0.02f));
                var color = profile.Add<ColorAdjustments>(true);
                color.contrast.Override(8f);
                color.saturation.Override(6f);
                color.colorFilter.Override(new Color(1f, 0.93f, 0.86f));
                var bloom = profile.Add<Bloom>(true);
                bloom.intensity.Override(0.35f);
                bloom.threshold.Override(1.1f);
                foreach (var c in profile.components) AssetDatabase.AddObjectToAsset(c, profile);
                AssetDatabase.SaveAssets();
            }
            var go = new GameObject("PostProcesado_Ciudad");
            go.transform.SetParent(systems);
            var volume = go.AddComponent<Volume>();
            volume.isGlobal = true;
            volume.sharedProfile = profile;
            volume.priority = 1;
            if (cam != null) cam.GetComponent<UniversalAdditionalCameraData>().renderPostProcessing = true;
        }

        public static string OpenLevel()
        {
            EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            return "Abierta " + ScenePath;
        }
    }
}
