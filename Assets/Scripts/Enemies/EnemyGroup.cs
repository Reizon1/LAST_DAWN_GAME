using System.Collections.Generic;
using LastDawn.Combat;
using LastDawn.Player;
using UnityEngine;

namespace LastDawn.Enemies
{
    /// <summary>
    /// Encuentro del Nivel 2: sus enemigos (Slime, Bat o mezcla) están desactivados hasta que un protagonista cruza el
    /// disparador. Igual que <see cref="Encounter"/> del Nivel 1, pero admite cualquier enemigo con <see cref="Health"/>.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class EnemyGroup : MonoBehaviour
    {
        [SerializeField] List<Health> members = new List<Health>();

        public bool Activated { get; private set; }
        public IReadOnlyList<Health> Members => members;
        public event System.Action<EnemyGroup> ActivatedEvent;

        public void Configure(List<Health> enemies) => members = enemies;

        void Awake()
        {
            GetComponent<Collider2D>().isTrigger = true;
            foreach (var e in members)
                if (e != null) e.gameObject.SetActive(false);
        }

        void Update()
        {
            // Además del disparador, por posición: nadie se cuela si entra cayendo o muy rápido.
            if (Activated) return;
            var minX = GetComponent<Collider2D>().bounds.min.x;
            foreach (var p in PlayerMotor.Active)
                if (p.transform.position.x >= minX) { Activate(); return; }
        }

        void OnTriggerEnter2D(Collider2D other)
        {
            if (Activated || other.GetComponentInParent<PlayerMotor>() == null) return;
            Activate();
        }

        public void Activate()
        {
            if (Activated) return;
            Activated = true;
            foreach (var e in members)
                if (e != null) e.gameObject.SetActive(true);
            ActivatedEvent?.Invoke(this);
        }

        /// <summary>True cuando todos sus enemigos han muerto (o ya no existen).</summary>
        public bool Cleared
        {
            get
            {
                foreach (var e in members)
                    if (e != null && !e.IsDead) return false;
                return true;
            }
        }
    }
}
