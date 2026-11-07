using UnityEngine;

namespace LastDawn.Combat
{
    /// <summary>Abismo letal: cualquier protagonista que entre muere y se reinicia el nivel.</summary>
    [RequireComponent(typeof(Collider2D))]
    public class KillZone : MonoBehaviour
    {
        void Reset() => GetComponent<Collider2D>().isTrigger = true;

        void OnTriggerEnter2D(Collider2D other)
        {
            var health = other.GetComponentInParent<Health>();
            if (health != null && !health.IsDead) health.Kill();
        }
    }
}
