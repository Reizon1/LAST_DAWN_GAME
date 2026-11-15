using UnityEngine;

namespace LastDawn.Config
{
    /// <summary>Valores de movimiento (PROVISIONALES, Nivel1Bunker.md §14).</summary>
    [CreateAssetMenu(menuName = "Last Dawn/Config/Player Movement", fileName = "PlayerMovementConfig")]
    public class PlayerMovementConfig : ScriptableObject
    {
        [Header("Desplazamiento horizontal (u/s)")]
        [Min(0f)] public float walkSpeed = 3f;
        [Min(0f)] public float runSpeed = 5.5f;
        [Tooltip("Segundos manteniendo la dirección antes de pasar de caminar a correr.")]
        [Min(0f)] public float timeToRun = 0.35f;
        [Tooltip("Aceleración hacia la velocidad objetivo (u/s²).")]
        [Min(0f)] public float acceleration = 40f;
        [Tooltip("Deceleración al soltar la dirección (u/s²).")]
        [Min(0f)] public float deceleration = 50f;
        [Tooltip("Multiplicador de control horizontal en el aire.")]
        [Range(0f, 1f)] public float airControl = 0.8f;

        [Header("Salto")]
        [Tooltip("Altura máxima del salto en unidades.")]
        [Min(0f)] public float jumpHeight = 2.5f;
        [Tooltip("Escala de gravedad del Rigidbody2D.")]
        [Min(0.01f)] public float gravityScale = 3f;
        [Tooltip("Margen para pulsar saltar justo antes de tocar el suelo o mientras el contacto se asienta (s).")]
        [Min(0f)] public float jumpBuffer = 0.1f;
        [Tooltip("Velocidad máxima de caída (u/s).")]
        [Min(0f)] public float maxFallSpeed = 18f;

        [Header("Agacharse")]
        [Tooltip("Altura del cuerpo de pie (u). Personaje de 56 px ≈ 1,75 u.")]
        [Min(0.1f)] public float standingHeight = 1.7f;
        [Tooltip("Altura del cuerpo agachado (u).")]
        [Min(0.1f)] public float crouchHeight = 1.1f;
        [Tooltip("Velocidad caminando agachado (u/s). PROVISIONAL. 0 = agachado no se mueve (solo gira).")]
        [Min(0f)] public float crouchWalkSpeed = 1.2f;

        [Header("Detección de suelo")]
        public Vector2 groundCheckSize = new Vector2(0.9f, 0.1f);
        public LayerMask groundMask = 1 << 8;

        /// <summary>Velocidad vertical inicial necesaria para alcanzar <see cref="jumpHeight"/>.</summary>
        public float JumpVelocity(float gravityMagnitude) =>
            Mathf.Sqrt(2f * gravityMagnitude * gravityScale * jumpHeight);
    }
}
