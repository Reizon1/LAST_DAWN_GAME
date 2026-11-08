using System;
using UnityEngine;

namespace LastDawn.Animation
{
    /// <summary>
    /// Recibe los eventos de animación del objeto con Animator (fotograma exacto del disparo, del impacto del tajo,
    /// de los pasos o del mordisco) y los reenvía a quien los necesite (sonido, efectos).
    /// </summary>
    public class AnimationEventRelay : MonoBehaviour
    {
        public event Action ShootFrame;
        public event Action SlashFrame;
        public event Action Footstep;
        public event Action Land;
        public event Action AttackFrame;

        public void OnShootFrame() => ShootFrame?.Invoke();
        public void OnSlashFrame() => SlashFrame?.Invoke();
        public void OnFootstep() => Footstep?.Invoke();
        public void OnLand() => Land?.Invoke();
        public void OnAttackFrame() => AttackFrame?.Invoke();
    }
}
