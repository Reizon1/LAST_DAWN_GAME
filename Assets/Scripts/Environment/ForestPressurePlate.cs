using LastDawn.Config;
using LastDawn.Player;
using UnityEngine;

namespace LastDawn.Environment
{
    /// <summary>
    /// Placa de presión del puente: está pulsada mientras los pies de Alex o de Eva se apoyan sobre ella.
    /// No tiene colisión propia (se pisa el suelo que la rodea); su arte pasa de elevada a presionada.
    /// </summary>
    [RequireComponent(typeof(SpriteRenderer))]
    public sealed class ForestPressurePlate : MonoBehaviour
    {
        [SerializeField] Sprite normal;
        [SerializeField] Sprite halfway;
        [SerializeField] Sprite pressed;
        [Tooltip("Altura (mundo) del suelo sobre el que se apoyan los pies al pisar la placa.")]
        [SerializeField] float surfaceY;
        [SerializeField] ForestMechanismConfig config;

        SpriteRenderer _renderer;
        float _travel;

        public bool IsPressed { get; private set; }
        /// <summary>Jugador que la mantiene pulsada (null si está libre).</summary>
        public PlayerMotor Occupant { get; private set; }

        public void Configure(Sprite normalSprite, Sprite halfwaySprite, Sprite pressedSprite, float groundY)
        {
            normal = normalSprite;
            halfway = halfwaySprite;
            pressed = pressedSprite;
            surfaceY = groundY;
            GetComponent<SpriteRenderer>().sprite = normal;
        }

        public void Configure(Sprite normalSprite, Sprite halfwaySprite, Sprite pressedSprite, float groundY,
            ForestMechanismConfig mechanismConfig)
        {
            config = mechanismConfig;
            Configure(normalSprite, halfwaySprite, pressedSprite, groundY);
        }

        void Awake() => _renderer = GetComponent<SpriteRenderer>();

        void FixedUpdate()
        {
            var half = config != null ? config.plateHalfWidth : 0.75f;
            var tolerance = config != null ? config.plateSurfaceTolerance : 0.22f;
            Occupant = null;
            foreach (var player in PlayerMotor.Active)
            {
                if (player == null || !player.isActiveAndEnabled) continue;
                var collider = player.GetComponent<Collider2D>();
                if (collider == null || !collider.enabled) continue;
                var bounds = collider.bounds;
                if (bounds.max.x <= transform.position.x - half || bounds.min.x >= transform.position.x + half ||
                    Mathf.Abs(bounds.min.y - surfaceY) > tolerance) continue;
                Occupant = player;
                break;
            }
            IsPressed = Occupant != null;

            var travelTime = config != null ? config.plateTravelTime : 0.15f;
            _travel = Mathf.MoveTowards(_travel, IsPressed ? 1f : 0f, Time.fixedDeltaTime / travelTime);
            if (_renderer == null) return;
            var sprite = _travel < 0.33f ? normal : _travel < 0.9f ? halfway : pressed;
            if (sprite != null) _renderer.sprite = sprite;
        }
    }
}
