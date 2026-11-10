using UnityEngine;

namespace LastDawn.Input
{
    /// <summary>Entrada controlada por código, para tests y pruebas automáticas.</summary>
    public class ScriptedPlayerInput : MonoBehaviour, IPlayerInputSource
    {
        public float move;
        public bool interactHeld;
        public bool crouchHeld;
        public bool attackHeld;
        bool _jump, _attack, _interact;

        public float Move => move;
        public bool InteractHeld => interactHeld;
        public bool CrouchHeld => crouchHeld;
        public bool AttackHeld => attackHeld;

        public void PressJump() => _jump = true;
        public void PressAttack() => _attack = true;
        public void PressInteract() => _interact = true;

        public bool ConsumeJump() { var v = _jump; _jump = false; return v; }
        public bool ConsumeAttack() { var v = _attack; _attack = false; return v; }
        public bool ConsumeInteract() { var v = _interact; _interact = false; return v; }
    }
}
