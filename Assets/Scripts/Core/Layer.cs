namespace LastDawn
{
    /// <summary>Índices de capa física del proyecto (configuradas por Last Dawn/Configurar proyecto).</summary>
    public static class Layer
    {
        public const int Player = 6;
        public const int Enemy = 7;
        public const int Ground = 8;
        public const int Hazard = 9;
        public const int PlayerAttack = 10;
        public const int Interactable = 11;
        public const int Projectile = 12;
        public const int Trigger = 13;

        public static int Mask(int layer) => 1 << layer;
    }
}
