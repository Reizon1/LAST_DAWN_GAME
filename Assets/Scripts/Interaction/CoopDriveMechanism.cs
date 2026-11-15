using System;
using System.Collections.Generic;
using LastDawn.Player;
using UnityEngine;

namespace LastDawn.Interaction
{
    /// <summary>Algo que un mecanismo mueve según su progreso (0 = posición inicial, 1 = final).</summary>
    public interface IDrivenByProgress
    {
        void SetProgress(float t);
        /// <summary>Desplazamiento horizontal del último SetProgress (para acompañar a quien empuja).</summary>
        float LastDeltaX { get; }
    }

    /// <summary>
    /// Mecanismo cooperativo del Nivel 2 (empujar el automóvil, desplegar la rampa metálica): avanza solo mientras los
    /// dos protagonistas mantienen «interactuar» en sus puestos (pueden ser el mismo puesto). Si uno suelta, se detiene
    /// donde está (no vuelve atrás) y se puede retomar. Al llegar al final queda fijo para siempre.
    /// A diferencia de <see cref="CoopHoldInteraction"/> (Nivel 1, la barra vuelve a cero), aquí el objeto se mueve
    /// mientras se empuja, que es lo que pide el diseño.
    /// </summary>
    public class CoopDriveMechanism : MonoBehaviour, IProgressSource, ICompletionSource
    {
        [SerializeField] List<Interactable> stations = new List<Interactable>();
        [SerializeField] MonoBehaviour driven;
        [Tooltip("Segundos empujando los dos para completar el recorrido.")]
        [SerializeField, Min(0.1f)] float duration = 3f;
        [Tooltip("Arrastra horizontalmente a quienes empujan junto con el objeto (el automóvil).")]
        [SerializeField] bool carryHolders;
        [SerializeField] Color color = new Color(0.35f, 0.85f, 1f);

        IDrivenByProgress _driven;
        readonly List<PlayerMotor> _holders = new List<PlayerMotor>();

        public event Action Completed;
        public event Action<bool> PushingChanged;

        public float Normalized { get; private set; }
        public bool IsComplete { get; private set; }
        public bool BothHolding { get; private set; }
        public bool ShowProgress => !IsComplete && (Normalized > 0f || AnyoneInRange());
        public Color ProgressColor => color;

        public void Configure(List<Interactable> mechanismStations, MonoBehaviour drivenObject, float seconds, bool carry)
        {
            stations = mechanismStations;
            driven = drivenObject;
            duration = seconds;
            carryHolders = carry;
        }

        void Awake() => _driven = driven as IDrivenByProgress;

        void Start() => _driven?.SetProgress(0f);

        void Update() => Tick(Time.deltaTime);

        /// <summary>Avanza la lógica (público para tests deterministas).</summary>
        public void Tick(float dt)
        {
            if (IsComplete) return;
            CollectHolders();
            var both = _holders.Count >= 2;
            if (both != BothHolding)
            {
                BothHolding = both;
                PushingChanged?.Invoke(both);
            }
            if (!both) return;

            Normalized = Mathf.Min(1f, Normalized + dt / duration);
            _driven?.SetProgress(Normalized);
            if (carryHolders && _driven != null && Mathf.Abs(_driven.LastDeltaX) > 0f)
                foreach (var p in _holders)
                    if (p.IsGrounded) p.Body.position += new Vector2(_driven.LastDeltaX, 0f);

            if (Normalized >= 1f)
            {
                IsComplete = true;
                BothHolding = false;
                PushingChanged?.Invoke(false);
                foreach (var s in stations) if (s != null) s.InteractionEnabled = false;
                Completed?.Invoke();
            }
        }

        void CollectHolders()
        {
            _holders.Clear();
            foreach (var p in PlayerMotor.Active)
            {
                var interactor = p.GetComponent<PlayerInteractor>();
                if (interactor == null || !interactor.InteractHeld || !interactor.CanInteract) continue;
                foreach (var s in stations)
                    if (s != null && s.InteractionEnabled && s.IsInRange(interactor) && s.Accepts(interactor.Player))
                    {
                        _holders.Add(p);
                        break;
                    }
            }
        }

        bool AnyoneInRange()
        {
            foreach (var s in stations)
                if (s != null && s.InteractionEnabled && s.HasAcceptedInRange()) return true;
            return false;
        }
    }
}
