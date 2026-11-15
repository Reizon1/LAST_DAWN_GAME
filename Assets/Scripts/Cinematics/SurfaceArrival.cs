using System.Collections;
using LastDawn.Player;
using LastDawn.UI;
using UnityEngine;

namespace LastDawn.Cinematics
{
    /// <summary>
    /// Inicio del Nivel 2: el ascensor llega a la superficie con la pantalla en negro (zumbido y golpe del ascensor),
    /// fundido desde negro y panorámica de la ciudad destruida (<see cref="CameraSequence"/>).
    /// </summary>
    public class SurfaceArrival : MonoBehaviour
    {
        [SerializeField] CameraSequence panorama;
        [SerializeField] ScreenFader fader;
        [Tooltip("Tiempo en negro mientras llega el ascensor (s).")]
        [SerializeField] float blackTime = 1.6f;
        [SerializeField] float fadeTime = 1.4f;

        public bool Done { get; private set; }

        public void Configure(CameraSequence sequence, ScreenFader screenFader)
        {
            panorama = sequence;
            fader = screenFader;
        }

        IEnumerator Start()
        {
            foreach (var p in PlayerMotor.Active) p.SetControlLocked(true);
            if (fader != null) fader.Set(1f);
            LastDawn.Audio.AudioManager.StartLoop("elevator", "elevator_hum");
            yield return new WaitForSeconds(blackTime);
            LastDawn.Audio.AudioManager.StopLoop("elevator");
            LastDawn.Audio.AudioManager.Play("elevator_clunk");
            if (fader != null) fader.Fade(1f, 0f, fadeTime);
            foreach (var p in PlayerMotor.Active) p.SetControlLocked(false);
            if (panorama != null)
            {
                panorama.Play();
                while (!panorama.Played || panorama.IsPlaying) yield return null;
            }
            Done = true;
        }

        /// <summary>Termina al instante (pruebas automáticas).</summary>
        public void FinishImmediatelyForTests()
        {
            if (Done) return;
            StopAllCoroutines();
            LastDawn.Audio.AudioManager.StopLoop("elevator");
            if (fader != null) fader.Set(0f);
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
