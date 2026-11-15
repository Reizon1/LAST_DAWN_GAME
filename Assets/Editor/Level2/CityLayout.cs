namespace LastDawn.EditorTools.Level2
{
    /// <summary>
    /// Distribución del Nivel 2 (el documento deja PENDIENTES las dimensiones: estas son las de esta implementación).
    /// Recorrido lateral de izquierda a derecha. La calle está en y = 0; la autopista elevada (sector 5) en y = 7.
    /// Saltos de referencia: altura 2,5 u; distancia ~4,5 u corriendo y ~2,5 u caminando.
    /// </summary>
    public static class CityLayout
    {
        public const float WorldStart = -2f;
        public const float WorldEnd = 626f;
        public const float StreetY = 0f;
        public const float DeckY = 7f;
        public const float WorldFloor = -12f;
        public const float CameraBottom = -4f;
        public const float CameraTop = 26f;

        public const float AlexSpawnX = 2.5f;
        public const float EvaSpawnX = 4.5f;

        public readonly struct Sector
        {
            public readonly string Name;
            public readonly float XStart, XEnd;
            public Sector(string name, float x0, float x1) { Name = name; XStart = x0; XEnd = x1; }
            public float Center => (XStart + XEnd) * 0.5f;
        }

        public static readonly Sector[] Sectors =
        {
            new Sector("La superficie", 0f, 80f),
            new Sector("Calles abandonadas", 80f, 182f),
            new Sector("Distrito destruido", 182f, 356f),
            new Sector("Acceso a la autopista", 356f, 478f),
            new Sector("Autopista destruida", 478f, 598f),
            new Sector("Alfa", 598f, WorldEnd),
        };

        public static string SectorName(int i) => $"Sector_{i + 1}_{Sectors[i].Name.Replace(' ', '_')}";

        // Sector 6: arena del jefe.
        public const float ArenaMinX = 599f;
        public const float ArenaMaxX = 625f;
        public const float AlphaX = 618f;
    }
}
