using LastDawn.Player;
using Unity.Cinemachine;
using UnityEngine;

namespace LastDawn.CameraSystem
{
    /// <summary>
    /// Encuadre fijo: mientras los dos protagonistas están dentro de la zona, se activa una cámara de
    /// Cinemachine con más prioridad (puzles de las secciones 4 y 6 y ascensor).
    /// </summary>
    [RequireComponent(typeof(BoxCollider2D))]
    public class CameraZone : MonoBehaviour
    {
        public const int ActivePriority = 30;

        [SerializeField] CinemachineCamera zoneCamera;

        BoxCollider2D _area;

        public bool IsActive { get; private set; }
        public CinemachineCamera ZoneCamera => zoneCamera;

        public void Configure(CinemachineCamera cam) => zoneCamera = cam;

        void Awake()
        {
            _area = GetComponent<BoxCollider2D>();
            _area.isTrigger = true;
            if (zoneCamera != null) zoneCamera.Priority = 0;
        }

        void LateUpdate()
        {
            var bounds = _area.bounds;
            var count = 0;
            var inside = 0;
            foreach (var p in PlayerMotor.Active)
            {
                count++;
                var pos = p.transform.position;
                if (pos.x >= bounds.min.x && pos.x <= bounds.max.x && pos.y >= bounds.min.y - 0.1f && pos.y <= bounds.max.y) inside++;
            }
            var active = count >= 2 && inside == count;
            if (active == IsActive) return;
            IsActive = active;
            if (zoneCamera != null) zoneCamera.Priority = active ? ActivePriority : 0;
        }
    }
}
