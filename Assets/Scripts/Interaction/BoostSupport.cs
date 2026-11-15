using LastDawn.Config;
using LastDawn.Player;
using UnityEngine;

namespace LastDawn.Interaction
{
    /// <summary>
    /// Ayudar al compañero a subir (Nivel 2, sector 1). En la zona señalada al pie de la plataforma elevada, el que mantiene
    /// «interactuar» se queda quieto haciendo de apoyo (animación de interacción): aparece un apoyo de un solo sentido a la
    /// altura de sus manos, el compañero se sube encima y desde ahí alcanza la plataforma con un salto normal.
    /// Al saltar desde el apoyo, el que ayuda lo aúpa: el salto llega más alto (<see cref="CityMechanismConfig.boostJumpHeight"/>).
    /// Opcional: hay una ruta individual alrededor.
    /// </summary>
    [RequireComponent(typeof(Interactable))]
    public class BoostSupport : MonoBehaviour
    {
        [SerializeField] CityMechanismConfig config;
        [Tooltip("Colisionador de un solo sentido que hace de apoyo (capa Ground, con PlatformEffector2D).")]
        [SerializeField] Collider2D support;

        Interactable _station;
        PlayerMotor _helper;
        PlayerMotor _placedFor;

        public PlayerMotor Helper => _helper;
        public bool Active => _helper != null;

        public void Configure(CityMechanismConfig mechanismConfig, Collider2D supportCollider)
        {
            config = mechanismConfig;
            support = supportCollider;
        }

        void Awake()
        {
            _station = GetComponent<Interactable>();
            if (support != null) support.gameObject.SetActive(false);
        }

        void Start()
        {
            foreach (var p in PlayerMotor.Active)
            {
                var motor = p;
                motor.Jumped += () => OnJumped(motor);
            }
        }

        /// <summary>Si salta desde el apoyo, el que ayuda lo impulsa hacia arriba.</summary>
        void OnJumped(PlayerMotor jumper)
        {
            if (_helper == null || jumper == _helper || support == null || config == null) return;
            var top = support.bounds.max.y;
            var feet = jumper.Body.position;
            if (Mathf.Abs(feet.x - support.transform.position.x) > 0.8f || Mathf.Abs(feet.y - top) > 0.35f) return;
            StartCoroutine(Boost(jumper));
        }

        /// <summary>El motor fija la velocidad del salto al final de su paso: el impulso se aplica en el paso siguiente.</summary>
        System.Collections.IEnumerator Boost(PlayerMotor jumper)
        {
            yield return new WaitForFixedUpdate();
            var g = Mathf.Abs(Physics2D.gravity.y) * jumper.Body.gravityScale;
            jumper.Body.linearVelocity = new Vector2(jumper.Body.linearVelocity.x, Mathf.Sqrt(2f * g * config.boostJumpHeight));
            Boosted?.Invoke(jumper);
        }

        public event System.Action<PlayerMotor> Boosted;

        void Update()
        {
            var helper = FindHelper();
            if (helper != _helper)
            {
                if (_helper != null) _helper.SetMovementLocked(false);
                _helper = helper;
                if (_helper != null) _helper.SetMovementLocked(true);
            }
            if (support == null) return;
            support.gameObject.SetActive(_helper != null);
            if (_helper == null) { _placedFor = null; return; }
            // Posición física del que ayuda (no la interpolada) y solo si cambia de verdad: si el apoyo se recolocara en
            // cada fotograma, el contacto vibraría y el compañero dejaría de estar «en el suelo» al saltar.
            // Quien ayuda está quieto: el apoyo se coloca al empezar y solo se recoloca si se separa de verdad (más de
            // 0,25 u), nunca por pequeños asentamientos que dejarían al compañero flotando sobre el contacto.
            var target = _helper.Body.position + Vector2.up * (config != null ? config.boostHeight : 1.4f);
            if (_placedFor != _helper || ((Vector2)support.transform.position - target).sqrMagnitude > 0.0625f)
            {
                _placedFor = _helper;
                support.transform.position = target;
                Physics2D.SyncTransforms();
            }
        }

        void OnDisable()
        {
            if (_helper != null) _helper.SetMovementLocked(false);
            _helper = null;
        }

        PlayerMotor FindHelper()
        {
            // El apoyo actual sigue siéndolo mientras mantenga; si no, el primero que mantenga en el suelo.
            if (_helper != null && Holding(_helper)) return _helper;
            foreach (var p in PlayerMotor.Active)
                if (Holding(p) && p.IsGrounded) return p;
            return null;
        }

        bool Holding(PlayerMotor p)
        {
            var i = p.GetComponent<PlayerInteractor>();
            return i != null && i.InteractHeld && i.CanInteract && _station.InteractionEnabled && _station.IsInRange(i);
        }
    }
}
