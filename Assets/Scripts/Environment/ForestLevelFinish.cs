using System.Collections;
using LastDawn.Core;
using LastDawn.Player;
using LastDawn.UI;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace LastDawn.Environment
{
    /// <summary>Marks the end of the continuous forest route when both players arrive.</summary>
    [RequireComponent(typeof(BoxCollider2D))]
    public class ForestLevelFinish : MonoBehaviour
    {
        [SerializeField] PlayerMotor alex;
        [SerializeField] PlayerMotor eva;
        [SerializeField] LevelCompletion completion;
        [SerializeField] ChapterTitle title;
        [SerializeField] ScreenFader fader;
        bool _finishing;

        public void Configure(PlayerMotor alexPlayer, PlayerMotor evaPlayer, LevelCompletion levelCompletion,
            ChapterTitle chapterTitle, ScreenFader screenFader)
        {
            alex = alexPlayer;
            eva = evaPlayer;
            completion = levelCompletion;
            title = chapterTitle;
            fader = screenFader;
        }

        void FixedUpdate()
        {
            if (_finishing || completion == null || alex == null || eva == null) return;
            var left = GetComponent<BoxCollider2D>().bounds.min.x;
            if (alex.transform.position.x >= left && eva.transform.position.x >= left)
                StartCoroutine(Finish());
        }

        IEnumerator Finish()
        {
            _finishing = true;
            completion.Complete();
            alex.SetControlLocked(true);
            eva.SetControlLocked(true);
            alex.Body.linearVelocity = Vector2.zero;
            eva.Body.linearVelocity = Vector2.zero;
            var menus = FindFirstObjectByType<GameMenus>();
            if (menus != null) menus.PauseBlocked = true;
            if (title != null) title.Show("NIVEL 3 SUPERADO", 0.5f);
            yield return new WaitForSeconds(2.5f);
            if (fader != null) fader.Fade(0f, 1f, 0.8f);
            yield return new WaitForSeconds(0.9f);
            SceneManager.LoadScene(SceneNames.MainMenu);
        }
    }
}
