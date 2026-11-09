using LastDawn.Interaction;
using UnityEngine;
using UnityEngine.Playables;

namespace LastDawn.Cinematics
{
    /// <summary>
    /// Al completar el mecanismo cooperativo final se reproduce la cinemática de salida. La fuente es cualquier
    /// componente que implemente <see cref="ICompletionSource"/> (en la sección 6, el puzle del contrapeso).
    /// </summary>
    public class PlayDirectorOnCoopComplete : MonoBehaviour
    {
        [Tooltip("Componente que implementa ICompletionSource.")]
        [SerializeField] MonoBehaviour source;
        [SerializeField] PlayableDirector director;

        ICompletionSource _source;

        public void Configure(MonoBehaviour completionSource, PlayableDirector playableDirector)
        {
            source = completionSource;
            director = playableDirector;
        }

        void OnEnable()
        {
            _source = source as ICompletionSource;
            if (_source != null) _source.Completed += OnCompleted;
        }

        void OnDisable()
        {
            if (_source != null) _source.Completed -= OnCompleted;
        }

        void OnCompleted() { if (director != null) director.Play(); }
    }
}
