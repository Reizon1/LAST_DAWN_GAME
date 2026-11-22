using System;
using UnityEngine;

namespace LastDawn.Environment
{
    /// <summary>
    /// Puerta blindada de la superficie (sección 6). No decide cuándo abrirse: la apertura (0 = cerrada, 1 = abierta)
    /// la marca quien la controla (<c>CounterweightPuzzle</c>) o la cinemática con <see cref="Open"/>.
    ///
    /// Visual: una o dos hojas se deslizan hacia arriba; las escenas anteriores conservan los tres sprites.
    /// Colisión: bloquea el paso hasta estar abierta del todo.
    /// </summary>
    public class BlastDoor : MonoBehaviour
    {
        [Header("Arte")]
        [SerializeField] SpriteRenderer art;
        [SerializeField] Sprite closedSprite;
        [SerializeField] Sprite openingSprite;
        [SerializeField] Sprite openSprite;
        [Tooltip("Apertura a partir de la cual se muestra el sprite intermedio.")]
        [SerializeField, Range(0.01f, 0.99f)] float openingThreshold = 0.25f;
        [Tooltip("Una sola hoja se desliza hacia arriba en vez de cambiar de sprite.")]
        [SerializeField] bool slidingPanel;
        [SerializeField, Min(0f)] float liftDistance = 3.6f;
        [SerializeField] SpriteRenderer secondPanel;

        [Header("Temblor mientras se mueve")]
        [Tooltip("Amplitud del temblor (u). 1/32 = un píxel de la cámara.")]
        [SerializeField, Min(0f)] float shakeAmplitude = 1f / 32f;
        [Tooltip("Segundos entre cambios de lado del temblor.")]
        [SerializeField, Min(0.01f)] float shakeInterval = 0.05f;

        [Header("Colisión")]
        [Tooltip("Colisionadores que bloquean el paso mientras la puerta no está abierta del todo.")]
        [SerializeField] Collider2D[] blockers;

        Vector3 _artRest;
        float _shakeTimer;
        int _shakeSide = 1;
        int _lastChangeFrame = -1;
        bool _initialized;
        bool _moving;

        /// <summary>0 = cerrada, 1 = abierta del todo.</summary>
        public float Openness { get; private set; }
        public bool IsOpen => Openness >= 1f;
        public bool IsClosed => Openness <= 0f;
        public bool IsMoving => _moving;

        /// <summary>Empieza a moverse (en cualquier sentido): sonido y polvo.</summary>
        public event Action StartedMoving;
        public event Action FullyOpened;
        public event Action FullyClosed;

        public void Configure(SpriteRenderer artRenderer, Sprite closed, Sprite opening, Sprite open, Collider2D[] blocking)
        {
            art = artRenderer;
            closedSprite = closed;
            openingSprite = opening;
            openSprite = open;
            blockers = blocking;
        }

        public void SetSlidingPanel(bool enabled, float distance)
        {
            slidingPanel = enabled;
            liftDistance = Mathf.Max(0f, distance);
            if (art != null) _artRest = art.transform.localPosition;
        }

        public void SetSecondPanel(SpriteRenderer panel) => secondPanel = panel;

        void Awake()
        {
            EnsureInit();
            Apply(0f, true);
        }

        /// <summary>Guarda la posición de reposo del arte (el mecanismo puede llamar antes de Awake).</summary>
        void EnsureInit()
        {
            if (_initialized) return;
            _initialized = true;
            if (art != null) _artRest = art.transform.localPosition;
        }

        void OnDisable()
        {
            if (art != null) art.transform.localPosition = _artRest;
        }

        /// <summary>Fija la apertura (0..1). Lo llama el mecanismo en cada fotograma.</summary>
        public void SetOpenness(float value) => Apply(Mathf.Clamp01(value), false);

        /// <summary>Abre del todo al instante (cinemática de salida).</summary>
        public void Open() => Apply(1f, false);

        /// <summary>Cierra del todo al instante (reinicio del mecanismo).</summary>
        public void CloseImmediately() => Apply(0f, true);

        float VisualLift(float openness) => slidingPanel ? liftDistance * Mathf.SmoothStep(0f, 1f, openness) : 0f;

        void Apply(float value, bool silent)
        {
            EnsureInit();
            var before = Openness;
            Openness = value;
            var movingNow = !Mathf.Approximately(before, value);
            if (movingNow && !_moving && !silent) StartedMoving?.Invoke();
            _moving = movingNow && !silent;
            if (movingNow) _lastChangeFrame = Time.frameCount;

            if (art != null)
            {
                art.sprite = slidingPanel ? closedSprite : value >= 1f ? openSprite : value >= openingThreshold ? openingSprite : closedSprite;
                art.transform.localPosition = _artRest + Vector3.up * VisualLift(value)
                    + Vector3.right * (_moving ? _shakeSide * shakeAmplitude : 0f);
                art.enabled = !slidingPanel || value < 1f;
                if (secondPanel != null)
                {
                    secondPanel.sprite = art.sprite;
                    secondPanel.enabled = art.enabled;
                }
            }
            if (blockers != null)
                foreach (var c in blockers)
                    if (c != null) c.enabled = value < 1f;

            if (!silent && before < 1f && value >= 1f) FullyOpened?.Invoke();
            if (!silent && before > 0f && value <= 0f) FullyClosed?.Invoke();
        }

        void Update()
        {
            // El temblor se alterna con su propio ritmo mientras la apertura cambia.
            if (!_moving || art == null) return;
            _shakeTimer += Time.deltaTime;
            if (_shakeTimer < shakeInterval) return;
            _shakeTimer = 0f;
            _shakeSide = -_shakeSide;
            art.transform.localPosition = _artRest + Vector3.up * VisualLift(Openness)
                + Vector3.right * (_shakeSide * shakeAmplitude);
        }

        void LateUpdate()
        {
            // Si nadie ha cambiado la apertura en este fotograma, la puerta está quieta.
            if (!_moving || _lastChangeFrame == Time.frameCount) return;
            _moving = false;
            if (art != null) art.transform.localPosition = _artRest + Vector3.up * VisualLift(Openness);
        }
    }
}
