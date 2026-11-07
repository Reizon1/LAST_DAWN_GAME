using LastDawn.CameraSystem;
using LastDawn.Config;
using LastDawn.Environment;
using LastDawn.Interaction;
using Unity.Cinemachine;
using UnityEngine;

namespace LastDawn.EditorTools.Builders
{
    /// <summary>Puzles cooperativos (secciones 4 y 6), zonas de cámara fija y ascensor.</summary>
    public static class CoopBuilder
    {
        public static CoopInteractionConfig CoopConfig() => ProjectSetup.EnsureAsset<CoopInteractionConfig>("CoopInteractionConfig");
        public static ElevatorConfig ElevatorConfig() => ProjectSetup.EnsureAsset<ElevatorConfig>("ElevatorConfig");

        public static CoopHoldInteraction Puzzle(Transform parent, string name, Interactable panel, Interactable lever,
            GameObject doorObject, bool openDoorOnComplete)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var coop = go.AddComponent<CoopHoldInteraction>();
            coop.Configure(CoopConfig(), panel, lever);

            // Barra compartida sobre el punto medio entre los dos mecanismos.
            var mid = (panel.transform.position + lever.transform.position) * 0.5f;
            var bar = new GameObject("BarraProgresoCompartida");
            bar.transform.SetParent(go.transform, false);
            bar.transform.position = new Vector3(Mathf.Round(mid.x * 32f) / 32f, panel.transform.position.y + 2.5f, 0f);
            const float width = 3f;
            var bg = Blockout.Visual(bar.transform, "Fondo", -width / 2f, -0.125f, width, 0.25f, new Color(0.1f, 0.1f, 0.12f, 0.9f), "Effects", 0)
                .GetComponent<SpriteRenderer>();
            bg.transform.localPosition = Vector3.zero;
            var fill = Blockout.Visual(bar.transform, "Relleno", -width / 2f, -0.0625f, width, 0.125f, new Color(0.35f, 0.85f, 1f), "Effects", 1)
                .GetComponent<SpriteRenderer>();
            fill.transform.localPosition = Vector3.zero;
            bar.AddComponent<CoopProgressBar>().Configure(coop, bg, fill, width);

            var door = doorObject.AddComponent<SlidingDoor>();
            door.Configure(doorObject.GetComponent<SpriteRenderer>().size.y, CoopConfig().doorOpenDuration);
            if (openDoorOnComplete) go.AddComponent<OpenDoorOnCoopComplete>().Configure(coop, door);
            return coop;
        }

        /// <summary>Cámara de Cinemachine con prioridad 0, lista para una zona de encuadre fijo.</summary>
        public static CinemachineCamera FixedCamera(Transform parent, string name, Vector3 position, Transform follow = null, Vector3 offset = default)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.position = new Vector3(position.x, position.y, -10f);
            var cam = go.AddComponent<CinemachineCamera>();
            cam.Priority = 0;
            var lens = LensSettings.Default;
            lens.OrthographicSize = LevelBuilder.OrthoSize;
            lens.NearClipPlane = 0.1f;
            lens.FarClipPlane = 100f;
            cam.Lens = lens;
            if (follow != null)
            {
                cam.Follow = follow;
                var composer = go.AddComponent<CinemachinePositionComposer>();
                composer.CameraDistance = 10f;
                composer.Damping = Vector3.zero;
                composer.TargetOffset = offset;
            }
            go.AddComponent<CinemachinePixelPerfect>();
            go.AddComponent<CinemachineImpulseListener>();
            return cam;
        }

        public static CameraZone Zone(Transform parent, string name, Rect area, CinemachineCamera cam)
        {
            var go = new GameObject(name) { layer = Layer.Trigger };
            go.transform.SetParent(parent, false);
            go.transform.position = area.center;
            var box = go.AddComponent<BoxCollider2D>();
            box.isTrigger = true;
            box.size = area.size;
            var zone = go.AddComponent<CameraZone>();
            zone.Configure(cam);
            return zone;
        }

        /// <summary>Cabina del ascensor: suelo, puertas, interior y cámara que la sigue.</summary>
        public static ElevatorCabin Elevator(Transform parent, Transform start, float width, float riseHeight, Transform systems)
        {
            var root = new GameObject("AscensorEmergencia") { layer = Layer.Ground };
            root.transform.SetParent(parent, false);
            root.transform.position = start.position;
            var body = root.AddComponent<Rigidbody2D>();
            body.bodyType = RigidbodyType2D.Kinematic;

            Blockout.Solid(root.transform, "SueloCabina", 0f, -0.5f, width, 0.5f, Blockout.Metal, Layer.Ground, "Props", 2);
            Blockout.Solid(root.transform, "TechoCabina", 0f, 3.5f, width, 0.25f, Blockout.Metal, Layer.Ground, "Props", 2);
            Blockout.Visual(root.transform, "FondoCabina", 0f, 0f, width, 3.5f, new Color32(55, 58, 64, 255), "BackgroundNear", 3);
            var entry = Blockout.Solid(root.transform, "PuertaEntrada", 0f, 0f, 0.25f, 3.5f, new Color32(150, 130, 40, 255), Layer.Ground, "Props", 3);
            var exit = Blockout.Solid(root.transform, "PuertaSalida", width - 0.25f, 0f, 0.25f, 3.5f, new Color32(150, 130, 40, 255), Layer.Ground, "Props", 3);
            Blockout.Visual(root.transform, "PanelAscensor", width - 1.2f, 1.5f, 0.5f, 0.75f, new Color32(40, 120, 200, 255), "Props", 4);
            SectionBuilders.PointLight(root.transform, "LuzCabina", root.transform.position.x + width / 2f, root.transform.position.y + 3f,
                new Color(1f, 0.7f, 0.3f), 0.9f, 4f, true);

            var interiorGo = new GameObject("Interior") { layer = Layer.Trigger };
            interiorGo.transform.SetParent(root.transform, false);
            interiorGo.transform.localPosition = new Vector3(width / 2f, 1.5f, 0f);
            var interior = interiorGo.AddComponent<BoxCollider2D>();
            interior.isTrigger = true;
            interior.size = new Vector2(width - 0.5f, 3f);

            var impulse = root.AddComponent<CinemachineImpulseSource>();
            var cabin = root.AddComponent<ElevatorCabin>();
            cabin.Configure(ElevatorConfig(), interior, entry.GetComponent<Collider2D>(), exit.GetComponent<Collider2D>(), riseHeight, impulse);

            var anchor = new GameObject("CamAnchor").transform;
            anchor.SetParent(root.transform, false);
            anchor.localPosition = new Vector3(width / 2f, 0f, 0f);
            var cam = FixedCamera(systems, "CM_Ascensor", anchor.position + Vector3.up * 3.5f, anchor, new Vector3(0f, 3.5f, 0f));
            var zone = interiorGo.AddComponent<CameraZone>();
            zone.Configure(cam);
            return cabin;
        }
    }
}
