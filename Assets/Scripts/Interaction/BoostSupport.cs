using LastDawn.Config;
using LastDawn.Player;
using UnityEngine;

namespace LastDawn.Interaction
{
    /// <summary>
    /// Ayudar al compañero a subir (Nivel 2, sector 1). En la zona señalada al pie de la plataforma elevada, el que mantiene
    /// «interactuar» se queda quieto haciendo de apoyo (animación de interacción): aparece un apoyo de un solo sentido a la
    /// altura de sus manos, el compañero se sube encima y desde ahí alcanza la plataforma con un salto normal.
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
            if (_helper != null)
                support.transform.position = (Vector2)_helper.transform.position + Vector2.up * (config != null ? config.boostHeight : 1.4f);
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
