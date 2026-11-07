using System;
using System.Collections;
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
    /// Ascensor de emergencia: arranca solo cuando los dos protagonistas están dentro, cierra su puerta,
    /// sube con sacudidas leves (sin enemigos, obstáculos ni daño) y abre las puertas arriba tras una sacudida final.
    /// Los jugadores mantienen el control dentro de la cabina.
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
                count++;
                var pos = p.transform.position;
                if (pos.x > b.min.x && pos.x < b.max.x && pos.y >= b.min.y - 0.2f && pos.y <= b.max.y) inside++;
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
            Started?.Invoke();
            yield return new WaitForSeconds(config.startDelay);

            State = ElevatorState.Rising;
            var targetY = _startY + riseHeight;
            var nextShake = Time.time + config.shakeInterval;
            while (_body.position.y < targetY)
            {
                var y = Mathf.Min(targetY, _body.position.y + config.riseSpeed * Time.fixedDeltaTime);
                _body.MovePosition(new Vector2(_body.position.x, y));
                if (Time.time >= nextShake)
                {
                    Shake(config.shakeForce);
                    nextShake = Time.time + config.shakeInterval * UnityEngine.Random.Range(0.6f, 1.4f);
                }
                yield return new WaitForFixedUpdate();
            }
            _body.MovePosition(new Vector2(_body.position.x, targetY));
            Shake(config.arrivalShakeForce);
            yield return new WaitForSeconds(config.doorOpenDelay);
            SetDoor(exitDoor, false);
            State = ElevatorState.Arrived;
            Arrived?.Invoke();
        }

        void Shake(float force)
        {
            if (impulse != null && force > 0f) impulse.GenerateImpulse(force);
        }
    }
}
