using LastDawn.Combat;
using UnityEngine;

namespace LastDawn.Enemies
{
    /// <summary>
    /// Zona del cuerpo del Padre de los Gusanos que recibe golpes (cuerpo o punto débil). Los proyectiles y la katana
    /// buscan el <see cref="IDamageable"/> más cercano al colisionador, así que el golpe pasa por aquí y el jefe aplica el
    /// multiplicador que corresponda antes de descontarlo de su <see cref="Health"/>.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public sealed class BossHitbox : MonoBehaviour, IDamageable
    {
        [SerializeField] WormFatherBoss boss;
        [SerializeField] bool weakPoint;

        public bool IsWeakPoint => weakPoint;
        public Team Team => Team.Enemies;
        public bool IsDead => boss == null || boss.Health.IsDead;

        public void Configure(WormFatherBoss owner, bool isWeakPoint)
        {
            boss = owner;
            weakPoint = isWeakPoint;
        }

        public bool TakeDamage(in DamageInfo info) => boss != null && boss.ReceiveHit(info, weakPoint);
    }
}
