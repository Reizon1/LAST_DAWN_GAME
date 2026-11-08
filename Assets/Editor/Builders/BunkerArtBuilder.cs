using System;
using System.Collections.Generic;
using System.Linq;
using LastDawn.Environment;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.Tilemaps;
using Object = UnityEngine.Object;

namespace LastDawn.EditorTools.Builders
{
    /// <summary>
    /// Integra las 4 capas de arte del búnker (secciones 1 a 5) sobre el nivel generado:
    ///   Background_Far (tira repetida, parallax 0,92) · Background_Mid (piezas con parallax 0,6) ·
    ///   Playground (Tilemap con colisión en los mismos rectángulos que el suelo y el techo anteriores) ·
    ///   Props_Decor (decoración sin colisión) · Foreground (bordes, parallax -0,2) · Lighting · FX_Fog.
    /// Lo que se sustituye no se borra: se mueve desactivado a Level/_OLD.
    /// La sección 6 (hueco del ascensor, planta superior y ciudad) no se toca: queda marcada en Vertical_Pendiente.
    /// Para ajustar: factores en las constantes de abajo o en cada ParallaxLayer; posiciones en las tablas Mid/Fg/Deco.
    /// </summary>
    public static class BunkerArtBuilder
    {
        // Factores de parallax (0 = mundo, 1 = cámara; velocidad en pantalla = 1 - factor).
        public const float FarFactor = 0.92f;
        public const float MidFactor = 0.6f;
        public const float ForegroundFactor = -0.2f;
        public const float FogBackFactor = 0.8f;
        public const float FogFrontFactor = -0.1f;

        static readonly Color FarTint = new Color(0.5f, 0.56f, 0.68f);
        static readonly Color MidTint = new Color(0.72f, 0.78f, 0.88f);
        static readonly Color ForegroundTint = new Color(0.36f, 0.42f, 0.54f, 0.88f);
        static readonly Color EmergencyRed = new Color(1f, 0.22f, 0.18f);
        static readonly Color AmbientBlue = new Color(0.6f, 0.68f, 0.9f);

        const string PrefabRoot = "Assets/Prefabs/Decor";
        const string TileRoot = "Assets/Art/Nivel1_Bunker/Tiles";
        const string PalettePath = "Assets/Art/Nivel1_Bunker/Paleta_Bunker.prefab";
        const string VolumePath = "Assets/Settings/PP_Bunker.asset";

        /// <summary>Límites de la cámara en x dentro del búnker (para los anclajes del parallax).</summary>
        static float _camMinX, _camMaxX;

        // ------------------------------------------------------------------ colocación (x relativa al inicio de la sección)
        // Midground: (sección, x, pieza, y). y = 0: apoyada en el suelo (la base queda tras el borde del suelo).
        static readonly (int s, float x, string piece, float y, bool light)[] Mid =
        {
            // S1 — criostasis: otros ocupantes del proyecto (una con cuerpo, una rota, una cerrada).
            (1, 1.0f, "MG_Capsula_Ocupada", 0f, true), (1, 9.0f, "MG_MaquinaCriogenia", 0f, false),
            (1, 13.8f, "MG_Capsula_Rota", 0f, false), (1, 5.2f, "MG_CablesColgantes", 8f, false),
            (1, 15.2f, "MG_LuzEmergencia_Roja", 5.2f, true), (1, 4.6f, "MG_Rejilla_Larga", 6.6f, false),
            // S2 — zona A pasillo médico.
            (2, 7.5f, "MG_Escritorio_PC", 0f, true), (2, 12.0f, "MG_Rejilla_Doble", 6.2f, false),
            (2, 15.0f, "MG_Consola_MonitorRoto", 0f, true), (2, 19.0f, "MG_Panel_Peligro", 3.0f, false),
            (2, 22.5f, "MG_CablesColgantes", 8f, false), (2, 24.5f, "MG_Rejilla_Pequena", 1.2f, false),
            (2, 27.5f, "MG_LuzEmergencia_Roja", 5.4f, true), (2, 29.5f, "MG_Casillero_Oxidado", 0f, false),
            // S2 — zona B mantenimiento.
            (2, 35.0f, "MG_Tuberias_Valvulas", 0f, false), (2, 42.5f, "MG_MaquinaCriogenia", 0f, false),
            (2, 48.0f, "MG_Tuberia_Valvula_Codo", 5.0f, false), (2, 51.5f, "MG_Rejilla_Larga", 6.6f, false),
            (2, 55.5f, "MG_Casillero_Oxidado", 0f, false), (2, 58.5f, "MG_Tuberia_Valvula_Recta", 4.2f, false),
            (2, 61.0f, "MG_LuzEmergencia_Roja", 5.4f, true),
            // S3 — primer contacto: rejillas bajas por donde se mueven las criaturas.
            (3, 6.6f, "MG_MarcasGarras_A", 2.6f, false), (3, 11.5f, "MG_MarcasGarras_B", 3.4f, false),
            (3, 4.0f, "MG_Tuberias_Valvulas", 0f, false), (3, 9.5f, "MG_CablesColgantes", 8f, false),
            (3, 15.0f, "MG_Rejilla_Pequena", 1.2f, false), (3, 21.0f, "MG_Casillero_Oxidado", 0f, false),
            (3, 27.5f, "MG_Rejilla_Doble", 6.2f, false), (3, 33.5f, "MG_Tuberia_Valvula_Codo", 5.0f, false),
            (3, 41.5f, "MG_MaquinaCriogenia", 0f, false), (3, 47.5f, "MG_LuzEmergencia_Roja", 5.4f, true),
            (3, 53.5f, "MG_Rejilla_Pequena", 1.2f, false), (3, 59.5f, "MG_Tuberias_Valvulas", 0f, false),
            (3, 66.0f, "MG_Panel_Peligro", 3.0f, false), (3, 69.5f, "MG_Rejilla_Larga", 6.6f, false),
            // S4 — sistemas de seguridad (sin tapar panel, palanca ni compuerta).
            (4, 3.5f, "MG_Consola_MonitorRoto", 0f, true), (4, 10.5f, "MG_LuzEmergencia_Roja", 5.6f, true),
            (4, 11.0f, "MG_Rejilla_Doble", 7.0f, false), (4, 17.5f, "MG_Panel_Peligro", 3.4f, false),
            (4, 23.5f, "MG_Casillero_Oxidado", 0f, false),
            // S5 — colapso (nada apoyado sobre los abismos).
            (5, 4.0f, "MG_Tuberias_Valvulas", 0f, false), (5, 10.0f, "MG_CablesColgantes", 8f, false),
            (5, 18.0f, "MG_MaquinaCriogenia", 0f, false), (5, 25.0f, "MG_Rejilla_Larga", 6.6f, false),
            (5, 34.0f, "MG_Tuberia_Valvula_Codo", 5.0f, false), (5, 41.0f, "MG_LuzEmergencia_Roja", 5.4f, true),
            (5, 50.0f, "MG_Casillero_Oxidado", 0f, false), (5, 56.0f, "MG_Tuberia_Valvula_Recta", 4.2f, false),
            (5, 60.5f, "MG_Panel_Peligro", 3.0f, false), (5, 69.0f, "MG_Rejilla_Doble", 6.2f, false),
        };

        // Foreground: (sección, x, pieza, y, flipY). Solo bordes: techo (y ≈ 9,3) o por debajo del suelo.
        static readonly (int s, float x, string piece, float y, bool flipY)[] Fg =
        {
            (1, 15.0f, "FG_Viga_Remaches", 9.3f, false),
            (2, 6.0f, "FG_Cadena_Gancho", 9.3f, false), (2, 10.0f, "FG_TuberiaRota_Goteo", -2.4f, false),
            (2, 20.0f, "FG_SoporteEsquina", 9.3f, false), (2, 34.0f, "FG_CablesColgantes", 9.3f, false),
            (2, 46.0f, "FG_VigaLarga_Fina", 9.3f, false), (2, 54.0f, "FG_TuberiaLarga", -1.25f, false),
            (3, 6.0f, "FG_Viga_Ancha", 9.3f, false), (3, 22.0f, "FG_Cables_Enredados", 9.3f, false),
            (3, 37.0f, "FG_Cadena_Gancho", 9.3f, false), (3, 50.0f, "FG_Columna_Tuberias", 9.6f, true),
            (3, 64.0f, "FG_Cable_Curva", 9.3f, false),
            (4, 6.0f, "FG_Viga_Remaches", 9.3f, false),
            (5, 6.0f, "FG_Viga_Ancha", 9.3f, false), (5, 20.0f, "FG_TuberiaLarga", -1.25f, false),
            (5, 35.0f, "FG_Cables_Enredados", 9.3f, false), (5, 48.0f, "FG_SoporteEsquina", 9.3f, false),
            (5, 62.0f, "FG_Cadena_Gancho", 9.3f, false), (5, 66.0f, "FG_Cable_Vertical", 9.3f, false),
        };

        // Decoración del plano de juego sin colisión: (sección, x, pieza, y centro).
        static readonly (int s, float x, string piece, float y)[] Deco =
        {
            (2, 29.0f, "PG_Deco_Caja", 0.39f), (2, 29.75f, "PG_Deco_Caja", 0.39f), (2, 50.0f, "PG_Deco_TuberiaCruz", 0.52f),
            (3, 18.0f, "PG_Deco_Caja", 0.39f), (3, 46.0f, "PG_Deco_ColumnaCapitel", 0.53f), (3, 60.5f, "PG_Deco_TuberiaCruz", 0.52f),
            (4, 1.5f, "PG_Deco_ColumnaFina", 0.53f), (5, 2.0f, "PG_Deco_Caja", 0.39f), (5, 52.5f, "PG_Deco_ColumnaCapitel", 0.53f),
        };

        // Objetos planos o placeholders que se retiran a _OLD (ruta relativa a la raíz de la sección).
        static readonly (int s, string path)[] RetireList =
        {
            (1, "Structure/BackWall"), (1, "FondoLejano"), (1, "Structure/PuertaAveriada_Salida"),
            (1, "Props/EquipoMedico"), (1, "Props/PanelAveriado"), (1, "Props/Base_Alex"), (1, "Props/Base_Eva"),
            (2, "Structure/BackWall"), (2, "FondoLejano"), (2, "Structure/PuertaAutomatica_Entrada"),
            (2, "Structure/PuertaIndustrial_Mantenimiento"), (2, "Props/MonitorApagado"), (2, "Props/CablesSuelo"),
            (2, "Props/ConductoVapor_A"), (2, "Props/ConductoVapor_B"), (2, "Props/TuberiasGrandes"), (2, "Props/PanelElectrico"),
            (3, "Structure/BackWall"), (3, "FondoLejano"), (3, "Props/ConductoVentilacion"), (3, "Props/PanelesAveriados"),
            (3, "Decor/MarcasPared_1"), (3, "Decor/MarcasPared_2"),
            (4, "Structure/BackWall"), (4, "Props/SenalizacionMilitar"), (4, "Props/CablesDanados"),
            (5, "Structure/BackWall"), (5, "FondoLejano"), (5, "Props/TerminalAviso"),
        };

        // Objetos que se quedan pero cambian de sprite (sin tocar su colisión ni su lógica).
        static readonly (int s, string path, string layer, string sprite, bool bottomAligned)[] Reskin =
        {
            (1, "Props/Capsula_Alex", "Midground", "MG_Capsula_Cerrada", true),
            (1, "Props/Capsula_Eva", "Midground", "MG_Capsula_Cerrada", true),
            (1, "Props/TerminalPrincipal", "Midground", "MG_Escritorio_PC", true),
            (2, "Props/ArmarioMedico", "Midground", "MG_Casillero_Oxidado", true),
            (2, "Props/CajasSuministros", "Playground", "PG_Deco_Caja", true),
            (2, "Props/Generador_1", "Midground", "MG_MaquinaCriogenia", true),
            (2, "Props/Generador_2", "Midground", "MG_MaquinaCriogenia", true),
            (3, "Props/Generador", "Midground", "MG_MaquinaCriogenia", true),
            (3, "Props/CajasMetalicas", "Playground", "PG_Deco_Caja", true),
            (4, "Props/PanelElectrico_S4", "Midground", "MG_Consola_MonitorRoto", true),
        };

        // ------------------------------------------------------------------ entrada
        public static string Apply(Transform level)
        {
            var log = new List<string>();
            _camMinX = -LevelLayout.WallThickness + 10f;
            _camMaxX = LevelLayout.Sectors[4].XEnd + 10f;

            var far = Group(level, "Background_Far");
            var mid = Group(level, "Background_Mid");
            var play = Group(level, "Playground");
            var deco = Group(level, "Props_Decor");
            var fg = Group(level, "Foreground");
            var lighting = Group(level, "Lighting");
            var fog = Group(level, "FX_Fog");
            var old = Group(level, "_OLD");
            var vertical = Group(level, "Vertical_Pendiente");

            RetireObjects(level, old, log);
            BuildFar(far);
            BuildTilemap(level, play, old, log);
            ReskinObjects(level);
            BuildMidground(mid, lighting);
            BuildDeco(deco);
            BuildForeground(fg);
            BuildLighting(level, lighting);
            BuildFog(fog);
            BuildVolume(level);
            MarkVertical(vertical);
            log.Add($"Capas del búnker: {Mid.Length} piezas de midground, {Fg.Length} de foreground, {Deco.Length} decoraciones; {old.childCount} grupos en _OLD");
            return string.Join("\n", log);
        }

        static Transform Group(Transform parent, string name) => Blockout.Group(parent, name);

        static Transform Sector(Transform level, int number) => level.Find(LevelLayout.Sectors[number - 1].ObjectName);

        static float X(int sector, float x) => LevelLayout.Sectors[sector - 1].XStart + x;

        /// <summary>Anclaje: la pieza está en su sitio cuando la cámara pasa por encima (limitado al recorrido real de la cámara).</summary>
        static Vector2 Anchor(float x) => new Vector2(Mathf.Clamp(x, _camMinX, _camMaxX), 3.625f);

        // ------------------------------------------------------------------ _OLD
        static void RetireObjects(Transform level, Transform old, List<string> log)
        {
            foreach (var (s, path) in RetireList)
            {
                var root = Sector(level, s);
                if (root == null) continue;
                // Puede haber varios con el mismo nombre (la sección 2 tiene dos salas, cada una con su BackWall).
                for (var t = root.Find(path); t != null; t = root.Find(path))
                    Retire(t, old, root.name);
            }
        }

        static void Retire(Transform t, Transform old, string sectorName)
        {
            var bucket = old.Find(sectorName) ?? Group(old, sectorName);
            t.SetParent(bucket, true);
            t.gameObject.SetActive(false);
        }

        // ------------------------------------------------------------------ Far Background
        static void BuildFar(Transform far)
        {
            var sprite = BunkerLayers.Load("FarBackground", "BG_Far_ParedBunker");
            var go = new GameObject("BG_Far_ParedBunker");
            go.transform.SetParent(far, false);
            // Altura de diseño: de y = 0 (suelo) a y = 8 (techo).
            go.transform.position = new Vector3(_camMinX, 4f, 0f);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.drawMode = SpriteDrawMode.Tiled;
            var tileW = sprite.rect.width / sprite.pixelsPerUnit;
            // Ancho = vista (20 u) + dos repeticiones de margen para que nunca se vea el borde.
            sr.size = new Vector2(Mathf.Ceil(20f / tileW + 2f) * tileW, 8f);
            sr.color = FarTint;
            sr.sortingLayerName = "BackgroundFar";
            sr.sortingOrder = 0;
            go.AddComponent<ParallaxLayer>().Configure(FarFactor, FarFactor, true, Anchor(_camMinX), true);
        }

        // ------------------------------------------------------------------ Playground (Tilemap)
        static readonly Dictionary<string, Tile> Tiles = new Dictionary<string, Tile>();

        static Tile T(string name)
        {
            if (Tiles.TryGetValue(name, out var t) && t != null) return t;
            ProjectSetup.EnsureFolder(TileRoot);
            var path = $"{TileRoot}/T_{name}.asset";
            t = AssetDatabase.LoadAssetAtPath<Tile>(path);
            if (t == null)
            {
                t = ScriptableObject.CreateInstance<Tile>();
                AssetDatabase.CreateAsset(t, path);
            }
            t.sprite = BunkerLayers.Load("Playground", name);
            t.colliderType = Tile.ColliderType.Grid;
            EditorUtility.SetDirty(t);
            Tiles[name] = t;
            return t;
        }

        static void BuildTilemap(Transform level, Transform play, Transform old, List<string> log)
        {
            Tiles.Clear();
            play.gameObject.AddComponent<Grid>().cellSize = new Vector3(1f, 1f, 0f);
            var go = new GameObject("Tilemap_Suelo") { layer = Layer.Ground };
            go.transform.SetParent(play, false);
            var map = go.AddComponent<Tilemap>();
            var r = go.AddComponent<TilemapRenderer>();
            r.sortingLayerName = "Default";
            r.sortingOrder = 0;
            r.mode = TilemapRenderer.Mode.Individual;
            var body = go.AddComponent<Rigidbody2D>();
            body.bodyType = RigidbodyType2D.Static;
            var col = go.AddComponent<TilemapCollider2D>();
            col.compositeOperation = Collider2D.CompositeOperation.Merge;
            var comp = go.AddComponent<CompositeCollider2D>();
            comp.geometryType = CompositeCollider2D.GeometryType.Polygons;
            comp.generationType = CompositeCollider2D.GenerationType.Synchronous;

            var floors = new List<(int x0, int x1)>();
            var ceilings = new List<(int x0, int x1)>();
            var moved = 0;
            for (var s = 1; s <= 5; s++)
            {
                var root = Sector(level, s);
                foreach (var box in root.GetComponentsInChildren<BoxCollider2D>(true).ToList())
                {
                    var n = box.name;
                    var isFloor = n == "Floor" || n.StartsWith("Suelo_");
                    var isCeiling = n == "Ceiling";
                    if (!isFloor && !isCeiling) continue;
                    var c = (Vector2)box.transform.position + box.offset;
                    var x0 = Mathf.RoundToInt(c.x - box.size.x / 2f);
                    var x1 = Mathf.RoundToInt(c.x + box.size.x / 2f);
                    (isFloor ? floors : ceilings).Add((x0, x1));
                    Retire(box.transform, old, root.name);
                    moved++;
                }
                // Columnas de relleno bajo el suelo de la sección 5: las sustituyen las filas inferiores del Tilemap.
                var fill = root.Find("Structure/SueloDanado");
                if (fill != null)
                    foreach (var t in fill.Cast<Transform>().Where(t => t.name.StartsWith("Relleno_")).ToList())
                        Retire(t, old, root.name);
            }
            var cap = level.Find("LevelCaps/WallStart");
            var neighbours = new List<(int x0, int x1)>(floors);
            foreach (var box in Sector(level, 6).GetComponentsInChildren<BoxCollider2D>(true).Where(b => b.name == "Floor"))
            {
                var c = (Vector2)box.transform.position + box.offset;
                neighbours.Add((Mathf.RoundToInt(c.x - box.size.x / 2f), Mathf.RoundToInt(c.x + box.size.x / 2f)));
            }

            var rng = new System.Random(1945);
            var grates = Section3Builder.Encounters.SelectMany(e => e.Enemies.Select(en => Mathf.FloorToInt(LevelLayout.Sectors[2].XStart + en.x))).ToHashSet();
            bool Floor(int x) => neighbours.Any(f => x >= f.x0 && x < f.x1);
            foreach (var (a, b) in floors)
            {
                for (var x = a; x < b; x++)
                {
                    var leftOpen = !Floor(x - 1) && x != 0;
                    var rightOpen = !Floor(x + 1);
                    string top;
                    if (leftOpen) top = "PG_Suelo_EsquinaSupIzq";
                    else if (rightOpen) top = "PG_Suelo_EsquinaSupDer";
                    else if (grates.Contains(x)) top = rng.Next(2) == 0 ? "PG_Rejilla" : "PG_Ventilacion";
                    else if (IsPitNeighbour(x, neighbours)) top = "PG_Peligro_FranjaSup";
                    else top = Pick(rng, ("PG_Suelo_Superficie_A", 70), ("PG_Suelo_Superficie_Remaches", 18), ("PG_Suelo_Superficie_Abollada", 12));
                    map.SetTile(new Vector3Int(x, -1, 0), T(top));
                    var under = leftOpen ? "PG_Pared_Izq" : rightOpen ? "PG_Pared_Der"
                        : Pick(rng, ("PG_Relleno_Liso", 50), ("PG_Relleno_Remaches", 32), ("PG_Relleno_Agrietado", 18));
                    map.SetTile(new Vector3Int(x, -2, 0), T(under));
                }
            }
            foreach (var (a, b) in ceilings)
                for (var x = a; x < b; x++)
                {
                    map.SetTile(new Vector3Int(x, 8, 0), T(Pick(rng, ("PG_Suelo_Inferior", 80), ("PG_Bloque_Roto", 8), ("PG_Bloque_LuzRoja", 4), ("PG_Relleno_Remaches", 8))));
                    map.SetTile(new Vector3Int(x, 9, 0), T("PG_Relleno_Oscuro"));
                }
            if (cap != null)
            {
                // Pared de inicio (x = -1): mismas celdas que el bloque anterior, de y = -1 a y = 9.
                for (var y = -2; y <= 8; y++) map.SetTile(new Vector3Int(-1, y, 0), T(y == 8 ? "PG_Relleno_Oscuro" : "PG_Pared_Der"));
                Retire(cap, old, "LevelCaps");
            }
            map.CompressBounds();
            // Sin procesar los cambios del Tilemap, el compuesto se genera (y se guarda) vacío.
            col.ProcessTilemapChanges();
            comp.GenerateGeometry();
            if (comp.pathCount == 0) throw new InvalidOperationException("El colisionador del suelo del Tilemap quedó vacío");
            BuildPalette();
            log.Add($"Tilemap: {floors.Count} tramos de suelo y {ceilings.Count} de techo ({moved} bloques sustituidos)");
        }

        static bool IsPitNeighbour(int x, List<(int x0, int x1)> floors)
        {
            // Franja de peligro a 1 tile del borde de un abismo (sección 5).
            var s5 = LevelLayout.Sectors[4];
            if (x < s5.XStart || x >= s5.XEnd) return false;
            bool F(int v) => floors.Any(f => v >= f.x0 && v < f.x1);
            return !F(x - 2) || !F(x + 2);
        }

        static string Pick(System.Random rng, params (string name, int weight)[] options)
        {
            var total = options.Sum(o => o.weight);
            var roll = rng.Next(total);
            foreach (var (name, w) in options)
            {
                if (roll < w) return name;
                roll -= w;
            }
            return options[0].name;
        }

        /// <summary>Paleta de tiles (Window > 2D > Tile Palette > Paleta_Bunker) con todos los tiles del suelo.</summary>
        static void BuildPalette()
        {
            string[] names =
            {
                "PG_Suelo_EsquinaSupIzq", "PG_Suelo_Superficie_A", "PG_Suelo_Superficie_Abollada", "PG_Suelo_Superficie_Remaches", "PG_Suelo_EsquinaSupDer",
                "PG_Pared_Izq", "PG_Relleno_Liso", "PG_Relleno_Remaches", "PG_Relleno_Agrietado", "PG_Pared_Der",
                "PG_Suelo_EsquinaInfIzq", "PG_Suelo_Inferior", "PG_Suelo_EsquinaInfDer", "PG_Relleno_Oscuro", "PG_Bloque_Roto",
                "PG_Peligro_FranjaSup", "PG_Peligro_FranjaMedia", "PG_Rejilla", "PG_Ventilacion", "PG_Bloque_LuzRoja",
                "PG_Panel_MarcoIzq", "PG_Panel_MarcoDer",
            };
            var root = new GameObject("Paleta_Bunker");
            root.AddComponent<Grid>().cellSize = new Vector3(1f, 1f, 0f);
            var layer = new GameObject("Layer1");
            layer.transform.SetParent(root.transform, false);
            var map = layer.AddComponent<Tilemap>();
            layer.AddComponent<TilemapRenderer>();
            for (var i = 0; i < names.Length; i++)
                map.SetTile(new Vector3Int(i % 5, -(i / 5), 0), T(names[i]));
            var prefab = PrefabUtility.SaveAsPrefabAsset(root, PalettePath);
            Object.DestroyImmediate(root);
            // GridPalette es la sub-asset que convierte el prefab en una paleta de la ventana Tile Palette.
            var paletteType = AppDomain.CurrentDomain.GetAssemblies().Select(a => a.GetType("UnityEditor.GridPalette")).FirstOrDefault(t => t != null);
            if (paletteType != null && AssetDatabase.LoadAllAssetsAtPath(PalettePath).All(a => a == null || a.GetType() != paletteType))
            {
                var palette = ScriptableObject.CreateInstance(paletteType);
                palette.name = "Palette Settings";
                AssetDatabase.AddObjectToAsset(palette, prefab);
                AssetDatabase.SaveAssets();
            }
        }

        // ------------------------------------------------------------------ cambio de sprite de objetos que se quedan
        static void ReskinObjects(Transform level)
        {
            foreach (var (s, path, layer, spriteName, bottom) in Reskin)
            {
                var t = Sector(level, s)?.Find(path);
                if (t == null) continue;
                var sr = t.GetComponent<SpriteRenderer>();
                var sprite = BunkerLayers.Load(layer, spriteName);
                if (sr == null || sprite == null) continue;
                var h = sr.drawMode == SpriteDrawMode.Simple ? sr.bounds.size.y : sr.size.y;
                // El objeto mantiene su transform (colisionadores y referencias); el arte va en un hijo apoyado en su base.
                var art = new GameObject("Arte");
                art.transform.SetParent(t, false);
                art.transform.localPosition = new Vector3(0f, bottom ? -h / 2f : 0f, 0f);
                var asr = art.AddComponent<SpriteRenderer>();
                asr.sprite = sprite;
                asr.sortingLayerName = sr.sortingLayerName;
                asr.sortingOrder = sr.sortingOrder;
                if (layer == "Midground") asr.color = Color.Lerp(Color.white, MidTint, 0.4f);
                // Las cápsulas conservan el SpriteRenderer original (la cinemática lo oscurece al abrirse).
                if (path.Contains("Capsula"))
                {
                    sr.sprite = sprite;
                    sr.drawMode = SpriteDrawMode.Simple;
                    t.position = new Vector3(t.position.x, -0.05f, 0f);
                    Object.DestroyImmediate(art);
                }
                else sr.enabled = false;
            }
            // Vapor de la sección 5: columna semitransparente en vez del rectángulo blanco (SteamVent sigue controlando su visibilidad).
            foreach (var sr in Sector(level, 5).GetComponentsInChildren<SpriteRenderer>(true).Where(r => r.name == "Nube"))
            {
                sr.sprite = BunkerLayers.Load("FX", "FX_VaporColumna");
                sr.drawMode = SpriteDrawMode.Simple;
                sr.color = new Color(0.86f, 0.9f, 0.95f, sr.color.a);
            }
            // Obstáculos y peligros: misma colisión, arte de la hoja del plano de juego en modo Tiled.
            for (var s = 2; s <= 5; s++)
            {
                foreach (var sr in Sector(level, s).GetComponentsInChildren<SpriteRenderer>(true))
                {
                    var n = sr.name == "Visual" ? sr.transform.parent.name : sr.name;
                    string piece = null;
                    if (n.StartsWith("Escombros") || n.StartsWith("FragmentoTecho")) piece = "PG_Bloque_Roto";
                    else if (n.StartsWith("Tuberia")) piece = "PG_Deco_TuberiaHorizontal";
                    else if (n.StartsWith("Plataforma")) piece = "PG_Suelo_Superficie_Remaches";
                    else if (n.StartsWith("HojaSuperior") || n.StartsWith("CompuertaBlindada") || n.StartsWith("PuertaAveriada_Escape")) piece = "PG_Relleno_Remaches";
                    if (piece == null) continue;
                    var size = sr.drawMode == SpriteDrawMode.Simple ? (Vector2)sr.bounds.size : sr.size;
                    sr.sprite = BunkerLayers.Load("Playground", piece);
                    sr.drawMode = SpriteDrawMode.Tiled;
                    sr.size = size;
                    sr.color = Color.white;
                }
            }
        }

        // ------------------------------------------------------------------ Midground
        static GameObject Prefab(string folder, string layerFolder, string piece, string sortingLayer, Color tint, float factor)
        {
            ProjectSetup.EnsureFolder($"{PrefabRoot}/{folder}");
            var path = $"{PrefabRoot}/{folder}/{piece}.prefab";
            var go = new GameObject(piece);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = BunkerLayers.Load(layerFolder, piece);
            sr.sortingLayerName = sortingLayer;
            sr.color = tint;
            if (Math.Abs(factor) > 0.0001f) go.AddComponent<ParallaxLayer>().Configure(factor, factor, true, Vector2.zero);
            var prefab = PrefabUtility.SaveAsPrefabAsset(go, path);
            Object.DestroyImmediate(go);
            return prefab;
        }

        static GameObject Place(GameObject prefab, Transform parent, Vector3 pos, float factor, int order)
        {
            var go = (GameObject)PrefabUtility.InstantiatePrefab(prefab, parent);
            go.transform.position = pos;
            go.GetComponent<SpriteRenderer>().sortingOrder = order;
            var parallax = go.GetComponent<ParallaxLayer>();
            if (parallax != null) parallax.Configure(factor, factor, true, Anchor(pos.x));
            return go;
        }

        static void BuildMidground(Transform mid, Transform lighting)
        {
            var cache = new Dictionary<string, GameObject>();
            var lights = Group(lighting, "Midground");
            var order = 0;
            foreach (var (s, x, piece, y, light) in Mid)
            {
                if (!cache.TryGetValue(piece, out var prefab))
                    cache[piece] = prefab = Prefab("Midground", "Midground", piece, "Background_Mid", MidTint, MidFactor);
                var sector = mid.Find($"S{s}") ?? Group(mid, $"S{s}");
                // Apoyadas: la base baja 0,2 u para quedar oculta tras el borde del suelo.
                var go = Place(prefab, sector, new Vector3(X(s, x), y == 0f ? -0.2f : y, 0f), MidFactor, order++ % 4);
                if (light) AddPieceLight(lights, go, piece);
            }
        }

        static void AddPieceLight(Transform lights, GameObject piece, string pieceName)
        {
            var sr = piece.GetComponent<SpriteRenderer>();
            var b = sr.bounds;
            var pos = pieceName.Contains("Capsula") ? new Vector3(b.center.x, b.center.y + 0.3f)
                : pieceName.Contains("Luz") ? new Vector3(b.center.x - 0.25f, b.center.y + 0.35f)
                : new Vector3(b.center.x, b.max.y - 0.5f);
            var strong = pieceName.Contains("Luz");
            var l = SectionBuilders.PointLight(lights, "Luz_" + pieceName, pos.x, pos.y, EmergencyRed, strong ? 1.1f : 0.6f, strong ? 4.5f : 2.5f);
            l.falloffIntensity = 0.75f;
            l.gameObject.AddComponent<LightFlicker>().Configure(l.intensity * 0.55f, l.intensity, strong ? 2.2f : 1.4f, 0.12f);
            // La luz acompaña a la pieza en el parallax.
            l.transform.SetParent(piece.transform, true);
        }

        // ------------------------------------------------------------------ Decoración del plano de juego
        static void BuildDeco(Transform deco)
        {
            var cache = new Dictionary<string, GameObject>();
            foreach (var (s, x, piece, y) in Deco)
            {
                if (!cache.TryGetValue(piece, out var prefab))
                    cache[piece] = prefab = Prefab("Playground", "Playground", piece, "Props", Color.white, 0f);
                var sector = deco.Find($"S{s}") ?? Group(deco, $"S{s}");
                Place(prefab, sector, new Vector3(X(s, x), y, 0f), 0f, -2);
            }
        }

        // ------------------------------------------------------------------ Foreground
        static void BuildForeground(Transform fg)
        {
            var cache = new Dictionary<string, GameObject>();
            foreach (var (s, x, piece, y, flipY) in Fg)
            {
                if (!cache.TryGetValue(piece, out var prefab))
                    cache[piece] = prefab = Prefab("Foreground", "Foreground", piece, "Foreground", ForegroundTint, ForegroundFactor);
                var sector = fg.Find($"S{s}") ?? Group(fg, $"S{s}");
                var go = Place(prefab, sector, new Vector3(X(s, x), y, 0f), ForegroundFactor, 0);
                go.GetComponent<SpriteRenderer>().flipY = flipY;
                if (piece == "FG_TuberiaRota_Goteo") AddDrip(go);
            }
        }

        /// <summary>Gota de la tubería rota: partículas pequeñas en vez de un sprite fijo.</summary>
        static void AddDrip(GameObject pipe)
        {
            var b = pipe.GetComponent<SpriteRenderer>().bounds;
            var go = new GameObject("Goteo");
            go.transform.SetParent(pipe.transform, false);
            // Boca rota: arriba a la derecha de la pieza.
            go.transform.position = new Vector3(b.max.x - 0.35f, b.max.y - 0.45f, 0f);
            var ps = go.AddComponent<ParticleSystem>();
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            var main = ps.main;
            main.duration = 3f;
            main.loop = true;
            main.startLifetime = 0.9f;
            main.startSpeed = 0f;
            main.startSize = new ParticleSystem.MinMaxCurve(0.05f, 0.08f);
            main.gravityModifier = 0.6f;
            main.startColor = new Color(0.55f, 0.66f, 0.78f, 0.9f);
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.maxParticles = 10;
            var emission = ps.emission;
            emission.rateOverTime = 1.1f;
            var shape = ps.shape;
            shape.enabled = false;
            var r = go.GetComponent<ParticleSystemRenderer>();
            r.sortingLayerName = "Foreground";
            r.sortingOrder = 1;
            r.sharedMaterial = AssetDatabase.LoadAssetAtPath<Material>("Packages/com.unity.render-pipelines.universal/Runtime/Materials/Sprite-Unlit-Default.mat");
        }

        // ------------------------------------------------------------------ Iluminación
        static void BuildLighting(Transform level, Transform lighting)
        {
            // Las luces existentes de las secciones 1 a 5 se reutilizan: se agrupan bajo Lighting.
            for (var s = 1; s <= 5; s++)
            {
                var lights = Sector(level, s).Find("Lights");
                if (lights == null) continue;
                lights.name = $"S{s}";
                lights.SetParent(lighting, true);
            }
            var global = Object.FindObjectsByType<Light2D>(FindObjectsInactive.Include, FindObjectsSortMode.None)
                .FirstOrDefault(l => l.lightType == Light2D.LightType.Global);
            if (global != null)
            {
                global.color = AmbientBlue;
                global.intensity = 0.5f;
            }
            // Todas las luces afectan a todas las capas (las añadidas después de crear las luces incluidas).
            var ids = SortingLayer.layers.Select(l => l.id).ToArray();
            foreach (var l in Object.FindObjectsByType<Light2D>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                var so = new SerializedObject(l);
                var prop = so.FindProperty("m_ApplyToSortingLayers");
                if (prop == null) continue;
                prop.arraySize = ids.Length;
                for (var i = 0; i < ids.Length; i++) prop.GetArrayElementAtIndex(i).intValue = ids[i];
                so.ApplyModifiedPropertiesWithoutUndo();
            }
        }

        // ------------------------------------------------------------------ Niebla
        static void BuildFog(Transform fog)
        {
            var sprite = BunkerLayers.Load("FX", "FX_Niebla");
            void Plane(string name, string layer, float y, float height, float factor, Color color, float opacity, float speed)
            {
                var go = new GameObject(name);
                go.transform.SetParent(fog, false);
                go.transform.position = new Vector3(_camMinX, y, 0f);
                var sr = go.AddComponent<SpriteRenderer>();
                sr.sprite = sprite;
                sr.drawMode = SpriteDrawMode.Tiled;
                var w = sprite.rect.width / sprite.pixelsPerUnit;
                sr.size = new Vector2(Mathf.Ceil(20f / w + 2f) * w, height);
                sr.sortingLayerName = layer;
                go.AddComponent<ParallaxLayer>().Configure(factor, factor, true, Anchor(_camMinX), true);
                go.AddComponent<FogLayer>().Configure(color, opacity, speed, 0.25f);
            }
            Plane("Fog_Back", "Fog_Back", 2.8f, 4f, FogBackFactor, new Color(0.5f, 0.58f, 0.74f), 0.18f, 0.12f);
            Plane("Fog_Front", "Fog_Front", 0.2f, 2.2f, FogFrontFactor, new Color(0.6f, 0.68f, 0.82f), 0.06f, -0.2f);
        }

        // ------------------------------------------------------------------ Post-procesado sutil
        static void BuildVolume(Transform level)
        {
            var profile = AssetDatabase.LoadAssetAtPath<VolumeProfile>(VolumePath);
            if (profile == null)
            {
                profile = ScriptableObject.CreateInstance<VolumeProfile>();
                AssetDatabase.CreateAsset(profile, VolumePath);
                var vignette = profile.Add<Vignette>(true);
                vignette.intensity.Override(0.24f);
                vignette.smoothness.Override(0.45f);
                vignette.color.Override(new Color(0.02f, 0.03f, 0.06f));
                var color = profile.Add<ColorAdjustments>(true);
                color.saturation.Override(-8f);
                color.colorFilter.Override(new Color(0.93f, 0.97f, 1f));
                foreach (var c in profile.components) AssetDatabase.AddObjectToAsset(c, profile);
                AssetDatabase.SaveAssets();
            }
            var go = new GameObject("PostProcesado_Bunker");
            var volume = go.AddComponent<Volume>();
            volume.isGlobal = true;
            volume.sharedProfile = profile;
            volume.priority = 1;
            var cam = Camera.main;
            if (cam != null) cam.GetComponent<UniversalAdditionalCameraData>().renderPostProcessing = true;
        }

        static void MarkVertical(Transform vertical)
        {
            // Tramos verticales y ascensor (sección 6): arte pendiente. Para activar el parallax en Y más adelante:
            // en cada ParallaxLayer, desmarcar «Bloquear Y» y dar un factor Y (normalmente igual al de X).
            var s6 = LevelLayout.Sectors[5];
            vertical.position = new Vector3(s6.XStart + SectionBuilders.S6ShaftX + SectionBuilders.S6ShaftWidth / 2f, 0f, 0f);
            Group(vertical, "Hueco_Ascensor (pendiente)").localPosition = Vector3.zero;
            Group(vertical, "Planta_Superior (pendiente)").position = new Vector3(s6.XStart + 20f, SectionBuilders.S6UpperFloorY, 0f);
        }
    }
}
