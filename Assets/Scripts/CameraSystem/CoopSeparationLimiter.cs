using LastDawn.Config;
using LastDawn.Player;
using UnityEngine;

namespace LastDawn.CameraSystem
{
    /// <summary>
    /// Impide que los jugadores se separen más que el ancho utilizable de la pantalla.
    /// El que va delante se detiene y el que queda atrás no puede retroceder más; nunca mata ni teletransporta.
    /// </summary>
    [DefaultExecutionOrder(-50)]
    public class CoopSeparationLimiter : MonoBehaviour
    {
        [SerializeField] CameraConfig config;
        [SerializeField] PlayerMotor alex;
        [SerializeField] PlayerMotor eva;

        public void Configure(CameraConfig cameraConfig, PlayerMotor alexMotor, PlayerMotor evaMotor)
        {
            config = cameraConfig;
            alex = alexMotor;
            eva = evaMotor;
        }

        public float CurrentSeparation =>
            alex != null && eva != null ? Mathf.Abs(alex.transform.position.x - eva.transform.position.x) : 0f;

        void FixedUpdate()
        {
            if (config == null || alex == null || eva == null) return;
            var max = config.MaxSeparation;
            var ax = alex.Body.position.x;
            var ex = eva.Body.position.x;
            var room = Mathf.Max(0f, max - Mathf.Abs(ax - ex));
            // Si los dos se alejan a la vez, cada uno solo puede usar la mitad del margen restante.
            var alexAway = (ax - ex) * alex.Velocity.x > 0f;
            var evaAway = (ex - ax) * eva.Velocity.x > 0f;
            var alexShare = evaAway ? 0.5f : 1f;
            var evaShare = alexAway ? 0.5f : 1f;
            alex.SetHorizontalLimits(Limits(ax, ex, room * alexShare, max));
            eva.SetHorizontalLimits(Limits(ex, ax, room * evaShare, max));
        }

        /// <summary>Límites de un jugador en x: hacia el compañero, sin límite útil; alejándose, solo su parte del margen.</summary>
        static (float min, float max) Limits(float self, float other, float room, float maxSeparation)
        {
            return self >= other
                ? (other - maxSeparation, self + room)
                : (self - room, other + maxSeparation);
        }

        void OnDisable()
        {
            if (alex != null) alex.SetHorizontalLimits(float.NegativeInfinity, float.PositiveInfinity);
            if (eva != null) eva.SetHorizontalLimits(float.NegativeInfinity, float.PositiveInfinity);
        }
    }
}
