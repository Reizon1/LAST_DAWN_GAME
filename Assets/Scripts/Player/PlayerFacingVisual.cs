using UnityEngine;

namespace LastDawn.Player
{
    /// <summary>Voltea el sprite según la dirección del motor (flipX, sin escalas negativas ni no enteras).</summary>
    public class PlayerFacingVisual : MonoBehaviour
    {
        [SerializeField] PlayerMotor motor;
        [SerializeField] SpriteRenderer sprite;

        public void Configure(PlayerMotor playerMotor, SpriteRenderer spriteRenderer)
        {
            motor = playerMotor;
            sprite = spriteRenderer;
        }

        void LateUpdate()
        {
            if (motor != null && sprite != null) sprite.flipX = motor.Facing < 0;
        }
    }
}
