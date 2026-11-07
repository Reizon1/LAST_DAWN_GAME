using LastDawn.Environment;
using UnityEngine;

namespace LastDawn.Interaction
{
    /// <summary>Abre una compuerta cuando se completa la interacción cooperativa.</summary>
    public class OpenDoorOnCoopComplete : MonoBehaviour
    {
        [SerializeField] CoopHoldInteraction interaction;
        [SerializeField] SlidingDoor door;

        public void Configure(CoopHoldInteraction coop, SlidingDoor slidingDoor)
        {
            interaction = coop;
            door = slidingDoor;
        }

        void OnEnable() { if (interaction != null) interaction.Completed += OnCompleted; }
        void OnDisable() { if (interaction != null) interaction.Completed -= OnCompleted; }

        void OnCompleted() { if (door != null) door.Open(); }
    }
}
