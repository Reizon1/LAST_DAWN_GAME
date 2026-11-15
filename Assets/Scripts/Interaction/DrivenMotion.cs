using UnityEngine;

namespace LastDawn.Interaction
{
    /// <summary>
    /// Movimiento guiado por un progreso de 0 a 1: desplazamiento por puntos (el automóvil avanza y cae al socavón) y/o
    /// giro alrededor de su pivote (la rampa metálica baja hasta apoyarse). Se ajusta a la rejilla de píxeles al moverse.
    /// </summary>
    public class DrivenMotion : MonoBehaviour, IDrivenByProgress
    {
        [Tooltip("Desplazamientos locales acumulados en cada tramo (el primero es la posición inicial, 0).")]
        [SerializeField] Vector2[] waypoints = { Vector2.zero };
        [Tooltip("Giro en grados al inicio y al final (rampa).")]
        [SerializeField] float angleStart, angleEnd;
        [Tooltip("Rejilla de ajuste (PPU de la cámara). 0 = sin ajuste.")]
        [SerializeField] float pixelsPerUnit = 32f;

        Vector3 _origin;
        bool _hasOrigin;

        public float LastDeltaX { get; private set; }
        public float Progress { get; private set; }

        public void Configure(Vector2[] path, float startAngle, float endAngle)
        {
            waypoints = path;
            angleStart = startAngle;
            angleEnd = endAngle;
        }

        void EnsureOrigin()
        {
            if (_hasOrigin) return;
            _origin = transform.localPosition;
            _hasOrigin = true;
        }

        public void SetProgress(float t)
        {
            EnsureOrigin();
            Progress = Mathf.Clamp01(t);
            var before = transform.position.x;
            var offset = Sample(Progress);
            var p = _origin + (Vector3)offset;
            if (pixelsPerUnit > 0f)
            {
                p.x = Mathf.Round(p.x * pixelsPerUnit) / pixelsPerUnit;
                p.y = Mathf.Round(p.y * pixelsPerUnit) / pixelsPerUnit;
            }
            transform.localPosition = p;
            if (!Mathf.Approximately(angleStart, angleEnd) || !Mathf.Approximately(angleStart, 0f))
                transform.localRotation = Quaternion.Euler(0f, 0f, Mathf.Lerp(angleStart, angleEnd, Ease(Progress)));
            LastDeltaX = transform.position.x - before;
        }

        static float Ease(float t) => t * t * (3f - 2f * t);

        Vector2 Sample(float t)
        {
            if (waypoints == null || waypoints.Length < 2) return Vector2.zero;
            var segments = waypoints.Length - 1;
            var f = t * segments;
            var i = Mathf.Min(segments - 1, Mathf.FloorToInt(f));
            return Vector2.Lerp(waypoints[i], waypoints[i + 1], f - i);
        }
    }
}
