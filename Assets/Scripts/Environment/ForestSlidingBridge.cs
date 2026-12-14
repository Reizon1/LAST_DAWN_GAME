using System;
using LastDawn.Config;
using LastDawn.Player;
using UnityEngine;

namespace LastDawn.Environment
{
    /// <summary>
    /// Puente deslizante cooperativo del Nivel 3. Sale del emisor mientras un jugador mantiene la placa, se alinea
    /// con el receptor y el otro jugador lo bloquea con el seguro (<see cref="ForestBridgeLatch"/>); bloqueado ya no
    /// se mueve. Si la placa se suelta antes del seguro: con alguien encima el puente se detiene donde está (nadie cae
    /// por el movimiento); vacío, se retira al emisor, y vuelve a salir en cuanto alguien pisa la placa otra vez.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D))]
    public sealed class ForestSlidingBridge : MonoBehaviour
    {
        public enum State
        {
            Desconectado,
            PlacaActivada,
            Desplazandose,
            Detenido,
            Retirandose,
            Alineado,
            Bloqueado,
            Completado
        }

        [SerializeField] ForestPressurePlate plate;
        [Tooltip("Posición x del puente recogido dentro del emisor.")]
        [SerializeField] float retractedX;
        [Tooltip("Posición x del puente desplegado y alineado con el receptor.")]
        [SerializeField] float extendedX;
        [SerializeField, Min(0.1f)] float speed = 2.4f;
        [SerializeField] ForestMechanismConfig config;
        [Tooltip("x a partir de la cual un jugador ha terminado de cruzar (lado del receptor).")]
        [SerializeField] float crossedX = float.PositiveInfinity;

        Rigidbody2D _body;
        BoxCollider2D _deck;
        readonly Collider2D[] _hits = new Collider2D[4];

        public State Current { get; private set; } = State.Desconectado;
        public bool IsExtended => Mathf.Abs(_Position - extendedX) <= Tolerance;
        public bool IsLatched => Current == State.Bloqueado || Current == State.Completado;
        public float ExtendedX => extendedX;
        public float RetractedX => retractedX;
        public event Action<State> StateChanged;

        float _Position => _body != null ? _body.position.x : transform.position.x;
        float Tolerance => config != null ? config.bridgeAlignTolerance : 0.04f;

        public void Configure(ForestPressurePlate pressurePlate, float storedX, float deployedX, float unitsPerSecond)
        {
            plate = pressurePlate;
            retractedX = storedX;
            extendedX = deployedX;
            speed = Mathf.Max(0.1f, unitsPerSecond);
        }

        public void Configure(ForestPressurePlate pressurePlate, float storedX, float deployedX,
            ForestMechanismConfig mechanismConfig, float finishX)
        {
            config = mechanismConfig;
            crossedX = finishX;
            Configure(pressurePlate, storedX, deployedX, mechanismConfig != null ? mechanismConfig.bridgeExtendSpeed : 2.4f);
        }

        void Awake()
        {
            _body = GetComponent<Rigidbody2D>();
            _body.bodyType = RigidbodyType2D.Kinematic;
            _body.freezeRotation = true;
            _body.interpolation = RigidbodyInterpolation2D.Interpolate;
            _deck = GetComponent<BoxCollider2D>();
        }

        void FixedUpdate()
        {
            if (IsLatched)
            {
                // Bloqueado: fijo en la posición del receptor pase lo que pase con la placa.
                if (!Mathf.Approximately(_body.position.x, extendedX))
                    _body.MovePosition(new Vector2(extendedX, _body.position.y));
                if (Current == State.Bloqueado && BothCrossed()) SetState(State.Completado);
                return;
            }

            var pressed = plate != null && plate.IsPressed;
            var x = _body.position.x;
            float target;
            float rate;
            State next;
            if (pressed)
            {
                target = extendedX;
                rate = config != null ? config.bridgeExtendSpeed : speed;
                next = IsExtended ? State.Alineado
                    : Current == State.Desconectado ? State.PlacaActivada : State.Desplazandose;
            }
            else if (Occupied())
            {
                // Placa suelta con alguien encima: el puente no se mueve para no tirar a nadie al ácido.
                target = x;
                rate = 0f;
                next = IsExtended ? State.Alineado : State.Detenido;
            }
            else
            {
                target = retractedX;
                rate = config != null ? config.bridgeRetractSpeed : speed;
                next = Mathf.Abs(x - retractedX) <= Tolerance ? State.Desconectado
                    : IsExtended ? State.Alineado : State.Retirandose;
                // Alineado y sin nadie encima: empieza a retirarse en el mismo paso.
                if (next == State.Alineado) next = State.Retirandose;
            }

            if (rate > 0f)
                _body.MovePosition(new Vector2(Mathf.MoveTowards(x, target, rate * Time.fixedDeltaTime), _body.position.y));
            SetState(next);
        }

        /// <summary>El seguro solo engancha con el puente alineado con el receptor.</summary>
        public bool TryLatch()
        {
            if (IsLatched) return true;
            if (!IsExtended) return false;
            _body.position = new Vector2(extendedX, _body.position.y);
            SetState(State.Bloqueado);
            return true;
        }

        bool Occupied()
        {
            if (_deck == null) return false;
            var b = _deck.bounds;
            var filter = new ContactFilter2D { useLayerMask = true, layerMask = 1 << LastDawn.Layer.Player, useTriggers = false };
            var count = Physics2D.OverlapBox(new Vector2(b.center.x, b.max.y + 0.15f), new Vector2(b.size.x, 0.3f), 0f, filter, _hits);
            for (var i = 0; i < count; i++)
                if (_hits[i] != null && _hits[i].GetComponentInParent<PlayerMotor>() != null) return true;
            return false;
        }

        bool BothCrossed()
        {
            var n = 0;
            foreach (var p in PlayerMotor.Active)
                if (p != null && p.transform.position.x >= crossedX) n++;
            return n >= 2;
        }

        void SetState(State next)
        {
            if (next == Current) return;
            Current = next;
            StateChanged?.Invoke(next);
        }
    }
}
