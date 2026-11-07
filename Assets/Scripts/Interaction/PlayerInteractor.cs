using LastDawn.Core;
using LastDawn.Input;
using LastDawn.Player;
using UnityEngine;

namespace LastDawn.Interaction
{
    /// <summary>Conecta el botón «interactuar» de un protagonista con los interactuables cercanos.</summary>
    [RequireComponent(typeof(PlayerMotor))]
    public class PlayerInteractor : MonoBehaviour, IInputSourceUser
    {
        [SerializeField] PlayerId player;

        PlayerMotor _motor;
        IPlayerInputSource _input;

        public PlayerId Player => player;
        public bool InteractHeld => _input != null && _input.InteractHeld;
        public bool CanInteract => _motor != null && _motor.ControlEnabled;

        public void Configure(PlayerId id) => player = id;
        public void SetInputSource(IPlayerInputSource source) => _input = source;

        void Awake()
        {
            _motor = GetComponent<PlayerMotor>();
            _input ??= GetComponent<IPlayerInputSource>();
        }

        void Update()
        {
            if (_input == null || !_input.ConsumeInteract() || !CanInteract) return;
            var best = Nearest();
            if (best != null) best.NotifyInteract(this);
        }

        Interactable Nearest()
        {
            Interactable best = null;
            var bestDist = float.MaxValue;
            foreach (var i in FindObjectsByType<Interactable>(FindObjectsSortMode.None))
            {
                if (!i.IsInRange(this) || !i.Accepts(player) || !i.InteractionEnabled) continue;
                var d = Mathf.Abs(i.transform.position.x - transform.position.x);
                if (d < bestDist) { best = i; bestDist = d; }
            }
            return best;
        }
    }
}
