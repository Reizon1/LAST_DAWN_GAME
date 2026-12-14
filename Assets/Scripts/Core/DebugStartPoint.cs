using LastDawn.Player;
using UnityEngine;

namespace LastDawn.Core
{
    /// <summary>
    /// TEMPORAL, solo pruebas: al empezar la partida coloca a Alex y Eva en los puntos hijos "Alex" y "Eva".
    /// Se quita con "Last Dawn/Nivel 3/Prueba: quitar inicio junto al jefe".
    /// </summary>
    public class DebugStartPoint : MonoBehaviour
    {
        [SerializeField] bool active = true;

        void Start()
        {
            if (!active) return;
            foreach (var motor in FindObjectsByType<PlayerMotor>(FindObjectsSortMode.None))
            {
                var point = transform.Find(motor.name.StartsWith("Alex") ? "Alex" : "Eva");
                if (point == null) continue;
                motor.Body.position = point.position;
                motor.transform.position = point.position;
            }
        }
    }
}
