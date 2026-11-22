using LastDawn.Interaction;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace LastDawn.Environment
{
    /// <summary>
    /// Arte del mecanismo de contrapeso: lee el estado de <see cref="CounterweightPuzzle"/> y lo muestra
    /// (no cambia la lógica).
    ///   · Placa: sprite levantado o hundido.
    ///   · Palanca: arriba o bajada; tiembla si Alex la intenta mover antes de tiempo.
    ///   · Contrapeso: sube un poco al alinearse y baja mientras la puerta sube (la cadena se alarga en modo Tiled).
    ///   · Polea: la rueda gira de acuerdo con el desplazamiento del peso.
    ///   · Luces: placa (ámbar → verde), palanca (roja bloqueada → verde lista) y puerta (roja → verde, parpadeo
    ///     rojo en el aviso de cierre).
    /// Con el nuevo arte, la placa desciende y la palanca gira; el contrapeso y la cadena siguen la apertura.
    /// </summary>
    public class CounterweightVisual : MonoBehaviour
    {
        [SerializeField] CounterweightPuzzle puzzle;

        [Header("Placa")]
        [SerializeField] SpriteRenderer plateArt;
        [SerializeField] Sprite plateUp;
        [SerializeField] Sprite platePressed;
        [SerializeField] bool continuousMotion;
        [SerializeField, Min(0f)] float plateTravel = 0.12f;

        [Header("Palanca")]
        [SerializeField] SpriteRenderer leverArt;
        [SerializeField] Sprite leverRest;
        [SerializeField] Sprite leverPulled;
        [Tooltip("Recorrido de la palanca a partir del cual se muestra bajada.")]
        [SerializeField, Range(0f, 1f)] float leverDownAt = 0.6f;
        [SerializeField] float leverPullAngle = -42f;
        [Tooltip("Duración del temblor de la palanca cuando no cede (s).")]
        [SerializeField, Min(0f)] float deniedShake = 0.35f;

        [Header("Contrapeso y cadena")]
        [SerializeField] Transform pulley;
        [SerializeField] Transform pulleyWheel;
        [SerializeField] Transform weight;
        [Tooltip("Cadena en modo Tiled con pivote centrado: se estira entre el eje de la polea y el contrapeso.")]
        [SerializeField] SpriteRenderer chain;
        [Tooltip("Altura (mundo) del eje de la polea, donde empieza la cadena.")]
        [SerializeField] float chainTopY;
        [Tooltip("Altura (mundo) de la parte de arriba del contrapeso en reposo.")]
        [SerializeField] float weightRestY;
        [Tooltip("Cuánto sube el contrapeso al alinearse con la placa pulsada (u).")]
        [SerializeField] float alignRise = 0.35f;
        [Tooltip("Cuánto baja el contrapeso con la puerta abierta del todo (u).")]
        [SerializeField] float dropDistance = 1.5f;
        [SerializeField, Min(0.01f)] float weightSmoothTime = 0.12f;
        [SerializeField] float wheelDegreesPerUnit = 135f;

        [Header("Luces indicadoras")]
        [SerializeField] Light2D plateLight;
        [SerializeField] Light2D leverLight;
        [SerializeField] Light2D doorLight;
        [SerializeField] Color idleColor = new Color(1f, 0.6f, 0.2f);
        [SerializeField] Color lockedColor = new Color(1f, 0.22f, 0.18f);
        [SerializeField] Color readyColor = new Color(0.35f, 1f, 0.45f);
        [Tooltip("Parpadeos por segundo de la luz de la puerta durante el aviso de cierre.")]
        [SerializeField, Min(0.1f)] float warningBlinkRate = 4f;

        const float Px = 1f / 32f;
        Vector3 _pulleyRest;
        Vector3 _leverRest;
        Vector3 _plateRest;
        float _deniedTimer;
        float _lastWeightY;
        float _shakeClock;
        float _displayedWeightY;
        float _weightVelocity;
        float _platePress;
        float _leverPullShown;

        public void Configure(CounterweightPuzzle source, SpriteRenderer plateRenderer, Sprite up, Sprite pressed,
            SpriteRenderer leverRenderer, Sprite rest, Sprite pulled, Transform pulleyTransform, Transform weightTransform,
            SpriteRenderer chainRenderer, float chainTop, float weightRest, Light2D plateIndicator, Light2D leverIndicator, Light2D doorIndicator)
        {
            puzzle = source;
            plateArt = plateRenderer;
            plateUp = up;
            platePressed = pressed;
            leverArt = leverRenderer;
            leverRest = rest;
            leverPulled = pulled;
            pulley = pulleyTransform;
            weight = weightTransform;
            chain = chainRenderer;
            chainTopY = chainTop;
            weightRestY = weightRest;
            plateLight = plateIndicator;
            leverLight = leverIndicator;
            doorLight = doorIndicator;
        }

        void Awake()
        {
            if (pulley != null) _pulleyRest = pulley.localPosition;
            if (leverArt != null) _leverRest = leverArt.transform.localPosition;
            if (plateArt != null) _plateRest = plateArt.transform.localPosition;
            _lastWeightY = weightRestY;
            _displayedWeightY = weightRestY;
        }

        public void SetContinuousMotion(bool enabled) => continuousMotion = enabled;
        public void SetPulleyWheel(Transform wheel) => pulleyWheel = wheel;

        void OnEnable()
        {
            if (puzzle != null) puzzle.LeverDenied += OnDenied;
        }

        void OnDisable()
        {
            if (puzzle != null) puzzle.LeverDenied -= OnDenied;
        }

        void OnDenied() => _deniedTimer = deniedShake;

        void LateUpdate()
        {
            if (puzzle == null) return;
            var state = puzzle.State;
            _shakeClock += Time.deltaTime;
            var side = Mathf.FloorToInt(_shakeClock / 0.05f) % 2 == 0 ? 1f : -1f;

            // Placa.
            if (plateArt != null)
            {
                _platePress = Mathf.MoveTowards(_platePress, puzzle.PlateHeld ? 1f : 0f, Time.deltaTime / 0.12f);
                plateArt.sprite = continuousMotion ? plateUp : puzzle.PlateHeld ? platePressed : plateUp;
                plateArt.transform.localPosition = _plateRest + Vector3.down * (continuousMotion ? plateTravel * _platePress : 0f);
            }

            // Palanca: bajada desde que el recorrido pasa la mitad y mientras el mecanismo sigue en marcha.
            if (leverArt != null)
            {
                var down = puzzle.LeverProgress >= leverDownAt || state == CounterweightState.LeverPulled ||
                           state == CounterweightState.DoorOpening || state == CounterweightState.DoorOpen ||
                           state == CounterweightState.Completed;
                var pull = state == CounterweightState.LeverPulled || state == CounterweightState.DoorOpening ||
                           state == CounterweightState.DoorOpen || state == CounterweightState.Completed
                    ? 1f : puzzle.LeverProgress;
                _leverPullShown = Mathf.MoveTowards(_leverPullShown, pull, Time.deltaTime * 4f);
                leverArt.sprite = continuousMotion ? leverRest : down ? leverPulled : leverRest;
                leverArt.transform.localRotation = continuousMotion
                    ? Quaternion.Euler(0f, 0f, leverPullAngle * _leverPullShown)
                    : Quaternion.identity;
                _deniedTimer = Mathf.Max(0f, _deniedTimer - Time.deltaTime);
                leverArt.transform.localPosition = _leverRest + Vector3.right * (_deniedTimer > 0f ? side * Px : 0f);
            }

            // Contrapeso: alineación (sube) y apertura de la puerta (baja). Posiciones en la rejilla de 32 PPU.
            var targetY = weightRestY + alignRise * Mathf.SmoothStep(0f, 1f, puzzle.Alignment)
                - dropDistance * Mathf.SmoothStep(0f, 1f, puzzle.DoorOpenness);
            var y = continuousMotion
                ? Mathf.SmoothDamp(_displayedWeightY, targetY, ref _weightVelocity, weightSmoothTime)
                : Mathf.Round(targetY / Px) * Px;
            _displayedWeightY = y;
            var movingChain = !Mathf.Approximately(y, _lastWeightY) ||
                              (state == CounterweightState.LeverPulled); // las cadenas se tensan
            _lastWeightY = y;
            if (weight != null) weight.position = new Vector3(weight.position.x, y, weight.position.z);
            if (chain != null)
            {
                var length = Mathf.Max(Px, chainTopY - y);
                chain.size = new Vector2(chain.size.x, length);
                chain.transform.position = new Vector3(chain.transform.position.x, y + length * 0.5f, chain.transform.position.z);
            }
            if (pulley != null) pulley.localPosition = _pulleyRest + Vector3.up * (!continuousMotion && movingChain ? side * Px : 0f);
            if (pulleyWheel != null) pulleyWheel.localRotation = Quaternion.Euler(0f, 0f, (y - weightRestY) * wheelDegreesPerUnit);

            // Luces.
            if (plateLight != null) plateLight.color = puzzle.PlateHeld ? readyColor : idleColor;
            if (leverLight != null)
                leverLight.color = puzzle.LeverReady || state >= CounterweightState.LeverPulled && state != CounterweightState.DoorClosing
                    ? readyColor : lockedColor;
            if (doorLight != null)
            {
                var blinkOff = Mathf.FloorToInt(Time.time * warningBlinkRate * 2f) % 2 == 0;
                if (puzzle.InWarning || state == CounterweightState.DoorClosing)
                    doorLight.color = blinkOff ? Color.black : lockedColor;
                else
                    doorLight.color = state == CounterweightState.DoorOpen || state == CounterweightState.Completed
                        ? readyColor : state == CounterweightState.DoorOpening ? idleColor : lockedColor;
            }
        }
    }
}
