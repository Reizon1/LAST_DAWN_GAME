namespace LastDawn.EditorTools.Builders
{
    /// <summary>
    /// Distribución horizontal de los 6 sectores (blockout). Solo la sección 1 tiene medidas en los documentos
    /// (18×8 u); el resto son propuestas anotadas en Docs/REGISTRO_DECISIONES.md.
    /// El suelo base está en y = 0.
    /// </summary>
    public static class LevelLayout
    {
        public readonly struct Sector
        {
            public readonly int Number;
            public readonly string Name;
            public readonly float XStart;
            public readonly float Width;
            public readonly float Height;

            public Sector(int number, string name, float xStart, float width, float height)
            {
                Number = number;
                Name = name;
                XStart = xStart;
                Width = width;
                Height = height;
            }

            public float XEnd => XStart + Width;
            public string ObjectName => $"Sector_{Number}_{Name}";
        }

        public const float FloorThickness = 1f;
        public const float WallThickness = 1f;

        public static readonly Sector[] Sectors =
        {
            new Sector(1, "Criostasis", 0f, 18f, 8f),
            new Sector(2, "InstalacionesDanadas", 18f, 64f, 8f),
            new Sector(3, "PrimerContacto", 82f, 72f, 8f),
            new Sector(4, "SistemasSeguridad", 154f, 26f, 8f),
            new Sector(5, "Colapso", 180f, 72f, 8f),
            new Sector(6, "SalidaSuperficie", 252f, 40f, 8f),
        };

        public static float LevelEnd => Sectors[Sectors.Length - 1].XEnd;

        /// <summary>Límite derecho del mundo (incluye el exterior visible tras la puerta blindada).</summary>
        public static float WorldEnd => Sectors[Sectors.Length - 1].XStart + SectionBuilders.S6ExteriorEnd + 1f;

        /// <summary>Posición inicial de cada protagonista: delante de su cápsula.</summary>
        public const float AlexSpawnX = 7f;
        public const float EvaSpawnX = 11f;
    }
}
