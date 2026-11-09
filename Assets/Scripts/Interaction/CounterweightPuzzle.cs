using System;
using System.Collections.Generic;
using LastDawn.Config;
using LastDawn.Environment;
using LastDawn.Player;
using UnityEngine;

namespace LastDawn.Interaction
{
    /// <summary>Estados del mecanismo de contrapeso de la puerta blindada.</summary>
    public enum CounterweightState
    {
        /// <summary>Nadie en la placa: el contrapeso descansa y la palanca está bloqueada.</summary>
        Idle,
        /// <summary>Eva mantiene la placa: el contrapeso se alinea; cuando termina, Alex puede bajar la palanca.</summary>
        PlatePressed,
        /// <summary>Palanca bajada: las cadenas se tensan antes de que la puerta empiece a subir.</summary>
        LeverPulled,
        /// <summary>La puerta sube. Si Eva suelta la placa, el mecanismo cede y la puerta se cierra.</summary>
        DoorOpening,
        /// <summary>Puerta abierta y bloqueada: ventana de escape con aviso antes del cierre.</summary>
        DoorOpen,
        /// <summary>La puerta baja; al cerrarse, el mecanismo vuelve al estado inicial.</summary>
        DoorClosing,
        /// <summary>Los dos han atravesado la puerta: puzle terminado (la puerta queda abierta).</summary>
        Completed
    }

    /// <summary>
    /// Puzle cooperativo final (sección 6) con un papel distinto para cada protagonista:
    ///   1. Eva se coloca sobre la placa de presión y la mantiene: el contrapeso se alinea.
    ///   2. Alex mantiene «interactuar» en la palanca (solo cede con la placa pulsada y el contrapeso alineado).
    ///   3. La puerta sube mientras Eva siga en la placa; si la suelta antes, la puerta se cierra.
    ///   4. Abierta del todo, queda bloqueada durante la ventana de escape; si no la atraviesan los dos, se cierra
    ///      y el mecanismo vuelve al inicio, listo para repetirse.
    /// La lógica avanza en <see cref="Tick"/> (pública para pruebas deterministas). Las cifras están en
    /// <see cref="CounterweightPuzzleConfig"/>; el arte y el sonido escuchan los eventos sin afectar a la lógica.
    /// </summary>
    public class CounterweightPuzzle : MonoBehaviour, IProgressSource, ICompletionSource
    {
        [SerializeField] CounterweightPuzzleConfig config;

        [Header("Placa de presión")]
        [Tooltip("Centro de la placa a ras de suelo.")]
        [SerializeField] Transform plate;
        [Tooltip("Quién puede activar la placa (por diseño, Eva).")]
        [SerializeField] InteractorFilter plateFilter = InteractorFilter.EvaOnly;

        [Header("Palanca")]
        [Tooltip("Interactuable de la palanca (por diseño, solo Alex).")]
        [SerializeField] Interactable lever;

        [Header("Puerta")]
        [SerializeField] BlastDoor door;
        [Tooltip("Borde izquierdo (interior) y derecho (exterior) del hueco de la puerta, en x del mundo.")]
        [SerializeField] float doorLeftX;
        [SerializeField] float doorRightX;
        [Tooltip("Altura del suelo junto a la puerta (para devolver a quien se quede fuera al cerrarse).")]
        [SerializeField] float floorY;

        float _plateLostTimer;
        float _closedTimer;
        float _beepTimer;
        bool _warned;
        readonly HashSet<PlayerMotor> _escaped = new HashSet<PlayerMotor>();

        public CounterweightState State { get; private set; } = CounterweightState.Idle;
        /// <summary>Segundos en el estado actual.</summary>
        public float StateTime { get; private set; }
        /// <summary>Placa pulsada (con el margen de <c>plateReleaseGrace</c>).</summary>
        public bool PlateHeld { get; private set; }
        /// <summary>Alineación del contrapeso (0..1). Con 1, la palanca cede.</summary>
        public float Alignment { get; private set; }
        /// <summary>Recorrido de la palanca mientras Alex la mantiene (0..1).</summary>
        public float LeverProgress { get; private set; }
        /// <summary>Apertura de la puerta (0..1).</summary>
        public float DoorOpenness { get; private set; }
        /// <summary>Segundos que quedan de la ventana de escape.</summary>
        public float EscapeRemaining { get; private set; }
        public bool IsComplete => State == CounterweightState.Completed;
        public bool LeverReady => State == CounterweightState.PlatePressed && Alignment >= 1f;
        public bool InWarning => State == CounterweightState.DoorOpen && EscapeRemaining <= Cfg.closeWarningTime;
        public CounterweightPuzzleConfig Config => config;
        public InteractorFilter PlateFilter => plateFilter;
        public Transform Plate => plate;
        public Interactable Lever => lever;
        public BlastDoor Door => door;
        public float DoorLeftX => doorLeftX;
        public float DoorRightX => doorRightX;
        /// <summary>A partir de esta x un personaje ha atravesado la puerta.</summary>
        public float EscapeLineX => doorRightX - Cfg.escapeDepth;

        public event Action<CounterweightState> StateChanged;
        public event Action<bool> PlateChanged;
        /// <summary>Alex ha intentado bajar la palanca sin la placa pulsada o sin el contrapeso alineado.</summary>
        public event Action LeverDenied;
        /// <summary>Empieza el aviso de cierre de la puerta.</summary>
        public event Action CloseWarningStarted;
        /// <summary>Cada pitido del aviso de cierre.</summary>
        public event Action WarningBeep;
        /// <summary>Al cerrarse la puerta había alguien en el hueco o fuera: se le devuelve al interior.</summary>
        public event Action PlayersReturned;
        public event Action Completed;

        CounterweightPuzzleConfig Cfg => config != null ? config : _fallback ??= ScriptableObject.CreateInstance<CounterweightPuzzleConfig>();
        CounterweightPuzzleConfig _fallback;

        public void Configure(CounterweightPuzzleConfig puzzleConfig, Transform plateCenter, Interactable leverInteractable,
            BlastDoor blastDoor, float doorLeft, float doorRight, float groundY)
        {
            config = puzzleConfig;
            plate = plateCenter;
            lever = leverInteractable;
            door = blastDoor;
            doorLeftX = doorLeft;
            doorRightX = doorRight;
            floorY = groundY;
        }

        /// <summary>Cambia los tiempos (pruebas con una copia del asset, sin tocar el original). Reinicia el mecanismo.</summary>
        public void SetConfig(CounterweightPuzzleConfig puzzleConfig)
        {
            config = puzzleConfig;
            ResetPuzzle();
        }

        void OnEnable()
        {
            if (lever != null) lever.Interacted += OnLeverPressed;
            ResetPuzzle();
        }

        void OnDisable()
        {
            if (lever != null) lever.Interacted -= OnLeverPressed;
            // Una interrupción (desactivar el objeto, recargar) nunca deja el mecanismo a medias.
            ResetPuzzle();
        }

        void OnDestroy()
        {
            if (_fallback != null) Destroy(_fallback);
        }

        void Update() => Tick(Time.deltaTime);

        /// <summary>Vuelve al estado inicial: puerta cerrada, contrapeso en reposo, palanca arriba.</summary>
        public void ResetPuzzle()
        {
            State = CounterweightState.Idle;
            StateTime = 0f;
            PlateHeld = false;
            Alignment = 0f;
            LeverProgress = 0f;
            DoorOpenness = 0f;
            EscapeRemaining = 0f;
            _plateLostTimer = 0f;
            _closedTimer = 0f;
            _warned = false;
            _escaped.Clear();
            if (lever != null) lever.InteractionEnabled = true;
            if (door != null) door.CloseImmediately();
        }

        /// <summary>Avanza la lógica <paramref name="dt"/> segundos.</summary>
        public void Tick(float dt)
        {
            if (dt <= 0f) return;
            var c = Cfg;
            StateTime += dt;
            UpdatePlate(dt, c);

            switch (State)
            {
                case CounterweightState.Idle:
                    Alignment = MoveTowards(Alignment, 0f, dt, c.alignDuration);
                    LeverProgress = 0f;
                    if (PlateHeld) SetState(CounterweightState.PlatePressed);
                    break;

                case CounterweightState.PlatePressed:
                    if (!PlateHeld)
                    {
                        SetState(CounterweightState.Idle);
                        break;
                    }
                    Alignment = MoveTowards(Alignment, 1f, dt, c.alignDuration);
                    if (Alignment >= 1f && c.leverPullDuration > 0f && LeverHeld())
                        LeverProgress = Mathf.Min(1f, LeverProgress + dt / c.leverPullDuration);
                    else if (c.leverPullDuration > 0f)
                        LeverProgress = 0f; // soltar la palanca a medias la devuelve arriba
                    if (LeverProgress >= 1f) SetState(CounterweightState.LeverPulled);
                    break;

                case CounterweightState.LeverPulled:
                    if (!PlateHeld) { BeginClosing(); break; }
                    if (StateTime >= c.engageDelay) SetState(CounterweightState.DoorOpening);
                    break;

                case CounterweightState.DoorOpening:
                    if (!PlateHeld) { BeginClosing(); break; }
                    DoorOpenness = Mathf.Min(1f, DoorOpenness + dt / c.doorOpenDuration);
                    if (DoorOpenness >= 1f)
                    {
                        EscapeRemaining = c.escapeWindow;
                        _warned = false;
                        _beepTimer = 0f;
                        _escaped.Clear();
                        SetState(CounterweightState.DoorOpen);
                    }
                    break;

                case CounterweightState.DoorOpen:
                    EscapeRemaining = Mathf.Max(0f, EscapeRemaining - dt);
                    if (CheckEscape())
                    {
                        if (lever != null) lever.InteractionEnabled = false;
                        SetState(CounterweightState.Completed);
                        Completed?.Invoke();
                        break;
                    }
                    if (EscapeRemaining <= c.closeWarningTime)
                    {
                        if (!_warned)
                        {
                            _warned = true;
                            _beepTimer = 0f;
                            CloseWarningStarted?.Invoke();
                            WarningBeep?.Invoke();
                        }
                        _beepTimer += dt;
                        if (_beepTimer >= c.warningBeepInterval)
                        {
                            _beepTimer -= c.warningBeepInterval;
                            WarningBeep?.Invoke();
                        }
                    }
                    if (EscapeRemaining <= 0f) BeginClosing();
                    break;

                case CounterweightState.DoorClosing:
                    DoorOpenness = Mathf.Max(0f, DoorOpenness - dt / c.doorCloseDuration);
                    LeverProgress = 0f;
                    if (DoorOpenness <= 0f)
                    {
                        _closedTimer += dt;
                        if (_closedTimer >= c.resetDelay)
                        {
                            // El contrapeso vuelve a su sitio; si Eva sigue en la placa, se vuelve a alinear desde cero.
                            Alignment = 0f;
                            SetState(CounterweightState.Idle);
                        }
                    }
                    break;

                case CounterweightState.Completed:
                    DoorOpenness = 1f;
                    break;
            }

            if (door != null) door.SetOpenness(DoorOpenness);
        }

        void SetState(CounterweightState next)
        {
            if (State == next) return;
            State = next;
            StateTime = 0f;
            StateChanged?.Invoke(next);
        }

        static float MoveTowards(float value, float target, float dt, float duration) =>
            duration <= 0f ? target : Mathf.MoveTowards(value, target, dt / duration);

        void BeginClosing()
        {
            _closedTimer = 0f;
            _escaped.Clear();
            ReturnPlayersInside();
            SetState(CounterweightState.DoorClosing);
        }

        // ------------------------------------------------------------------ placa

        void UpdatePlate(float dt, CounterweightPuzzleConfig c)
        {
            var raw = SomeoneOnPlate(c);
            var before = PlateHeld;
            if (raw)
            {
                _plateLostTimer = 0f;
                PlateHeld = true;
            }
            else if (PlateHeld)
            {
                _plateLostTimer += dt;
                if (_plateLostTimer >= c.plateReleaseGrace) PlateHeld = false;
            }
            if (before != PlateHeld) PlateChanged?.Invoke(PlateHeld);
        }

        /// <summary>True si un personaje aceptado tiene los pies sobre la placa.</summary>
        public bool SomeoneOnPlate() => SomeoneOnPlate(Cfg);

        bool SomeoneOnPlate(CounterweightPuzzleConfig c)
        {
            if (plate == null) return false;
            var p0 = plate.position;
            foreach (var m in PlayerMotor.Active)
            {
                if (m == null || !m.isActiveAndEnabled) continue;
                var interactor = m.GetComponent<PlayerInteractor>();
                if (interactor == null || !Accepts(interactor.Player)) continue;
                var pos = m.transform.position;
                if (Mathf.Abs(pos.x - p0.x) <= c.plateHalfWidth && pos.y >= p0.y - 0.2f && pos.y <= p0.y + c.plateHeight)
                    return true;
            }
            return false;
        }

        bool Accepts(Core.PlayerId id) =>
            plateFilter == InteractorFilter.Any ||
            (plateFilter == InteractorFilter.AlexOnly && id == Core.PlayerId.Alex) ||
            (plateFilter == InteractorFilter.EvaOnly && id == Core.PlayerId.Eva);

        // ------------------------------------------------------------------ palanca

        bool LeverHeld() => lever != null && lever.IsHeldByAccepted();

        void OnLeverPressed(PlayerInteractor who)
        {
            if (State == CounterweightState.Idle || (State == CounterweightState.PlatePressed && Alignment < 1f))
            {
                LeverDenied?.Invoke();
                return;
            }
            // Con «leverPullDuration» = 0 basta una pulsación.
            if (LeverReady && Cfg.leverPullDuration <= 0f)
            {
                LeverProgress = 1f;
                SetState(CounterweightState.LeverPulled);
            }
        }

        // ------------------------------------------------------------------ escape

        bool CheckEscape()
        {
            var count = 0;
            foreach (var m in PlayerMotor.Active)
            {
                if (m == null || !m.isActiveAndEnabled) continue;
                count++;
                if (m.transform.position.x >= EscapeLineX) _escaped.Add(m);
            }
            if (count < 2) return false;
            foreach (var m in PlayerMotor.Active)
                if (m != null && m.isActiveAndEnabled && !_escaped.Contains(m)) return false;
            return true;
        }

        /// <summary>
        /// Antes de bajar la puerta, quien esté en el hueco o fuera vuelve al interior (la puerta nunca se cierra
        /// sobre un personaje ni deja a uno al otro lado).
        /// </summary>
        void ReturnPlayersInside()
        {
            var moved = false;
            var slot = 0;
            foreach (var m in PlayerMotor.Active)
            {
                if (m == null || !m.isActiveAndEnabled) continue;
                if (m.transform.position.x < doorLeftX - 0.35f) continue;
                var target = new Vector2(doorLeftX - 0.9f - slot * 0.9f, floorY + 0.05f);
                slot++;
                if (m.Body != null)
                {
                    m.Body.position = target;
                    m.Body.linearVelocity = Vector2.zero;
                }
                m.transform.position = target;
                moved = true;
            }
            if (moved) PlayersReturned?.Invoke();
        }

        // ------------------------------------------------------------------ barra de progreso

        public float Normalized
        {
            get
            {
                switch (State)
                {
                    case CounterweightState.PlatePressed: return Alignment < 1f ? Alignment : LeverProgress;
                    case CounterweightState.LeverPulled: return 1f;
                    case CounterweightState.DoorOpening: return DoorOpenness;
                    case CounterweightState.DoorOpen: return Cfg.escapeWindow > 0f ? EscapeRemaining / Cfg.escapeWindow : 0f;
                    case CounterweightState.DoorClosing: return DoorOpenness;
                    default: return 0f;
                }
            }
        }

        public bool ShowProgress => State != CounterweightState.Idle && State != CounterweightState.Completed;

        public Color ProgressColor
        {
            get
            {
                switch (State)
                {
                    case CounterweightState.PlatePressed: return Alignment < 1f ? new Color(1f, 0.75f, 0.3f) : new Color(0.35f, 0.85f, 1f);
                    case CounterweightState.DoorOpen: return InWarning ? new Color(1f, 0.3f, 0.25f) : new Color(0.45f, 0.95f, 0.5f);
                    case CounterweightState.DoorClosing: return new Color(1f, 0.3f, 0.25f);
                    default: return new Color(0.35f, 0.85f, 1f);
                }
            }
        }
    }
}
