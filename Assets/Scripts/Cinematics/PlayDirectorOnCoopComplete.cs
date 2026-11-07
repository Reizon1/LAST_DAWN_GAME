using LastDawn.Interaction;
using UnityEngine;
using UnityEngine.Playables;

namespace LastDawn.Cinematics
{
    /// <summary>Al completar el mecanismo cooperativo final se reproduce la cinemática de apertura.</summary>
    public class PlayDirectorOnCoopComplete : MonoBehaviour
    {
        [SerializeField] CoopHoldInteraction interaction;
        [SerializeField] PlayableDirector director;

        public void Configure(CoopHoldInteraction coop, PlayableDirector playableDirector)
        {
            interaction = coop;
            director = playableDirector;
        }

        void OnEnable() { if (interaction != null) interaction.Completed += OnCompleted; }
        void OnDisable() { if (interaction != null) interaction.Completed -= OnCompleted; }

        void OnCompleted() { if (director != null) director.Play(); }
    }
}
