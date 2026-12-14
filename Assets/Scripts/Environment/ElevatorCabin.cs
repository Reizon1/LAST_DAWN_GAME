using System;
using System.Collections;
using System.Collections.Generic;
using LastDawn.Config;
using LastDawn.Player;
using Unity.Cinemachine;
using UnityEngine;

namespace LastDawn.Environment
{
    public enum ElevatorState
    {
        WaitingAtBottom,
        Starting,
        Rising,
        Arrived
    }

    /// <summary>
    /// Ascensor de emergencia: espera a los dos protagonistas apoyados dentro, cierra la entrada,
    /// acelera y frena con suavidad, y abre la salida al llegar. Durante el trayecto permanecen de pie;
    /// el control vuelve al abrirse la salida.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D))]
    public class ElevatorCabin : MonoBehaviour
    {
        [SerializeField] ElevatorConfig config;
        [SerializeField] BoxCollider2D interior;
        [SerializeField] Collider2D entryDoor;
        [SerializeField] Collider2D exitDoor;
        [SerializeField] float riseHeight = 14f;
        [SerializeField] CinemachineImpulseSource impulse;

        Rigidbody2D _body;
        float _startY;
        readonly List<PlayerMotor> _riders = new List<PlayerMotor>(2);

        public ElevatorState State { get; private set; } = ElevatorState.WaitingAtBottom;
        public event Action Started;
        public event Action Arrived;
        public float RiseHeight => riseHeight;
        public BoxCollider2D Interior => interior;

        public void Configure(ElevatorConfig elevatorConfig, BoxCollider2D interiorArea, Collider2D entry, Collider2D exit,
            float height, CinemachineImpulseSource impulseSource)
        {
            config = elevatorConfig;
            interior = interiorArea;
            entryDoor = entry;
            exitDoor = exit;
            riseHeight = height;
            impulse = impulseSource;
        }

        void Awake()
        {
            _body = GetComponent<Rigidbody2D>();
            _body.bodyType = RigidbodyType2D.Kinematic;
            _body.useFullKinematicContacts = true;
            _body.interpolation = RigidbodyInterpolation2D.Interpolate;
            _startY = _body.position.y;
            if (interior != null) interior.isTrigger = true;
            SetDoor(entryDoor, false);
            SetDoor(exitDoor, true);
        }

        static void SetDoor(Collider2D door, bool closed)
        {
            if (door == null) return;
            door.enabled = closed;
            var sr = door.GetComponent<SpriteRenderer>();
            if (sr != null) sr.enabled = closed;
        }

        /// <summary>True si los dos protagonistas están dentro de la cabina.</summary>
        public bool BothInside()
        {
            if (interior == null) return false;
            var b = interior.bounds;
            var count = 0;
            var inside = 0;
            foreach (var p in PlayerMotor.Active)
            {
                if (p == null || !p.isActiveAndEnabled) continue;
                count++;
                var pos = p.transform.position;
                if (pos.x > b.min.x && pos.x < b.max.x && pos.y >= b.min.y - 0.2f && pos.y <= b.max.y && p.IsGrounded) inside++;
            }
            return count >= 2 && inside == count;
        }

        void FixedUpdate()
        {
            if (State == ElevatorState.WaitingAtBottom && config != null && BothInside())
                StartCoroutine(Ride());
        }

        IEnumerator Ride()
        {
            State = ElevatorState.Starting;
            SetDoor(entryDoor, true);
            CaptureRiders();
            Started?.Invoke();
            yield return new WaitForSeconds(config.startDelay);

            State = ElevatorState.Rising;
            var targetY = _startY + riseHeight;
            var duration = Mathf.Abs(riseHeight) / Mathf.Max(0.1f, config.riseSpeed);
            var elapsed = 0f;
            Shake(config.shakeForce);
            while (elapsed < duration)
            {
                elapsed = Mathf.Min(duration, elapsed + Time.fixedDeltaTime);
                var progress = elapsed / duration;
                var eased = progress * progress * (3f - 2f * progress);
                _body.MovePosition(new Vector2(_body.position.x, Mathf.Lerp(_startY, targetY, eased)));
                yield return new WaitForFixedUpdate();
            }
            _body.MovePosition(new Vector2(_body.position.x, targetY));
            Shake(config.arrivalShakeForce);
            yield return new WaitForSeconds(config.doorOpenDelay);
            SetDoor(exitDoor, false);
            ReleaseRiders();
            State = ElevatorState.Arrived;
            Arrived?.Invoke();
        }

        void CaptureRiders()
        {
            foreach (var p in PlayerMotor.Active)
            {
                if (p == null || !p.isActiveAndEnabled) continue;
                _riders.Add(p);
                p.SetControlLocked(true);
                p.SetRideSupport(_body);
                if (p.Body != null) p.Body.linearVelocity = new Vector2(0f, p.Body.linearVelocity.y);
            }
        }

        void ReleaseRiders()
        {
            foreach (var p in _riders)
            {
                if (p == null) continue;
                p.SetRideSupport(null);
                p.SetControlLocked(false);
            }
            _riders.Clear();
        }

        void OnDisable() => ReleaseRiders();

        void Shake(float force)
        {
            if (impulse != null && force > 0f) impulse.GenerateImpulse(force);
        }
    }
}
