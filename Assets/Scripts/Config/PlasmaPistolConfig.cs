using UnityEngine;

namespace LastDawn.Config
{
    /// <summary>Pistola de plasma de Alex (§14).</summary>
    [CreateAssetMenu(menuName = "Last Dawn/Config/Plasma Pistol", fileName = "PlasmaPistolConfig")]
    public class PlasmaPistolConfig : ScriptableObject
    {
        [Min(0.1f)] public float shotsPerSecond = 3f;
        [Min(0.1f)] public float projectileSpeed = 14f;
        [Min(0f)] public float damage = 10f;
        [Tooltip("Origen del disparo respecto a los pies, mirando a la derecha (u).")]
        public Vector2 muzzleOffset = new Vector2(0.75f, 1.05f);
        [Tooltip("Origen del disparo agachado: a la altura de las ratas (0,7 u) y cucarachas (0,85 u).")]
        public Vector2 crouchMuzzleOffset = new Vector2(0.75f, 0.45f);
        [Tooltip("Vida máxima de seguridad si el proyectil no sale de pantalla (s).")]
        [Min(0.1f)] public float maxLifetime = 3f;

        [Header("Apuntado (revisión nov. 2026, PROVISIONAL)")]
        [Tooltip("Tiempo que tarda en levantar el arma: el primer disparo sale cuando el arma está arriba (s). Coincide con el clip alex_aim_pistol.")]
        [Min(0f)] public float raiseTime = 0.1f;
        [Tooltip("Tras el último disparo, el arma sigue en alto este tiempo (s): disparando seguido no baja entre disparos.")]
        [Min(0f)] public float aimHoldTime = 0.45f;
        [Tooltip("Mantener la tecla de disparo sigue disparando a la cadencia normal.")]
        public bool autoFireWhileHeld = true;
    }
}
