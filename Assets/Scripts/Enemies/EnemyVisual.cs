using UnityEngine;

namespace LastDawn.Enemies
{
    /// <summary>Marcador visual del enemigo: orientación, destello al recibir daño, anticipación y cuerpo al morir.</summary>
    public class EnemyVisual : MonoBehaviour
    {
        [SerializeField] EnemyBrain brain;
        [SerializeField] SpriteRenderer sprite;
        [SerializeField] Color hurtColor = new Color(1f, 0.4f, 0.4f, 1f);
        [SerializeField] Color windupColor = new Color(1f, 0.85f, 0.4f, 1f);
        [SerializeField] bool preserveSpriteColors;

        float _flashUntil;

        public void Configure(EnemyBrain enemyBrain, SpriteRenderer spriteRenderer)
        {
            brain = enemyBrain;
            sprite = spriteRenderer;
        }

        void OnEnable()
        {
            if (brain != null) brain.GetComponent<LastDawn.Combat.Health>().Damaged += OnDamaged;
        }

        void OnDisable()
        {
            if (brain != null) brain.GetComponent<LastDawn.Combat.Health>().Damaged -= OnDamaged;
        }

        void OnDamaged(LastDawn.Combat.DamageInfo _) => _flashUntil = Time.time + 0.1f;

        void LateUpdate()
        {
            if (brain == null || sprite == null) return;
            // El marcador mira a la derecha por defecto.
            sprite.flipX = brain.Facing < 0;
            if (preserveSpriteColors)
            {
                sprite.color = Color.white;
                return;
            }
            if (brain.State == EnemyState.Dead) sprite.color = new Color(0.4f, 0.4f, 0.4f, 0.8f);
            else if (Time.time < _flashUntil) sprite.color = hurtColor;
            else if (brain.State == EnemyState.Attack) sprite.color = windupColor;
            else sprite.color = Color.white;
        }
    }
}
