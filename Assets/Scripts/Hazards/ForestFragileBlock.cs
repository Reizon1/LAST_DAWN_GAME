using LastDawn.Audio;
using LastDawn.Config;
using LastDawn.Player;
using UnityEngine;

namespace LastDawn.Hazards
{
    /// <summary>
    /// Bloque frágil del bosque con estados INTACTO → ACTIVADO → AGRIETÁNDOSE → COLAPSANDO → DESTRUIDO.
    /// Cada bloque lleva su propio temporizador: empieza cuando Alex o Eva lo pisan desde arriba. Al desprenderse
    /// deja de ser suelo (sin colisión) y su arte cae hasta hundirse. <see cref="ResetBlock"/> lo devuelve al estado
    /// inicial (posición, sprite, colisión y temporizador); al reiniciar el nivel la escena se recarga entera.
    /// Con <c>respawn</c> activo el ciclo se repite: tras DESTRUIDO el bloque vuelve a INTACTO con un fundido
    /// (si nadie ocupa su hueco) y puede volver a romperse.
    /// </summary>
    [RequireComponent(typeof(BoxCollider2D))]
    public class ForestFragileBlock : MonoBehaviour
    {
        public enum State { Intact, Activated, Cracking, Collapsing, Destroyed }

        [SerializeField] Sprite intact;
        [SerializeField] Sprite cracked;
        [SerializeField] Sprite broken;
        [Tooltip("Arte del bloque. Vacío = el SpriteRenderer del propio objeto o de un hijo.")]
        [SerializeField] SpriteRenderer visual;
        [Tooltip("Valores compartidos (tiempos, vibración, caída). Vacío = valores de respaldo de este componente.")]
        [SerializeField] ForestMechanismConfig config;
        [Tooltip("Tiempo total (s) desde la pisada hasta desprenderse. Negativo = el de la configuración.")]
        [SerializeField] float collapseTimeOverride = -1f;
        [SerializeField, Min(0.1f)] float collapseDelay = 0.8f;
        [Tooltip("Reaparece tras destruirse y repite el ciclo (tocar → romperse → reaparecer).")]
        [SerializeField] bool respawn;
        [Tooltip("Segundos en DESTRUIDO antes de reaparecer. Negativo = el de la configuración.")]
        [SerializeField] float respawnTimeOverride = -1f;

        BoxCollider2D _collider;
        Vector3 _visualHome;
        Color _baseColor = Color.white;
        float _timer;
        float _fallSpeed;
        float _fallen;
        float _fadeIn = -1f;
        static readonly Collider2D[] Overlaps = new Collider2D[4];

        public State Current { get; private set; } = State.Intact;
        public bool IsBroken => Current == State.Destroyed || Current == State.Collapsing;
        public bool IsCracked => Current == State.Activated || Current == State.Cracking;
        public bool Respawns => respawn;

        float RespawnTime => respawnTimeOverride >= 0f ? Mathf.Max(0.1f, respawnTimeOverride)
            : config != null ? config.fragileRespawnTime : 2.5f;
        float RespawnFadeTime => config != null ? config.fragileRespawnFadeTime : 0.35f;

        float ActivationDelay => config != null ? config.fragileActivationDelay : 0.1f;
        float CrackTime => collapseTimeOverride >= 0f
            ? Mathf.Max(0.05f, collapseTimeOverride - ActivationDelay)
            : config != null ? config.fragileCrackTime : collapseDelay;

        /// <summary>Configuración antigua (bloques del suelo original): tiempo total de aviso en segundos.</summary>
        public void Configure(Sprite intactSprite, Sprite crackedSprite, Sprite brokenSprite, float delay)
        {
            intact = intactSprite;
            cracked = crackedSprite;
            broken = brokenSprite;
            collapseDelay = Mathf.Max(0.1f, delay);
            ResolveVisual();
            if (visual != null) visual.sprite = intact;
        }

        public void Configure(Sprite intactSprite, Sprite crackedSprite, Sprite brokenSprite, SpriteRenderer art,
            ForestMechanismConfig mechanismConfig, float totalTimeOverride = -1f, bool respawns = false)
        {
            respawn = respawns;
            visual = art;
            config = mechanismConfig;
            collapseTimeOverride = totalTimeOverride;
            Configure(intactSprite, crackedSprite, brokenSprite, mechanismConfig != null ? mechanismConfig.fragileCrackTime : 0.8f);
        }

        void ResolveVisual()
        {
            if (visual == null) visual = GetComponent<SpriteRenderer>();
            if (visual == null) visual = GetComponentInChildren<SpriteRenderer>();
        }

        void Awake()
        {
            _collider = GetComponent<BoxCollider2D>();
            ResolveVisual();
            if (visual != null)
            {
                _visualHome = visual.transform.localPosition;
                _baseColor = visual.color;
                visual.sprite = intact;
            }
        }

        void OnCollisionEnter2D(Collision2D collision) => TryActivate(collision);
        void OnCollisionStay2D(Collision2D collision) => TryActivate(collision);

        void TryActivate(Collision2D collision)
        {
            if (Current != State.Intact) return;
            var playerCollider = collision.collider.GetComponentInParent<PlayerMotor>() != null ? collision.collider
                : collision.otherCollider.GetComponentInParent<PlayerMotor>() != null ? collision.otherCollider : null;
            // Solo cuenta pisarlo desde arriba: chocar con un lateral o con la cabeza no lo rompe.
            if (playerCollider != null && playerCollider.bounds.min.y >= _collider.bounds.max.y - 0.2f) Activate();
        }

        /// <summary>Inicia la cuenta atrás (lo hace la pisada; público para pruebas y secuencias).</summary>
        public void Activate()
        {
            if (Current != State.Intact) return;
            Current = State.Activated;
            _timer = 0f;
            _fadeIn = -1f;
            if (visual != null) visual.sprite = cracked != null ? cracked : intact;
        }

        void Update()
        {
            switch (Current)
            {
                case State.Intact:
                    FadeIn();
                    break;
                case State.Destroyed:
                    if (!respawn) break;
                    _timer += Time.deltaTime;
                    if (_timer >= RespawnTime && !SpaceOccupied()) Respawn();
                    break;
                case State.Activated:
                    _timer += Time.deltaTime;
                    if (_timer >= ActivationDelay)
                    {
                        Current = State.Cracking;
                        _timer = 0f;
                        AudioManager.Play("forest_wood_ground_crack", transform.position);
                    }
                    break;
                case State.Cracking:
                    _timer += Time.deltaTime;
                    AnimateWarning(_timer / CrackTime);
                    if (_timer >= CrackTime) BeginCollapse();
                    break;
                case State.Collapsing:
                    Fall();
                    break;
            }
        }

        void AnimateWarning(float progress)
        {
            if (visual == null) return;
            var amplitude = config != null ? config.fragileShakeAmplitude : 0.04f;
            var frequency = config != null ? config.fragileShakeFrequency : 24f;
            // La vibración y el parpadeo crecen a medida que se acerca el colapso.
            var strength = Mathf.Lerp(0.35f, 1f, progress);
            var offset = Mathf.Sin(Time.time * frequency * Mathf.PI * 2f) * amplitude * strength;
            visual.transform.localPosition = _visualHome + new Vector3(Snap(offset), 0f, 0f);
            var warning = config != null ? config.fragileWarningColor : new Color(1f, 0.55f, 0.45f);
            var blink = Mathf.PingPong(Time.time * Mathf.Lerp(3f, 10f, progress), 1f);
            visual.color = Color.Lerp(_baseColor, warning, blink * strength);
            if (progress > 0.66f && broken != null) visual.sprite = broken;
        }

        void BeginCollapse()
        {
            Current = State.Collapsing;
            _collider.enabled = false;
            _fallSpeed = 0f;
            _fallen = 0f;
            if (visual != null)
            {
                visual.sprite = broken != null ? broken : cracked;
                visual.color = _baseColor;
            }
        }

        void Fall()
        {
            var gravity = config != null ? config.fragileFallGravity : 24f;
            var maxSpeed = config != null ? config.fragileMaxFallSpeed : 14f;
            var distance = config != null ? config.fragileFallDistance : 4f;
            _fallSpeed = Mathf.Min(maxSpeed, _fallSpeed + gravity * Time.deltaTime);
            _fallen += _fallSpeed * Time.deltaTime;
            if (visual != null)
            {
                visual.transform.localPosition = _visualHome + Vector3.down * Snap(_fallen);
                var c = _baseColor;
                c.a = Mathf.Clamp01(1f - (_fallen / distance - 0.6f) / 0.4f);
                visual.color = c;
            }
            if (_fallen >= distance)
            {
                Current = State.Destroyed;
                _timer = 0f;
                if (visual != null) visual.enabled = false;
            }
        }

        /// <summary>Un jugador dentro del hueco del bloque: reaparecer lo dejaría atrapado.</summary>
        bool SpaceOccupied()
        {
            // Con la colisión desactivada sus bounds están vacíos: el hueco se calcula con la transformada.
            var center = (Vector2)transform.TransformPoint(_collider.offset);
            var size = Vector2.Scale(_collider.size, transform.lossyScale);
            var filter = new ContactFilter2D { useLayerMask = true, layerMask = 1 << LastDawn.Layer.Player, useTriggers = false };
            var count = Physics2D.OverlapBox(center, size, 0f, filter, Overlaps);
            for (var i = 0; i < count; i++)
                if (Overlaps[i] != null && Overlaps[i].GetComponentInParent<PlayerMotor>() != null) return true;
            return false;
        }

        void Respawn()
        {
            ResetBlock();
            if (visual == null || RespawnFadeTime <= 0f) return;
            _fadeIn = 0f;
            visual.color = new Color(_baseColor.r, _baseColor.g, _baseColor.b, 0f);
        }

        void FadeIn()
        {
            if (_fadeIn < 0f || visual == null) return;
            _fadeIn += Time.deltaTime;
            var c = _baseColor;
            c.a = _baseColor.a * Mathf.Clamp01(_fadeIn / RespawnFadeTime);
            visual.color = c;
            if (_fadeIn >= RespawnFadeTime) _fadeIn = -1f;
        }

        /// <summary>Devuelve el bloque a INTACTO: colisión, sprite, posición, color y temporizador.</summary>
        public void ResetBlock()
        {
            Current = State.Intact;
            _timer = _fallen = _fallSpeed = 0f;
            _fadeIn = -1f;
            if (_collider == null) _collider = GetComponent<BoxCollider2D>();
            _collider.enabled = true;
            ResolveVisual();
            if (visual == null) return;
            visual.enabled = true;
            visual.sprite = intact;
            visual.color = _baseColor;
            visual.transform.localPosition = _visualHome;
        }

        /// <summary>Reinicia todos los bloques frágiles de la escena.</summary>
        public static void ResetAll()
        {
            foreach (var block in FindObjectsByType<ForestFragileBlock>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                block.ResetBlock();
        }

        static float Snap(float v) => Mathf.Round(v * 32f) / 32f;
    }
}
