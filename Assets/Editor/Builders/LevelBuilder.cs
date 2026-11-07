using System.Text;
using LastDawn.CameraSystem;
using LastDawn.Config;
using LastDawn.Core;
using LastDawn.Player;
using Unity.Cinemachine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

namespace LastDawn.EditorTools.Builders
{
    /// <summary>
    /// Construye la escena única del Nivel 1 a partir de código (blockout reproducible).
    /// Menú: Last Dawn/Construir nivel 1. Regenera la escena y los prefabs: los ajustes finos de balance van en
    /// los ScriptableObjects, que no se sobrescriben.
    /// </summary>
    public static class LevelBuilder
    {
        public const string ScenePath = "Assets/Scenes/Nivel1_Bunker.unity";
        public const float OrthoSize = 5.625f; // 360 px / 32 PPU / 2

        [MenuItem("Last Dawn/Construir nivel 1")]
        public static string Build()
        {
            var log = new StringBuilder();
            log.AppendLine(ProjectSetup.Run());
            log.AppendLine(PlaceholderArt.Generate());

            var alexPrefab = PrefabFactory.BuildPlayer(PlayerId.Alex);
            var evaPrefab = PrefabFactory.BuildPlayer(PlayerId.Eva);

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            var systems = new GameObject("--- Systems ---").transform;
            var level = new GameObject("Level").transform;
            var playersRoot = new GameObject("Players").transform;

            BuildLighting(systems);
            var ratPrefab = EnemyFactory.BuildRat();
            var roachPrefab = EnemyFactory.BuildRoach();
            BuildSectors(level);
            Section3Builder.Build(level.Find(LevelLayout.Sectors[2].ObjectName), LevelLayout.Sectors[2], ratPrefab, roachPrefab);

            var alex = ((GameObject)PrefabUtility.InstantiatePrefab(alexPrefab, playersRoot)).GetComponent<PlayerMotor>();
            var eva = ((GameObject)PrefabUtility.InstantiatePrefab(evaPrefab, playersRoot)).GetComponent<PlayerMotor>();
            alex.transform.position = new Vector3(6f, 0f, 0f);
            eva.transform.position = new Vector3(9f, 0f, 0f);

            var cameraConfig = ProjectSetup.EnsureAsset<CameraConfig>("CameraConfig");
            var limiter = new GameObject("CoopSeparationLimiter").AddComponent<CoopSeparationLimiter>();
            limiter.transform.SetParent(systems);
            limiter.Configure(cameraConfig, alex, eva);

            var flow = new GameObject("LevelFlow").AddComponent<LevelFlow>();
            flow.transform.SetParent(systems);
            flow.Configure(ProjectSetup.EnsureAsset<LevelFlowConfig>("LevelFlowConfig"));

            // Red de seguridad: caer fuera del mundo equivale a caer a un abismo.
            var fallZone = new GameObject("KillZone_FueraDelMundo") { layer = Layer.Trigger };
            fallZone.transform.SetParent(level, false);
            fallZone.transform.position = new Vector3(LevelLayout.LevelEnd * 0.5f, -8f, 0f);
            var fallCol = fallZone.AddComponent<BoxCollider2D>();
            fallCol.isTrigger = true;
            fallCol.size = new Vector2(LevelLayout.LevelEnd + 40f, 4f);
            fallZone.AddComponent<LastDawn.Combat.KillZone>();

            var bounds = BuildBounds(level);
            BuildCamera(systems, cameraConfig, alex.transform, eva.transform, bounds);

            EditorSceneManager.SaveScene(scene, ScenePath);
            RegisterInBuildSettings();
            log.AppendLine($"Escena guardada en {ScenePath}");
            return log.ToString();
        }

        static void BuildLighting(Transform systems)
        {
            var light = new GameObject("Global Light 2D").AddComponent<Light2D>();
            light.transform.SetParent(systems);
            light.lightType = Light2D.LightType.Global;
            light.intensity = 1f;
        }

        static void BuildSectors(Transform level)
        {
            foreach (var s in LevelLayout.Sectors)
            {
                var root = Blockout.Group(level, s.ObjectName);
                var structure = Blockout.Group(root, "Structure");
                Blockout.Visual(structure, "BackWall", s.XStart, 0f, s.Width, s.Height, Blockout.WallBack, "BackgroundNear", 0);
                Blockout.Solid(structure, "Floor", s.XStart, -LevelLayout.FloorThickness, s.Width, LevelLayout.FloorThickness, Blockout.Concrete);
                Blockout.Solid(structure, "Ceiling", s.XStart, s.Height, s.Width, LevelLayout.FloorThickness, Blockout.Concrete);
            }

            // Muros de cierre a los extremos del nivel.
            var caps = Blockout.Group(level, "LevelCaps");
            Blockout.Solid(caps, "WallStart", -LevelLayout.WallThickness, -1f, LevelLayout.WallThickness, 10f, Blockout.Concrete);
            Blockout.Solid(caps, "WallEnd", LevelLayout.LevelEnd, -1f, LevelLayout.WallThickness, 10f, Blockout.Concrete);
        }

        static PolygonCollider2D BuildBounds(Transform level)
        {
            var go = new GameObject("CameraBounds") { layer = Layer.Trigger };
            go.transform.SetParent(level, false);
            var poly = go.AddComponent<PolygonCollider2D>();
            poly.isTrigger = true;
            const float bottom = -2f;
            var top = bottom + 11.25f + 0.5f;
            const float left = -1f;
            var right = LevelLayout.LevelEnd + 1f;
            poly.SetPath(0, new[]
            {
                new Vector2(left, bottom), new Vector2(right, bottom),
                new Vector2(right, top), new Vector2(left, top)
            });
            return poly;
        }

        static void BuildCamera(Transform systems, CameraConfig config, Transform alex, Transform eva, Collider2D bounds)
        {
            var camGo = new GameObject("Main Camera") { tag = "MainCamera" };
            var cam = camGo.AddComponent<Camera>();
            cam.orthographic = true;
            cam.orthographicSize = OrthoSize;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color32(12, 12, 16, 255);
            camGo.transform.position = new Vector3(9f, 4f, -10f);
            camGo.AddComponent<UniversalAdditionalCameraData>();
            camGo.AddComponent<AudioListener>();
            camGo.AddComponent<CinemachineBrain>();
            var ppc = camGo.AddComponent<PixelPerfectCamera>();
            ppc.assetsPPU = 32;
            ppc.refResolutionX = 640;
            ppc.refResolutionY = 360;
            ppc.gridSnapping = PixelPerfectCamera.GridSnapping.UpscaleRenderTexture;
            // Windowbox: siempre 640×360 visibles, escalados solo por múltiplos enteros (bordes negros si sobra).
            ppc.cropFrame = PixelPerfectCamera.CropFrame.Windowbox;

            var target = new GameObject("CoopCameraTarget").AddComponent<CoopCameraTarget>();
            target.transform.SetParent(systems);
            target.Configure(config, alex, eva);

            var vcamGo = new GameObject("CM_Coop");
            vcamGo.transform.SetParent(systems);
            var vcam = vcamGo.AddComponent<CinemachineCamera>();
            vcam.Follow = target.transform;
            vcam.Priority = 10;
            var lens = LensSettings.Default;
            lens.OrthographicSize = OrthoSize;
            lens.NearClipPlane = 0.1f;
            lens.FarClipPlane = 100f;
            vcam.Lens = lens;
            var composer = vcamGo.AddComponent<CinemachinePositionComposer>();
            composer.CameraDistance = 10f;
            composer.Damping = new Vector3(config.damping, config.damping, 0f);
            var confiner = vcamGo.AddComponent<CinemachineConfiner2D>();
            confiner.BoundingShape2D = bounds;
            vcamGo.AddComponent<CinemachinePixelPerfect>();
            vcamGo.transform.position = new Vector3(target.transform.position.x, target.transform.position.y, -10f);
        }

        static void RegisterInBuildSettings()
        {
            var scenes = EditorBuildSettings.scenes;
            foreach (var s in scenes)
                if (s.path == ScenePath) return;
            var list = new System.Collections.Generic.List<EditorBuildSettingsScene>(scenes)
            {
                new EditorBuildSettingsScene(ScenePath, true)
            };
            EditorBuildSettings.scenes = list.ToArray();
        }

        /// <summary>Abre la escena del nivel (para el puente de pruebas).</summary>
        public static string OpenLevel()
        {
            EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            return "Abierta " + ScenePath;
        }
    }
}
