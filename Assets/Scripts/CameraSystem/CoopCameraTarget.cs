using LastDawn.Config;
using UnityEngine;

namespace LastDawn.CameraSystem
{
    /// <summary>
    /// Punto que sigue la cámara compartida: punto medio de los dos jugadores, desplazado hacia el que va
    /// delante sin sacar a ninguno de la zona utilizable de la pantalla.
    /// </summary>
    [DefaultExecutionOrder(100)]
    public class CoopCameraTarget : MonoBehaviour
    {
        [SerializeField] CameraConfig config;
        [SerializeField] Transform alex;
        [SerializeField] Transform eva;

        public void Configure(CameraConfig cameraConfig, Transform alexTransform, Transform evaTransform)
        {
            config = cameraConfig;
            alex = alexTransform;
            eva = evaTransform;
            Snap();
        }

        public void Snap() => transform.position = ComputeTarget();

        void LateUpdate() => transform.position = ComputeTarget();

        public Vector3 ComputeTarget()
        {
            if (config == null || alex == null || eva == null) return transform.position;
            var a = alex.position;
            var e = eva.position;
            var mid = (a + e) * 0.5f;
            var half = Mathf.Abs(a.x - e.x) * 0.5f;
            // Margen restante antes de que el que va detrás toque el borde: el sesgo nunca lo saca de pantalla.
            var room = Mathf.Max(0f, config.UsableHalfWidth - half);
            var bias = Mathf.Approximately(a.x, e.x) ? 0f : Mathf.Min(config.leaderBias, room);
            // El nivel avanza hacia la derecha: el que va delante es el de mayor x.
            var y = config.lockVertical ? config.fixedY : mid.y + config.verticalOffset;
            return new Vector3(mid.x + bias, y, transform.position.z);
        }
    }
}
