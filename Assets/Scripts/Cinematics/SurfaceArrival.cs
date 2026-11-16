using System.Collections;
using LastDawn.Player;
using LastDawn.UI;
using UnityEngine;

namespace LastDawn.Cinematics
{
    /// <summary>
    /// Inicio del Nivel 2, continuación del final del Nivel 1: Alex y Eva acaban de cruzar la puerta blindada del búnker.
    /// Fundido desde negro, panorámica de la ciudad destruida (<see cref="CameraSequence"/>) con el título del capítulo y,
    /// al terminar, el control.
    /// </summary>
    public class SurfaceArrival : MonoBehaviour
    {
        [SerializeField] CameraSequence panorama;
        [SerializeField] ScreenFader fader;
        [SerializeField] ChapterTitle title;
        [SerializeField] string titleText = ChapterTitle.Text;
        [Tooltip("Tiempo en negro tras el fundido del final del Nivel 1 (s).")]
        [SerializeField] float blackTime = 0.3f;
        [SerializeField] float fadeTime = 1.2f;

        public bool Done { get; private set; }

        public void Configure(CameraSequence sequence, ScreenFader screenFader, ChapterTitle chapterTitle = null)
        {
            panorama = sequence;
            fader = screenFader;
            title = chapterTitle;
        }

        IEnumerator Start()
        {
            foreach (var p in PlayerMotor.Active) p.SetControlLocked(true);
            if (fader != null) fader.Set(1f);
            yield return new WaitForSeconds(blackTime);
            if (fader != null) fader.Fade(1f, 0f, fadeTime);
            foreach (var p in PlayerMotor.Active) p.SetControlLocked(false);
            if (panorama != null)
            {
                panorama.Play();
                yield return new WaitForSeconds(fadeTime);
                if (title != null) title.Show(titleText, 1f);
                while (!panorama.Played || panorama.IsPlaying) yield return null;
            }
            if (title != null) title.Hide(0.8f);
            Done = true;
        }

        /// <summary>Termina al instante (pruebas automáticas).</summary>
        public void FinishImmediatelyForTests()
        {
            if (Done) return;
            StopAllCoroutines();
            if (fader != null) fader.Set(0f);
            if (title != null) title.Hide(0.01f);
            foreach (var p in PlayerMotor.Active) p.ClearLocks();
            if (panorama != null)
            {
                if (!panorama.Played) panorama.Play();
                panorama.FinishImmediatelyForTests();
            }
            Done = true;
        }
    }
}
