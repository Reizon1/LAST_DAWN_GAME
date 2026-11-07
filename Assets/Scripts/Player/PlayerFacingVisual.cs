using UnityEngine;

namespace LastDawn.Player
{
    /// <summary>
    /// Voltea el sprite según la dirección del motor (flipX, sin escalas negativas ni no enteras) y cambia al
    /// marcador agachado. Cuando haya animaciones definitivas, el Animator sobrescribe el sprite.
    /// </summary>
    public class PlayerFacingVisual : MonoBehaviour
    {
        [SerializeField] PlayerMotor motor;
        [SerializeField] SpriteRenderer sprite;
        [SerializeField] Sprite standing;
        [SerializeField] Sprite crouching;

        public void Configure(PlayerMotor playerMotor, SpriteRenderer spriteRenderer, Sprite standSprite = null, Sprite crouchSprite = null)
        {
            motor = playerMotor;
            sprite = spriteRenderer;
            standing = standSprite;
            crouching = crouchSprite;
        }

        void LateUpdate()
        {
            if (motor == null || sprite == null) return;
            sprite.flipX = motor.Facing < 0;
            if (standing != null && crouching != null)
            {
                var target = motor.IsCrouching ? crouching : standing;
                if (sprite.sprite == standing || sprite.sprite == crouching) sprite.sprite = target;
            }
        }
    }
}
