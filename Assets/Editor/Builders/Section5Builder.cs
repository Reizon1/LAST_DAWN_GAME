using LastDawn.Combat;
using LastDawn.Config;
using LastDawn.Hazards;
using Unity.Cinemachine;
using UnityEngine;

namespace LastDawn.EditorTools.Builders
{
    /// <summary>
    /// Sección 5 — Colapso del búnker. Etapas: inicio (alarma), primeros derrumbes, estructuras dañadas (huecos y
    /// plataformas que se rompen), deterioro avanzado (derrumbes y vapor) y escape. Posiciones relativas a la sección.
    /// </summary>
    public static class Section5Builder
    {
        public static CollapseConfig Config() => ProjectSetup.EnsureAsset<CollapseConfig>("CollapseConfig");

        /// <summary>Tramos de suelo; los espacios entre ellos son abismos letales.</summary>
        public static readonly (float from, float to)[] FloorSegments = { (0f, 30f), (33f, 37f), (43f, 45f), (47f, 64f), (67f, 72f) };

        /// <summary>Plataformas que se rompen (x, ancho) a ras de suelo dentro de un abismo.</summary>
        public static readonly (float x, float w)[] BreakingPlatforms = { (39f, 2f) };

        /// <summary>Derrumbes: (x, ancho, alto, esTubería).</summary>
        public static readonly (float x, float w, float h, bool pipe)[] Falling =
        {
            (9f, 1.25f, 0.75f, false), (14f, 1f, 1f, false), (19f, 2.5f, 0.5f, true), (24f, 2f, 0.5f, true),
            (50f, 1.25f, 0.75f, false), (55.5f, 1f, 1f, false),
        };

        /// <summary>Vapor intermitente: (x, desfase).</summary>
        public static readonly (float x, float offset)[] Steam = { (52.5f, 0f), (58.5f, 1.7f) };

        /// <summary>Distancia mínima libre de peligros antes del borde de cada abismo (u).</summary>
        public const float RunwayBeforePit = 4f;

        static readonly Color Rubble = new Color32(105, 95, 85, 255);
        static readonly Color PipeColor = new Color32(120, 80, 55, 255);

        public static void Build(Transform root, LevelLayout.Sector s)
        {
            var x0 = s.XStart;
            var config = Config();
            var structure = root.Find("Structure");
            Blockout.Visual(structure, "BackWall", x0, -2f, s.Width, s.Height + 2f, new Color32(48, 40, 38, 255), "BackgroundNear", 0);
            Blockout.Solid(structure, "Ceiling", x0, s.Height, s.Width, LevelLayout.FloorThickness, Blockout.Concrete);

            var floor = Blockout.Group(structure, "SueloDanado");
            for (var i = 0; i < FloorSegments.Length; i++)
            {
                var (a, b) = FloorSegments[i];
                Blockout.Solid(floor, $"Suelo_{i}", x0 + a, -LevelLayout.FloorThickness, b - a, LevelLayout.FloorThickness, Blockout.Concrete);
                // Bordes del hueco: columna hasta el fondo para que el abismo se lea.
                Blockout.Visual(floor, $"Relleno_{i}", x0 + a, -3f, b - a, 2f, new Color32(35, 33, 32, 255), "Default", -1);
            }

            var pits = Blockout.Group(root, "Abismos");
            for (var i = 0; i < FloorSegments.Length - 1; i++)
            {
                var from = x0 + FloorSegments[i].to;
                var to = x0 + FloorSegments[i + 1].from;
                var go = new GameObject($"Abismo_{i}") { layer = Layer.Trigger };
                go.transform.SetParent(pits, false);
                go.transform.position = new Vector3((from + to) / 2f, -3f, 0f);
                var col = go.AddComponent<BoxCollider2D>();
                col.isTrigger = true;
                col.size = new Vector2(to - from, 2f);
                go.AddComponent<KillZone>();
            }

            var hazards = Blockout.Group(root, "Peligros");
            foreach (var (px, pw) in BreakingPlatforms)
            {
                var p = Blockout.Solid(hazards, "PlataformaQueSeRompe", x0 + px, -0.5f, pw, 0.5f, new Color32(130, 110, 90, 255), -1, "Props", 2);
                // El sprite pasa a un hijo para poder temblar y caer sin mover el colisionador.
                var sr = p.GetComponent<SpriteRenderer>();
                var visual = new GameObject("Visual");
                visual.transform.SetParent(p.transform, false);
                var vsr = visual.AddComponent<SpriteRenderer>();
                vsr.sprite = sr.sprite; vsr.drawMode = SpriteDrawMode.Tiled; vsr.size = sr.size; vsr.color = sr.color;
                vsr.sortingLayerName = sr.sortingLayerName; vsr.sortingOrder = sr.sortingOrder;
                Object.DestroyImmediate(sr);
                p.AddComponent<BreakingPlatform>().Configure(config, vsr);
            }

            var impulse = root.gameObject.AddComponent<CinemachineImpulseSource>();
            for (var i = 0; i < Falling.Length; i++)
            {
                var (fx, fw, fh, pipe) = Falling[i];
                var go = new GameObject((pipe ? "TuberiaQueCae_" : "FragmentoTecho_") + i) { layer = Layer.Ground };
                go.transform.SetParent(hazards, false);
                go.transform.position = new Vector3(x0 + fx + fw / 2f, s.Height - fh, 0f);
                var vis = Blockout.Visual(go.transform, "Visual", -fw / 2f, 0f, fw, fh, pipe ? PipeColor : Rubble, "Props", 3);
                vis.transform.localPosition = new Vector3(0f, fh / 2f, 0f);
                var solid = go.AddComponent<BoxCollider2D>();
                solid.size = new Vector2(fw, fh);
                solid.offset = new Vector2(0f, fh / 2f);
                var marker = Blockout.Visual(hazards, "Aviso_" + i, x0 + fx - 0.25f, 0f, fw + 0.5f, 0.125f, new Color(1f, 0.3f, 0.2f, 0.8f), "Effects", 0)
                    .GetComponent<SpriteRenderer>();
                go.AddComponent<FallingHazard>().Configure(config, pipe, x0 + fx - 4f, 0f, new Vector2(fw, fh), marker, solid, impulse);
            }

            for (var i = 0; i < Steam.Length; i++)
            {
                var (sx, offset) = Steam[i];
                var go = new GameObject("VaporIntermitente_" + i);
                go.transform.SetParent(hazards, false);
                go.transform.position = new Vector3(x0 + sx, 0f, 0f);
                Blockout.Visual(go.transform, "Conducto", -0.4f, 0f, 0.8f, 0.4f, PipeColor, "Props", 2).transform.localPosition = new Vector3(0f, 0.2f, 0f);
                var cloud = Blockout.Visual(go.transform, "Nube", -0.6f, 0.4f, 1.2f, 3f, new Color(0.85f, 0.88f, 0.9f, 0.75f), "Effects", 1);
                cloud.transform.localPosition = new Vector3(0f, 1.9f, 0f);
                go.AddComponent<SteamVent>().Configure(config, true, new Vector2(1.2f, 3.4f), cloud.GetComponent<SpriteRenderer>(), offset);
            }

            // Terminal de aviso y alarma de inicio.
            var props = Blockout.Group(root, "Props");
            foreach (var sx in new[] { 6f, 27f, 50f, 66f }) SectionBuilders.Sparks(props, x0 + sx, s.Height - 0.5f);
            Blockout.Visual(props, "TerminalAviso", x0 + 3f, 0f, 1f, 1.5f, new Color32(160, 40, 40, 255), "Props", 0);
            var alarm = root.gameObject.AddComponent<CollapseAlarm>();
            alarm.Configure(x0 + 1f, s.XEnd, impulse);
            // Puerta averiada parcialmente abierta hacia el sector de evacuación.
            Blockout.Solid(props, "PuertaAveriada_Escape", s.XEnd - 1f, 3.5f, 1f, s.Height - 3.5f, new Color32(60, 65, 75, 255), -1, "Props", 2);
        }
    }
}
