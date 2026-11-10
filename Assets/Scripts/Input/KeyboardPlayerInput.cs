using LastDawn.Core;
using UnityEngine;
using UnityEngine.InputSystem;

namespace LastDawn.Input
{
    /// <summary>
    /// Lee el Action Map de un jugador (Alex o Eva) del asset compartido. Los dos mapas usan el mismo
    /// teclado, así que no se usa PlayerInput (que asigna dispositivos en exclusiva).
    /// </summary>
    public class KeyboardPlayerInput : MonoBehaviour, IPlayerInputSource
    {
        [SerializeField] InputActionAsset actions;
        [SerializeField] PlayerId player;

        InputActionMap _map;
        InputAction _move, _jump, _attack, _interact, _crouch;
        bool _jumpQueued, _attackQueued, _interactQueued;
        bool _inputEnabled = true;

        public PlayerId Player => player;

        public void Configure(InputActionAsset asset, PlayerId id)
        {
            Unbind();
            actions = asset;
            player = id;
            if (isActiveAndEnabled) Bind();
        }

        void OnEnable() => Bind();
        void OnDisable() => Unbind();

        void Bind()
        {
            if (actions == null || _map != null) return;
            ApplySavedBindings(actions);
            _map = actions.FindActionMap(player.ToString(), true);
            _move = _map.FindAction("Move", true);
            _jump = _map.FindAction("Jump", true);
            _attack = _map.FindAction("Attack", true);
            _interact = _map.FindAction("Interact", true);
            _crouch = _map.FindAction("Crouch", true);
            _jump.performed += OnJump;
            _attack.performed += OnAttack;
            _interact.performed += OnInteract;
            _map.Enable();
        }

        /// <summary>Carga las teclas reasignadas guardadas en las opciones.</summary>
        public static void ApplySavedBindings(InputActionAsset asset)
        {
            var json = LastDawn.Core.GameSettings.Current.bindingOverrides;
            asset.RemoveAllBindingOverrides();
            if (!string.IsNullOrEmpty(json)) asset.LoadBindingOverridesFromJson(json);
        }

        void Unbind()
        {
            if (_map == null) return;
            _jump.performed -= OnJump;
            _attack.performed -= OnAttack;
            _interact.performed -= OnInteract;
            _map.Disable();
            _map = null;
        }

        void OnJump(InputAction.CallbackContext _) { if (_inputEnabled) _jumpQueued = true; }
        void OnAttack(InputAction.CallbackContext _) { if (_inputEnabled) _attackQueued = true; }
        void OnInteract(InputAction.CallbackContext _) { if (_inputEnabled) _interactQueued = true; }

        /// <summary>Activa o bloquea la entrada (cinemáticas, pausa).</summary>
        public void SetInputEnabled(bool value)
        {
            _inputEnabled = value;
            if (!value) _jumpQueued = _attackQueued = _interactQueued = false;
        }

        public float Move => _inputEnabled && _map != null ? Mathf.Clamp(_move.ReadValue<float>(), -1f, 1f) : 0f;
        public bool InteractHeld => _inputEnabled && _map != null && _interact.IsPressed();
        public bool CrouchHeld => _inputEnabled && _map != null && _crouch.IsPressed();
        public bool AttackHeld => _inputEnabled && _map != null && _attack.IsPressed();

        public bool ConsumeJump() { var v = _jumpQueued; _jumpQueued = false; return v; }
        public bool ConsumeAttack() { var v = _attackQueued; _attackQueued = false; return v; }
        public bool ConsumeInteract() { var v = _interactQueued; _interactQueued = false; return v; }
    }
}
