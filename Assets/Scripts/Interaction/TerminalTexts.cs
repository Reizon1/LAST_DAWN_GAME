namespace LastDawn.Interaction
{
    /// <summary>Textos de las terminales del nivel 1.</summary>
    public static class TerminalTexts
    {
        public const string Project =
            "PROYECTO DE PRESERVACIÓN HUMANA\n" +
            "Estado de criostasis: INTERRUMPIDO\n" +
            "Tiempo transcurrido: 10 años\n" +
            "Sistemas críticos: DAÑADOS\n" +
            "Comunicaciones: SIN CONEXIÓN";

        // Avisos del mecanismo de contrapeso de la puerta blindada (sección 6).
        public const string LeverLocked = "La palanca no cede: el contrapeso debe estabilizarse desde la placa de presión.";
        public const string CounterweightLatched = "Contrapeso enclavado. Eva puede dejar la placa. ¡Los dos a la puerta!";
        public const string DoorClosingWarning = "¡La puerta va a cerrarse!";
        public const string DoorClosed = "La puerta se ha cerrado. El mecanismo vuelve a su posición inicial.";
    }
}
