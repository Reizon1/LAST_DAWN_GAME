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
    /// Conserva la escena manual del Nivel 1. La opción histórica del menú abre esa escena
    /// sin regenerar su jerarquía, arte, prefabs ni otros recursos.
    /// </summary>
    public static class LevelBuilder
    {
        public const string ScenePath = "Assets/Scenes/Nivel1_Bunker.unity";
        public const float OrthoSize = 5.625f; // 360 px / 32 PPU / 2

        [MenuItem("Last Dawn/Construir nivel 1")]
        public static string Build()
        {
            return OpenLevel();
        }

        // Constructor antiguo conservado solo como referencia. No tiene entrada en el menú.
        private static string BuildGeneratedBlockout()
        {
            var log = new StringBuilder();
            log.AppendLine(ProjectSetup.Run());
            log.AppendLine(PlaceholderArt.Generate());
            log.AppendLine(Art.AnimatorBuilder.BuildAll());
            log.AppendLine(Art.ArtImporter.ImportAll());

            var alexPrefab = PrefabFactory.BuildPlayer(PlayerId.Alex);
            var evaPrefab = PrefabFactory.BuildPlayer(PlayerId.Eva);

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            var systems = new GameObject("--- Systems ---").transform;
            var level = new GameObject("Level").transform;
            var playersRoot = new GameObject("Players").transform;

            BuildLighting(systems);
            AudioTools.AudioBuilder.AddManager(systems);
            new GameObject("GameAudioHooks").AddComponent<LastDawn.Audio.GameAudioHooks>().transform.SetParent(systems);
            VFXTools.VfxBuilder.AddToScene(systems);
            var ratPrefab = EnemyFactory.BuildRat();
            var roachPrefab = EnemyFactory.BuildRoach();
            var refs = BuildSectors(level, ratPrefab, roachPrefab);

            var alex = ((GameObject)PrefabUtility.InstantiatePrefab(alexPrefab, playersRoot)).GetComponent<PlayerMotor>();
            var eva = ((GameObject)PrefabUtility.InstantiatePrefab(evaPrefab, playersRoot)).GetComponent<PlayerMotor>();
            alex.transform.position = new Vector3(LevelLayout.AlexSpawnX, 0f, 0f);
            eva.transform.position = new Vector3(LevelLayout.EvaSpawnX, 0f, 0f);

            var canvas = UIBuilder.Canvas("UI_Nivel", 10);
            UIBuilder.MessageBox(canvas.transform);
            var hud = UIBuilder.Rect(canvas.transform, "HUD", Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            MenuBuilder.HealthBar(hud, "Alex", alex.GetComponent<LastDawn.Combat.Health>(), false);
            MenuBuilder.HealthBar(hud, "Eva", eva.GetComponent<LastDawn.Combat.Health>(), true);
            MenuBuilder.GameMenus(canvas.transform);
            var cinematicUI = CinematicBuilder.BuildUI(canvas.transform);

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
            fallZone.transform.position = new Vector3(LevelLayout.WorldEnd * 0.5f, -8f, 0f);
            var fallCol = fallZone.AddComponent<BoxCollider2D>();
            fallCol.isTrigger = true;
            fallCol.size = new Vector2(LevelLayout.WorldEnd + 40f, 4f);
            fallZone.AddComponent<LastDawn.Combat.KillZone>();

            var bounds = BuildBounds(level);
            var brain = BuildCamera(systems, cameraConfig, alex.transform, eva.transform, bounds);
            var s6Puzzle = BuildCoop(level, systems, refs);
            // Arte por capas del búnker (secciones 1 a 5): parallax, Tilemap del suelo, decoración, luces y niebla.
            log.AppendLine(BunkerArtBuilder.Apply(level));

            var completion = new GameObject("LevelCompletion").AddComponent<LevelCompletion>();
            completion.transform.SetParent(systems);
            completion.Configure(1);

            BuildCinematics(level, systems, brain, cinematicUI, refs, s6Puzzle, completion);

            EditorSceneManager.SaveScene(scene, ScenePath);
            log.AppendLine(MenuBuilder.BuildMainMenu());
            MenuBuilder.RegisterScenes();
            EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            log.AppendLine($"Escena guardada en {ScenePath}");
            return log.ToString();
        }

        static void BuildLighting(Transform systems)
        {
            var light = new GameObject("Global Light 2D").AddComponent<Light2D>();
            light.transform.SetParent(systems);
            light.lightType = Light2D.LightType.Global;
            light.intensity = 0.45f; // ambiente tenue; las luces de emergencia hacen el resto
        }

        /// <summary>Referencias a los elementos de las secciones que usan los sistemas de fases posteriores.</summary>
        public class SectionRefs
        {
            public LastDawn.Interaction.Interactable S4Panel, S4Lever, S6Panel, S6Lever;
            public GameObject S4Gate, S6Door;
            public Transform S6CabinStart;
        }

        static SectionRefs BuildSectors(Transform level, GameObject ratPrefab, GameObject roachPrefab)
        {
            var refs = new SectionRefs();
            Transform Root(int i) => Blockout.Group(level, LevelLayout.Sectors[i].ObjectName);
            SectionBuilders.Section1(Root(0), LevelLayout.Sectors[0]);
            SectionBuilders.Section2(Root(1), LevelLayout.Sectors[1]);
            var s3 = Root(2);
            SectionBuilders.Section3Structure(s3, LevelLayout.Sectors[2]);
            Section3Builder.Build(s3, LevelLayout.Sectors[2], ratPrefab, roachPrefab);
            (refs.S4Panel, refs.S4Lever, refs.S4Gate) = SectionBuilders.Section4(Root(3), LevelLayout.Sectors[3]);
            var s5 = Root(4);
            SectionBuilders.Section5Structure(s5, LevelLayout.Sectors[4], false);
            Section5Builder.Build(s5, LevelLayout.Sectors[4]);
            (refs.S6Panel, refs.S6Lever, refs.S6Door, refs.S6CabinStart) = SectionBuilders.Section6(Root(5), LevelLayout.Sectors[5]);

            var caps = Blockout.Group(level, "LevelCaps");
            Blockout.Solid(caps, "WallStart", -LevelLayout.WallThickness, -1f, LevelLayout.WallThickness, 10f, Blockout.Concrete);
            return refs;
        }

        static PolygonCollider2D BuildBounds(Transform level)
        {
            var go = new GameObject("CameraBounds") { layer = Layer.Trigger };
            go.transform.SetParent(level, false);
            var poly = go.AddComponent<PolygonCollider2D>();
            poly.isTrigger = true;
            const float bottom = -2f;
            var lowTop = bottom + 11.25f + 0.5f;
            const float left = -1f;
            var shaftX = LevelLayout.Sectors[5].XStart + SectionBuilders.S6ShaftX - 1f;
            var highTop = SectionBuilders.S6UpperFloorY + SectionBuilders.S6UpperHeight + 3.75f;
            // El límite derecho es la puerta blindada: el exterior no se ve hasta la cinemática final.
            var right = LevelLayout.Sectors[5].XStart + SectionBuilders.S6DoorX + SectionBuilders.S6DoorWidth;
            // Forma en L: el nivel es bajo salvo el hueco del ascensor y la planta superior de la sección 6.
            poly.SetPath(0, new[]
            {
                new Vector2(left, bottom), new Vector2(right, bottom), new Vector2(right, highTop),
                new Vector2(shaftX, highTop), new Vector2(shaftX, lowTop), new Vector2(left, lowTop)
            });
            return poly;
        }

        static void BuildCinematics(Transform level, Transform systems, CinemachineBrain brain, CinematicBuilder.UIRefs ui,
            SectionRefs refs, LastDawn.Interaction.CounterweightPuzzle s6Puzzle, LevelCompletion completion)
        {
            var s1Root = level.Find(LevelLayout.Sectors[0].ObjectName);
            var capsuleAlex = s1Root.Find("Props/Capsula_Alex").GetComponent<SpriteRenderer>();
            var capsuleEva = s1Root.Find("Props/Capsula_Eva").GetComponent<SpriteRenderer>();
            CinematicBuilder.BuildIntro(systems, brain, ui, capsuleAlex, capsuleEva);

            var s6 = LevelLayout.Sectors[5];
            var s6Root = level.Find(s6.ObjectName);
            var doorX = s6.XStart + SectionBuilders.S6DoorX;
            var floorY = SectionBuilders.S6UpperFloorY;
            var door = refs.S6Door.GetComponent<LastDawn.Environment.BlastDoor>();
            var light = CinematicBuilder.ExteriorLight(s6Root, new Vector3(doorX + 2f, floorY + 4f, 0f));
            CinematicBuilder.BuildCity(s6Root, doorX + SectionBuilders.S6DoorWidth, s6.XStart + SectionBuilders.S6ExteriorEnd, floorY);
            // Los dos acaban de cruzar la puerta: las siluetas se colocan en el hueco, frente a la luz exterior.
            var ending = CinematicBuilder.BuildEnding(systems, brain, ui, door, light,
                new Vector2(doorX + 0.7f, floorY + 0.05f), new Vector2(doorX + 1.9f, floorY + 0.05f), completion, doorX, floorY);
            s6Puzzle.gameObject.AddComponent<LastDawn.Cinematics.PlayDirectorOnCoopComplete>().Configure(s6Puzzle, ending);
        }

        internal static CinemachineBrain BuildCamera(Transform systems, CameraConfig config, Transform alex, Transform eva, Collider2D bounds)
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
            var brain = camGo.AddComponent<CinemachineBrain>();
            brain.DefaultBlend = new CinemachineBlendDefinition(CinemachineBlendDefinition.Styles.EaseInOut, 0.75f);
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
            vcamGo.AddComponent<CinemachineImpulseListener>();
            vcamGo.transform.position = new Vector3(target.transform.position.x, target.transform.position.y, -10f);
            return brain;
        }

        static LastDawn.Interaction.CounterweightPuzzle BuildCoop(Transform level, Transform systems, SectionRefs refs)
        {
            var s4 = LevelLayout.Sectors[3];
            var s6 = LevelLayout.Sectors[5];
            var s4Root = level.Find(s4.ObjectName);
            var s6Root = level.Find(s6.ObjectName);

            CoopBuilder.Puzzle(s4Root, "PuzleCooperativo_S4", refs.S4Panel, refs.S4Lever, refs.S4Gate, true);
            var s4Cam = CoopBuilder.FixedCamera(systems, "CM_Puzle_S4", new Vector3(s4.XStart + 11.5f, 3.625f, 0f));
            CoopBuilder.Zone(s4Root, "ZonaCamara_S4", new Rect(s4.XStart + 1f, -1f, SectionBuilders.S4GateX + SectionBuilders.S4GateWidth - 1f, 9f), s4Cam);

            // Puzle final: Eva en la placa de presión, Alex en la palanca; la puerta se abre en juego y, cuando la
            // atraviesan los dos, empieza la cinemática de salida.
            var s6Puzzle = Section6PuzzleBuilder.Build(s6Root, refs.S6Door);
            var upperLeft = s6.XStart + SectionBuilders.S6ShaftX + SectionBuilders.S6ShaftWidth;
            var upperRight = s6.XStart + SectionBuilders.S6DoorX + SectionBuilders.S6DoorWidth;
            // Encuadre fijo con la puerta entera en el borde derecho (la vista mide 20 u).
            var s6Cam = CoopBuilder.FixedCamera(systems, "CM_Puzle_S6",
                new Vector3(upperRight - OrthoSize * 16f / 9f, SectionBuilders.S6UpperFloorY - 1.5f + OrthoSize, 0f));
            CoopBuilder.Zone(s6Root, "ZonaCamara_S6", new Rect(upperLeft, SectionBuilders.S6UpperFloorY - 1f, upperRight - upperLeft, 9f), s6Cam);

            CoopBuilder.Elevator(s6Root, refs.S6CabinStart, SectionBuilders.S6ShaftWidth, SectionBuilders.S6UpperFloorY, systems);
            return s6Puzzle;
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
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath) == null)
                throw new System.IO.FileNotFoundException("No se encontró la escena manual del Nivel 1.", ScenePath);

            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                return "Apertura cancelada; no se modificó la escena actual.";

            EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            return "Abierta la escena manual " + ScenePath + " sin reconstruirla.";
        }
    }
}
