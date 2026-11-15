using System.Collections.Generic;
using LastDawn.Combat;
using LastDawn.Config;
using LastDawn.Hazards;
using LastDawn.Player;
using UnityEngine;

namespace LastDawn.Interaction
{
    public enum BeamState
    {
        Down,     // bloquea el pasillo
        Lifting,
        Up,
        Warning,  // crujidos y temblor antes de caer
        Falling
    }

    /// <summary>
    /// Viga del pasillo (Nivel 2, sector 3). Cooperativo: mientras alguien mantiene «interactuar» en un puesto (hay uno a
    /// cada lado para poder intercambiarse), la viga sigue levantada y el compañero pasa por debajo.
    /// Individual (paso rápido): pulsar una vez la levanta unos segundos; después avisa y cae.
    /// Si cae sobre alguien le hace daño y lo aparta; si no, vuelve a bloquear el pasillo (se puede levantar otra vez).
    /// </summary>
    public class BeamGate : MonoBehaviour, IProgressSource
    {
        [SerializeField] CityMechanismConfig config;
        [SerializeField] List<Interactable> stations = new List<Interactable>();
        [Tooltip("La viga (se mueve en vertical; su colisionador bloquea el pasillo).")]
        [SerializeField] Transform beam;
        [SerializeField] BoxCollider2D beamCollider;
        [SerializeField] float liftHeight = 1.4f;
        [SerializeField] StructureWarning warning;

        Vector3 _down;
        float _lift;          // 0 abajo, 1 arriba
        float _quickUntil;
        bool _wasHeld;
        readonly HashSet<Health> _hitThisFall = new HashSet<Health>();

        public BeamState State { get; private set; } = BeamState.Down;
        public bool Held { get; private set; }
        public float Lift => _lift;
        public event System.Action<BeamState> StateChanged;
        public event System.Action<Health> HitPlayer;

        // Barra: tiempo restante del paso rápido.
        public float Normalized => Held ? 1f : Mathf.Clamp01((_quickUntil - Time.time) / Mathf.Max(0.1f, config != null ? config.beamQuickPassTime : 1f));
        public bool ShowProgress => !Held && Time.time < _quickUntil;
        public Color ProgressColor => State == BeamState.Warning ? new Color(1f, 0.35f, 0.25f) : new Color(1f, 0.8f, 0.3f);

        public void Configure(CityMechanismConfig mechanismConfig, List<Interactable> beamStations, Transform beamTransform,
            BoxCollider2D collider, float height, StructureWarning structureWarning)
        {
            config = mechanismConfig;
            stations = beamStations;
            beam = beamTransform;
            beamCollider = collider;
            liftHeight = height;
            warning = structureWarning;
        }

        void Awake()
        {
            if (beam != null) _down = beam.localPosition;
            foreach (var s in stations)
                if (s != null) s.Interacted += _ => QuickPass();
        }

        /// <summary>Paso rápido individual: levanta la viga durante <see cref="CityMechanismConfig.beamQuickPassTime"/>.</summary>
        public void QuickPass()
        {
            if (config == null || State == BeamState.Falling) return;
            _quickUntil = Time.time + config.beamQuickPassTime;
        }

        void Update()
        {
            if (config == null || beam == null) return;
            Held = false;
            foreach (var s in stations)
                if (s != null && s.IsHeldByAccepted()) { Held = true; break; }
            // Al soltar después de sujetarla, avisa antes de caer.
            if (_wasHeld && !Held) _quickUntil = Mathf.Max(_quickUntil, Time.time + config.beamWarningTime);
            _wasHeld = Held;

            var now = Time.time;
            var wantUp = Held || now < _quickUntil;
            var warn = !Held && now < _quickUntil && now >= _quickUntil - config.beamWarningTime;

            if (State == BeamState.Falling)
            {
                _lift = Mathf.MoveTowards(_lift, 0f, config.beamLiftSpeed * 3f * Time.deltaTime);
                HitPlayersBelow();
                if (_lift <= 0f) SetState(BeamState.Down);
            }
            else if (wantUp)
            {
                _lift = Mathf.MoveTowards(_lift, 1f, config.beamLiftSpeed * Time.deltaTime);
                SetState(warn ? BeamState.Warning : _lift >= 1f ? BeamState.Up : BeamState.Lifting);
            }
            else if (_lift > 0f)
            {
                _hitThisFall.Clear();
                SetState(BeamState.Falling);
            }
            beam.localPosition = _down + Vector3.up * Mathf.Round(_lift * liftHeight * 32f) / 32f;
            if (warning != null) warning.SetActive(State == BeamState.Warning);
        }

        void SetState(BeamState s)
        {
            if (State == s) return;
            State = s;
            if (s == BeamState.Down) LastDawn.Audio.AudioManager.Play("debris_crash", beam.position, 0.8f);
            StateChanged?.Invoke(s);
        }

        void HitPlayersBelow()
        {
            if (beamCollider == null) return;
            var b = beamCollider.bounds;
            foreach (var p in PlayerMotor.Active)
            {
                var pos = p.transform.position;
                if (pos.x < b.min.x - 0.2f || pos.x > b.max.x + 0.2f || pos.y > b.min.y || pos.y < b.min.y - 2.2f) continue;
                var h = p.GetComponent<Health>();
                if (h == null || _hitThisFall.Contains(h)) continue;
                _hitThisFall.Add(h);
                h.TakeDamage(new DamageInfo(config.beamDamage, Team.Environment, new Vector2(b.center.x, b.min.y)));
                // Fuera de debajo de la viga, hacia el lado más cercano.
                var side = pos.x < b.center.x ? b.min.x - 0.6f : b.max.x + 0.6f;
                p.Body.position = new Vector2(side, p.Body.position.y);
                HitPlayer?.Invoke(h);
            }
        }
    }
}
