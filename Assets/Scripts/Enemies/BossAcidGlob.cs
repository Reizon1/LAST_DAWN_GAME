using LastDawn.Combat;
using LastDawn.Player;
using UnityEngine;

namespace LastDawn.Enemies
{
    /// <summary>
    /// Escupitajo de ácido del Padre de los Gusanos: vuela en parábola hasta un punto del suelo y desaparece al tocar
    /// suelo o jugador. Daña una vez; no deja charco (el ácido del nivel mata al instante y aquí sería injusto).
    /// </summary>
    public sealed class BossAcidGlob : MonoBehaviour
    {
        const float HitRadius = 0.45f;

        Vector2 _velocity;
        float _gravity;
        float _damage;
        float _groundY;
        bool _done;

        public void Launch(Vector2 from, Vector2 target, float flightTime, float gravity, float damage)
        {
            transform.position = from;
            _gravity = gravity;
            _damage = damage;
            _groundY = target.y;
            // Velocidad inicial para llegar a "target" en "flightTime" con esa gravedad.
            _velocity = new Vector2((target.x - from.x) / flightTime,
                (target.y - from.y + 0.5f * gravity * flightTime * flightTime) / flightTime);
        }

        void Update()
        {
            if (_done) return;
            var dt = Time.deltaTime;
            _velocity.y -= _gravity * dt;
            var p = (Vector2)transform.position + _velocity * dt;
            transform.position = p;
            bool hit = false;
            foreach (var player in PlayerMotor.Active)
            {
                var health = player.GetComponent<Health>();
                if (health == null || health.IsDead) continue;
                var centre = (Vector2)player.transform.position + Vector2.up * 0.85f;
                if (Mathf.Abs(centre.x - p.x) < HitRadius + 0.35f && Mathf.Abs(centre.y - p.y) < HitRadius + 0.85f)
                {
                    health.TakeDamage(new DamageInfo(_damage, Team.Enemies, p));
                    hit = true;
                }
            }
            if (hit || (p.y <= _groundY && _velocity.y < 0f)) Splash();
        }

        void Splash()
        {
            _done = true;
            LastDawn.Audio.AudioManager.Play("plasma_impact", transform.position, 0.6f);
            Destroy(gameObject);
        }
    }
}
