using System.Collections;
using System.Collections.Generic;
using LastDawn.Player;
using LastDawn.UI;
using UnityEngine;
using UnityEngine.InputSystem;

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
        [SerializeField] float blackTime = 0.15f;
        [SerializeField] float fadeTime = 0.85f;

        readonly List<PlayerMotor> _entrants = new List<PlayerMotor>();
        readonly List<Vector2> _destinations = new List<Vector2>();

        public bool Done { get; private set; }

        public void Configure(CameraSequence sequence, ScreenFader screenFader, ChapterTitle chapterTitle = null)
        {
            panorama = sequence;
            fader = screenFader;
            title = chapterTitle;
        }

        void Update()
        {
            if (Done || Time.timeSinceLevelLoad < 0.25f) return;
            var keyboard = Keyboard.current;
            var gamepad = Gamepad.current;
            if ((keyboard != null && (keyboard.enterKey.wasPressedThisFrame || keyboard.escapeKey.wasPressedThisFrame)) ||
                (gamepad != null && gamepad.startButton.wasPressedThisFrame))
                Skip();
        }

        IEnumerator Start()
        {
            _entrants.Clear();
            _destinations.Clear();
            foreach (var p in PlayerMotor.Active)
            {
                _entrants.Add(p);
                _destinations.Add(p.Body.position);
                p.SetControlLocked(true);
            }
            if (fader != null) fader.Set(1f);
            // Stage both protagonists at the open bunker door while the screen is black.
            for (var i = 0; i < _entrants.Count; i++)
            {
                var p = _entrants[i];
                p.Body.position = new Vector2(0.9f + i * 0.3f, _destinations[i].y);
                p.Body.linearVelocity = Vector2.zero;
            }
            yield return new WaitForSeconds(blackTime);
            if (fader != null) fader.Fade(1f, 0f, fadeTime);
            yield return new WaitForSeconds(fadeTime * 0.8f);
            // The farther destination exits first; the other player follows without crossing in front.
            var first = _entrants.Count > 1 && _destinations[1].x > _destinations[0].x ? 1 : 0;
            if (_entrants.Count > 0) _entrants[first].SetCinematicMove(1f);
            yield return new WaitForSeconds(0.45f);
            for (var i = 0; i < _entrants.Count; i++)
                if (i != first) _entrants[i].SetCinematicMove(1f);
            for (var time = 0f; time < 2.5f; time += Time.fixedDeltaTime)
            {
                var arrived = true;
                for (var i = 0; i < _entrants.Count; i++)
                {
                    if (_entrants[i].Body.position.x >= _destinations[i].x - 0.06f)
                    {
                        _entrants[i].SetCinematicMove(null);
                        var body = _entrants[i].Body;
                        body.position = new Vector2(_destinations[i].x, body.position.y);
                        body.linearVelocity = new Vector2(0f, body.linearVelocity.y);
                    }
                    else arrived = false;
                }
                if (arrived) break;
                yield return new WaitForFixedUpdate();
            }
            for (var i = 0; i < _entrants.Count; i++)
            {
                _entrants[i].SetCinematicMove(null);
                var body = _entrants[i].Body;
                body.position = new Vector2(_destinations[i].x, body.position.y);
                body.linearVelocity = new Vector2(0f, body.linearVelocity.y);
            }
            if (panorama != null)
            {
                panorama.Play();
                if (title != null) title.Show(titleText, 0.6f);
                while (!panorama.Played || panorama.IsPlaying) yield return null;
            }
            if (title != null) title.Hide(0.8f);
            foreach (var p in _entrants) p.SetControlLocked(false);
            Done = true;
        }

        /// <summary>Omite la llegada y devuelve el control en las posiciones de juego.</summary>
        public void Skip()
        {
            if (Done) return;
            StopAllCoroutines();
            if (fader != null) fader.Set(0f);
            if (title != null) title.Hide(0.01f);
            for (var i = 0; i < _entrants.Count; i++)
            {
                _entrants[i].SetCinematicMove(null);
                _entrants[i].Body.position = _destinations[i];
            }
            foreach (var p in PlayerMotor.Active) p.ClearLocks();
            if (panorama != null)
                panorama.FinishImmediatelyForTests();
            Done = true;
        }

        /// <summary>Compatibilidad con las pruebas automáticas de recorrido.</summary>
        public void FinishImmediatelyForTests() => Skip();
    }
}
