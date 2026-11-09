using LastDawn.Environment;
using LastDawn.Interaction;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace LastDawn.EditorTools.Builders
{
    /// <summary>
    /// Blockout de las secciones 1, 2, 4, 5 y 6 según Docs/DistribucionNivel1.md (propuestas de blockout).
    /// Coordenadas relativas al inicio de cada sección; suelo en y = 0. Obstáculos de la sección 2 ≤ 1,5 u.
    /// </summary>
    public static class SectionBuilders
    {
        static readonly Color Medical = new Color32(120, 135, 140, 255);
        static readonly Color Industrial = new Color32(85, 80, 70, 255);
        static readonly Color Pipe = new Color32(120, 80, 55, 255);
        static readonly Color DoorColor = new Color32(60, 65, 75, 255);
        static readonly Color Panel = new Color32(40, 120, 200, 255);
        static readonly Color Lever = new Color32(90, 160, 80, 255);
        static readonly Color EmergencyRed = new Color(1f, 0.25f, 0.2f);
        static readonly Color EmergencyAmber = new Color(1f, 0.7f, 0.25f);

        public const string TerminalText =
            "PROYECTO DE PRESERVACIÓN HUMANA\n" +
            "Estado de criostasis: INTERRUMPIDO\n" +
            "Tiempo transcurrido: 10 años\n" +
            "Sistemas críticos: DAÑADOS\n" +
            "Comunicaciones: SIN CONEXIÓN";

        /// <summary>Habitación: pared de fondo, suelo y techo entre x0 y x1.</summary>
        public static void Room(Transform parent, float x0, float x1, float height, Color wall, bool ceiling = true, float floorY = 0f)
        {
            var w = x1 - x0;
            Blockout.Visual(parent, "BackWall", x0, floorY, w, height, wall, "BackgroundNear", 0);
            Blockout.Solid(parent, "Floor", x0, floorY - LevelLayout.FloorThickness, w, LevelLayout.FloorThickness, Blockout.Concrete);
            if (ceiling) Blockout.Solid(parent, "Ceiling", x0, floorY + height, w, LevelLayout.FloorThickness, Blockout.Concrete);
        }

        /// <summary>Marco de puerta abierta (solo visual) en x con anchura w.</summary>
        static void DoorFrame(Transform parent, string name, float x, float w, float height, float topGap = 0f)
        {
            var g = Blockout.Group(parent, name);
            Blockout.Visual(g, "JambaIzq", x, 0f, 0.25f, height, DoorColor, "Props", 2);
            Blockout.Visual(g, "JambaDer", x + w - 0.25f, 0f, 0.25f, height, DoorColor, "Props", 2);
            if (topGap > 0f) Blockout.Visual(g, "Dintel", x, height - topGap, w, topGap, DoorColor, "Props", 2);
        }

        public static void Sparks(Transform parent, float x, float y)
        {
            var go = new GameObject("ChispasCable");
            go.transform.SetParent(parent, false);
            go.transform.position = new Vector3(x, y, 0f);
            go.AddComponent<LastDawn.VFX.AmbientSparks>();
        }

        public static Light2D PointLight(Transform parent, string name, float x, float y, Color color, float intensity, float radius, bool flicker = false)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.position = new Vector3(x, y, 0f);
            var l = go.AddComponent<Light2D>();
            l.lightType = Light2D.LightType.Point;
            l.color = color;
            l.intensity = intensity;
            l.pointLightOuterRadius = radius;
            l.pointLightInnerRadius = radius * 0.2f;
            if (flicker) go.AddComponent<LightFlicker>().Configure(intensity * 0.2f, intensity, 5f, 0.6f);
            return l;
        }

        static void FarBackground(Transform parent, float x0, float x1, Color color)
        {
            var g = Blockout.Group(parent, "FondoLejano");
            g.gameObject.AddComponent<ParallaxLayer>().Configure(0.5f, new Vector2((x0 + x1) / 2f, 3.625f));
            var bg = UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/Environment/Backgrounds/bg_bunker_far.png");
            if (bg == null)
            {
                for (var x = x0; x < x1; x += 6f)
                    Blockout.Visual(g, "Silueta", x, 1f, 3f, 5f, color, "BackgroundNear", 1);
                return;
            }
            // Siluetas de otros sectores del búnker (tile de 192×160 px repetido en horizontal).
            var strip = Blockout.Visual(g, "SiluetasIndustriales", x0, 0f, x1 - x0, 5f, Color.white, "BackgroundNear", 1);
            var sr = strip.GetComponent<SpriteRenderer>();
            sr.sprite = bg;
            sr.drawMode = SpriteDrawMode.Tiled;
            sr.size = new Vector2(x1 - x0, 5f);
        }

        /// <summary>Crea un interactuable con su marcador de aviso.</summary>
        public static Interactable MakeInteractable(Transform parent, string name, float x, float w, float h,
            Color color, InteractorFilter filter, float reach = 1.2f)
        {
            var go = Blockout.Visual(parent, name, x, 0f, w, h, color, "Props", 3);
            go.layer = Layer.Interactable;
            var col = go.AddComponent<BoxCollider2D>();
            col.isTrigger = true;
            col.size = new Vector2(w + reach * 2f, Mathf.Max(h, 2f));
            col.offset = new Vector2(0f, (Mathf.Max(h, 2f) - h) * 0.5f);
            var marker = Blockout.Visual(go.transform, "Aviso", 0f, 0f, 0.25f, 0.25f, Color.white, "Effects", 0);
            marker.transform.localPosition = new Vector3(0f, h * 0.5f + 0.6f, 0f);
            var i = go.AddComponent<Interactable>();
            i.Configure(filter, name, marker);
            return i;
        }

        // ---------------------------------------------------------------- Sección 1
        public static void Section1(Transform root, LevelLayout.Sector s)
        {
            var x = s.XStart;
            var structure = Blockout.Group(root, "Structure");
            Room(structure, x, s.XEnd, s.Height, Blockout.WallBack);
            var props = Blockout.Group(root, "Props");
            // Cápsulas de criostasis (3 u de alto, 2 u de separación), con base metálica.
            Blockout.Visual(props, "Capsula_Alex", x + 6f, 0.25f, 2f, 3f, new Color32(80, 110, 150, 255), "Props", 0);
            Blockout.Visual(props, "Capsula_Eva", x + 10f, 0.25f, 2f, 3f, new Color32(80, 140, 110, 255), "Props", 0);
            Blockout.Visual(props, "Base_Alex", x + 5.75f, 0f, 2.5f, 0.25f, Blockout.Metal, "Props", 1);
            Blockout.Visual(props, "Base_Eva", x + 9.75f, 0f, 2.5f, 0.25f, Blockout.Metal, "Props", 1);
            Blockout.Visual(props, "Camilla", x + 0.5f, 0f, 2f, 0.8f, Medical, "Props", 0);
            Blockout.Visual(props, "EquipoMedico", x + 13f, 0f, 1f, 1.5f, Medical, "Props", 0);
            Blockout.Visual(props, "PanelAveriado", x + 14.5f, 2f, 0.75f, 1f, new Color32(50, 50, 60, 255), "Props", 0);

            // Terminal principal: interactuable de práctica (enseña «interactuar»).
            var terminal = MakeInteractable(props, "TerminalPrincipal", x + 3f, 1.25f, 1.5f, Panel, InteractorFilter.Any);
            terminal.gameObject.AddComponent<TerminalMessage>().Configure(TerminalText, 6f);

            DoorFrame(structure, "PuertaAveriada_Salida", s.XEnd - 2.5f, 2.5f, s.Height, 4f);

            var lights = Blockout.Group(root, "Lights");
            PointLight(lights, "LuzEmergencia_1", x + 4f, 7f, EmergencyRed, 1.2f, 7f);
            PointLight(lights, "LuzParpadeante_Capsulas", x + 9f, 5f, EmergencyAmber, 1f, 5f, true);
            PointLight(lights, "LuzTerminal", x + 3.6f, 1.8f, new Color(0.4f, 0.7f, 1f), 0.8f, 2.5f);
            FarBackground(root, x, s.XEnd, new Color32(28, 30, 36, 255));
        }

        // ---------------------------------------------------------------- Sección 2
        public static readonly (string name, float x, float w, float h)[] Section2Obstacles =
        {
            ("Escombros_1", 13f, 1f, 0.75f),
            ("TuberiaBaja", 17f, 1.5f, 1f),
            ("PlataformaElevada_A", 21f, 3f, 1.5f),
            ("Escombros_2", 26f, 1.25f, 0.5f),
            ("TuberiaCaida", 36f, 2f, 1f),
            ("PlataformaDanada_1", 40f, 3f, 1.5f),
            ("PlataformaDanada_2", 45f, 3f, 1.5f),
            ("TuberiaCaida_2", 54f, 1.5f, 0.75f),
        };

        public static void Section2(Transform root, LevelLayout.Sector s)
        {
            var x = s.XStart;
            var structure = Blockout.Group(root, "Structure");
            // Zona A (pasillo médico) y zona B (mantenimiento) con suelo continuo: no hay huecos ni abismos.
            Room(structure, x, x + 32f, s.Height, Blockout.WallBack);
            Room(structure, x + 32f, s.XEnd, s.Height, new Color32(42, 40, 36, 255));

            var props = Blockout.Group(root, "Props");
            DoorFrame(structure, "PuertaAutomatica_Entrada", x, 2f, s.Height, 4f);
            Blockout.Visual(props, "CamillaVolcada", x + 3f, 0f, 2f, 0.6f, Medical, "Props", 0);
            Blockout.Visual(props, "ArmarioMedico", x + 6f, 0f, 1.25f, 2.5f, Medical, "Props", 0);
            Blockout.Visual(props, "MonitorApagado", x + 8.5f, 2f, 1f, 0.75f, new Color32(30, 30, 35, 255), "Props", 0);
            Blockout.Visual(props, "CajasSuministros", x + 10f, 0f, 1f, 0.75f, Industrial, "Props", 0);
            Blockout.Visual(props, "CablesSuelo", x + 28f, 0f, 2f, 0.1f, new Color32(20, 20, 20, 255), "Props", 0);
            Blockout.Visual(props, "ConductoVapor_A", x + 30f, 6f, 1f, 2f, Pipe, "Props", 0);
            DoorFrame(structure, "PuertaIndustrial_Mantenimiento", x + 31f, 2f, s.Height, 4f);
            Blockout.Visual(props, "Generador_1", x + 34f, 0f, 1.5f, 3f, Industrial, "BackgroundNear", 2);
            Blockout.Visual(props, "TuberiasGrandes", x + 33f, 6.5f, 31f, 0.75f, Pipe, "BackgroundNear", 2);
            Blockout.Visual(props, "PanelElectrico", x + 50f, 2f, 1f, 1.5f, new Color32(50, 55, 60, 255), "Props", 0);
            Sparks(props, x + 50.5f, 3.3f);
            Sparks(props, x + 29f, 0.2f);
            Blockout.Visual(props, "Generador_2", x + 57f, 0f, 1.5f, 3f, Industrial, "BackgroundNear", 2);
            Blockout.Visual(props, "ConductoVapor_B", x + 51f, 6f, 1f, 2f, Pipe, "Props", 0);

            var obstacles = Blockout.Group(root, "Obstacles");
            foreach (var (name, ox, w, h) in Section2Obstacles)
                Blockout.Solid(obstacles, name, x + ox, 0f, w, h, name.StartsWith("Tuberia") ? Pipe : Blockout.Debris, -1, "Props", 1);

            // Mampara de mantenimiento: puerta industrial parcialmente abierta al final de la sección 2.
            var mampara = Blockout.Group(structure, "MamparaMantenimiento");
            Blockout.Solid(mampara, "HojaSuperior", s.XEnd - 1f, 3.25f, 1f, s.Height - 3.25f, DoorColor, -1, "Props", 2);

            var lights = Blockout.Group(root, "Lights");
            PointLight(lights, "LuzEmergencia_A", x + 8f, 7f, EmergencyRed, 1f, 7f);
            PointLight(lights, "LamparaParpadeante_A", x + 20f, 7f, EmergencyAmber, 0.9f, 6f, true);
            PointLight(lights, "LuzEmergencia_B", x + 42f, 7f, EmergencyRed, 1f, 7f, true);
            PointLight(lights, "LuzAdvertencia_Mampara", s.XEnd - 2f, 5f, EmergencyAmber, 1.2f, 4f, true);
            FarBackground(root, x, s.XEnd, new Color32(30, 30, 34, 255));
        }

        // ---------------------------------------------------------------- Sección 3 (estructura)
        public static void Section3Structure(Transform root, LevelLayout.Sector s)
        {
            var structure = Blockout.Group(root, "Structure");
            Room(structure, s.XStart, s.XEnd, s.Height, new Color32(40, 38, 34, 255));
            var props = Blockout.Group(root, "Props");
            Blockout.Visual(props, "Generador", s.XStart + 20f, 0f, 2f, 3f, Industrial, "BackgroundNear", 2);
            Blockout.Visual(props, "ConductoVentilacion", s.XStart + 30f, 5.5f, 10f, 1f, Blockout.Metal, "BackgroundNear", 2);
            Blockout.Visual(props, "CajasMetalicas", s.XStart + 52f, 0f, 1.5f, 1f, Industrial, "BackgroundNear", 2);
            Blockout.Visual(props, "PanelesAveriados", s.XStart + 60f, 2f, 1.25f, 1.5f, new Color32(50, 55, 60, 255), "BackgroundNear", 2);
            Sparks(props, s.XStart + 60.6f, 3.4f);
            var lights = Blockout.Group(root, "Lights");
            for (var i = 0; i < 4; i++)
                PointLight(lights, $"LuzEmergencia_{i}", s.XStart + 10f + i * 18f, 7f, EmergencyRed, 1f, 7f, i % 2 == 1);
            FarBackground(root, s.XStart, s.XEnd, new Color32(30, 28, 26, 255));
        }

        // ---------------------------------------------------------------- Sección 4
        public const float S4PanelX = 7f, S4LeverX = 14f, S4GateX = 20f, S4GateWidth = 1.5f;

        public static (Interactable panel, Interactable lever, GameObject gate) Section4(Transform root, LevelLayout.Sector s)
        {
            var x = s.XStart;
            var structure = Blockout.Group(root, "Structure");
            Room(structure, x, s.XEnd, s.Height, new Color32(45, 47, 52, 255));
            var props = Blockout.Group(root, "Props");
            Blockout.Visual(props, "CablesDanados", x + 9f, 4f, 4f, 0.2f, new Color32(20, 20, 20, 255), "Props", 0);
            Blockout.Visual(props, "SenalizacionMilitar", x + 3f, 4f, 1.5f, 1f, new Color32(150, 130, 40, 255), "Props", 0);
            var panel = MakeInteractable(props, "PanelElectrico_S4", x + S4PanelX, 1f, 1.5f, Panel, InteractorFilter.AlexOnly);
            var lever = MakeInteractable(props, "PalancaMecanica_S4", x + S4LeverX, 0.5f, 1.25f, Lever, InteractorFilter.EvaOnly);
            var gate = Blockout.Solid(structure, "CompuertaBlindada_S4", x + S4GateX, 0f, S4GateWidth, s.Height, DoorColor, -1, "BackgroundNear", 3);
            var lights = Blockout.Group(root, "Lights");
            PointLight(lights, "LuzAdvertencia_Compuerta", x + S4GateX + 0.75f, 7f, EmergencyRed, 1.2f, 5f, true);
            PointLight(lights, "LuzPanel", x + S4PanelX + 0.5f, 2f, new Color(0.4f, 0.7f, 1f), 0.7f, 2.5f);
            PointLight(lights, "LuzAmbiente", x + 11f, 7f, EmergencyAmber, 0.8f, 8f);
            return (panel, lever, gate);
        }

        // ---------------------------------------------------------------- Sección 5 (estructura; los peligros se añaden en la fase 6)
        public static void Section5Structure(Transform root, LevelLayout.Sector s, bool continuousFloor)
        {
            var structure = Blockout.Group(root, "Structure");
            if (continuousFloor) Room(structure, s.XStart, s.XEnd, s.Height, new Color32(48, 40, 38, 255));
            var lights = Blockout.Group(root, "Lights");
            for (var i = 0; i < 4; i++)
                PointLight(lights, $"LuzAlarma_{i}", s.XStart + 6f + i * 18f, 7f, EmergencyRed, 1.2f, 8f, true);
            FarBackground(root, s.XStart, s.XEnd, new Color32(34, 28, 26, 255));
        }

        // ---------------------------------------------------------------- Sección 6
        public const float S6ShaftX = 6f, S6ShaftWidth = 6f, S6UpperFloorY = 14f, S6UpperHeight = 8f;
        // Puerta blindada: 3 u de ancho (el sprite mide 3 × 3,6 u) y 3 u de colisión; encima, dintel del Tilemap.
        public const float S6DoorX = 29f, S6DoorWidth = 3f, S6DoorHeight = 3f, S6ExteriorEnd = 80f;
        // Puzle del contrapeso (x relativas a la sección): placa de Eva, palanca de Alex y contrapeso junto a la puerta.
        public const float S6PlateX = 17.5f, S6PuzzleLeverX = 23.5f, S6CounterweightX = 26.5f;
        // Puzle anterior (mantener dos botones): sus mecanismos se crean y se retiran a Level/_OLD.
        public const float S6OldPanelX = 20f, S6OldLeverX = 23.5f;

        public static (Interactable panel, Interactable lever, GameObject door, Transform cabinStart) Section6(Transform root, LevelLayout.Sector s)
        {
            var x = s.XStart;
            var structure = Blockout.Group(root, "Structure");
            var shaftL = x + S6ShaftX;
            var shaftR = shaftL + S6ShaftWidth;
            var top = S6UpperFloorY + S6UpperHeight;

            // Sector de evacuación (planta baja) hasta el hueco del ascensor.
            Room(structure, x, shaftL, s.Height, new Color32(40, 42, 46, 255));
            // Hueco de evacuación: fondo, paredes y techo.
            Blockout.Visual(structure, "FondoHueco", shaftL, 0f, S6ShaftWidth, top, new Color32(30, 31, 35, 255), "BackgroundNear", 0);
            Blockout.Solid(structure, "SueloHueco", shaftL, -LevelLayout.FloorThickness, S6ShaftWidth, LevelLayout.FloorThickness, Blockout.Concrete);
            Blockout.Solid(structure, "ParedHuecoIzq", shaftL - 1f, s.Height, 1f, top - s.Height + 1f, Blockout.Concrete);
            Blockout.Solid(structure, "ParedHuecoDer", shaftR, -1f, 1f, S6UpperFloorY + 1f - 0.0f, Blockout.Concrete);
            Blockout.Solid(structure, "TechoHueco", shaftL, top, S6ShaftWidth, 1f, Blockout.Concrete);
            Blockout.Visual(structure, "RielIzq", shaftL + 0.1f, 0f, 0.15f, top, Blockout.Metal, "BackgroundNear", 1);
            Blockout.Visual(structure, "RielDer", shaftR - 0.25f, 0f, 0.15f, top, Blockout.Metal, "BackgroundNear", 1);

            var upper = Blockout.Group(structure, "PlantaSuperior");
            // Planta superior: pasillo hasta la puerta blindada; el suelo del búnker sigue bajo la puerta.
            Room(upper, shaftR, x + S6DoorX + S6DoorWidth, S6UpperHeight, new Color32(42, 44, 48, 255), true, S6UpperFloorY);
            // Exterior más allá de la puerta: calle (suelo) y muro de cierre lejano.
            var streetX = S6DoorX + S6DoorWidth;
            Blockout.Solid(upper, "SueloExterior", x + streetX, S6UpperFloorY - 1f, S6ExteriorEnd - streetX, 1f, new Color32(70, 66, 60, 255));
            Blockout.Solid(upper, "CierreExterior", x + S6ExteriorEnd, S6UpperFloorY - 1f, 1f, 12f, new Color32(70, 66, 60, 255));

            var props = Blockout.Group(root, "Props");
            Blockout.Visual(props, "CablesColgantes", shaftL + 1f, 9f, 0.1f, 4f, new Color32(20, 20, 20, 255), "Props", 0);
            Blockout.Visual(props, "TuberiasHueco", shaftR - 1f, 6f, 0.4f, 12f, Pipe, "BackgroundNear", 2);
            var panel = MakeInteractable(props, "PanelElectrico_S6", x + S6OldPanelX, 1f, 1.5f, Panel, InteractorFilter.AlexOnly);
            var lever = MakeInteractable(props, "PalancaApertura_S6", x + S6OldLeverX, 0.5f, 1.25f, Lever, InteractorFilter.EvaOnly);
            panel.transform.position += Vector3.up * S6UpperFloorY;
            lever.transform.position += Vector3.up * S6UpperFloorY;
            var door = Blockout.Solid(upper, "PuertaBlindada_Superficie", x + S6DoorX, S6UpperFloorY, S6DoorWidth, S6DoorHeight, DoorColor, -1, "BackgroundNear", 3);

            var cabinStart = new GameObject("CabinStart").transform;
            cabinStart.SetParent(root, false);
            cabinStart.position = new Vector3(shaftL, 0f, 0f);

            var lights = Blockout.Group(root, "Lights");
            PointLight(lights, "LuzEvacuacion", x + 3f, 7f, EmergencyAmber, 1f, 7f);
            PointLight(lights, "LuzHueco_Roja", shaftL + 3f, 10f, EmergencyRed, 1f, 6f, true);
            PointLight(lights, "LuzHueco_Ambar", shaftL + 3f, 18f, EmergencyAmber, 0.9f, 6f, true);
            PointLight(lights, "LuzPuertaBlindada", x + S6DoorX, S6UpperFloorY + 6f, EmergencyRed, 1.2f, 6f, true);
            return (panel, lever, door, cabinStart);
        }
    }
}
