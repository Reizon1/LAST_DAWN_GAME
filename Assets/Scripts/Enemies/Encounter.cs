using System.Collections.Generic;
using UnityEngine;

namespace LastDawn.Enemies
{
    /// <summary>
    /// Encuentro de la sección 3: sus enemigos están desactivados hasta que un protagonista cruza el disparador.
    /// Así aparecen de forma progresiva y nunca en la entrada de la sección.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class Encounter : MonoBehaviour
    {
        [SerializeField] List<EnemyBrain> enemies = new List<EnemyBrain>();

        public bool Activated { get; private set; }
        public IReadOnlyList<EnemyBrain> Enemies => enemies;

        public void Configure(List<EnemyBrain> encounterEnemies) => enemies = encounterEnemies;

        void Awake()
        {
            GetComponent<Collider2D>().isTrigger = true;
            foreach (var e in enemies)
                if (e != null) e.gameObject.SetActive(false);
        }

        void OnTriggerEnter2D(Collider2D other)
        {
            if (Activated || other.GetComponentInParent<LastDawn.Player.PlayerMotor>() == null) return;
            Activate();
        }

        public void Activate()
        {
            Activated = true;
            foreach (var e in enemies)
                if (e != null) e.gameObject.SetActive(true);
        }

        public bool Cleared
        {
            get
            {
                foreach (var e in enemies)
                    if (e != null && !e.Health.IsDead) return false;
                return true;
            }
        }
    }
}
