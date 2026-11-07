using System;
using System.Collections.Generic;
using LastDawn.Core;
using LastDawn.Player;
using UnityEngine;

namespace LastDawn.Interaction
{
    public enum InteractorFilter
    {
        Any = 0,
        AlexOnly = 1,
        EvaOnly = 2
    }

    /// <summary>
    /// Elemento con el que se puede interactuar. Sabe qué protagonistas están en su alcance (trigger) y quién
    /// mantiene pulsado «interactuar» sobre él.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class Interactable : MonoBehaviour
    {
        [SerializeField] InteractorFilter filter = InteractorFilter.Any;
        [SerializeField] string displayName = "Interactuar";
        [SerializeField] GameObject promptMarker;

        readonly List<PlayerInteractor> _inRange = new List<PlayerInteractor>();

        public event Action<PlayerInteractor> Interacted;

        public InteractorFilter Filter => filter;
        public string DisplayName => displayName;
        public bool InteractionEnabled { get; set; } = true;

        public void Configure(InteractorFilter interactorFilter, string name, GameObject marker)
        {
            filter = interactorFilter;
            displayName = name;
            promptMarker = marker;
        }

        void Awake()
        {
            GetComponent<Collider2D>().isTrigger = true;
            if (promptMarker != null) promptMarker.SetActive(false);
        }

        public bool Accepts(PlayerId id) =>
            filter == InteractorFilter.Any ||
            (filter == InteractorFilter.AlexOnly && id == PlayerId.Alex) ||
            (filter == InteractorFilter.EvaOnly && id == PlayerId.Eva);

        public bool IsInRange(PlayerInteractor p) => p != null && _inRange.Contains(p);

        /// <summary>True si un protagonista aceptado está en alcance y mantiene «interactuar».</summary>
        public bool IsHeldByAccepted()
        {
            if (!InteractionEnabled) return false;
            foreach (var p in _inRange)
                if (p != null && Accepts(p.Player) && p.InteractHeld && p.CanInteract) return true;
            return false;
        }

        public bool HasAcceptedInRange()
        {
            foreach (var p in _inRange)
                if (p != null && Accepts(p.Player)) return true;
            return false;
        }

        internal void NotifyInteract(PlayerInteractor p)
        {
            if (InteractionEnabled && Accepts(p.Player)) Interacted?.Invoke(p);
        }

        void OnTriggerEnter2D(Collider2D other)
        {
            var p = other.GetComponentInParent<PlayerInteractor>();
            if (p != null && !_inRange.Contains(p)) _inRange.Add(p);
        }

        void OnTriggerExit2D(Collider2D other)
        {
            var p = other.GetComponentInParent<PlayerInteractor>();
            if (p != null) _inRange.Remove(p);
        }

        /// <summary>Registro manual (tests o cuando el trigger no está disponible).</summary>
        public void ForceInRange(PlayerInteractor p, bool inRange)
        {
            if (inRange) { if (!_inRange.Contains(p)) _inRange.Add(p); }
            else _inRange.Remove(p);
        }

        void Update()
        {
            _inRange.RemoveAll(p => p == null || !p.isActiveAndEnabled);
            if (promptMarker != null) promptMarker.SetActive(InteractionEnabled && HasAcceptedInRange());
        }
    }
}
