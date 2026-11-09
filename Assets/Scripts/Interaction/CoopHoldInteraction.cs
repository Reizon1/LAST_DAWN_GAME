using System;
using LastDawn.Config;
using LastDawn.Core;
using UnityEngine;

namespace LastDawn.Interaction
{
    /// <summary>
    /// Interacción cooperativa mantenida, reutilizable (secciones 4 y 6): los dos protagonistas mantienen
    /// «interactuar» cada uno en su mecanismo; una barra compartida avanza y al completarse se lanza
    /// <see cref="Completed"/>. Si cualquiera suelta o se aleja, el progreso vuelve a cero, sin penalización.
    /// Nunca se completa con un solo jugador.
    /// </summary>
    public class CoopHoldInteraction : MonoBehaviour, IProgressSource, ICompletionSource
    {
        [SerializeField] CoopInteractionConfig config;
        [SerializeField] Interactable stationA;
        [SerializeField] Interactable stationB;

        float _progress;

        public event Action Completed;
        public event Action<float> ProgressChanged;

        public bool IsComplete { get; private set; }
        public float Progress => _progress;
        public float Normalized => config != null ? Mathf.Clamp01(_progress / config.holdDuration) : 0f;
        public bool BothHolding { get; private set; }
        public Interactable StationA => stationA;
        public Interactable StationB => stationB;

        // Barra compartida (IProgressSource): visible si alguien está en su puesto o ya hay progreso.
        public bool ShowProgress => !IsComplete && (Normalized > 0f ||
                                    (stationA != null && stationA.HasAcceptedInRange()) || (stationB != null && stationB.HasAcceptedInRange()));
        public Color ProgressColor => new Color(0.35f, 0.85f, 1f);

        public void Configure(CoopInteractionConfig coopConfig, Interactable a, Interactable b)
        {
            config = coopConfig;
            stationA = a;
            stationB = b;
        }

        void Update() => Tick(Time.deltaTime);

        /// <summary>Avanza la lógica (público para tests deterministas).</summary>
        public void Tick(float dt)
        {
            if (IsComplete || config == null || stationA == null || stationB == null) return;

            BothHolding = TryGetHolder(stationA, out var holderA) && TryGetHolder(stationB, out var holderB)
                          && holderA != holderB;

            var before = _progress;
            _progress = BothHolding ? _progress + dt : 0f;
            if (!Mathf.Approximately(before, _progress)) ProgressChanged?.Invoke(Normalized);

            if (_progress >= config.holdDuration)
            {
                IsComplete = true;
                stationA.InteractionEnabled = false;
                stationB.InteractionEnabled = false;
                Completed?.Invoke();
            }
        }

        static bool TryGetHolder(Interactable station, out PlayerId holder)
        {
            holder = default;
            if (!station.InteractionEnabled) return false;
            foreach (var p in FindHolders(station))
            {
                holder = p;
                return true;
            }
            return false;
        }

        static System.Collections.Generic.IEnumerable<PlayerId> FindHolders(Interactable station)
        {
            foreach (var p in LastDawn.Player.PlayerMotor.Active)
            {
                var interactor = p.GetComponent<PlayerInteractor>();
                if (interactor == null || !station.IsInRange(interactor) || !station.Accepts(interactor.Player)) continue;
                if (interactor.InteractHeld && interactor.CanInteract) yield return interactor.Player;
            }
        }
    }
}
