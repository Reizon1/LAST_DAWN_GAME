using UnityEditor;
using UnityEngine;

namespace LastDawn.EditorTools
{
    /// <summary>
    /// Importación de las 4 capas de arte del búnker (Assets/Art/Nivel1_Bunker/Capas). Arte en alta resolución:
    /// cada familia tiene su propio PPU para encajar con la cuadrícula del nivel (1 u) y con Alex y Eva (32 PPU, ~1,75 u).
    /// </summary>
    public static class BunkerLayers
    {
        public const string Root = "Assets/Art/Nivel1_Bunker/Capas/";

        /// <summary>Far Background: 768 px de alto = 8 u (la altura interior de las salas).</summary>
        public const float FarPPU = 96f;
        /// <summary>Midground: la cápsula de 328 px mide 3 u, como en el diseño de la sala de criostasis.</summary>
        public const float MidPPU = 110f;
        /// <summary>Playground: un tile de 170 px = 1 u (una celda del Tilemap).</summary>
        public const float PlaygroundPPU = 170f;
        /// <summary>Foreground: un poco más grande que el midground porque está más cerca de la cámara.</summary>
        public const float ForegroundPPU = 100f;
        /// <summary>Niebla: banda de 128 px = 4 u de alto.</summary>
        public const float FogPPU = 32f;

        /// <summary>
        /// Ascensor y puzle final (sección 6): cada imagen original tenía su propia escala, así que el PPU va por
        /// pieza para que mida lo que se indica (Tools/art/prepare_elevator_art.py genera las piezas).
        /// Pivote: abajo-centro las apoyadas en el suelo, arriba-centro las colgadas.
        /// </summary>
        public static readonly (string name, float ppu, SpriteAlignment pivot)[] ElevatorPieces =
        {
            ("LD_Cable_Ascensor_V3", 505f, SpriteAlignment.Center),
            ("LD_Cadena_Contrapeso_V3", 595f, SpriteAlignment.Center),
            ("LD_Soporte_Contrapeso_V3", 730f, SpriteAlignment.TopCenter),
            ("LD_Rueda_Contrapeso_V3", 859f, SpriteAlignment.Center),
            ("LD_Peso_Contrapeso_V3", 950f, SpriteAlignment.TopCenter),
            ("LD_Cable_Transmision_V3", 400f, SpriteAlignment.Center),
            ("LD_Anclaje_Puerta_V3", 1100f, SpriteAlignment.Center),
            ("LD_Ascensor_Cabina_V2", 230f, SpriteAlignment.BottomCenter),
            ("LD_Placa_Presion_V2", 1210f, SpriteAlignment.BottomCenter),
            ("LD_Palanca_V2", 930f, SpriteAlignment.BottomCenter),
            ("LD_Polea_V2", 530f, SpriteAlignment.TopCenter),
            ("LD_Contrapeso_V2", 890f, SpriteAlignment.TopCenter),
            ("LD_Puerta_Blindada_V2", 455f, SpriteAlignment.BottomCenter),
            ("PG_Ascensor_Plataforma", 1061f / 6f, SpriteAlignment.BottomCenter),   // 6 u = ancho del hueco
            ("MG_Hueco_Estructura", 1213f / 6f, SpriteAlignment.BottomCenter),      // 6 u de ancho, se repite en vertical
            ("PG_Placa_Arriba", 277f, SpriteAlignment.BottomCenter),                // 1,7 u de ancho
            ("PG_Placa_Pulsada", 277f, SpriteAlignment.BottomCenter),
            ("PG_Palanca_Reposo", 394f, SpriteAlignment.BottomCenter),              // 1,5 u de alto
            ("PG_Palanca_Activa", 394f, SpriteAlignment.BottomCenter),
            ("PG_Polea", 245f, SpriteAlignment.TopCenter),                          // 1,3 u de ancho
            ("PG_Contrapeso", 245f, SpriteAlignment.TopCenter),                     // 1,1 u de alto
            ("PG_Cadena_Vertical", 200f, SpriteAlignment.Center),                   // eslabones de 0,1 u, modo Tiled; centrada (se estira entre dos puntos)
            ("PG_Puerta_Cerrada", 133f, SpriteAlignment.BottomCenter),              // 3,6 u de alto (2 veces un personaje)
            ("PG_Puerta_Abriendo", 133f, SpriteAlignment.BottomCenter),
            ("PG_Puerta_Abierta", 133f, SpriteAlignment.BottomCenter),
            ("PG_Cadena_Horizontal", 200f, SpriteAlignment.Center),
            ("PG_Bloque_Poleas", 200f, SpriteAlignment.Center),
            ("PG_Gancho", 200f, SpriteAlignment.TopCenter),
            ("PG_Cable_Tenso", 200f, SpriteAlignment.Center),
            ("FG_Tuberias_Codo", 110f, SpriteAlignment.Center),
            ("FG_Cables_Colgantes", 110f, SpriteAlignment.TopCenter),
            ("FG_Viga_Cruz", 110f, SpriteAlignment.TopCenter),
            ("FG_Lampara_Jaula", 110f, SpriteAlignment.Center),
            ("FG_Caja_Electrica", 110f, SpriteAlignment.Center),
        };

        static bool TryElevatorPiece(string path, out float ppu, out SpriteAlignment pivot)
        {
            ppu = FogPPU;
            pivot = SpriteAlignment.Center;
            if (!path.Contains("/Ascensor/")) return false;
            var name = System.IO.Path.GetFileNameWithoutExtension(path);
            foreach (var p in ElevatorPieces)
                if (p.name == name)
                {
                    ppu = p.ppu;
                    pivot = p.pivot;
                    return true;
                }
            return false;
        }

        public static float PpuFor(string path)
        {
            if (TryElevatorPiece(path, out var elevatorPpu, out _)) return elevatorPpu;
            if (path.Contains("/FarBackground/")) return FarPPU;
            if (path.Contains("/Midground/")) return MidPPU;
            if (path.Contains("/Playground/")) return PlaygroundPPU;
            if (path.Contains("/Foreground/")) return ForegroundPPU;
            return FogPPU;
        }

        /// <summary>Pivote según lo que representa la pieza: apoyada en el suelo, colgada del techo o centrada.</summary>
        public static SpriteAlignment PivotFor(string path)
        {
            if (TryElevatorPiece(path, out _, out var elevatorPivot)) return elevatorPivot;
            var name = System.IO.Path.GetFileNameWithoutExtension(path);
            if (path.Contains("/Playground/") || path.Contains("/FarBackground/") || path.Contains("/FX/")) return SpriteAlignment.Center;
            string[] standing = { "Capsula", "Maquina", "Consola", "Escritorio", "Casillero", "Columna", "Tuberias_Valvulas", "TuberiaRota" };
            foreach (var s in standing)
                if (name.Contains(s)) return SpriteAlignment.BottomCenter;
            string[] hanging = { "Colgante", "Cadena", "Cable", "Viga", "Soporte", "TuberiaLarga" };
            foreach (var h in hanging)
                if (name.Contains(h)) return SpriteAlignment.TopCenter;
            return SpriteAlignment.Center;
        }

        public static void ApplyImportSettings(TextureImporter importer, string path)
        {
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spritePixelsPerUnit = PpuFor(path);
            importer.filterMode = FilterMode.Point;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.mipmapEnabled = false;
            importer.alphaIsTransparency = true;
            importer.maxTextureSize = path.Contains("/LD_") ? 4096 : 2048;
            // La tira lejana y la niebla se repiten en horizontal; la estructura del hueco y las cadenas, en vertical.
            var repeats = path.Contains("/FarBackground/") || path.Contains("/FX/") || path.Contains("Hueco_Estructura") ||
                          path.Contains("Cadena_Vertical") || path.Contains("LD_Cadena_Contrapeso_V3") || path.Contains("LD_Cable_Ascensor_V3");
            importer.wrapMode = repeats ? TextureWrapMode.Repeat : TextureWrapMode.Clamp;
            var settings = new TextureImporterSettings();
            importer.ReadTextureSettings(settings);
            settings.spriteMeshType = SpriteMeshType.FullRect;
            settings.spriteAlignment = (int)PivotFor(path);
            settings.spriteExtrude = 0;
            importer.SetTextureSettings(settings);
        }

        /// <summary>Reaplica los ajustes a todas las piezas (si se cambia un PPU o un pivote).</summary>
        [MenuItem("Last Dawn/Arte/Reimportar capas del búnker")]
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
            return $"Capas del búnker reimportadas: {guids.Length}";
        }

        public static Sprite Load(string layer, string name) =>
            AssetDatabase.LoadAssetAtPath<Sprite>($"{Root}{layer}/{name}.png");
    }
}
